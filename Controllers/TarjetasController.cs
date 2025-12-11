using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TarjetaApi.Data;
using TarjetaModel = TarjetaApi.Models.Tarjeta;
using System.Data.Common;

namespace TarjetaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TarjetasController : ControllerBase
    {
        private readonly AppDbContext _db;

        public TarjetasController(AppDbContext db)
        {
            _db = db;
        }

        // GET: api/tarjetas
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _db.Tarjetas.AsNoTracking().ToListAsync();
            return Ok(list);
        }

        // GET: api/tarjetas/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var t = await _db.Tarjetas.FindAsync(id);
            if (t == null) return NotFound();
            return Ok(t);
        }

        // POST: api/tarjetas
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TarjetaModel tarjeta)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            await _db.Tarjetas.AddAsync(tarjeta);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = tarjeta.Id }, tarjeta);
        }

        // PUT: api/tarjetas/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] TarjetaModel updated)
        {
            if (id != updated.Id) return BadRequest("Id mismatch");
            var t = await _db.Tarjetas.FindAsync(id);
            if (t == null) return NotFound();

            t.Titular = updated.Titular;
            t.NumeroTarjeta = updated.NumeroTarjeta;
            t.FechaExpiracion = updated.FechaExpiracion;
            t.CVV = updated.CVV;

            _db.Tarjetas.Update(t);
            await _db.SaveChangesAsync();

            return Ok(t);
        }

        // DELETE: api/tarjetas/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var t = await _db.Tarjetas.FindAsync(id);
            if (t == null) return NotFound();

            _db.Tarjetas.Remove(t);
            await _db.SaveChangesAsync();

            return NoContent();
        }

        // TEMP: GET: api/tarjetas/schema
        // Returns column names and data types for the 'tarjetas' table to help diagnose DB casing issues.
        [HttpGet("schema")]
        public async Task<IActionResult> Schema()
        {
            var conn = _db.Database.GetDbConnection();
            try
            {
                await conn.OpenAsync();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"SELECT column_name, data_type, is_nullable
                                     FROM information_schema.columns
                                     WHERE table_name = 'tarjetas'
                                     ORDER BY ordinal_position;";

                var result = new List<object>();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var col = reader.IsDBNull(0) ? null : reader.GetString(0);
                    var type = reader.IsDBNull(1) ? null : reader.GetString(1);
                    var nullable = reader.IsDBNull(2) ? null : reader.GetString(2);
                    result.Add(new { column = col, dataType = type, isNullable = nullable });
                }

                return Ok(result);
            }
            finally
            {
                try { conn.Close(); } catch { }
            }
        }
    }
}
