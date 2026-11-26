<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MisTurnos.aspx.cs" Inherits="Vistas.Medico.MisTurnos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
                <div>
            <asp:Label ID="lblUsuario" runat="server" Text="Usuario: (sin sesión)"></asp:Label>
            &nbsp;|&nbsp;
            <asp:HyperLink ID="hlInicio" runat="server" NavigateUrl="~/Medico/InicioMedico.aspx">Inicio</asp:HyperLink>
            &nbsp;|&nbsp;
            <asp:HyperLink ID="hlSalir" runat="server" NavigateUrl="~/Login.aspx">Cerrar sesión</asp:HyperLink>
        </div>
        <hr />
       <div>
    <h2>Mis turnos</h2>
    <p>Seleccione el turno para indicar la asistencia del paciente.</p>

    <asp:Label ID="lblTurno" runat="server"
        AssociatedControlID="ddlTurno" Text="Turno:" />
    <asp:DropDownList ID="ddlTurno" runat="server"
        AutoPostBack="true" OnSelectedIndexChanged="ddlTurno_SelectedIndexChanged">
        <asp:ListItem Text="-- Seleccione un turno --" Value="" />
        <asp:ListItem Text="17/11/2026 - 09:00 - Juan Pérez" Value="1" />
    </asp:DropDownList>

    <asp:Panel ID="pnlAsistencia" runat="server" Visible="false">
        <h3>Asistencia del paciente</h3>

        <asp:RadioButtonList ID="rblAsistencia" runat="server"
            RepeatDirection="Horizontal" AutoPostBack="true"
            OnSelectedIndexChanged="rblAsistencia_SelectedIndexChanged">
            <asp:ListItem Text="Presente" Value="P" />
            <asp:ListItem Text="Ausente" Value="A" />
        </asp:RadioButtonList>

        <asp:Panel ID="pnlObservacion" runat="server" Visible="false">
            <asp:Label ID="lblObservacion" runat="server"
                AssociatedControlID="txtObservacion"
                Text="Observación de la consulta:" />
            <br />
            <asp:TextBox ID="txtObservacion" runat="server"
                TextMode="MultiLine" Rows="4" Columns="45" />
        </asp:Panel>
        <br />
        <br />
        
        <asp:Button ID="btnGuardar" runat="server" Text="Guardar asistencia" OnClick="btnGuardar_Click" />
    </asp:Panel>

    <br />

    <asp:Label ID="lblMensaje" runat="server"></asp:Label>

    <p><small>Turno de ejemplo para la primera entrega. Los cambios no se guardan.</small></p>
</div>
    </form>
</body>
</html>
