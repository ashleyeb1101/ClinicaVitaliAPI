using ClinicaVitaliAPI.Models;
using ClinicaVitaliAPI.Services;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ClinicaVitaliAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PacientesController : ControllerBase
{
    private readonly string filePath = "Data/pacientes.json";
    private readonly JsonStorageService<Paciente> storage;

    public PacientesController()
    {
        storage = new JsonStorageService<Paciente>(filePath);
    }

    [HttpGet]
    public IActionResult Get() => Ok(storage.GetAll());

    [HttpGet("{id}")]
    public IActionResult GetById(string id)
    {
        var data = storage.GetAll();
        var obj = data.FirstOrDefault(x => x.Id == id);
        return obj == null ? NotFound() : Ok(obj);
    }

    [HttpGet("cedula/{cedula}")]
    public IActionResult GetByCedula(string cedula)
    {
        var data = storage.GetAll();
        var obj = data.FirstOrDefault(x => x.Cedula == cedula);
        return obj == null ? NotFound() : Ok(obj);
    }

    public class PacienteCreateDto
    {
        [Required] public string Nombre { get; set; }
        [Required] public string Cedula { get; set; }
        [Required] public DateTime FechaNacimiento { get; set; }
        public string Genero { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string EstadoClinico { get; set; }
    }

    [HttpPost]
    public IActionResult Post([FromBody] PacienteCreateDto pac)
    {
        var data = storage.GetAll();

        if (data.Any(x => x.Cedula == pac.Cedula))
            return BadRequest("La cédula ya existe");

        var nuevo = new Paciente
        {
            Id = Guid.NewGuid().ToString(),
            Nombre = pac.Nombre,
            Cedula = pac.Cedula,
            FechaNacimiento = pac.FechaNacimiento,
            Genero = pac.Genero,
            Direccion = pac.Direccion,
            Telefono = pac.Telefono,
            Correo = pac.Correo,
            EstadoClinico = pac.EstadoClinico,
            FechaRegistro = DateTime.Now
        };

        data.Add(nuevo);
        storage.SaveAll(data);

        return Ok(nuevo);
    }

    [HttpPut("{id}")]
    public IActionResult Put(string id, [FromBody] Paciente pac)
    {
        var data = storage.GetAll();
        var existing = data.FirstOrDefault(x => x.Id == id);

        if (existing == null)
            return NotFound();

        foreach (var prop in typeof(Paciente).GetProperties())
        {
            var value = prop.GetValue(pac);
            if (value != null && !string.IsNullOrEmpty(value.ToString()))
                prop.SetValue(existing, value);
        }

        storage.SaveAll(data);
        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(string id)
    {
        var data = storage.GetAll();
        var obj = data.FirstOrDefault(x => x.Id == id);

        if (obj == null)
            return NotFound();

        data.Remove(obj);
        storage.SaveAll(data);

        return Ok("Paciente eliminado");
    }
}



