namespace Proyect_Libros.Controladores
{
    using Proyect_Libros.Config;
    using Proyect_Libros.Modelos;
  //  using System.Data;
  //  using System.Data.SqlClient;
    using Microsoft.Data.SqlClient;

    public class Libros_Controller
    {
        private readonly conexion _cn;

        public Libros_Controller()
        {
            _cn = new conexion();
        }

        public List<Libro_Model> todos_libros()
        {
            var lista_libros = new List<Libro_Model>();

            using (var con = _cn.obtenerConexion())
            {
                con.Open();
                string cadena = "SELECT * FROM titles";

                using (var command = new SqlCommand(cadena, con))
                using (var lector = command.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        var libro = new Libro_Model
                        {
                            title_id = lector["title_id"].ToString(),
                            title = lector["title"].ToString(),
                            type = lector["type"].ToString(),
                            pub_id = lector["pub_id"].ToString(),
                            price = lector["price"] != DBNull.Value ? Convert.ToDecimal(lector["price"]) : 0,
                            advance = lector["advance"] != DBNull.Value ? Convert.ToDecimal(lector["advance"]) : 0,
                            royalty = lector["royalty"] != DBNull.Value ? Convert.ToInt32(lector["royalty"]) : 0,
                            ytd_sales = lector["ytd_sales"] != DBNull.Value ? Convert.ToInt32(lector["ytd_sales"]) : 0,
                            notes = lector["notes"].ToString(),
                            pubdate = lector["pubdate"] != DBNull.Value ? Convert.ToDateTime(lector["pubdate"]) : DateTime.MinValue
                        };

                        lista_libros.Add(libro);
                    }
                }
            }

            return lista_libros;
        }
    }
}

