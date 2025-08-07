namespace RegistroChequeApp
{
    partial class RegistroChequeForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtNoCheque;
        private System.Windows.Forms.TextBox txtConcepto;
        private System.Windows.Forms.TextBox txtCedula;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.TextBox txtMontoNumero;
        private System.Windows.Forms.TextBox txtMontoLetra;
        private System.Windows.Forms.TextBox txtFactura;
        private System.Windows.Forms.Button btnVerFactura;
        /// <summary>
        /// Required designer variable.
        /// </summary>

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtNoCheque = new TextBox();
            this.txtConcepto = new TextBox();
            this.txtCedula = new TextBox();
            this.dtpFecha = new DateTimePicker();
            this.txtMontoNumero = new TextBox();
            this.txtMontoLetra = new TextBox();
            this.txtFactura = new TextBox();
            this.btnVerFactura = new Button();

            this.SuspendLayout();

            // txtNoCheque
            this.txtNoCheque.Location = new System.Drawing.Point(150, 20);
            this.txtNoCheque.Size = new System.Drawing.Size(200, 22);

            // txtConcepto
            this.txtConcepto.Location = new System.Drawing.Point(150, 60);
            this.txtConcepto.Size = new System.Drawing.Size(200, 22);

            // txtCedula
            this.txtCedula.Location = new System.Drawing.Point(150, 100);
            this.txtCedula.Size = new System.Drawing.Size(200, 22);

            // dtpFecha
            this.dtpFecha.Location = new System.Drawing.Point(150, 140);
            this.dtpFecha.Size = new System.Drawing.Size(200, 22);

            // txtMontoNumero
            this.txtMontoNumero.Location = new System.Drawing.Point(150, 180);
            this.txtMontoNumero.Size = new System.Drawing.Size(200, 22);

            // txtMontoLetra
            this.txtMontoLetra.Location = new System.Drawing.Point(150, 220);
            this.txtMontoLetra.Size = new System.Drawing.Size(200, 22);

            // txtFactura
            this.txtFactura.Location = new System.Drawing.Point(150, 260);
            this.txtFactura.Size = new System.Drawing.Size(200, 22);

            // btnVerFactura
            this.btnVerFactura.Location = new System.Drawing.Point(150, 310);
            this.btnVerFactura.Size = new System.Drawing.Size(200, 30);
            this.btnVerFactura.Text = "📄 Ver Factura";
            this.btnVerFactura.Click += new EventHandler(this.btnVerFactura_Click);

            // Labels
            AddLabel("No. Cheque:", 30, 20);
            AddLabel("Concepto:", 30, 60);
            AddLabel("Cédula Cliente:", 30, 100);
            AddLabel("Fecha de Pago:", 30, 140);
            AddLabel("Monto (Número):", 30, 180);
            AddLabel("Monto (Letra):", 30, 220);
            AddLabel("Factura Pagada:", 30, 260);

            // Form
            this.ClientSize = new System.Drawing.Size(400, 370);
            this.Controls.AddRange(new Control[] {
        txtNoCheque, txtConcepto, txtCedula, dtpFecha,
        txtMontoNumero, txtMontoLetra, txtFactura, btnVerFactura
    });
            this.Text = "Registro de Cheque";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void AddLabel(string text, int x, int y)
        {
            var lbl = new Label();
            lbl.Text = text;
            lbl.Location = new System.Drawing.Point(x, y);
            lbl.AutoSize = true;
            this.Controls.Add(lbl);
        }
        #endregion
    }
}