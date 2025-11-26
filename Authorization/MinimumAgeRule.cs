using Microsoft.AspNetCore.Authorization;

namespace api.AuthorizationRules
{
    public class MinimumAgeRule: IAuthorizationRequirement
    {
        public int MinimumAge { get; set; }
        public MinimumAgeRule(int age)
        {
            this.MinimumAge = age;
        }
    }
}
