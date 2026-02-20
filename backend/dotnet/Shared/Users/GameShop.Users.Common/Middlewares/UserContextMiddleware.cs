using GameShop.Users.Contracts.Entities.Users;
using GameShop.Users.Contracts.ValueObjects;
using GameShop.Users.Dal.Interfaces;
using Microsoft.AspNetCore.Http;

namespace GameShop.Users.Common.Middlewares;

public class UserContextMiddleware
{
    private readonly RequestDelegate _next;

    public UserContextMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IUserProvider userProvider)
    {
       
        if (context.User.Identity?.IsAuthenticated != true)
        {
            await _next(context); 
            return;
        }
        
        var steamIdClaim = context.User.
            FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value; 
        
        if (string.IsNullOrEmpty(steamIdClaim))
        {
             await _next(context);
             return;
        }

        var steamIdStr = steamIdClaim.Split('/').Last(); 
        
        var userEntity = await userProvider.GetCachedUserBySteamIdAsync(steamIdStr);

        
      
      
      if (userEntity != null && userEntity.IsDeleted)
      {
          context.Response.StatusCode = StatusCodes.Status403Forbidden;
          await context.Response.WriteAsync("Your account has been suspended.");
          return;
      }

      if (userEntity == null)
      {
          await _next(context);
          return;
      }

      context.Items["UserContext"] = new UserContext
      {
          UserId = userEntity.Id,
          SteamId = userEntity.SteamId,
          Username = userEntity.Username,
          AvatarUrl = userEntity.AvatarUrl,
          Role = userEntity.Role,
          CreatedDt = userEntity.CreatedDt,
          UpdatedDt = userEntity.UpdatedDt
      };

      await _next(context);
    }
}