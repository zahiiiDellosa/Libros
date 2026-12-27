using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BIZ;

namespace Libros
{
    public partial class FormularioLibro : UserControl
    {
        // La página que lo usa lo pone en Page_Init (Editar) o lo deja en 0 (Agregar).
        public int LibroId { get; set; }

        // La ruta de la portada actual. Se guarda entre postbacks.
        string PortadaActual
        {
            get { return (string)ViewState["PortadaActual"]; }
            set { ViewState["PortadaActual"] = value; }
        }

        // La nota viaja en un campo oculto como texto: "4.5" (o vacío si no hay nota).
        double? Nota
        {
            get { return Util.ParseNota(hfNota.Value); }
            set { hfNota.Value = value.HasValue ? value.Value.ToString("0.0", Util.Invariante) : ""; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Cargar();
        }

        // La vista previa de la portada se dibuja con lo que hay escrito en este momento.
        protected void Page_PreRender(object sender, EventArgs e)
        {
            string titulo = txtTitulo.Text.Trim().Length > 0 ? txtTitulo.Text.Trim() : "Título";
            string autor = txtAutor.Text.Trim().Length > 0 ? txtAutor.Text.Trim() : "Autor/a";
            litPortada.Text = Vistas.Portada(titulo, autor, PortadaActual, "completa");
        }

        void Cargar()
        {
            Libro libro = null;
            if (LibroId > 0)
            {
                libro = BaseDatos.Obtener(LibroId);
                if (libro == null) { Response.Redirect("MisLibros.aspx"); return; }
            }

            if (libro != null)
            {
                txtTitulo.Text = libro.Titulo;
                txtAutor.Text = libro.Autor;
                rblEstado.SelectedValue = libro.Estado;
                txtPaginasLeidas.Text = libro.PaginasLeidas.HasValue ? libro.PaginasLeidas.Value.ToString() : "";
                txtPaginasTotales.Text = libro.PaginasTotales.HasValue ? libro.PaginasTotales.Value.ToString() : "";
                Nota = libro.Calificacion;
                txtDescripcion.Text = libro.Descripcion;
                PortadaActual = libro.Portada;
                btnGuardar.Text = "Guardar cambios";
                btnEliminar.Visible = true;
                lnkCancelar.NavigateUrl = "~/Detalle.aspx?id=" + libro.Id;
                rptImagenes.DataSource = libro.Imagenes;
            }
            else
            {
                rblEstado.SelectedValue = "no_leido";
                rptImagenes.DataSource = new List<ImagenLibro>();
            }
            rptImagenes.DataBind();

            rptNuevas.DataSource = new int[3]; // tres lugares para imágenes nuevas
            rptNuevas.DataBind();
            EnlazarNota();

            string aviso = Session["AvisoFormulario"] as string;
            if (aviso != null)
            {
                lblMensaje.Text = aviso;
                Session.Remove("AvisoFormulario");
            }
        }

        // ---------- Archivos (la carpeta Subidas es del sitio web, por eso la calcula la página) ----------
        string CarpetaSubidas()
        {
            return Server.MapPath("~/Subidas");
        }

        string SubirArchivo(HttpPostedFile archivo)
        {
            return Archivos.GuardarImagen(CarpetaSubidas(), archivo.FileName, archivo.ContentType, archivo.ContentLength, archivo.InputStream);
        }

        void BorrarArchivo(string ruta)
        {
            Archivos.Borrar(CarpetaSubidas(), ruta);
        }

        // ---------- Estrellas ----------
        void EnlazarNota()
        {
            rptNota.DataSource = Vistas.ItemsEstrellas(Nota);
            rptNota.DataBind();
            lblNota.Text = Nota.HasValue ? Util.FormatearNota(Nota.Value) + " / 5" : "Sin calificar";
        }

        protected void rptNota_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "nota") return;
            double? elegida = Util.ParseNota(Convert.ToString(e.CommandArgument));
            bool esLaMisma = elegida.HasValue && Nota.HasValue && Math.Abs(elegida.Value - Nota.Value) < 1e-9;
            Nota = esLaMisma ? null : elegida;
            EnlazarNota();
        }

        // ---------- Quitar una imagen que ya estaba guardada ----------
        protected void rptImagenes_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "quitar") return;
            int imagenId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out imagenId)) return;

            BorrarArchivo(BaseDatos.EliminarImagen(imagenId));

            Libro libro = BaseDatos.Obtener(LibroId);
            rptImagenes.DataSource = libro == null ? new List<ImagenLibro>() : libro.Imagenes;
            rptImagenes.DataBind();
        }

        // ---------- Guardar ----------
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            lblErrorTitulo.Visible = false;
            lblMensaje.Text = "";

            string titulo = txtTitulo.Text.Trim();
            string autor = txtAutor.Text.Trim();
            if (titulo.Length == 0 || autor.Length == 0)
            {
                lblMensaje.Text = "Escribe el título y el autor/a.";
                return;
            }

            // No se permiten títulos repetidos (se ignoran mayúsculas y tildes).
            if (BaseDatos.ExisteTitulo(titulo, LibroId))
            {
                lblErrorTitulo.Visible = true;
                return;
            }

            var libro = new Libro
            {
                Id = LibroId,
                Titulo = titulo,
                Autor = autor,
                Estado = rblEstado.SelectedValue,
                Calificacion = Nota,
                Descripcion = txtDescripcion.Text.Trim()
            };
            if (libro.Estado == "leyendo")
            {
                int leidas, totales;
                if (int.TryParse(txtPaginasTotales.Text, out totales) && totales > 0) libro.PaginasTotales = totales;
                if (int.TryParse(txtPaginasLeidas.Text, out leidas) && leidas >= 0) libro.PaginasLeidas = leidas;
                if (libro.PaginasLeidas.HasValue && libro.PaginasTotales.HasValue && libro.PaginasLeidas.Value > libro.PaginasTotales.Value)
                    libro.PaginasLeidas = libro.PaginasTotales;
            }

            int id;
            try
            {
                if (LibroId > 0) { BaseDatos.Actualizar(libro); id = LibroId; }
                else { id = BaseDatos.Crear(libro); }
            }
            catch (TituloRepetidoException)
            {
                lblErrorTitulo.Visible = true; // por si alguien lo guardó justo antes
                return;
            }

            var problemas = new List<string>();
            GuardarImagenes(id, problemas);

            if (problemas.Count > 0)
            {
                // El libro ya quedó guardado; se vuelve a Editar para mostrar qué imágenes no se pudieron subir.
                Session["AvisoFormulario"] = "Libro guardado, pero: " + string.Join(" ", problemas);
                Response.Redirect("Editar.aspx?id=" + id);
                return;
            }
            Response.Redirect("Detalle.aspx?id=" + id);
        }

        void GuardarImagenes(int libroId, List<string> problemas)
        {
            if (fuPortada.HasFile)
            {
                try
                {
                    string ruta = SubirArchivo(fuPortada.PostedFile);
                    BorrarArchivo(BaseDatos.PonerPortada(libroId, ruta));
                }
                catch (ArgumentException ex) { problemas.Add("Portada: " + ex.Message); }
            }

            foreach (RepeaterItem item in rptNuevas.Items)
            {
                var archivo = (FileUpload)item.FindControl("fuNueva");
                var nombre = (TextBox)item.FindControl("txtPersonaje");
                if (archivo == null || !archivo.HasFile) continue;
                try
                {
                    string ruta = SubirArchivo(archivo.PostedFile);
                    BaseDatos.AgregarImagen(libroId, nombre.Text.Trim(), ruta);
                }
                catch (ArgumentException ex) { problemas.Add(archivo.FileName + ": " + ex.Message); }
            }
        }

        // ---------- Eliminar el libro (solo al editar) ----------
        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (LibroId <= 0) return;
            foreach (string ruta in BaseDatos.Eliminar(LibroId)) BorrarArchivo(ruta);
            Response.Redirect("MisLibros.aspx");
        }
    }
}
