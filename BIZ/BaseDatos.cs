using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace BIZ
{
    public static class BaseDatos
    {
        const string Columnas = "Id, Titulo, Autor, Estado, Calificacion, Descripcion, PortadaRuta, PaginasLeidas, PaginasTotales";

        static SqlConnection Abrir()
        {
            var conexion = new SqlConnection(ConfigurationManager.ConnectionStrings["MiBiblioteca"].ConnectionString);
            conexion.Open();
            return conexion;
        }

        static Libro LeerLibro(SqlDataReader fila)
        {
            return new Libro
            {
                Id = fila.GetInt32(0),
                Titulo = fila.GetString(1),
                Autor = fila.GetString(2),
                Estado = fila.GetString(3),
                Calificacion = fila.IsDBNull(4) ? (double?)null : Convert.ToDouble(fila.GetDecimal(4)),
                Descripcion = fila.IsDBNull(5) ? "" : fila.GetString(5),
                Portada = fila.IsDBNull(6) ? null : fila.GetString(6),
                PaginasLeidas = fila.IsDBNull(7) ? (int?)null : fila.GetInt32(7),
                PaginasTotales = fila.IsDBNull(8) ? (int?)null : fila.GetInt32(8)
            };
        }

        static bool EsTituloRepetido(SqlException ex)
        {
            return ex.Number == 2627 || ex.Number == 2601; // violación de la restricción UNIQUE del título
        }

        static void PonerParametros(SqlCommand comando, Libro libro)
        {
            comando.Parameters.AddWithValue("@titulo", libro.Titulo);
            comando.Parameters.AddWithValue("@autor", libro.Autor);
            comando.Parameters.AddWithValue("@estado", libro.Estado);
            comando.Parameters.AddWithValue("@calificacion", (object)libro.Calificacion ?? DBNull.Value);
            comando.Parameters.AddWithValue("@descripcion", string.IsNullOrEmpty(libro.Descripcion) ? (object)DBNull.Value : libro.Descripcion);
            comando.Parameters.AddWithValue("@leidas", (object)libro.PaginasLeidas ?? DBNull.Value);
            comando.Parameters.AddWithValue("@totales", (object)libro.PaginasTotales ?? DBNull.Value);
        }

        // ---------- Leer ----------
        public static List<Libro> Listar()
        {
            var libros = new List<Libro>();
            using (var conexion = Abrir())
            using (var comando = new SqlCommand("SELECT " + Columnas + " FROM dbo.Libros ORDER BY Titulo", conexion))
            using (var lector = comando.ExecuteReader())
            {
                while (lector.Read()) libros.Add(LeerLibro(lector));
            }
            return libros;
        }

        // Devuelve el libro con sus imágenes, o null si no existe.
        public static Libro Obtener(int id)
        {
            Libro libro = null;
            using (var conexion = Abrir())
            {
                using (var comando = new SqlCommand("SELECT " + Columnas + " FROM dbo.Libros WHERE Id = @id", conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    using (var lector = comando.ExecuteReader())
                    {
                        if (lector.Read()) libro = LeerLibro(lector);
                    }
                }
                if (libro == null) return null;

                using (var comando = new SqlCommand("SELECT Id, Personaje, Ruta FROM dbo.Imagenes WHERE LibroId = @id ORDER BY Id", conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            libro.Imagenes.Add(new ImagenLibro
                            {
                                Id = lector.GetInt32(0),
                                Personaje = lector.IsDBNull(1) ? "" : lector.GetString(1),
                                Url = lector.GetString(2)
                            });
                        }
                    }
                }
            }
            return libro;
        }

        // ¿Ya hay otro libro con ese título? (idExcluido = el libro que se está editando, o 0 si es nuevo)
        public static bool ExisteTitulo(string titulo, int idExcluido)
        {
            using (var conexion = Abrir())
            using (var comando = new SqlCommand("SELECT COUNT(*) FROM dbo.Libros WHERE Titulo = @titulo AND Id <> @id", conexion))
            {
                comando.Parameters.AddWithValue("@titulo", titulo);
                comando.Parameters.AddWithValue("@id", idExcluido);
                return (int)comando.ExecuteScalar() > 0;
            }
        }

        // ---------- Guardar ----------
        // Devuelve el Id del libro nuevo. Lanza TituloRepetidoException si el título ya existe.
        public static int Crear(Libro libro)
        {
            try
            {
                using (var conexion = Abrir())
                using (var comando = new SqlCommand(
                    "INSERT INTO dbo.Libros (Titulo, Autor, Estado, Calificacion, Descripcion, PaginasLeidas, PaginasTotales) " +
                    "OUTPUT INSERTED.Id VALUES (@titulo, @autor, @estado, @calificacion, @descripcion, @leidas, @totales)", conexion))
                {
                    PonerParametros(comando, libro);
                    return (int)comando.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                if (EsTituloRepetido(ex)) throw new TituloRepetidoException();
                throw;
            }
        }

        public static void Actualizar(Libro libro)
        {
            try
            {
                using (var conexion = Abrir())
                using (var comando = new SqlCommand(
                    "UPDATE dbo.Libros SET Titulo = @titulo, Autor = @autor, Estado = @estado, Calificacion = @calificacion, " +
                    "Descripcion = @descripcion, PaginasLeidas = @leidas, PaginasTotales = @totales WHERE Id = @id", conexion))
                {
                    PonerParametros(comando, libro);
                    comando.Parameters.AddWithValue("@id", libro.Id);
                    comando.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                if (EsTituloRepetido(ex)) throw new TituloRepetidoException();
                throw;
            }
        }

        public static void ActualizarCalificacion(int id, double? nota)
        {
            using (var conexion = Abrir())
            using (var comando = new SqlCommand("UPDATE dbo.Libros SET Calificacion = @nota WHERE Id = @id", conexion))
            {
                comando.Parameters.AddWithValue("@nota", (object)nota ?? DBNull.Value);
                comando.Parameters.AddWithValue("@id", id);
                comando.ExecuteNonQuery();
            }
        }

        // Guarda solo las páginas (se usa desde "Lectura actual" en Lecturas).
        public static void ActualizarPaginas(int id, int? leidas, int? totales)
        {
            using (var conexion = Abrir())
            using (var comando = new SqlCommand("UPDATE dbo.Libros SET PaginasLeidas = @leidas, PaginasTotales = @totales WHERE Id = @id", conexion))
            {
                comando.Parameters.AddWithValue("@leidas", (object)leidas ?? DBNull.Value);
                comando.Parameters.AddWithValue("@totales", (object)totales ?? DBNull.Value);
                comando.Parameters.AddWithValue("@id", id);
                comando.ExecuteNonQuery();
            }
        }

        // Borra el libro (sus imágenes se borran solas) y devuelve las rutas de archivos para borrarlos del disco.
        public static List<string> Eliminar(int id)
        {
            var rutas = new List<string>();
            using (var conexion = Abrir())
            {
                using (var comando = new SqlCommand(
                    "SELECT PortadaRuta FROM dbo.Libros WHERE Id = @id AND PortadaRuta IS NOT NULL " +
                    "UNION ALL SELECT Ruta FROM dbo.Imagenes WHERE LibroId = @id", conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    using (var lector = comando.ExecuteReader())
                    {
                        while (lector.Read()) rutas.Add(lector.GetString(0));
                    }
                }
                using (var comando = new SqlCommand("DELETE FROM dbo.Libros WHERE Id = @id", conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();
                }
            }
            return rutas;
        }

        // ---------- Imágenes ----------
        // Cambia la portada y devuelve la ruta de la anterior (para borrar ese archivo), o null.
        public static string PonerPortada(int libroId, string ruta)
        {
            string anterior = null;
            using (var conexion = Abrir())
            {
                using (var leer = new SqlCommand("SELECT PortadaRuta FROM dbo.Libros WHERE Id = @id", conexion))
                {
                    leer.Parameters.AddWithValue("@id", libroId);
                    object valor = leer.ExecuteScalar();
                    if (valor != null && valor != DBNull.Value) anterior = (string)valor;
                }
                using (var guardar = new SqlCommand("UPDATE dbo.Libros SET PortadaRuta = @ruta WHERE Id = @id", conexion))
                {
                    guardar.Parameters.AddWithValue("@ruta", ruta);
                    guardar.Parameters.AddWithValue("@id", libroId);
                    guardar.ExecuteNonQuery();
                }
            }
            return anterior;
        }

        public static void AgregarImagen(int libroId, string personaje, string ruta)
        {
            using (var conexion = Abrir())
            using (var comando = new SqlCommand("INSERT INTO dbo.Imagenes (LibroId, Personaje, Ruta) VALUES (@libro, @personaje, @ruta)", conexion))
            {
                comando.Parameters.AddWithValue("@libro", libroId);
                comando.Parameters.AddWithValue("@personaje", string.IsNullOrEmpty(personaje) ? (object)DBNull.Value : personaje);
                comando.Parameters.AddWithValue("@ruta", ruta);
                comando.ExecuteNonQuery();
            }
        }

        // Borra la imagen y devuelve su ruta (para borrar el archivo), o null.
        public static string EliminarImagen(int id)
        {
            using (var conexion = Abrir())
            using (var comando = new SqlCommand("DELETE FROM dbo.Imagenes OUTPUT DELETED.Ruta WHERE Id = @id", conexion))
            {
                comando.Parameters.AddWithValue("@id", id);
                object valor = comando.ExecuteScalar();
                return valor == null ? null : (string)valor;
            }
        }

        // ---------- Para el asistente ----------
        // Todos los libros, con los nombres de los personajes de sus imágenes.
        public static List<Libro> ListarConPersonajes()
        {
            List<Libro> libros = Listar();
            var porId = new Dictionary<int, Libro>();
            foreach (Libro l in libros) porId[l.Id] = l;

            using (var conexion = Abrir())
            using (var comando = new SqlCommand("SELECT LibroId, Personaje FROM dbo.Imagenes WHERE Personaje IS NOT NULL ORDER BY Id", conexion))
            using (var lector = comando.ExecuteReader())
            {
                while (lector.Read())
                {
                    Libro libro;
                    if (porId.TryGetValue(lector.GetInt32(0), out libro))
                        libro.Imagenes.Add(new ImagenLibro { Personaje = lector.GetString(1) });
                }
            }
            return libros;
        }
    }
}
