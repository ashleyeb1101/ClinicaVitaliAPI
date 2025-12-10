using ClinicaVitaliAPI.Models;
using ClinicaVitaliAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVitaliAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CitasController : ControllerBase
{
    private readonly string filePath = "Data/citas.json";
    private readonly JsonStorageService<Cita> storage;

    public CitasController()
    {
        storage = new JsonStorageService<Cita>(filePath);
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
    public IActionResult Post([FromBody] Cita cita)
    {
        var data = storage.GetAll();
        cita.Id = Guid.NewGuid().ToString();

        data.Add(cita);
        storage.SaveAll(data);

        return Ok(cita);
    }

    [HttpPut("{id}")]
    public IActionResult Put(string id, [FromBody] Cita cita)
    {
        var data = storage.GetAll();
        var existing = data.FirstOrDefault(x => x.Id == id);

        if (existing == null)
            return NotFound();

        foreach (var prop in typeof(Cita).GetProperties())
        {
            var value = prop.GetValue(cita);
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

        return Ok("Cita eliminada");
    }
}
