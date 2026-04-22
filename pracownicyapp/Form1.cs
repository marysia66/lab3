using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Text;

namespace PracownicyApp
{
    public partial class Form1 : Form
    {
        private DataTable dataTable = new DataTable();
        private int nextId = 1;

        public Form1()
        {
            InitializeComponent();
            SetupTable();
        }

        private void SetupTable()
        {
            if (dataTable.Columns.Count == 0)
            {
                dataTable.Columns.Add("ID", typeof(int));
                dataTable.Columns.Add("Imię", typeof(string));
                dataTable.Columns.Add("Nazwisko", typeof(string));
                dataTable.Columns.Add("Wiek", typeof(int));
                dataTable.Columns.Add("Stanowisko", typeof(string));
            }
            dataGridView1.DataSource = dataTable;
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            using (Form2 f2 = new Form2())
            {
                if (f2.ShowDialog() == DialogResult.OK)
                {
                    dataTable.Rows.Add(nextId++, f2.Imie, f2.Nazwisko, f2.Wiek, f2.Stanowisko);
                }
            }
        }

        private void btnUsun_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
            {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
            }
        }

        private void btnSaveCSV_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV|*.csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("ID;Imię;Nazwisko;Wiek;Stanowisko");

                foreach (DataRow row in dataTable.Rows)
                {
                    sb.AppendLine(string.Format("{0};{1};{2};{3};{4}",
                        row["ID"], row["Imię"], row["Nazwisko"], row["Wiek"], row["Stanowisko"]));
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Zapisano do CSV.");
            }
        }

        private void btnLoadCSV_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "CSV|*.csv" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string[] linie = File.ReadAllLines(ofd.FileName);
                    dataTable.Rows.Clear();

                    for (int i = 1; i < linie.Length; i++)
                    {
                        string[] komorki = linie[i].Split(';');
                        if (komorki.Length == 5)
                        {
                            dataTable.Rows.Add(komorki[0], komorki[1], komorki[2], komorki[3], komorki[4]);
                            int idValue = int.Parse(komorki[0]);
                            if (idValue >= nextId) nextId = idValue + 1;
                        }
                    }
                    MessageBox.Show("Wczytano CSV.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Błąd: " + ex.Message);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }

    public class Osoba
    {
        public int ID { get; set; }
        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public int Wiek { get; set; }
        public string Stanowisko { get; set; }

        public Osoba() { }
        public Osoba(int id, string imie, string nazwisko, int wiek, string stan)
        {
            ID = id; Imie = imie; Nazwisko = nazwisko; Wiek = wiek; Stanowisko = stan;
        }
    }
}