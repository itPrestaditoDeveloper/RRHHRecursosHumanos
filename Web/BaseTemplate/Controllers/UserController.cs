using BaseTemplate.Models;
using BaseTemplate.Models.Base;

using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace BaseTemplate.Controllers
{

    public class UserController : Controller
    {
        private ApplicationUserManager _userManager;
        public ApplicationUserManager UserManager
        {
            get { return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>(); }
            private set { _userManager = value; }
        }
        // GET: User
        #region
        ////
        //// GET: /Manage/ChangePassword
        public ActionResult ChangeUserPassword(int id)
        {
            return PartialView(new ChangeUserPasswordViewModel { IdUser = id });
        }

        //
        // POST: /Manage/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangeUserPassword(ChangeUserPasswordViewModel model)
        {

                return RedirectToAction("ListUser");
            
        }
        #endregion
    }
}