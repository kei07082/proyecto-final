using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
namespace proyecto_final
{
    public partial class Login : System.Web.UI.Page
    {
        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            string correo = txtCorreo.Text.Trim();
            string contrasena = txtContrasena.Text;

            if (correo == "" || contrasena == "")
            {
                lblMensaje.Text = "Complete todos los campos.";
                return;
            }

            string hash = ObtenerHash(contrasena);

            string conexion = ConfigurationManager
    .ConnectionStrings["ConexionBD"]?.ConnectionString;

            lblMensaje.Text = ConfigurationManager
    .ConnectionStrings.Count.ToString();
            return;

            if (string.IsNullOrEmpty(conexion))
            {
                lblMensaje.Text = "No se encontró la conexión ConexionBD.";
                return;
            }
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                string consulta = @"SELECT AccesoID, Nombre
                                FROM AccesosSistema
                                WHERE CorreoElectronico = @Correo
                                AND ContrasenaHash = @Hash";

                SqlCommand cmd = new SqlCommand(consulta, cn);

                cmd.Parameters.AddWithValue("@Correo", correo);
                cmd.Parameters.AddWithValue("@Hash", hash);

                cn.Open();

                SqlDataReader lector = cmd.ExecuteReader();

                if (lector.Read())
                {
                    Session["AccesoID"] = lector["AccesoID"];
                    Session["Nombre"] = lector["Nombre"];

                    Response.Redirect("MenuPrincipal.aspx");
                }
                else
                {
                    lblMensaje.Text = "Correo o contraseña incorrectos.";
                }

                lector.Close();
            }
        }

        private string ObtenerHash(string contrasena)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] datos = Encoding.UTF8.GetBytes(contrasena);
                byte[] resultado = sha.ComputeHash(datos);

                StringBuilder texto = new StringBuilder();

                foreach (byte b in resultado)
                {
                    texto.Append(b.ToString("x2"));
                }

                return texto.ToString();
            }
        }
    }
}
