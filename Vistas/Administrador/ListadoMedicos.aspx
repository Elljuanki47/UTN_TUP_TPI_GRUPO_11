
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ListadoMedicos.aspx.cs" Inherits="Vistas.Administrador.ListadoMedicos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Listado de médicos</title>
</head>
<body>
    <form id="form1" runat="server">

        <div>
            <asp:Label ID="lblUsuario" runat="server"
                Text="Usuario: (sin sesión)"
                Font-Size="12pt"
                Font-Bold="True"></asp:Label>

            &nbsp;|&nbsp;

            <asp:HyperLink ID="hlInicio" runat="server"
                NavigateUrl="~/Administrador/InicioAdmin.aspx"
                Font-Size="12pt"
                Font-Bold="True">Inicio</asp:HyperLink>

            &nbsp;|&nbsp;

            <asp:HyperLink ID="hlSalir" runat="server"
                NavigateUrl="~/Login.aspx"
                Font-Size="12pt"
                Font-Bold="True">Cerrar sesión</asp:HyperLink>
        </div>

        <hr />

        <div>
            <h1>Listado de Médicos</h1>

            <asp:Button ID="btnAgregarMedico" runat="server"
                Text="Agregar Médico"
                Width="160px"
                Font-Size="12pt"
                PostBackUrl="~/Administrador/AgregarMedico.aspx" />

            <br />
            <br />

            <table>
                <tr>
                    <td>
                        <asp:Label ID="lblBuscar" runat="server"
                            Text="Buscar por DNI:"
                            Font-Size="14pt"></asp:Label>
                    </td>

                    <td>
                        <asp:TextBox ID="txtDniBuscar" runat="server"
                            Width="180px"></asp:TextBox>
                    </td>

                    <td>
                        <asp:Button ID="btnBuscar" runat="server"
                            Text="Buscar"
                            Width="120px"
                            Font-Size="12pt"
                            OnClick="btnBuscar_Click" />
                    </td>

                    <td>
                        <asp:Button ID="btnMostrarTodos" runat="server"
                            Text="Mostrar Todos"
                            Width="120px"
                            Font-Size="12pt"
                            CausesValidation="False"
                            OnClick="btnMostrarTodos_Click" />
                    </td>
                </tr>
            </table>

            <br />

            <asp:Label ID="lblEspecialidad" runat="server"
                Text="Filtrar por especialidad: " />

            <asp:DropDownList ID="ddlEspecialidad" runat="server"
                AutoPostBack="True"
                OnSelectedIndexChanged="ddlEspecialidad_SelectedIndexChanged">
            </asp:DropDownList>

            <br />
            <br />

            <asp:GridView ID="gvMedicos" runat="server"
                AutoGenerateColumns="False"
                CellPadding="10"
                Font-Size="14pt"
                AllowPaging="True"
                PageSize="3"
                DataKeyNames="ID_Medico"
                OnPageIndexChanging="gvMedicos_PageIndexChanging"
                OnRowCommand="gvMedicos_RowCommand">

                <Columns>

                    <asp:BoundField DataField="Legajo"
                        HeaderText="LEGAJO"
                        ItemStyle-HorizontalAlign="Center" />

                    <asp:BoundField DataField="DNI"
                        HeaderText="DNI"
                        ItemStyle-HorizontalAlign="Center" />

                    <asp:BoundField DataField="Nombre"
                        HeaderText="NOMBRE"
                        ItemStyle-HorizontalAlign="Center" />

                    <asp:BoundField DataField="Apellido"
                        HeaderText="APELLIDO"
                        ItemStyle-HorizontalAlign="Center" />

                    <asp:BoundField
                        DataField="Fecha de Nacimiento"
                        HeaderText="Fecha de Nacimiento"
                        DataFormatString="{0:dd/MM/yyyy}" />

                    <asp:BoundField DataField="Especialidad"
                        HeaderText="ESPECIALIDAD"
                        ItemStyle-HorizontalAlign="Center" />

                    <asp:BoundField DataField="Telefono"
                        HeaderText="TELÉFONO"
                        ItemStyle-HorizontalAlign="Center" />

                    <asp:BoundField DataField="Email"
                        HeaderText="EMAIL"
                        ItemStyle-HorizontalAlign="Center" />

                    <asp:BoundField DataField="Horario"
                        HeaderText="DÍAS Y HORARIO DE ATENCIÓN"
                        ItemStyle-HorizontalAlign="Center" />

                    <asp:TemplateField HeaderText="MODIFICAR"
                        ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>

                            <asp:LinkButton ID="btnModificar" runat="server"
                                Text="Modificar"
                                CommandName="ModificarMedico"
                                CommandArgument='<%# Eval("ID_Medico") %>'
                                CausesValidation="False" />

                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="ELIMINAR">
                        <ItemTemplate>
                            <asp:LinkButton
                                ID="btnEliminar"
                                runat="server"
                                Text="Eliminar"
                                CommandName="EliminarMedico"
                                CommandArgument='<%# Eval("ID_Medico") %>'
                                CausesValidation="False"
                                OnClientClick="return confirm('¿Está seguro de que desea eliminar este médico?');">
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

            <br />

            <asp:Label ID="lblMensaje" runat="server"></asp:Label>

        </div>

    </form>
</body>
</html>
