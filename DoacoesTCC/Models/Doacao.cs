namespace DoacoesTCC.Models
{
    public class Doacao
    {
        public int Id { get; set; }
        public string? Produto { get; set; }
        public string Doador { get; set; }
        public DateTime Data { get; set; }
        public string Frequencia { get; set; }
    }
}
