using System;

namespace System.Web.Http.ValueProviders
{
	/// <summary>Defines the methods that are required for a value provider in ASP.NET MVC.</summary>
	// Token: 0x0200019A RID: 410
	public interface IValueProvider
	{
		/// <summary>Determines whether the collection contains the specified prefix.</summary>
		/// <returns>true if the collection contains the specified prefix; otherwise, false.</returns>
		/// <param name="prefix">The prefix to search for.</param>
		// Token: 0x06000A6D RID: 2669
		bool ContainsPrefix(string prefix);

		/// <summary>Retrieves a value object using the specified key.</summary>
		/// <returns>The value object for the specified key, or null if the key is not found.</returns>
		/// <param name="key">The key of the value object to retrieve.</param>
		// Token: 0x06000A6E RID: 2670
		ValueProviderResult GetValue(string key);
	}
}
