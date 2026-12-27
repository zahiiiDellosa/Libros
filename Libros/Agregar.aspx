<%@ Page Title="Agregar libro · Mi Libros" Language="C#" MasterPageFile="~/Principal.Master" AutoEventWireup="true" CodeBehind="Agregar.aspx.cs" Inherits="Libros.Agregar" %>
<%@ MasterType VirtualPath="~/Principal.Master" %>
<%@ Register Src="~/Controles/FormularioLibro.ascx" TagPrefix="bib" TagName="FormularioLibro" %>

<asp:Content ID="ContenidoAgregar" ContentPlaceHolderID="Contenido" runat="server">
    <main class="contenido angosto">
        <div class="grupo">
            <h1 class="titulo-pagina">Agregar un libro</h1>
            <p class="subtitulo">Suma un nuevo libro a tu Libros.</p>
        </div>

        <%-- El formulario es el mismo que usa Editar: está en Controles/FormularioLibro.ascx --%>
        <bib:FormularioLibro ID="formulario" runat="server" />
    </main>
</asp:Content>
