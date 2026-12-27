using System;
using System.Collections.Generic;

namespace BIZ
{
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Estado { get; set; }            // "no_leido", "leyendo" o "leido"
        public double? Calificacion { get; set; }     // de 0,5 a 5; null = sin calificar
        public string Descripcion { get; set; }
        public string Portada { get; set; }           // ruta de la imagen, por ejemplo "Subidas/abc123.jpg"
        public int? PaginasLeidas { get; set; }
        public int? PaginasTotales { get; set; }

        // El porcentaje se calcula solo (de 0 a 100)
        public int? Progreso
        {
            get
            {
                if (!PaginasLeidas.HasValue || !PaginasTotales.HasValue || PaginasTotales.Value <= 0) return null;
                return Math.Min(100, (int)Math.Round(100.0 * PaginasLeidas.Value / PaginasTotales.Value));
            }
        }
        public List<ImagenLibro> Imagenes { get; set; } = new List<ImagenLibro>();
    }

    // Una imagen de fanart o fancast: de quién es y dónde está el archivo.
    public class ImagenLibro
    {
        public int Id { get; set; }
        public string Personaje { get; set; }
        public string Url { get; set; }
    }

    // Un mensaje de la conversación con el asistente.
    [Serializable]
    public class MensajeChat
    {
        public string Texto { get; set; }
        public bool EsUsuario { get; set; }
    }

    // Los datos de UNA estrella para las estrellas que se tocan (las páginas los leen con Eval).
    public class EstrellaItem
    {
        public int Numero { get; set; }
        public string Relleno { get; set; }           // "100%", "50%" o "0%"
        public string ArgumentoMitad { get; set; }    // la nota si tocas la mitad izquierda, por ejemplo "3.5"
        public string ArgumentoEntera { get; set; }   // la nota si tocas la mitad derecha, por ejemplo "4.0"
        public string EtiquetaMitad { get; set; }
        public string EtiquetaEntera { get; set; }
    }

    // Los datos de un libro en la lista de la izquierda de Editar.
    public class ItemLista
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Lomo { get; set; }              // el estilo del colorcito del lomo
        public string AtributoActual { get; set; }    // 'aria-current="true"' si es el libro que se está editando
    }

    // Se lanza cuando SQL Server rechaza un título que ya existe.
    public class TituloRepetidoException : Exception
    {
        public TituloRepetidoException() : base("Ya existe un libro con ese título.") { }
    }
}
