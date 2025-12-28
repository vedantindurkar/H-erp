namespace HotelERP.Models.DTOs.Order
{
    public class OrderFilterDTO
    {
        public int? HotelId { get; set; }
        public int? CustomerId { get; set; }
        public string Status { get; set; }
        public string OrderType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
