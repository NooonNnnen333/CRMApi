
using Microsoft.EntityFrameworkCore;

namespace WebApplication1;

public static class Endpoints
{
    public static RouteGroupBuilder MapMoviesEndpoint(this WebApplication app)
    {
        var group = app.MapGroup("crm");
        
        group.MapGet("/",
            async (CrmContext _CrmContext) => await _CrmContext.Users.Include("Users").ToListAsync());
        return group;


    }
    
    
    
}