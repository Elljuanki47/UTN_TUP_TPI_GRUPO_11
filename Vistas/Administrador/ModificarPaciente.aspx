<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ModificarPaciente.aspx.cs" Inherits="Vistas.Administrador.ModificarPaciente" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }

        .auto-style2 {
            width: 200px;
        }

        .auto-style1 td {
            padding-top: 4px;
            padding-bottom: 4px;
        }
    </style>

</head>
<body>

    <form id="form1" runat="server">

        <div>
            <asp:Label ID="lblUsuario" runat="server" Text="Usuario: (sin sesión)" Font-Size="12pt" Font-Bold="True"></asp:Label>
            &nbsp;|&nbsp;
            <asp:HyperLink ID="hlInicio" runat="server" NavigateUrl="~/Administrador/InicioAdmin.aspx" Font-Size="12pt" Font-Bold="True">Inicio</asp:HyperLink>
            &nbsp;|&nbsp;
            <asp:HyperLink ID="hlSalir" runat="server" NavigateUrl="~/Login.aspx" Font-Size="12pt" Font-Bold="True">Cerrar sesión</asp:HyperLink>
        </div>

        <hr />

        <div>

            <h1>Modificar Paciente</h1>

            <asp:Label ID="lblSeleccionPaciente" runat="server" Text="Seleccione el DNI del paciente a modificar:" Font-Size="12pt"></asp:Label>

            <asp:DropDownList ID="ddlPacientes" runat="server" Width="180px" Font-Size="12pt" AutoPostBack="True" CausesValidation="False" OnSelectedIndexChanged="ddlPacientes_SelectedIndexChanged"></asp:DropDownList>

            <asp:RequiredFieldValidator ID="rfvPacientes" runat="server" ControlToValidate="ddlPacientes" InitialValue="0" ErrorMessage="Seleccione un paciente." ForeColor="Red" />

            <asp:Panel ID="pnlDatosPaciente" runat="server" Visible="False">

            <table class="auto-style1">

                <tr>
                    <td colspan="2">
                    <br />
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2"><asp:Label ID="lblDni" runat="server" Text="DNI:" Font-Size="12pt"></asp:Label></td>
                    <td>
                        <asp:TextBox ID="txtDni" runat="server" Width="220px" Font-Size="12pt"></asp:TextBox>

                        <asp:RequiredFieldValidator ID="rfvDni" runat="server" ControlToValidate="txtDni" ErrorMessage="Ingrese el DNI." ForeColor="Red" />

                        <asp:RegularExpressionValidator ID="revDni" runat="server" ControlToValidate="txtDni" ValidationExpression="^[0-9]{7,8}$" ErrorMessage="El DNI debe tener 7 u 8 dígitos." ForeColor="Red" />
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2"><asp:Label ID="lblNombre" runat="server" Text="Nombre:" Font-Size="12pt"></asp:Label></td>
                    <td>
                        <asp:TextBox ID="txtNombre" runat="server" Width="220px" Font-Size="12pt"></asp:TextBox>

                        <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txtNombre" ErrorMessage="Ingrese el nombre." ForeColor="Red" />

                    </td>
                </tr>

                <tr>
                    <td class="auto-style2"><asp:Label ID="lblApellido" runat="server" Text="Apellido:" Font-Size="12pt"></asp:Label></td>
                    <td>
                        <asp:TextBox ID="txtApellido" runat="server" Width="220px" Font-Size="12pt"></asp:TextBox>

                        <asp:RequiredFieldValidator ID="rfvApellido" runat="server" ControlToValidate="txtApellido" ErrorMessage="Ingrese el apellido." ForeColor="Red" />
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2"><asp:Label ID="lblSexo" runat="server" Text="Sexo:" Font-Size="12pt"></asp:Label></td>
                    <td>
                        <asp:DropDownList ID="ddlSexo" runat="server" Width="228px" Font-Size="12pt">
                            <asp:ListItem Text="Masculino" Value="Masculino"></asp:ListItem>
                            <asp:ListItem Text="Femenino" Value="Femenino"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2"><asp:Label ID="lblNacionalidad" runat="server" Text="Nacionalidad:" Font-Size="12pt"></asp:Label></td>
                    <td>
                        <asp:TextBox ID="txtNacionalidad" runat="server" Width="220px" Font-Size="12pt"></asp:TextBox>

                        <asp:RequiredFieldValidator ID="rfvNacionalidad" runat="server" ControlToValidate="txtNacionalidad" ErrorMessage="Ingrese la nacionalidad." ForeColor="Red" />
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2"><asp:Label ID="lblFechaNacimiento" runat="server" Text="Fecha de nacimiento:" Font-Size="12pt"></asp:Label></td>
                    <td>
                        <asp:TextBox ID="txtFechaNacimiento" runat="server" TextMode="Date" Width="223px" Font-Size="12pt"></asp:TextBox>

                        <asp:RequiredFieldValidator ID="rfvFechaNacimiento" runat="server" ControlToValidate="txtFechaNacimiento" ErrorMessage="Ingrese la fecha de nacimiento." ForeColor="Red" />
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2"><asp:Label ID="lblDireccion" runat="server" Text="Dirección:" Font-Size="12pt"></asp:Label></td>
                    <td>
                        <asp:TextBox ID="txtDireccion" runat="server" Width="220px" Font-Size="12pt"></asp:TextBox>

                        <asp:RequiredFieldValidator ID="rfvDireccion" runat="server" ControlToValidate="txtDireccion" ErrorMessage="Ingrese la dirección." ForeColor="Red" />
                    </td>
                </tr>
 
                <tr>
                    <td class="auto-style2">Provincia:</td>
                    <td>
                        <asp:DropDownList ID="ddlProvincia" runat="server" Width="228px" AutoPostBack="True" CausesValidation="False" OnSelectedIndexChanged="ddlProvincia_SelectedIndexChanged">
                            <asp:ListItem Text="-- Seleccione --" Value="0" />
                            <asp:ListItem Text="Buenos Aires" Value="1" />
                            <asp:ListItem Text="Córdoba" Value="2" />
                            <asp:ListItem Text="Santa Fe" Value="3" />
                        </asp:DropDownList>
                
                        <asp:RequiredFieldValidator ID="rfvProvincia" runat="server" ControlToValidate="ddlProvincia" InitialValue="0" ErrorMessage="Seleccione una provincia." ForeColor="Red" />
                    </td>
                </tr>
                
                <tr>
                    <td class="auto-style2">Localidad:</td>
                    <td>
                        <asp:DropDownList ID="ddlLocalidad" runat="server" Width="228px">
                            <asp:ListItem Text="-- Seleccione --" Value="0" />
                        </asp:DropDownList>
                
                        <asp:RequiredFieldValidator ID="rfvLocalidad" runat="server" ControlToValidate="ddlLocalidad" InitialValue="0" ErrorMessage="Seleccione una localidad." ForeColor="Red" />
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2"><asp:Label ID="lblEmail" runat="server" Text="Correo electrónico:" Font-Size="12pt"></asp:Label></td>
                    <td>
                        <asp:TextBox ID="txtEmail" runat="server" Width="220px" Font-Size="12pt"></asp:TextBox>
                         
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Ingrese el correo electrónico." ForeColor="Red" />

                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ErrorMessage="Ingrese un correo válido." ForeColor="Red" />
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2"><asp:Label ID="lblTelefono" runat="server" Text="Teléfono:" Font-Size="12pt"></asp:Label></td>
                    <td>
                        <asp:TextBox ID="txtTelefono" runat="server" Width="220px" Font-Size="12pt"></asp:TextBox>

                        <asp:RequiredFieldValidator ID="rfvTelefono" runat="server" ControlToValidate="txtTelefono" ErrorMessage="Ingrese el teléfono." ForeColor="Red" />
                    </td>
                </tr>


                <tr>
                    <td></td>
                    <td>
                    <br />
                        <asp:Button ID="btnGuardarCambios" runat="server" Text="Guardar Cambios" Font-Size="12pt" OnClick="btnGuardarCambios_Click" />
                    </td>
                </tr>

            </table>

            </asp:Panel>

            <br />

            <asp:Label ID="lblMensaje" runat="server"></asp:Label>

        </div>

    </form>

</body>

</html>
