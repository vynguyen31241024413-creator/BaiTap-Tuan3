using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _31241024413_NguyenPhuongVy.Data;
using _31241024413_NguyenPhuongVy.Models;
using _31241024413_NguyenPhuongVy.Extension;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace _31241024413_NguyenPhuongVy.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public MoviesController(
            ApplicationDbContext context,
            IWebHostEnvironment env,
            IConfiguration config)
        {
            _context = context;
            _env = env;
            _config = config;
        }
        private async Task<string> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(ext)) return null;

            var folder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString("N") + ext;
            using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
            await file.CopyToAsync(stream);
            return "/images/" + fileName;
        }

        // GET: Movies
       public async Task<IActionResult> Index(string searchString, int? genreId, string sortOrder)
{
    // Lấy danh sách phim và thông tin thể loại
    var movies = _context.Movies
        .Include(m => m.GenreObj)
        .AsQueryable();

    // Tìm kiếm theo tên hoặc mô tả
    if (!string.IsNullOrEmpty(searchString))
    {
        movies = movies.Where(m =>
            m.Title.Contains(searchString) ||
            m.Summary.Contains(searchString));
    }

    // Lọc theo thể loại
    if (genreId.HasValue)
    {
        movies = movies.Where(m => m.GenreID == genreId.Value);
    }

    // Sắp xếp phim
    switch (sortOrder)
    {
        case "price_asc":
            movies = movies.OrderBy(m => m.Price);
            break;

        case "price_desc":
            movies = movies.OrderByDescending(m => m.Price);
            break;

        case "newest":
            movies = movies.OrderByDescending(m => m.ReleaseDate);
            break;

        default:
            movies = movies.OrderBy(m => m.ID);
            break;
    }

    // Truyền dữ liệu cho bộ lọc trên giao diện
    ViewBag.Genres = await _context.Genres
        .OrderBy(g => g.Name)
        .ToListAsync();

    ViewBag.SearchString = searchString;
    ViewBag.GenreId = genreId;
    ViewBag.SortOrder = sortOrder;

    return View(await movies.ToListAsync());
}

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
            return View();
        }

        // POST: Movies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            Console.WriteLine("FILE: " + movie.PictureUpload?.FileName);
            if (ModelState.IsValid)
            {
                // Không upload thì dùng ảnh mặc định
                movie.PicturePath = await SaveImageAsync(movie.PictureUpload) ?? "/images/no-image.jpg";

                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // POST: Movies/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var newPath = await SaveImageAsync(movie.PictureUpload);
                    if (newPath != null)
                        movie.PicturePath = newPath;
                    else if (string.IsNullOrEmpty(movie.PicturePath))
                        movie.PicturePath = "/images/no-image.jpg";

                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult AddToCart(int id)
        {
            // Kiểm tra Id movie tồn tại hay không
            var movie = _context.Movies.Where(x => x.ID == id).FirstOrDefault();

            if (movie == null)
            {
                return RedirectToAction("Index");
            }

            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            // Kiểm tra sản phẩm đã có trong giỏ chưa
            var chiTietHoaDon = hoaDon.ChiTietHoaDons
                .Where(x => x.MaMovie == id)
                .FirstOrDefault();

            if (chiTietHoaDon == null)
            {
                chiTietHoaDon = new ChiTietHoaDon();
                chiTietHoaDon.MaMovie = id;
                chiTietHoaDon.MovieObj = movie;
                chiTietHoaDon.SoLuong = 1;

                hoaDon.ChiTietHoaDons.Add(chiTietHoaDon);
            }
            else
            {
                chiTietHoaDon.SoLuong++;
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons
                .Sum(x => x.SoLuong * x.MovieObj.Price);

            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);

            return View(hoaDon);
        }

        public IActionResult RemoveFromCart(int maMovies)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            var chiTietHoaDon = hoaDon.ChiTietHoaDons
                .Where(x => x.MaMovie == maMovies)
                .FirstOrDefault();

            if (chiTietHoaDon != null)
            {
                hoaDon.ChiTietHoaDons.Remove(chiTietHoaDon);
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons
                .Sum(x => x.SoLuong * x.MovieObj.Price);

            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);

            return View("AddToCart", hoaDon);
        }

        public ActionResult Checkout()
        {
            return View(new ShippingDetail());
        }

        
[HttpPost]
[ValidateAntiForgeryToken]
[Authorize]
public async Task<ActionResult> Checkout(ShippingDetail detail)
{
    var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

    if (hoaDon == null || hoaDon.ChiTietHoaDons == null ||
        hoaDon.ChiTietHoaDons.Count == 0)
    {
        ModelState.AddModelError("", "Giỏ hàng của bạn đang trống.");
    }

    if (ModelState.IsValid)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var order = new HoaDon
        {
            NgayLap = DateTime.Now,
            TongTien = hoaDon.TongTien,
            UserId = userId,
            ShippingDetail = detail
        };

        foreach (var ct in hoaDon.ChiTietHoaDons)
        {
            order.ChiTietHoaDons.Add(new ChiTietHoaDon
            {
                MaMovie = ct.MaMovie,
                SoLuong = ct.SoLuong
            });
        }

        _context.HoaDons.Add(order);

        await _context.SaveChangesAsync();

        Func<string, string> enc = System.Net.WebUtility.HtmlEncode;

        StringBuilder body = new StringBuilder()
            .AppendLine("<p>A new order has been submitted</p><hr />")
            .AppendLine("<p>Items:</p><ul>");

        foreach (var ct in hoaDon.ChiTietHoaDons)
        {
            var subtotal = ct.MovieObj.Price * ct.SoLuong;

            body.AppendLine(
                $"<li>{ct.SoLuong} x {enc(ct.MovieObj.Title)} (subtotal: {subtotal:N0})</li>"
            );
        }

        body.AppendLine("</ul>")
            .AppendLine($"<p>Total order value: {hoaDon.TongTien:N0}</p><hr />")
            .AppendLine(
                $"<p>Ship to:<br/>{enc(detail.Name)}<br/>{enc(detail.Address)}<br/>{enc(detail.Mobile)}</p>"
            );

        var gmail = _config["Email:Address"];
        var appPassword = _config["Email:AppPassword"];

        await EmailServiceNew.SendMailGoogleSmtp(
            gmail,
            detail.Email,
            "New order submitted!",
            body.ToString(),
            gmail,
            appPassword
        );

        HttpContext.Session.Remove("HoaDon");

        return View("CheckoutCompleted");
    }

    return View(detail);
}

[Authorize]
public async Task<IActionResult> OrderHistory()
{
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    var orders = await _context.HoaDons
        .Where(o => o.UserId == userId)
        .Include(o => o.ChiTietHoaDons)
        .OrderByDescending(o => o.NgayLap)
        .ToListAsync();

    return View(orders);
}

[Authorize]
public async Task<IActionResult> OrderDetails(int id)
{
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    var order = await _context.HoaDons
        .Include(o => o.ChiTietHoaDons)
            .ThenInclude(ct => ct.MovieObj)
        .Include(o => o.ShippingDetail)
        .FirstOrDefaultAsync(o => o.MaHoaDon == id && o.UserId == userId);

    if (order == null)
    {
        return NotFound();
    }

    return View(order);
}



        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.ID == id);
        }
    }
}
