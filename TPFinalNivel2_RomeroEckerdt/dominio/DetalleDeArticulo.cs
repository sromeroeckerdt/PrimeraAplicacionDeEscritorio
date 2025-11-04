using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using dominio1;
using negocio;

namespace dominio
{
    public partial class DetalleDeArticulo : Form
    {
        public Articulo articulo { get; }

        public DetalleDeArticulo()
        {
            InitializeComponent();
        }
        public DetalleDeArticulo(Articulo articulo)
        {
            InitializeComponent();
            this.articulo = articulo;
            Text = "Detalle del Articulo";
            cargarDetalle(articulo);

        }

        public void cargarDetalle(Articulo art)
        {
            AccesoADatos datos = new AccesoADatos();

            try
            {
                lvDetalle.Items.Clear();
                lvDetalle.Items.Add("Codigo: " + art.CodigoArticulo);
                lvDetalle.Items.Add("Nombre: " + art.Nombre);
                lvDetalle.Items.Add("Descripcion: " + art.Descripcion);
                lvDetalle.Items.Add("Marca: " + art.MarcaArt.Descripcion);
                lvDetalle.Items.Add("Categoria: " + art.CategoriaArt.Descripcion);
                lvDetalle.Items.Add("Precio: $" + art.Precio.ToString());
                cargarImagen(art.Imagen);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
        private void cargarImagen(string imagen)
        {
            try
            {
                pbxDetalle.Load(imagen);
            }
            catch (Exception ex)
            {
                pbxDetalle.Load("https://t4.ftcdn.net/jpg/06/71/92/37/360_F_671923740_x0zOL3OIuUAnSF6sr7PuznCI5bQFKhI0.jpg");
            }
        }
    }
}
