using LittleLemon.Models;
using System.Text.Json;

namespace LittleLemon.Data
{
    // Simple thread-safe JSON list file repository
    public class FileRepository
    {
        private readonly string _basePath;
        private readonly JsonSerializerOptions _jsonOpts = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public FileRepository()
        {
            _basePath = Path.Combine(Path.Combine(Directory.GetCurrentDirectory(), "App_Data"));
            if (!Directory.Exists(_basePath)) Directory.CreateDirectory(_basePath);
            // Ensure files exist
            EnsureFile("products.json", "[]");
            EnsureFile("customers.json", "[]");
            EnsureFile("reservations.json", "[]");
        }

        private void EnsureFile(string fileName, string defaultContent)
        {
            var f = Path.Combine(_basePath, fileName);
            if (!File.Exists(f))
            {
                File.WriteAllText(f, defaultContent);
            }
        }

        private string PathFor(string file) => Path.Combine(_basePath, file);

        // Generic read
        public List<T> ReadList<T>(string file)
        {
            var path = PathFor(file);
            lock (GetLock(path))
            {
                var json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<List<T>>(json, _jsonOpts) ?? new List<T>();
            }
        }

        // Generic write
        public void WriteList<T>(string file, List<T> data)
        {
            var path = PathFor(file);
            lock (GetLock(path))
            {
                var json = JsonSerializer.Serialize(data, _jsonOpts);
                File.WriteAllText(path, json);
            }
        }

        // Locks per file path (avoid global lock)
        private static readonly Dictionary<string, object> _fileLocks = new();
        private object GetLock(string path)
        {
            lock (_fileLocks)
            {
                if (!_fileLocks.ContainsKey(path))
                    _fileLocks[path] = new object();
                return _fileLocks[path];
            }
        }

        // Domain helpers

        public List<Product> GetProducts() => ReadList<Product>("products.json");
        public void SaveProducts(List<Product> p) => WriteList("products.json", p);

        public List<Customer> GetCustomers() => ReadList<Customer>("customers.json");
        public void SaveCustomers(List<Customer> c) => WriteList("customers.json", c);

        public List<Reservation> GetReservations() => ReadList<Reservation>("reservations.json");
        public void SaveReservations(List<Reservation> r) => WriteList("reservations.json", r);
    }
}
