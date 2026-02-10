using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace RafflePortal.DataServices.EntityFrameworkCore.Entities;

[Index("CreatedAt", Name = "IX_RaffleEntries_CreatedAt")]
[Index("Email", Name = "IX_RaffleEntries_Email")]
[Index("RaffleNumber", Name = "UQ__RaffleEn__9DB98DCC561D2163", IsUnique = true)]
public partial class RaffleEntry
{
    [Key]
    public long Id { get; set; }

    public long RaffleNumber { get; set; }

    [Required(ErrorMessage = "'Ad Soyad' alanı zorunludur.")] 
    [StringLength(200)]
    public string FullName { get; set; } = null!;
    [Required(ErrorMessage = "'e-Posta' alanı zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-Posta adresi giriniz.")] 

    [StringLength(200)]
    public string Email { get; set; } = null!;

    [StringLength(200)]
    public string? Company { get; set; }

    public bool KvkkAccepted { get; set; }

    public bool Accepted { get; set; }

    public bool WantsOffer { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? DateofBirth { get; set; }

    [Required(ErrorMessage = "'Telefon Numarası' alanı zorunludur.")]
    public string? Telephone { get; set; }
}
