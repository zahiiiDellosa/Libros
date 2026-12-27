<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="Libros.Inicio" %>
<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Mi Biblioteca</title>
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Cormorant+Garamond:wght@500;600;700&family=Great+Vibes&family=Inter:wght@400;500;600&display=swap" />
    <link rel="stylesheet" href="Content/Site.css" />
</head>
<body class="inicio">
    <main class="inicio-centro">
        <h1 class="solo-lectores">Mi Libros</h1>
        <%-- Al pasar el cursor la tapa se abre; al tocar, se entra a la Libros --%>
        <a class="portal" href="MisLibros.aspx" aria-label="Abrir la Libros">
            <div class="libro-portal">
                <div class="paginas"><div class="margen"></div></div>
                <div class="tapa">
                    <div class="marco">
                        <img src="img/guitarra.png" alt="Dibujo de una guitarra eléctrica" />
                        <p class="tapa-titulo">Mi<br />Libros</p>
                        <div class="tapa-linea"></div>
                        <p class="tapa-firma">Excelsior</p>
                    </div>
                </div>
            </div>
        </a>
    </main>
</body>
</html>
