namespace ProEventos.API.Models;

public sealed class Evento
{
    public int EventoId { get; set; }
    public required string Local { get; set; }
    public DateTime DataEvento { get; set; }
    public required string Tema { get; set; }
    public required string Descricao { get; set; }
    public int QtdPessoas { get; set; }
    public required string Categoria { get; set; }
}