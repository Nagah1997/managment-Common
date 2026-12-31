using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.SettingsFeatures.SettingFilterFeature.Command.Post
{
    public class InsertSettingFilterRequestValidator : AbstractValidator<InsertSettingFilterRequestDto>
    {
        private readonly InsertFilterValidationParams validationParams;

        public InsertSettingFilterRequestValidator(InsertFilterValidationParams validationParams )
        {
         
            RuleFor(x => x.SettingName)
            .NotEmpty()
            .WithMessage(validationParams.StringLocalizer["SettingNameRequired"])
            .MustAsync(async (name ,CancellationToken) => !await IsNameExist(validationParams))
            .WithMessage(validationParams.StringLocalizer["SettingNameAlreadyExists"]);
            this.validationParams = validationParams;
        }

        async Task<bool> IsNameExist(InsertFilterValidationParams validationParams)
        {
            return await validationParams.UnitOfWork.Repository<SettingFilter>()
                .GetAllAsNoTracking(x=> x.SettingName == validationParams.FilterName &&
                                              x.UserId == validationParams.UserId && 
                                              x.SettingFilterContext == validationParams.FilterContext && 
                                              x.OrgType == validationParams.OrgType)
                .AnyAsync();
        }
    }
}
