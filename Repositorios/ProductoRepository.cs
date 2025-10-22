using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Quic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using VerificadorCodigosBarra.Modelos;

namespace VerificadorCodigosBarra.Repositorios
{
    public class ProductoRepository
    {

        public Producto buscarProducto(string codigobarras) 
        {

            Producto producto = new Producto();

            CONEXION cn = new CONEXION();
            string query = $@"select r.IdReferencia, r.Referencia,r.IdUnidad as UMedida, r.Estado, r.Descuento, r.PrecioVenta1 as Precio, 0 as Stock, g.Grupo as Categoria
                               from referencias r
                               inner join CodigoBarras c on c.IdReferencia = r.IdReferencia
                               inner join Grupos g on g.IdGrupo = r.IdGrupo
                               where c.Barcode = '{7707222550643}'";
            try
            {
                using (SqlConnection conexion = new SqlConnection(cn.ConexionRibiSoft()))
                {
                    conexion.Open();

                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        SqlDataReader rd = cmd.ExecuteReader();

                        if (rd != null)
                        {
                            producto.Idreferencia = rd["Idreferencia"].ToString();
                            producto.Referencia = rd["Referencia"].ToString();
                            producto.Precio = Convert.ToDecimal(rd["Precio"]);
                            producto.Descuento = Convert.ToDouble(rd["Descuento"]);
                            producto.Stock = Convert.ToInt32(rd["Stock"]);
                            producto.Estado = Convert.ToBoolean(rd["Estado"]);
                            producto.UMedida = rd["UMedida"].ToString();
                            producto.Categoria = rd["Categoria"].ToString();
                            producto.UrlImagen = rd["UrlImagen"].ToString();


                        }
                    }

                }
            }
            catch (Exception)
            {

               return new Producto();
            }
            


            return producto;
        
        }
        public Producto BuscarProductoPagina(string codigoBarras)
        {
            // Crear objeto resultado
            var producto = new Producto();

            // Tu clase/objeto de conexión
            var cn = new CONEXION();

            // Usar consulta con parámetros para evitar inyección SQL
            string query = @"
        SELECT p.PLU AS IdReferencia,
               p.Nombre AS Referencia,
               p.Precio,
               p.DctoPorcentaje AS Descuento,
               p.Stock,
               p.Presentacion AS UMedida,
               p.Activo AS Estado,
               c.Descripcion AS Categoria,
               CONCAT(p.RutaImagen, '/', p.NombreImagen) AS UrlImagen,
               co.CodBarras as CodigoBarras
        FROM Producto p
        INNER JOIN Categoria c 
            ON p.IdCategoria = c.IdCategoria
        INNER JOIN CodigoBarras co 
            ON co.PLU = p.PLU
         WHERE co.CodBarras = @CodBarras";
            try
            {
                using (SqlConnection conexion = new SqlConnection(cn.ConexionAzure()))
                {
                    conexion.Open();

                    // Preparar el comando y asignarle el parámetro de entrada
                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@CodBarras", codigoBarras);

                        // Ejecutar el comando
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            // Si hay filas, leer la primera (o usar while si necesitas múltiples)
                            if (rd.Read())
                            {
                                // Mapear los campos del DataReader al objeto Producto
                                producto.Idreferencia = rd["IdReferencia"]?.ToString();
                                producto.Referencia = rd["Referencia"]?.ToString();
                                producto.Precio = rd["Precio"] != DBNull.Value
                                                        ? Convert.ToDecimal(rd["Precio"])
                                                        : 0m;
                                producto.Descuento = rd["Descuento"] != DBNull.Value
                                                        ? Convert.ToDouble(rd["Descuento"])
                                                        : 0d;
                                producto.Stock = rd["Stock"] != DBNull.Value
                                                        ? Convert.ToInt32(rd["Stock"])
                                                        : 0;
                                producto.Estado = rd["Estado"] != DBNull.Value
                                                        ? Convert.ToBoolean(rd["Estado"])
                                                        : false;
                                producto.UMedida = rd["UMedida"]?.ToString();
                                producto.Categoria = rd["Categoria"]?.ToString();
                                producto.UrlImagen = rd["UrlImagen"]?.ToString();
                                producto.CodigoBarras = rd["CodigoBarras"]?.ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo del error: loguear, relanzar la excepción, etc.
                // Aquí, por simplicidad, retornamos un objeto nuevo.
                // Puedes modificar esta parte según tu necesidad.
                return new Producto();
            }

            return producto;
        }

        public List<Producto> ListarProductoPagina()
        {
            var productos = new List<Producto>();
            var cn = new CONEXION();

            // Consulta para traer todos los productos
            string query = @"
        SELECT p.PLU AS IdReferencia,
               p.Nombre AS Referencia,
               p.Precio,
               p.DctoPorcentaje AS Descuento,
               p.Stock,
               p.Presentacion AS UMedida,
               p.Activo AS Estado,
               c.Descripcion AS Categoria,
               CONCAT(p.RutaImagen, '/', p.NombreImagen) AS UrlImagen,
               co.CodBarras AS CodigoBarras
        FROM Producto p
        INNER JOIN Categoria c ON p.IdCategoria = c.IdCategoria
        INNER JOIN CodigoBarras co ON co.PLU = p.PLU
    ";

            try
            {
                using (SqlConnection conexion = new SqlConnection(cn.ConexionAzure()))
                {
                    conexion.Open();

                    using (SqlCommand cmd = new SqlCommand(query, conexion))
                    {
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            while (rd.Read())
                            {
                                // Crear un nuevo objeto Producto por cada fila
                                var producto = new Producto
                                {
                                    Idreferencia = rd["IdReferencia"]?.ToString(),
                                    Referencia = rd["Referencia"]?.ToString(),
                                    Precio = rd["Precio"] != DBNull.Value
                                                   ? Convert.ToDecimal(rd["Precio"])
                                                   : 0m,
                                    Descuento = rd["Descuento"] != DBNull.Value
                                                   ? Convert.ToDouble(rd["Descuento"])
                                                   : 0d,
                                    Stock = rd["Stock"] != DBNull.Value
                                                   ? Convert.ToInt32(rd["Stock"])
                                                   : 0,
                                    Estado = rd["Estado"] != DBNull.Value
                                                   ? Convert.ToBoolean(rd["Estado"])
                                                   : false,
                                    UMedida = rd["UMedida"]?.ToString(),
                                    Categoria = rd["Categoria"]?.ToString(),
                                    UrlImagen = rd["UrlImagen"]?.ToString(),
                                    CodigoBarras = rd["CodigoBarras"]?.ToString()
                                };

                                // Agregar el producto a la lista
                                productos.Add(producto);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo del error (por ejemplo, loguearlo)
                // Retornamos la lista tal cual: puede llegar vacía si la excepción ocurre antes de llenar los datos
                return productos;
            }

            return productos;
        }


        public List<string> ListarImagenesCarrusel()
        {
            var lista = new List<string>();
            CONEXION cn = new CONEXION();
            using (var con = new SqlConnection(cn.ConexionAzure()))
            {
                con.Open();

                var cmd = new SqlCommand("SELECT CONCAT(p.RutaImagen, '/', p.NombreImagen) AS UrlImagen FROM producto p WHERE p.Promocion = 1", con);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(reader["UrlImagen"].ToString());
                }
            }
            return lista;
        }

    }
}
