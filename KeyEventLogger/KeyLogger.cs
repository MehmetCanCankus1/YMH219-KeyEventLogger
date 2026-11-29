namespace KeyEventLogger;

/// <summary>
/// Tuş kayıtlarını bellekte tutar ve kaydın açık/kapalı durumunu yönetir.
/// Global hook kullanmaz; yalnızca formun kendisinden gelen olayları alır.
/// </summary>
public class KeyLogger
{
    private readonly List<KeyLogEntry> entries = new();

    // Basılı tutulan tuşlar (tuş tekrarında aynı KeyDown'ı tekrar kaydetmemek için)
    private readonly HashSet<Keys> pressedKeys = new();

    // Kayıtların dışarıya salt okunur hali
    public IReadOnlyList<KeyLogEntry> Entries => entries;

    // Kayıt açık mı?
    public bool IsRecording { get; private set; }

    public void Start() => IsRecording = true;

    public void Stop()
    {
        IsRecording = false;
        pressedKeys.Clear();
    }

    public void Clear()
    {
        entries.Clear();
        pressedKeys.Clear();
    }

    // Toplam tuş basışı (yalnızca KeyDown olayları sayılır)
    public int TotalKeyPresses => entries.Count(e => e.EventType == KeyEventType.KeyDown);

    // En sık basılan tuşlar: (tuş adı, basış sayısı), çoktan aza
    public List<(string Key, int Count)> GetTopKeys(int count)
    {
        return entries
            .Where(e => e.EventType == KeyEventType.KeyDown)
            .GroupBy(e => e.KeyName)
            .Select(g => (Key: g.Key, Count: g.Count()))
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.Key) // Eşitlikte alfabetik sırala
            .Take(count)
            .ToList();
    }

    // Tüm kayıtları UTF-8 metin dosyasına yaz (hatalar çağırana fırlatılır)
    public void SaveToFile(string path)
    {
        using var writer = new StreamWriter(path, append: false, System.Text.Encoding.UTF8);
        writer.WriteLine("Key Event Logger - Kayıtlar");
        writer.WriteLine($"Oluşturulma: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        writer.WriteLine($"Toplam olay: {entries.Count}");
        writer.WriteLine(new string('-', 40));
        foreach (var entry in entries)
        {
            writer.WriteLine(entry.ToString());
        }
    }

    // Pencere odağı kaybedince çağrılır: bırakılışı görülemeyen tuşları unut
    public void ResetPressedKeys() => pressedKeys.Clear();

    // Tuş olayını kaydet; kayıt kapalıysa ya da tuş tekrarıysa null döndür
    public KeyLogEntry? Log(Keys key, KeyEventType eventType)
    {
        if (!IsRecording)
        {
            return null;
        }

        if (eventType == KeyEventType.KeyDown)
        {
            // Basılı tutulan tuş tekrar KeyDown gönderir; sadece ilkini kaydet
            if (!pressedKeys.Add(key))
            {
                return null;
            }
        }
        else
        {
            pressedKeys.Remove(key);
        }

        var entry = new KeyLogEntry(key.ToString(), eventType, DateTime.Now);
        entries.Add(entry);
        return entry;
    }
}
