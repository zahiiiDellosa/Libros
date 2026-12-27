<%@ Page Title="Detalle del libro · Mi Biblioteca" Language="C#" MasterPageFile="~/Principal.Master" AutoEventWireup="true" CodeBehind="Detalle.aspx.cs" Inherits="Libros.Detalle" %>
<%@ MasterType VirtualPath="~/Principal.Master" %>
<%@ Import Namespace="BIZ" %>

<asp:Content ID="ContenidoDetalle" ContentPlaceHolderID="Contenido" runat="server">
    <main class="contenido">

        <asp:Panel ID="pnlNoEncontrado" runat="server" CssClass="vacio" Visible="false">
            <p style="margin: 0">No encontré ese libro.</p>
            <a class="boton" href="MisLibros.aspx">Volver a mis libros</a>
        </asp:Panel>

        <asp:Panel ID="pnlLibro" runat="server">
            <a class="volver" href="MisLibros.aspx">← Volver a mis libros</a>

            <section class="detalle">
                <div class="detalle-portada">
                    <asp:Literal ID="litPortada" runat="server" />
                </div>
                <div class="detalle-datos">
                    <div class="grupo">
                        <span><asp:Literal ID="litEstado" runat="server" /></span>
                        <h1 class="detalle-titulo"><asp:Literal ID="litTitulo" runat="server" Mode="Encode" /></h1>
                        <p class="subtitulo grande"><asp:Literal ID="litAutor" runat="server" Mode="Encode" /></p>
                    </div>

                    <asp:Panel ID="pnlProgreso" runat="server" CssClass="grupo" Visible="false">
                        <span class="etiqueta">Progreso: <asp:Literal ID="litProgreso" runat="server" /></span>
                        <asp:Literal ID="litBarra" runat="server" />
                    </asp:Panel>

                    <%-- Calificación: tocar la mitad izquierda o derecha de una estrella --%>
                    <div class="grupo">
                        <span class="etiqueta">Mi calificación</span>
                        <div class="selector-estrellas">
                            <span class="estrellas" role="group" aria-label="Calificación">
                                <asp:Repeater ID="rptNota" runat="server" OnItemCommand="rptNota_ItemCommand">
                                    <ItemTemplate>
                                        <span class="estrella" style="--t: 40px; --relleno: <%# Eval("Relleno") %>">
                                            <%# Vistas.EstrellaVacia() %>
                                            <%# Vistas.EstrellaLlena() %>
                                            <asp:LinkButton ID="btnMitad" runat="server" CssClass="mitad izq" CommandName="nota" CommandArgument='<%# Eval("ArgumentoMitad") %>' ToolTip='<%# Eval("EtiquetaMitad") %>' />
                                            <asp:LinkButton ID="btnEntera" runat="server" CssClass="mitad der" CommandName="nota" CommandArgument='<%# Eval("ArgumentoEntera") %>' ToolTip='<%# Eval("EtiquetaEntera") %>' />
                                        </span>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </span>
                            <asp:Label ID="lblNotaTexto" runat="server" CssClass="nota-texto" />
                        </div>
                        <asp:Label ID="lblNotaMensaje" runat="server" CssClass="mensaje" role="status" />
                    </div>

                    <div class="grupo">
                        <span class="etiqueta">Descripción</span>
                        <p class="descripcion"><asp:Literal ID="litDescripcion" runat="server" Mode="Encode" /></p>
                    </div>

                    <div class="botones">
                        <asp:HyperLink ID="lnkEditar" runat="server" CssClass="boton" Text="Editar libro" />
                    </div>
                </div>
            </section>

            <section class="seccion">
                <div class="fila-titulo">
                    <h2 class="titulo-seccion">Fanart y fancast</h2>
                    <p class="subtitulo">Cómo imagino a los personajes</p>
                </div>
                <div class="galeria">
                    <asp:Repeater ID="rptImagenes" runat="server">
                        <ItemTemplate>
                            <figure class="imagen-fan">
                                <div class="marco"><img src="<%#: Eval("Url") %>" alt="<%#: Eval("Personaje") %>" /></div>
                                <%# string.IsNullOrEmpty((string)Eval("Personaje")) ? "" : "<figcaption>" + Util.Encode((string)Eval("Personaje")) + "</figcaption>" %>
                            </figure>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <asp:Panel ID="pnlSinImagenes" runat="server" CssClass="vacio" Visible="false">
                    <p style="margin: 0">Todavía no agregaste imágenes.</p>
                    <asp:HyperLink ID="lnkAgregarImagenes" runat="server" CssClass="boton fantasma" Text="Agregar imágenes" />
                </asp:Panel>
            </section>
        </asp:Panel>

    </main>
</asp:Content>
