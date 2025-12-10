using ClinicaVitaliAPI.Models;
using ClinicaVitaliAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVitaliAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HistorialController : ControllerBase
{
    private readonly string filePath = "Data/historiales.json";
    private readonly JsonStorageService<HistorialClinico> storage;

    public HistorialController()
    {
        storage = new JsonStorageService<HistorialClinico>(filePath);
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
    public IActionResult Post([FromBody] HistorialClinico hist)
    {
        var data = storage.GetAll();
        hist.Id = Guid.NewGuid().ToString();

        data.Add(hist);
        storage.SaveAll(data);

        return Ok(hist);
    }

    [HttpPut("{id}")]
    public IActionResult Put(string id, [FromBody] HistorialClinico histPartial)
    {
        var data = storage.GetAll();
        var existing = data.FirstOrDefault(x => x.Id == id);

        if (existing == null)
            return NotFound();

        foreach (var prop in typeof(HistorialClinico).GetProperties())
        {
            var value = prop.GetValue(histPartial);
            if (value != null && !string.IsNullOrEmpty(value.ToString()))
                prop.SetValue(existing, value);
        }

        storage.SaveAll(data);
        return Ok(existing);
    }
}

