using Microsoft.AspNetCore.Mvc;
using atividade_23_09.Models.Dtos;
using atividade_23_09.Controllers;
using atividade_23_09.Data;
using Microsoft.AspNetCore.Mvc.Razor.Internal;
using atividade_23_09.Models;


namespace atividade_23_09.Controllers
{
    [Route("/Empresa")]
    [ApiController]

    public class EmpresaController : Controller
    {
        private readonly AppDbContext _context;

        public EmpresaController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] EmpresaDtos novaEmpresa)
        {

            var empresa = new EmpresaClasse { razaoSocial = novaEmpresa.razaoSocial, nomeFantasia = novaEmpresa.nomeFantasia, 
                CNPJ = novaEmpresa.CNPJ, InscEstadual = novaEmpresa.InscEstadual, Telefone = novaEmpresa.Telefone,
            Email = novaEmpresa.Email, Cidade = novaEmpresa.Cidade,
            Estado = novaEmpresa.Estado, CEP = novaEmpresa.CEP};
            await _context
            await _context.SaveChangesAsync();
            return Created("", empresa);
        }
    }
}
