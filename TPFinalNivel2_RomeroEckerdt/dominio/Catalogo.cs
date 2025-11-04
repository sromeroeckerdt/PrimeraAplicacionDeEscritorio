using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using dominio;
using negocio;
using static System.Net.Mime.MediaTypeNames;

namespace winforms
{
    public partial class Catalogo : Form
    {
        private List<Articulo> listaArticulos;
        public Catalogo()
        {
            InitializeComponent();
        }

        private void Catalogo_Load(object sender, EventArgs e)
        {
            cargar();
            cbCampo.Items.Add("Nombre");
            cbCampo.Items.Add("Descripción");
            cbCampo.Items.Add("Código");
            cbCampo.Items.Add("Marca");
            cbCampo.Items.Add("Categoria");
            cbCampo.Items.Add("Precio");

        }

        private void cargar()
        {
            ArticuloNegocio conex = new ArticuloNegocio();
            try
            {
                listaArticulos = conex.listar();
                dgvArticulos.DataSource = listaArticulos;
                ocultarColumnas();
                cargarImagen(listaArticulos[0].Imagen);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        public void ocultarColumnas()
        {
            dgvArticulos.Columns["Id"].Visible = false;
            dgvArticulos.Columns["Imagen"].Visible = false;

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            foreach (var item in System.Windows.Forms.Application.OpenForms)
            {
                if (item.GetType() == typeof(FormularioManipulacionArticulo))
                { //si es del mismo tipo se ejecuta
                    MessageBox.Show("Ya está abierta esa ventana");
                    return; //finaliza, no permite que el código programa continue
                }
            }

            FormularioManipulacionArticulo agregar = new FormularioManipulacionArticulo();
            agregar.ShowDialog();
            cargar();

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            foreach (var item in System.Windows.Forms.Application.OpenForms)
            {
                if (item.GetType() == typeof(FormularioManipulacionArticulo))
                { //si es del mismo tipo se ejecuta
                    MessageBox.Show("Ya está abierta esa ventana");
                    return; //finaliza, no permite que el código programa continue
                }
            }
            Articulo seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;
            FormularioManipulacionArticulo modificacion = new FormularioManipulacionArticulo(seleccionado);
            modificacion.ShowDialog();
            cargar();

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            ArticuloNegocio negocio = new ArticuloNegocio();
            Articulo seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;
            try
            {
                DialogResult confirmacion = MessageBox.Show("¿Desea eliminar el artículo con código " + seleccionado.CodigoArticulo + "?", "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);
                if (confirmacion == DialogResult.Yes)
                {
                    negocio.eliminar(seleccionado.Id);
                    cargar();

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void dgvArticulos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvArticulos.CurrentRow != null)
            {
                Articulo seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;
                cargarImagen(seleccionado.Imagen);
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

        private void txtbBuscador_TextChanged(object sender, EventArgs e)
        {
            List<Articulo> listaFiltrada;

            if (txtbBuscador.Text != "")
            {
                listaFiltrada = listaArticulos.FindAll(X => X.Nombre.ToUpper().Contains(txtbBuscador.Text.ToUpper()) || X.CodigoArticulo.ToUpper().Contains(txtbBuscador.Text.ToUpper()) || X.Descripcion.ToUpper().Contains(txtbBuscador.Text.ToUpper()) || X.MarcaArt.Descripcion.ToUpper().Contains(txtbBuscador.Text.ToUpper()) || X.CategoriaArt.Descripcion.ToUpper().Contains(txtbBuscador.Text.ToUpper()));
            }
            else
            {
                listaFiltrada = listaArticulos;
            }
            dgvArticulos.DataSource = null;
            dgvArticulos.DataSource = listaFiltrada;
            ocultarColumnas();
        }

        private void cbCampo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string opcion = cbCampo.SelectedItem.ToString();
            if (opcion == "Precio")
            {
                cbCriterio.Items.Clear();
                cbCriterio.Items.Add("Mayor a");
                cbCriterio.Items.Add("Menor a");
                cbCriterio.Items.Add("Igual a");
            }
            else
            {
                cbCriterio.Items.Clear();
                cbCriterio.Items.Add("Comienza con");
                cbCriterio.Items.Add("Termina con");
                cbCriterio.Items.Add("Contiene");
            }
        }

        private bool validarFiltro()
        {
            if (cbCampo.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione un campo para filtrar", "Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return true;
            }

            if (cbCriterio.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione un criterio para filtrar", "Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return true;
            }
            if (cbCampo.SelectedItem.ToString() == "Precio")
            {
                if (!soloNumeros(txtbFiltro.Text)) 
                {
                    MessageBox.Show("En este campo solo está admitidos números", "Denegado", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return true;

                
                }

            }

            return false;

        }

        private bool soloNumeros(string text)
        {
            foreach (char c in text)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (validarFiltro()) {
                    return;
                }

                ArticuloNegocio negocio = new ArticuloNegocio();
                string campo = cbCampo.SelectedItem.ToString();
                string criterio = cbCriterio.SelectedItem.ToString();
                string filtro = txtbFiltro.Text;
                dgvArticulos.DataSource = negocio.filtrar(campo, criterio, filtro);
                ocultarColumnas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnDetalle_Click(object sender, EventArgs e)
        {
            foreach (var item in System.Windows.Forms.Application.OpenForms)
            {
                if (item.GetType() == typeof(DetalleDeArticulo))
                { //si es del mismo tipo se ejecuta
                    MessageBox.Show("Ya está abierta esa ventana");
                    return; //finaliza, no permite que el código programa continue
                }
            }
            Articulo seleccionado = (Articulo)dgvArticulos.CurrentRow.DataBoundItem;
            DetalleDeArticulo detalle = new DetalleDeArticulo(seleccionado);
            detalle.ShowDialog();


        }
    }
}
