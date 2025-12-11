<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OlvidoContraseña.aspx.cs" Inherits="AppRestoSoft.Vista.OlvidoContraseña" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
</head>
<body style ="background-color:#050121">
    <form id="form1" runat="server">
        <div style="display: flex; justify-content: center; align-items: center; height: 100vh;">

            <div style="display: flex; background: #111; width: 650px; padding: 20px; border-radius: 15px; color: white;">

                <div style="flex: 1; display: flex; justify-content: center; align-items: center;">
                    <img src="https://cdn-icons-png.flaticon.com/512/3064/3064197.png"
                        style="width: 100px; height: 100px; filter: invert(1);" />
                </div>


                <div style="flex: 1; text-align: center; padding: 20px;">

                    <h2 style="color: white; margin-bottom: 20px;">Recuperar contraseña</h2>



                    <asp:TextBox
                        ID="txtCorreo"
                        runat="server"
                        Placeholder="Ingrese su correo"
                        Style="width: 90%; padding: 10px; border-radius: 10px; border: none; margin-bottom: 20px;">
                    </asp:TextBox>

                    <br />

                    <asp:Button
                        ID="btnEnviar"
                        runat="server"
                        Text="Enviar enlace"
                        OnClick="btnEnviar_Click"
                        Style="padding: 12px 20px; background: black; color: white; border: none; border-radius: 10px; cursor: pointer; width: 90%;"></asp:Button>

                </div>

            </div>

        </div>



    </form>
</body>
</html>
