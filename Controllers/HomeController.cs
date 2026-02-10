using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RafflePortal.DataServices.EntityFrameworkCore.Context;
using RafflePortal.DataServices.EntityFrameworkCore.Entities;
using RafflePortal.DataServices.EntityFrameworkCore.Repositories;
using RafflePortal.Models;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace RafflePortal.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly RaffleEntryRepository _raffleEntryRepository;
        private readonly RafflePortaldbContext _context;
        private readonly IConfiguration _configuration;


        public HomeController(ILogger<HomeController> logger,
            RaffleEntryRepository raffleEntryRepository,
            RafflePortaldbContext context, IConfiguration configuration)
        {
            _logger = logger;
            _raffleEntryRepository = raffleEntryRepository;
            _context = context;
            _configuration = configuration;

        }
        public static void WriteLog(string message)
        {
            try
            {
                // Root klasörü (wwwroot/logs)
                string rootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "logs");

                // Günün tarihi (klasör ve dosya adı)
                string today = DateTime.Now.ToString("ddMMyyyy");
                string folderPath = Path.Combine(rootPath, today);
                string filePath = Path.Combine(folderPath, $"{today}.txt");

                // Klasör yoksa oluştur
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                // Log mesajını formatlı yaz
                string logMessage = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] || {message}";

                // Dosyaya ekle
                System.IO.File.AppendAllText(filePath, logMessage + Environment.NewLine);
            }
            catch (Exception ex)
            {
                // Eğer log yazarken hata olursa bile uygulama patlamasın
                Console.WriteLine("Log yazma hatası: " + ex.Message);
            }
        }

        public IActionResult Index()
        {
            var NumberofUsers = _raffleEntryRepository.GetAll().Count();
            ViewBag.NumberofUsers = NumberofUsers;
            WriteLog("Giriş Yapıldı.");
            return View();
        }
        [HttpPost]
        public IActionResult Index(RaffleEntry model)
        {
            //if (!ModelState.IsValid)
            //    return View(model);
            var allUsers = _raffleEntryRepository.GetAll();

            // normalize et
            //string inputName = model.FullName?.Trim().ToLower() ?? "";
            string inputPhone = NormalizePhone(model.Telephone);
            string email = model.Email?.Trim().ToLower() ?? "";

            bool alreadyExists = allUsers.Any(u =>
                NormalizePhone(u.Telephone) == inputPhone ||
                (u.Email?.Trim().ToLower() ?? "") == email
            );


            if (alreadyExists)
            {
                ViewBag.ErrorMessage = "Çekilişe daha önce katılmıştınız!";
                return View("Index");
            }



            // Repository’den eklenen entityyi al, Id ve RaffleNumber eşitlenmiş olacak
            var addedEntry = _raffleEntryRepository.AddAndReturnWithRaffleNumber(model);
            WriteLog($"Kayıt Yaptı. Email: {email} - Telefon: {inputPhone}");
            // Sonuç sayfasına yönlendir
            return RedirectToAction("Result", new { raffleNumber = addedEntry.RaffleNumber });
        }
        private string NormalizePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return "";

            // sadece rakamları al
            var digits = new string(phone.Where(char.IsDigit).ToArray());

            // Eğer 90 ile başlıyorsa (ülke kodu), onu sil
            if (digits.StartsWith("90"))
                digits = digits.Substring(2);

            // Baştaki 0'ları temizle
            digits = digits.TrimStart('0');

            return digits;
        }


        [Route("kayit-basarili")]
        [HttpGet]
        public IActionResult Result(long raffleNumber)
        {
            ViewBag.RaffleNumber = raffleNumber;
            WriteLog($"kayit-basarili - Çekiliş No: {raffleNumber}");
            return View();
        }
        [Route("kvkk")]
        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Kvkk()
        {
            return View();
        }

        public class ParticipantDto
        {
            public long Id { get; set; }
            public string FullName { get; set; }
        }
        [Route("drawresult")]
        public IActionResult DrawResult()
        {
            var participants = _raffleEntryRepository
                .GetAll()
                .Select(x => new ParticipantDto
                {
                    Id = x.RaffleNumber,
                    FullName = x.FullName
                })
                .ToList();
            ViewBag.participantsCount = participants.Count();
            WriteLog($"DrawResult sayfası. Çekiliş başlattı.");
            return View(participants);
        }

        [Route("login")]
        public IActionResult DrawResultEntry()
        {
            WriteLog("Login sayfası.");

            return View();
        }
        [HttpPost("login")]
        public IActionResult DrawResultEntry(string password)
        {
            if (password != null)
            {
                var adminPassword = _configuration["AdminSettings:Password"];
                if (password == adminPassword)
                {
                    WriteLog($"Giriş yaptı. Password: {password}");

                    return RedirectToAction("DrawResult", "Home");
                }
                WriteLog($"Password Hatalı: {password}");

                ViewBag.ErrorMessage = "Parola hatalı!";
                return View("DrawResultEntry");
            }
            WriteLog($"Password girmedi: {password}");
            ViewBag.ErrorMessage = "Parola giriniz!";
            return View("DrawResultEntry");
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


    }
}
