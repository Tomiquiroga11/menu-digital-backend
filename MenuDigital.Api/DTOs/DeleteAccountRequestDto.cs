using System.ComponentModel.DataAnnotations;

namespace MenuDigital.Api.DTOs;

public class DeleteAccountRequestDto
{
    [Required]
    public string CurrentPassword { get; set; } = string.Empty;
}