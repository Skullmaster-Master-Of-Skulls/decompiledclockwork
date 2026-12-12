using System;

namespace System.Web.Mvc
{
	/// <summary>Defines the methods that are required for a value provider in ASP.NET MVC.</summary>
	// Token: 0x02000035 RID: 53
	public interface IValueProvider
	{
		/// <summary>Determines whether the collection contains the specified prefix.</summary>
		/// <returns>true if the collection contains the specified prefix; otherwise, false.</returns>
		/// <param name="prefix">The prefix to search for.</param>
		// Token: 0x0600010C RID: 268
		bool ContainsPrefix(string prefix);

		/// <summary>Retrieves a value object using the specified key.</summary>
		/// <returns>The value object for the specified key, or null if the key is not found.</returns>
		/// <param name="key">The key of the value object to retrieve.</param>
		// Token: 0x0600010D RID: 269
		ValueProviderResult GetValue(string key);
	}
}
