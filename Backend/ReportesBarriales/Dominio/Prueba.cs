using System.ComponentModel.DataAnnotations;

namespace ReportesBarriales.Dominio
{
    public class Prueba
    {
        [Key]
        public int Id { get; set; }
        public string Nombre { get; set; }
    }
}
