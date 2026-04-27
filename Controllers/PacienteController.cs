using ClinicaDocMais.Data;
using ClinicaDocMais.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicaDocMais.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PacienteController : Controller
    {
        public static List<PacienteModel> listaPaciente = new List<PacienteModel>();

        private readonly ClinicaContext _context;

        public PacienteController(ClinicaContext context)
        {
            _context = context;
        }

        //cadastrarPaciente
        [HttpPost("cadastrarpaciente")]
        public async Task<IActionResult> CadastrarPaciente([FromBody] PacienteModel pacienteCadastrado)
        {
            try
            {
                _context.Add(pacienteCadastrado);
                await _context.SaveChangesAsync();
                return Created();
            }
            catch (Exception ex)
            {
                return BadRequest("Erro Inesperado: " + ex.Message);
            }
        }

        [HttpGet("buscaPaciente/{cpf}")]
        public async Task<IActionResult> buscarPaciente(string cpf)
        {
            try
            {
                PacienteModel? pacienteEncontrado = await _context.Pacientes.FindAsync(cpf);
                return Ok(pacienteEncontrado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpPut("editarPaciente/{cpf}")]
        public async Task<IActionResult> editarPaciente([FromBody] PacienteModel pacienteEditado, string cpf)
        {
            try
            {
                _context.Pacientes.Update(pacienteEditado);
                await _context.SaveChangesAsync();
                return Ok(pacienteEditado);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        [HttpGet("buscarPaciente/{nome}")]
        public async Task<IActionResult> BuscarPaciente(string nome)
        {
            try
            {
                var listaBuscaPaciente = await _context.Pacientes.Where(p => p.nome.Contains(nome)).ToListAsync();
                return Ok(listaBuscaPaciente);  

             
            }catch (Exception ex)
            {
                return BadRequest("Erro" + ex.Message);
            }

        }


        [HttpGet("listarPacientes")]

        public async Task<IActionResult> listarPacientes()
        {
            try
            {
                var listarPacientes = await _context.Pacientes.FindAsync();
                return Ok(listarPacientes);
            }
            catch (Exception ex)
            {
                return BadRequest("Erro." + ex.Message);
            }
        }

        [HttpDelete("deletarPaciente/{cpf}")]

        public async Task<IActionResult> deletarPaciente(string cpf)
        {
             try
             {
                 PacienteModel? pacienteEncontrado = await _context.Pacientes.FindAsync(cpf);

             if (pacienteEncontrado != null)
                        {
                 _context.Pacientes.Update(pacienteEncontrado);
                 await _context.SaveChangesAsync();
                 return NoContent();
             }
             else
             {
                 throw new Exception($"Paciente de CPF: não existe");
             }

             }
             catch (Exception ex)
             {
                 return BadRequest("Erro." + ex.Message);
             }

        }
    }
}


