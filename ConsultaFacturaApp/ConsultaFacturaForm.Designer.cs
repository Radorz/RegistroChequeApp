using System.Windows.Forms;

namespace ConsultaFacturaApp
{
    partial class ConsultaFacturaForm
    {
        private System.ComponentModel.IContainer components = null;

        private ToolStrip toolStrip;
        private ToolStripButton btnBuscar;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton btnZoomIn;
        private ToolStripButton btnZoomOut;
        private ToolStripButton btnAjustar;
        private ToolStripButton btnRotar;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton btnAbrirCarpeta;
        private ToolStripButton btnCopiarRuta;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;

        private Panel panelTop;
        private Label lblCedula;
        private TextBox txtCedula;
        private Label lblFactura;
        private TextBox txtFactura;
        private Button btnBuscarTop;

        private Panel panelImage;
        private PictureBox pictureBox;

        private float _zoomFactor = 1.0f;

        /// <summary>
        /// Diseña y coloca los controles
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // === ToolStrip ===
            this.toolStrip = new ToolStrip();
            this.btnBuscar = new ToolStripButton("🔎 Buscar");
            this.toolStripSeparator1 = new ToolStripSeparator();
            this.btnZoomIn = new ToolStripButton("＋ Zoom");
            this.btnZoomOut = new ToolStripButton("－ Zoom");
            this.btnAjustar = new ToolStripButton("🖼 Ajustar");
            this.btnRotar = new ToolStripButton("🔄 Rotar");
            this.toolStripSeparator2 = new ToolStripSeparator();
            this.btnAbrirCarpeta = new ToolStripButton("📂 Abrir carpeta");
            this.btnCopiarRuta = new ToolStripButton("🔗 Copiar ruta");

            this.toolStrip.Items.AddRange(new ToolStripItem[] {
                this.btnBuscar,
                this.toolStripSeparator1,
                this.btnZoomIn, this.btnZoomOut, this.btnAjustar, this.btnRotar,
                this.toolStripSeparator2,
                this.btnAbrirCarpeta, this.btnCopiarRuta
            });
            this.toolStrip.GripStyle = ToolStripGripStyle.Hidden;
            this.toolStrip.Dock = DockStyle.Top;

            // === StatusStrip ===
            this.statusStrip = new StatusStrip();
            this.lblStatus = new ToolStripStatusLabel("Listo.");
            this.statusStrip.Items.Add(this.lblStatus);

            // === Panel Top (filtros) ===
            this.panelTop = new Panel();
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 52;

            this.lblCedula = new Label();
            this.lblCedula.Text = "Cédula:";
            this.lblCedula.AutoSize = true;
            this.lblCedula.Left = 12;
            this.lblCedula.Top = 18;

            this.txtCedula = new TextBox();
            this.txtCedula.Left = 70;
            this.txtCedula.Top = 14;
            this.txtCedula.Width = 160;

            this.lblFactura = new Label();
            this.lblFactura.Text = "No. Factura (opcional):";
            this.lblFactura.AutoSize = true;
            this.lblFactura.Left = 240;
            this.lblFactura.Top = 18;

            this.txtFactura = new TextBox();
            this.txtFactura.Left = 400;
            this.txtFactura.Top = 14;
            this.txtFactura.Width = 160;

            this.btnBuscarTop = new Button();
            this.btnBuscarTop.Text = "🔎 Buscar";
            this.btnBuscarTop.Left = 570;
            this.btnBuscarTop.Top = 12;
            this.btnBuscarTop.Width = 100;

            this.panelTop.Controls.AddRange(new Control[] {
                this.lblCedula, this.txtCedula, this.lblFactura, this.txtFactura, this.btnBuscarTop
            });

            // === Panel Imagen (scroll + zoom) ===
            this.panelImage = new Panel();
            this.panelImage.Dock = DockStyle.Fill;
            this.panelImage.AutoScroll = true;
            this.panelImage.BackColor = System.Drawing.Color.White;

            this.pictureBox = new PictureBox();
            this.pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            this.pictureBox.Left = 0;
            this.pictureBox.Top = 0;
            this.pictureBox.Width = 800;
            this.pictureBox.Height = 1000;

            this.panelImage.Controls.Add(this.pictureBox);

            // === Form ===
            this.Text = "Consulta de Factura Digitalizada";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new System.Drawing.Size(900, 600);

            this.Controls.Add(this.panelImage);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.toolStrip);
            this.Controls.Add(this.statusStrip);

            // === Eventos ===
            this.Load += new System.EventHandler(this.ConsultaFacturaForm_Load);

            this.btnBuscar.Click += new System.EventHandler(this.BtnBuscar_Click);
            this.btnBuscarTop.Click += new System.EventHandler(this.BtnBuscar_Click);

            this.btnZoomIn.Click += new System.EventHandler(this.BtnZoomIn_Click);
            this.btnZoomOut.Click += new System.EventHandler(this.BtnZoomOut_Click);
            this.btnAjustar.Click += new System.EventHandler(this.BtnAjustar_Click);
            this.btnRotar.Click += new System.EventHandler(this.BtnRotar_Click);
            this.btnAbrirCarpeta.Click += new System.EventHandler(this.BtnAbrirCarpeta_Click);
            this.btnCopiarRuta.Click += new System.EventHandler(this.BtnCopiarRuta_Click);
        }
    }
}
