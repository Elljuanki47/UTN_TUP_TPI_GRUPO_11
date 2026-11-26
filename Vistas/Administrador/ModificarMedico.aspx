<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ModificarMedico.aspx.cs" Inherits="Vistas.Administrador.ModificarMedico" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }

        .auto-style2 {
            width: 220px;
        }

        .auto-style3 {
            width: 240px;
        }

        td {
            padding: 4px;
            vertical-align: middle;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <div>
            <asp:Label ID="lblUsuario" runat="server" Text="Usuario: (sin sesión)"></asp:Label>
            &nbsp;|&nbsp;
            <asp:HyperLink ID="hlInicio" runat="server" NavigateUrl="~/Administrador/InicioAdmin.aspx">Inicio</asp:HyperLink>
            &nbsp;|&nbsp;
            <asp:HyperLink ID="hlSalir" runat="server" NavigateUrl="~/Login.aspx">Cerrar sesión</asp:HyperLink>
        </div>

        <hr />

        <h2>Modificar médico</h2>

        <table class="auto-style1">

            <tr>
                <td class="auto-style2">Seleccione el médico a modificar:</td>
                <td class="auto-style3">
                    <asp:DropDownList ID="ddlMedicos" runat="server"
                        AutoPostBack="True"
                        OnSelectedIndexChanged="ddlMedicos_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
                <td>
                    <asp:Label ID="lblSeleccione" runat="server"
                        ForeColor="Red"></asp:Label>
                </td>
            </tr>

        </table>

        <asp:Panel ID="pnlDatosMedico" runat="server" Visible="False">

            <hr />
            <h3>Datos del médico</h3>

            <table class="auto-style1">

                <tr>
                    <td class="auto-style2">Legajo:</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtLegajo" runat="server"></asp:TextBox>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="rfvLegajo" runat="server"
                            ControlToValidate="txtLegajo"
                            ErrorMessage="Debe ingresar el legajo"
                            ForeColor="Red" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Nombre:</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="rfvNombre" runat="server"
                            ControlToValidate="txtNombre"
                            ErrorMessage="Debe ingresar el nombre"
                            ForeColor="Red" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Apellido:</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtApellido" runat="server"></asp:TextBox>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="rfvApellido" runat="server"
                            ControlToValidate="txtApellido"
                            ErrorMessage="Debe ingresar el apellido"
                            ForeColor="Red" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">DNI:</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtDni" runat="server"></asp:TextBox>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="rfvDni" runat="server"
                            ControlToValidate="txtDni"
                            ErrorMessage="Debe ingresar el DNI"
                            ForeColor="Red" Display="Dynamic">
                        </asp:RequiredFieldValidator>

                        <asp:RegularExpressionValidator ID="revDni" runat="server"
                            ControlToValidate="txtDni"
                            ValidationExpression="^\d{7,8}$"
                            ErrorMessage="El DNI debe tener 7 u 8 dígitos"
                            ForeColor="Red" Display="Dynamic">
                        </asp:RegularExpressionValidator>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Sexo:</td>
                    <td class="auto-style3">
                        <asp:DropDownList ID="ddlSexo" runat="server">
                            <asp:ListItem Text="-- Seleccione --" Value="0" />
                            <asp:ListItem Text="Masculino" Value="1" />
                            <asp:ListItem Text="Femenino" Value="2" />
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="rfvSexo" runat="server"
                            ControlToValidate="ddlSexo"
                            InitialValue="0"
                            ErrorMessage="Debe seleccionar el sexo"
                            ForeColor="Red" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Nacionalidad:</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtNacionalidad" runat="server"></asp:TextBox>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="rfvNacionalidad" runat="server"
                            ControlToValidate="txtNacionalidad"
                            ErrorMessage="Debe ingresar la nacionalidad"
                            ForeColor="Red" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Fecha de nacimiento:</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtFechaNacimiento" runat="server"
                            TextMode="Date"></asp:TextBox>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="rfvFechaNacimiento" runat="server"
                            ControlToValidate="txtFechaNacimiento"
                            ErrorMessage="Debe ingresar la fecha de nacimiento"
                            ForeColor="Red" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Especialidad:</td>
                    <td class="auto-style3">
                        <asp:DropDownList ID="ddlEspecialidad" runat="server">
                            <asp:ListItem Text="-- Seleccione --" Value="0" />
                            <asp:ListItem Text="Cardiología" Value="1" />
                            <asp:ListItem Text="Pediatría" Value="2" />
                            <asp:ListItem Text="Clínica Médica" Value="3" />
                            <asp:ListItem Text="Dermatología" Value="4" />
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="rfvEspecialidad" runat="server"
                            ControlToValidate="ddlEspecialidad"
                            InitialValue="0"
                            ErrorMessage="Debe seleccionar una especialidad"
                            ForeColor="Red" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Dirección:</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtDireccion" runat="server"></asp:TextBox>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="rfvDireccion" runat="server"
                            ControlToValidate="txtDireccion"
                            ErrorMessage="Debe ingresar la dirección"
                            ForeColor="Red" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Provincia:</td>
                    <td class="auto-style3">
                        <asp:DropDownList ID="ddlProvincia" runat="server">
                            <asp:ListItem Text="-- Seleccione --" Value="0" />
                            <asp:ListItem Text="Buenos Aires" Value="1" />
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="rfvProvincia" runat="server"
                            ControlToValidate="ddlProvincia"
                            InitialValue="0"
                            ErrorMessage="Debe seleccionar una provincia"
                            ForeColor="Red" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Localidad:</td>
                    <td class="auto-style3">
                        <asp:DropDownList ID="ddlLocalidad" runat="server">
                            <asp:ListItem Text="-- Seleccione --" Value="0" />
                            <asp:ListItem Text="San Fernando" Value="1" />
                            <asp:ListItem Text="Tigre" Value="2" />
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="rfvLocalidad" runat="server"
                            ControlToValidate="ddlLocalidad"
                            InitialValue="0"
                            ErrorMessage="Debe seleccionar una localidad"
                            ForeColor="Red" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Teléfono:</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtTelefono" runat="server"></asp:TextBox>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="rfvTelefono" runat="server"
                            ControlToValidate="txtTelefono"
                            ErrorMessage="Debe ingresar el teléfono"
                            ForeColor="Red" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Correo electrónico:</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtCorreo" runat="server"></asp:TextBox>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="rfvCorreo" runat="server"
                            ControlToValidate="txtCorreo"
                            ErrorMessage="Debe ingresar el correo"
                            ForeColor="Red" Display="Dynamic">
                        </asp:RequiredFieldValidator>

                        <asp:RegularExpressionValidator ID="revCorreo" runat="server"
                            ControlToValidate="txtCorreo"
                            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                            ErrorMessage="Formato de correo inválido"
                            ForeColor="Red" Display="Dynamic">
                        </asp:RegularExpressionValidator>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Usuario:</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtUsuarioMedico" runat="server"></asp:TextBox>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="rfvUsuarioMedico" runat="server"
                            ControlToValidate="txtUsuarioMedico"
                            ErrorMessage="Debe ingresar el usuario"
                            ForeColor="Red" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Nueva contraseña:</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtContraseniaMedico" runat="server"
                            TextMode="Password"></asp:TextBox>
                    </td>
                    <td>Dejar vacío para conservar la contraseña actual.</td>
                </tr>

                <tr>
                    <td class="auto-style2">Confirmar nueva contraseña:</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtConfirmarContrasenia" runat="server"
                            TextMode="Password"></asp:TextBox>
                    </td>
                    <td>
                        <asp:CompareValidator ID="cvContrasenia" runat="server"
                            ControlToValidate="txtConfirmarContrasenia"
                            ControlToCompare="txtContraseniaMedico"
                            ErrorMessage="Las contraseñas no coinciden"
                            ForeColor="Red" Display="Dynamic">
                        </asp:CompareValidator>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Días de atención:</td>
                    <td class="auto-style3">
                        <asp:CheckBoxList ID="cblDiasAtencion" runat="server">
                            <asp:ListItem Text="Lunes" Value="Lunes" />
                            <asp:ListItem Text="Martes" Value="Martes" />
                            <asp:ListItem Text="Miércoles" Value="Miercoles" />
                            <asp:ListItem Text="Jueves" Value="Jueves" />
                            <asp:ListItem Text="Viernes" Value="Viernes" />
                            <asp:ListItem Text="Sábado" Value="Sabado" />
                        </asp:CheckBoxList>
                    </td>
                    <td>
                        <asp:Label ID="lblDiasError" runat="server"
                            ForeColor="Red"></asp:Label>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Horario desde:</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtHorarioDesde" runat="server"
                            TextMode="Time"></asp:TextBox>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="rfvHorarioDesde" runat="server"
                            ControlToValidate="txtHorarioDesde"
                            ErrorMessage="Debe ingresar el horario inicial"
                            ForeColor="Red" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">Horario hasta:</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="txtHorarioHasta" runat="server"
                            TextMode="Time"></asp:TextBox>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="rfvHorarioHasta" runat="server"
                            ControlToValidate="txtHorarioHasta"
                            ErrorMessage="Debe ingresar el horario final"
                            ForeColor="Red" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td class="auto-style2">
                        <asp:Button ID="btnGuardar" runat="server"
                            Text="Guardar modificaciones"
                            OnClick="btnGuardar_Click" />
                    </td>
                    <td colspan="2">
                        <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                    </td>
                </tr>

            </table>
        </asp:Panel>

    </form>
</body>
</html>