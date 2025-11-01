using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Notes_MVC.Models
{
    [Table("tblNotes")]
    public class NoteModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        public string? Content { get; set; }

        public bool IsActive { get; set; } = true;


        [Column(TypeName = "Datetime")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column(TypeName = "Datetime")]

        public DateTime? UpdatedAt { get; set; }
    }
}