using System;
using System.Runtime.CompilerServices;

namespace System.Web.Mvc
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
	// Token: 0x0200004A RID: 74
	[TypeForwardedFrom("System.Web.Mvc, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public class ModelClientValidationRegexRule : ModelClientValidationRule
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Initializes a new instance of the <see cref="T:System.Web.Mvc.ModelClientValidationRegexRule" /> class.</summary>
		/// <param name="errorMessage">The exception message.</param>
		/// <param name="pattern">The pattern.</param>
		// Token: 0x060001E5 RID: 485 RVA: 0x00007C16 File Offset: 0x00005E16
		public ModelClientValidationRegexRule(string errorMessage, string pattern)
		{
			base.ErrorMessage = errorMessage;
			base.ValidationType = "regex";
			base.ValidationParameters.Add("pattern", pattern);
		}
	}
}
