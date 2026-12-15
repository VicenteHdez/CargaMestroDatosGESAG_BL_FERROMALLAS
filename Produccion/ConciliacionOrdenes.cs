namespace ActualizarCatalogosSapToSgppTAKS.Produccion
{
    /// <summary>
    /// Fila del primer resultado de sp_Produccion_ConciliaGESAGOrdenes: órdenes nuevas de GESAG
    /// (INSERTADA / RECHAZADA / INSERTAR (simulación)).
    /// </summary>
    public class ConciliacionAlta
    {
        public string Accion { get; set; } = string.Empty;
        public int ofbg_key { get; set; }
        public string? SitGesag { get; set; }
        public string? Estatus { get; set; }
        public int IdMaquina { get; set; }
        public string? NombreMaquina { get; set; }
        public decimal OrdenMaquina { get; set; }
        public decimal? ArticuloKey { get; set; }
        public string? NomArticulo { get; set; }
        public string? Estrategia { get; set; }
        public int NumPedido { get; set; }
        public int LinPedido { get; set; }
        public DateTime FechaPedido { get; set; }
        public int IdCliente { get; set; }
        public string? NombreCliente { get; set; }
        public string? OrigenVelocidad { get; set; }
        public decimal? VelocidadArticulo { get; set; }
        public string? UnidadVelocidad { get; set; }
        public int? Rendimiento { get; set; }
        public decimal? TnXh { get; set; }
        public decimal? PlanificadaKg { get; set; }
        public decimal? FabricadaKg { get; set; }
        public decimal? PendienteKg { get; set; }
        public int? PlanificadaPaq { get; set; }
        public int? FabricadaPaq { get; set; }
        public int? PendientePaq { get; set; }
        public DateTime FechaInicioReal { get; set; }
        public string? Motivo { get; set; }
        public string? Avisos { get; set; }

        public bool Rechazada => !string.IsNullOrWhiteSpace(Motivo);
    }

    /// <summary>
    /// Fila del segundo resultado de sp_Produccion_ConciliaGESAGOrdenes: órdenes ya existentes cuyas
    /// cantidades cambian (ACTUALIZADA / OMITIDA / ACTUALIZAR (simulación)).
    /// </summary>
    public class ConciliacionActualizacion
    {
        public string Accion { get; set; } = string.Empty;
        public int ofbg_key { get; set; }
        public string? SitGesag { get; set; }
        public string? Estatus { get; set; }
        public int IdMaquina { get; set; }
        public decimal ArticuloKey { get; set; }
        public decimal? ArticuloGesag { get; set; }
        public decimal AntPlanificadaKg { get; set; }
        public decimal PlanificadaKg { get; set; }
        public decimal AntFabricadaKg { get; set; }
        public decimal FabricadaKg { get; set; }
        public decimal AntPendienteKg { get; set; }
        public decimal PendienteKg { get; set; }
        public int AntPlanificadaPaq { get; set; }
        public int PlanificadaPaq { get; set; }
        public int AntFabricadaPaq { get; set; }
        public int FabricadaPaq { get; set; }
        public int AntPendientePaq { get; set; }
        public int PendientePaq { get; set; }
        public string? Motivo { get; set; }

        public bool Omitida => !string.IsNullOrWhiteSpace(Motivo);
    }
}
