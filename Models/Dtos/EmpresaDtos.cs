namespace atividade_23_09.Models.Dtos;
using System.ComponentModel.DataAnnotations;

public class EmpresaDtos
{   
    [Required(ErrorMessage = "É obrigatório o campo")]
    public required string razaoSocial { get; set; }
    [Required(ErrorMessage = "É obrigatório o campo")]
    public required string nomeFantasia { get; set; }
    [Required(ErrorMessage = "É obrigatório o campo")]
    public required string CNPJ { get; set; }
    public required string InscEstadual { get; set; }
    [Required(ErrorMessage = "É obrigatório o campo")]
    public required string Telefone { get; set; }
    [Required(ErrorMessage = "É obrigatório o campo")]
    public required string Email { get; set; }
    [Required(ErrorMessage = "É obrigatório o campo")]
    public required string Estado { get; set; }
    [Required(ErrorMessage = "É obrigatório o campo")]

    public required string Cidade { get; set; }
    [Required(ErrorMessage = "É obrigatório o campo")]

    public required string CEP { get; set; }
}
