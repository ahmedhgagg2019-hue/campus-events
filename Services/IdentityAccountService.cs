using Microsoft.AspNetCore.Identity;

namespace CampusEvents.Services;

public class IdentityAccountService(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn) : IAccountService
{
    private static readonly string[] AllRoles = { Roles.Student, Roles.Organizer, Roles.Admin };

    public async Task<bool> SignInAsync(string email, string password, bool remember) =>
        (await signIn.PasswordSignInAsync(email.Trim(), password, remember, lockoutOnFailure: false)).Succeeded;

    public async Task<(bool Ok, string Message)> RegisterStudentAsync(RegisterInput input)
    {
        var user = new ApplicationUser { UserName = input.Email.Trim(), Email = input.Email.Trim(), FullName = input.FullName.Trim(), PhoneNumber = input.Phone };
        var result = await users.CreateAsync(user, input.Password);
        if (!result.Succeeded) return (false, result.Errors.First().Description);
        await users.AddToRoleAsync(user, Roles.Student);
        await signIn.SignInAsync(user, isPersistent: false);
        return (true, "Account created.");
    }

    public Task SignOutAsync() => signIn.SignOutAsync();

    public Task<ApplicationUser?> GetUserAsync(string id) => users.FindByIdAsync(id);

    public async Task<(bool Ok, string Message)> UpdateProfileAsync(string id, ProfileInput input)
    {
        var user = await users.FindByIdAsync(id);
        if (user == null) return (false, "User not found.");
        user.FullName = input.FullName.Trim();
        user.PhoneNumber = input.Phone;
        return (await users.UpdateAsync(user)).Succeeded ? (true, "Profile updated.") : (false, "Could not update the profile.");
    }

    public async Task<List<ApplicationUser>> GetUsersAsync()
    {
        var list = users.Users.OrderBy(u => u.FullName).ToList();
        foreach (var u in list) u.Role = (await users.GetRolesAsync(u)).FirstOrDefault() ?? "";
        return list;
    }

    public async Task<(bool Ok, string Message)> ChangeRoleAsync(string userId, string role, string currentUserId)
    {
        if (userId == currentUserId) return (false, "You cannot change your own role.");
        var user = await users.FindByIdAsync(userId);
        if (user == null || !AllRoles.Contains(role)) return (false, "Invalid request.");
        await users.RemoveFromRolesAsync(user, await users.GetRolesAsync(user));
        await users.AddToRoleAsync(user, role);
        return (true, $"{user.FullName} is now {role}. The change applies on their next sign-in.");
    }
}
