namespace KeyEventLogger;

/// <summary>
/// Ana pencere. Tuşlar yalnızca bu pencere odaktayken yakalanır
/// (global hook, arka plan çalışması veya ağ bağlantısı yoktur).
/// </summary>
public class MainForm : Form
{
    private readonly KeyLogger logger = new();

    // Arayüz elemanları
    private readonly ListBox logListBox;
    private readonly Button startButton;
    private readonly Button stopButton;
    private readonly Button clearButton;
    private readonly Button saveButton;
    private readonly Label statusLabel;

    public MainForm()
    {
        // Pencere ayarları
        Text = "Key Event Logger - YMH219";
        ClientSize = new Size(640, 480);
        MinimumSize = new Size(640, 360);
        StartPosition = FormStartPosition.CenterScreen;

        // Alt kontroller odaktayken de tuş olaylarını önce form alsın
        KeyPreview = true;
        KeyDown += OnFormKeyDown;
        KeyUp += OnFormKeyUp;

        // Üstteki buton çubuğu
        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 50,
            Padding = new Padding(8),
            WrapContents = false
        };

        startButton = CreateButton("Başlat", (_, _) => StartRecording());
        stopButton = CreateButton("Durdur", (_, _) => StopRecording());
        clearButton = CreateButton("Temizle", (_, _) => ClearLog());
        saveButton = CreateButton("Dosyaya Kaydet", (_, _) => SaveLog());
        saveButton.Width = 120;

        // Kayıt durumu göstergesi (yeşil = açık, kırmızı = kapalı)
        statusLabel = new Label
        {
            AutoSize = false,
            Size = new Size(150, 30),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font(Font, FontStyle.Bold),
            ForeColor = Color.White,
            Margin = new Padding(16, 3, 3, 3)
        };

        toolbar.Controls.AddRange(new Control[] { startButton, stopButton, clearButton, saveButton, statusLabel });

        // Kayıtların listelendiği alan
        logListBox = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 11),
            IntegralHeight = false
        };

        // Önce Fill, sonra Top eklenir ki liste çubuğun altına yerleşsin
        Controls.Add(logListBox);
        Controls.Add(toolbar);

        // Uygulama kayıt KAPALI olarak başlar; kullanıcı Başlat'a basmalı
        UpdateStatus();
    }

    // Ortak buton oluşturucu
    private Button CreateButton(string text, EventHandler onClick)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(90, 30),
            TabStop = false // Space/Enter yanlışlıkla butona basmasın
        };
        button.Click += onClick;
        button.Click += (_, _) => ActiveControl = logListBox; // Odağı listeye geri ver
        return button;
    }

    private void StartRecording()
    {
        logger.Start();
        UpdateStatus();
    }

    private void StopRecording()
    {
        logger.Stop();
        UpdateStatus();
    }

    private void ClearLog()
    {
        logger.Clear();
        logListBox.Items.Clear();
    }

    // Kayıtları kullanıcının seçtiği .txt dosyasına kaydet
    private void SaveLog()
    {
        if (logger.Entries.Count == 0)
        {
            MessageBox.Show("Kaydedilecek tuş olayı yok.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Kayıtları Kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt",
            DefaultExt = "txt",
            FileName = $"KeyLog_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        // Kullanıcı iptal ettiyse hiçbir şey yapma
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            logger.SaveToFile(dialog.FileName);
            MessageBox.Show($"{logger.Entries.Count} kayıt kaydedildi:\n{dialog.FileName}", "Kaydedildi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            // Dosya kilitli, yetki yok, disk dolu vb. durumlarda kullanıcıya bildir
            MessageBox.Show($"Dosya kaydedilemedi:\n{ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Göstergeyi ve butonların etkin/pasif durumunu güncelle
    private void UpdateStatus()
    {
        bool on = logger.IsRecording;
        statusLabel.Text = on ? "● Kayıt: AÇIK" : "● Kayıt: KAPALI";
        statusLabel.BackColor = on ? Color.ForestGreen : Color.Firebrick;
        startButton.Enabled = !on;
        stopButton.Enabled = on;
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

    // Olayı yalnızca bu form aktifken kaydet ve listeye ekle
    private void HandleKey(Keys key, KeyEventType type)
    {
        if (Form.ActiveForm != this)
        {
            return;
        }

        var entry = logger.Log(key, type);
        if (entry != null)
        {
            logListBox.Items.Add(entry.ToString());
            logListBox.TopIndex = logListBox.Items.Count - 1; // En yeni kayda kaydır
        }
    }

    // Pencere odağı kaybedince basılı tuş bilgisi sıfırlansın
    protected override void OnDeactivate(EventArgs e)
    {
        base.OnDeactivate(e);
        logger.ResetPressedKeys();
    }
}
