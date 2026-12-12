using System;

namespace System.Web.ModelBinding
{
	/// <summary>Defines the method that is required for an unvalidated value provider.</summary>
	// Token: 0x02000652 RID: 1618
	public interface IUnvalidatedValueProvider : IValueProvider
	{
		/// <summary>Returns a value using the specified key and optionally a value that specifies that request validation should be skipped.</summary>
		/// <param name="key">The key.</param>
		/// <param name="skipValidation">
		///       <see langword="true" /> to skip request validation; otherwise, <see langword="false" />.</param>
		/// <returns>The value object.</returns>
		// Token: 0x06004F9B RID: 20379
		ValueProviderResult GetValue(string key, bool skipValidation);
	}
}
