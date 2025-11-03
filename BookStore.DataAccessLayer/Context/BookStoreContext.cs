using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookStore.EntityLayer.Concreate;
using Microsoft.EntityFrameworkCore;

namespace BookStore.DataAccessLayer.Context
{
    public class BookStoreContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=BUSE;initial catalog=ApiBookDb;integrated security=true;trustservercertificate=true");
        }
        
        public DbSet<Category> Categories { get; set; } 
        public DbSet<Product> Products { get; set; }
        public DbSet<Quote> Quotes { get; set; } // YENİ EKLENEN
        public DbSet<UserEmail> UserEmails { get; set; }
    }
}