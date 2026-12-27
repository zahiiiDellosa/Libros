using Antlr.Runtime.Misc;
using BIZ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Libros
{
    public partial class Principal : System.Web.UI.MasterPage
    {
        // Cada página dice si quiere el botón del asistente.
        // Cada página dice cuál es la suya para marcarla en el menú: "mislibros", "agregar", "editar" o "lecturas".
        public string Activa { get; set; }

        public bool MostrarAsistente
        {
            get { return pnlAsistente.Visible; }
            set { pnlAsistente.Visible = value; }
        }

        // La conversación se guarda en la sesión, así sigue igual al cambiar de pantalla.
        List<MensajeChat> Mensajes
        {
            get
            {
                var lista = Session["AsistenteMensajes"] as List<MensajeChat>;
                if (lista == null)
                {
                    lista = new List<MensajeChat> { new MensajeChat { Texto = AsistenteOllama.Saludo, EsUsuario = false } };
                    Session["AsistenteMensajes"] = lista;
                }
                return lista;
            }
        }
        
        protected void Page_PreRender(object sender, EventArgs e)
        {
            litMenu.Text = ConstruirMenu();
            if (pnlVentana.Visible)
            {
                rptMensajes.DataSource = Mensajes;
                rptMensajes.DataBind();
            }
        }

        string ConstruirMenu()
        {
            string[][] enlaces =
            {
                new[] { "mislibros", "MisLibros.aspx", "Mis libros" },
                new[] { "agregar", "Agregar.aspx", "Agregar" },
                new[] { "editar", "Editar.aspx", "Editar" },
                new[] { "lecturas", "Lecturas.aspx", "Lecturas" }
            };
            var sb = new StringBuilder();
            foreach (string[] enlace in enlaces)
            {
                sb.Append("<a href=\"" + enlace[1] + "\"" + (enlace[0] == Activa ? " aria-current=\"page\"" : "") + ">" + enlace[2] + "</a>");
            }
            return sb.ToString();
        }

        // ---------- Asistente ----------
        protected void btnAbrirAsistente_Click(object sender, EventArgs e)
        {
            pnlVentana.Visible = true;
            sm.SetFocus(txtPregunta);
        }

        protected void btnCerrar_Click(object sender, EventArgs e)
        {
            pnlVentana.Visible = false;
        }

        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            Preguntar(txtPregunta.Text);
        }

        protected void Sugerencia_Command(object sender, CommandEventArgs e)
        {
            Preguntar(Convert.ToString(e.CommandArgument));
        }

        void Preguntar(string texto)
        {
            texto = (texto ?? "").Trim();
            if (texto.Length == 0) return;

            List<MensajeChat> mensajes = Mensajes;
            mensajes.Add(new MensajeChat { Texto = texto, EsUsuario = true });

            string respuesta;
            try { respuesta = AsistenteOllama.Responder(texto); }
            catch (Exception) { respuesta = "No pude responder ahora. Intenta de nuevo."; }
            mensajes.Add(new MensajeChat { Texto = respuesta, EsUsuario = false });

            while (mensajes.Count > 40) mensajes.RemoveAt(0); // no crece sin límite

            txtPregunta.Text = "";
            pnlVentana.Visible = true;
            sm.SetFocus(txtPregunta);
        }
    }
    }
