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
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);   
        }
        [HttpGet]
        public async Task<IActionResult> Details([FromRoute] int id, DateTime now,CancellationToken ct = default)
        {
            var memberDetailsToReturn = await _memberService.GetMemberDetailsWithPlan(id,now ,ct);
            if (memberDetailsToReturn is null)
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found.";
                return RedirectToAction(nameof(Index)   );
            }

            return View(memberDetailsToReturn);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
    }
}
