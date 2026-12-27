<%@ Page Title="Editar libro · Mi Biblioteca" Language="C#" MasterPageFile="~/Principal.Master" AutoEventWireup="true" CodeBehind="Editar.aspx.cs" Inherits="Libros.Editar" %>
<%@ MasterType VirtualPath="~/Principal.Master" %>
<%@ Register Src="~/Controles/FormularioLibro.ascx" TagPrefix="bib" TagName="FormularioLibro" %>
<%@ Import Namespace="BIZ" %>

<asp:Content ID="ContenidoEditar" ContentPlaceHolderID="Contenido" runat="server">
    <main class="contenido">
        <div class="grupo">
            <h1 class="titulo-pagina">Editar un libro</h1>
            <p class="subtitulo">Elige un libro de la lista y cambia lo que quieras.</p>
        </div>

        <asp:Panel ID="pnlSinLibros" runat="server" CssClass="vacio" Visible="false">
            <p style="margin: 0">Todavía no tienes libros para editar.</p>
            <a class="boton" href="Agregar.aspx">Agregar un libro</a>
        </asp:Panel>

        <asp:Panel ID="pnlEditar" runat="server" CssClass="editar-layout">
            <%-- Lista de libros a la izquierda --%>
            <nav class="lista-editar" aria-label="Elegir libro">
                <asp:Repeater ID="rptLista" runat="server" EnableViewState="false">
                    <ItemTemplate>
                        <a href="Editar.aspx?id=<%# Eval("Id") %>" <%# Eval("AtributoActual") %>>
                            <span class="lomo" <%# Eval("Lomo") %>></span>
                            <span><%#: Eval("Titulo") %><small><%#: Eval("Autor") %></small></span>
                        </a>
                    </ItemTemplate>
                </asp:Repeater>
            </nav>

            <%-- El formulario es el mismo que usa Agregar: está en Controles/FormularioLibro.ascx --%>
            <div class="editar-form">
                <bib:FormularioLibro ID="formulario" runat="server" />
            </div>
        </asp:Panel>
    </main>
</asp:Content>
