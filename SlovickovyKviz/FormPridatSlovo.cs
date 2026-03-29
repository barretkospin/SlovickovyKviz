using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SlovickovyKviz
{
    public partial class FormPridatSlovo : Form
    {
        // Vlastnost, přes kterou si hlavní okno vezme data
        public Slovicko NoveSlovicko { get; private set; }

        public FormPridatSlovo()
        {
            InitializeComponent();

            // Titulek okna
            this.Text = "Přidat nové slovíčko";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;

            // Ruční propojení událostí (čistý a profesionální přístup)
            btnUlozit.Click += btnUlozit_Click;
            btnZrusit.Click += btnZrusit_Click;
        }

        private void btnUlozit_Click(object sender, EventArgs e)
        {
            // Validace vstupů - nesmí být prázdné
            if (string.IsNullOrWhiteSpace(txtCesky.Text) || string.IsNullOrWhiteSpace(txtAnglicky.Text))
            {
                MessageBox.Show("Vyplňte obě pole (český i anglický výraz)!", "Chyba validace", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Vytvoření nového objektu zadaného uživatelem
            NoveSlovicko = new Slovicko
            {
                Cesky = txtCesky.Text.Trim(),
                Anglicky = txtAnglicky.Text.Trim()
            };

            // Uzavření modálního dialogu s úspěchem
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnZrusit_Click(object sender, EventArgs e)
        {
            // Uzavření bez uložení
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
