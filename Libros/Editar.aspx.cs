using System;
using System.Collections.Generic;
using System.Web.UI;
using BIZ;

namespace Libros
{
    public partial class Editar : Page
    {
        List<Libro> libros;
        int idElegido;

        // Se hace en Init para que el formulario ya sepa qué libro editar cuando se carga.
        protected void Page_Init(object sender, EventArgs e)
        {
            libros = BaseDatos.Listar();
            if (!int.TryParse(Request.QueryString["id"], out idElegido) && libros.Count > 0)
                idElegido = libros[0].Id; // si no viene un id, se edita el primero de la lista
            formulario.LibroId = idElegido;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Master.Activa = "editar";

            pnlEditar.Visible = libros.Count > 0;
            pnlSinLibros.Visible = libros.Count == 0;
            rptLista.DataSource = Vistas.ItemsLista(libros, idElegido);
            rptLista.DataBind();
        }
    }
}
