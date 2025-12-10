using System;

#nullable disable
namespace ClinicaVitaliAPI.Models
{
    public class Cita
    {
        public string Id { get; set; }
        public string IdPaciente { get; set; }
        public string IdMedico { get; set; }
        public DateTime Fecha { get; set; }
        public string Hora { get; set; }
        public string Especialidad { get; set; }
        public string Estado { get; set; }   // Pendiente, Confirmada, Cancelada, Finalizada
        public string Motivo { get; set; }
    }
}


