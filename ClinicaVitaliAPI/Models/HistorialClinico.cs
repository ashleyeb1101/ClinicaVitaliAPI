using System;

#nullable disable
namespace ClinicaVitaliAPI.Models
{
    public class HistorialClinico
    {
        public string Id { get; set; }
        public string IdPaciente { get; set; }
        public DateTime Fecha { get; set; }
        public string Diagnostico { get; set; }
        public string Tratamiento { get; set; }
        public string Observaciones { get; set; }
        public string MedicoEncargado { get; set; }
    }
}

