using System.ComponentModel.DataAnnotations;

namespace HotelERP.Models.DTOs.Notification
{
    public class CreateNotificationDTO
    {
        [Required] public int UserId { get; set; }
        [Required] public string Title { get; set; }
        [Required] public string Message { get; set; }
        public string NotificationType { get; set; }
        public string RelatedEntityType { get; set; }
        public int? RelatedEntityId { get; set; }
    }
}
