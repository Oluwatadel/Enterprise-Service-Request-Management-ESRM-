using System.ComponentModel.DataAnnotations;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Enum;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.ViewModels;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Tests.Validation;

public sealed class ViewModelValidationTests
{
    [Fact]
    public void LoginViewModel_RequiresAnEmailAddressAndPassword()
    {
        var results = Validate(new LoginViewModel { Email = "not-an-email" });

        Assert.Contains(results, result => result.MemberNames.Contains(nameof(LoginViewModel.Email)));
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(LoginViewModel.Password)));
    }

    [Fact]
    public void RequestCreateViewModel_AcceptsValuesAtTheMinimumBoundaries()
    {
        var model = new RequestCreateViewModel
        {
            Title = "12345",
            Description = "1234567890",
            RequestCategoryId = Guid.NewGuid(),
            Priority = RequestPriority.Medium
        };

        Assert.Empty(Validate(model));
    }

    [Fact]
    public void RequestCreateViewModel_RejectsValuesBelowTheMinimumBoundaries()
    {
        var model = new RequestCreateViewModel
        {
            Title = "1234",
            Description = "123456789",
            RequestCategoryId = Guid.NewGuid(),
            Priority = RequestPriority.Medium
        };

        var results = Validate(model);

        Assert.Contains(results, result => result.MemberNames.Contains(nameof(RequestCreateViewModel.Title)));
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(RequestCreateViewModel.Description)));
    }

    [Fact]
    public void RequestAssignViewModel_RequiresAnOfficerButAllowsAnOptionalComment()
    {
        Assert.Contains(Validate(new RequestAssignViewModel()),
            result => result.MemberNames.Contains(nameof(RequestAssignViewModel.OfficerId)));
        Assert.Empty(Validate(new RequestAssignViewModel
        {
            OfficerId = Guid.NewGuid(),
            Comment = "Please investigate the reported issue."
        }));
    }

    [Fact]
    public void RequestStatusViewModel_RequiresAStatusAndAllowsAnOptionalComment()
    {
        Assert.Contains(Validate(new RequestStatusViewModel()),
            result => result.MemberNames.Contains(nameof(RequestStatusViewModel.NewStatus)));
        Assert.Empty(Validate(new RequestStatusViewModel
        {
            NewStatus = RequestStatus.InProgress,
            Comment = "I have started investigating."
        }));
    }

    [Fact]
    public void RequestComments_RejectTextAboveTheMaximumLength()
    {
        var assignmentResults = Validate(new RequestAssignViewModel
        {
            OfficerId = Guid.NewGuid(),
            Comment = new string('x', 2001)
        });
        var statusResults = Validate(new RequestStatusViewModel
        {
            NewStatus = RequestStatus.Completed,
            Comment = new string('x', 2001)
        });

        Assert.Contains(assignmentResults, result => result.MemberNames.Contains(nameof(RequestAssignViewModel.Comment)));
        Assert.Contains(statusResults, result => result.MemberNames.Contains(nameof(RequestStatusViewModel.Comment)));
    }

    [Fact]
    public void UserCreateViewModel_RequiresValidIdentityAndDepartmentFields()
    {
        var model = new UserCreateViewModel
        {
            FirstName = "Taylor",
            LastName = "Morgan",
            Email = "taylor@example.test",
            TemporaryPassword = "Strong-Test-Password1!",
            DepartmentId = Guid.NewGuid(),
            RoleName = "Employee"
        };

        Assert.Empty(Validate(model));
        model.TemporaryPassword = "short";

        Assert.Contains(Validate(model),
            result => result.MemberNames.Contains(nameof(UserCreateViewModel.TemporaryPassword)));
    }

    [Fact]
    public void CategoryAndDepartmentForms_EnforceNameLengths()
    {
        var categoryResults = Validate(new CategoryFormViewModel { Name = "x" });
        var departmentResults = Validate(new DepartmentFormViewModel { Name = "x" });

        Assert.Contains(categoryResults, result => result.MemberNames.Contains(nameof(CategoryFormViewModel.Name)));
        Assert.Contains(departmentResults, result => result.MemberNames.Contains(nameof(DepartmentFormViewModel.Name)));
    }

    [Fact]
    public void RoleForm_EnforcesMinimumNameLength()
    {
        var results = Validate(new RoleFormViewModel { Name = "IT" });

        Assert.Contains(results, result => result.MemberNames.Contains(nameof(RoleFormViewModel.Name)));
    }

    private static List<ValidationResult> Validate<TModel>(TModel model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model!, new ValidationContext(model!), results, validateAllProperties: true);
        return results;
    }
}
