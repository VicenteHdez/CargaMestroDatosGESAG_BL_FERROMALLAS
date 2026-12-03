using Sap.Data.SQLAnywhere;
using System.Data;

namespace CargaDatosMaestrosGesagToBlFerromallasTASK.GESAG
{
    /// <summary>
    /// Acceso a la BD de GESAG (Sybase SQL Anywhere) usando el proveedor Sap.Data.SQLAnywhere.v4.5.
    /// Solo lectura: cada consulta abre su conexión, llena un DataTable y la cierra.
    /// </summary>
    public class DatGesag
    {
        private readonly string cnn = "";

        // Tiempo máximo (segundos) para cada consulta contra GESAG
        private const int CommandTimeoutSegundos = 300;

        // esta forma de conectar a la base de datos es con el proveedor AnywhereProvider que es para Sybase Anywhere
        // es obsoleta ya que era de .net 4.8
        // protected AnywhereProvider providerFI11 = new AnywhereProvider(ConfigurationManager.ConnectionStrings["ConexionSybaseToFI11"].ConnectionString);

        public DatGesag(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("La cadena de conexión a GESAG no puede estar vacía.", nameof(connectionString));

            cnn = connectionString;
        }

        /// <summary>
        /// Ejecuta una consulta en GESAG y devuelve el resultado en un DataTable.
        /// </summary>
        private DataTable EjecutarConsulta(string sql, string nombreTabla)
        {
            var dt = new DataTable(nombreTabla);

            using var connection = new SAConnection(cnn);
            using var command = new SACommand(sql, connection)
            {
                CommandType = CommandType.Text,
                CommandTimeout = CommandTimeoutSegundos
            };

            connection.Open();

            using (var reader = command.ExecuteReader())
            {
                dt.Load(reader);
            }

            connection.Close();

            return dt;
        }

        public DataTable Consulta_GESAG_CARGAS()
        {
            try
            {
                var sql = "SELECT notl_art, notl_nom, notl_num, notl_lin, notl_fec, pedl_cld, pedl_cld_des, notl_uni, kil_teor, uni_carg, kil_teor_carg, art_cambiado, uni_pdte, kil_teor_pdte, notl_ped, notl_pedlin, albl_num, num_alb, estado_carga_id, estado_carga_des, notl_estado, trans_estado, trans_estado_des FROM ferromallas.[DBA].VW_GPx_CARGAS;";

                return EjecutarConsulta(sql, "VW_GPx_CARGAS");
            }
            catch (Exception ex)
            {
                throw new Exception("Error general en consulta a la BD de GESAG - VW_GPx_CARGAS " + ex.Message, ex);
            }
        }

        public DataTable Consulta_VW_GPx_CLIENTES()
        {
            try
            {
                var sql = "SELECT cli_key, cli_nom, cli_dir, cli_cp, cli_pob, cli_pro, prov_nom, cli_pais, pais_ab1, pais_nom, cli_sit FROM ferromallas.[DBA].VW_GPx_CLIENTES;";

                return EjecutarConsulta(sql, "VW_GPx_CLIENTES");
            }
            catch (Exception ex)
            {
                throw new Exception("Error general en consulta a la BD de GESAG - VW_GPx_CLIENTES " + ex.Message, ex);
            }
        }

        public DataTable Consulta_VW_GPx_COMERCIALES()
        {
            try
            {
                var sql = "SELECT rut_key, rut_nom, vend_key, vend_nom FROM ferromallas.[DBA].VW_GPx_COMERCIALES;";

                return EjecutarConsulta(sql, "VW_GPx_COMERCIALES");
            }
            catch (Exception ex)
            {
                throw new Exception("Error general en consulta a la BD de GESAG - VW_GPx_COMERCIALES " + ex.Message, ex);
            }
        }

        // Por el momento no se carga: no existe la tabla destino en GP_FERRO
        public DataTable VW_GPx_Maquinas()
        {
            try
            {
                var sql = "SELECT maq_key, maq_nom, maq_tipo FROM ferromallas.[DBA].VW_GPx_Maquinas;";

                return EjecutarConsulta(sql, "VW_GPx_Maquinas");
            }
            catch (Exception ex)
            {
                throw new Exception("Error general en consulta a la BD de GESAG - VW_GPx_Maquinas " + ex.Message, ex);
            }
        }

        public DataTable Consulta_VW_GPx_MATERIALES()
        {
            try
            {
                var sql = "SELECT artf_key, artf_nom, artf_unibar, artf_dim_1, artf_dim_2, artf_kil, artf_esp, artf_kilmet, artf_des, artf_sapcod, artf_sapcodres, artf_sapuni, artf_fam, artf_sapalm, artf_tipo, artf_numvar_long, artf_numvar_trans, artf_sit, artf_tipresiduo, artf_clase, artf_bloventa, artf_estrategia, artf_art_tref, artf_art_alam, tipo_material, artf_sep_long, artf_sep_trans FROM ferromallas.[DBA].VW_GPx_MATERIALES;";

                return EjecutarConsulta(sql, "VW_GPx_MATERIALES");
            }
            catch (Exception ex)
            {
                throw new Exception("Error general en consulta a la BD de GESAG - VW_GPx_MATERIALES " + ex.Message, ex);
            }
        }

        public DataTable Consulta_VW_GPx_ORDENES()
        {
            try
            {
                var sql = "SELECT ofbg_key, ofbg_fecini, ofbg_sit, ofbg_sit_des, ofbg_maq, maq_nom, ofbg_cli, ofbg_nomcli, destino, ofbg_ped, ofbg_linped, ofbg_art, artf_nom, ofbg_tkil, ofbg_tpaq, ofbg_rkil, ofbg_rpaq, kil_pdte, paq_pdte, ofbg_emp FROM ferromallas.[DBA].VW_GPx_ORDENES;";

                return EjecutarConsulta(sql, "VW_GPx_ORDENES");
            }
            catch (Exception ex)
            {
                throw new Exception("Error general en consulta a la BD de GESAG - VW_GPx_ORDENES " + ex.Message, ex);
            }
        }

        public DataTable Consulta_VW_GPx_PEDIDOS()
        {
            try
            {
                var sql = "SELECT pedl_num, pedl_lin, pedl_fec, pedl_cli, pedl_art, pedl_cld, pedl_cld_des, pedl_unibar, pedl_rut, pedl_sem, pedl_sem_des, pedl_fecent, pedl_uni, kil_teor, pedl_uniser, kilser_teor, uni_pdte, kil_teor_pdte, uni_reser, kil_teor_reser FROM ferromallas.[DBA].VW_GPx_PEDIDOS;";

                return EjecutarConsulta(sql, "VW_GPx_PEDIDOS");
            }
            catch (Exception ex)
            {
                throw new Exception("Error general en consulta a la BD de GESAG - VW_GPx_PEDIDOS " + ex.Message, ex);
            }
        }

        public DataTable Consulta_VW_GPx_STOCK()
        {
            try
            {
                var sql = "SELECT paqf_art, artf_nom, paqf_maq, maq_nom, paqf_tur, paqf_ofbg, paqf_id, paqf_num, paqf_fec, paqf_unibar, paqf_kil, kil_teor, paqf_ped, paqf_pedlin, tipo_stock_id, tipo_stock_des, paqf_alb FROM ferromallas.[DBA].VW_GPx_STOCK;";

                return EjecutarConsulta(sql, "VW_GPx_STOCK");
            }
            catch (Exception ex)
            {
                throw new Exception("Error general en consulta a la BD de GESAG - VW_GPx_STOCK " + ex.Message, ex);
            }
        }
    }
}
