using Microsoft.AspNetCore.Authorization;

namespace DelicesDuJour.Authorization
{
    internal class EstCreateurAuthorizeAttribute : AuthorizeAttribute
    {
        const string POLICY_PREFIX = "EstCreateur";

        public EstCreateurAuthorizeAttribute()
        {
            Policy = POLICY_PREFIX;
        }


    }
}
