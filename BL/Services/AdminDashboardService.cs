using AutoMapper;
using BL.Contracts;
using BL.Dtos;
using BL.Dtos.Dashboard;
using DAL.Contracts;
using Domains;
using Domains.UserModel;

public class AdminDashboardService : IAdminDashboardService
{
    private readonly IAdminDashboardRepository _repo;
    private readonly IMapper _mapper;

    public AdminDashboardService(IAdminDashboardRepository repo,IMapper mapper)
    {
        _repo = repo;
        _mapper= mapper;
    }


    private DateTime? GetStartDate(string period)
    {
        var now = DateTime.Now;
        return period switch
        {
            "week" => now.AddDays(-7),
            "month" => now.AddMonths(-1),
            _ => null
        };
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(string period)
    {
        var fromDate = GetStartDate(period);
        var (catLabels, catCounts) = await _repo.GetJobsByCategoryAsync(fromDate);
        var (compLabels, compCounts) = await _repo.GetJobsByCompanyAsync(fromDate);

        return new DashboardSummaryDto
        {
            UserCount = await _repo.GetUserCountAsync(),
            CompanyCount = await _repo.GetCompanyCountAsync(),
            JobCount = await _repo.GetJobCountAsync(fromDate),
            CategoryCount = await _repo.GetCategoryCountAsync(),
            CategoryLabels = catLabels,
            CategoryJobCounts = catCounts,
            CompanyLabels = compLabels,
            CompanyJobCounts = compCounts
        };
    }



    public async Task<List<EmployerProfileDto>> GetEmployersAsync()
    {
        var employers = await _repo.GetEmployersAsync();
        return _mapper.Map<List<EmployerProfileDto>>(employers);
    }

    public async Task<List<JobPostDto>> GetJobsAsync()
     
    {
        var jobs = await _repo.GetJobsAsync();
        return _mapper.Map<List<JobPostDto>>(jobs);
    }

    public async Task<JobPostDto?> GetJobByIdAsync(Guid id)
       {
        var job = await _repo.GetJobByIdAsync(id);
        return job == null ? null : _mapper.Map<JobPostDto>(job);
    }

    public async Task DeleteJobAsync(Guid id)
        => await _repo.DeleteJobAsync(id);

    public async Task<List<ApplicationUserDto>> GetUsersAsync()
    {
        var users = await _repo.GetUsersAsync();
        return _mapper.Map<List<ApplicationUserDto>>(users);
    }

    public async Task<List<CompanyDto>> GetCompaniesAsync()
    {
        var companies = await _repo.GetCompaniesAsync();
        return _mapper.Map<List<CompanyDto>>(companies);
    }

    public async Task<List<JobSeekerProfileDto>> GetJobSeekersAsync()
    {
        var jobSeekers = await _repo.GetJobSeekersAsync();
        return _mapper.Map<List<JobSeekerProfileDto>>(jobSeekers);

    }

    public async Task<List<JobCategoryDto>> GetIndustriesAsync()
     {
        var categories = await _repo.GetIndustriesAsync();
       
        var categoryDtos = categories.Select(c => new JobCategoryDto
        {
            Id = c.Id,
            CatName = c.Name
        }).ToList();    
        return categoryDtos;
        //return _mapper.Map<List<JobCategoryDto>>(categories);
    }

    public async Task<List<JobPostDto>> GetJobsByCategoryAsync(Guid categoryId)
    {
        var jobs = await _repo.GetJobsByCategoryAsync(categoryId);
        return _mapper.Map<List<JobPostDto>>(jobs);
    }

    public async Task<List<CompanyDto>> GetCompaniesByCategoryAsync(Guid categoryId)
    {
        var companies = await _repo.GetCompaniesByCategoryAsync(categoryId);
        return _mapper.Map<List<CompanyDto>>(companies);
    }
    public async Task CreateJobTypeAsync(JobTypeDto type)
    {
        var jobType = _mapper.Map<JobType>(type);
        type.Id = Guid.NewGuid();
        await _repo.AddJobTypeAsync(jobType);

    }

    public async Task UpdateJobTypeAsync(JobTypeDto type)
    {
        var jobType = _mapper.Map<JobType>(type);
        await _repo.UpdateJobTypeAsync(jobType);

    }


    public async Task DeleteJobTypeAsync(Guid id)
        => await _repo.DeleteJobTypeAsync(id);



    public async Task CreateJobCategoryAsync(JobCategoryDto dto)
    {
        var category = new JobCategory
        {
            Id = Guid.NewGuid(),
            Name = dto.CatName
        };

        await _repo.AddJobCategoryAsync(category);
    }


    public async Task UpdateJobCategoryAsync(JobCategoryDto dto)
    {
        var category = _mapper.Map<JobCategory>(dto);
        await _repo.UpdateJobCategoryAsync(category);

    }


    public async Task DeleteJobCategoryAsync(Guid id)
        => await _repo.DeleteJobCategoryAsync(id);

    public async Task<List<JobTypeDto>>  GetJobTypesAsync()
    {
        var jobTypes = await _repo.GetJobTypesAsync();
        return _mapper.Map<List<JobTypeDto>>(jobTypes);

    }


    

}

