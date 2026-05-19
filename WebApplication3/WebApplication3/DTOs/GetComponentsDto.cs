using System.ComponentModel.DataAnnotations;

namespace WebApplication3.DTOs;

public class GetComponentsDto
{
    public string Name { get; set; } = string.Empty;
    [MaxLength(10)]
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public GetComponentManufacturersDto Manufacturer { get; set; } = null!;
    public GetComponentTypesDto Type { get; set; } = null!;

}