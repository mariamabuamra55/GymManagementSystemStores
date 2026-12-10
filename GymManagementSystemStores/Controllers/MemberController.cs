using Microsoft.AspNetCore.Mvc;
using GymManagementSystemStores.Models;
using GymManagementSystemStores.Entities;
using GymManagementSystemStores.ViewModels.MemberViewModel;
using GymManagementSystemStores.Servies.Contract;

namespace GymManagementSystemStores.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        #region Index and Details
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }
        [HttpGet]
        public async Task<IActionResult> Details([FromRoute] int id, DateTime now, CancellationToken ct = default)
        {
            var memberDetailsToReturn = await _memberService.GetMemberDetailsWithPlan(id, now, ct);
            if (memberDetailsToReturn is null)
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(memberDetailsToReturn);
        } 
        #endregion

        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await _memberService.CreateMemnerAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create member. Please try again.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member created successfully.";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct = default)
        {
           var member = await _memberService.GetMemberForUpdateAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _memberService.UpdateMemberAsync(id, model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update member. Please try again.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Delete
        //[HttpGet]
        //public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct = default)
        //{
        //    var member = await _memberService.GetMemberForUpdateAsync(id, ct);
        //    if (member is null)
        //    {
        //        TempData["ErrorMessage"] = $"Member with ID {id} not found.";
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(member);
        //}

        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct = default)
        //{
        //    var result = await _memberService.DeleteMemberAsync(id, ct);
        //    if (!result)
        //    {
        //        TempData["ErrorMessage"] = $"Failed to delete member with ID {id}.";
        //        return RedirectToAction(nameof(Index));
        //    }

        //    TempData["SuccessMessage"] = "Member deleted successfully.";
        //    return RedirectToAction(nameof(Index));
        //}

        #endregion


    }
}
