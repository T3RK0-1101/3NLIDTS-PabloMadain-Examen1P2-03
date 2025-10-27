using System.IO.Ports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_PabloMadain_Examen1P2_03
{
    public partial class Form1 : Form
    {
        delegate void SetTextDelegate(string value);
        public SerialPort ArduinoPort { get; }

        public Form1()
        {
            InitializeComponent();
            ArduinoPort = new System.IO.Ports.SerialPort();
            ArduinoPort.PortName = "COM3";   
            ArduinoPort.BaudRate = 9600;
            ArduinoPort.DataBits = 8;
            ArduinoPort.ReadTimeout = 500;
            ArduinoPort.WriteTimeout = 500;
            ArduinoPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);
            this.btnConectar.Click += btnConectar_Click_1;
            this.btnDesconectar.Click += btnDesconectar_Click_1;
            this.btnServo.Click += btnServo_Click_1;
            this.btnLed.Click += btnLed_Click_1;
            txtNombre.TextChanged += validarNombre;
            txtFecha.TextChanged += validarFecha;
        }

        private void validarNombre(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txtNombre.Text, @"^[a-zA-Z\s]+$") && txtNombre.Text != "")
            {
                MessageBox.Show("Nombre invalido", "Error");
                txtNombre.Clear();
            }
        }

        private void validarFecha(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txtFecha.Text, @"^[\d-]+$") && txtFecha.Text != "")
            {
                MessageBox.Show("Solo se permiten dígitos y guiones", "Error");
                txtFecha.Clear();
            }
        }

        private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string data = ArduinoPort.ReadLine();
                this.BeginInvoke(new SetTextDelegate(UpdateLabels), data);
            }
            catch { }
        }

        private void UpdateLabels(string data)
        {
            if (data.Contains("RAW"))
            {
                string[] partes = data.Split(' ');
                lblRaw.Text = partes[0].Replace("RAW:", "Raw Value: ");
                lblCelcius.Text = partes[1].Replace("TEMP_C:", "Celsius: ");
                lblFahrenheit.Text = partes[2].Replace("TEMP_F:", "Fahrenheit: ");
            }
        }

        private void btnServo_Click_1(object sender, EventArgs e)
        {
            if (ArduinoPort.IsOpen)
            {
                ArduinoPort.WriteLine("Servo :v");
            }
        }

        private void btnDesconectar_Click_1(object sender, EventArgs e)
        {
            if (ArduinoPort.IsOpen)
                ArduinoPort.Close();

            lblEstado.Text = "Desconectado";
            lblEstado.ForeColor = Color.Red;
        }

        private void btnConectar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (!ArduinoPort.IsOpen)
                {
                    ArduinoPort.Open();
                    lblEstado.Text = "Conectado";
                    lblEstado.ForeColor = Color.Green;
                }
            }
            catch
            {
                MessageBox.Show("No se pudo conectar con el Arduino.", "Error de conexión");
            }
        }

        private void btnLed_Click_1(object sender, EventArgs e)
        {
            if (ArduinoPort.IsOpen)
            {
                ArduinoPort.WriteLine("Led :v");
            }
        }
    }
}
    


