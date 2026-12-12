using System;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace System.Web.WebPages
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Defines the properties and methods that objects that participate in webpages.</summary>
	// Token: 0x02000059 RID: 89
	public interface IValidator
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets a container for client validation for the required field.</summary>
		/// <returns>A container for client validation for the required field.</returns>
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000221 RID: 545
		ModelClientValidationRule ClientValidationRule { get; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Evaluates the condition it checks and updates the validation context.</summary>
		/// <returns>The condition it checks and updates the validation context.</returns>
		/// <param name="validationContext">The validation context.</param>
		// Token: 0x06000222 RID: 546
		ValidationResult Validate(ValidationContext validationContext);
	}
}
