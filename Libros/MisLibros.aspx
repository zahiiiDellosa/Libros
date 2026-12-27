<%@ Page Title="Mis libros · Mi Libros" Language="C#" MasterPageFile="~/Principal.Master" AutoEventWireup="true" CodeBehind="MisLibros.aspx.cs" Inherits="Libros.MisLibros" %>
<%@ MasterType VirtualPath="~/Principal.Master" %>
<%@ Import Namespace="BIZ" %>

<asp:Content ID="ContenidoMisLibros" ContentPlaceHolderID="Contenido" runat="server">
    <main class="contenido">
        <div class="fila-titulo">
            <div class="grupo">
                <h1 class="titulo-pagina">Mis libros</h1>
                <asp:Label ID="lblCuenta" runat="server" CssClass="subtitulo" />
            </div>
            <%-- Buscador: con Enter también busca (DefaultButton) --%>
            <asp:Panel ID="pnlBuscar" runat="server" CssClass="buscador" DefaultButton="btnBuscar">
                <asp:Label ID="lblBuscar" runat="server" AssociatedControlID="txtBuscar" CssClass="solo-lectores" Text="Buscar un libro" />
                <asp:TextBox ID="txtBuscar" runat="server" CssClass="campo campo-buscar" placeholder="Buscar por título o autor/a" />
                <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="boton fantasma" OnClick="btnBuscar_Click" />
            </asp:Panel>
        </div>

        <%-- Filtros por estado (son enlaces; se arman en el código) --%>
        <div class="chips" role="group" aria-label="Filtrar por estado">
            <asp:Literal ID="litFiltros" runat="server" />
        </div>

        <div class="grilla-libros">
            <asp:Repeater ID="rptLibros" runat="server">
                <ItemTemplate>
                    <a class="tarjeta-libro" href="Detalle.aspx?id=<%# Eval("Id") %>">
                        <%# Vistas.Portada((Libro)Container.DataItem, "") %>
                        <div class="tarjeta-info">
                            <p class="tarjeta-titulo"><%#: Eval("Titulo") %></p>
                            <p class="tarjeta-autor"><%#: Eval("Autor") %></p>
                            <div class="tarjeta-pie">
                                <%# Vistas.Estrellas(((Libro)Container.DataItem).Calificacion, 16) %>
                                <%# Vistas.PildoraEstado(((Libro)Container.DataItem).Estado) %>
                            </div>
                        </div>
                    </a>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <asp:Panel ID="pnlVacio" runat="server" CssClass="vacio" Visible="false">
            <p style="margin: 0"><asp:Literal ID="litVacio" runat="server" /></p>
            <div class="botones"><a class="boton" href="Agregar.aspx">Agregar un libro</a></div>
        </asp:Panel>
    </main>
</asp:Content>
