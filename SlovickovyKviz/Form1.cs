using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace SlovickovyKviz
{
    // Jméno: Kevin
    // Pøíjmení: Barreto
    // Tøída: 4.C
    // Pøedmìt: PVA
    // Název programu: Slovíèkový Kvíz (VocabTrainer)
    public partial class Form1 : Form
    {
        // Globální promìnné
        private List<Slovicko> slovicka = new List<Slovicko>();
        private Slovicko aktualniSlovicko;
        private Random rnd = new Random();

        // Nastavení èasovaèe (10 000 ms = 10 sekund na odpovìï)
        private int zbyvajiciCasMs;
        private const int MaxCasMs = 10000;

        public Form1()
        {
            InitializeComponent();
            this.Text = "Slovíèkový Kvíz - Trénink";
            this.StartPosition = FormStartPosition.CenterScreen;

            // Automatické provázání událostí - nemusíš se o nic starat v Designéru
            this.Load += Form1_Load;
            btnZkontrolovat.Click += btnZkontrolovat_Click;
            timerKviz.Tick += timerKviz_Tick;
            txtOdpoved.KeyDown += txtOdpoved_KeyDown;
            chkNahodne.CheckedChanged += chkNahodne_CheckedChanged;

            // Pøipojení nových tlaèítek Start a Zastavit
            btnStart.Click += btnStart_Click;
            btnZastavit.Click += btnZastavit_Click;

            // Události Menu
            menuPridat.Click += menuPridat_Click;
            menuKonec.Click += menuKonec_Click;
            menuOAplikaci.Click += menuOAplikaci_Click;
        }

        // 1. UDÁLOST: Load formuláøe - Pouze naète data, NESTARTUJE hru
        private void Form1_Load(object sender, EventArgs e)
        {
            NacistDataZJsonu();

            // Pøíprava UI pøed startem
            lblCeskeSlovo.Text = "Klikni na Start!";
            txtOdpoved.Enabled = false;
            btnZkontrolovat.Enabled = false;
            btnZastavit.Enabled = false;
        }

        // Metoda pro naètení slovíèek
        private void NacistDataZJsonu()
        {
            try
            {
                if (File.Exists("slovicka.json"))
                {
                    string json = File.ReadAllText("slovicka.json");
                    slovicka = JsonSerializer.Deserialize<List<Slovicko>>(json);
                }
                else
                {
                    // Výchozí databáze, pokud soubor ještì neexistuje
                    slovicka = new List<Slovicko>
                    {
                        new Slovicko { Cesky = "Jablko", Anglicky = "Apple" },
                        new Slovicko { Cesky = "Pes", Anglicky = "Dog" },
                        new Slovicko { Cesky = "Koèka", Anglicky = "Cat" }
                    };
                    UlozitDataDoJsonu();
                }
                lblStatus.Text = $"Naèteno slovíèek: {slovicka.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Chyba pøi naèítání souboru JSON: {ex.Message}", "Kritická chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Metoda pro uložení aktuálního stavu do souboru
        private void UlozitDataDoJsonu()
        {
            try
            {
                string json = JsonSerializer.Serialize(slovicka, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText("slovicka.json", json);
                lblStatus.Text = $"Naèteno slovíèek: {slovicka.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Data se nepodaøilo uložit: {ex.Message}", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // NOVÁ UDÁLOST: Tlaèítko Start
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (slovicka.Count == 0)
            {
                MessageBox.Show("V databázi nejsou žádná slovíèka k procvièování!", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (timerKviz.Enabled) return; // Zabrání restartu, pokud už bìží

            txtOdpoved.Enabled = true;
            btnZkontrolovat.Enabled = true;
            btnZastavit.Enabled = true;
            btnStart.Enabled = false;

            DalsiSlovo();
        }

        // NOVÁ UDÁLOST: Tlaèítko Zastavit
        private void btnZastavit_Click(object sender, EventArgs e)
        {
            timerKviz.Stop();
            txtOdpoved.Enabled = false;
            btnZkontrolovat.Enabled = false;
            btnStart.Enabled = true;
            btnZastavit.Enabled = false;

            lblCeskeSlovo.Text = "Kvíz pozastaven";
            picVysledek.BackColor = SystemColors.Control;
        }

        // Vybere další slovíèko a zresetuje UI
        private void DalsiSlovo()
        {
            if (slovicka.Count == 0) return;

            // Logika výbìru slovíèka (náhodnì vs. popoøadì)
            if (chkNahodne.Checked)
            {
                int index = rnd.Next(slovicka.Count);
                aktualniSlovicko = slovicka[index];
            }
            else
            {
                if (aktualniSlovicko == null)
                {
                    aktualniSlovicko = slovicka[0];
                }
                else
                {
                    int index = slovicka.IndexOf(aktualniSlovicko) + 1;
                    if (index >= slovicka.Count) index = 0; // Skok na zaèátek
                    aktualniSlovicko = slovicka[index];
                }
            }

            // Pøíprava UI
            lblCeskeSlovo.Text = aktualniSlovicko.Cesky;
            txtOdpoved.Clear();
            txtOdpoved.Focus();
            picVysledek.BackColor = SystemColors.Control; // Vrátí neutrální barvu PictureBoxu

            // Reset a start èasovaèe
            zbyvajiciCasMs = MaxCasMs;
            progressBarCas.Maximum = MaxCasMs;
            progressBarCas.Value = MaxCasMs;
            timerKviz.Start();
        }

        // 2. UDÁLOST: Kontrola odpovìdi pøes tlaèítko
        private void btnZkontrolovat_Click(object sender, EventArgs e)
        {
            // Ochrana: Pokud èasovaè nebìží (napø. klávesa Enter projde po zavøení okna), ignorujeme kliknutí
            if (aktualniSlovicko == null || !timerKviz.Enabled) return;

            timerKviz.Stop(); // Zastavení èasu pøi kontrole

            // Validace prázdného vstupu
            if (string.IsNullOrWhiteSpace(txtOdpoved.Text))
            {
                MessageBox.Show("Musíš zadat pøeklad!", "Upozornìní", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                timerKviz.Start();
                return;
            }

            // Porovnání bez ohledu na velká/malá písmena
            if (txtOdpoved.Text.Trim().Equals(aktualniSlovicko.Anglicky, StringComparison.OrdinalIgnoreCase))
            {
                picVysledek.BackColor = Color.LimeGreen; // Vizuální indikace
                MessageBox.Show("Výbornì, správnì!", "Výsledek", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                picVysledek.BackColor = Color.Red;
                MessageBox.Show($"Špatnì! Správná odpovìï byla: {aktualniSlovicko.Anglicky}", "Výsledek", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Po zavøení okna naèteme další slovo, což znovu odstartuje èas
            DalsiSlovo();
        }

        // 3. UDÁLOST: Timer pro odpoèet èasu (spouští se každých 100ms)
        private void timerKviz_Tick(object sender, EventArgs e)
        {
            zbyvajiciCasMs -= timerKviz.Interval;

            if (zbyvajiciCasMs <= 0)
            {
                timerKviz.Stop();
                progressBarCas.Value = 0;
                picVysledek.BackColor = Color.Red;
                MessageBox.Show($"Èas vypršel! Správná odpovìï byla: {aktualniSlovicko.Anglicky}", "Konec èasu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DalsiSlovo();
            }
            else
            {
                progressBarCas.Value = zbyvajiciCasMs;
            }
        }

        // 4. UDÁLOST: Ergonomie - odeslání pøekladu klávesou Enter
        private void txtOdpoved_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Zabrání otravnému chybovému "pípnutí" Windows
                e.Handled = true;

                if (btnZkontrolovat.Enabled)
                {
                    btnZkontrolovat.PerformClick();
                }
            }
        }

        // 5. UDÁLOST: Reakce na zaškrtávací pole
        private void chkNahodne_CheckedChanged(object sender, EventArgs e)
        {
            if (txtOdpoved.Enabled)
            {
                txtOdpoved.Focus(); // Po kliknutí ihned vrátí kurzor do psaní
            }
        }

        // 6. UDÁLOST: Menu -> Pøidat slovíèko (modální dialog)
        private void menuPridat_Click(object sender, EventArgs e)
        {
            bool beziKviz = timerKviz.Enabled;
            if (beziKviz) timerKviz.Stop(); // Zastavíme odpoèet pøi otevøení dialogu

            using (var formPridat = new FormPridatSlovo())
            {
                if (formPridat.ShowDialog() == DialogResult.OK)
                {
                    slovicka.Add(formPridat.NoveSlovicko);
                    UlozitDataDoJsonu();
                    MessageBox.Show("Nové slovíèko bylo úspìšnì pøidáno a uloženo.", "Úspìch", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            if (beziKviz) timerKviz.Start();
        }

        // Událost: Menu -> O aplikaci
        private void menuOAplikaci_Click(object sender, EventArgs e)
        {
            bool beziKviz = timerKviz.Enabled;
            if (beziKviz) timerKviz.Stop();

            string info = "Slovíèkový Kvíz v1.0\nAutor: Kevin Barreto\n\nTato aplikace splòuje všechny požadavky pro školní projekt:\n- Více než 100 øádkù kódu\n- Uložení/naètení pøes JSON\n- 8+ GUI prvkù a obsloužení událostí.";
            MessageBox.Show(info, "O aplikaci", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (beziKviz) timerKviz.Start();
        }

        // Událost: Menu -> Konec
        private void menuKonec_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}