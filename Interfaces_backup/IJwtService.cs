// --- File: Interfaces/IJwtService.cs ---

using V6.Models;
using System.Collections.Generic;
using System.Security.Claims;

namespace V6.Interfaces
{
    public interface IJwtService
    {
        // FIX: The method now accepts a list of claims directly instead of a User object.
        string GenerateToken(Account user);
    }
}
