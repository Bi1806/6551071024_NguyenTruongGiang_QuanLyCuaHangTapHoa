using System.Text.Json;
using QuanLyCuaHangTapHoa.Models;

namespace QuanLyCuaHangTapHoa.Services;

public sealed class JsonDataStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly object syncRoot = new();
    private readonly string filePath;

    public JsonDataStore(string? filePath = null)
    {
        this.filePath = filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TapHoaPro",
            "store-data.json");
    }

    public bool FileExists => File.Exists(filePath);

    public StoreData Load()
    {
        lock (syncRoot)
        {
            if (!File.Exists(filePath))
                return new StoreData();

            try
            {
                using FileStream stream = File.OpenRead(filePath);
                return JsonSerializer.Deserialize<StoreData>(stream, SerializerOptions) ?? new StoreData();
            }
            catch (JsonException exception)
            {
                throw new InvalidDataException($"Không thể đọc dữ liệu cửa hàng tại {filePath}.", exception);
            }
        }
    }

    public void Save(StoreData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        lock (syncRoot)
        {
            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            string temporaryPath = filePath + ".tmp";
            try
            {
                using (FileStream stream = new(temporaryPath, FileMode.Create, FileAccess.Write, FileShare.None))
                    JsonSerializer.Serialize(stream, data, SerializerOptions);

                File.Move(temporaryPath, filePath, overwrite: true);
            }
            finally
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
        }
    }
}
