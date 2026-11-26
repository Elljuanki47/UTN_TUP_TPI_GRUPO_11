
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="InicioMedico.aspx.cs" Inherits="Vistas.Medico.InicioMedico" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Agenda del médico</title>
</head>
<body>
    <form id="form1" runat="server">

        <div>
            <asp:Label ID="lblUsuario" runat="server" Text="Usuario: (sin sesión)" Font-Size="12pt" Font-Bold="True" />

            &nbsp;|&nbsp;

            <asp:HyperLink ID="hlInicio" runat="server" NavigateUrl="~/Medico/InicioMedico.aspx"> 
                Inicio
            </asp:HyperLink>

            &nbsp;|&nbsp;

            <asp:HyperLink ID="hlMisTurnos" runat="server" NavigateUrl="~/Medico/MisTurnos.aspx">
                Mis turnos
            </asp:HyperLink>

            &nbsp;|&nbsp;

            <asp:HyperLink ID="hlSalir" runat="server" NavigateUrl="~/Login.aspx"> 
                Cerrar sesión
            </asp:HyperLink>
        </div>

        <hr />

        <h2>Agenda del médico</h2>

        <asp:Label ID="lblBienvenida" runat="server" Font-Bold="True" Font-Size="14pt" />

        <p>
            Aca podes consultar tus turnos asignados. Desde "Mis turnos" podés registrar la asistencia y las observaciones de cada paciente.
        </p>

        <table>
            <tr>
                <td>
                    <asp:Label ID="lblBuscar" runat="server" Text="Buscar paciente:" />
                </td>

                <td>
                    <asp:TextBox ID="txtFiltrar" runat="server" Width="200px" />
                </td>

                <td>
                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" Width="80px" OnClick="btnFiltrar_Click" />
                </td>

                <td>
                    <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" Width="80px" CausesValidation="False" OnClick="btnLimpiar_Click" />
                </td>
            </tr>
        </table>

        <br />

        <asp:Label ID="lblEstado" runat="server" Text="Filtrar por asistencia: " />

        <asp:DropDownList ID="ddlEstado" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlEstado_SelectedIndexChanged"> 
            <asp:ListItem Text="Todos" Value="0" />
            <asp:ListItem Text="Pendiente" Value="Pendiente" />
            <asp:ListItem Text="Presente" Value="Presente" />
            <asp:ListItem Text="Ausente" Value="Ausente" />
        </asp:DropDownList>

        <br />
        <br />

        <asp:GridView ID="gvTurnos" runat="server" AutoGenerateColumns="False" CellPadding="10" Font-Size="12pt" AllowPaging="True" PageSize="3" OnPageIndexChanging="gvTurnos_PageIndexChanging" EmptyDataText="No hay turnos para mostrar.">

            <Columns>

                <asp:BoundField DataField="Fecha" HeaderText="FECHA" />

                <asp:BoundField DataField="Hora" HeaderText="HORA" />

                <asp:BoundField DataField="DNI" HeaderText="DNI PACIENTE" />

                <asp:BoundField DataField="Paciente" HeaderText="PACIENTE" />

                <asp:BoundField DataField="Asistencia" HeaderText="ASISTENCIA" />

            </Columns>

        </asp:GridView>

        <br />

        <asp:Label ID="lblMensaje" runat="server" />

    </form>
</body>
</html>
