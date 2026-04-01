using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShorterDelivery.Api.DTOs.Package;
using ShorterDelivery.Api.Models;
using ShorterDelivery.Api.Repositories;

namespace ShorterDelivery.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PackagesController : ControllerBase
{
    private readonly IPackageRepository _repo;

    public PackagesController(IPackageRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    [Authorize(Roles = "Manager,Courier")]
    public async Task<ActionResult<IEnumerable<PackageItem>>> GetAll()
    {
        var packages = await _repo.GetAllAsync();
        return Ok(packages);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Manager,Courier")]
    public async Task<ActionResult<PackageItem>> GetPackageById(string id)
    {
        var package = await _repo.GetById(id);
        if (package == null) return NotFound();

        return Ok(package);
    }

    [HttpPost]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult<PackageItem>> CreatePackage(CreatePackageRequestDto dto)
    {
        if (!IsValidPackagePayload(dto.trackingId, dto.name, dto.phone, dto.email, dto.address))
            return BadRequest(new { message = "trackingId, name, phone, email and address are required." });

        var pkg = new PackageItem
        {
            trackingId = dto.trackingId.Trim(),
            name = dto.name.Trim(),
            email = dto.email.Trim().ToLower(),
            phone = dto.phone.Trim(),
            address = dto.address.Trim(),
            Latitude = dto.Latitude,
            Longtitude = dto.Longtitude,
            status = dto.status,
            etaText = dto.etaText?.Trim() ?? string.Empty,
            notes = dto.notes?.Trim() ?? ""
        };

        await _repo.CreateAsync(pkg);

        return CreatedAtAction(nameof(GetPackageById), new { id = pkg.id }, pkg);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult<PackageItem>> Update(string id, UpdatedPackageRequestDto dto)
    {
        var existing = await _repo.GetById(id);
        if (existing == null) return NotFound();

        if (!IsValidPackagePayload(dto.trackingId, dto.name, dto.phone, dto.email, dto.address))
            return BadRequest(new { message = "trackingId, name, phone, email and address are required." });

        existing.trackingId = dto.trackingId.Trim();
        existing.name = dto.name.Trim();
        existing.email = dto.email.Trim().ToLower();
        existing.phone = dto.phone.Trim();
        existing.address = dto.address.Trim();
        existing.Latitude = dto.Latitude;
        existing.Longtitude = dto.Longtitude;
        existing.status = dto.status;
        existing.etaText = dto.etaText?.Trim() ?? string.Empty;
        existing.notes = dto.notes?.Trim() ?? "";

        await _repo.UpdateAsync(existing);

        return Ok(existing);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Delete(string id)
    {
        var existing = await _repo.GetById(id);
        if (existing == null) return NotFound();

        await _repo.DeleteAsync(id);
        return NoContent();
    }

    private static bool IsValidPackagePayload(string trackingId, string name, string phone, string email, string address)
    {
        return !string.IsNullOrWhiteSpace(trackingId)
            && !string.IsNullOrWhiteSpace(name)
            && !string.IsNullOrWhiteSpace(phone)
            && !string.IsNullOrWhiteSpace(email)
            && !string.IsNullOrWhiteSpace(address);
    }
}
