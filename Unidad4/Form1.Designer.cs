using System.Windows.Forms.DataVisualization.Charting;
namespace Unidad4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {

            tabControl = new TabControl();
            tabTabular = new TabPage();
            dgvDatos = new DataGridView();
            panelFiltros = new Panel();
            btnAbrir = new Button();
            lblMes = new Label();
            cmbMes = new ComboBox();
            lblRegion = new Label();
            cmbRegion = new ComboBox();
            btnCargar = new Button();
            btnLimpiar = new Button();
            btnExportar = new Button();
            btnSalir = new Button();
            tabGraficos = new TabPage();
            tabControl.SuspendLayout();
            tabTabular.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            panelFiltros.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabTabular);
            tabControl.Controls.Add(tabGraficos);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(0, 0);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1200, 700);
            tabControl.TabIndex = 0;
            // 
            // tabTabular
            // 
            tabTabular.Controls.Add(dgvDatos);
            tabTabular.Controls.Add(panelFiltros);
            tabTabular.Location = new Point(4, 29);
            tabTabular.Name = "tabTabular";
            tabTabular.Size = new Size(1192, 667);
            tabTabular.TabIndex = 0;
            tabTabular.Text = "Vista Tabular";
            // 
            // dgvDatos
            // 
            dgvDatos.AllowUserToAddRows = false;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDatos.ColumnHeadersHeight = 29;
            dgvDatos.Dock = DockStyle.Fill;
            dgvDatos.Location = new Point(0, 80);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.ReadOnly = true;
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.Size = new Size(1192, 587);
            dgvDatos.TabIndex = 0;
            // 
            // panelFiltros
            // 
            panelFiltros.Controls.Add(lblMes);
            panelFiltros.Controls.Add(cmbMes);
            panelFiltros.Controls.Add(lblRegion);
            panelFiltros.Controls.Add(cmbRegion);
            panelFiltros.Controls.Add(btnCargar);
            panelFiltros.Controls.Add(btnLimpiar);
            panelFiltros.Controls.Add(btnExportar);
            panelFiltros.Controls.Add(btnSalir);
            panelFiltros.Controls.Add(btnAbrir);
            panelFiltros.Dock = DockStyle.Top;
            panelFiltros.Location = new Point(0, 0);
            panelFiltros.Name = "panelFiltros";
            panelFiltros.Padding = new Padding(10);
            panelFiltros.Size = new Size(1192, 80);
            panelFiltros.TabIndex = 1;
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(812, 8);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(110, 32);
            btnAbrir.TabIndex = 0;
            btnAbrir.Text = "Abrir Archivo";
            btnAbrir.Click += btnAbrir_Click;
            // 
            // lblMes
            // 
            lblMes.AutoSize = true;
            lblMes.Location = new Point(10, 15);
            lblMes.Name = "lblMes";
            lblMes.Size = new Size(39, 20);
            lblMes.TabIndex = 0;
            lblMes.Text = "Mes:";
            // 
            // cmbMes
            // 
            cmbMes.Location = new Point(60, 12);
            cmbMes.Name = "cmbMes";
            cmbMes.Size = new Size(150, 28);
            cmbMes.TabIndex = 1;
            // 
            // lblRegion
            // 
            lblRegion.AutoSize = true;
            lblRegion.Location = new Point(240, 15);
            lblRegion.Name = "lblRegion";
            lblRegion.Size = new Size(59, 20);
            lblRegion.TabIndex = 2;
            lblRegion.Text = "Región:";
            // 
            // cmbRegion
            // 
            cmbRegion.Location = new Point(310, 12);
            cmbRegion.Name = "cmbRegion";
            cmbRegion.Size = new Size(150, 28);
            cmbRegion.TabIndex = 3;
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(490, 12);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(100, 28);
            btnCargar.TabIndex = 4;
            btnCargar.Text = "Cargar Datos";
            btnCargar.Click += BtnCargar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(600, 12);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(80, 28);
            btnLimpiar.TabIndex = 5;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Click += BtnLimpiar_Click;
            // 
            // btnExportar
            // 
            btnExportar.Location = new Point(686, 3);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(100, 35);
            btnExportar.TabIndex = 6;
            btnExportar.Text = "Exportar";
            btnExportar.Click += BtnExportar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(942, 3);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(80, 33);
            btnSalir.TabIndex = 7;
            btnSalir.Text = "Salir";
            btnSalir.Click += BtnSalir_Click;
            // 
            // tabGraficos
            // 
            tabGraficos.Location = new Point(4, 29);
            tabGraficos.Name = "tabGraficos";
            tabGraficos.Size = new Size(1192, 667);
            tabGraficos.TabIndex = 1;
            tabGraficos.Text = "Gráficas de Análisis";

            // =====================
            // CHART 1
            // =====================
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chart1.Location = new Point(20, 20);
            chart1.Size = new Size(350, 250);
            chart1.ChartAreas.Add(new System.Windows.Forms.DataVisualization.Charting.ChartArea("Area1"));
            chart1.Series.Add("Ventas por Región");
            chart1.Series["Ventas por Región"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            tabGraficos.Controls.Add(chart1);

            // =====================
            // CHART 2
            // =====================
            chart2 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chart2.Location = new Point(400, 20);
            chart2.Size = new Size(350, 250);
            chart2.ChartAreas.Add(new System.Windows.Forms.DataVisualization.Charting.ChartArea("Area1"));
            chart2.Series.Add("Ventas por Mes");
            chart2.Series["Ventas por Mes"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            tabGraficos.Controls.Add(chart2);

            // =====================
            // CHART 3
            // =====================
            chart3 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chart3.Location = new Point(780, 20);
            chart3.Size = new Size(350, 250);
            chart3.ChartAreas.Add(new System.Windows.Forms.DataVisualization.Charting.ChartArea("Area1"));
            chart3.Series.Add("Importancia");
            chart3.Series["Importancia"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            tabGraficos.Controls.Add(chart3);

            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 700);
            Controls.Add(tabControl);
            Name = "Form1";
            Text = "Sistema de Gestión de Ventas y Análisis de Datos";
            Load += Form1_Load;
            tabControl.ResumeLayout(false);
            tabTabular.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            panelFiltros.ResumeLayout(false);
            panelFiltros.PerformLayout();
            ResumeLayout(false);

        }

        private DataGridView dgvDatos;
        private ComboBox cmbMes;
        private ComboBox cmbRegion;
        private Button btnCargar;
        private Button btnLimpiar;
        private Button btnExportar;
        private Button btnSalir;
        private TabControl tabControl;
        private TabPage tabTabular;
        private Panel panelFiltros;
        private Label lblMes;
        private Label lblRegion;
        private TabPage tabGraficos;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart3;
        private Button btnAbrir;
    }
}
