using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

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
            
            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("Imię", typeof(string));
            dataTable.Columns.Add("Nazwisko", typeof(string));
            dataTable.Columns.Add("Wiek", typeof(int));
            dataTable.Columns.Add("Stanowisko", typeof(string));

            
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

        private void btnSaveToCSV_Click(object sender, EventArgs e)
        {
            
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Pliki CSV (*.csv)|*.csv";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExportToCSV(dataGridView1, sfd.FileName);
            }
        }

        private void btnLoadCSV_Click(object sender, EventArgs e)
        {
            
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Pliki CSV (*.csv)|*.csv";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                LoadCSVToDataGridView(ofd.FileName);
            }
        }

        private void ExportToCSV(DataGridView dgv, string path)
        {
            
            string csv = "ID,Imię,Nazwisko,Wiek,Stanowisko" + Environment.NewLine;
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (!row.IsNewRow)
                {
                    csv += string.Join(",", row.Cells.Cast<DataGridViewCell>().Select(c => c.Value)) + Environment.NewLine;
                }
            }
            File.WriteAllText(path, csv);
        }

        private void LoadCSVToDataGridView(string path)
        {
            
            if (!File.Exists(path)) return;
            string[] lines = File.ReadAllLines(path);
            dataTable.Rows.Clear();
            for (int i = 1; i < lines.Length; i++)
            {
                string[] values = lines[i].Split(',');
                dataTable.Rows.Add(values);
            }
        }
    }
}