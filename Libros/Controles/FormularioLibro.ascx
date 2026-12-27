<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="FormularioLibro.ascx.cs" Inherits="Libros.FormularioLibro" %>
<%@ Import Namespace="BIZ" %>

<%-- El formulario de un libro. Lo usan Agregar.aspx (libro nuevo) y Editar.aspx (libro existente). --%>
<div class="formulario">

    <div class="formulario-portada">
        <span class="etiqueta">Portada</span>
        <asp:Literal ID="litPortada" runat="server" />
        <asp:Label ID="lblPortada" runat="server" AssociatedControlID="fuPortada" CssClass="etiqueta" Text="Subir foto de portada" />
        <asp:FileUpload ID="fuPortada" runat="server" CssClass="archivo" accept="image/*" />
        <p class="ayuda">La vista previa se actualiza al guardar.</p>
    </div>

    <div class="formulario-campos">

        <div class="grupo">
            <asp:Label ID="lblTitulo" runat="server" AssociatedControlID="txtTitulo" CssClass="etiqueta" Text="Título" />
            <asp:TextBox ID="txtTitulo" runat="server" CssClass="campo" MaxLength="200" placeholder="Ej: Cumbres borrascosas" />
            <asp:Label ID="lblErrorTitulo" runat="server" CssClass="error" role="alert" Visible="false" Text="Ya existe un libro con ese título en tu biblioteca." />
        </div>

        <div class="grupo">
            <asp:Label ID="lblAutor" runat="server" AssociatedControlID="txtAutor" CssClass="etiqueta" Text="Autor/a" />
            <asp:TextBox ID="txtAutor" runat="server" CssClass="campo" MaxLength="200" placeholder="Ej: Emily Brontë" />
        </div>

        <div class="grupo">
            <span class="etiqueta">Estado de lectura</span>
            <asp:RadioButtonList ID="rblEstado" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal" CssClass="estado-lista">
                <asp:ListItem Value="no_leido" Text="No leído" />
                <asp:ListItem Value="leyendo" Text="Lectura actual" />
                <asp:ListItem Value="leido" Text="Leído" />
            </asp:RadioButtonList>
        </div>

        <div class="grupo">
           <span class="etiqueta">Páginas (solo para Lectura actual)</span>
           <div class="paginas-fila">
                <asp:Label ID="lblPaginasLeidas" runat="server" AssociatedControlID="txtPaginasLeidas" CssClass="solo-lectores" Text="Páginas leídas" />
                <asp:TextBox ID="txtPaginasLeidas" runat="server" TextMode="Number" CssClass="campo ancho-corto" min="0" placeholder="Leídas" />
                <span>de</span>
                <asp:Label ID="lblPaginasTotales" runat="server" AssociatedControlID="txtPaginasTotales" CssClass="solo-lectores" Text="Páginas totales" />
                <asp:TextBox ID="txtPaginasTotales" runat="server" TextMode="Number" CssClass="campo ancho-corto" min="1" placeholder="Totales" />
                <span>páginas</span>
            </div>
            <p class="ayuda">El porcentaje se calcula solo.</p>
        </div>

        <%-- Calificación: cada estrella tiene dos mitades. Tocar la misma nota otra vez la quita. --%>
        <div class="grupo">
            <span class="etiqueta">Calificación</span>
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
                <asp:Label ID="lblNota" runat="server" CssClass="nota-texto" />
            </div>
            <asp:HiddenField ID="hfNota" runat="server" />
            <p class="ayuda">De 1 a 5, con medias estrellas.</p>
        </div>

        <div class="grupo">
            <asp:Label ID="lblDescripcion" runat="server" AssociatedControlID="txtDescripcion" CssClass="etiqueta" Text="Descripción" />
            <asp:TextBox ID="txtDescripcion" runat="server" TextMode="MultiLine" CssClass="campo" placeholder="Un resumen corto, lo que sentiste al leerlo, tus frases favoritas…" />
        </div>

        <div class="grupo">
            <span class="etiqueta">Fanart y fancast</span>
            <div class="imagenes-formulario">
                <%-- Imágenes que el libro ya tiene (solo al editar) --%>
                <asp:Repeater ID="rptImagenes" runat="server" OnItemCommand="rptImagenes_ItemCommand">
                    <ItemTemplate>
                        <div class="imagen-item">
                            <div class="marco">
                                <img src="<%#: Eval("Url") %>" alt="<%#: Eval("Personaje") %>" />
                                <asp:LinkButton ID="btnQuitar" runat="server" CssClass="quitar" CommandName="quitar" CommandArgument='<%# Eval("Id") %>' ToolTip="Quitar imagen" OnClientClick="return confirm('¿Quitar esta imagen?');">✕</asp:LinkButton>
                            </div>
                            <p class="nombre-fijo"><%#: Eval("Personaje") %></p>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>

                <%-- Lugares para subir imágenes nuevas, cada una con el nombre de quién es --%>
                <asp:Repeater ID="rptNuevas" runat="server">
                    <ItemTemplate>
                        <div class="imagen-item nueva">
                            <asp:FileUpload ID="fuNueva" runat="server" CssClass="archivo" accept="image/*" aria-label="Imagen nueva" />
                            <asp:TextBox ID="txtPersonaje" runat="server" CssClass="campo" MaxLength="100" placeholder="¿Quién es?" aria-label="De quién es esta imagen" />
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <p class="ayuda">Cómo imaginas a los personajes: sube hasta 3 imágenes por vez y escribe de quién es cada una. Para más, guarda y vuelve a Editar.</p>
        </div>

        <div class="acciones-formulario">
            <div class="botones">
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar libro" CssClass="boton" OnClick="btnGuardar_Click" />
                <asp:HyperLink ID="lnkCancelar" runat="server" NavigateUrl="~/MisLibros.aspx" CssClass="boton fantasma" Text="Cancelar" />
            </div>
            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar libro" CssClass="boton peligro" Visible="false"
                OnClick="btnEliminar_Click" OnClientClick="return confirm('¿Eliminar este libro y sus imágenes? No se puede deshacer.');" />
        </div>
        <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje" role="status" />
    </div>
</div>
