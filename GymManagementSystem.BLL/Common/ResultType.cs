using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Common
{
    public enum ResultType
    {
        Ok,
        NotFound,
        Conflict,
        ValidationFailed,
        Forbidden,
        Failed

    }
}
