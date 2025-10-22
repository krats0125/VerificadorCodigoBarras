using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VerificadorCodigosBarra.Modelos
{
    public class Producto
    {

        public string Idreferencia { get; set; }
        public string Referencia { get; set; }
        public decimal Precio { get; set; }
        public double Descuento { get; set; }
        public int Stock { get; set; }
        public string UMedida { get; set; }
        public bool Estado { get; set; }
        public string Categoria { get; set; }
        public string UrlImagen { get; set; }
        public string CodigoBarras { get; set; }
        

    }
}
