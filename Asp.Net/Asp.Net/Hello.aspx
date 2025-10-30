<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Hello.aspx.cs" Inherits="Asp.Net.Hello" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <script>
        function fun1() {
            var a = document.getAnimations("t1").Value;
            var b = document.getAnimations("t2").Value;
            var c = parseInt(a) + parseInt(b);
            alert(c);
        }
       
    </script>
    <form id="form1" runat="server">
        <div>
            <input id ="t1"   type="text"  /></div>
    <p>
        <input   id ="t2" type="text"  /></p>
    <p>
        <input id="Button2" type="button" value="button" onclick="fun1()" /></p>
        <p>
            <asp:TextBox ID="TextBox1" runat="server" OnTextChanged="TextBox1_TextChanged"></asp:TextBox>
        </p>
        <p>
            <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
        </p>
        <p>
            <asp:Button ID="Button3" runat="server" OnClick="Button3_Click" Text="Button" />
        </p>
        <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
    </form>
    </body>
</html>
