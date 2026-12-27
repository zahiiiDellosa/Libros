using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BIZ
{
    public static class Util
    {
        // Las notas siempre se escriben y se leen con punto (4.5), para que no dependan del idioma de Windows.
        public static readonly CultureInfo Invariante = CultureInfo.InvariantCulture;

        // Para comparar títulos: sin mayúsculas, sin tildes y sin espacios de más.
        public static string Normalizar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return "";
            string descompuesto = texto.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (char c in descompuesto)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            }
            return Regex.Replace(sb.ToString(), @"\s+", " ");
        }

        public static string TextoEstado(string estado)
        {
            if (estado == "leido") return "Leído";
            if (estado == "leyendo") return "Lectura actual";
            return "No leído";
        }

        // 4.5 se muestra como "4,5"
        public static string FormatearNota(double nota)
        {
            return nota.ToString("0.#", Invariante).Replace('.', ',');
        }

        public static string EtiquetaNota(double? nota)
        {
            return nota.HasValue ? FormatearNota(nota.Value) + " de 5 estrellas" : "Sin calificar";
        }

        // Convierte "4.5" en 4,5. Devuelve null si no es una nota válida (de 0,5 a 5).
        public static double? ParseNota(string texto)
        {
            double valor;
            if (double.TryParse(texto, NumberStyles.Float, Invariante, out valor) && valor >= 0.5 && valor <= 5) return valor;
            return null;
        }

        public static string Encode(string texto)
        {
            return System.Net.WebUtility.HtmlEncode(texto ?? "");
        }
    }
}
