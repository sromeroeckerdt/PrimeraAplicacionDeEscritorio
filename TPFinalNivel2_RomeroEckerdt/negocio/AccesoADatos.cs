using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Collections;
using dominio;
using negocio;
using System.Security.Policy;
using System.Xml.Linq;
using System.Text.RegularExpressions;
using dominio1;

namespace negocio
{
    public class AccesoADatos
    {
        private SqlConnection conexion = new SqlConnection();
        private SqlCommand comando = new SqlCommand();
        private SqlDataReader lector;
        public SqlDataReader Lector {  get { return lector; } }
        public AccesoADatos() {
            conexion = new SqlConnection("server=.\\SQLEXPRESS; database=CATALOGO_DB; integrated security=true");
            comando = new SqlCommand();

        }

        public void settearConsulta(string consulta) {
            comando.CommandType = System.Data.CommandType.Text;
            comando.CommandText = consulta; 
                
                //"Select Codigo, Nombre, A.Descripcion, M.Descripcion IdMarca, C.Descripcion IdCategoria, ImagenUrl, Precio From ARTICULOS A, MARCAS M, CATEGORIAS C Where M.Id = A.IdMarca AND C.Id = A.IdCategoria";
        }

        public void ejecutarLectura()
        {
            comando.Connection = conexion;
            try {
                conexion.Open();
                lector = comando.ExecuteReader();
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }

        public void ejecutarAccion()
        {
            comando.Connection = conexion;
            try
            {
                conexion.Open();
                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void setearParametro(string nombre, object valor)
        {
            comando.Parameters.AddWithValue(nombre, valor);
        }

        public void cerrarConexion()
        {
            if (lector != null)
                lector.Close();
            conexion.Close();
        }

        /**/
        }


    }
