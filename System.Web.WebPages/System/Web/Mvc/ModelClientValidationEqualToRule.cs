using System;
using System.Runtime.CompilerServices;

namespace System.Web.Mvc
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
	// Token: 0x02000046 RID: 70
	[TypeForwardedFrom("System.Web.Mvc, Version=3.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public class ModelClientValidationEqualToRule : ModelClientValidationRule
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="errorMessage">The error message.</param>
		/// <param name="other">The other.</param>
		// Token: 0x060001E1 RID: 481 RVA: 0x00007B0C File Offset: 0x00005D0C
		public ModelClientValidationEqualToRule(string errorMessage, object other)
		{
			base.ErrorMessage = errorMessage;
			base.ValidationType = "equalto";
			base.ValidationParameters["other"] = other;
		}
	}
}
