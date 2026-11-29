using DSW_3P_EX.DTOs;
using DSW_3P_EX.Models;
using DSW_3P_EX.Repositories;

namespace DSW_3P_EX.Services;

public class DireccionService : IDireccionService
{
    private readonly IEcommerceRepository _repository;
    public DireccionService(IEcommerceRepository repository) => _repository = repository;

    public List<DireccionDto> ObtenerTodos(int usuarioId) => Propias(usuarioId).Select(Mapear).ToList();

    public DireccionDto Agregar(int usuarioId, DireccionGuardarDto dto) => _repository.EjecutarEnTransaccion(() =>
    {
        var d = new Direccion { UsuarioId = usuarioId };
        Asignar(d, dto);
        var anteriores = Propias(usuarioId);
        d.Predeterminada = dto.Predeterminada || anteriores.Count == 0;
        if (d.Predeterminada) Desmarcar(anteriores);
        return Mapear(_repository.Agregar(d));
    });

    public bool Actualizar(int usuarioId, int id, DireccionGuardarDto dto) => _repository.EjecutarEnTransaccion(() =>
    {
        var propias = Propias(usuarioId);
        var d = propias.FirstOrDefault(x => x.Id == id);
        if (d == null) return false;
        Asignar(d, dto);
        if (dto.Predeterminada)
        {
            Desmarcar(propias.Where(x => x.Id != id));
            d.Predeterminada = true;
        }
        else if (d.Predeterminada && propias.Count > 1)
        {
            d.Predeterminada = false;
            _repository.Actualizar(d);
            var otra = propias.First(x => x.Id != id);
            otra.Predeterminada = true;
            _repository.Actualizar(otra);
        }
        return _repository.Actualizar(d);
    });

    public bool Eliminar(int usuarioId, int id) => _repository.EjecutarEnTransaccion(() =>
    {
        var propias = Propias(usuarioId);
        var d = propias.FirstOrDefault(x => x.Id == id);
        if (d == null) return false;
        bool eraPredeterminada = d.Predeterminada;
        d.Activa = false; d.Predeterminada = false;
        _repository.Actualizar(d);
        var otra = propias.FirstOrDefault(x => x.Id != id);
        if (eraPredeterminada && otra != null)
        {
            otra.Predeterminada = true;
            _repository.Actualizar(otra);
        }
        return true;
    });

    private List<Direccion> Propias(int usuarioId) => _repository.ObtenerTodos<Direccion>()
        .Where(d => d.UsuarioId == usuarioId && d.Activa).OrderBy(d => d.Id).ToList();

    private void Desmarcar(IEnumerable<Direccion> direcciones)
    {
        foreach (var d in direcciones.Where(d => d.Predeterminada))
        {
            d.Predeterminada = false; _repository.Actualizar(d);
        }
    }

    private static void Asignar(Direccion d, DireccionGuardarDto dto)
    {
        if (new[] { dto.Calle, dto.NumeroExterior, dto.Colonia, dto.Ciudad, dto.Estado, dto.CodigoPostal }
            .Any(string.IsNullOrWhiteSpace)) throw new ArgumentException("Completa los campos de la direccion.");
        d.Calle = dto.Calle; d.NumeroExterior = dto.NumeroExterior; d.NumeroInterior = dto.NumeroInterior;
        d.Colonia = dto.Colonia; d.Ciudad = dto.Ciudad; d.Estado = dto.Estado;
        d.CodigoPostal = dto.CodigoPostal; d.Referencias = dto.Referencias;
    }

    private static DireccionDto Mapear(Direccion d) => new(d.Id, d.UsuarioId, d.Calle,
        d.NumeroExterior, d.NumeroInterior, d.Colonia, d.Ciudad, d.Estado, d.CodigoPostal,
        d.Referencias, d.Predeterminada, d.Activa);
}       