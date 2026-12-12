using System;
using System.Collections.Generic;

namespace System.Web.Http.ValueProviders
{
	/// <summary>Represents the base class for value providers whose values come from a collection that implements the <see cref="T:System.Collections.IEnumerable" /> interface.</summary>
	// Token: 0x0200019B RID: 411
	public interface IEnumerableValueProvider : IValueProvider
	{
		/// <summary>Retrieves the keys from the specified <paramref name="prefix" />.</summary>
		/// <returns>The keys from the specified <paramref name="prefix" />.</returns>
		/// <param name="prefix">The prefix.</param>
		// Token: 0x06000A6F RID: 2671
		IDictionary<string, string> GetKeysFromPrefix(string prefix);
	}
}
