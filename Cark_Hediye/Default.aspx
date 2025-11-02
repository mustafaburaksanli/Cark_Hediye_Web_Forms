<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
     <link href="form.css" rel="stylesheet" />
    <style type="text/css">
       
        .auto-style1 {
            height: 305px;
            width: 243px;
            margin-top: 231px;
            margin-left: 273px;
            margin-right: 0px;
        }
        .auto-style2 {
            height: 21px;
            width: 91px;
            margin-left: 145px;
            margin-top: 51px;
        }
        .auto-style3 {
            width: 95px;
            height: 26px;
            margin-top: 46px;
        }
        .auto-style4 {
            height: 602px;
            margin-top: 0px;
        }
        .auto-style5 {
            width: 307px;
            height: 307px;
            margin-left: 255px;
            margin-top: -100px;
        }
        .auto-style6 {
            width: 240px;
            height: 38px;
            margin-left: 13px;
            margin-top: 71px;
        }
        .auto-style7 {
            height: 41px;
            margin-top: 29px;
        }
        .auto-style8 {
            margin-top: 2px;
        }
        .auto-style9 {
            height: 39px;
            margin-top: 157px;
        }
        .auto-style10 {
            margin-left: 131px;
        }
        .auto-style11 {
            height: 22px;
            margin-top: 43px;
        }
        .auto-style12 {
            height: 27px;
            margin-top: 38px;
        }
        .auto-style13 {
            margin-top: 0px;
        }
    </style>
</head>
<body style="height: 37px; margin-bottom: 107px;">
    <form id="form1" runat="server" class="auto-style4">
    
        <div class="auto-style1">
            <div class="auto-style2">
                <asp:Label ID="Label1" runat="server" Text="Ad "></asp:Label>
                <div class="auto-style3">
                    <asp:Label ID="Label2" runat="server" Text="Soyad"></asp:Label>
                    <div class="auto-style11">
                        <asp:Label ID="Label3" runat="server" Text="Telefon "></asp:Label>
                    </div>
                </div>
            </div>
            <div class="auto-style5">
                <div class="auto-style6">
                    <asp:TextBox ID="txtAD" runat="server" CssClass="auto-style8" Height="27px" Width="226px"></asp:TextBox>
                    <div class="auto-style7">
                        <asp:TextBox ID="txtSoyad" runat="server" Height="27px" Width="226px"></asp:TextBox>
                        <div class="auto-style12">
                            <asp:TextBox ID="txtTelefon" runat="server" CssClass="auto-style13" Height="27px" Width="226px"></asp:TextBox>
                        </div>
                    </div>
                </div>
                <div class="auto-style9">
                    <asp:Button ID="btnGonder" runat="server" CssClass="auto-style10" Height="33px" Text="Gönder" Width="80px" OnClick="btnGonder_Click" />
                </div>
            </div>
        </div>
     
    </form>
</body>
</html>
