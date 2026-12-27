using BIZ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Libros
{
    public partial class MisLibros : System.Web.UI.Page
    {
        string EstadoElegido
        {
            get { return Request.QueryString["estado"] ?? "todos"; }
        }

        string TextoBuscado
        {
            get { return (Request.QueryString["q"] ?? "").Trim(); }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            Master.Activa = "mislibros";
            Master.MostrarAsistente = true;

            if (!IsPostBack)
            {
                txtBuscar.Text = TextoBuscado;
                Cargar();
            }
        }
        void Cargar()
        {
            List<Libro> todos = BaseDatos.Listar();
            string estado = EstadoElegido;
            string buscado = Util.Normalizar(TextoBuscado);

            List<Libro> visibles = todos.Where(l =>
                (estado == "todos" || l.Estado == estado) &&
                (buscado.Length == 0 || Util.Normalizar(l.Titulo + " " + l.Autor).Contains(buscado))).ToList();

            lblCuenta.Text = visibles.Count + (visibles.Count == 1 ? " libro" : " libros") + " en tu Libros";
            rptLibros.DataSource = visibles;
            rptLibros.DataBind();
            litFiltros.Text = ConstruirFiltros(estado);

            pnlVacio.Visible = visibles.Count == 0;
            litVacio.Text = todos.Count == 0
                ? "Todavía no tienes libros en tu Libros."
                : "Ningún libro coincide con tu búsqueda.";
        }

        string ConstruirFiltros(string estadoActual)
        {
            string[][] filtros =
            {
                new[] { "todos", "Todos" },
                new[] { "leido", "Leídos" },
                new[] { "leyendo", "Lectura actual" },
                new[] { "no_leido", "No leído" }
            };
            var sb = new StringBuilder();
            foreach (string[] f in filtros)
            {
                sb.Append("<a class=\"chip\" href=\"" + Direccion(f[0], TextoBuscado) + "\"" +
                    (f[0] == estadoActual ? " aria-current=\"true\"" : "") + ">" + f[1] + "</a>");
            }
            return sb.ToString();
        }

        static string Direccion(string estado, string texto)
        {
            string url = "MisLibros.aspx?estado=" + HttpUtility.UrlEncode(estado);
            if (!string.IsNullOrEmpty(texto)) url += "&q=" + HttpUtility.UrlEncode(texto);
            return HttpUtility.HtmlAttributeEncode(url);
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            string url = "MisLibros.aspx?estado=" + HttpUtility.UrlEncode(EstadoElegido);
            if (txtBuscar.Text.Trim().Length > 0) url += "&q=" + HttpUtility.UrlEncode(txtBuscar.Text.Trim());
            Response.Redirect(url);
        }
    }
}