namespace DSW_3P_EX.Models;

public class Categoria : IEntidad
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public bool Activa { get; set; } = true;
}