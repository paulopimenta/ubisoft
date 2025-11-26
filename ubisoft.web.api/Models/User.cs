using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ubisoft.Web.Api.Models
{
	[Table("Users", Schema = "ubi")]
	public class User
	{
		[Column("UserID", TypeName = "INT")]
		[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }

		[Column("Name", TypeName = "VARCHAR(MAX)")]
		[Required(ErrorMessage = "The name field is required")]
		public string Name { get; set; } = String.Empty;

		public virtual IList<Rate>? Rates { get; set; }
	}
}