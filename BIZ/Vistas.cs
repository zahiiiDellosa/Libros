using System;
using System.Collections.Generic;
using System.Text;

namespace BIZ
{
    public static class Vistas
    {
        const string FormaEstrella = "<path d=\"M12 2.5l2.9 6.1 6.6.8-4.9 4.6 1.3 6.6L12 17.3 6.1 20.6l1.3-6.6L2.5 9.4l6.6-.8z\"></path>";

        // Si el libro no tiene portada, se dibuja una de color a partir del título.
        static int Tono(string titulo)
        {
            int h = 0;
            foreach (char c in titulo ?? "") h = (h * 31 + c) % 360;
            return h;
        }

        // El colorcito del lomo en la lista de Editar.
        public static string Lomo(Libro libro)
        {
            int tono = Tono(libro.Titulo);
            return "background:linear-gradient(160deg,hsl(" + tono + ",40%,16%),hsl(" + tono + ",38%,36%))";
        }

        public static string Portada(Libro libro, string clase)
        {
            return Portada(libro.Titulo, libro.Autor, libro.Portada, clase);
        }

        public static string Portada(string titulo, string autor, string ruta, string clase)
        {
            int tono = Tono(titulo);
            string fondo = "linear-gradient(160deg,hsl(" + tono + ",40%,16%),hsl(" + tono + ",38%,36%))";
            var sb = new StringBuilder();
            sb.Append("<div class=\"portada " + clase + "\"><div class=\"portada-fondo\" style=\"background:" + fondo + "\"></div>");
            if (!string.IsNullOrEmpty(ruta))
                sb.Append("<img src=\"" + Util.Encode(ruta) + "\" alt=\"Portada de " + Util.Encode(titulo) + "\" />");
            else
                sb.Append("<p class=\"portada-autor\">" + Util.Encode(autor) + "</p><p class=\"portada-titulo\">" + Util.Encode(titulo) + "</p>");
            sb.Append("</div>");
            return sb.ToString();
        }

        // Cuánto se rellena la estrella número n (1 a 5) para esa nota: 100%, 50% o 0%.
        public static string Relleno(double? nota, int n)
        {
            double v = nota ?? 0;
            return v >= n ? "100%" : v >= n - 0.5 ? "50%" : "0%";
        }

        // Estrellas de solo lectura (para tarjetas y listas).
        public static string Estrellas(double? nota, int tamano)
        {
            var sb = new StringBuilder();
            sb.Append("<span class=\"estrellas\" role=\"img\" aria-label=\"" + Util.EtiquetaNota(nota) + "\">");
            for (int n = 1; n <= 5; n++)
            {
                sb.Append("<span class=\"estrella\" style=\"--t:" + tamano + "px;--relleno:" + Relleno(nota, n) + "\">" +
                    "<svg class=\"vacia\" aria-hidden=\"true\" viewBox=\"0 0 24 24\">" + FormaEstrella + "</svg>" +
                    "<span class=\"lleno\"><svg aria-hidden=\"true\" viewBox=\"0 0 24 24\">" + FormaEstrella + "</svg></span></span>");
            }
            sb.Append("</span>");
            return sb.ToString();
        }

        // Las 5 estrellas con todo lo que necesita cada una (relleno, nota de cada mitad y su texto).
        public static List<EstrellaItem> ItemsEstrellas(double? nota)
        {
            var lista = new List<EstrellaItem>();
            for (int n = 1; n <= 5; n++)
            {
                lista.Add(new EstrellaItem
                {
                    Numero = n,
                    Relleno = Relleno(nota, n),
                    ArgumentoMitad = (n - 0.5).ToString("0.0", Util.Invariante),
                    ArgumentoEntera = n.ToString("0.0", Util.Invariante),
                    EtiquetaMitad = Util.FormatearNota(n - 0.5) + " estrellas",
                    EtiquetaEntera = Util.FormatearNota(n) + (n == 1 ? " estrella" : " estrellas")
                });
            }
            return lista;
        }

        // La lista de libros de Editar, marcando el que se está editando.
        public static List<ItemLista> ItemsLista(List<Libro> libros, int idElegido)
        {
            var lista = new List<ItemLista>();
            foreach (Libro libro in libros)
            {
                lista.Add(new ItemLista
                {
                    Id = libro.Id,
                    Titulo = libro.Titulo,
                    Autor = libro.Autor,
                    Lomo = "style=\"" + Lomo(libro) + "\"",
                    AtributoActual = libro.Id == idElegido ? "aria-current=\"true\"" : ""
                });
            }
            return lista;
        }

        // El dibujo de una estrella, para las estrellas que se pueden tocar (se usa dentro de un Repeater).
        public static string EstrellaVacia() { return "<svg class=\"vacia\" aria-hidden=\"true\" viewBox=\"0 0 24 24\">" + FormaEstrella + "</svg>"; }
        public static string EstrellaLlena() { return "<span class=\"lleno\"><svg aria-hidden=\"true\" viewBox=\"0 0 24 24\">" + FormaEstrella + "</svg></span>"; }

        public static string PildoraEstado(string estado)
        {
            return "<span class=\"pildora\">" + Util.Encode(Util.TextoEstado(estado)) + "</span>";
        }

        public static string Barra(int progreso)
        {
            return "<div class=\"barra-progreso\" role=\"progressbar\" aria-valuemin=\"0\" aria-valuemax=\"100\" aria-valuenow=\"" + progreso +
                "\"><div style=\"width:" + progreso + "%\"></div></div>";
        }

        public static string Progreso(Libro libro)
        {
            if (!libro.Progreso.HasValue) return "<p class=\"subtitulo\">Todavía no registraste tus páginas.</p>";
            return "<div class=\"grupo\" style=\"max-width:520px\"><span class=\"etiqueta\">Progreso: " + libro.Progreso.Value + "% (" +
                libro.PaginasLeidas.Value + " de " + libro.PaginasTotales.Value + " páginas)</span>" + Barra(libro.Progreso.Value) + "</div>";
        }
        // Tarjeta chica para las listas de "No leído" y "Leídos" en Mis lecturas.
        public static string Mini(Libro libro)
        {
            var sb = new StringBuilder();
            sb.Append("<a class=\"mini\" href=\"Detalle.aspx?id=" + libro.Id + "\">" + Portada(libro, "") + "<p>" + Util.Encode(libro.Autor) + "</p>");
            if (libro.Calificacion.HasValue)
            {
                sb.Append("<div class=\"nota\"><svg aria-hidden=\"true\" width=\"14\" height=\"14\" viewBox=\"0 0 24 24\" fill=\"currentColor\">" + FormaEstrella +
                    "</svg><span aria-label=\"" + Util.EtiquetaNota(libro.Calificacion) + "\">" + Util.FormatearNota(libro.Calificacion.Value) + "</span></div>");
            }
            sb.Append("</a>");
            return sb.ToString();
        }

        // Tarjeta grande de la lectura actual, con su barra de progreso.
        public static string Actual(Libro libro)
        {
            var sb = new StringBuilder();
            sb.Append("<a class=\"actual\" href=\"Detalle.aspx?id=" + libro.Id + "\">" + Portada(libro, ""));
            sb.Append("<div class=\"actual-datos\"><div class=\"grupo\"><p class=\"actual-titulo\">" + Util.Encode(libro.Titulo) + "</p>");
            sb.Append("<p class=\"subtitulo\">" + Util.Encode(libro.Autor) + "</p></div>");
            if (libro.Progreso.HasValue)
                sb.Append("<div class=\"grupo\" style=\"max-width:520px\"><span class=\"etiqueta\">Progreso: " + libro.Progreso.Value + "%</span>" + Barra(libro.Progreso.Value) + "</div>");
            else
                sb.Append("<p class=\"subtitulo\">Todavía no registraste tu progreso.</p>");
            sb.Append("</div></a>");
            return sb.ToString();
        }
    }
}
