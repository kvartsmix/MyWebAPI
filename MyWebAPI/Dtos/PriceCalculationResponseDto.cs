namespace MyWebAPI.Dtos;

public class PriceCalculationResponseDto
{
    public string StorageBoxId { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public decimal BasePrice { get; set; }
    public decimal MonthlyRate { get; set; }
    public string Strategy { get; set; } = string.Empty;
    public string? PromoCode { get; set; }
}