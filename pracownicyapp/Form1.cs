using System;
using System.Data; 
using System.IO;   
using System.Linq; 
using System.Windows.Forms;

namespace PracownicyApp
{
    public partial class Form1 : Form
    {
        [cite_start]
        private DataTable dataTable = new DataTable();
        private int nextId = 1;

        public Form1()
        {
            InitializeComponent();
            SetupTable();
        }

        private void SetupTable()
        {
            [cite_start]
            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("Imię", typeof(string));
            dataTable.Columns.Add("Nazwisko", typeof(string));
            dataTable.Columns.Add("Wiek", typeof(int));
            dataTable.Columns.Add("Stanowisko", typeof(string));

            [cite_start]
            dataGridView1.DataSource = dataTable;
        }

        
    }
}