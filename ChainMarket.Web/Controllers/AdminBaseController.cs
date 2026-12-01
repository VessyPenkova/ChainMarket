using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChainMarket.Web.Controllers
{
    [Authorize(Roles = "Administrator")]
    public abstract class AdminBaseController : Controller
    {
    }
}