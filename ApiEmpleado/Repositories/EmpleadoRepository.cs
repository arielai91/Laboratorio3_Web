using ApiEmpleado.Data;
using ApiEmpleado.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiEmpleado.Repositories;

public class EmpleadoRepository : IEmpleadoRepository
{
    private readonly EmpleadoDbContext _db;

    public EmpleadoRepository(EmpleadoDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyCollection<Empleado>> GetAllAsync()
    {
        var empleados = await _db.Empleados
            .OrderBy(e => e.Id)
            .AsNoTracking()
            .ToListAsync();

        return empleados;
    }

    public async Task<Empleado?> GetByIdAsync(int id)
    {
        return await _db.Empleados
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<Empleado> AddAsync(EmpleadoRequest request)
    {
        var entity = new Empleado
        {
            Cedula = request.Cedula.Trim(),
            Nombres = request.Nombres.Trim(),
            Apellidos = request.Apellidos.Trim()
        };

        _db.Empleados.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task<Empleado?> UpdateAsync(int id, EmpleadoRequest request)
    {
        var entity = await _db.Empleados.FirstOrDefaultAsync(e => e.Id == id);
        if (entity is null)
        {
            return null;
        }

        entity.Cedula = request.Cedula.Trim();
        entity.Nombres = request.Nombres.Trim();
        entity.Apellidos = request.Apellidos.Trim();

        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _db.Empleados.FirstOrDefaultAsync(e => e.Id == id);
        if (entity is null)
        {
            return false;
        }

        _db.Empleados.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }
}
