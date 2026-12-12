using System;

namespace System.Web.Mvc
{
	/// <summary>Represents an <see cref="T:System.Web.Mvc.IValueProvider" /> interface that can skip request validation.</summary>
	// Token: 0x02000036 RID: 54
	public interface IUnvalidatedValueProvider : IValueProvider
	{
		/// <summary>Retrieves the value of the object that is associated with the specified key.</summary>
		/// <returns>The value of the object for the specified key.</returns>
		/// <param name="key">The key.</param>
		/// <param name="skipValidation">true if validation should be skipped; otherwise, false.</param>
		// Token: 0x0600010E RID: 270
		ValueProviderResult GetValue(string key, bool skipValidation);
	}
}
