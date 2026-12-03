/* =====================================================================================
   Carga GESAG (Sybase) -> GP_FERRO
   Store procedures de carga completa: se BORRA todo el contenido de la tabla destino
   y se INSERTA lo recibido en @JsDatosParametro (DataTable serializado con Newtonsoft).

   - Se usa DELETE porque no hay permisos de TRUNCATE.
   - DELETE + INSERT dentro de una transaccion: si falla el INSERT, la tabla conserva
     los datos anteriores.
   - Las fechas se leen como DATETIME2 para aceptar hasta 7 decimales en los segundos
     (formato ISO de Newtonsoft) y se convierten implicitamente a DATETIME.
   - Resultado: Mensaje, Actualizados, Insertados, Eliminados (lo lee DatProduccion).

   Base de datos: GP_FERRO
   ===================================================================================== */

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* -------------------------------------------------------------------------------------
   GESAG_CARGAS
   ------------------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE [dbo].[sp_GESAG_Actualizar_VW_GPx_CARGAS]
    @JsDatosParametro NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Actualizados INT = 0, @Insertados INT = 0, @Eliminados INT = 0;

    BEGIN TRANSACTION;

    DELETE FROM dbo.GESAG_CARGAS; -- se usa DELETE porque no hay permisos de TRUNCATE
    SET @Eliminados = @@ROWCOUNT;

    INSERT INTO dbo.GESAG_CARGAS
        (notl_art, notl_nom, notl_num, notl_lin, notl_fec, pedl_cld, pedl_cld_des, notl_uni, kil_teor,
         uni_carg, kil_teor_carg, art_cambiado, uni_pdte, kil_teor_pdte, notl_ped, notl_pedlin, albl_num,
         num_alb, estado_carga_id, estado_carga_des, notl_estado, trans_estado, trans_estado_des)
    SELECT notl_art, notl_nom, notl_num, notl_lin, notl_fec, pedl_cld, pedl_cld_des, notl_uni, kil_teor,
           uni_carg, kil_teor_carg, art_cambiado, uni_pdte, kil_teor_pdte, notl_ped, notl_pedlin, albl_num,
           num_alb, estado_carga_id, estado_carga_des, notl_estado, trans_estado, trans_estado_des
    FROM OPENJSON(@JsDatosParametro)
    WITH
    (
        notl_art          DECIMAL(10,0)  '$.notl_art',
        notl_nom          NVARCHAR(50)   '$.notl_nom',
        notl_num          INT            '$.notl_num',
        notl_lin          INT            '$.notl_lin',
        notl_fec          DATETIME2      '$.notl_fec',
        pedl_cld          INT            '$.pedl_cld',
        pedl_cld_des      NVARCHAR(8)    '$.pedl_cld_des',
        notl_uni          DECIMAL(18,2)  '$.notl_uni',
        kil_teor          DECIMAL(18,2)  '$.kil_teor',
        uni_carg          DECIMAL(18,2)  '$.uni_carg',
        kil_teor_carg     DECIMAL(18,2)  '$.kil_teor_carg',
        art_cambiado      SMALLINT       '$.art_cambiado',
        uni_pdte          DECIMAL(18,2)  '$.uni_pdte',
        kil_teor_pdte     DECIMAL(18,2)  '$.kil_teor_pdte',
        notl_ped          INT            '$.notl_ped',
        notl_pedlin       INT            '$.notl_pedlin',
        albl_num          INT            '$.albl_num',
        num_alb           INT            '$.num_alb',
        estado_carga_id   SMALLINT       '$.estado_carga_id',
        estado_carga_des  NVARCHAR(9)    '$.estado_carga_des',
        notl_estado       TINYINT        '$.notl_estado',
        trans_estado      TINYINT        '$.trans_estado',
        trans_estado_des  NVARCHAR(45)   '$.trans_estado_des'
    );
    SET @Insertados = @@ROWCOUNT;

    COMMIT TRANSACTION;

    SELECT N'GESAG_CARGAS cargada correctamente.' AS Mensaje,
           @Actualizados AS Actualizados, @Insertados AS Insertados, @Eliminados AS Eliminados;
END
GO

/* -------------------------------------------------------------------------------------
   GESAG_CLIENTES
   ------------------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE [dbo].[sp_GESAG_Actualizar_VW_GPx_CLIENTES]
    @JsDatosParametro NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Actualizados INT = 0, @Insertados INT = 0, @Eliminados INT = 0;

    BEGIN TRANSACTION;

    DELETE FROM dbo.GESAG_CLIENTES; -- se usa DELETE porque no hay permisos de TRUNCATE
    SET @Eliminados = @@ROWCOUNT;

    INSERT INTO dbo.GESAG_CLIENTES
        (cli_key, cli_nom, cli_dir, cli_cp, cli_pob, cli_pro, prov_nom, cli_pais, pais_ab1, pais_nom, cli_sit)
    SELECT cli_key, cli_nom, cli_dir, cli_cp, cli_pob, cli_pro, prov_nom, cli_pais, pais_ab1, pais_nom, cli_sit
    FROM OPENJSON(@JsDatosParametro)
    WITH
    (
        cli_key   INT           '$.cli_key',
        cli_nom   NVARCHAR(50)  '$.cli_nom',
        cli_dir   NVARCHAR(40)  '$.cli_dir',
        cli_cp    INT           '$.cli_cp',
        cli_pob   NVARCHAR(40)  '$.cli_pob',
        cli_pro   SMALLINT      '$.cli_pro',
        prov_nom  NVARCHAR(40)  '$.prov_nom',
        cli_pais  SMALLINT      '$.cli_pais',
        pais_ab1  NVARCHAR(2)   '$.pais_ab1',
        pais_nom  NVARCHAR(40)  '$.pais_nom',
        cli_sit   TINYINT       '$.cli_sit'
    );
    SET @Insertados = @@ROWCOUNT;

    COMMIT TRANSACTION;

    SELECT N'GESAG_CLIENTES cargada correctamente.' AS Mensaje,
           @Actualizados AS Actualizados, @Insertados AS Insertados, @Eliminados AS Eliminados;
END
GO

/* -------------------------------------------------------------------------------------
   GESAG_COMERCIALES
   ------------------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE [dbo].[sp_GESAG_Actualizar_VW_GPx_COMERCIALES]
    @JsDatosParametro NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Actualizados INT = 0, @Insertados INT = 0, @Eliminados INT = 0;

    BEGIN TRANSACTION;

    DELETE FROM dbo.GESAG_COMERCIALES; -- se usa DELETE porque no hay permisos de TRUNCATE
    SET @Eliminados = @@ROWCOUNT;

    INSERT INTO dbo.GESAG_COMERCIALES (rut_key, rut_nom, vend_key, vend_nom)
    SELECT rut_key, rut_nom, vend_key, ISNULL(vend_nom, N'')   -- vend_nom es NOT NULL en destino
    FROM OPENJSON(@JsDatosParametro)
    WITH
    (
        rut_key   INT           '$.rut_key',
        rut_nom   NVARCHAR(50)  '$.rut_nom',
        vend_key  SMALLINT      '$.vend_key',
        vend_nom  NVARCHAR(30)  '$.vend_nom'
    );
    SET @Insertados = @@ROWCOUNT;

    COMMIT TRANSACTION;

    SELECT N'GESAG_COMERCIALES cargada correctamente.' AS Mensaje,
           @Actualizados AS Actualizados, @Insertados AS Insertados, @Eliminados AS Eliminados;
END
GO

/* -------------------------------------------------------------------------------------
   GESAG_MATERIALES
   Nota: la vista origen trae artf_sep_long y artf_sep_trans, que no existen en la
   tabla destino; se ignoran.
   ------------------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE [dbo].[sp_GESAG_Actualizar_VW_GPx_MATERIALES]
    @JsDatosParametro NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Actualizados INT = 0, @Insertados INT = 0, @Eliminados INT = 0;

    BEGIN TRANSACTION;

    DELETE FROM dbo.GESAG_MATERIALES; -- se usa DELETE porque no hay permisos de TRUNCATE
    SET @Eliminados = @@ROWCOUNT;

    INSERT INTO dbo.GESAG_MATERIALES
        (artf_key, artf_nom, artf_unibar, artf_dim_1, artf_dim_2, artf_kil, artf_esp, artf_kilmet, artf_des,
         artf_sapcod, artf_sapcodres, artf_sapuni, artf_fam, artf_sapalm, artf_tipo, artf_numvar_long,
         artf_numvar_trans, artf_sit, artf_tipresiduo, artf_clase, artf_bloventa, artf_estrategia,
         artf_art_tref, artf_art_alam, tipo_material)
    SELECT artf_key, artf_nom, artf_unibar, artf_dim_1, artf_dim_2, artf_kil, artf_esp, artf_kilmet, artf_des,
           artf_sapcod, artf_sapcodres, artf_sapuni, artf_fam, artf_sapalm, artf_tipo, artf_numvar_long,
           artf_numvar_trans, artf_sit, artf_tipresiduo, artf_clase, artf_bloventa, artf_estrategia,
           artf_art_tref, artf_art_alam, tipo_material
    FROM OPENJSON(@JsDatosParametro)
    WITH
    (
        artf_key           DECIMAL(10,0)  '$.artf_key',
        artf_nom           NVARCHAR(60)   '$.artf_nom',
        artf_unibar        SMALLINT       '$.artf_unibar',
        artf_dim_1         DECIMAL(18,2)  '$.artf_dim_1',
        artf_dim_2         DECIMAL(18,2)  '$.artf_dim_2',
        artf_kil           INT            '$.artf_kil',
        artf_esp           DECIMAL(18,2)  '$.artf_esp',
        artf_kilmet        DECIMAL(18,2)  '$.artf_kilmet',
        artf_des           DECIMAL(18,2)  '$.artf_des',
        artf_sapcod        NVARCHAR(18)   '$.artf_sapcod',
        artf_sapcodres     NVARCHAR(18)   '$.artf_sapcodres',
        artf_sapuni        NVARCHAR(3)    '$.artf_sapuni',
        artf_fam           NVARCHAR(20)   '$.artf_fam',
        artf_sapalm        NVARCHAR(4)    '$.artf_sapalm',
        artf_tipo          TINYINT        '$.artf_tipo',
        artf_numvar_long   DECIMAL(18,2)  '$.artf_numvar_long',
        artf_numvar_trans  DECIMAL(18,2)  '$.artf_numvar_trans',
        artf_sit           TINYINT        '$.artf_sit',
        artf_tipresiduo    SMALLINT       '$.artf_tipresiduo',
        artf_clase         SMALLINT       '$.artf_clase',
        artf_bloventa      BIT            '$.artf_bloventa',
        artf_estrategia    NVARCHAR(3)    '$.artf_estrategia',
        artf_art_tref      DECIMAL(10,0)  '$.artf_art_tref',
        artf_art_alam      DECIMAL(10,0)  '$.artf_art_alam',
        tipo_material      NVARCHAR(20)   '$.tipo_material'
    );
    SET @Insertados = @@ROWCOUNT;

    COMMIT TRANSACTION;

    SELECT N'GESAG_MATERIALES cargada correctamente.' AS Mensaje,
           @Actualizados AS Actualizados, @Insertados AS Insertados, @Eliminados AS Eliminados;
END
GO

/* -------------------------------------------------------------------------------------
   GESAG_ORDENES
   ------------------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE [dbo].[sp_GESAG_Actualizar_VW_GPx_ORDENES]
    @JsDatosParametro NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Actualizados INT = 0, @Insertados INT = 0, @Eliminados INT = 0;

    BEGIN TRANSACTION;

    DELETE FROM dbo.GESAG_ORDENES; -- se usa DELETE porque no hay permisos de TRUNCATE
    SET @Eliminados = @@ROWCOUNT;

    INSERT INTO dbo.GESAG_ORDENES
        (ofbg_key, ofbg_fecini, ofbg_sit, ofbg_sit_des, ofbg_maq, maq_nom, ofbg_cli, ofbg_nomcli, destino,
         ofbg_ped, ofbg_linped, ofbg_art, artf_nom, ofbg_tkil, ofbg_tpaq, ofbg_rkil, ofbg_rpaq, kil_pdte,
         paq_pdte, ofbg_emp)
    SELECT ofbg_key, ofbg_fecini, ofbg_sit, ofbg_sit_des, ofbg_maq, maq_nom, ofbg_cli, ofbg_nomcli, destino,
           ofbg_ped, ofbg_linped, ofbg_art, artf_nom, ofbg_tkil, ofbg_tpaq, ofbg_rkil, ofbg_rpaq, kil_pdte,
           paq_pdte, ofbg_emp
    FROM OPENJSON(@JsDatosParametro)
    WITH
    (
        ofbg_key      INT            '$.ofbg_key',
        ofbg_fecini   DATETIME2      '$.ofbg_fecini',
        ofbg_sit      TINYINT        '$.ofbg_sit',
        ofbg_sit_des  NVARCHAR(45)   '$.ofbg_sit_des',
        ofbg_maq      TINYINT        '$.ofbg_maq',
        maq_nom       NVARCHAR(30)   '$.maq_nom',
        ofbg_cli      INT            '$.ofbg_cli',
        ofbg_nomcli   NVARCHAR(40)   '$.ofbg_nomcli',
        destino       NVARCHAR(7)    '$.destino',
        ofbg_ped      NVARCHAR(10)   '$.ofbg_ped',
        ofbg_linped   SMALLINT       '$.ofbg_linped',
        ofbg_art      DECIMAL(10,0)  '$.ofbg_art',
        artf_nom      NVARCHAR(60)   '$.artf_nom',
        ofbg_tkil     DECIMAL(18,2)  '$.ofbg_tkil',
        ofbg_tpaq     DECIMAL(18,2)  '$.ofbg_tpaq',
        ofbg_rkil     DECIMAL(18,2)  '$.ofbg_rkil',
        ofbg_rpaq     DECIMAL(18,2)  '$.ofbg_rpaq',
        kil_pdte      DECIMAL(18,2)  '$.kil_pdte',
        paq_pdte      DECIMAL(18,2)  '$.paq_pdte',
        ofbg_emp      TINYINT        '$.ofbg_emp'
    );
    SET @Insertados = @@ROWCOUNT;

    COMMIT TRANSACTION;

    SELECT N'GESAG_ORDENES cargada correctamente.' AS Mensaje,
           @Actualizados AS Actualizados, @Insertados AS Insertados, @Eliminados AS Eliminados;
END
GO

/* -------------------------------------------------------------------------------------
   GESAG_PEDIDOS
   Nota: la vista origen devuelve pedl_uniser; en la tabla destino la columna se llama
   pedl_unireser. Se mapea pedl_uniser -> pedl_unireser.
   ------------------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE [dbo].[sp_GESAG_Actualizar_VW_GPx_PEDIDOS]
    @JsDatosParametro NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Actualizados INT = 0, @Insertados INT = 0, @Eliminados INT = 0;

    BEGIN TRANSACTION;

    DELETE FROM dbo.GESAG_PEDIDOS; -- se usa DELETE porque no hay permisos de TRUNCATE
    SET @Eliminados = @@ROWCOUNT;

    INSERT INTO dbo.GESAG_PEDIDOS
        (pedl_num, pedl_lin, pedl_fec, pedl_cli, pedl_art, pedl_cld, pedl_cld_des, pedl_unibar, pedl_rut,
         pedl_sem, pedl_sem_des, pedl_fecent, pedl_uni, kil_teor, pedl_unireser, kilser_teor, uni_pdte,
         kil_teor_pdte, uni_reser, kil_teor_reser)
    SELECT pedl_num, pedl_lin, pedl_fec, pedl_cli, pedl_art, pedl_cld, pedl_cld_des, pedl_unibar, pedl_rut,
           pedl_sem, pedl_sem_des, pedl_fecent, pedl_uni, kil_teor, pedl_uniser, kilser_teor, uni_pdte,
           kil_teor_pdte, ISNULL(uni_reser, 0), ISNULL(kil_teor_reser, 0)   -- NOT NULL en destino
    FROM OPENJSON(@JsDatosParametro)
    WITH
    (
        pedl_num        INT            '$.pedl_num',
        pedl_lin        INT            '$.pedl_lin',
        pedl_fec        DATETIME2      '$.pedl_fec',
        pedl_cli        INT            '$.pedl_cli',
        pedl_art        DECIMAL(10,0)  '$.pedl_art',
        pedl_cld        INT            '$.pedl_cld',
        pedl_cld_des    NVARCHAR(8)    '$.pedl_cld_des',
        pedl_unibar     INT            '$.pedl_unibar',
        pedl_rut        INT            '$.pedl_rut',
        pedl_sem        TINYINT        '$.pedl_sem',
        pedl_sem_des    NVARCHAR(15)   '$.pedl_sem_des',
        pedl_fecent     DATETIME2      '$.pedl_fecent',
        pedl_uni        DECIMAL(18,2)  '$.pedl_uni',
        kil_teor        DECIMAL(18,2)  '$.kil_teor',
        pedl_uniser     DECIMAL(18,2)  '$.pedl_uniser',
        kilser_teor     DECIMAL(18,2)  '$.kilser_teor',
        uni_pdte        DECIMAL(18,2)  '$.uni_pdte',
        kil_teor_pdte   DECIMAL(18,2)  '$.kil_teor_pdte',
        uni_reser       INT            '$.uni_reser',
        kil_teor_reser  DECIMAL(18,2)  '$.kil_teor_reser'
    );
    SET @Insertados = @@ROWCOUNT;

    COMMIT TRANSACTION;

    SELECT N'GESAG_PEDIDOS cargada correctamente.' AS Mensaje,
           @Actualizados AS Actualizados, @Insertados AS Insertados, @Eliminados AS Eliminados;
END
GO

/* -------------------------------------------------------------------------------------
   GESAG_STOCK
   ------------------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE [dbo].[sp_GESAG_Actualizar_VW_GPx_STOCK]
    @JsDatosParametro NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Actualizados INT = 0, @Insertados INT = 0, @Eliminados INT = 0;

    BEGIN TRANSACTION;

    DELETE FROM dbo.GESAG_STOCK; -- se usa DELETE porque no hay permisos de TRUNCATE
    SET @Eliminados = @@ROWCOUNT;

    INSERT INTO dbo.GESAG_STOCK
        (paqf_art, artf_nom, paqf_maq, maq_nom, paqf_tur, paqf_ofbg, paqf_id, paqf_num, paqf_fec, paqf_unibar,
         paqf_kil, kil_teor, paqf_ped, paqf_pedlin, tipo_stock_id, tipo_stock_des, paqf_alb)
    SELECT paqf_art, artf_nom, paqf_maq, maq_nom, paqf_tur, paqf_ofbg, paqf_id, paqf_num, paqf_fec, paqf_unibar,
           paqf_kil, kil_teor, paqf_ped, paqf_pedlin, tipo_stock_id, tipo_stock_des, paqf_alb
    FROM OPENJSON(@JsDatosParametro)
    WITH
    (
        paqf_art        DECIMAL(10,0)  '$.paqf_art',
        artf_nom        NVARCHAR(60)   '$.artf_nom',
        paqf_maq        TINYINT        '$.paqf_maq',
        maq_nom         NVARCHAR(30)   '$.maq_nom',
        paqf_tur        TINYINT        '$.paqf_tur',
        paqf_ofbg       DECIMAL(10,0)  '$.paqf_ofbg',
        paqf_id         DECIMAL(10,0)  '$.paqf_id',
        paqf_num        INT            '$.paqf_num',
        paqf_fec        DATETIME2      '$.paqf_fec',
        paqf_unibar     INT            '$.paqf_unibar',
        paqf_kil        INT            '$.paqf_kil',
        kil_teor        DECIMAL(18,2)  '$.kil_teor',
        paqf_ped        INT            '$.paqf_ped',
        paqf_pedlin     INT            '$.paqf_pedlin',
        tipo_stock_id   DECIMAL(10,0)  '$.tipo_stock_id',
        tipo_stock_des  NVARCHAR(27)   '$.tipo_stock_des',
        paqf_alb        DECIMAL(10,0)  '$.paqf_alb'
    );
    SET @Insertados = @@ROWCOUNT;

    COMMIT TRANSACTION;

    SELECT N'GESAG_STOCK cargada correctamente.' AS Mensaje,
           @Actualizados AS Actualizados, @Insertados AS Insertados, @Eliminados AS Eliminados;
END
GO
