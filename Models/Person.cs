using System.ComponentModel.DataAnnotations.Schema;

namespace PeopleApi.Models
{
	public class Person
	{
		public int Id { get; set; } // מפתח אוטומטי
		public string FirstName { get; set; } = string.Empty;
		public string LastName { get; set; } = string.Empty;
        [Column("Identity")]
        public string IdentityNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
		public string Phone { get; set; } = string.Empty;
	}
}