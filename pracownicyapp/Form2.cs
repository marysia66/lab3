using System;
using System.Windows.Forms;

namespace PracownicyApp
{
    public partial class Form2 : Form
    {
        public string Imie => txtImie.Text;
        public string Nazwisko => txtNazwisko.Text;
        public int Wiek => int.TryParse(txtWiek.Text, out int w) ? w : 0;
        public string Stanowisko => cmbStanowisko.Text;

        public Form2()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtImie.Text) || string.IsNullOrWhiteSpace(txtNazwisko.Text))
            {
                MessageBox.Show("Proszę uzupełnić imię i nazwisko!");
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnAnuluj_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnZatwierdz_Click(object sender, EventArgs e)
        {

        }
    }
}