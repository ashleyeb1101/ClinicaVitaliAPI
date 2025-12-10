using ClinicaVitaliAPI.Models;
using ClinicaVitaliAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVitaliAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicosController : ControllerBase
{
    private readonly string filePath = "Data/medicos.json";
    private readonly JsonStorageService<Medico> storage;

    public MedicosController()
    {
        storage = new JsonStorageService<Medico>(filePath);
    }

    [HttpGet]
    public IActionResult Get() => Ok(storage.GetAll());

    [HttpGet("{id}")]
    public IActionResult GetById(string id)
    {
        var obj = storage.GetAll().FirstOrDefault(x => x.Id == id);
        return obj == null ? NotFound() : Ok(obj);
    }

    [HttpPost]
    public IActionResult Post([FromBody] Medico medico)
    {
        var data = storage.GetAll();
        medico.Id = Guid.NewGuid().ToString();
        medico.FechaIngreso = DateTime.Now;

        data.Add(medico);
        storage.SaveAll(data);

        return Ok(medico);
    }

    [HttpPut("{id}")]
    public IActionResult Put(string id, [FromBody] Medico medicoPartial)
    {
        var data = storage.GetAll();
        var existing = data.FirstOrDefault(x => x.Id == id);
        if (existing == null) return NotFound();

        foreach (var prop in typeof(Medico).GetProperties())
        {
            var value = prop.GetValue(medicoPartial);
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

        return Ok("Médico eliminado");
    }
}

