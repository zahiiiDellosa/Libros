using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIZ
{
    public static class Archivos
    {

        static readonly string[] Extensiones = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        const int MaxBytes = 10 * 1024 * 1024; // 10 MB

        // Guarda la imagen en la carpeta indicada y devuelve su ruta, por ejemplo "Subidas/3f9a....jpg".
        // carpetaFisica: la carpeta del disco (la página la saca con Server.MapPath("~/Subidas")).
        // Si el archivo no sirve, lanza una ArgumentException con un mensaje para mostrar.
        public static string GuardarImagen(string carpetaFisica, string nombreOriginal, string tipoContenido, int longitud, Stream contenido)
        {
            string extension = Path.GetExtension(nombreOriginal ?? "").ToLowerInvariant();
            if (!Extensiones.Contains(extension) || !(tipoContenido ?? "").StartsWith("image/"))
                throw new ArgumentException("Solo se pueden subir imágenes (jpg, png, gif o webp).");
            if (longitud <= 0 || longitud > MaxBytes)
                throw new ArgumentException("La imagen pesa demasiado (máximo 10 MB).");

            Directory.CreateDirectory(carpetaFisica);
            string nombre = Guid.NewGuid().ToString("N") + extension;
            using (FileStream salida = File.Create(Path.Combine(carpetaFisica, nombre)))
            {
                contenido.CopyTo(salida);
            }
            return "Subidas/" + nombre;
        }
        // Borra el archivo solo si está dentro de la carpeta indicada.
        public static void Borrar(string carpetaFisica, string ruta)
        {
            if (string.IsNullOrEmpty(ruta)) return;
            try
            {
                string nombre = Path.GetFileName(ruta);
                if (string.IsNullOrEmpty(nombre)) return;
                string completa = Path.Combine(carpetaFisica, nombre);
                if (File.Exists(completa)) File.Delete(completa);
            }
            catch (IOException)
            {
                // Si no se puede borrar el archivo, no es grave.
            }
        }
    }
}
