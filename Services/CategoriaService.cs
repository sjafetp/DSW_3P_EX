using DSW_3P_EX.DTOs;
using DSW_3P_EX.Models;
using DSW_3P_EX.Repositories;

namespace DSW_3P_EX.Services;

public class CategoriaService : ICategoriaService
{
    private readonly IEcommerceRepository _repository;
    public CategoriaService(IEcommerceRepository repository) => _repository = repository;

    public List<CategoriaDto> ObtenerTodos(bool incluirInactivas = false) =>
        _repository.ObtenerTodos<Categoria>().Where(c => incluirInactivas || c.Activa)
            .Select(Mapear).ToList();

    public CategoriaDto Agregar(CategoriaGuardarDto dto)
    {
        var categoria = new Categoria();
        Asignar(categoria, dto);
        return Mapear(_repository.Agregar(categoria));
    }

    public bool Actualizar(int id, CategoriaGuardarDto dto) => _repository.EjecutarEnTransaccion(() =>
    {
        var categoria = _repository.ObtenerPorId<Categoria>(id);
        if (categoria == null) return false;
        Asignar(categoria, dto);
        return _repository.Actualizar(categoria);
    });

    public bool Eliminar(int id) => _repository.EjecutarEnTransaccion(() =>
    {
        var categoria = _repository.ObtenerPorId<Categoria>(id);
        if (categoria == null) return false;
        categoria.Activa = false;
        return _repository.Actualizar(categoria);
    });

    private static void Asignar(Categoria c, CategoriaGuardarDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre)) throw new ArgumentException("Nombre obligatorio.");
        c.Nombre = dto.Nombre.Trim(); c.Descripcion = dto.Descripcion; c.Activa = dto.Activa;
    }

    private static CategoriaDto Mapear(Categoria c) => new(c.Id, c.Nombre, c.Descripcion, c.Activa);
}