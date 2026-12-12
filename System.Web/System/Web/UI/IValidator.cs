using System;

namespace System.Web.UI
{
	/// <summary>Defines the properties and methods that objects that participate in Web Forms validation must implement.</summary>
	// Token: 0x020002BD RID: 701
	public interface IValidator
	{
		/// <summary>When implemented by a class, gets or sets a value indicating whether the user-entered content in the specified control passes validation.</summary>
		/// <returns>
		///     <see langword="true" /> if the content is valid; otherwise, <see langword="false" />.</returns>
		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06001FD0 RID: 8144
		// (set) Token: 0x06001FD1 RID: 8145
		bool IsValid { get; set; }

		/// <summary>When implemented by a class, gets or sets the error message text generated when the condition being validated fails.</summary>
		/// <returns>The error message to generate.</returns>
		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06001FD2 RID: 8146
		// (set) Token: 0x06001FD3 RID: 8147
		string ErrorMessage { get; set; }

		/// <summary>When implemented by a class, evaluates the condition it checks and updates the <see cref="P:System.Web.UI.IValidator.IsValid" /> property.</summary>
		// Token: 0x06001FD4 RID: 8148
		void Validate();
	}
}
