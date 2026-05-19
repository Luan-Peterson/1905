using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using _190526.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace _190526.Context
{
    public class AgendaContext : DbContext
    {
        public AgendaContext(DbContextOptions<AgendaContext>options) : base(options)
        { }
        public DbSet<Contato> Contatos { get; set; }
    }
}