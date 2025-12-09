<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CambiarContraseña.aspx.cs" Inherits="AppRestoSoft.Vista.CambiarContraseña" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
   <div style="display: flex; justify-content: center; align-items: center; height: 100vh;">

    <div style="display: flex; background: #111; width: 650px; padding: 20px; border-radius: 15px; color: white;">

  
        <div style="flex: 1; display: flex; justify-content: center; align-items: center;">
            <img src="https://cdn-icons-png.flaticon.com/512/3064/3064197.png" 
                 style="width: 100px; height: 100px; filter: invert(1);" />
        </div>

       
        <div style="flex: 1; text-align: center; padding: 20px;">

            <h2 style="color: white; margin-bottom: 20px;">Cambiar contraseña</h2>

            <asp:Label 
                ID="lblMensaje" 
                runat="server" 
                Text="" 
                Style="display:block; margin: 15px auto; padding: 10px; background:white;
                       color:black; border-radius:20px; width:85%; font-size:14px;">
            </asp:Label>

            <asp:Panel ID="panelCambio" runat="server" Visible="false">

                <asp:TextBox 
                    ID="txtNueva1" 
                    runat="server" 
                    TextMode="Password" 
                    Placeholder="Nueva contraseña"
                    Style="width: 90%; padding: 10px; border-radius: 10px; border: none; margin-bottom: 20px;">
                </asp:TextBox>

                <br />

                <asp:TextBox 
                    ID="txtConfirmacion" 
                    runat="server" 
                    TextMode="Password" 
                    Placeholder="Repetir contraseña"
                    Style="width: 90%; padding: 10px; border-radius: 10px; border: none; margin-bottom: 20px;">
                </asp:TextBox>

                <br />

                <asp:Button 
                    ID="btnCambiar" 
                    runat="server" 
                    Text="Cambiar contraseña" 
                    OnClick="btnCambiar_Click"
                    Style="padding: 12px 20px; background:black; color:white; border:none; 
                           border-radius:10px; cursor:pointer; width: 90%;">
                </asp:Button>

            </asp:Panel>
        </div>
    </div>

</div>
    </form>
</body>
</html>
