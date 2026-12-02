using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DontForget.Api.Http.Requests;

public class PageParameters
{
    [FromQuery(Name = "page"), Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [FromQuery(Name = "pageSize"), Range(1, 100)]
    public int PageSize { get; set; } = 20;
}
