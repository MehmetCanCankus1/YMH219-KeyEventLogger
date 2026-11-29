namespace KeyEventLogger;

/// <summary>
/// Ana pencere. Tuşlar yalnızca bu pencere odaktayken yakalanır
/// (global hook, arka plan çalışması veya ağ bağlantısı yoktur).
/// </summary>
public class MainForm : Form
{
    private readonly KeyLogger logger = new();
    private readonly Label lastKeyLabel;

    public MainForm()
    {
        // Pencere ayarları
        Text = "Key Event Logger - YMH219";
        ClientSize = new Size(600, 450);
        StartPosition = FormStartPosition.CenterScreen;

        // Alt kontroller odaktayken de tuş olaylarını önce form alsın
        KeyPreview = true;
        KeyDown += OnFormKeyDown;
        KeyUp += OnFormKeyUp;

        // Son yakalanan olayı gösteren etiket
        lastKeyLabel = new Label
        {
            Text = "Bir tuşa basın...",
            Font = new Font("Consolas", 14),
            AutoSize = true,
            Location = new Point(20, 20)
        };
        Controls.Add(lastKeyLabel);

        // Şimdilik kayıt açık başlar (b adımında butonlarla yönetilecek)
        logger.Start();
    }

    // Tuşa basıldığında
    private void OnFormKeyDown(object? sender, KeyEventArgs e)
    {
        HandleKey(e.KeyCode, KeyEventType.KeyDown);
    }

    // Tuş bırakıldığında
    private void OnFormKeyUp(object? sender, KeyEventArgs e)
    {
        HandleKey(e.KeyCode, KeyEventType.KeyUp);
    }

    // Olayı yalnızca bu form aktifken kaydet
    private void HandleKey(Keys key, KeyEventType type)
    {
        if (Form.ActiveForm != this)
        {
            return;
        }

        var entry = logger.Log(key, type);
        if (entry != null)
        {
            lastKeyLabel.Text = $"{entry}   (toplam: {logger.Entries.Count})";
        }
    }

    // Pencere odağı kaybedince basılı tuş bilgisi sıfırlansın
    protected override void OnDeactivate(EventArgs e)
    {
        base.OnDeactivate(e);
        logger.ResetPressedKeys();
    }
}
