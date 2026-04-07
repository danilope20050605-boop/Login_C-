using System.Data.SqlClient;
using System.Data;

namespace MVC_CineStar.Models
{
    public class UsuarioDAO
    {
        private readonly string _cadenaSql;

        public UsuarioDAO(string cadena)
        {
            _cadenaSql = cadena;
        }

        public bool Registrar(Usuario oUsuario)
        {
            bool registrado = false;

            using (SqlConnection cn = new SqlConnection(_cadenaSql))
            {
                string query = "INSERT INTO Usuarios(Nombre, Apellido, Correo, Password) " +
                               "VALUES(@nom, @ape, @correo, HASHBYTES('SHA2_256', @pass))";

                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@nom", oUsuario.Nombre);
                cmd.Parameters.AddWithValue("@ape", oUsuario.Apellido);
                cmd.Parameters.AddWithValue("@correo", oUsuario.Correo);
                cmd.Parameters.AddWithValue("@pass", oUsuario.Password);
                cmd.CommandType = CommandType.Text;

                try
                {
                    cn.Open();
                    int filasAfectadas = cmd.ExecuteNonQuery();
                    if (filasAfectadas > 0) registrado = true;
                }
                catch (Exception ex)
                {
                    registrado = false;
                }
            }
            return registrado;
        }

        public Usuario Validar(string correo, string clave)
        {
            Usuario objeto = null;

            using (SqlConnection cn = new SqlConnection(_cadenaSql))
            {
                string query = "SELECT IdUsuario, Nombre, Apellido, Correo FROM Usuarios " +
                               "WHERE Correo = @correo AND Password = HASHBYTES('SHA2_256', @pass) AND Activo = 1";

                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@correo", correo);
                cmd.Parameters.AddWithValue("@pass", clave);
                cmd.CommandType = CommandType.Text;

                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        objeto = new Usuario()
                        {
                            IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                            Nombre = dr["Nombre"].ToString(),
                            Apellido = dr["Apellido"].ToString(),
                            Correo = dr["Correo"].ToString()
                        };
                    }
                }
            }
            return objeto;
        }
    }
}
