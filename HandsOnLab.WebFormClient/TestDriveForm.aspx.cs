using HandsOnLab.WebFormClient.Models;
using HandsOnLab.WebFormClient.Servives;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace HandsOnLab.WebFormClient
{
    public partial class TestDriveForm : System.Web.UI.Page
    {
        // Simpan seluruh data mobil ke Session biar gampang saat postback
        private List<Car> AllCars
        {
            get => (List<Car>)(Session["AllCars"] ?? new List<Car>());
            set => Session["AllCars"] = value;
        }

        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                await BindModels();     // isi ddlModel (distinct Model+Year)
                InitColorsDropdown();   // kosong dulu
                InitDealersDropdown();  // kosong dulu

                // Default datetime-local: sekarang + 2 jam, dibulatkan 30 menit
                var start = DateTime.Now.AddHours(2);
                start = new DateTime(start.Year, start.Month, start.Day, start.Hour, (start.Minute / 30) * 30, 0);
                txtDate.Text = start.ToString("yyyy-MM-ddTHH:mm");
                txtDate.Attributes["min"] = DateTime.Now.ToString("yyyy-MM-ddTHH:mm");
            }
        }

        #region Init helpers
        private void InitColorsDropdown()
        {
            ddlColor.Items.Clear();
            ddlColor.Items.Add(new ListItem("-- pilih warna --", ""));
        }

        private void InitDealersDropdown()
        {
            ddlDealerCar.Items.Clear();
            ddlDealerCar.Items.Add(new ListItem("-- pilih dealer --", ""));
            litDealerHint.Text = "<span class='muted'>Dealer akan muncul setelah memilih model & warna.</span>";
        }
        #endregion

        #region Bind Models & Colors
        private async Task BindModels()
        {
            lblStatus.Text = string.Empty;
            try
            {
                var carsSvc = new CarsServices();
                var cars = await carsSvc.GetCars();
                AllCars = cars ?? new List<Car>();

                // Distinct berdasarkan (Model, Year)
                var modelGroups = AllCars
                    .GroupBy(c => new { c.Model, c.Year })
                    .OrderBy(g => g.Key.Model)
                    .ThenBy(g => g.Key.Year);

                ddlModel.Items.Clear();
                ddlModel.Items.Add(new ListItem("-- pilih model --", ""));
                foreach (var g in modelGroups)
                {
                    string text = $"{g.Key.Model} ({g.Key.Year})";
                    string value = $"{g.Key.Model}|{g.Key.Year}";
                    ddlModel.Items.Add(new ListItem(text, value));
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Gagal memuat model mobil: " + ex.Message;
            }
        }

        protected void ddlModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblStatus.Text = string.Empty;

            // Reset warna & dealer
            InitColorsDropdown();
            InitDealersDropdown();

            if (string.IsNullOrWhiteSpace(ddlModel.SelectedValue)) return;

            // Ambil Model & Year dari value
            var parts = ddlModel.SelectedValue.Split('|');
            if (parts.Length != 2) return;

            string model = parts[0];
            int year = int.TryParse(parts[1], out int y) ? y : 0;
            if (year == 0) return;

            // Ambil warna-warna unik untuk model+year tsb
            var colors = AllCars
                .Where(c => c.Model == model && c.Year == year)
                .Select(c => c.Color)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(s => s)
                .ToList();

            foreach (var color in colors)
                ddlColor.Items.Add(new ListItem(color, color));
        }
        #endregion

        #region Bind Dealers when color chosen
        protected async void ddlColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            await BindDealersForSelectedCar();
        }

        private bool TryResolveSelectedCarId(out int carId)
        {
            carId = 0;
            if (string.IsNullOrWhiteSpace(ddlModel.SelectedValue) ||
                string.IsNullOrWhiteSpace(ddlColor.SelectedValue))
                return false;

            var parts = ddlModel.SelectedValue.Split('|');
            if (parts.Length != 2) return false;

            string model = parts[0];
            int year = int.TryParse(parts[1], out int y) ? y : 0;
            string color = ddlColor.SelectedValue;

            var car = AllCars.FirstOrDefault(c =>
                c.Model == model && c.Year == year &&
                string.Equals(c.Color, color, StringComparison.OrdinalIgnoreCase));

            if (car == null) return false;
            carId = car.CarId;
            return true;
        }

        private async Task BindDealersForSelectedCar()
        {
            lblStatus.Text = string.Empty;
            InitDealersDropdown();

            if (!TryResolveSelectedCarId(out int carId) || carId <= 0)
            {
                litDealerHint.Text = "<span class='muted'>Pilih model & warna terlebih dahulu.</span>";
                return;
            }

            try
            {
                var dealerCarsSvc = new DealerCarsServices();
                var items = await dealerCarsSvc.GetDealerCarsByCar(carId);

                var dealersSvc = new DealersServices();

                foreach (var dc in items)
                {
                    string dealerName = $"Dealer #{dc.DealerId}";
                    try
                    {
                        var d = await dealersSvc.GetDealer(dc.DealerId);
                        if (d != null && !string.IsNullOrWhiteSpace(d.DealerName))
                            dealerName = d.DealerName;
                    }
                    catch { /* ignore */ }

                    ddlDealerCar.Items.Add(new ListItem($"{dealerName} • Status: {dc.Status}", dc.DealerCarId.ToString()));
                }

                if (ddlDealerCar.Items.Count == 1)
                    litDealerHint.Text = "<span class='muted'>Belum ada dealer untuk varian ini.</span>";
                else
                    litDealerHint.Text = string.Empty;
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Gagal memuat dealer: " + ex.Message;
            }
        }
        #endregion

        protected async void btnSubmit_Click(object sender, EventArgs e)
        {
            lblStatus.Text = string.Empty;

            // Validasi minimal
            if (string.IsNullOrWhiteSpace(ddlModel.SelectedValue))
            { lblStatus.Text = "Silakan pilih model."; return; }

            if (string.IsNullOrWhiteSpace(ddlColor.SelectedValue))
            { lblStatus.Text = "Silakan pilih warna."; return; }

            if (string.IsNullOrWhiteSpace(ddlDealerCar.SelectedValue))
            { lblStatus.Text = "Silakan pilih dealer."; return; }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            { lblStatus.Text = "Nama lengkap wajib diisi."; return; }

            if (!DateTime.TryParseExact(
                    txtDate.Text.Trim(),
                    "yyyy-MM-ddTHH:mm",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime schedule))
            { lblStatus.Text = "Tanggal & jam tidak valid."; return; }

            if (!TryResolveSelectedCarId(out int carId) || carId <= 0)
            { lblStatus.Text = "Varian mobil tidak valid. Coba pilih ulang model & warna."; return; }

            try
            {
                // 1) Insert Guest
                var guestsSvc = new GuestsServices();
                var guest = await guestsSvc.InsertGuest(new GuestInsert
                {
                    FullName = txtFullName.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Notes = txtNotes.Text.Trim()
                });

                // 2) Create Test Drive (SalesPersonId null — sesuai opsi A)
                var testSvc = new TestDrivesServices();
                var testDrive = await testSvc.CreateTestDrive(new TestDriveInsert
                {
                    DealerCarId = int.Parse(ddlDealerCar.SelectedValue),
                    GuestId = guest.GuestId,
                    SalesPersonId = null,
                    ScheduledAt = schedule,
                    Feedback = txtNotes.Text.Trim()
                });

                // 3) Redirect sukses
                string bookingCode = $"TD-{testDrive.TestDriveId:D5}";
                Response.Redirect($"Success.aspx?code={bookingCode}", endResponse: false);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Gagal submit: " + ex.Message;
            }
        }
    }
}
