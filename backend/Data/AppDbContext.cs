using Microsoft.EntityFrameworkCore;
using ControleGastos.Api.Models;

namespace ControleGastos.Api.Data
{
    /// <summary>
    /// Representa a sessão com o banco de dados (padrão Unit of Work do EF Core).
    /// É através desta classe que toda a aplicação lê e grava dados no SQLite.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Pessoa> Pessoas { get; set; } = null!;
        public DbSet<Transacao> Transacoes { get; set; } = null!;

        /// <summary>
        /// Configura detalhes do mapeamento que não dá para expressar só com
        /// data annotations nos models.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configura o relacionamento Pessoa -> Transacoes.
            // DeleteBehavior.Cascade implementa a regra do enunciado: ao deletar
            // uma pessoa, todas as transações associadas a ela são apagadas junto,
            // automaticamente, pelo próprio banco de dados.
            modelBuilder.Entity<Transacao>()
                .HasOne(t => t.Pessoa)
                .WithMany(p => p.Transacoes)
                .HasForeignKey(t => t.PessoaId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}