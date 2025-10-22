using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Drawing.Design;
using System.Linq;
using System.Net;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using VerificadorCodigosBarra.Modelos;
using VerificadorCodigosBarra.Repositorios;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace VerificadorCodigosBarra
{
    public partial class frmPrincipal : Form
    {

        List<Producto> listaProductos;
        List<Producto> ProductosPromocion;
        private System.Windows.Forms.Timer _timer;
        private int _contadorSegundos = 0;  // Contador para medir 6 segundos

        private List<string> imagenesCarrusel;
        private int indiceActualCarrusel = 0;
        private System.Windows.Forms.Timer timerCarrusel;

        public frmPrincipal()
        {
            InitializeComponent();
            ConfigurarFormulario();
            ConfigurarTimer();
        }

        private void llenarDatos()
        {

            listaProductos = new ProductoRepository().ListarProductoPagina();
            ProductosPromocion = listaProductos.Where(x=>x.Descuento > 0).ToList();
            // Aquí simulamos una consulta a la base de datos para las imágenes del carrusel
            //imagenesCarrusel = new ProductoRepository().ListarImagenesCarrusel(); // Este método lo defines tú

            IniciarCarrusel();

        }

        private void ConfigurarFormulario()
        {
            
            this.FormBorderStyle = FormBorderStyle.Sizable;
           

            panelDefault.Visible = true;
            PanelProducto.Visible = false;

        }

        private void ConfigurarTimer()
        {
            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 1000; // 1 segundo
            _timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _contadorSegundos++;

            if (_contadorSegundos >= 4 )
            {
                timerCarrusel?.Start();// codigo para activar el codigo del carrusel
                panelDefault.Visible = true;
                panelDefault.Dock = DockStyle.Fill;

                //timerCarrusel?.Start(); 

                PanelProducto.Visible = false;
                PanelProducto.Dock = DockStyle.None;

                // Detenemos el timer y reiniciamos el contador
                //_timer.Stop();
                _contadorSegundos = 0;

                // Limpiar el TextBox de entrada para evitar confusiones
                txtCodigoBarras.Text = string.Empty;
            }
        }

        // Método que "simula" la obtención de información del producto desde la base de datos
        private async Task ObtenerInformacionProducto(string codigoBarras)
        {
            //timerCarrusel?.Stop(); // con este codigo paro el carrusel cuando se este mostrando un producto, y lo activo con el timer cuando se acaba de mostrar la imagen

            var producto = listaProductos.Where(p => p.CodigoBarras == codigoBarras).FirstOrDefault();

           await renderizarInformacionProducto(producto);

        }

        private async Task renderizarInformacionProducto(Producto producto)
        {
            if (producto != null)
            {

                txtIdReferencia.Text = producto.Idreferencia;
                txtReferencia.Text = producto.Referencia;
                txtUMedida.Text = producto.UMedida;
                txtPrecio.Text = producto.Precio.ToString("C0");
                txtDecuento.Text = producto.Descuento.ToString();

                if (producto.Descuento != 0)
                {
                    decimal precioOferta = producto.Precio * (1 - ((decimal)producto.Descuento / 100));

                    txtPrecioOferta.Text = precioOferta.ToString("C0");
                    txtPrecioOferta.Visible = true;
                    txtUMedida2.Text = producto.UMedida;
                    txtUMedida2.Visible = true;

                    txtPrecio.Text = producto.Precio.ToString("C0");
                    txtPrecio.Font = new Font(txtPrecio.Font, txtPrecio.Font.Style | FontStyle.Strikeout);
                }
                else
                {
                    txtPrecioOferta.Visible = false;
                    txtUMedida2.Visible = false;
                    txtPrecio.Font = new Font(txtPrecio.Font, txtPrecio.Font.Style | FontStyle.Regular);
                }

                panelDefault.Visible = false;
                panelDefault.Dock = DockStyle.None;
                PanelProducto.Visible = true;
                PanelProducto.Dock = DockStyle.Fill;



                await MostrarImagenEnPictureBox(producto.UrlImagen);

            }
           

        }

        // Este método es el evento KeyDown del TextBox donde se ingresa el código de barras
        // Muchos lectores de barras envían un "Enter" al finalizar el código, disparando este evento.
        private void txtCodigoBarras_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string codigo = txtCodigoBarras.Text.Trim();
                if (!string.IsNullOrEmpty(codigo))
                {
                    // Obtenemos la info del producto
                    ObtenerInformacionProducto(codigo);

                   
                    _contadorSegundos = 0;
                    _timer.Start();
                }
            }
        }

        // Panel Default Dimensiones 1085; 740
        // Panel Producto Dimenciones 1085; 740

        private async Task MostrarImagenEnPictureBox(string urlImagen)
        {
            try
            {
                using (WebClient wc = new WebClient())
                {
                    byte[] datos = wc.DownloadData(urlImagen);
                    using (MemoryStream ms = new MemoryStream(datos))
                    {
                        // Cargamos la imagen desde el Stream
                        Image img = Image.FromStream(ms);
                        Imagen.SizeMode = PictureBoxSizeMode.StretchImage;
                        Imagen.Image = img;
                        Imagen.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {


                pictureBox1.Visible = false;
            }
        }
        private async Task MostrarImagenEnPictureBox2(string urlImagen)
        {
            try
            {
                using (WebClient wc = new WebClient())
                {
                    byte[] datos = wc.DownloadData(urlImagen);
                    using (MemoryStream ms = new MemoryStream(datos))
                    {
                        // Cargamos la imagen desde el Stream
                        Image img = Image.FromStream(ms);
                        pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                        pictureBox1.Image = img;
                        pictureBox1.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {


                pictureBox1.Visible = false;
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            panelDefault.Visible = true;
            panelDefault.Dock = DockStyle.Fill;
            llenarDatos();
        }

        #region Codigo Carrusel
        private void IniciarCarrusel()
        {
           // if (imagenesCarrusel == null || imagenesCarrusel.Count == 0)
            if (ProductosPromocion == null || ProductosPromocion.Count == 0)
                return;

            timerCarrusel = new System.Windows.Forms.Timer();
            timerCarrusel.Interval = 4000; // 3 segundos
            timerCarrusel.Tick += (s, e) =>
            {
                if (panelDefault.Visible)
                {
                    MostrarImagenCarrusel(indiceActualCarrusel);
                    //indiceActualCarrusel = (indiceActualCarrusel + 1) % imagenesCarrusel.Count;
                    indiceActualCarrusel = (indiceActualCarrusel + 1) % ProductosPromocion.Count;
                }
            };
            timerCarrusel.Start();
        }

        private void MostrarImagenCarrusel(int indice)
        {
            //string urlImagen = imagenesCarrusel[indice];
            string urlImagen = ProductosPromocion[indice].UrlImagen;
            MostrarImagenEnPictureBox2(urlImagen);
        }

        
        #endregion
    }
}
