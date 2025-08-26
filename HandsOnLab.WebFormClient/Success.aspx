<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Success.aspx.cs" Inherits="HandsOnLab.WebFormClient.Success" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Booking Berhasil</title>
    <style>
        body { font-family: Arial, sans-serif; background:#f4f4f9; text-align:center; margin:0; padding:60px; }
        .box { display:inline-block; background:#d4edda; color:#155724; padding:28px 40px; border:1px solid #c3e6cb; border-radius:8px; }
        .btn { margin-top:16px; display:inline-block; background:maroon; color:#fff; padding:10px 18px; border-radius:6px; text-decoration:none; }
        .btn:hover { background:#8f1b1b; }
    </style>
</head>
<body>
<form id="form1" runat="server">
    <div class="box">
        <h1>✅ Booking Test Drive Berhasil!</h1>
        <p><asp:Label ID="lblBookingCode" runat="server" /></p>
        <a class="btn" href="Default.aspx">Kembali ke Home</a>
    </div>
</form>
</body>
</html>
