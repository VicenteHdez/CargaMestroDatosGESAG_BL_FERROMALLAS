using CargaDatosMaestrosGesagToBlFerromallasTASK.GESAG;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Serilog;
using System.Data;

namespace ActualizarCatalogosSapToSgppTAKS.Produccion
{
    public class DatProduccion
    {
        private readonly string cnn = "";
        private readonly string cnnGPX = "";
        private readonly string cnnBDFerromallas = "";

        private readonly DatGesag datGesag;

        public DatProduccion()
        {
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            cnn = config?["sqlConn:ConnectionString"] ?? "CadenaNoValida";
            cnnGPX = config?["sqlConnGPX:ConnectionString"] ?? "CadenaNoValida";
            cnnBDFerromallas = config?["sqlConnBDFerromallas:ConnectionString"] ?? "CadenaNoValida";

            datGesag = new DatGesag(cnnBDFerromallas);


        }

        private ResultadoProceso EjecutarActualizacionCatalogo(
    Func<DataTable> funcionGESAG,
    string nombreCatalogo,
    string storedProcedure,
    string nombreParametroJson = "@JsonDatos")
        {
            var resultado = new ResultadoProceso
            {
                Ok = false,
                Mensaje = string.Empty,
                Actualizados = 0,
                Insertados = 0,
                Eliminados = 0,
                RegistrosGESAG = 0
            };

            try
            {
                DataTable dt = funcionGESAG();

                if (dt == null)
                {
                    resultado.Mensaje = $"{nombreCatalogo}: la consulta GESAG devolvió null.";
                    return resultado;
                }

                resultado.RegistrosGESAG = dt.Rows.Count;

                if (dt.Rows.Count == 0)
                {
                    resultado.Ok = true;
                    resultado.Mensaje = $"{nombreCatalogo}: GESAG no retornó datos.";
                    return resultado;
                }

                using var connection = new SqlConnection(cnn);
                connection.Open();

                string jsonDatos = JsonConvert.SerializeObject(dt);

                var parameters = new DynamicParameters();
                parameters.Add(nombreParametroJson, jsonDatos, DbType.String);

                var dbResult = connection.QueryFirstOrDefault<ResultadoProcesoDb>(
                    storedProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 300);

                if (dbResult == null)
                {
                    resultado.Ok = false;
                    resultado.Mensaje = $"{nombreCatalogo}: el stored procedure no retornó resultado.";
                    return resultado;
                }

                resultado.Ok = true;
                resultado.Mensaje = string.IsNullOrWhiteSpace(dbResult.Mensaje)
                    ? $"{nombreCatalogo}: actualizado correctamente."
                    : dbResult.Mensaje;

                resultado.Actualizados = dbResult.Actualizados;
                resultado.Insertados = dbResult.Insertados;
                resultado.Eliminados = dbResult.Eliminados;

                return resultado;
            }
            catch (Exception ex)
            {
                resultado.Ok = false;
                resultado.Mensaje = $"{nombreCatalogo}: {ex.Message}";
                return resultado;
            }
        }


        public ResultadoProceso Actualizar_VW_GPx_CARGAS()
                     => EjecutarActualizacionCatalogo(
        datGesag.Consulta_GESAG_CARGAS,
        "VW_GPx_CARGAS",
        "sp_GESAG_Actualizar_VW_GPx_CARGAS",
        "@JsDatosParametro");


        public ResultadoProceso Actualizar_VW_GPx_CLIENTES()
             => EjecutarActualizacionCatalogo(
        datGesag.Consulta_VW_GPx_CLIENTES,
        "VW_GPx_CLIENTES",
        "sp_GESAG_Actualizar_VW_GPx_CLIENTES",
        "@JsDatosParametro");

        public ResultadoProceso Actualizar_VW_GPx_COMERCIALES()
             => EjecutarActualizacionCatalogo(
        datGesag.Consulta_VW_GPx_COMERCIALES,
        "VW_GPx_COMERCIALES",
        "sp_GESAG_Actualizar_VW_GPx_COMERCIALES",
        "@JsDatosParametro");

        // Por el momento NO se ejecuta: no existe la tabla destino ni el SP en GP_FERRO
        public ResultadoProceso Actualizar_VW_GPx_Maquinas()
             => EjecutarActualizacionCatalogo(
        datGesag.VW_GPx_Maquinas,
        "VW_GPx_Maquinas",
        "sp_GESAG_Actualizar_VW_GPx_Maquinas",
        "@JsDatosParametro");

        public ResultadoProceso Actualizar_VW_GPx_MATERIALES()
             => EjecutarActualizacionCatalogo(
        datGesag.Consulta_VW_GPx_MATERIALES,
        "VW_GPx_MATERIALES",
        "sp_GESAG_Actualizar_VW_GPx_MATERIALES",
        "@JsDatosParametro");

        public ResultadoProceso Actualizar_VW_GPx_ORDENES()
             => EjecutarActualizacionCatalogo(
        datGesag.Consulta_VW_GPx_ORDENES,
        "VW_GPx_ORDENES",
        "sp_GESAG_Actualizar_VW_GPx_ORDENES",
        "@JsDatosParametro");

        public ResultadoProceso Actualizar_VW_GPx_PEDIDOS()
             => EjecutarActualizacionCatalogo(
        datGesag.Consulta_VW_GPx_PEDIDOS,
        "VW_GPx_PEDIDOS",
        "sp_GESAG_Actualizar_VW_GPx_PEDIDOS",
        "@JsDatosParametro");

        public ResultadoProceso Actualizar_VW_GPx_STOCK()
             => EjecutarActualizacionCatalogo(
        datGesag.Consulta_VW_GPx_STOCK,
        "VW_GPx_STOCK",
        "sp_GESAG_Actualizar_VW_GPx_STOCK",
        "@JsDatosParametro");



        /// <summary>
        /// Conciliación GESAG_ORDENES -> ControlProduccionPT (sp_Produccion_ConciliaGESAGOrdenes):
        /// da de alta las órdenes nuevas y actualiza las cantidades de las existentes.
        /// Cada registro dado de alta, actualizado, rechazado u omitido se guarda en el log.
        /// Debe ejecutarse después de cargar ORDENES, MATERIALES, PEDIDOS y CLIENTES.
        /// </summary>
        public ResultadoProceso ConciliarOrdenesGESAG(bool simular)
        {
            const string nombre = "CONCILIACION_ORDENES";

            var resultado = new ResultadoProceso();

            try
            {
                using var connection = new SqlConnection(cnn);
                connection.Open();

                using var multi = connection.QueryMultiple(
                    "sp_Produccion_ConciliaGESAGOrdenes",
                    new { Simular = simular, Usuario = "CONCILIACION_GESAG" },
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 300);

                var altas = multi.Read<ConciliacionAlta>().AsList();
                var actualizaciones = multi.Read<ConciliacionActualizacion>().AsList();

                if (simular)
                    Log.Warning("{Proceso}: ejecutado en modo SIMULACIÓN, no se ha modificado ControlProduccionPT.", nombre);

                foreach (var a in altas)
                {
                    if (a.Rechazada)
                    {
                        Log.Warning(
                            "{Proceso} {Accion} OF:{OF} Maq:{Maquina} Sit:{SitGesag} Art:{Articulo} {NomArticulo} Estrategia:{Estrategia} Motivo:{Motivo}",
                            nombre, a.Accion, a.ofbg_key, a.IdMaquina, a.SitGesag, a.ArticuloKey, a.NomArticulo, a.Estrategia, a.Motivo);
                        continue;
                    }

                    Log.Information(
                        "{Proceso} {Accion} OF:{OF} Estatus:{Estatus} Maq:{Maquina} {NombreMaquina} Orden:{OrdenMaquina} " +
                        "Art:{Articulo} {NomArticulo} Estrategia:{Estrategia} Pedido:{NumPedido}/{LinPedido} Cliente:{IdCliente} {NombreCliente} " +
                        "Velocidad:{Velocidad} {UnidadVelocidad} ({OrigenVelocidad}) Rend:{Rendimiento} TnXh:{TnXh} " +
                        "Kg Plan/Fab/Pend:{PlanKg}/{FabKg}/{PendKg} Paq Plan/Fab/Pend:{PlanPaq}/{FabPaq}/{PendPaq} InicioReal:{InicioReal} Avisos:{Avisos}",
                        nombre, a.Accion, a.ofbg_key, a.Estatus, a.IdMaquina, a.NombreMaquina, a.OrdenMaquina,
                        a.ArticuloKey, a.NomArticulo, a.Estrategia, a.NumPedido, a.LinPedido, a.IdCliente, a.NombreCliente,
                        a.VelocidadArticulo, a.UnidadVelocidad, a.OrigenVelocidad, a.Rendimiento, a.TnXh,
                        a.PlanificadaKg, a.FabricadaKg, a.PendienteKg, a.PlanificadaPaq, a.FabricadaPaq, a.PendientePaq,
                        a.FechaInicioReal, a.Avisos);
                }

                foreach (var u in actualizaciones)
                {
                    var plantilla = "{Proceso} {Accion} OF:{OF} Estatus:{Estatus} Maq:{Maquina} Art:{Articulo} Sit:{SitGesag} " +
                                    "Kg Plan:{AntPlanKg}->{PlanKg} Fab:{AntFabKg}->{FabKg} Pend:{AntPendKg}->{PendKg} " +
                                    "Paq Plan:{AntPlanPaq}->{PlanPaq} Fab:{AntFabPaq}->{FabPaq} Pend:{AntPendPaq}->{PendPaq} Motivo:{Motivo}";
                    var valores = new object?[]
                    {
                        nombre, u.Accion, u.ofbg_key, u.Estatus, u.IdMaquina, u.ArticuloKey, u.SitGesag,
                        u.AntPlanificadaKg, u.PlanificadaKg, u.AntFabricadaKg, u.FabricadaKg, u.AntPendienteKg, u.PendienteKg,
                        u.AntPlanificadaPaq, u.PlanificadaPaq, u.AntFabricadaPaq, u.FabricadaPaq, u.AntPendientePaq, u.PendientePaq,
                        u.Motivo
                    };

                    if (u.Omitida)
                        Log.Warning(plantilla, valores);
                    else
                        Log.Information(plantilla, valores);
                }

                var rechazadas = altas.Count(a => a.Rechazada);
                var omitidas = actualizaciones.Count(u => u.Omitida);

                resultado.Ok = true;
                resultado.RegistrosGESAG = altas.Count + actualizaciones.Count;
                resultado.Insertados = simular ? 0 : altas.Count - rechazadas;
                resultado.Actualizados = simular ? 0 : actualizaciones.Count - omitidas;
                resultado.Mensaje = $"{nombre}{(simular ? " (simulación)" : string.Empty)}: " +
                                    $"altas {altas.Count - rechazadas}, rechazadas {rechazadas}, " +
                                    $"actualizadas {actualizaciones.Count - omitidas}, omitidas {omitidas}.";
                return resultado;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "{Proceso}: error ejecutando sp_Produccion_ConciliaGESAGOrdenes.", nombre);
                resultado.Ok = false;
                resultado.Mensaje = $"{nombre}: {ex.Message}";
                return resultado;
            }
        }


        public void RegistrarEjecucion(int peridoEjecucion)
        {
            try
            {
                using (var DB = new SqlConnection(cnnGPX))
                {
                    DB.Execute(sql: "sp_RegistraEjecucionTarea", param: new { tlIdTarea = "CargaDatosGESAG->BL_Ferromallas", tlPeriodo = peridoEjecucion, tlUltimaEjecucion = DateTime.Now },
                                    commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al ejecutar sp_RegistraEjecucionTarea, detalle: \n" + ex.Message, ex);
            }
        }

        public void RegistrarEjecucion(int peridoEjecucion, string Error)
        {
            try
            {
                using (var DB = new SqlConnection(cnnGPX))
                {
                    DB.Execute(sql: "sp_RegistraEjecucionTarea", param: new { tlIdTarea = "CargaDatosGESAG->BL_Ferromallas", tlPeriodo = peridoEjecucion, tlUltimaEjecucion = DateTime.Now, tlError = Error },
                                    commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al ejecutar sp_RegistraEjecucionTarea, detalle: \n" + ex.Message, ex);
            }
        }








        private class ResultadoProcesoDb
        {
            public string Mensaje { get; set; } = string.Empty;
            public int Actualizados { get; set; }
            public int Insertados { get; set; }
            public int Eliminados { get; set; }
        }
    }






}