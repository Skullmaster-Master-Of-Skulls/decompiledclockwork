using System;
using System.Runtime.CompilerServices;

namespace System.Web.Mvc
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents a length of the validation rule of the model client.</summary>
	// Token: 0x0200004E RID: 78
	[TypeForwardedFrom("System.Web.Mvc, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public class ModelClientValidationStringLengthRule : ModelClientValidationRule
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes a new instance of the <see cref="T:System.Web.Mvc.ModelClientValidationStringLengthRule" /> class.</summary>
		/// <param name="errorMessage">The error message.</param>
		/// <param name="minimumLength">The minimum length of the validation rule.</param>
		/// <param name="maximumLength">The maximum length of the validation rule.</param>
		// Token: 0x060001E9 RID: 489 RVA: 0x00007CF0 File Offset: 0x00005EF0
		public ModelClientValidationStringLengthRule(string errorMessage, int minimumLength, int maximumLength)
		{
			base.ErrorMessage = errorMessage;
			base.ValidationType = "length";
			if (minimumLength != 0)
			{
				base.ValidationParameters["min"] = minimumLength;
			}
			if (maximumLength != 2147483647)
			{
				base.ValidationParameters["max"] = maximumLength;
			}
		}
	}
}
