using BlogV1.Models;
using BlogV1.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlogV1.Context
{
    public class BlogDbContext : IdentityDbContext<BlogIdentityUser>
    {
        // 👇 Buraya constructor ekliyoruz
        public BlogDbContext(DbContextOptions<BlogDbContext> options) : base(options)
        {

        }

        // 🔹 OnConfiguring'i KALDIR! Artık Program.cs üzerinden ayar vereceğiz.

        public DbSet<Blogs> Blogs { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Contact> Contacts { get; set; }
    }
}
