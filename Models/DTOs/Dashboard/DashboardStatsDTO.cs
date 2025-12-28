namespace HotelERP.Models.DTOs.Dashboard
{
    public class DashboardStatsDTO
    {
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TodayRevenue { get; set; }
        public int TotalCustomers { get; set; }
        public int ActiveRooms { get; set; }
        public int OccupiedRooms { get; set; }
        public List<OrdersByDateDTO> RecentOrders { get; set; }
        public List<TopMenuItemDTO> TopMenuItems { get; set; }
    }

    public class OrdersByDateDTO
    {
        public DateTime Date { get; set; }
        public int OrderCount { get; set; }
        public decimal Revenue { get; set; }
    }

    public class TopMenuItemDTO
    {
        public string ItemName { get; set; }
        public int OrderCount { get; set; }
        public decimal Revenue { get; set; }
    }
}
