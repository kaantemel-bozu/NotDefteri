using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using System.Drawing.Printing;

namespace _10ATP_3403_Kaan_Temel_BOZU__Not_Defteri_
{
    public partial class NotDefteri : Form
    {
        string dosyaYolu = "";
        PrintDocument yazdirma = new PrintDocument();
        string sonAranan = "";
        int sonAramaIndex = 0;

        string durumMetni = "Satır: 1 | Sütun: 1";
        Label lblDurum;

        public NotDefteri()
        {
            InitializeComponent();
            ArayuzuGuzellestir();
        }

        public string metin = "";

        // ---------------- TASARIM VE RENKLENDİRME ----------------

        private void ArayuzuGuzellestir()
        {
            try
            {
                this.BackColor = Color.FromArgb(30, 32, 38);
                this.ForeColor = Color.FromArgb(230, 232, 238);
                this.MinimumSize = new Size(500, 350);
                this.Text = "Not Defteri";

                if (richTextBox1 != null)
                {
                    richTextBox1.BackColor = Color.FromArgb(22, 24, 29);
                    richTextBox1.ForeColor = Color.FromArgb(235, 238, 245);
                    richTextBox1.Font = new Font("Consolas", 11.5f, FontStyle.Regular);
                    richTextBox1.BorderStyle = BorderStyle.None;
                    richTextBox1.SelectionChanged -= RichTextBox1_SelectionChanged;
                    richTextBox1.SelectionChanged += RichTextBox1_SelectionChanged;
                }

                if (panel1 != null)
                {
                    panel1.BackColor = Color.FromArgb(42, 46, 56);
                    panel1.Height = 28;

                    lblDurum = new Label
                    {
                        Text = durumMetni,
                        ForeColor = Color.FromArgb(185, 195, 210),
                        Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                        AutoSize = false,
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleLeft,
                        Padding = new Padding(10, 0, 10, 0)
                    };

                    panel1.Controls.Clear();
                    panel1.Controls.Add(lblDurum);
                }

                MenuStrip menu = this.MainMenuStrip ?? Controls.OfType<MenuStrip>().FirstOrDefault();
                if (menu != null)
                {
                    menu.BackColor = Color.FromArgb(38, 41, 49);
                    menu.ForeColor = Color.White;
                    menu.Renderer = new KoyuMenuRenderer();

                    foreach (ToolStripMenuItem ana in menu.Items.OfType<ToolStripMenuItem>())
                    {
                        ana.ForeColor = Color.FromArgb(240, 242, 247);
                        MenuAltOgeleriniRenklendir(ana);
                    }
                }

                BaslikGuncelle();
                DurumCubugunuGuncelle();
            }
            catch (Exception ex)
            {
                HataMesaji("Görünüm ayarlanırken bir sorun oluştu.", ex);
            }
        }

        private void MenuAltOgeleriniRenklendir(ToolStripMenuItem ustOge)
        {
            foreach (ToolStripItem item in ustOge.DropDownItems)
            {
                item.BackColor = Color.FromArgb(38, 41, 49);
                item.ForeColor = Color.FromArgb(235, 238, 245);

                if (item is ToolStripMenuItem altMenu)
                {
                    MenuAltOgeleriniRenklendir(altMenu);
                }
            }
        }

        private void BaslikGuncelle()
        {
            string ad = string.IsNullOrWhiteSpace(dosyaYolu) ? "Adsız" : Path.GetFileName(dosyaYolu);
            this.Text = $"{ad} — Not Defteri";
        }

        private void RichTextBox1_SelectionChanged(object sender, EventArgs e)
        {
            DurumCubugunuGuncelle();
        }

        private void DurumCubugunuGuncelle()
        {
            try
            {
                if (richTextBox1 == null) return;

                int index = richTextBox1.SelectionStart;
                int satir = richTextBox1.GetLineFromCharIndex(index) + 1;
                int satirBaslangic = richTextBox1.GetFirstCharIndexFromLine(satir - 1);
                int sutun = Math.Max(1, index - satirBaslangic + 1);

                durumMetni = $"Satır: {satir} | Sütun: {sutun}   |   Yakınlaştırma: %{Math.Round(richTextBox1.ZoomFactor * 100)}";
                if (lblDurum != null)
                {
                    lblDurum.Text = durumMetni;
                }
            }
            catch
            {
                // Durum çubuğu güncellenemezse uygulamayı engelleme
            }
        }

        private void HataMesaji(string baslikAciklama, Exception ex)
        {
            MessageBox.Show(
                $"{baslikAciklama}\n\nDetay: {ex.Message}",
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void BilgiMesaji(string mesaj, string baslik = "Bilgi")
        {
            MessageBox.Show(mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UyariMesaji(string mesaj, string baslik = "Uyarı")
        {
            MessageBox.Show(mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // ---------------- MENÜ İŞLEMLERİ ----------------

        private void düzenToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void yeniToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            try
            {
                richTextBox1.Clear();
                dosyaYolu = "";
                BaslikGuncelle();
                DurumCubugunuGuncelle();
            }
            catch (Exception ex)
            {
                HataMesaji("Yeni belge oluşturulurken hata oluştu.", ex);
            }
        }

        private void yeniPencereToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Form yeniNotDefteri = new Form
                {
                    Text = "Yeni Not Defteri",
                    Size = new Size(650, 440),
                    StartPosition = FormStartPosition.CenterScreen,
                    BackColor = Color.FromArgb(30, 32, 38)
                };

                RichTextBox rtb = new RichTextBox
                {
                    Dock = DockStyle.Fill,
                    Font = new Font("Consolas", 11.5f),
                    BackColor = Color.FromArgb(22, 24, 29),
                    ForeColor = Color.FromArgb(235, 238, 245),
                    BorderStyle = BorderStyle.None
                };

                yeniNotDefteri.Controls.Add(rtb);
                yeniNotDefteri.Show();
            }
            catch (Exception ex)
            {
                HataMesaji("Yeni pencere açılırken hata oluştu.", ex);
            }
        }

        private void açToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog dosya = new OpenFileDialog())
                {
                    dosya.Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";
                    dosya.Title = "Dosya Aç";

                    if (dosya.ShowDialog() == DialogResult.OK)
                    {
                        dosyaYolu = dosya.FileName;
                        richTextBox1.Text = File.ReadAllText(dosyaYolu, Encoding.UTF8);
                        BaslikGuncelle();
                        DurumCubugunuGuncelle();
                    }
                }
            }
            catch (Exception ex)
            {
                HataMesaji("Dosya açılırken bir sorun oluştu.", ex);
            }
        }

        private void kaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dosyaYolu))
                {
                    using (SaveFileDialog kaydet = new SaveFileDialog())
                    {
                        kaydet.Filter = "Metin Dosyası (*.txt)|*.txt";
                        kaydet.Title = "Kaydet";

                        if (kaydet.ShowDialog() == DialogResult.OK)
                        {
                            dosyaYolu = kaydet.FileName;
                            File.WriteAllText(dosyaYolu, richTextBox1.Text, Encoding.UTF8);
                            BaslikGuncelle();
                            BilgiMesaji("Dosya başarıyla kaydedildi.", "Kaydedildi");
                        }
                    }
                }
                else
                {
                    File.WriteAllText(dosyaYolu, richTextBox1.Text, Encoding.UTF8);
                    BaslikGuncelle();
                    BilgiMesaji("Değişiklikler kaydedildi.", "Kaydedildi");
                }
            }
            catch (Exception ex)
            {
                HataMesaji("Dosya kaydedilirken bir sorun oluştu.", ex);
            }
        }

        private void farklıKaydetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog kaydet = new SaveFileDialog())
                {
                    kaydet.Filter = "Metin Dosyası (*.txt)|*.txt";
                    kaydet.Title = "Farklı Kaydet";

                    if (kaydet.ShowDialog() == DialogResult.OK)
                    {
                        dosyaYolu = kaydet.FileName;
                        File.WriteAllText(dosyaYolu, richTextBox1.Text, Encoding.UTF8);
                        BaslikGuncelle();
                        BilgiMesaji("Dosya yeni konumuna kaydedildi.", "Farklı Kaydedildi");
                    }
                }
            }
            catch (Exception ex)
            {
                HataMesaji("Dosya farklı kaydedilirken bir sorun oluştu.", ex);
            }
        }

        private void sayfaYapısıToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                using (PageSetupDialog sayfa = new PageSetupDialog())
                {
                    sayfa.Document = yazdirma;
                    sayfa.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                HataMesaji("Sayfa yapısı açılırken hata oluştu.", ex);
            }
        }

        private void Yazdirma_PrintPage(object sender, PrintPageEventArgs e)
        {
            try
            {
                using (SolidBrush firca = new SolidBrush(Color.Black))
                {
                    e.Graphics.DrawString(
                        richTextBox1.Text,
                        richTextBox1.Font,
                        firca,
                        e.MarginBounds);
                }
            }
            catch (Exception ex)
            {
                HataMesaji("Sayfa çizilirken hata oluştu.", ex);
            }
        }

        private void yazdırToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                yazdirma.PrintPage -= Yazdirma_PrintPage;
                yazdirma.PrintPage += Yazdirma_PrintPage;

                using (PrintDialog yazdir = new PrintDialog())
                {
                    yazdir.Document = yazdirma;
                    if (yazdir.ShowDialog() == DialogResult.OK)
                    {
                        yazdirma.Print();
                    }
                }
            }
            catch (Exception ex)
            {
                HataMesaji("Yazdırma işlemi sırasında hata oluştu.", ex);
            }
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                HataMesaji("Uygulama kapatılırken hata oluştu.", ex);
            }
        }

        private void geriAlToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (richTextBox1.CanUndo)
                    richTextBox1.Undo();
                else
                    BilgiMesaji("Geri alınacak işlem bulunamadı.");
            }
            catch (Exception ex)
            {
                HataMesaji("Geri alma işlemi sırasında hata oluştu.", ex);
            }
        }

        private void kesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(richTextBox1.SelectedText))
                    richTextBox1.Cut();
                else
                    UyariMesaji("Lütfen önce kesmek istediğiniz metni seçin.");
            }
            catch (Exception ex)
            {
                HataMesaji("Kesme işlemi sırasında hata oluştu.", ex);
            }
        }

        private void kopyalaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(richTextBox1.SelectedText))
                    richTextBox1.Copy();
                else
                    UyariMesaji("Lütfen önce kopyalamak istediğiniz metni seçin.");
            }
            catch (Exception ex)
            {
                HataMesaji("Kopyalama işlemi sırasında hata oluştu.", ex);
            }
        }

        private void yapıştırToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (Clipboard.ContainsText())
                    richTextBox1.Paste();
                else
                    UyariMesaji("Panoda yapıştırılacak metin bulunamadı.");
            }
            catch (Exception ex)
            {
                HataMesaji("Yapıştırma işlemi sırasında hata oluştu.", ex);
            }
        }

        private void silToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(richTextBox1.SelectedText))
                    richTextBox1.SelectedText = "";
                else
                    UyariMesaji("Silmek için önce bir metin seçin.");
            }
            catch (Exception ex)
            {
                HataMesaji("Silme işlemi sırasında hata oluştu.", ex);
            }
        }

        private void bulToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                using (Form form = new Form())
                {
                    form.Width = 330;
                    form.Height = 140;
                    form.Text = "Metin Bul";
                    form.FormBorderStyle = FormBorderStyle.FixedDialog;
                    form.StartPosition = FormStartPosition.CenterParent;
                    form.MaximizeBox = false;
                    form.MinimizeBox = false;
                    form.BackColor = Color.FromArgb(36, 39, 47);
                    form.ForeColor = Color.White;

                    Label label = new Label
                    {
                        Left = 14,
                        Top = 18,
                        Width = 95,
                        Text = "Aranacak metin:",
                        ForeColor = Color.FromArgb(225, 230, 240)
                    };

                    TextBox textBox = new TextBox
                    {
                        Left = 114,
                        Top = 15,
                        Width = 185,
                        BackColor = Color.FromArgb(24, 26, 31),
                        ForeColor = Color.White,
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    Button buttonTamam = new Button
                    {
                        Text = "Bul",
                        Left = 114,
                        Top = 55,
                        Width = 88,
                        Height = 30,
                        FlatStyle = FlatStyle.Flat,
                        BackColor = Color.FromArgb(64, 128, 224),
                        ForeColor = Color.White,
                        DialogResult = DialogResult.OK
                    };
                    buttonTamam.FlatAppearance.BorderSize = 0;

                    Button buttonIptal = new Button
                    {
                        Text = "İptal",
                        Left = 211,
                        Top = 55,
                        Width = 88,
                        Height = 30,
                        FlatStyle = FlatStyle.Flat,
                        BackColor = Color.FromArgb(65, 70, 82),
                        ForeColor = Color.White,
                        DialogResult = DialogResult.Cancel
                    };
                    buttonIptal.FlatAppearance.BorderSize = 0;

                    form.Controls.Add(label);
                    form.Controls.Add(textBox);
                    form.Controls.Add(buttonTamam);
                    form.Controls.Add(buttonIptal);
                    form.AcceptButton = buttonTamam;
                    form.CancelButton = buttonIptal;

                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        string aranan = textBox.Text;

                        if (!string.IsNullOrEmpty(aranan))
                        {
                            int index = richTextBox1.Text.IndexOf(aranan, StringComparison.CurrentCultureIgnoreCase);

                            if (index >= 0)
                            {
                                richTextBox1.Select(index, aranan.Length);
                                richTextBox1.ScrollToCaret();
                                richTextBox1.Focus();

                                sonAranan = aranan;
                                sonAramaIndex = index;
                            }
                            else
                            {
                                BilgiMesaji("Aranan metin bulunamadı!", "Sonuç Bulunamadı");
                                sonAranan = "";
                                sonAramaIndex = 0;
                            }
                        }
                        else
                        {
                            UyariMesaji("Lütfen aranacak bir metin girin.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                HataMesaji("Arama işlemi sırasında hata oluştu.", ex);
            }
        }

        private void sonrakiniBulToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(sonAranan))
                {
                    UyariMesaji("Önce Bul menüsünden bir metin arayın.");
                    return;
                }

                int baslangic = Math.Min(richTextBox1.Text.Length, sonAramaIndex + 1);
                int index = richTextBox1.Text.IndexOf(sonAranan, baslangic, StringComparison.CurrentCultureIgnoreCase);

                if (index >= 0)
                {
                    richTextBox1.Select(index, sonAranan.Length);
                    richTextBox1.ScrollToCaret();
                    richTextBox1.Focus();
                    sonAramaIndex = index;
                }
                else
                {
                    BilgiMesaji("Daha fazla eşleşme bulunamadı; başa dönülüyor.");
                    sonAramaIndex = 0;
                }
            }
            catch (Exception ex)
            {
                HataMesaji("Sonraki eşleşme aranırken hata oluştu.", ex);
            }
        }

        private void öncekiniBulToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(sonAranan))
                {
                    UyariMesaji("Önce Bul menüsünden bir metin arayın.");
                    return;
                }

                int baslangic = Math.Max(0, sonAramaIndex - 1);
                int index = richTextBox1.Text.LastIndexOf(sonAranan, baslangic, StringComparison.CurrentCultureIgnoreCase);

                if (index >= 0)
                {
                    richTextBox1.Select(index, sonAranan.Length);
                    richTextBox1.ScrollToCaret();
                    richTextBox1.Focus();
                    sonAramaIndex = index;
                }
                else
                {
                    BilgiMesaji("Daha önce eşleşme bulunamadı; sona dönülüyor.");
                    sonAramaIndex = richTextBox1.Text.Length;
                }
            }
            catch (Exception ex)
            {
                HataMesaji("Önceki eşleşme aranırken hata oluştu.", ex);
            }
        }

        private void gitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                string girilen = Microsoft.VisualBasic.Interaction.InputBox(
                    "Gitmek istediğiniz satır numarasını girin:",
                    "Satıra Git",
                    "1");

                if (string.IsNullOrWhiteSpace(girilen)) return;

                if (int.TryParse(girilen, out int satirNo))
                {
                    int toplamSatir = richTextBox1.Lines.Length;
                    if (satirNo > 0 && satirNo <= toplamSatir)
                    {
                        int baslangic = richTextBox1.GetFirstCharIndexFromLine(satirNo - 1);
                        string satirMetni = richTextBox1.Lines[satirNo - 1];

                        richTextBox1.SelectionStart = baslangic;
                        richTextBox1.SelectionLength = satirMetni.Length;
                        richTextBox1.ScrollToCaret();
                        richTextBox1.Focus();
                        DurumCubugunuGuncelle();
                    }
                    else
                    {
                        UyariMesaji($"Geçersiz satır numarası! (1 - {toplamSatir} arası girin)");
                    }
                }
                else
                {
                    UyariMesaji("Lütfen geçerli bir sayı girin!");
                }
            }
            catch (Exception ex)
            {
                HataMesaji("Satıra gidilirken hata oluştu.", ex);
            }
        }

        private void tümünüSeçToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                richTextBox1.SelectAll();
                richTextBox1.Focus();
            }
            catch (Exception ex)
            {
                HataMesaji("Tüm metin seçilirken hata oluştu.", ex);
            }
        }

        private void tarihToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                richTextBox1.SelectedText = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
                DurumCubugunuGuncelle();
            }
            catch (Exception ex)
            {
                HataMesaji("Tarih ve saat eklenirken hata oluştu.", ex);
            }
        }

        private void yakınlaştırToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void yakınlaştırToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                if (richTextBox1.ZoomFactor < 5.0f)
                {
                    richTextBox1.ZoomFactor = Math.Min(5.0f, richTextBox1.ZoomFactor + 0.1f);
                    DurumCubugunuGuncelle();
                }
            }
            catch (Exception ex)
            {
                HataMesaji("Yakınlaştırma yapılırken hata oluştu.", ex);
            }
        }

        private void uzaklaştırToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (richTextBox1.ZoomFactor > 0.5f)
                {
                    richTextBox1.ZoomFactor = Math.Max(0.5f, richTextBox1.ZoomFactor - 0.1f);
                    DurumCubugunuGuncelle();
                }
            }
            catch (Exception ex)
            {
                HataMesaji("Uzaklaştırma yapılırken hata oluştu.", ex);
            }
        }

        private void yakınlaştırmayıGeriYükleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                richTextBox1.ZoomFactor = 1.0f;
                DurumCubugunuGuncelle();
            }
            catch (Exception ex)
            {
                HataMesaji("Yakınlaştırma sıfırlanırken hata oluştu.", ex);
            }
        }

        private void durumÇubuğuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                panel1.Visible = !panel1.Visible;
                DurumCubugunuGuncelle();
            }
            catch (Exception ex)
            {
                HataMesaji("Durum çubuğu değiştirilirken hata oluştu.", ex);
            }
        }

        // ---------------- ÖZEL MENÜ RENGİ ----------------

        private class KoyuMenuRenderer : ToolStripProfessionalRenderer
        {
            public KoyuMenuRenderer() : base(new KoyuRenkTablosu()) { }
        }

        private class KoyuRenkTablosu : ProfessionalColorTable
        {
            public override Color MenuItemSelected => Color.FromArgb(60, 115, 200);
            public override Color MenuItemSelectedGradientBegin => Color.FromArgb(60, 115, 200);
            public override Color MenuItemSelectedGradientEnd => Color.FromArgb(60, 115, 200);
            public override Color MenuItemPressedGradientBegin => Color.FromArgb(48, 52, 62);
            public override Color MenuItemPressedGradientEnd => Color.FromArgb(48, 52, 62);
            public override Color MenuBorder => Color.FromArgb(58, 62, 74);
            public override Color MenuItemBorder => Color.FromArgb(80, 135, 220);
            public override Color ToolStripDropDownBackground => Color.FromArgb(38, 41, 49);
            public override Color ImageMarginGradientBegin => Color.FromArgb(38, 41, 49);
            public override Color ImageMarginGradientMiddle => Color.FromArgb(38, 41, 49);
            public override Color ImageMarginGradientEnd => Color.FromArgb(38, 41, 49);
        }
    }
}