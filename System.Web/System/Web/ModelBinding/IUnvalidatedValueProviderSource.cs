using System;

namespace System.Web.ModelBinding
{
	/// <summary>Defines the methods that are required for a value provider that supports skipping request validation.</summary>
	// Token: 0x02000625 RID: 1573
	public interface IUnvalidatedValueProviderSource : IValueProviderSource
	{
		/// <summary>Gets or sets a value that indicates whether the provider validates input.</summary>
		/// <returns>
		///     <see langword="true" /> if the provider validates input; otherwise, <see langword="false" />.</returns>
		// Token: 0x170016CC RID: 5836
		// (get) Token: 0x06004EC5 RID: 20165
		// (set) Token: 0x06004EC6 RID: 20166
		bool ValidateInput { get; set; }
	}
}
