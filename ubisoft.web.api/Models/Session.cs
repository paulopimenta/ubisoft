using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ubisoft.Web.Api.Models
{
	[Table("Sessions", Schema = "ubi")]
	public class Session
	{
		[Column("SessionID", TypeName = "INT")]
		[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }

		[Column("Name", TypeName = "VARCHAR(MAX)")]
		[Required(ErrorMessage = "The name field is required")]
		public string Name { get; set; } = String.Empty;
		public virtual IList<Rate>? Rates { get; set; }
	}
}