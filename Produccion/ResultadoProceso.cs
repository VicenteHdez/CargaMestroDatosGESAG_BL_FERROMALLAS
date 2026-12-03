using System;
using System.Collections.Generic;
using System.Text;

namespace ActualizarCatalogosSapToSgppTAKS.Produccion
{
    public class ResultadoProceso
    {
        public bool Ok { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public int Actualizados { get; set; }
        public int Insertados { get; set; }
        public int Eliminados { get; set; }
        public int RegistrosGESAG { get; set; }
    }
}