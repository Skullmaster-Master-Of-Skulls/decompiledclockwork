using System;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Microsoft.Internal.Web.Utils;

namespace System.Web.WebPages
{
	/// <summary>Serves as the abstract base class for the validation helper classes.</summary>
	// Token: 0x0200005A RID: 90
	public abstract class RequestFieldValidatorBase : IValidator
	{
		/// <summary>Initializes a new instance of the derived class and specifies the name of the HTML element that is being validated.</summary>
		/// <param name="errorMessage">The name (value of the name attribute) of the user input element to validate.</param>
		// Token: 0x06000223 RID: 547 RVA: 0x00008C91 File Offset: 0x00006E91
		protected RequestFieldValidatorBase(string errorMessage)
			: this(errorMessage, false)
		{
		}

		/// <summary>Initializes a new instance of the derived class, registers the specified string as the error message to display if no value is supplied, and specifies whether the method can use unvalidated data.</summary>
		/// <param name="errorMessage">The error message.</param>
		/// <param name="useUnvalidatedValues">true to use unvalidated user input; false to reject unvalidated data. This parameter is set to true by calling methods in circumstances when the actual value of the user input is not important, such as for required fields.</param>
		// Token: 0x06000224 RID: 548 RVA: 0x00008C9B File Offset: 0x00006E9B
		protected RequestFieldValidatorBase(string errorMessage, bool useUnvalidatedValues)
		{
			if (string.IsNullOrEmpty(errorMessage))
			{
				throw new ArgumentException(CommonResources.Argument_Cannot_Be_Null_Or_Empty, "errorMessage");
			}
			this._errorMessage = errorMessage;
			this._useUnvalidatedValues = useUnvalidatedValues;
		}

		/// <summary>When implemented in a derived class, gets a container for client validation for the required field.</summary>
		/// <returns>The container.</returns>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000225 RID: 549 RVA: 0x00008CC9 File Offset: 0x00006EC9
		public virtual ModelClientValidationRule ClientValidationRule
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000226 RID: 550 RVA: 0x00008CCC File Offset: 0x00006ECC
		// (set) Token: 0x06000227 RID: 551 RVA: 0x00008CD3 File Offset: 0x00006ED3
		internal static bool IgnoreUseUnvalidatedValues { get; set; }

		/// <summary>Returns a value that indicates whether the specified value is valid.</summary>
		/// <returns>true if the value is valid; otherwise, false.</returns>
		/// <param name="httpContext">The current context.</param>
		/// <param name="value">The value to validate.</param>
		// Token: 0x06000228 RID: 552
		protected abstract bool IsValid(HttpContextBase httpContext, string value);

		/// <summary>Performs the validation test.</summary>
		/// <returns>The result of the validation test.</returns>
		/// <param name="validationContext">The context.</param>
		// Token: 0x06000229 RID: 553 RVA: 0x00008CDC File Offset: 0x00006EDC
		public virtual ValidationResult Validate(ValidationContext validationContext)
		{
			HttpContextBase httpContext = RequestFieldValidatorBase.GetHttpContext(validationContext);
			string memberName = validationContext.MemberName;
			string requestValue = this.GetRequestValue(httpContext.Request, memberName);
			if (this.IsValid(httpContext, requestValue))
			{
				return ValidationResult.Success;
			}
			return new ValidationResult(this._errorMessage, new string[] { memberName });
		}

		/// <summary>Returns the HTTP context of the current request.</summary>
		/// <returns>The context.</returns>
		/// <param name="validationContext">The validation context.</param>
		// Token: 0x0600022A RID: 554 RVA: 0x00008D2C File Offset: 0x00006F2C
		protected static HttpContextBase GetHttpContext(ValidationContext validationContext)
		{
			return (HttpContextBase)validationContext.ObjectInstance;
		}

		/// <summary>Returns the value to validate.</summary>
		/// <returns>The value to validate.</returns>
		/// <param name="request">The current request.</param>
		/// <param name="field">The name of the field from the current request to validate.</param>
		// Token: 0x0600022B RID: 555 RVA: 0x00008D39 File Offset: 0x00006F39
		protected string GetRequestValue(HttpRequestBase request, string field)
		{
			if (RequestFieldValidatorBase.IgnoreUseUnvalidatedValues)
			{
				return request.Form[field];
			}
			if (!this._useUnvalidatedValues)
			{
				return request.Form[field];
			}
			return request.Unvalidated[field];
		}

		// Token: 0x040000B3 RID: 179
		private readonly string _errorMessage;

		// Token: 0x040000B4 RID: 180
		private readonly bool _useUnvalidatedValues;
	}
}
