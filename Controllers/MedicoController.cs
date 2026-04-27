using ClinicaDocMais.Data;
using ClinicaDocMais.Models;
using ClinicaDocMais.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;

namespace ClinicaDocMais.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class MedicoController : ControllerBase
    {
    
        public static List<MedicoModel> listaMedicos = new List<MedicoModel>();

        private readonly ClinicaContext _context;
        public MedicoController(ClinicaContext context)
        {
           _context = context;

        }
        // cadastrarMedico
        [HttpPost("cadastroMedico")]
        public async Task<IActionResult> cadastrarMedico([FromBody] MedicoModel medicoCadastrado)
        {
            try
            {
                _context.Add(medicoCadastrado);
                await _context.SaveChangesAsync();
                return Created();
            }
            catch (Exception ex)
            {
                return BadRequest("Erro Inesperado: " + ex.Message);
            }
        }

        //buscar médico
        [HttpGet("buscaMedico/{crm}")]
        public async Task<IActionResult> buscarMedico(string crm)
        {
            try
            {
                MedicoModel? MedicoEncontrado = await _context.Medicos.FindAsync(crm);
                return Ok(MedicoEncontrado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
            //editar médico
            [HttpPut("editarMedico/{crm}")]
            public async Task<IActionResult> editarMedico([FromBody] MedicoModel MedicoEditado, string crm)
            {
                try
                {
                    _context.Medicos.Update(MedicoEditado);
                    await _context.SaveChangesAsync();
                    return Ok(MedicoEditado);
                }
                catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
            }
        
        //excluir médico

        [HttpDelete("deletarMedico/{cpf}")]

        public async Task<IActionResult> deletarMedico(string cpf)
        {
            try
            {
                PacienteModel? medicoEncontrado = await _context.Pacientes.FindAsync(cpf);

                if (medicoEncontrado != null)
                {
                    _context.Pacientes.Update(medicoEncontrado);
                    await _context.SaveChangesAsync();
                    return NoContent();
                }
                else
                {
                    throw new Exception($"Medico de CRM: não existe");
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Erro." + ex.Message);
            }

        }
    }
}
