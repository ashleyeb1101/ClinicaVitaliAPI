using System.Text.Json;

#nullable disable
namespace ClinicaVitaliAPI.Services
{
    public class JsonStorageService<T>
    {
        private readonly string _path;

        public JsonStorageService(string path)
        {
            _path = path;

            // Si el archivo no existe, lo crea con []
            if (!File.Exists(_path))
            {
                var folder = Path.GetDirectoryName(_path);
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                File.WriteAllText(_path, "[]");
            }
        }

        public List<T> GetAll()
        {
            var json = File.ReadAllText(_path);
            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }

        public void SaveAll(List<T> data)
        {
            var json = JsonSerializer.Serialize(
                data,
                new JsonSerializerOptions { WriteIndented = true }
            );

            File.WriteAllText(_path, json);
        }
    }
}

