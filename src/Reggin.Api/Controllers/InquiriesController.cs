using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Reggin.Api.Data;
using Reggin.Api.Entities;

namespace Reggin.Api.Controllers;

public record InquiryRequest(
    [Required, RegularExpression("import|storage")] string Kind,
    [Required, MaxLength(150)] string Name,
    [Required, MaxLength(50)] string Phone,
    [Required, EmailAddress, MaxLength(255)] string Email,
    [MaxLength(200)] string? Subject,
    [MaxLength(100)] string? Option,
    [MaxLength(2000)] string? Note);

[ApiController]
[Route("inquiries")]
public class InquiriesController(AppDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(InquiryRequest r)
    {
        db.Inquiries.Add(new Inquiry
        {
            Kind = r.Kind, Name = r.Name, Phone = r.Phone, Email = r.Email,
            Subject = r.Subject, Option = r.Option, Note = r.Note,
        });
        await db.SaveChangesAsync();
        return NoContent();
    }
}
