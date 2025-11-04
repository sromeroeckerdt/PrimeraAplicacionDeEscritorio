using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using dominio1;
using negocio;

namespace dominio
{
    public partial class FormularioManipulacionArticulo : Form
    {
        private Articulo articulo = null;
        private OpenFileDialog archivo = null;
        public FormularioManipulacionArticulo()
        {
            InitializeComponent();
            Text = "Nuevo Articulo";
        }
        public FormularioManipulacionArticulo(Articulo articulo)
        {
            InitializeComponent();
            this.articulo = articulo;
            Text = "Modificar Articulo";
        }

        private void FormularioManipulacionArticulo_Load(object sender, EventArgs e)
        {
            MarcaNegocio marcaNegocio = new MarcaNegocio();
            CategoriaNegocio categoriaNegocio = new CategoriaNegocio();
            try
            {
                cbMarca.DataSource = marcaNegocio.listar();
                cbMarca.ValueMember = "Id";
                cbMarca.DisplayMember = "Descripcion";
                cbCategoria.DataSource = categoriaNegocio.listar();
                cbCategoria.ValueMember = "Id";
                cbCategoria.DisplayMember = "Descripcion";

                if (articulo != null)
                {
                    txtbNombre.Text = articulo.Nombre;
                    txtbCodigo.Text = articulo.CodigoArticulo.ToString();
                    txtbDescripcion.Text = articulo.Descripcion;
                    cbMarca.SelectedValue = articulo.MarcaArt.Id;
                    cbCategoria.SelectedValue = articulo.CategoriaArt.Id;
                    txtbPrecio.Text = articulo.Precio.ToString();
                    txtbImagenUrl.Text = articulo.Imagen;
                    cargarImagen(articulo.Imagen);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void cargarImagen(string imagen)
        {
            try
            {
                pbxArticulo.Load(imagen);
            }
            catch (Exception ex)
            {
                pbxArticulo.Load("https://t4.ftcdn.net/jpg/06/71/92/37/360_F_671923740_x0zOL3OIuUAnSF6sr7PuznCI5bQFKhI0.jpg");
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            ArticuloNegocio negocio = new ArticuloNegocio();
            try
            {
                if (articulo == null)
                    articulo = new Articulo();
                articulo.CodigoArticulo = txtbCodigo.Text;
                articulo.Nombre = txtbNombre.Text;
                articulo.Descripcion = txtbDescripcion.Text;
                articulo.MarcaArt = (Marca)cbMarca.SelectedItem;
                articulo.CategoriaArt = (Categoria)cbCategoria.SelectedItem;
                articulo.Imagen = txtbImagenUrl.Text;
                articulo.Precio = decimal.Parse(txtbPrecio.Text);

                if (articulo.Id != 0)
                {
                    try
                    {
                        DialogResult confirmacion = MessageBox.Show("¿Está seguro que desea confirmar esta modificación?", "Modificar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (confirmacion == DialogResult.Yes)
                        {
                            negocio.modificar(articulo);
                            MessageBox.Show("Modificación exitosa");

                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());


                    }
                }
                else
                {
                    try
                    {
                        DialogResult confirmacion = MessageBox.Show("¿Confirma agregado?", "Agregar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (confirmacion == DialogResult.Yes)
                        {
                            negocio.agregar(articulo);
                            MessageBox.Show("Agregado exitoso");

                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());


                    }

                    
                }

                if(archivo != null && !(txtbImagenUrl.Text.ToUpper().Contains("HTTP")))
                {
                    File.Copy(archivo.FileName, ConfigurationManager.AppSettings["images-folder"] + archivo.SafeFileName);
                }

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtbImagenUrl_Leave(object sender, EventArgs e)
        {
            cargarImagen(txtbImagenUrl.Text);
        }

        private void btnCargarArchivo_Click(object sender, EventArgs e)
        {
            OpenFileDialog archivo = new OpenFileDialog();
            archivo.Filter = "jpg|*.jpg;|png|*.png";
            try
            {
                if (archivo.ShowDialog() == DialogResult.OK)
                {
                    txtbImagenUrl.Text = archivo.FileName;
                    cargarImagen(archivo.FileName);
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
    }
}