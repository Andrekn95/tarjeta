using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TarjetaApi.Models
{
    [Table("tarjetas")]
    public class Tarjeta
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        [Column("titular")]
        public string Titular { get; set; } = null!;

        [Required]
        [MaxLength(20)]
        [Column("numero_tarjeta")]
        public string NumeroTarjeta { get; set; } = null!;

        [MaxLength(10)]
        [Column("fecha_expiracion")]
        public string FechaExpiracion { get; set; } = null!; // MM/AA

        [MaxLength(4)]
        [Column("cvv")]
        public string CVV { get; set; } = null!;
    }
}
