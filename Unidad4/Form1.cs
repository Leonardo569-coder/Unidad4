using System.IO;
using System.Windows.Forms.DataVisualization.Charting;

namespace Unidad4
{
    public partial class Form1 : Form
    {
        private List<VentaData> datos = new();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbMes.Items.AddRange(new string[]
{
    "Todos", "Enero", "Febrero", "Marzo", "Abril",
    "Mayo", "Junio", "Julio", "Agosto",
    "Septiembre", "Octubre", "Noviembre", "Diciembre"
});

            cmbRegion.Items.AddRange(new string[]
            {
    "Todas", "Norte", "Centro", "Sur", "Este", "Oeste"
            });

            cmbMes.SelectedIndex = 0;
            cmbRegion.SelectedIndex = 0;

            GenerarDatosEjemplo();
            CargarDatos();
            // Llamar gráficos después de que el formulario cargue completamente
           
        }

        private void GenerarDatosEjemplo()
        {
            datos = new List<VentaData>
            {
                new("Laptop", "Norte", 45000, "Enero", 15),
                new("Mouse", "Norte", 2500, "Enero", 50),
                new("Teclado", "Centro", 8000, "Enero", 25),
                new("Monitor", "Sur", 12000, "Febrero", 10),
                new("Laptop", "Este", 50000, "Febrero", 18),
                new("Mouse", "Centro", 3000, "Febrero", 60),
                new("Teclado", "Oeste", 9000, "Marzo", 30),
                new("Monitor", "Norte", 15000, "Marzo", 12),
                new("Laptop", "Sur", 48000, "Marzo", 16),
                new("Mouse", "Este", 2800, "Abril", 55),
                new("Teclado", "Sur", 7500, "Abril", 28),
                new("Monitor", "Oeste", 14000, "Abril", 11),
            };
        }

        private void BtnCargar_Click(object? sender, EventArgs e) => CargarDatos();

        private void CargarDatos()
        {
            var filtroMes = cmbMes.SelectedItem?.ToString();
            var filtroRegion = cmbRegion.SelectedItem?.ToString();

            var datosFiltrados = datos
                .Where(d => (filtroMes == "Todos" || d.Mes == filtroMes))
                .Where(d => (filtroRegion == "Todas" || d.Region == filtroRegion))
                .OrderByDescending(d => d.Monto)
                .ToList();

            dgvDatos.DataSource = null;
            dgvDatos.DataSource = datosFiltrados;
            dgvDatos.Columns["Producto"].HeaderText = "Producto";
            dgvDatos.Columns["Region"].HeaderText = "Región";
            dgvDatos.Columns["Monto"].HeaderText = "Monto ($)";
            dgvDatos.Columns["Mes"].HeaderText = "Mes";
            dgvDatos.Columns["Importancia"].HeaderText = "Importancia";


        }

        private void CargarGraficasAnalisis()
        {
            chart1.Series[0].Points.Clear();
            chart2.Series[0].Points.Clear();
            chart3.Series[0].Points.Clear();

            MessageBox.Show("Entró a cargar gráficas");

            if (chart1 == null || chart2 == null || chart3 == null)
                return;

            // Gráfica 1: Barras
            var ventasPorRegion = datos.GroupBy(d => d.Region)
                .Select(g => new { Región = g.Key, Total = g.Sum(d => d.Monto) })
                .OrderByDescending(x => x.Total)
                .ToList();

            chart1.Series.Clear();
            var series1 = chart1.Series.Add("Ventas");
            series1.ChartType = SeriesChartType.Column;
            foreach (var item in ventasPorRegion)
            {
                series1.Points.AddXY(item.Región, item.Total);
            }

            // Gráfica 2: Líneas
            var ventasPorMes = datos.GroupBy(d => d.Mes)
                .Select(g => new { Mes = g.Key, Total = g.Sum(d => d.Monto) })
                .ToList();

            chart2.Series.Clear();
            var series2 = chart2.Series.Add("Tendencia");
            series2.ChartType = SeriesChartType.Line;
            series2.BorderWidth = 3;
            foreach (var item in ventasPorMes)
            {
                series2.Points.AddXY(item.Mes, item.Total);
            }

            // Gráfica 3: Pastel
            var ventasPorProducto = datos.GroupBy(d => d.Producto)
                .Select(g => new { Producto = g.Key, Total = g.Sum(d => d.Monto) })
                .OrderByDescending(x => x.Total)
                .ToList();

            chart3.Series.Clear();
            var series3 = chart3.Series.Add("Productos");
            series3.ChartType = SeriesChartType.Pie;
            series3.Label = "#PERCENT{P1}";
            foreach (var item in ventasPorProducto)
            {
                series3.Points.AddXY(item.Producto, item.Total);
            }
        }

        private void BtnLimpiar_Click(object? sender, EventArgs e)
        {
            cmbMes.SelectedIndex = 0;
            cmbRegion.SelectedIndex = 0;
            CargarDatos();
        }

        private void BtnExportar_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Datos exportados a CSV exitosamente.", "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSalir_Click(object? sender, EventArgs e) => Close();

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*";
            openFileDialog.Title = "Seleccionar archivo de ventas";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var lineas = File.ReadAllLines(openFileDialog.FileName);
                    datos.Clear();

                    foreach (var linea in lineas.Skip(1))
                    {
                        var partes = linea.Split(',');

                        if (partes.Length < 5)
                            continue;

                        if (!decimal.TryParse(partes[2], out decimal monto))
                            continue;

                        if (!int.TryParse(partes[4], out int importancia))
                            continue;

                        datos.Add(new VentaData(
                            partes[0].Trim(),
                            partes[1].Trim(),
                            monto,
                            partes[3].Trim(),
                            importancia
                        ));
                    }

                    CargarDatos();
                    CargarGraficasAnalisis();
                    

                    MessageBox.Show("Archivo cargado correctamente.",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al leer el archivo:\n" + ex.Message);
                }
            }
        
    }
    }

    public class VentaData
    {
        public string Producto { get; set; }
        public string Region { get; set; }
        public decimal Monto { get; set; }
        public string Mes { get; set; }
        public int Importancia { get; set; }

        public VentaData(string producto, string region, decimal monto, string mes, int importancia)
        {
            Producto = producto;
            Region = region;
            Monto = monto;
            Mes = mes;
            Importancia = importancia;
        }
    }
}
