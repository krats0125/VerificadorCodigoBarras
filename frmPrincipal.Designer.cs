namespace VerificadorCodigosBarra
{
    partial class frmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        // Nuestros controles:
        private System.Windows.Forms.TextBox txtCodigoBarras;
        private System.Windows.Forms.Label lblPromociones;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            txtCodigoBarras = new TextBox();
            lblPromociones = new Label();
            btnCerrar = new Button();
            label1 = new Label();
            Imagen = new PictureBox();
            PanelProducto = new Panel();
            pnlImagen = new Panel();
            txtUMedida2 = new Label();
            txtPrecioOferta = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            txtMensajeOferta = new Label();
            txtPrecio = new Label();
            txtUMedida = new Label();
            txtDecuento = new Label();
            txtReferencia = new Label();
            txtIdReferencia = new Label();
            label5 = new Label();
            PnlCalculo = new Panel();
            panelDefault = new Panel();
            pictureBox1 = new PictureBox();
            pnlbusqueda = new Panel();
            ((System.ComponentModel.ISupportInitialize)Imagen).BeginInit();
            PanelProducto.SuspendLayout();
            pnlImagen.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panelDefault.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlbusqueda.SuspendLayout();
            SuspendLayout();
            // 
            // txtCodigoBarras
            // 
            txtCodigoBarras.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            txtCodigoBarras.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtCodigoBarras.Location = new Point(429, 83);
            txtCodigoBarras.Margin = new Padding(4, 5, 4, 5);
            txtCodigoBarras.Name = "txtCodigoBarras";
            txtCodigoBarras.Size = new Size(605, 38);
            txtCodigoBarras.TabIndex = 0;
            txtCodigoBarras.TextAlign = HorizontalAlignment.Center;
            txtCodigoBarras.KeyDown += txtCodigoBarras_KeyDown;
            // 
            // lblPromociones
            // 
            lblPromociones.AutoSize = true;
            lblPromociones.BackColor = Color.White;
            lblPromociones.Font = new Font("Microsoft Sans Serif", 16F);
            lblPromociones.Location = new Point(7, 9);
            lblPromociones.Margin = new Padding(4, 0, 4, 0);
            lblPromociones.Name = "lblPromociones";
            lblPromociones.Size = new Size(78, 31);
            lblPromociones.TabIndex = 1;
            lblPromociones.Text = "Prom";
            lblPromociones.Visible = false;
            // 
            // btnCerrar
            // 
            btnCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            btnCerrar.Location = new Point(1254, 83);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(144, 34);
            btnCerrar.TabIndex = 3;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(82, 245);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(221, 46);
            label1.TabIndex = 5;
            label1.Text = "Id Referencia";
            // 
            // Imagen
            // 
            Imagen.BackgroundImageLayout = ImageLayout.Stretch;
            Imagen.Dock = DockStyle.Fill;
            Imagen.Location = new Point(0, 0);
            Imagen.Name = "Imagen";
            Imagen.Size = new Size(599, 574);
            Imagen.TabIndex = 6;
            Imagen.TabStop = false;
            // 
            // PanelProducto
            // 
            PanelProducto.Controls.Add(pnlImagen);
            PanelProducto.Controls.Add(panel1);
            PanelProducto.Controls.Add(PnlCalculo);
            PanelProducto.Location = new Point(0, 0);
            PanelProducto.Name = "PanelProducto";
            PanelProducto.Size = new Size(1462, 574);
            PanelProducto.TabIndex = 8;
            // 
            // pnlImagen
            // 
            pnlImagen.Controls.Add(txtUMedida2);
            pnlImagen.Controls.Add(txtPrecioOferta);
            pnlImagen.Controls.Add(lblPromociones);
            pnlImagen.Controls.Add(Imagen);
            pnlImagen.Dock = DockStyle.Fill;
            pnlImagen.Location = new Point(556, 0);
            pnlImagen.Name = "pnlImagen";
            pnlImagen.Size = new Size(599, 574);
            pnlImagen.TabIndex = 17;
            // 
            // txtUMedida2
            // 
            txtUMedida2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtUMedida2.BackColor = Color.Yellow;
            txtUMedida2.FlatStyle = FlatStyle.Flat;
            txtUMedida2.Font = new Font("Comic Sans MS", 40.2F, FontStyle.Bold);
            txtUMedida2.ForeColor = Color.Maroon;
            txtUMedida2.Location = new Point(397, 0);
            txtUMedida2.Margin = new Padding(4, 0, 4, 0);
            txtUMedida2.Name = "txtUMedida2";
            txtUMedida2.Size = new Size(202, 176);
            txtUMedida2.TabIndex = 16;
            txtUMedida2.Text = "UND";
            txtUMedida2.TextAlign = ContentAlignment.MiddleCenter;
            txtUMedida2.Visible = false;
            // 
            // txtPrecioOferta
            // 
            txtPrecioOferta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPrecioOferta.BackColor = Color.Yellow;
            txtPrecioOferta.FlatStyle = FlatStyle.Flat;
            txtPrecioOferta.Font = new Font("Comic Sans MS", 37.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPrecioOferta.ForeColor = Color.Maroon;
            txtPrecioOferta.Location = new Point(0, 0);
            txtPrecioOferta.Margin = new Padding(4, 0, 4, 0);
            txtPrecioOferta.Name = "txtPrecioOferta";
            txtPrecioOferta.Size = new Size(407, 176);
            txtPrecioOferta.TabIndex = 15;
            txtPrecioOferta.Text = "$ ###.###";
            txtPrecioOferta.TextAlign = ContentAlignment.MiddleLeft;
            txtPrecioOferta.Visible = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(txtPrecio);
            panel1.Controls.Add(txtUMedida);
            panel1.Controls.Add(txtDecuento);
            panel1.Controls.Add(txtReferencia);
            panel1.Controls.Add(txtIdReferencia);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(556, 574);
            panel1.TabIndex = 16;
            // 
            // panel2
            // 
            panel2.Controls.Add(txtMensajeOferta);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 470);
            panel2.Name = "panel2";
            panel2.Size = new Size(556, 104);
            panel2.TabIndex = 15;
            // 
            // txtMensajeOferta
            // 
            txtMensajeOferta.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtMensajeOferta.Location = new Point(63, 17);
            txtMensajeOferta.Name = "txtMensajeOferta";
            txtMensajeOferta.Size = new Size(426, 64);
            txtMensajeOferta.TabIndex = 0;
            txtMensajeOferta.Text = "label2";
            txtMensajeOferta.TextAlign = ContentAlignment.MiddleCenter;
            txtMensajeOferta.Visible = false;
            // 
            // txtPrecio
            // 
            txtPrecio.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPrecio.Location = new Point(29, 352);
            txtPrecio.Margin = new Padding(4, 0, 4, 0);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(324, 115);
            txtPrecio.TabIndex = 4;
            txtPrecio.Text = "$ ###.###";
            txtPrecio.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtUMedida
            // 
            txtUMedida.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtUMedida.Location = new Point(336, 352);
            txtUMedida.Margin = new Padding(4, 0, 4, 0);
            txtUMedida.Name = "txtUMedida";
            txtUMedida.Size = new Size(189, 115);
            txtUMedida.TabIndex = 14;
            txtUMedida.Text = "UND";
            txtUMedida.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtDecuento
            // 
            txtDecuento.AutoSize = true;
            txtDecuento.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            txtDecuento.Location = new Point(351, 306);
            txtDecuento.Margin = new Padding(4, 0, 4, 0);
            txtDecuento.Name = "txtDecuento";
            txtDecuento.Size = new Size(40, 46);
            txtDecuento.TabIndex = 12;
            txtDecuento.Text = "0";
            // 
            // txtReferencia
            // 
            txtReferencia.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtReferencia.Location = new Point(4, 6);
            txtReferencia.Margin = new Padding(4, 0, 4, 0);
            txtReferencia.Name = "txtReferencia";
            txtReferencia.Size = new Size(548, 229);
            txtReferencia.TabIndex = 11;
            txtReferencia.Text = "Leche Entera Colanta Refrigerada x 1 lt";
            txtReferencia.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtIdReferencia
            // 
            txtIdReferencia.AutoSize = true;
            txtIdReferencia.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            txtIdReferencia.Location = new Point(336, 245);
            txtIdReferencia.Margin = new Padding(4, 0, 4, 0);
            txtIdReferencia.Name = "txtIdReferencia";
            txtIdReferencia.Size = new Size(80, 46);
            txtIdReferencia.TabIndex = 10;
            txtIdReferencia.Text = "704";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(82, 306);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(183, 46);
            label5.TabIndex = 9;
            label5.Text = "Descuento";
            // 
            // PnlCalculo
            // 
            PnlCalculo.Dock = DockStyle.Right;
            PnlCalculo.Location = new Point(1155, 0);
            PnlCalculo.Name = "PnlCalculo";
            PnlCalculo.Size = new Size(307, 574);
            PnlCalculo.TabIndex = 15;
            // 
            // panelDefault
            // 
            panelDefault.BackColor = Color.White;
            panelDefault.Controls.Add(pictureBox1);
            panelDefault.Location = new Point(0, 7);
            panelDefault.Name = "panelDefault";
            panelDefault.Size = new Size(1462, 567);
            panelDefault.TabIndex = 9;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Location = new Point(495, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(660, 553);
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // pnlbusqueda
            // 
            pnlbusqueda.Controls.Add(btnCerrar);
            pnlbusqueda.Controls.Add(txtCodigoBarras);
            pnlbusqueda.Dock = DockStyle.Bottom;
            pnlbusqueda.Location = new Point(0, 580);
            pnlbusqueda.Name = "pnlbusqueda";
            pnlbusqueda.Size = new Size(1462, 158);
            pnlbusqueda.TabIndex = 10;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1462, 738);
            Controls.Add(pnlbusqueda);
            Controls.Add(PanelProducto);
            Controls.Add(panelDefault);
            Margin = new Padding(4, 5, 4, 5);
            Name = "frmPrincipal";
            Text = "SuperMercado - Pantalla Principal";
            Load += frmPrincipal_Load;
            ((System.ComponentModel.ISupportInitialize)Imagen).EndInit();
            PanelProducto.ResumeLayout(false);
            pnlImagen.ResumeLayout(false);
            pnlImagen.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panelDefault.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlbusqueda.ResumeLayout(false);
            pnlbusqueda.PerformLayout();
            ResumeLayout(false);
        }

        private Button btnCerrar;
        private Label label1;
        private PictureBox Imagen;
        private Panel PanelProducto;
        private Label txtDecuento;
        private Label txtReferencia;
        private Label txtIdReferencia;
        private Label label5;
        private Panel panelDefault;
        private PictureBox pictureBox1;
        private Label txtUMedida;
        private Label txtPrecio;
        private Panel pnlImagen;
        private Panel panel1;
        private Panel PnlCalculo;
        private Panel pnlbusqueda;
        private Label txtPrecioOferta;
        private Label txtUMedida2;
        private Panel panel2;
        private Label txtMensajeOferta;
    }
}