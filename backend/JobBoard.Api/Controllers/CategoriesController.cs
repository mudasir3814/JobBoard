using JobBoard.Api.DTOs;
using JobBoard.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobBoard.Api.Controllers;

[ApiController, Route("api/v1/categories")]
public sealed class CategoriesController(IJobManagementService jobs) : ControllerBase
{
    [HttpGet]
    public Task<Category[]> Get() => jobs.Categories();
}
