using BIZ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Libros
{
    public partial class Lecturas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Master.Activa = "lecturas";
            Master.MostrarAsistente = true;

            if (!IsPostBack) Cargar();
        }
        void Cargar()
        {
            List<Libro> libros = BaseDatos.Listar();
            List<Libro> leyendo = libros.Where(l => l.Estado == "leyendo").ToList();
            List<Libro> sinLeer = libros.Where(l => l.Estado == "no_leido").ToList();
            List<Libro> leidos = libros.Where(l => l.Estado == "leido").ToList();

            litContadores.Text =
                Contador(leidos.Count, "Leídos") + Contador(leyendo.Count, "Lectura actual") + Contador(sinLeer.Count, "No leído");

            rptActual.DataSource = leyendo;
            rptActual.DataBind();
            pnlSinActual.Visible = leyendo.Count == 0;

            rptNoLeido.DataSource = sinLeer;
            rptNoLeido.DataBind();
            pnlSinNoLeido.Visible = sinLeer.Count == 0;

            rptLeido.DataSource = leidos;
            rptLeido.DataBind();
            pnlSinLeido.Visible = leidos.Count == 0;
        }
        protected void rptActual_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "guardar") return;
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            var leidasTexto = (TextBox)e.Item.FindControl("txtLeidas");
            var totalesTexto = (TextBox)e.Item.FindControl("txtTotales");
            var mensaje = (Label)e.Item.FindControl("lblMensaje");

            int leidas, totales;
            if (!int.TryParse(totalesTexto.Text, out totales) || totales <= 0)
            {
                mensaje.Text = "Escribe cuántas páginas tiene el libro.";
                return;
            }
            if (!int.TryParse(leidasTexto.Text, out leidas) || leidas < 0)
            {
                mensaje.Text = "Escribe cuántas páginas leíste.";
                return;
            }
            if (leidas > totales) leidas = totales;

            BaseDatos.ActualizarPaginas(id, leidas, totales);
            Response.Redirect("Lecturas.aspx");
        }
        static string Contador(int cantidad, string texto)
        {
            return "<div class=\"contador\"><strong>" + cantidad + "</strong><span>" + texto + "</span></div>";
        }
    }
}