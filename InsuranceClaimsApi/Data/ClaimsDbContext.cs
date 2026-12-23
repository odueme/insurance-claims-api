using Microsoft.EntityFrameworkCore;


namespace ClaimsApi.Data;

public class ClaimsDbContext : DbContext
{
    public ClaimsDbContext(DbContextOptions<ClaimsDbContext> options)
        : base(options) { }


}