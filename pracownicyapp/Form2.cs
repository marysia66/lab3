using System;
using System.Windows.Forms;

namespace PracownicyApp
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

       
        public string Imie => txtImie.Text;
        public string Nazwisko => txtNazwisko.Text;
        public string Wiek => txtWiek.Text;
        public string Stanowisko => cmbStanowisko.SelectedItem?.ToString() ?? "Brak";

        private void btnZatwierdz_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK; 
            this.Close();
        }

        private void btnAnuluj_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; 
            this.Close();
        }
    }
}