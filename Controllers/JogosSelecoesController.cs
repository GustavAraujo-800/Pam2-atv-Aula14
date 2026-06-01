using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CopaApi.Models;
using CopaHAS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CopaApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class JogosSelecoesController : ControllerBase
    {
        private readonly DataContext _context;//using CopaHAS.Data

        public JogosSelecoesController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")] //Buscar pélo id

        public async Task<IActionResult> GetSingle(int id)
        {
            try
            {
                JogoSelecao jogoSelecao = await _context.TB_JOGO_SELECOES
                    .FirstOrDefaultAsync(eBusca => eBusca.JogoId == id);//using CopaHAS.Models
                    //using Microsoft.EntityFrameworkCore
                return Ok(jogoSelecao);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message + " - " + ex.InnerException);
            }

        }
    }
}