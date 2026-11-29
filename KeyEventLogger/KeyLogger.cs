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
