using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Tapoi.Api.Controllers
{
    using MediatR;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Base class for API controllers, providing common functionality such as access to the MediatR mediator.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        private ISender? mediator;

        /// <summary>
        /// Gets the MediatR mediator instance for sending requests and commands.
        /// </summary>
        protected ISender Mediator => this.mediator ??= this.HttpContext.RequestServices.GetRequiredService<ISender>();
    }
}
