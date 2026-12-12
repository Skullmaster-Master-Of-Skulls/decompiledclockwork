using System;
using System.Collections.Generic;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.ModelBinding
{
	/// <summary>Represents a value provider for parameter binding.</summary>
	// Token: 0x020000D5 RID: 213
	public interface IValueProviderParameterBinding
	{
		/// <summary>Gets the <see cref="T:System.Web.Http.ValueProviders.ValueProviderFactory" /> instances used by this parameter binding.</summary>
		/// <returns>The <see cref="T:System.Web.Http.ValueProviders.ValueProviderFactory" /> instances used by this parameter binding.</returns>
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000534 RID: 1332
		IEnumerable<ValueProviderFactory> ValueProviderFactories { get; }
	}
}
