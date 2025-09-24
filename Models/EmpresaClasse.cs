using System.ComponentModel.DataAnnotations.Schema;

namespace atividade_23_09.Models
{
    [Table("empresa")]
    public class EmpresaClasse
    {
        [Column("id")]
        public required int Id { get; set; }
        [Column("razaoSocial")]
        public required string razaoSocial { get; set; }
        [Column("nomeFantasia")]
        public required string nomeFantasia { get; set; }
        [Column("CNPJ")]
        public required string CNPJ { get; set; }
        [Column("InscriEstadual")]
        public required string InscEstadual { get; set; }
        [Column("telefone")]
        public required string Telefone { get; set; }
        [Column("email")]
        public required string Email { get; set; }
        [Column("Estado")]
        public required string Estado { get; set; }
        [Column("CEP")]
        public required string CEP { get; set; }
        [Column("dataCadastro")]
        public DateTime DataCadastro { get; set; } = DateTime.Now;
        [Column("Cidade")]
        public required string Cidade
        {
            get; set;

        }
    }
}
