<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AgregarPaciente.aspx.cs" Inherits="Vistas.Administrador.AgregarPaciente" %>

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
            <h1>Agregar paciente</h1>

            <table class="auto-style1">

                <tr>
                    <td class="auto-style2">DNI:</td>
                    <td>
                        <asp:TextBox ID="txtDni" runat="server" Width="220px" Font-Size="12pt"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvDni" runat="server" MarginLeft="10pt" 
                            ControlToValidate="txtDni"
                            ErrorMessage="El DNI no puede quedar vacio"
                            ForeColor="Red" />
                        <asp:RegularExpressionValidator ID="revDni" runat="server"
                            ControlToValidate="txtDni"
                            ValidationExpression="^[0-9]{7,8}$"
                            ErrorMessage="Ingrese un DNI de 7 u 8 dígitos, sin puntos."
                            ForeColor="Red" Display="Dynamic" />

                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Nombre:</td>
                    <td>
                        <asp:TextBox ID="txtNombre" runat="server" Width="220px" Font-Size="12pt"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvNombre" runat="server"
                            ControlToValidate="txtNombre"
                            ErrorMessage="El nombre no puede quedar vacio"
                            ForeColor="Red" />
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Apellido:</td>
                    <td>
                        <asp:TextBox ID="txtApellido" runat="server" Width="220px" Font-Size="12pt"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvApellido" runat="server"
                            ControlToValidate="txtApellido"
                            ErrorMessage="El apellido no puede quedar vacio"
                            ForeColor="Red" />
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Sexo:</td>
                    <td>
                        <asp:DropDownList ID="ddlSexo" runat="server" Width="228px" Font-Size="12pt">
                            <asp:ListItem Text="-- Seleccione su Sexo --" Value="0" />
                            <asp:ListItem Text="Masculino" Value="1" />
                            <asp:ListItem Text="Femenino" Value="2" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvSexo" runat="server"
                            ControlToValidate="ddlSexo"
                            InitialValue="0"
                            ErrorMessage="Debe seleccionar un sexo"
                            ForeColor="Red" />
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Nacionalidad:</td>
                    <td>
                        <asp:TextBox ID="txtNacionalidad" runat="server" Width="220px" Font-Size="12pt"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvNacionalidad" runat="server"
                            ControlToValidate="txtNacionalidad"
                            ErrorMessage="La nacionalidad no puede quedar vacia"
                            ForeColor="Red" />
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Fecha de Nacimiento:</td>
                    <td>
                        <asp:TextBox ID="txtFechaNacimiento" runat="server" Width="222px" Font-Size="12pt" TextMode="Date"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvFecha" runat="server"
                            ControlToValidate="txtFechaNacimiento"
                            ErrorMessage="Debe seleccionar una fecha de nacimiento"
                            ForeColor="Red" />
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Dirección:</td>
                    <td>
                        <asp:TextBox ID="txtDireccion" runat="server" Width="220px" Font-Size="12pt"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvDireccion" runat="server"
                            ControlToValidate="txtDireccion"
                            ErrorMessage="La dirección no puede quedar vacia"
                            ForeColor="Red" />
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Provincia:</td>
                    <td>
                        <asp:DropDownList ID="ddlProvincia" runat="server" Width="228px" Font-Size="12pt" AutoPostBack="True" OnSelectedIndexChanged="ddlProvincia_SelectedIndexChanged" CausesValidation="False">
                            <asp:ListItem Text="-- Seleccione una Provincia --" Value="0" />
                            <asp:ListItem Text="Buenos Aires" Value="1" />
                            <asp:ListItem Text="Córdoba" Value="2" />
                            <asp:ListItem Text="Santa Fe" Value="3" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvProvincia" runat="server"
                            ControlToValidate="ddlProvincia" InitialValue="0"
                            ErrorMessage="Seleccione una Provincia."
                            ForeColor="Red" Display="Dynamic" />
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Localidad:</td>
                    <td>
                        <asp:DropDownList ID="ddlLocalidad" runat="server" Width="228px" Font-Size="12pt">
                            <asp:ListItem Text="-- Seleccione una Provincia --" Value="0" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvLocalidad" runat="server" ControlToValidate="ddlLocalidad" InitialValue="0" ErrorMessage="Seleccione una Localidad." ForeColor="Red" Display="Dynamic" />
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Teléfono:</td>
                    <td>
                        <asp:TextBox ID="txtTelefono" runat="server" Width="220px" Font-Size="12pt" TextMode="Phone" />
                        <asp:RequiredFieldValidator ID="rfvTelefono" runat="server"
                            ControlToValidate="txtTelefono"
                            ErrorMessage="Ingrese el teléfono."
                            ForeColor="Red" Display="Dynamic" />
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Email:</td>
                    <td>
                        <asp:TextBox ID="txtEmail" runat="server" Width="220px" Font-Size="12pt"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server"
                            ControlToValidate="txtEmail"
                            ErrorMessage="El email no puede quedar vacio"
                            ForeColor="Red" />
                        <asp:RegularExpressionValidator ID="revEmail" runat="server"
                            ControlToValidate="txtEmail"
                            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                            ErrorMessage="Ingrese un correo válido. Ejemplo: nombre@dominio.com"
                            ForeColor="Red" Display="Dynamic" />
                    </td>
                </tr>

                <tr>
                    <td>&nbsp;</td>
                    <td>
                        <br />
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar Paciente" Font-Size="12pt" OnClick="btnGuardar_Click" />
                    </td>
                </tr>

            </table>

            <br />
            <asp:Label ID="lblMensaje" runat="server" />

        </div>
    </form>
</body>
</html>
