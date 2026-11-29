namespace KeyEventLogger;

/// <summary>
/// Tuş olayının türü: basıldı ya da bırakıldı.
/// </summary>
public enum KeyEventType
{
    KeyDown,
    KeyUp
}

/// <summary>
/// Tek bir tuş olayının kaydı: tuş adı, olay türü ve zaman.
/// </summary>
public class KeyLogEntry
{
    public string KeyName { get; }
    public KeyEventType EventType { get; }
    public DateTime Timestamp { get; }

    public KeyLogEntry(string keyName, KeyEventType eventType, DateTime timestamp)
    {
        KeyName = keyName;
        EventType = eventType;
        Timestamp = timestamp;
    }

    // Listede ve dosyada görünecek metin, örn: "14:05:32.120  KeyDown  A"
    public override string ToString()
    {
        return $"{Timestamp:HH:mm:ss.fff}  {EventType,-7}  {KeyName}";
    }
}
