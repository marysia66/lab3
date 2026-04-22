using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Text.Json;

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

        private void btnSaveJSON_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "JSON|*.json" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                List<Osoba> lista = new List<Osoba>();
                foreach (DataRow r in dataTable.Rows)
                {
                    lista.Add(new Osoba(
                        Convert.ToInt32(r["ID"]),
                        r["Imię"].ToString(),
                        r["Nazwisko"].ToString(),
                        Convert.ToInt32(r["Wiek"]),
                        r["Stanowisko"].ToString()));
                }
                string jsonString = JsonSerializer.Serialize(lista);
                File.WriteAllText(sfd.FileName, jsonString);
            }
        }

        private void btnLoadJSON_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "JSON|*.json" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string jsonString = File.ReadAllText(ofd.FileName);
                List<Osoba> wczytane = JsonSerializer.Deserialize<List<Osoba>>(jsonString);

                dataTable.Rows.Clear();
                foreach (var o in wczytane)
                {
                    dataTable.Rows.Add(o.ID, o.Imie, o.Nazwisko, o.Wiek, o.Stanowisko);
                    if (o.ID >= nextId) nextId = o.ID + 1;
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