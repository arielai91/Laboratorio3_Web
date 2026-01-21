using ApiEmpleado.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiEmpleado.Data;

public class EmpleadoDbContext : DbContext
{
    public EmpleadoDbContext(DbContextOptions<EmpleadoDbContext> options) : base(options)
    {
    }

    public DbSet<Empleado> Empleados => Set<Empleado>();
}
