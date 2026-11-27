using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using _bk12.Data;
using _bk12.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Identity.Client;

namespace _bk12.Controllers
{
    public class TicketController : Controller
    {
        private readonly Connection _db;

        public TicketController(Connection db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Match_Ticket(int id)
        {
            if (id <= 0)
            {
                return RedirectToAction("Index", "Home");
            }

            SqlParameter[] parameters = {
                new SqlParameter("@Match_ID", id)
            };

            var dt = (DataTable)await _db.ExecuteDB("GET_MATCH_TICKET_DETAILS", parameters, returnTable: true);

            if (dt == null || dt.Rows.Count == 0)
            {
                TempData["Error"] = "Match not found or no longer available.";
                return RedirectToAction("Index", "Home");
            }

            DataRow row = dt.Rows[0];

            var viewModel = new MatchTicketViewModel
            {
                Match_ID = row["Match_ID"] != DBNull.Value ? Convert.ToInt32(row["Match_ID"]) : id,
                Schedule = row["Schedule"] != DBNull.Value ? Convert.ToDateTime(row["Schedule"]) : DateTime.Now,

                Home_Club_Name = row["Home_Club_Name"] != DBNull.Value ? row["Home_Club_Name"].ToString()! : "Home Club",
                Home_Club_Logo = row["Home_Club_Logo"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["Home_Club_Logo"].ToString())
                    ? row["Home_Club_Logo"].ToString()!
                    : "/image/placeholder",

                Away_Club_Name = row["Away_Club_Name"] != DBNull.Value ? row["Away_Club_Name"].ToString()! : "Away Club",
                Away_Club_Logo = row["Away_Club_Logo"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["Away_Club_Logo"].ToString())
                    ? row["Away_Club_Logo"].ToString()!
                    : "/image/placeholder",

                Stadium_Name = row["Stadium_Name"] != DBNull.Value ? row["Stadium_Name"].ToString()! : "Stadium",
                Stadium_IMG = row["Stadium_IMG"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["Stadium_IMG"].ToString())
                    ? row["Stadium_IMG"].ToString()!
                    : "/image/placeholder",
                Stadium_Location = row["Stadium_Location"] != DBNull.Value ? row["Stadium_Location"].ToString()! : "Phnom Penh, Cambodia",
                Map_Url = row["Map_Url"] != DBNull.Value ? row["Map_Url"].ToString()! : string.Empty
            };

            return View(viewModel);
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ConfirmBooking(int Match_ID, int ZoneA_Qty, int ZoneB_Qty)
        {
            int totalTickets = ZoneA_Qty + ZoneB_Qty;

            if (totalTickets <= 0)
            {
                return Json(new { success = false, message = "Please select at least 1 ticket to continue." });
            }

            if (totalTickets > 20)
            {
                return Json(new { success = false, message = "You can only book a maximum of 20 tickets per transaction." });
            }

            bool isGroup = totalTickets > 1;
            Guid groupUid = isGroup ? Guid.NewGuid() : Guid.Empty;
            var generatedTickets = new List<object>();

            for (int i = 0; i < ZoneA_Qty; i++)
            {
                generatedTickets.Add(await CreateAndEncodeTicket(Match_ID, "A", groupUid));
            }

            for (int j = 0; j < ZoneB_Qty; j++)
            {
                generatedTickets.Add(await CreateAndEncodeTicket(Match_ID, "B", groupUid));
            }

            string? groupQrImage = null;
            if (isGroup)
            {
                byte[] groupQrBytes = Global.GenerateQr(groupUid);
                groupQrImage = $"data:image/png;base64,{Convert.ToBase64String(groupQrBytes)}";
            }

            return Json(new
            {
                success = true,
                isGroup = isGroup,
                groupUid = isGroup ? groupUid.ToString() : null,
                groupQrImage = groupQrImage,
                zoneA = ZoneA_Qty,
                zoneB = ZoneB_Qty,
                totalTickets = totalTickets,
                tickets = generatedTickets
            });
        }
        [Authorize]
        private async Task<object> CreateAndEncodeTicket(int matchId, string zoneName, Guid groupUid)
        {
            SqlParameter[] parameters = _db.CreateParams(

                ("@Group_UID", groupUid),
                ("@Match_ID", matchId),
                ("@Zone", zoneName)
            );

            var dt = (DataTable)await _db.ExecuteDB("CREATE_TICKET", parameters, returnTable: true);

            Guid ticketUid = (dt != null && dt.Rows.Count > 0 && dt.Rows[0]["Ticket_UID"] != DBNull.Value)
                ? Guid.Parse(dt.Rows[0]["Ticket_UID"].ToString()!)
                : Guid.NewGuid();

            byte[] qrBytes = Global.GenerateQr(ticketUid);
            string base64Qr = Convert.ToBase64String(qrBytes);

            return new
            {
                zone = zoneName,
                uid = ticketUid.ToString(),
                qrImage = $"data:image/png;base64,{base64Qr}"
            };
        }

        [HttpGet]
        public IActionResult Ticket_Scan()
        {
            return View();
        }

        [Authorize(Roles = "Admin, Staff")]
        [HttpPost]
        public async Task<IActionResult> VerifyScannedCode(Guid scanneduid)
        {
            if (scanneduid == Guid.Empty)
            {
                return Json(new { success = false, message = "Invalid QR Code format." });
            }
            SqlParameter[] param = _db.CreateParams(
                ("@Ticket_UID", scanneduid)
                );
            var dt = (DataTable)await _db.ExecuteDB("VERIFY_TICKET_CODE", param, returnTable: true);

            if (dt == null || dt.Rows.Count == 0)
            {
                return Json(new { success = false, message = "Ticket not found." });
            }

            string resultText = dt.Rows[0]["Result"]?.ToString() ?? "Ticket Not Found";
            int ticketCount = dt.Columns.Contains("TicketCount") && dt.Rows[0]["TicketCount"] != DBNull.Value? Convert.ToInt32(dt.Rows[0]["TicketCount"]): 1;

            bool isSuccess = resultText.Equals("Ticket valid", StringComparison.OrdinalIgnoreCase);
            string displayMessage = isSuccess && ticketCount > 1? $"{resultText} ({ticketCount} Group Tickets Admitted)": resultText;

            return Json(new { success = isSuccess, message = displayMessage });
        }

        [Authorize(Roles = "Admin, Staff")]
        [HttpPost]
        public async Task<IActionResult> CommitScannedCode(Guid scanneduid)
        {
            if (scanneduid == Guid.Empty)
                return Json(new { success = false, message = "Invalid QR Code format." });

            SqlParameter[] param = _db.CreateParams(
                ("@Ticket_UID", scanneduid)
            );

            var dt = (DataTable)await _db.ExecuteDB(
                "COMMIT_TICKET_CODE", param, returnTable: true
            );

            if (dt == null || dt.Rows.Count == 0)
                return Json(new { success = false, message = "Ticket admission failed." });

            string result = dt.Rows[0]["Result"]?.ToString() ?? "Ticket admission failed.";

            bool success = result.Equals(
                "Ticket successfully used", StringComparison.OrdinalIgnoreCase
            );

            return Json(new { success, message = result });
        }
    }
}