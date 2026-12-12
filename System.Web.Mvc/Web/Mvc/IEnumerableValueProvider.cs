using System;
using System.Collections.Generic;

namespace System.Web.Mvc
{
	/// <summary>Represents a special <see cref="T:System.Web.Mvc.IValueProvider" /> that has the ability to be enumerable.</summary>
	// Token: 0x02000037 RID: 55
	public interface IEnumerableValueProvider : IValueProvider
	{
		/// <summary>Gets the keys from the prefix.</summary>
		/// <returns>The keys.</returns>
		/// <param name="prefix">The prefix.</param>
		// Token: 0x0600010F RID: 271
		IDictionary<string, string> GetKeysFromPrefix(string prefix);
	}
}
