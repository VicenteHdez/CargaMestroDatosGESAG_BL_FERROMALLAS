using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CargaDatosMaestrosGesagToBlFerromallasTASK.GESAG
{
    public  class DatGesag
    {

        private readonly string cnn = "";

        // esta form de conectar a la base de datos es con el proveedor AnywhereProvider que es para Sybase Anywhere
        // es obsoleta ya que era de .net 4.8
        // protected AnywhereProvider providerFI11 = new AnywhereProvider(ConfigurationManager.ConnectionStrings["ConexionSybaseToFI11"].ConnectionString);

        public DatGesag(string connectionString)
        {
            cnn = connectionString;

            // inicializar el proveedor de AnywhereProvider con la cadena de conexión proporcionada



        }

        public DataTable Consulta_GESAG_CARGAS()
        {
            try
            {
                var dt = new DataTable("ClientesSAP");
                var sql = "SELECT notl_art, notl_nom, notl_num, notl_lin, notl_fec, pedl_cld, pedl_cld_des, notl_uni, kil_teor, uni_carg, kil_teor_carg, art_cambiado, uni_pdte, kil_teor_pdte, notl_ped, notl_pedlin, albl_num, num_alb, estado_carga_id, estado_carga_des, notl_estado, trans_estado, trans_estado_des FROM ferromallas.[DBA].VW_GPx_CARGAS;";

                return dt;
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
                var dt = new DataTable("ClientesSAP");
                var sql = "SELECT cli_key, cli_nom, cli_dir, cli_cp, cli_pob, cli_pro, prov_nom, cli_pais, pais_ab1, pais_nom, cli_sit\r\nFROM ferromallas.[DBA].VW_GPx_CLIENTES;";

                return dt;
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
                var dt = new DataTable("ClientesSAP");
                var sql = "SELECT rut_key, rut_nom, vend_key, vend_nom\r\nFROM ferromallas.[DBA].VW_GPx_COMERCIALES;";

                return dt;
            }

            catch (Exception ex)
            {
                throw new Exception("Error general en consulta a la BD de GESAG - VW_GPx_COMERCIALES " + ex.Message, ex);
            }
        }

        public DataTable VW_GPx_Maquinas()
        {
            try
            {
                var dt = new DataTable("ClientesSAP");
                var sql = "SELECT maq_key, maq_nom, maq_tipo\r\nFROM ferromallas.[DBA].VW_GPx_Maquinas;";

                return dt;
            }

            catch (Exception ex)
            {
                throw new Exception("Error general en consulta a la BD de GESAG - VW_GPx_Maquinas " + ex.Message, ex);
            }
        }

        public DataTable Consulta_VW_GPx_MATERIALESS()
        {
            try
            {
                var dt = new DataTable("ClientesSAP");
                var sql = "SELECT artf_key, artf_nom, artf_unibar, artf_dim_1, artf_dim_2, artf_kil, artf_esp, artf_kilmet, artf_des, artf_sapcod, artf_sapcodres, artf_sapuni, artf_fam, artf_sapalm, artf_tipo, artf_numvar_long, artf_numvar_trans, artf_sit, artf_tipresiduo, artf_clase, artf_bloventa, artf_estrategia, artf_art_tref, artf_art_alam, tipo_material, artf_sep_long, artf_sep_trans FROM ferromallas.[DBA].VW_GPx_MATERIALES;";

                return dt;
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
                var dt = new DataTable("ClientesSAP");
                var sql = "SELECT ofbg_key, ofbg_fecini, ofbg_sit, ofbg_sit_des, ofbg_maq, maq_nom, ofbg_cli, ofbg_nomcli, destino, ofbg_ped, ofbg_linped, ofbg_art, artf_nom, ofbg_tkil, ofbg_tpaq, ofbg_rkil, ofbg_rpaq, kil_pdte, paq_pdte, ofbg_emp FROM ferromallas.[DBA].VW_GPx_ORDENES;";

                return dt;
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
                var dt = new DataTable("ClientesSAP");
                var sql = "SELECT pedl_num, pedl_lin, pedl_fec, pedl_cli, pedl_art, pedl_cld, pedl_cld_des, pedl_unibar, pedl_rut, pedl_sem, pedl_sem_des, pedl_fecent, pedl_uni, kil_teor, pedl_uniser, kilser_teor, uni_pdte, kil_teor_pdte, uni_reser, kil_teor_reser FROM ferromallas.[DBA].VW_GPx_PEDIDOS;";

                return dt;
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
                var dt = new DataTable("ClientesSAP");
                var sql = "SELECT paqf_art, artf_nom, paqf_maq, maq_nom, paqf_tur, paqf_ofbg, paqf_id, paqf_num, paqf_fec, paqf_unibar, paqf_kil, kil_teor, paqf_ped, paqf_pedlin, tipo_stock_id, tipo_stock_des, paqf_alb FROM ferromallas.[DBA].VW_GPx_STOCK;";

                return dt;
            }

            catch (Exception ex)
            {
                throw new Exception("Error general en consulta a la BD de GESAG - VW_GPx_STOCK " + ex.Message, ex);
            }
        }



    }
}
