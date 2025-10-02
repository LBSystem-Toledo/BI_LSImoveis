using System.Globalization;

namespace BI_LSImoveis.Models
{
    public class Dado
    {
        public string Nome { get; set; }       // Nome do item (ex: "RECEITA")
        public decimal? Valor { get; set; }    // Valor (pode ser null se não tiver)
        public List<Dado> Filhos { get; set; } = new List<Dado>(); // Subitens

        public Dado(string nome, decimal? valor = null)
        {
            Nome = nome;
            Valor = valor;
        }
    }

}
