using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using _190526.Context;
using _190526.models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace _190526.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ContatoController
    {
         private readonly AgendaContext _context;

         public ContatoController (AgendaContext context) {
            _context = context;

         }

         [HttpPost]
         public IActionResult Create(Contato contato)
        {
            _context.Add(contato);
            _context.SaveChanges();
            return Ok(contato);
        }

        private IActionResult Ok(Contato contato)
        {
            throw new NotImplementedException();
        }


        //     [HttpPost]
        //  public IActionResult Create(Contato contato)
        // {
        //     _context.Add(contato);
        //     _context.SaveChanges();
            
        //     return CreatedAtAction(
        //         nameof(ObterPorId),
        //         new{id = contato.Id},
        //         contato
        //     );
        // }

        private object ObterPorId()
        {
            throw new NotImplementedException();
        }

        private IActionResult CreatedAtAction(string v, object value, Contato contato)
        {
            throw new NotImplementedException();
        }


        [HttpGet("{id}")]
         public IActionResult ObterPorId(int id)
        {
            var contato = _context.Contatos.Find(id);

            if (contato == null)
            {
                return NotFound();
            }


            return Ok(contato);

         
         
        }

        private IActionResult NotFound()
        {
            throw new NotImplementedException();
        }
    }

}