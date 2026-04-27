using System;
using System.Windows.Forms;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // UserAgent ayarı (Sarı yazıları engeller)
            GMapProvider.UserAgent = "AstraYerIstasyonu";

            // Harita provider seçimi
            gMapControl1.MapProvider = OpenStreetMapProvider.Instance;

            // Harita erişim modu
            GMaps.Instance.Mode = AccessMode.ServerOnly;

            // Harita ayarları
            gMapControl1.Position = new PointLatLng(41.0082, 28.9784); // İstanbul
            gMapControl1.MinZoom = 1;
            gMapControl1.MaxZoom = 20;
            gMapControl1.Zoom = 10;

            gMapControl1.ShowCenter = false;
            gMapControl1.DragButton = MouseButtons.Left;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "Butona tıkladın!";
        }
    }
}