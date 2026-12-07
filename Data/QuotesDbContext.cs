namespace QuotesApi.Data;
using Microsoft.EntityFrameworkCore;
using QuotesApi.Models;


public class QuotesDbContext(DbContextOptions<QuotesDbContext> options) : DbContext(options)
{
    
    public DbSet<Quote>Quotes{get;set;}
}
