namespace _4EPlatform.Application.Features.VacationsFeatures.Query.GetAll
{
    public class GetAllUserVacationDto
    {

        public string UserId { get; set; }

        public string? UserName { get; set; }
        public string? Email { get; set; }

        public string? FirstName { get; set; }

        public string? ScoendName { get; set; }

        public string? ThirdName { get; set; }

        public string? FourthName { get; set; }
        public string? ImageUrl { get; set; }

        public InfoVacation? infoVacation { get; set; }
        public string? OrganizationNameEn { get; set; }
        public string? OrganizationNameAr { get; set; }
        public List<UserRoleDTO> userRoleDTO { get; set; }

        public UserVacationStatues? VacationStatus { get; set; }


    }
    public class UserRoleDTO
    {
        public string Id { get; set; }
        public string nameAr { get; set; }
        public string nameEn { get; set; }
    }

    public class InfoVacation
    {
        public Guid UserId { get; set; }

        public DateTime? LastVacation { get; set; }
        public int CountVacationS { get; set; }
        public UserVacationStatues? userVacationStatues { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

    }
    // =========================================================
    // Internal Models
    // =========================================================

    public sealed class VacationInfo
    {
        public Guid UserId { get; set; }

        public int VacationCount { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }
    }

    public sealed class VacationInfoWithStatus
    {
        public VacationInfo Info { get; set; }

        public UserVacationStatues? Status { get; set; }
    }

}
