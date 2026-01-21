using ApiEmpleado.Models;

namespace ApiEmpleado.Repositories;

public interface IEmpleadoRepository
{
    Task<IReadOnlyCollection<Empleado>> GetAllAsync();
    Task<Empleado?> GetByIdAsync(int id);
    Task<Empleado> AddAsync(EmpleadoRequest request);
    Task<Empleado?> UpdateAsync(int id, EmpleadoRequest request);
    Task<bool> DeleteAsync(int id);
}
