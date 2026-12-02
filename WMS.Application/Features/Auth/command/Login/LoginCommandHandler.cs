using Mapster;
using Mediator;
using WMS.Application.Features.Auth.Dtos;
using WMS.Application.Interfaces.Infrastructure;
using WMS.Core.Common;

namespace WMS.Application.Features.Auth.command.Login
{
    public class LoginCommandHandler(IIdentityService identityService) : ICommandHandler<LoginCommand, Result<LoginDto>>
    {
        public async ValueTask<Result<LoginDto>> Handle(LoginCommand command, CancellationToken cancellationToken)
        {
            var result = await identityService.LoginUserAsync(command.Email, command.Password);
            if(!result.IsSuccess)
            {
                return result.Error!;
            }
            return result.Value.Adapt<LoginDto>();
        }
    }
}
