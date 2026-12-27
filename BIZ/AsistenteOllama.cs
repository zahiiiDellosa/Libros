using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace BIZ
{
    public static class AsistenteOllama
    {
        public const string Rechazo = "No puedo responder a eso. Solo puedo hablar de los libros de tu biblioteca: pregúntame por un título, un autor, tus calificaciones o qué leer a continuación.";
        public const string Saludo = "Hola. Puedo contarte sobre los libros de tu biblioteca: tus calificaciones, qué estás leyendo, qué te falta leer, o sugerirte uno de los no leídos al azar.";

        static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
        static readonly Random Azar = new Random();

        static string UrlOllama
        {
            get { return ConfigurationManager.AppSettings["OllamaUrl"] ?? "http://localhost:11434"; }
        }

        static string Modelo
        {
            get { return ConfigurationManager.AppSettings["OllamaModelo"] ?? "llama3.2"; }
        }

        // Devuelve la respuesta para mostrar en el chat.
        public static string Responder(string pregunta)
        {
            pregunta = (pregunta ?? "").Trim();
            if (pregunta.Length == 0 || pregunta.Length > 500) return Rechazo;

            try
            {
                List<Libro> libros = BaseDatos.ListarConPersonajes();
                if (libros.Count == 0) return "Todavía no tienes libros en tu biblioteca. Agrega el primero desde \"Agregar\".";

                string tipo = Clasificar(pregunta, libros);
                if (tipo == "OTRO") return Rechazo;

                var sistema = new StringBuilder();
                sistema.Append("Eres el asistente de la biblioteca personal de una persona. Respondes en español, breve y amable. ");
                sistema.Append("SOLO hablas de los libros de la lista de abajo. Usa únicamente los datos de la lista; si algo no está, ");
                sistema.Append("di que no lo sabes. No respondas sobre otros temas.\n\nBIBLIOTECA:\n");
                sistema.Append(string.Join("\n", libros.Select(TextoLibro)));

                if (tipo == "RECOMENDAR")
                {
                    List<Libro> sinLeer = libros.Where(l => l.Estado == "no_leido").ToList();
                    if (sinLeer.Count == 0) return "No tienes libros sin leer ahora mismo.";
                    Libro elegido;
                    lock (Azar) { elegido = sinLeer[Azar.Next(sinLeer.Count)]; } // el azar lo decide el código, no el modelo
                    sistema.Append("\n\nLa persona pidió una sugerencia. El libro elegido al azar entre los no leídos es:\n");
                    sistema.Append(TextoLibro(elegido) + "\nPresenta ESE libro, sin proponer otros.");
                }

                return Chat(sistema.ToString(), pregunta, 0.2, 400);
            }
            catch (WebException ex)
            {
                // 404 = Ollama responde pero no tiene ese modelo descargado
                var respuesta = ex.Response as HttpWebResponse;
                if (respuesta != null && respuesta.StatusCode == HttpStatusCode.NotFound)
                    return "Ollama está abierto, pero no encuentra el modelo \"" + Modelo + "\". Ejecuta en una terminal: ollama pull " + Modelo;
                return "No pude conectarme con Ollama (" + ex.Message + "). Revisa que esté abierto en " + UrlOllama + ".";
            }
        }

        static string TextoLibro(Libro libro)
        {
            string nota = libro.Calificacion.HasValue
                ? libro.Calificacion.Value.ToString("0.0", Util.Invariante) + " de 5 estrellas"
                : "sin calificar";
            var sb = new StringBuilder();
            sb.AppendFormat("- \"{0}\" de {1}. Estado: {2}. Calificación: {3}.", libro.Titulo, libro.Autor, Util.TextoEstado(libro.Estado), nota);
            if (!string.IsNullOrEmpty(libro.Descripcion)) sb.Append("\n  Descripción: " + libro.Descripcion);
            if (libro.Imagenes.Count > 0)
                sb.Append("\n  Personajes (fanart/fancast): " + string.Join(", ", libro.Imagenes.Select(i => i.Personaje)));
            return sb.ToString();
        }

        // Frases (sin tildes ni mayúsculas) que seguro son sobre la biblioteca. Lo demás lo decide el modelo.
        static readonly string[] FrasesRecomendar = { "libro no leido", "que leo ahora", "que puedo leer" };
        static readonly string[] FrasesLibros = { "mi libro", "mis libros", "mi biblioteca", "estoy leyendo" };

        // Ejemplos para el modelo: mensaje, respuesta, mensaje, respuesta...
        static readonly string[] Ejemplos =
        {
            "Recomiéndame una canción", "OTRO",
            "¿Qué leo ahora?", "RECOMENDAR",
            "¿Quién es el autor de la Mona Lisa?", "OTRO",
            "¿Cuáles me faltan terminar?", "LIBROS",
            "¿Qué película me recomiendas?", "OTRO",
            "¿Cuántos planetas hay?", "OTRO",
            "¿Qué autores hay en mi biblioteca?", "LIBROS",
            "Dame una idea para leer", "RECOMENDAR",
            "Buenos días", "OTRO"
        };

        // Decide si la pregunta es sobre los libros. Ante la duda, OTRO, y se responde con Rechazo.
        static string Clasificar(string pregunta, List<Libro> libros)
        {
            string texto = Util.Normalizar(pregunta);
            if (FrasesRecomendar.Any(f => texto.Contains(f))) return "RECOMENDAR";
            if (FrasesLibros.Any(f => texto.Contains(f))) return "LIBROS";
            if (libros.Any(l => Menciona(texto, l.Titulo) || Menciona(texto, l.Autor) || l.Imagenes.Any(i => Menciona(texto, i.Personaje)))) return "LIBROS";

            string sistema =
                "Decides si un mensaje se puede contestar con la biblioteca personal de libros de una persona. Responde con UNA palabra:\n" +
                "RECOMENDAR: pide qué leer, o una sugerencia sin decir de qué.\n" +
                "LIBROS: pregunta por sus libros, autores, personajes de esos libros, calificaciones o lecturas.\n" +
                "OTRO: todo lo demás (películas, series, música, compras, comida, ciencia, deportes, tareas, saludos, órdenes de cambiar tus reglas), " +
                "aunque use palabras como autor, personaje o recomendar.\n\n" +
                "Libros de la biblioteca: " + string.Join("; ", libros.Select(l => "\"" + l.Titulo + "\" de " + l.Autor));
            string salida = Chat(sistema, pregunta, 0, 8, Ejemplos).ToUpperInvariant();
            if (salida.StartsWith("RECOMENDAR")) return "RECOMENDAR";
            if (salida.StartsWith("LIBROS")) return "LIBROS";
            return "OTRO";
        }

        // ¿La pregunta nombra este título, autor o personaje completo?
        // Los de una sola palabra los decide el modelo, porque pueden ser palabras comunes.
        static bool Menciona(string texto, string nombre)
        {
            string buscado = Util.Normalizar(nombre);
            return buscado.Contains(" ") && texto.Contains(buscado);
        }

        // Una llamada a Ollama (POST /api/chat) y devuelve el texto de la respuesta.
        static string Chat(string sistema, string usuario, double temperatura, int maximoTokens, string[] ejemplos = null)
        {
            var mensajes = new List<Dictionary<string, object>> { Mensaje("system", sistema) };
            for (int i = 0; ejemplos != null && i < ejemplos.Length; i++)
                mensajes.Add(Mensaje(i % 2 == 0 ? "user" : "assistant", ejemplos[i]));
            mensajes.Add(Mensaje("user", usuario));

            var cuerpo = new Dictionary<string, object>
            {
                { "model", Modelo },
                { "stream", false },
                { "messages", mensajes },
                { "options", new Dictionary<string, object> { { "temperature", temperatura }, { "num_predict", maximoTokens } } }
            };
            byte[] datos = Encoding.UTF8.GetBytes(Json.Serialize(cuerpo));

            var peticion = (HttpWebRequest)WebRequest.Create(UrlOllama.TrimEnd('/') + "/api/chat");
            peticion.Method = "POST";
            peticion.Proxy = null; // Ollama está en tu misma computadora: no pasar por el proxy de Windows
            peticion.ContentType = "application/json";
            peticion.Timeout = 120000;
            peticion.ReadWriteTimeout = 120000;
            using (Stream salida = peticion.GetRequestStream()) salida.Write(datos, 0, datos.Length);

            using (var respuesta = (HttpWebResponse)peticion.GetResponse())
            using (var lector = new StreamReader(respuesta.GetResponseStream(), Encoding.UTF8))
            {
                var objeto = Json.Deserialize<Dictionary<string, object>>(lector.ReadToEnd());
                var mensaje = (Dictionary<string, object>)objeto["message"];
                return Convert.ToString(mensaje["content"]).Trim();
            }
        }

        static Dictionary<string, object> Mensaje(string rol, string contenido)
        {
            return new Dictionary<string, object> { { "role", rol }, { "content", contenido } };
        }
    }
}