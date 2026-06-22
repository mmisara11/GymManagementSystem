using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Common
{
    public enum ResultKind
    {
        OK,
        NotFound,
        Conflict,
        ValidationError,
        Forbidden
    }
}
