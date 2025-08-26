<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="HandsOnLab.WebFormClient.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>AutoCar Test Drive</title>
    <style>
        body { font-family: Arial, sans-serif; background:#f4f4f9; text-align:center; margin:0; padding:60px; }
        h1 { font-weight:700; }
        .btn { background:maroon; color:#fff; padding:14px 28px; border:none; border-radius:8px; font-size:18px; cursor:pointer; }
        .btn:hover { background:#8f1b1b; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h1>Selamat Datang di AutoCar</h1>
        <p>Silakan ajukan Test Drive Anda sekarang.</p>
        <asp:Button ID="btnStart" runat="server" Text="Mulai Booking Test Drive" CssClass="btn" OnClick="btnStart_Click" />
    </form>
</body>
</html>
