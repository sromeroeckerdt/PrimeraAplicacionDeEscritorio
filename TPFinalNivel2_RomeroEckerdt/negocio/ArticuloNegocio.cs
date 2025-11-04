using System;
using System.Collections.Generic;
using System.Windows.Forms;
using dominio;
using dominio1;

namespace negocio
{
    public class ArticuloNegocio
    {
        public List<Articulo> listar()
        {
            List<Articulo> lista = new List<Articulo>();
            AccesoADatos datos = new AccesoADatos();
            try
            {
                datos.settearConsulta("Select Codigo, Nombre, A.Descripcion, A.Id,  M.Descripcion MarcaDescripcion, C.Descripcion CategoriaDescripcion, A.IdMarca, A.IdCategoria, ImagenUrl, Precio From ARTICULOS A, MARCAS M, CATEGORIAS C Where M.Id = A.IdMarca AND C.Id = A.IdCategoria");
                datos.ejecutarLectura();
                try
                {
                    if (!(datos.Lector is DBNull))
                    {
                        while (datos.Lector.Read())
                        {
                            Articulo aux = new Articulo();
                            aux.MarcaArt = new Marca();
                            aux.CategoriaArt = new Categoria();
                            aux.Id = (int)datos.Lector["Id"];
                            aux.CodigoArticulo = (string)datos.Lector["Codigo"];
                            aux.Nombre = (string)datos.Lector["Nombre"];
                            aux.Descripcion = (string)datos.Lector["Descripcion"];
                            aux.Imagen = (string)datos.Lector["ImagenUrl"];
                            aux.Precio = (decimal)datos.Lector["Precio"];
                            aux.MarcaArt.Id = (int)datos.Lector["IdMarca"];
                            aux.CategoriaArt.Id = (int)datos.Lector["IdCategoria"];
                            aux.MarcaArt.Descripcion = (string)datos.Lector["MarcaDescripcion"];
                            aux.CategoriaArt.Descripcion = (string)datos.Lector["CategoriaDescripcion"];
                            lista.Add(aux);
                        }
                    }
                    datos.cerrarConexion();
                    return lista;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void agregar(Articulo nuevo) {
            AccesoADatos datos = new AccesoADatos();
            try {
                datos.settearConsulta("Insert into ARTICULOS (Codigo, Nombre, Descripcion, IdMarca, IdCategoria, ImagenUrl, Precio)values(@codigo, @nombre, @descripcion, @idMarca, @idCategoria, @img, @precio)");
                datos.setearParametro("@codigo", nuevo.CodigoArticulo);
                datos.setearParametro("@nombre", nuevo.Nombre);
                datos.setearParametro("@descripcion", nuevo.Descripcion);
                datos.setearParametro("@idMarca", nuevo.MarcaArt.Id);
                datos.setearParametro("@idCategoria", nuevo.CategoriaArt.Id);
                datos.setearParametro("@img", nuevo.Imagen);
                datos.setearParametro("@precio", nuevo.Precio);
                datos.ejecutarAccion();
            } catch (Exception ex) 
            { 
                MessageBox.Show("Error al agregar. Intente nuevamente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop); 
            }
            finally { datos.cerrarConexion(); }
        }
         public void modificar(Articulo art) {
            AccesoADatos datos = new AccesoADatos();
            try
            {
                datos.settearConsulta("update ARTICULOS set Codigo = @codigo, Nombre = @nombre, Descripcion = @desc, IdMarca = @idMarca, IdCategoria = @idCategoria, ImagenUrl = @img, Precio = @precio WHERE Id = @id");
                datos.setearParametro("@codigo", art.CodigoArticulo);
                datos.setearParametro("@nombre", art.Nombre);
                datos.setearParametro("@desc", art.Descripcion);
                datos.setearParametro("@img", art.Imagen);
                datos.setearParametro("@idMarca", art.MarcaArt.Id);
                datos.setearParametro("@idCategoria", art.CategoriaArt.Id);
                datos.setearParametro("@precio", art.Precio);
                datos.setearParametro("@id", art.Id);

                datos.ejecutarAccion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar. Intente nuevamente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
        public void eliminar(int id)
        {
            AccesoADatos datos = new AccesoADatos();
            try
            {
                datos.settearConsulta("Delete From ARTICULOS Where Id = @id");
                datos.setearParametro("@id", id);
                datos.ejecutarAccion();
            }
            catch (Exception ex) { throw ex; }
            finally { datos.cerrarConexion(); }
        }


        public string filtroPorTexto(string campo, string criterio, string filtro, string consulta)
        {
            consulta += " ";
            if (criterio == "Comienza con")
            {
                consulta += campo + " LIKE '" + filtro + "%'";
            }
            else if (criterio == "Termina con")
            {
                consulta += campo + " LIKE '%" + filtro + "'";
            }
            else
            {
                consulta += campo + " LIKE '%" + filtro + "%'";
            }
            return consulta;
        }

        public string filtroPorNumero(string campo, string criterio, string filtro, string consulta)
        {
            consulta += " ";
            if (filtro == "")
                consulta += "Precio > 0";
            else 
            {
                if (criterio == "Mayor a")
                    consulta += "Precio > " + filtro;
                else if (criterio == "Menor a")
                    consulta += "Precio < " + filtro;
                else
                    consulta += "Precio = " + filtro;
            }

            return consulta;
        }

        public List<Articulo> filtrar(string campo, string criterio, string filtro)
        {
            try
            {
                List<Articulo> lista = new List<Articulo>();
                AccesoADatos datos = new AccesoADatos();
                string consulta = "Select Codigo, Nombre, A.Descripcion, A.Id,  M.Descripcion MarcaDescripcion, C.Descripcion CategoriaDescripcion, A.IdMarca, A.IdCategoria, ImagenUrl, Precio From ARTICULOS A, MARCAS M, CATEGORIAS C Where M.Id = A.IdMarca AND C.Id = A.IdCategoria AND";
                string auxCampo;
                switch (campo)
                {
                    case "Precio":
                        consulta = filtroPorNumero(campo, criterio, filtro, consulta);
                        break;
                    case "Nombre":
                        consulta = filtroPorTexto(campo, criterio, filtro, consulta);
                        break;
                    case "Descripción":
                        auxCampo = "A.Descripcion";
                        consulta = filtroPorTexto(auxCampo, criterio, filtro, consulta);
                        break;
                    case "Código":
                        auxCampo = "A.Codigo";
                        consulta = filtroPorTexto(auxCampo, criterio, filtro, consulta);
                        break;
                    case "Marca":
                        auxCampo = "M.Descripcion";
                        consulta = filtroPorTexto(auxCampo, criterio, filtro, consulta);
                        break;
                    case "Categoria":
                        auxCampo = "C.Descripcion";
                        consulta = filtroPorTexto(auxCampo, criterio, filtro, consulta);
                        break;
                }
                datos.settearConsulta(consulta);
                datos.ejecutarLectura();
                while (datos.Lector.Read())
                {
                    Articulo aux = new Articulo();
                    aux.MarcaArt = new Marca();
                    aux.CategoriaArt = new Categoria();
                    aux.Id = (int)datos.Lector["Id"];
                    aux.CodigoArticulo = (string)datos.Lector["Codigo"];
                    aux.Nombre = (string)datos.Lector["Nombre"];
                    aux.Descripcion = (string)datos.Lector["Descripcion"];
                    aux.Imagen = (string)datos.Lector["ImagenUrl"];
                    aux.Precio = (decimal)datos.Lector["Precio"];
                    aux.MarcaArt.Id = (int)datos.Lector["IdMarca"];
                    aux.CategoriaArt.Id = (int)datos.Lector["IdCategoria"];
                    aux.MarcaArt.Descripcion = (string)datos.Lector["MarcaDescripcion"];
                    aux.CategoriaArt.Descripcion = (string)datos.Lector["CategoriaDescripcion"];
                    lista.Add(aux);
                }
                datos.cerrarConexion();
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }
    }
}

