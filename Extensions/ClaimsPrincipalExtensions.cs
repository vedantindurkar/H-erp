using System.Security.Claims;

namespace HotelERP.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetUserId(this ClaimsPrincipal principal)
        {
            var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : 0;
        }

        public static string GetUsername(this ClaimsPrincipal principal)
        {
            return principal.FindFirst(ClaimTypes.Name)?.Value ?? string.Empty;
        }

        public static string GetEmail(this ClaimsPrincipal principal)
        {
            return principal.FindFirst(ClaimTypes.Email)?.Value ?? string.Empty;
        }

        public static string GetRole(this ClaimsPrincipal principal)
        {
            return principal.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
        }

        public static int? GetHotelId(this ClaimsPrincipal principal)
        {
            var hotelIdClaim = principal.FindFirst("HotelId")?.Value;
            return int.TryParse(hotelIdClaim, out var hotelId) ? hotelId : null;
        }

        public static string GetFullName(this ClaimsPrincipal principal)
        {
            return principal.FindFirst("FullName")?.Value ?? "User";
        }

        public static bool IsInRole(this ClaimsPrincipal principal, params string[] roles)
        {
            var userRole = principal.GetRole();
            return roles.Any(role => role.Equals(userRole, StringComparison.OrdinalIgnoreCase));
        }

        public static bool IsAdmin(this ClaimsPrincipal principal)
        {
            return principal.IsInRole("Admin");
        }

        public static bool IsManager(this ClaimsPrincipal principal)
        {
            return principal.IsInRole("Admin", "Manager");
        }

        public static bool IsStaff(this ClaimsPrincipal principal)
        {
            return principal.IsInRole("Admin", "Manager", "Staff");
        }
    }
}