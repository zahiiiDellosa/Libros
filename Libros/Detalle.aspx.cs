using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using BIZ;

namespace Libros
{
    public partial class Detalle : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Master.Activa = "mislibros";
            Master.MostrarAsistente = true;

            if (!IsPostBack) Cargar();
        }

        void Cargar()
        {
            int id;
            Libro libro = null;
            if (int.TryParse(Request.QueryString["id"], out id)) libro = BaseDatos.Obtener(id);

            pnlLibro.Visible = libro != null;
            pnlNoEncontrado.Visible = libro == null;
            if (libro == null) return;

            Title = libro.Titulo + " · Mi Biblioteca";

            litPortada.Text = Vistas.Portada(libro, "completa");
            litEstado.Text = Vistas.PildoraEstado(libro.Estado);
            litTitulo.Text = libro.Titulo;
            litAutor.Text = libro.Autor;
            litDescripcion.Text = string.IsNullOrEmpty(libro.Descripcion) ? "Todavía no escribiste una descripción." : libro.Descripcion;

            pnlProgreso.Visible = libro.Estado == "leyendo";
            if (libro.Estado == "leyendo")
            {
                int progreso = libro.Progreso ?? 0;
                litProgreso.Text = progreso + "%";
                litBarra.Text = Vistas.Barra(progreso);
            }

            rptNota.DataSource = Vistas.ItemsEstrellas(libro.Calificacion);
            rptNota.DataBind();
            lblNotaTexto.Text = libro.Calificacion.HasValue ? Util.FormatearNota(libro.Calificacion.Value) + " / 5" : "Sin calificar";

            lnkEditar.NavigateUrl = "Editar.aspx?id=" + libro.Id;
            lnkAgregarImagenes.NavigateUrl = "Editar.aspx?id=" + libro.Id;
            rptImagenes.DataSource = libro.Imagenes;
            rptImagenes.DataBind();
            pnlSinImagenes.Visible = libro.Imagenes.Count == 0;
        }

        // Tocar una estrella guarda la nota al instante. Tocar la misma nota otra vez la quita.
        protected void rptNota_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "nota") return;

            int id;
            if (!int.TryParse(Request.QueryString["id"], out id)) return;
            Libro libro = BaseDatos.Obtener(id);
            if (libro == null) return;

            double? elegida = Util.ParseNota(Convert.ToString(e.CommandArgument));
            bool esLaMisma = elegida.HasValue && libro.Calificacion.HasValue && Math.Abs(elegida.Value - libro.Calificacion.Value) < 1e-9;
            BaseDatos.ActualizarCalificacion(id, esLaMisma ? null : elegida);

            Cargar();
            lblNotaMensaje.Text = "Calificación guardada.";
        }
    }
}
