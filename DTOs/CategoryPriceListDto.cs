namespace LumiereClinicAPI.DTOs;

public class CategoryPriceListDto
{
    public string Category { get; set; }
    public List<PriceItemDto> Items { get; set; }
}