namespace SalaoApi.Models
{
    public class Agendamento
    {
        public int Id { get; set; }
        public string ClienteNome { get; set; }
        public string Servico { get; set; }
        public DateTime DataHora { get; set; }
        public bool Pago { get; set; }
        public decimal Valor { get; set; }
    }
}
