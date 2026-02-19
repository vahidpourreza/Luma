using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Luma.Utilities.Resources
{
    public sealed class LumaProjectValidationError
    {
        #region Required / Existence
        
        public const string VALIDATION_ERROR_REQUIRED = nameof(VALIDATION_ERROR_REQUIRED); // مقدار {0} اجباری می‌باشد

        #endregion

        #region String Constraints

        public const string VALIDATION_ERROR_STRING_LENGTH_BETWEEN = nameof(VALIDATION_ERROR_STRING_LENGTH_BETWEEN); // طول مناسب برای {0} باید بزرگ‌تر از {1} و کوچکتر یا برابر با {2} باشد

        #endregion
    }
}
