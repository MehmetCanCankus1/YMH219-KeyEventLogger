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
    private readonly Label totalLabel;
    private readonly ListBox topKeysListBox;

    public MainForm()
    {
        // Pencere ayarları
        Text = "Key Event Logger - YMH219";
        ClientSize = new Size(860, 480);
        MinimumSize = new Size(840, 360);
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

        // Sağdaki istatistik bölümü
        var statsGroup = new GroupBox
        {
            Text = "İstatistikler",
            Dock = DockStyle.Right,
            Width = 220,
            Padding = new Padding(10)
        };

        totalLabel = new Label
        {
            Dock = DockStyle.Top,
            Height = 30,
            Font = new Font(Font.FontFamily, 11, FontStyle.Bold)
        };

        var topTitle = new Label
        {
            Text = "En sık basılan 5 tuş:",
            Dock = DockStyle.Top,
            Height = 24
        };

        topKeysListBox = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 11),
            IntegralHeight = false,
            TabStop = false
        };

        // GroupBox içinde de önce Fill, sonra Top'lar (alttan üste) eklenir
        statsGroup.Controls.Add(topKeysListBox);
        statsGroup.Controls.Add(topTitle);
        statsGroup.Controls.Add(totalLabel);

        // Önce Fill, sonra Right ve Top eklenir ki yerleşim doğru olsun
        Controls.Add(logListBox);
        Controls.Add(statsGroup);
        Controls.Add(toolbar);

        // Uygulama kayıt KAPALI olarak başlar; kullanıcı Başlat'a basmalı
        UpdateStatus();
        UpdateStatistics();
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
        UpdateStatistics();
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

    // Toplam tuş sayısını ve en sık basılan 5 tuşu yenile
    private void UpdateStatistics()
    {
        totalLabel.Text = $"Toplam tuş: {logger.TotalKeyPresses}";

        topKeysListBox.BeginUpdate();
        topKeysListBox.Items.Clear();
        int rank = 1;
        foreach (var (key, count) in logger.GetTopKeys(5))
        {
            topKeysListBox.Items.Add($"{rank++}. {key,-10} {count}");
        }
        topKeysListBox.EndUpdate();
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

            // İstatistikler yalnızca yeni bir basışta değişir
            if (type == KeyEventType.KeyDown)
            {
                UpdateStatistics();
            }
        }
    }

    // Pencere odağı kaybedince basılı tuş bilgisi sıfırlansın
    protected override void OnDeactivate(EventArgs e)
    {
        base.OnDeactivate(e);
        logger.ResetPressedKeys();
    }
}
