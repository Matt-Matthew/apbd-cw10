namespace WebApplication3.DTOs;

public class GetPcComponentsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
    public List<GetPcComponentInnerDto> Components { get; set; } = new List<GetPcComponentInnerDto>();

}