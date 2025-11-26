using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Ubisoft.Web.Api.Models
{
    [Table("Rates", Schema = "ubi")]
    [PrimaryKey(nameof(UserId), nameof(SessionId))]
    public class Rate
    {
        [Column("UserID", TypeName = "INT")]
        [ForeignKey("User")]
        public int UserId { get; set; }

        [Column("SessionID", TypeName = "INT")]
        [ForeignKey("Session")]
        public int SessionId { get; set; }

        [Column("Star", TypeName = "VARCHAR(MAX)")]
        [Required(ErrorMessage = "The star field is required")]
        public string Star { get; private set; }

        [Column("Comment", TypeName = "VARCHAR(MAX)")]
        [Required(ErrorMessage = "The comment field is required")]
        public string Comment { get; set; } = String.Empty;

        public virtual User? User { get; set; }
        public virtual Session? Session { get; set; }
        
        public Rate(int userId, int sessionId, string star, string comment)
        {
            this.UserId = userId;
            this.SessionId = sessionId;
            this.Star = star;
            this.Comment = comment;

            this.SetRate(star);
        }

        public void SetRate(string star)
        {
            int.TryParse(star, out int _star);
            this.Star = _star < 1 || _star > 5
                ? throw new ArgumentOutOfRangeException(nameof(_star), _star, "Star must be between 1 and 5.")
                : _star.ToString();
        }
    }
}