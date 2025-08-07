using System;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ConsultaFacturaApp
{
    public partial class ConsultaFacturaForm : Form
    {
        private readonly string _argCedula;
        private readonly string _argExtra; // noFactura o ruta
        private string _imageRoot;
        private string[] _exts;
        private string _currentImagePath = null;
        private float _rotation = 0f;

        public ConsultaFacturaForm(string cedula, string extra)
        {
            _argCedula = cedula?.Trim() ?? "";
            _argExtra = extra?.Trim() ?? "";
            InitializeComponent();
        }

        private void ConsultaFacturaForm_Load(object sender, EventArgs e)
        {
            _imageRoot = ConfigurationManager.AppSettings["ImageRootPath"] ?? @"C:\FacturasDigitalizadas";
            _exts = (ConfigurationManager.AppSettings["ImageExtensions"] ?? ".jpg,.jpeg,.png,.bmp,.tif,.tiff")
                        .Split(',')
                        .Select(x => x.Trim().ToLower())
                        .ToArray();

            txtCedula.Text = _argCedula;

            // Si el segundo argumento es una ruta válida, cargarla directo
            if (!string.IsNullOrWhiteSpace(_argExtra) && File.Exists(_argExtra))
            {
                CargarImagen(_argExtra);
                return;
            }

            // Si vino cédula (y quizá No. factura) por línea de comandos, buscar
            if (!string.IsNullOrWhiteSpace(_argCedula))
            {
                txtFactura.Text = _argExtra; // si era No. factura
                BuscarYMostrar();
            }
            else
            {
                SetStatus("Listo. Introduce Cédula y presiona Buscar.");
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            BuscarYMostrar();
        }

        private void BuscarYMostrar()
        {
            try
            {
                string cedula = txtCedula.Text.Trim();
                string noFactura = txtFactura.Text.Trim();

                if (string.IsNullOrWhiteSpace(cedula))
                {
                    MessageBox.Show("Ingrese la cédula del cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 1) Si noFactura está presente, patrón más específico
                string[] candidatos;
                if (!string.IsNullOrWhiteSpace(noFactura))
                {
                    candidatos = BuscarArchivos(
                        Path.Combine(_imageRoot, $"{cedula}-{noFactura}")
                    );
                }
                else
                {
                    candidatos = BuscarArchivos(
                        Path.Combine(_imageRoot, cedula)
                    );
                }

                if (candidatos.Length == 0)
                {
                    // Intento adicional: subcarpeta por cédula
                    var folderCedula = Path.Combine(_imageRoot, cedula);
                    if (Directory.Exists(folderCedula))
                    {
                        candidatos = _exts.SelectMany(ext => Directory.GetFiles(folderCedula, $"*{ext}", SearchOption.AllDirectories))
                                          .ToArray();
                    }
                }

                if (candidatos.Length == 0)
                {
                    MessageBox.Show("No se encontró imagen de factura para los datos especificados.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    SetStatus("Sin resultados.");
                    return;
                }

                // Estrategia: tomar el más reciente
                var seleccionado = candidatos
                    .Select(p => new FileInfo(p))
                    .OrderByDescending(fi => fi.LastWriteTimeUtc)
                    .First().FullName;

                CargarImagen(seleccionado);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetStatus("Error al buscar.");
            }
        }

        private string[] BuscarArchivos(string basePatternWithoutExt)
        {
            // Busca basePatternWithoutExt.* con extensiones permitidas
            var resultados = _exts
                .Select(ext => basePatternWithoutExt + ext)
                .Where(File.Exists)
                .ToList();

            // Además, permitir patrones como basePatternWithoutExt-*.ext
            foreach (var ext in _exts)
            {
                var dir = Path.GetDirectoryName(basePatternWithoutExt) ?? _imageRoot;
                var file = Path.GetFileName(basePatternWithoutExt);
                if (string.IsNullOrEmpty(file)) file = "*";
                var glob = Path.Combine(dir, file + "-*" + ext);
                var hits = Directory.GetFiles(dir, Path.GetFileName(glob), SearchOption.TopDirectoryOnly);
                resultados.AddRange(hits);
            }

            return resultados.Distinct().ToArray();
        }

        private void CargarImagen(string path)
        {
            try
            {
                // Liberar imagen previa si la hubiera
                if (pictureBox.Image != null)
                {
                    var old = pictureBox.Image;
                    pictureBox.Image = null;
                    old.Dispose();
                }

                _currentImagePath = path;
                _zoomFactor = 1.0f;
                _rotation = 0f;

                // Cargar imagen
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    pictureBox.Image = Image.FromStream(fs);
                }

                AjustarALaVentana();
                SetStatus($"Mostrando: {path}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar la imagen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetStatus("Error al cargar imagen.");
            }
        }

        private void SetStatus(string msg)
        {
            lblStatus.Text = msg;
        }

        // === Acciones de UI ===
        private void BtnZoomIn_Click(object sender, EventArgs e)
        {
            if (pictureBox.Image == null) return;
            _zoomFactor = Math.Min(_zoomFactor + 0.1f, 5.0f);
            AplicarZoom();
        }

        private void BtnZoomOut_Click(object sender, EventArgs e)
        {
            if (pictureBox.Image == null) return;
            _zoomFactor = Math.Max(_zoomFactor - 0.1f, 0.2f);
            AplicarZoom();
        }

        private void BtnAjustar_Click(object sender, EventArgs e)
        {
            if (pictureBox.Image == null) return;
            AjustarALaVentana();
        }

        private void BtnRotar_Click(object sender, EventArgs e)
        {
            if (pictureBox.Image == null) return;

            _rotation = (_rotation + 90f) % 360f;

            // Rotar la imagen en memoria
            var img = pictureBox.Image;
            img.RotateFlip(RotateFlipType.Rotate90FlipNone);
            pictureBox.Image = img;

            // Tras rotar, conviene reajustar
            AjustarALaVentana();
        }

        private void BtnAbrirCarpeta_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(_currentImagePath) && File.Exists(_currentImagePath))
                {
                    Process.Start("explorer.exe", $"/select,\"{_currentImagePath}\"");
                }
                else
                {
                    // Abrir raíz
                    if (Directory.Exists(_imageRoot))
                        Process.Start("explorer.exe", _imageRoot);
                }
            }
            catch { /* noop */ }
        }

        private void BtnCopiarRuta_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_currentImagePath))
            {
                Clipboard.SetText(_currentImagePath);
                SetStatus("Ruta copiada al portapapeles.");
            }
        }

        private void AjustarALaVentana()
        {
            if (pictureBox.Image == null) return;

            // Ajuste proporcional a tamaño del panel visible
            var img = pictureBox.Image;
            var vp = panelImage.ClientSize;

            if (img.Width == 0 || img.Height == 0 || vp.Width == 0 || vp.Height == 0) return;

            double ratioImg = (double)img.Width / img.Height;
            double ratioPan = (double)vp.Width / vp.Height;

            int newW, newH;
            if (ratioPan > ratioImg)
            {
                newH = (int)(vp.Height * 0.95);
                newW = (int)(newH * ratioImg);
            }
            else
            {
                newW = (int)(vp.Width * 0.95);
                newH = (int)(newW / ratioImg);
            }

            pictureBox.Width = newW;
            pictureBox.Height = newH;
            pictureBox.Left = (vp.Width - newW) / 2;
            pictureBox.Top = (vp.Height - newH) / 2;

            _zoomFactor = 1.0f;
            panelImage.AutoScrollPosition = new System.Drawing.Point(0, 0);
        }

        private void AplicarZoom()
        {
            if (pictureBox.Image == null) return;

            int baseW = pictureBox.Image.Width;
            int baseH = pictureBox.Image.Height;

            int newW = (int)(baseW * _zoomFactor);
            int newH = (int)(baseH * _zoomFactor);

            pictureBox.Width = newW;
            pictureBox.Height = newH;

            // Centrar si la imagen es más pequeña que el panel
            var vp = panelImage.ClientSize;
            pictureBox.Left = Math.Max((vp.Width - newW) / 2, 0);
            pictureBox.Top = Math.Max((vp.Height - newH) / 2, 0);
        }
    }
}
