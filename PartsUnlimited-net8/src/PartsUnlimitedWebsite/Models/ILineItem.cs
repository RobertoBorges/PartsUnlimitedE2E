namespace PartsUnlimitedWebsite.Models
{
	public interface ILineItem
	{
		int Count { get; }

		Product? Product { get; }
	}
}