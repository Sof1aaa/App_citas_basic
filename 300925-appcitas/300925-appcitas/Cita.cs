using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _300925_appcitas
{
    public partial class Cita : Form
    {
        public Cita(string a)
        {
            InitializeComponent();
            txtDoc.Text = a;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnSolicitar_Click(object sender, EventArgs e)
        {
            string txtdoc = txtDoc.Text;
            string tipoCita = rbtPres.Checked ? "Presencial" : "Virtual";

            List<string> Especialidades = new List<string>();
            if (cbMedGe.Checked) Especialidades.Add("Medicina General");
            if (cbOd.Checked) Especialidades.Add("Odontología");
            if (cbPed.Checked) Especialidades.Add("Pediatría");
            if (cbPP.Checked) Especialidades.Add("Promoción y prevención");

            string Especialidad = string.Join(", ", Especialidades);

            DateTime fecha = monthCalendar.SelectionStart.Date;
            TimeSpan hora = dateTimePicker1.Value.TimeOfDay;
            DateTime fechaHoraCita = fecha + hora;
            string FechaHora = fechaHoraCita.ToString("dd/MM/yyyy HH:mm");

            string rutaArchivo = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Citas.txt");

            if (File.Exists(rutaArchivo))
            {
                string[] lineas = File.ReadAllLines(rutaArchivo);
                foreach (string linea in lineas)
                {
                    string[] partes = linea.Split('|');
                    if (partes.Length == 4)
                    {
                        string fechaHoraGuardada = partes[3].Trim();
                        string especialidadGuardada = partes[2].Trim();

                        if (fechaHoraGuardada == FechaHora && especialidadGuardada == Especialidad)
                        {
                            MessageBox.Show("Error: Ya existe una cita en esa fecha y hora.",
                                            "Cita duplicada",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Error);
                            return;
                        }
                    }
                }
            }

            string lineaParaGuardar = $"{txtdoc}|{tipoCita}|{Especialidad}|{FechaHora}";
            try
            {
                File.AppendAllText(rutaArchivo, lineaParaGuardar + Environment.NewLine);
                MessageBox.Show("Cita solicitada con éxito, serás redirigido al inicio");

                txtDoc.Clear();
                rbtPres.Checked = false;
                cbMedGe.Checked = false;
                cbOd.Checked = false;
                cbPed.Checked = false;
                cbPP.Checked = false;
                monthCalendar.SetDate(DateTime.Today);
                dateTimePicker1.Value = DateTime.Now;

                Form1 trae = new Form1();
                trae.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la cita: " + ex.Message);
            }
        }

        private void aDMINToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 trae = new Form1();
            trae.Show();
            this.Hide();
        }
    }
}
