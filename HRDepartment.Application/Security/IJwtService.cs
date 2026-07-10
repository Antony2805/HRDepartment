using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRDepartment.Application.Security;

public interface IJwtService
{
    string GenerateToken(
        string userName,
        string email,
        string role);
}
