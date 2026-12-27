<%@ Page Title="Mis lecturas · Mi Libros" Language="C#" MasterPageFile="~/Principal.Master" AutoEventWireup="true" CodeBehind="Lecturas.aspx.cs" Inherits="Libros.Lecturas" %>
<%@ MasterType VirtualPath="~/Principal.Master" %>
<%@ Import Namespace="BIZ" %>

<asp:Content ID="ContenidoLecturas" ContentPlaceHolderID="Contenido" runat="server">
    <main class="contenido">
        <div class="fila-titulo">
            <h1 class="titulo-pagina">Mis lecturas</h1>
            <div class="contadores">
                <asp:Literal ID="litContadores" runat="server" />
            </div>
        </div>

        <section class="seccion" aria-labelledby="titulo-actual">
            <h2 class="titulo-seccion" id="titulo-actual">Lectura actual</h2>
           <asp:Repeater ID="rptActual" runat="server" OnItemCommand="rptActual_ItemCommand">
    <ItemTemplate>
        <div class="actual">
            <a class="actual-portada" href="Detalle.aspx?id=<%# Eval("Id") %>"><%# Vistas.Portada((Libro)Container.DataItem, "") %></a>
            <div class="actual-datos">
                <div class="grupo">
                    <a class="actual-enlace" href="Detalle.aspx?id=<%# Eval("Id") %>"><span class="actual-titulo"><%#: Eval("Titulo") %></span></a>
                    <p class="subtitulo"><%#: Eval("Autor") %></p>
                </div>
                <%# Vistas.Progreso((Libro)Container.DataItem) %>
                <div class="grupo">
                    <span class="etiqueta">Páginas leídas</span>
                    <div class="paginas-fila">
                        <asp:TextBox ID="txtLeidas" runat="server" TextMode="Number" CssClass="campo ancho-corto" min="0" placeholder="Leídas" Text='<%# Eval("PaginasLeidas") %>' aria-label="Páginas leídas" />
                        <span>de</span>
                        <asp:TextBox ID="txtTotales" runat="server" TextMode="Number" CssClass="campo ancho-corto" min="1" placeholder="Totales" Text='<%# Eval("PaginasTotales") %>' aria-label="Páginas totales del libro" />
                        <span>páginas</span>
                        <asp:Button ID="btnGuardarPaginas" runat="server" Text="Guardar" CssClass="boton fantasma" CommandName="guardar" CommandArgument='<%# Eval("Id") %>' />
                    </div>
                    <asp:Label ID="lblMensaje" runat="server" CssClass="error" role="alert" />
                </div>
            </div>
        </div>
    </ItemTemplate>
</asp:Repeater>
            <asp:Panel ID="pnlSinActual" runat="server" CssClass="vacio" Visible="false">
                <p style="margin: 0">No tienes ninguna lectura actual. Cambia el estado de un libro a "Lectura actual" desde Editar.</p>
            </asp:Panel>
        </section>

        <section class="seccion" aria-labelledby="titulo-no-leido">
            <h2 class="titulo-seccion" id="titulo-no-leido">No leído</h2>
            <div class="grilla-mini">
                <asp:Repeater ID="rptNoLeido" runat="server">
                    <ItemTemplate><%# Vistas.Mini((Libro)Container.DataItem) %></ItemTemplate>
                </asp:Repeater>
            </div>
            <asp:Panel ID="pnlSinNoLeido" runat="server" CssClass="vacio" Visible="false">
                <p style="margin: 0">No tienes libros sin leer.</p>
            </asp:Panel>
        </section>

        <section class="seccion" aria-labelledby="titulo-leido">
            <h2 class="titulo-seccion" id="titulo-leido">Leídos</h2>
            <div class="grilla-mini">
                <asp:Repeater ID="rptLeido" runat="server">
                    <ItemTemplate><%# Vistas.Mini((Libro)Container.DataItem) %></ItemTemplate>
                </asp:Repeater>
            </div>
            <asp:Panel ID="pnlSinLeido" runat="server" CssClass="vacio" Visible="false">
                <p style="margin: 0">Todavía no marcaste libros como leídos.</p>
            </asp:Panel>
        </section>
    </main>
</asp:Content>
