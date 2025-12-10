using System;

#nullable disable
namespace ClinicaVitaliAPI.Models
{
    public class Medico
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public string Cedula { get; set; }
        public string Especialidad { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public int AniosExperiencia { get; set; }
        public string Estado { get; set; }
        public DateTime FechaIngreso { get; set; }
    }
}

