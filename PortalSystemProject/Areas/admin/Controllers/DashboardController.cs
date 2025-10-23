using AutoMapper;
using BL.Contracts;
using BL.Dtos;
using BL.Dtos.Common;
using DAL.DbContext;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PortalSystemProject.Areas.admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("admin")]
    public class DashboardController : Controller
    {
        private readonly IAdminDashboardService _dashboardService;
        //private PortalContext context;
        private readonly IMapper _mapper;

        public DashboardController(IAdminDashboardService dashboardService, IMapper mapper)
        {
            _dashboardService = dashboardService;
            _mapper = mapper;
            //context = portalContext;
        }
        [HttpGet]
        public IActionResult Index() => View();


        //[HttpGet]
        //public async Task<IActionResult> Index(string period = "all")
        //{
        //    var data = await _dashboardService.GetDashboardSummaryAsync(period);

        //    ViewBag.SelectedPeriod = period;
        //    ViewBag.UserCount = data.UserCount;
        //    ViewBag.CompanyCount = data.CompanyCount;
        //    ViewBag.JobCount = data.JobCount;
        //    ViewBag.CategoryCount = data.CategoryCount;
        //    ViewBag.CategoryLabels = data.CategoryLabels;
        //    ViewBag.CategoryJobCounts = data.CategoryJobCounts;
        //    ViewBag.CompanyLabels = data.CompanyLabels;
        //    ViewBag.CompanyJobCounts = data.CompanyJobCounts;

        //    return View();
        //}

        [HttpGet]
        public async Task<IActionResult> GetDashboardData(string period = "all")
        {
            var data = await _dashboardService.GetDashboardSummaryAsync(period);
            return Json(data);
        }

        [HttpGet]
        public async Task<IActionResult> EmployerDetails(Guid id)
        {
            var employer= await _dashboardService.GetEmployerByIdAsync(id);
            if(employer == null)
                return NotFound();  
            return View(employer);
        }


        [HttpGet]
        public async Task<IActionResult> Users()
        {
            await _dashboardService.GetUsersAsync();

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Employers()
        {
            var items = await _dashboardService.GetEmployersAsync();
           
            return View(items);
        }

        [HttpGet]
        public async Task<IActionResult> JobSeekers() { 
            var items = await _dashboardService.GetJobSeekersAsync();
            
            return View(items);
        }

        [HttpGet]
        public async Task<IActionResult> JobSeekerDetails(Guid id)
        {
            var jobseeker = await _dashboardService.GetJobSeekerByIdAsync(id);
            if (jobseeker == null)
                return NotFound();
            return View(jobseeker);
        }



        [HttpGet]
        public async Task<IActionResult> Jobs( )
        {
            var items = await _dashboardService.GetJobsAsync();
            //var result = new PagedResultDto<JobPostDto>
            //{
            //    Items = items.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
            //    TotalCount = items.Count,
            //    PageNumber = page,
            //    PageSize = pageSize
            //};
            return View(items);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleJobStatus([FromBody] JobStatusToggleDto request)
        {
            var job = await _dashboardService.GetJobByIdAsync(request.Id);
            if (job == null)
                return NotFound();

            job.IsActive = request.IsActive;

            return Ok(new { message = "Job status updated successfully ✅", isActive = job.IsActive });
        }

        [HttpGet]
        public async Task<IActionResult> JobDetails(Guid id)
        {
            var job = await _dashboardService.GetJobByIdAsync(id);
            if (job == null)
                return NotFound();
            return View(job);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _dashboardService.DeleteJobAsync(id);
            TempData["Success"] = "Job deleted successfully! 🗑️";
            return RedirectToAction("Jobs");
        }


        [HttpGet]
        public async Task<IActionResult> Companies( )
        {
            var items = await _dashboardService.GetCompaniesAsync();
            //var result = new PagedResultDto<CompanyDto>
            //{
            //    Items = items.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
            //    TotalCount = items.Count,
            //    PageNumber = page,
            //    PageSize = pageSize
            //};
            return View(items);
        }

        [HttpGet]
        public async Task<IActionResult> CompanyDetails(Guid id)
        {
            var cmp= await _dashboardService.GetCompanyByIdAsync(id);
            if (cmp == null)
                return NotFound();
            return View(cmp);
        }

        



       
        [HttpGet]
        public IActionResult CreateJobType() => View();

        [HttpPost]
        public async Task<IActionResult> CreateJobType(JobTypeDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _dashboardService.CreateJobTypeAsync(model);
            TempData["Success"] = "Job type created successfully ✅";
            return RedirectToAction("JobTypes");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateJobType(Guid id)
        {
            var types = await _dashboardService.GetJobTypesAsync();
            var type = types.FirstOrDefault(c => c.Id == id);
            if (type == null)
                return NotFound();
            return View(type);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateJobType(JobTypeDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _dashboardService.UpdateJobTypeAsync(model);

            return RedirectToAction("JobTypes");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteJobType(Guid id)
        {
            await _dashboardService.DeleteJobTypeAsync(id);
            TempData["Success"] = "Job type deleted successfully 🗑️";
            return RedirectToAction("JobTypes");
        }
        [HttpGet]
        public async Task<IActionResult> JobTypes()
        {
            var items = await _dashboardService.GetJobTypesAsync();
            return View(items);
        }


        [HttpGet]
        public async Task<IActionResult> JobTypeDetails(Guid id)
        {
            var jobtype = await _dashboardService.GetJobTypeByIdAsync(id);

            if (jobtype == null)
                return NotFound();

            return View(jobtype);
        }


        [HttpGet]
        public async Task<IActionResult> Industries()
        {
            //var categories = context.JobCategories.ToList();

            var items = await _dashboardService.GetIndustriesAsync();
            //var result = new PagedResultDto<JobCategoryDto>
            //{
            //    Items = items.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
            //    TotalCount = items.Count,
            //    PageNumber = page,
            //    PageSize = pageSize
            //};
            return View(items);
        }
        [HttpGet]
        public async Task<IActionResult> JobCategoryDetails(Guid id)
        {
            var categories = await _dashboardService.GetIndustriesAsync();
            var category = categories.FirstOrDefault(c => c.Id == id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        [HttpGet]
        public IActionResult CreateJobCategory() => View();

        [HttpPost]
        public async Task<IActionResult> CreateJobCategory(JobCategoryDto model)
        {


            if (!ModelState.IsValid)
                return View(model);

            await _dashboardService.CreateJobCategoryAsync(model);


            return RedirectToAction("Industries");
        }


        [HttpGet]
        public async Task<IActionResult> UpdateJobCategory(Guid id)
        {
            var categories = await _dashboardService.GetIndustriesAsync();
            var category = categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
                return NotFound();
            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateJobCategory(JobCategoryDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _dashboardService.UpdateJobCategoryAsync(model);

            return RedirectToAction("Industries");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteJobCategory(Guid id)
        {
            await _dashboardService.DeleteJobCategoryAsync(id);
            TempData["Success"] = "Job category deleted successfully 🗑️";
            return RedirectToAction("Industries");
        }


        [HttpGet]
        public async Task<IActionResult> JobsByCategory(Guid id )
        {
            var items = await _dashboardService.GetJobsByCategoryAsync(id);


            return View(items);
        }
    }
}
