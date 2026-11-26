
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ListadoPacientes.aspx.cs" Inherits="Vistas.Administrador.ListadoPacientes" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Listado de pacientes</title>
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
            <h1>Listado de Pacientes</h1>

            <asp:Button ID="btnAgregarPaciente" runat="server"
                Text="Agregar Paciente"
                Width="160px"
                Font-Size="12pt"
                PostBackUrl="~/Administrador/AgregarPaciente.aspx" />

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

            <asp:Label ID="lblFiltro" runat="server"
                Text="Filtrar por: " />

            <asp:DropDownList ID="ddlFiltro" runat="server"
                AutoPostBack="True"
                OnSelectedIndexChanged="ddlFiltro_SelectedIndexChanged">
                <asp:ListItem Text="Todos" Value="0" />
                <asp:ListItem Text="Juan" Value="1" />
                <asp:ListItem Text="María" Value="2" />
                <asp:ListItem Text="Martín" Value="3" />
                <asp:ListItem Text="Sofía" Value="4" />
            </asp:DropDownList>

            <br />
            <br />

            <asp:GridView ID="gvPacientes" runat="server"
                AutoGenerateColumns="False"
                CellPadding="10"
                Font-Size="14pt"
                AllowPaging="True"
                PageSize="3"
                DataKeyNames="ID_Paciente"
                OnPageIndexChanging="gvPacientes_PageIndexChanging"
                OnRowCommand="gvPacientes_RowCommand">

                <Columns>

                    <asp:BoundField DataField="ID_Paciente"
                        HeaderText="ID PACIENTE"
                        ItemStyle-HorizontalAlign="Center" />

                    <asp:BoundField DataField="DNI_Paciente"
                        HeaderText="DNI"
                        ItemStyle-HorizontalAlign="Center" />

                    <asp:BoundField DataField="Nombre_Paciente"
                        HeaderText="NOMBRE"
                        ItemStyle-HorizontalAlign="Center" />

                    <asp:BoundField DataField="Apellido_Paciente"
                        HeaderText="APELLIDO"
                        ItemStyle-HorizontalAlign="Center" />

                    <asp:BoundField DataField="FechaNacimiento_Paciente"
                        HeaderText="FECHA DE NACIMIENTO"
                        DataFormatString="{0:dd/MM/yyyy}"
                        ItemStyle-HorizontalAlign="Center" />

                    <asp:BoundField DataField="Telefono_Paciente"
                        HeaderText="TELÉFONO"
                        ItemStyle-HorizontalAlign="Center" />

                    <asp:BoundField DataField="CorreoElectronico_Paciente"
                        HeaderText="EMAIL"
                        ItemStyle-HorizontalAlign="Center" />

                    <asp:TemplateField HeaderText="MODIFICAR"
                        ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnModificar" runat="server"
                                Text="Modificar"
                                CommandName="ModificarPaciente"
                                CommandArgument='<%# Eval("ID_Paciente") %>'
                                CausesValidation="False" />
                        </ItemTemplate>
                    </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ELIMINAR"
                        ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnEliminar" runat="server"
                                Text="Eliminar"
                                CommandName="EliminarPaciente"
                                CommandArgument='<%# Eval("ID_Paciente") %>'
                                CausesValidation="False"
                                OnClientClick="return confirm('¿Está seguro que desea eliminar el registro?');" />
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
