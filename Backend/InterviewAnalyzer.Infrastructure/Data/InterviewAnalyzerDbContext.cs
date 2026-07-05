using InterviewAnalyzer.Domain.Entities;
using InterviewAnalyzer.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterviewAnalyzer.Infrastructure.Data
{
    public class InterviewAnalyzerDbContext:DbContext
    {
        public InterviewAnalyzerDbContext(DbContextOptions<InterviewAnalyzerDbContext> options):base(options)
        { }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserConfiguration());
        }
    }
}
