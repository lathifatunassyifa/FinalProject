<%@ Page Language="C#" Async="true" AutoEventWireup="true"
    CodeBehind="TestDriveForm.aspx.cs"
    Inherits="HandsOnLab.WebFormClient.TestDriveForm" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Ajukan Test Drive</title>
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <style>
        body { font-family: Segoe UI, Arial, sans-serif; background:#f7f7fb; margin:0; padding:24px; }
        .card { background:#fff; border:1px solid #eee; border-radius:10px; padding:20px; max-width:920px; margin:0 auto; box-shadow:0 1px 6px rgba(0,0,0,.06); }
        h2 { margin:6px 0 18px 0; }
        label { display:block; margin:10px 0 6px; font-weight:600; }
        input, select, textarea { width:100%; padding:10px; border:1px solid #ddd; border-radius:6px; box-sizing:border-box; }
        .row { display:grid; grid-template-columns: 1fr 1fr; gap:16px; }
        .row-3 { display:grid; grid-template-columns: 1fr 1fr 1fr; gap:16px; }
        .row > div, .row-3 > div { width:100%; }
        .actions { margin-top:18px; display:flex; gap:10px; align-items:center; }
        .btn { padding:10px 16px; border:none; border-radius:6px; background:maroon; color:#fff; cursor:pointer; }
        .btn:hover { background:#8f1b1b; }
        .muted { color:#666; font-size:12px; display:block; margin-top:4px; }
        .error { color:#b00020; margin-top:8px; display:block; }
        @media (max-width: 900px) { .row, .row-3 { grid-template-columns: 1fr; } }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="card">
            <h2>Form Pengajuan Test Drive</h2>

            <!-- Model, Warna, Dealer -->
            <div class="row-3">
                <div>
                    <label for="ddlModel">Pilih Model</label>
                    <asp:DropDownList ID="ddlModel" runat="server"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlModel_SelectedIndexChanged" />
                    <span class="muted">Pilih model (tanpa warna).</span>
                </div>
                <div>
                    <label for="ddlColor">Pilih Warna</label>
                    <asp:DropDownList ID="ddlColor" runat="server"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlColor_SelectedIndexChanged" />
                    <span class="muted">Warna muncul setelah memilih model.</span>
                </div>
                <div>
                    <label for="ddlDealerCar">Pilih Dealer</label>
                    <!-- value = DealerCarId -->
                    <asp:DropDownList ID="ddlDealerCar" runat="server" />
                    <asp:Literal ID="litDealerHint" runat="server" />
                </div>
            </div>

            <!-- Data Guest - baris 1 -->
            <div class="row" style="margin-top:12px;">
                <div>
                    <label for="txtFullName">Nama Lengkap</label>
                    <asp:TextBox ID="txtFullName" runat="server" />
                </div>
                <div>
                    <label for="txtPhone">No. HP</label>
                    <asp:TextBox ID="txtPhone" runat="server" />
                </div>
            </div>

            <!-- Data Guest - baris 2 -->
            <div class="row" style="margin-top:12px;">
                <div>
                    <label for="txtEmail">Email</label>
                    <asp:TextBox ID="txtEmail" runat="server" />
                </div>
                <div>
                    <label for="txtDate">Tanggal & Jam Test Drive</label>
                    <asp:TextBox ID="txtDate" runat="server" TextMode="DateTimeLocal" />
                    <span class="muted">Durasi slot ±60 menit. Pilih tanggal & jam yang masih kosong.</span>
                </div>
            </div>

            <div style="margin-top:12px;">
                <label for="txtNotes">Catatan</label>
                <asp:TextBox ID="txtNotes" runat="server" TextMode="MultiLine" Rows="3" />
            </div>

            <!-- Actions -->
            <div class="actions">
                <asp:Button ID="btnSubmit" runat="server" CssClass="btn"
                    Text="Kirim Pengajuan" OnClick="btnSubmit_Click" />
                <asp:Label ID="lblStatus" runat="server" CssClass="error" />
            </div>
        </div>
    </form>
</body>
</html>
