using Microsoft.AspNetCore.Mvc;

namespace TP_MODUL10_103022400055.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilmController : ControllerBase
    {
        // Data static sesuai spesifikasi tugas
        private static List<Film> _filmList = new List<Film>
        {
            new Film { Judul = "Inception", Sutradara = "Christopher Nolan", Tahun = "2010", Genre = "Sci-Fi", Rating = "9.0" },
            new Film { Judul = "Interstellar", Sutradara = "Christopher Nolan", Tahun = "2014", Genre = "Sci-Fi", Rating = "8.7" },
            new Film { Judul = "Parasite", Sutradara = "Bong Joon-ho", Tahun = "2019", Genre = "Thriller", Rating = "8.6" }
        };

        // 4.a GET /api/Film - Mengembalikan list semua objek Film
        [HttpGet]
        public ActionResult<IEnumerable<Film>> GetAll()
        {
            return Ok(_filmList);
        }

        // 4.b GET /api/Film/{index} - Mengembalikan objek Film berdasarkan index
        [HttpGet("{index}")]
        public ActionResult<Film> GetByIndex(int index)
        {
            // Validasi index supaya tidak out of bounds
            if (index < 0 || index >= _filmList.Count) return NotFound();

            return Ok(_filmList[index]);
        }

        // 4.c POST /api/Film - Menambahkan objek Film baru
        [HttpPost]
        public ActionResult Post([FromBody] Film baru)
        {
            _filmList.Add(baru);
            return Ok(_filmList); // Mengembalikan list terbaru setelah ditambah
        }

        // 4.d DELETE /api/Film/{index} - Menghapus objek Film berdasarkan index
        [HttpDelete("{index}")]
        public ActionResult Delete(int index)
        {
            if (index < 0 || index >= _filmList.Count) return NotFound();

            _filmList.RemoveAt(index);
            return Ok(new { message = "Film berhasil dihapus" });
        }
    }
}