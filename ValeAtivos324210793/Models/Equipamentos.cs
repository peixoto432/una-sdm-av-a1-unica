namespace ValeAtivos324210793.Models
{
    public class Equipamentos
    {
        public int Id { get; set; }
        public required string Nome { get; set; }
        public required string Tipo { get; set; }
        public required string Localizacao { get; set; }
        public double CapacidadeProcessamento { get; set; }
        public DateTime DataUltimaManutencao { get; set; }
        public bool EmOperacao { get; set; }
    }
}
