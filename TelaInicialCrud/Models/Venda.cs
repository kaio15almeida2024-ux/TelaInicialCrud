using System.ComponentModel.DataAnnotations;

namespace TelaInicialCrud.Models
{
    public class Venda
    {
        [Key]
        public int IdProjeto { get; set; }

        public string NomeProjeto { get; set; }
        public string Descricao { get; set; }
        public int Valor { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFinal { get; set; }
        public int QuantPessoas { get; set; }
    }
}
