using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DesafioAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace DesafioAPI.Context
{
    public class TarefaContext : DbContext
    {
        public TarefaContext(DbContextOptions<TarefaContext> options) : base(options) { }
        
        public DbSet<Tarefa> Tarefas{ get; set; }
        
    }
}