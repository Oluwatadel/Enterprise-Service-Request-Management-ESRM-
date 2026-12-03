namespace Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;

public sealed record DepartmentPeopleAnalyticsDto(string DepartmentName, int PeopleCount);

public sealed record RequestCategoryAnalyticsDto(string CategoryName, int RequestCount);

public sealed record RequestDepartmentAnalyticsDto(string DepartmentName, int RequestCount);

public sealed record MonthlyRequestAnalyticsDto(DateTime Month, int RequestCount);
