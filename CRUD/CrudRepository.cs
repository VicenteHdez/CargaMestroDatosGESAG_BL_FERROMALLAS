using CargaDatosMaestrosGesagToBlFerromallasTASK.ORM;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CargaDatosMaestrosGesagToBlFerromallasTASK.CRUD;

public class CrudRepository
{
    private readonly string cnn;
    public CrudRepository()
    {
        var Config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        string connectionString = Config?["sqlConn:ConnectionString"] ?? "CandeNoValida";

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("La cadena de conexión a GESAG no puede estar vacía.", nameof(connectionString));

        cnn = connectionString;

    }


    #region Cat_ConstantesSistema

    public List<Cat_ConstantesSistema> ConsultaCatConstantesSistemaAsync(int? CONid = null)
    {
        try
        {
            using var db = new SqlConnection(cnn);
            return (db.Query<Cat_ConstantesSistema>(
                "sp_CRUD_Cat_ConstantesSistema_Select",
                new { CONid },
                commandType: CommandType.StoredProcedure)).AsList();
        }
        catch (Exception ex)
        {
            throw new Exception("Error al ejecutar sp_CRUD_Cat_ConstantesSistema_Select, detalle: \n" + ex.Message, ex);
        }
    }

    public bool AltaCatConstantesSistema(Cat_ConstantesSistema values)
    {
        try
        {
            using var db = new SqlConnection(cnn);
            var registro = db.QuerySingle<Cat_ConstantesSistema>(
                "sp_CRUD_Cat_ConstantesSistema_Insert",
                ParametrosCatConstantesSistema(values, incluirId: false),
                commandType: CommandType.StoredProcedure);

            CopiarPropiedades(registro, values);
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al ejecutar sp_CRUD_Cat_ConstantesSistema_Insert, detalle: \n" + ex.Message, ex);
        }
    }

    public bool ActualizarCatConstantesSistema(Cat_ConstantesSistema values)
    {
        try
        {
            using var db = new SqlConnection(cnn);
            var registro = db.QuerySingle<Cat_ConstantesSistema>(
                "sp_CRUD_Cat_ConstantesSistema_Update",
                ParametrosCatConstantesSistema(values, incluirId: true),
                commandType: CommandType.StoredProcedure);

            CopiarPropiedades(registro, values);
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al ejecutar sp_CRUD_Cat_ConstantesSistema_Update, detalle: \n" + ex.Message, ex);
        }
    }

    public bool EliminarCatConstantesSistema(int CONid)
    {
        try
        {
            using var db = new SqlConnection(cnn);
            db.Execute(
                "sp_CRUD_Cat_ConstantesSistema_Delete",
                new { CONid },
                commandType: CommandType.StoredProcedure);
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al ejecutar sp_CRUD_Cat_ConstantesSistema_Delete, detalle: \n" + ex.Message, ex);
        }
    }

    private static DynamicParameters ParametrosCatConstantesSistema(Cat_ConstantesSistema values, bool incluirId)
    {
        var p = new DynamicParameters();
        if (incluirId)
            p.Add("CONid", values.CONid, DbType.Int32);
        p.Add("CONnombre", values.CONnombre, DbType.AnsiString, size: 250);
        p.Add("CONvalor", values.CONvalor, DbType.AnsiString, size: 250);
        p.Add("CONobservaciones", values.CONobservaciones, DbType.AnsiString, size: 500);
        p.Add("CONfechaUltimoCambio", values.CONfechaUltimoCambio, DbType.DateTime);
        p.Add("CONusuarioModifico", values.CONusuarioModifico, DbType.AnsiString, size: 200);
        return p;
    }

    #endregion



    private static void CopiarPropiedades<T>(T origen, T destino)
    {
        if (origen == null || destino == null)
        {
            return;
        }

        var propiedades = typeof(T).GetProperties();
        foreach (var propiedad in propiedades)
        {
            if (propiedad.CanRead && propiedad.CanWrite)
            {
                propiedad.SetValue(destino, propiedad.GetValue(origen));
            }
        }
    }


}
