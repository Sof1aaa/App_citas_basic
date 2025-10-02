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

namespace _300925_appcitas
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
            CargarCitas();

        }

        private void Admin_Load(object sender, EventArgs e)
        {
        }
        private void CargarCitas()
        {
            dgvCita.Rows.Clear();

            string rutaArchivo = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "Citas.txt"
            );

            if (File.Exists(rutaArchivo))
            {
                string[] lineas = File.ReadAllLines(rutaArchivo);
                foreach (string linea in lineas)
                {
                    string[] partes = linea.Split('|');
                    if (partes.Length == 4)
                    {
                        dgvCita.Rows.Add(partes[0], partes[1], partes[2], partes[3]);
                    }
                }
            }
        }
    }
}
