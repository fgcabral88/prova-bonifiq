namespace ProvaPub.Domain.Models
{
	public class Customer : BaseEntity
	{
		public string Name { get; set; } = string.Empty;
		public ICollection<Order>? Orders { get; set; }
	}
}
