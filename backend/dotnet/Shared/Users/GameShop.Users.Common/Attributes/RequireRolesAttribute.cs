using GameShop.Users.Contracts.ValueObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GameShop.Users.Common.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequireRolesAttribute : Attribute, IAuthorizationFilter
{
    private readonly UserRole[] _allowedRoles;

    public RequireRolesAttribute(params UserRole[] roles)
    {
        _allowedRoles = roles;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var httpContext = context.HttpContext;
        
        if (!httpContext.Items.TryGetValue("UserContext", out var value) 
            || value is not UserContext userContext)
        {
            context.Result = new ForbidResult(); 
            return;
        }

       
        if (!_allowedRoles.Contains(userContext.Role))
        {
            context.Result = new ForbidResult();
        }
    }
}