using ActualizarCatalogosSapToSgppTAKS.Produccion;
using CargaDatosMaestrosGesagToBlFerromallasTASK.CRUD;
using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.MSSqlServer;
using Serilog.Sinks.SystemConsole.Themes;
using System.Collections.ObjectModel;
using System.Data;


internal class Program
{
    static ActualizarCatalogosSapToSgppTAKS.Produccion.DatProduccion datProduccion = new ActualizarCatalogosSapToSgppTAKS.Produccion.DatProduccion();
    static CrudRepository crudRepository = new CrudRepository();
    static int defaultPeriodo = 0;
    static int parametroConstanteFecha = 0;
    static bool conciliacionSimular = false;
    static void Main(string[] args)
    {
        Console.Title = "GESAG - Importacion de Datos GESAG to BL_Ferromallas-";



        try
        {

             var exePath = AppContext.BaseDirectory;

            var Config = new ConfigurationBuilder()
                .SetBasePath(exePath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            string rutaLog = Config?["Logging:Path"] ?? Path.Combine(AppContext.BaseDirectory, "logs");
            string cnn = Config?["sqlConn:ConnectionString"] ?? "CandeNoValida";
            defaultPeriodo = int.Parse(Config?["Monitor:PeriodoDefault"] ?? "5");

            parametroConstanteFecha = int.Parse(Config?["Monitor:ParametroConstanteFecha"] ?? "3");

            // true: la conciliación solo informa en el log, no modifica ControlProduccionPT.
            conciliacionSimular = bool.Parse(Config?["Conciliacion:Simular"] ?? "false");


            // Colegas esto Bloque es para congirar Serilog y que los logs se guarden en SQL Server solo hacerlo una vez al inicio de la aplicacion

            #region SerilogConfiguracion


            // dejo el script de la tabla esto se crea una vez por Base de datos 



            //CREATE TABLE[dbo].[LogsApp] (
            //Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,

            //[Message] varchar(MAX) NULL,
            //[MessageTemplate] varchar(MAX) NULL,
            //[Level] varchar(128) NULL,
            //[TimeStamp] DATETIME NOT NULL,
            //[Exception] varchar(MAX) NULL,
            //[LogEvent] varchar(MAX) NULL,
            //[Sistema] varchar(50) NULL
            //);


            // Opciones del sink
            var sinkOptions = new MSSqlServerSinkOptions
            {
                TableName = "LogsApp",
                AutoCreateSqlTable = false
            };

            // Configurar columnas adicionales
            var columnOptions = new ColumnOptions();
            columnOptions.Store.Remove(StandardColumn.Properties);
            columnOptions.Store.Add(StandardColumn.LogEvent);

            // Agregar columna personalizada "Sistema"
            columnOptions.AdditionalColumns = new Collection<SqlColumn> { new SqlColumn { ColumnName = "Sistema", DataType = SqlDbType.NVarChar, DataLength = 50 } };

            // Configurar Serilog con la nueva interfaz para guardar en Base  de datos 

            // esto ya nomas es vanidad pero me gusto como queda los colores

            var theme = new AnsiConsoleTheme(new Dictionary<ConsoleThemeStyle, string>
            {
                [ConsoleThemeStyle.Text] = "\x1b[37m",        // Blanco
                [ConsoleThemeStyle.SecondaryText] = "\x1b[36m", // Cyan
                [ConsoleThemeStyle.TertiaryText] = "\x1b[90m",  // Gris
                [ConsoleThemeStyle.Invalid] = "\x1b[33m",    // Amarillo
                [ConsoleThemeStyle.Null] = "\x1b[35m",       // Magenta
                [ConsoleThemeStyle.Name] = "\x1b[36m",       // Cyan
                [ConsoleThemeStyle.String] = "\x1b[32m",     // Verde
                [ConsoleThemeStyle.Number] = "\x1b[33m",     // Amarillo
                [ConsoleThemeStyle.Boolean] = "\x1b[33m",    // Amarillo
                [ConsoleThemeStyle.Scalar] = "\x1b[33m",     // Amarillo
                [ConsoleThemeStyle.LevelInformation] = "\x1b[33m", // Info → Amarillo
                [ConsoleThemeStyle.LevelWarning] = "\x1b[38;5;208m", // Warning → Naranja
                [ConsoleThemeStyle.LevelError] = "\x1b[31m", // Error → Rojo
                [ConsoleThemeStyle.LevelFatal] = "\x1b[41m\x1b[97m" // Fatal → Fondo rojo, texto blanco
            });



            // configuracion para guiardar log en Base de datos SQL Server


            //Log.Logger = new LoggerConfiguration()
            //    .MinimumLevel.Information()
            //    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            //    .MinimumLevel.Override("System", LogEventLevel.Warning)
            //    .Enrich.WithProperty("Sistema", "CargaControlProducion")   // OJO!!! Cambiar esto por el nombre del sistema nunca repetir !!!!!
            //    .WriteTo.Console(theme: theme)
            //    .WriteTo.MSSqlServer(
            //        connectionString: cnn,
            //        sinkOptions: sinkOptions,
            //        columnOptions: columnOptions
            //    )
            //    .CreateLogger();



            // configuracion para guiardar log en archivo




            Log.Logger = new LoggerConfiguration()
               .MinimumLevel.Information()
               .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
               .MinimumLevel.Override("System", LogEventLevel.Warning)
               .Enrich.WithProperty("Sistema", "CargaDatosSolicitudesTrasladoSAP")   // OJO!!! Cambiar esto por el nombre del sistema nunca repetir !!!!!
               .WriteTo.Console(theme: theme)
               .WriteTo.File(
                   Path.Combine(rutaLog, "Log_.txt"),
                   rollingInterval: RollingInterval.Day)
               .CreateLogger();



            #endregion

            Log.Information("Importacion de Datos GESAG to BL_Ferromallas");
            Log.Information("Consulta el contenido de las vistas VW_GPx en la BD ferromallas  para el sistema  BL_Ferromallas");
            Log.Information("Concilia las ornde de fab de PT de GESAC a Control PT  BD ferromallas ");
            Log.Information("V1.2 by VH"); 
            Log.Information("StartAPP");


            var constanteSistema= crudRepository.ConsultaCatConstantesSistemaAsync(CONid: parametroConstanteFecha).FirstOrDefault();

            var procesos = new (string Nombre, Func<ResultadoProceso> Ejecutar)[]
                {
                    // BASE (sin dependencias)
                    ("CARGAS", () => datProduccion.Actualizar_VW_GPx_CARGAS()),
                    ("CLIENTES", () => datProduccion.Actualizar_VW_GPx_CLIENTES()),
                    ("COMERCIALES", () => datProduccion.Actualizar_VW_GPx_COMERCIALES()),
                   // ("Maquinas", () => datProduccion.Actualizar_VW_GPx_Maquinas()),
                    ("MATERIALES", () => datProduccion.Actualizar_VW_GPx_MATERIALES()),
                    ("ORDENES", () => datProduccion.Actualizar_VW_GPx_ORDENES()),
                    ("PEDIDOS", () => datProduccion.Actualizar_VW_GPx_PEDIDOS()),
                    ("STOCK", () => datProduccion.Actualizar_VW_GPx_STOCK()),


                };

            var resultados = new Dictionary<string, ResultadoProceso>();

            foreach (var proceso in procesos)
            {
                var r = proceso.Ejecutar();
                resultados[proceso.Nombre] = r;

                Log.Information(
                    "{Proceso} => Ok:{Ok} Msg:{Mensaje} GESAG:{RegistrosGESAG} Upd:{Actualizados} Ins:{Insertados} Del:{Eliminados}",
                    proceso.Nombre, r.Ok, r.Mensaje, r.RegistrosGESAG, r.Actualizados, r.Insertados, r.Eliminados);
            }

            // Conciliación GESAG_ORDENES -> ControlProduccionPT. Va al final porque usa ORDENES,
            // MATERIALES, PEDIDOS y CLIENTES recién cargados. Si la carga de ORDENES falla no se concilia.
            if (resultados.TryGetValue("ORDENES", out var resultadoOrdenes) && resultadoOrdenes.Ok)
            {
                var rc = datProduccion.ConciliarOrdenesGESAG(conciliacionSimular);

                Log.Information(
                    "{Proceso} => Ok:{Ok} Msg:{Mensaje} Registros:{Registros} Upd:{Actualizados} Ins:{Insertados}",
                    "CONCILIACION_ORDENES", rc.Ok, rc.Mensaje, rc.RegistrosGESAG, rc.Actualizados, rc.Insertados);
            }
            else
            {
                Log.Warning("CONCILIACION_ORDENES => no se ejecuta: la carga de ORDENES no terminó correctamente.");
            }




            Log.Information("EndAPP");


            if (constanteSistema != null)
            {
                constanteSistema.CONvalor = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                constanteSistema.CONfechaUltimoCambio = DateTime.Now;
                constanteSistema.CONusuarioModifico = "Tarea GPX";
                crudRepository.ActualizarCatConstantesSistema(constanteSistema);
            }

     
            datProduccion.RegistrarEjecucion(defaultPeriodo);


        }
        catch (Exception ex)
        {
            Log.Error(ex, "Rayos Error !");
            datProduccion.RegistrarEjecucion(defaultPeriodo, ex.Message);
            throw;
        }
        finally
        {
            Log.CloseAndFlush();
        }

    }
}