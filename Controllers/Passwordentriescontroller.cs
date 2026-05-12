using Microsoft.AspNetCore.Mvc;
using passwordManager.DTOs;
using passwordManager.Services;

namespace passwordManager.Controllers;

[ApiController]
[Route("api/users/{userId:int}/passwords")]
[Produces("application/json")]
public class PasswordEntriesController : ControllerBase
{
    private readonly IPasswordEntryService _service;
    public PasswordEntriesController(IPasswordEntryService service){
        _service = service;
    }

    ///<summary>
    /// Add an encrypt password to the user's password store.
    /// POST /api/users/1/passwords
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(PasswordEntryResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PasswordEntryResponseDto>> AddPassword(
        int userId,
        [FromBody] AddPasswordDto dto)
    {
        if(dto.UserId != userId)
            return BadRequest(new{error = "UserId in the request body must mach the rout"});
        if(string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest(new {error = "Password cannot be empty."});

        var created = await _service.AddAsync(dto);
        return CreatedAtAction(nameof(GetPasswordById), new {userId, entryId = created.Id},created);
    }

    ///<summary>
    ///Get all password entries for the user (password remain encrypted)
    /// GET /api/users/1/password
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PasswordEntryResponseDto>),StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PasswordEntryResponseDto>>> GetAllPassword(int userId)
    {
        var entries = await _service.GetAllUserAsync(userId);
        return Ok(entries);
    }

    ///<summary>
    /// Get a single password entry (password stays encrypted)
    /// GET /api/users/1/passwords/1
    /// </summary>
    [HttpGet("{entryId:int}")]
    [ProducesResponseType(typeof(PasswordEntryResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PasswordEntryResponseDto>> GetPasswordById(int userId, int entryId)
    {
        var entry = await _service.GetByIdAsync(userId,entryId);
        return entry is null ? NotFound(new {error = $"Password entry {entryId} not found for user {userId}"}) 
        : Ok(entry);
    }

    ///<summary>
    /// Get a single password entry with the password decrypted
    /// GET /api/users/1/passwords/1/decrypt
    /// </summary>
    [HttpGet("{entryId:int}/decrypt")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PasswordEntryDecryptedResponseDto>> GetPasswrodByIdDecrypt(int userId, int entryId)
    {
        var entry = await _service.GetByIdDecryptedAsync(userId,entryId);
        return entry is null ? NotFound(new {error = $"Password entry {entryId} not found for user {userId}"})
        : Ok(entry);
    }

    ///<summary>
    /// Update an existing password entry
    /// PUT /api/users/1/passwords/1
    /// </summary>
    [HttpPut("{entryId:int}")]
    [ProducesResponseType(typeof(PasswordEntryResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PasswordEntryResponseDto>> UpdatePassword(int userId , int entryId, [FromBody] UpdatePasswordEntryDto dto)
    {
        if(string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest(new { error = "Password cannot be empty"});
        var updated = await _service.UpdateAsync(userId, entryId, dto);
        return updated is null ? NotFound(new {error = $"Password entry{entryId} not found for user {userId}"})
        : Ok(updated);
    }

    ///</summary>
    /// Delete a password entry
    /// DELETE /api/users/1/passwords/1
    /// </summary>
    [HttpDelete("{entryId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePassword(int userId , int entryId)
    {
        var deleted = await _service.DeleteAsync(userId,entryId);
        return deleted ? NotFound() : NotFound(new {error = $"Password entry{entryId} not found for user {userId}"});
    }

}