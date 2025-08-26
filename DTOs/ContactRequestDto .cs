using System.ComponentModel.DataAnnotations;

public class ContactRequestDto
{
    [Required, EmailAddress]
    public string From { get; set; } = null!;

    [Required, MaxLength(200)]
    public string Subject { get; set; } = null!;

    [Required, MaxLength(2000)]
    public string Body { get; set; } = null!;
}