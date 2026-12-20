using GA3018_Term_Project.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GA3018_Term_Project.Repository
{
    public class EfSourceDb : DbContext
    {
        public DbSet<Source> Sources => Set<Source>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // gundams.db 파일로 저장
            optionsBuilder.UseSqlite("Data Source=sources.db");
        }
    }
}
