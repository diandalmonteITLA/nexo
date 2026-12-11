using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    internal static class ControllerRequestExtensions
    {
        public static ViewResult RequestUnavailable(this Controller controller)
        {
            var view = controller.View("RequestUnavailable");
            view.StatusCode = StatusCodes.Status404NotFound;
            return view;
        }
    }
}
