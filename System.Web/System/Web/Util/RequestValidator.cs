using System;
using System.Web.Configuration;

namespace System.Web.Util
{
	/// <summary>
	///     Defines base methods for custom request validation. </summary>
	// Token: 0x02000219 RID: 537
	public class RequestValidator
	{
		/// <summary>Gets or sets a reference to the current <see cref="T:System.Web.Util.RequestValidator" /> instance that will be used in an application. </summary>
		/// <returns>An instance of the <see cref="T:System.Web.Util.RequestValidator" /> class.</returns>
		/// <exception cref="T:System.ArgumentNullException">The property is <see langword="null" />. </exception>
		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x060019ED RID: 6637 RVA: 0x00050E75 File Offset: 0x0004F075
		// (set) Token: 0x060019EE RID: 6638 RVA: 0x00050E92 File Offset: 0x0004F092
		public static RequestValidator Current
		{
			get
			{
				if (RequestValidator._customValidator == null)
				{
					RequestValidator._customValidator = RequestValidator._customValidatorResolver.Value;
				}
				return RequestValidator._customValidator;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				RequestValidator._customValidator = value;
			}
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x00050EA8 File Offset: 0x0004F0A8
		private static RequestValidator GetCustomValidatorFromConfig()
		{
			RuntimeConfig appConfig = RuntimeConfig.GetAppConfig();
			HttpRuntimeSection httpRuntime = appConfig.HttpRuntime;
			string requestValidationType = httpRuntime.RequestValidationType;
			Type type = ConfigUtil.GetType(requestValidationType, "requestValidationType", httpRuntime);
			ConfigUtil.CheckBaseType(typeof(RequestValidator), type, "requestValidationType", httpRuntime);
			return (RequestValidator)HttpRuntime.CreatePublicInstanceByWebObjectActivator(type);
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x00050EFC File Offset: 0x0004F0FC
		internal static void InitializeOnFirstRequest()
		{
			RequestValidator value = RequestValidator._customValidatorResolver.Value;
		}

		/// <summary>
		///     Provides a public method that calls the protected <see cref="M:System.Web.Util.RequestValidator.IsValidRequestString(System.Web.HttpContext,System.String,System.Web.Util.RequestValidationSource,System.String,System.Int32@)" /> method in order to validate HTTP request data. </summary>
		/// <param name="context">The HTTP context of the request.</param>
		/// <param name="value">The HTTP request data to validate.</param>
		/// <param name="requestValidationSource">An enumeration that represents the source of request data that is being validated. The following are possible values for the enumeration:
		///           <see langword="QueryString" />
		///
		///           <see langword="Form " />
		///
		///           <see langword="Cookies" />
		///
		///           <see langword="Files" />
		///
		///           <see langword="Path" />
		///
		///           <see langword="PathInfo" />
		///
		///           <see langword="Headers" />
		///         </param>
		/// <param name="collectionKey">(Optional) The key in the request collection of the item to validate. This parameter is used if the data to validate is obtained from a collection. If the data to validate is not from a collection, this parameter can be <see langword="null" />. </param>
		/// <param name="validationFailureIndex">When this method returns, indicates the zero-based starting point of the problematic or invalid text in the request collection. This parameter is passed uninitialized.</param>
		/// <returns>
		///     <see langword="true" /> if the string to validate does not contain unencoded characters that could be used in a malicious scripting attack; otherwise, <see langword="false" />.</returns>
		// Token: 0x060019F1 RID: 6641 RVA: 0x00050F14 File Offset: 0x0004F114
		public bool InvokeIsValidRequestString(HttpContext context, string value, RequestValidationSource requestValidationSource, string collectionKey, out int validationFailureIndex)
		{
			return this.IsValidRequestString(context, value, requestValidationSource, collectionKey, out validationFailureIndex);
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x00007D5F File Offset: 0x00005F5F
		private static bool IsAtoZ(char c)
		{
			return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
		}

		/// <summary>Validates a string that contains HTTP request data.</summary>
		/// <param name="context">The context of the current request.</param>
		/// <param name="value">The HTTP request data to validate.</param>
		/// <param name="requestValidationSource">An enumeration that represents the source of request data that is being validated. The following are possible values for the enumeration:
		///       <see langword="QueryString" />
		///
		///       <see langword="Form " />
		///
		///       <see langword="Cookies" />
		///
		///       <see langword="Files" />
		///
		///       <see langword="RawUrl" />
		///
		///       <see langword="Path" />
		///
		///       <see langword="PathInfo" />
		///
		///       <see langword="Headers" />
		///     </param>
		/// <param name="collectionKey">The key in the request collection of the item to validate. This parameter is optional. This parameter is used if the data to validate is obtained from a collection. If the data to validate is not from a collection, <paramref name="collectionKey" /> can be <see langword="null" />. </param>
		/// <param name="validationFailureIndex">When this method returns, indicates the zero-based starting point of the problematic or invalid text in the request collection. This parameter is passed uninitialized.</param>
		/// <returns>
		///     <see langword="true" /> if the string to be validated is valid; otherwise, <see langword="false" />.</returns>
		// Token: 0x060019F3 RID: 6643 RVA: 0x00050F23 File Offset: 0x0004F123
		protected internal virtual bool IsValidRequestString(HttpContext context, string value, RequestValidationSource requestValidationSource, string collectionKey, out int validationFailureIndex)
		{
			if (requestValidationSource == RequestValidationSource.Headers)
			{
				validationFailureIndex = 0;
				return true;
			}
			return !CrossSiteScriptingValidation.IsDangerousString(value, out validationFailureIndex);
		}

		// Token: 0x040017FF RID: 6143
		private static RequestValidator _customValidator;

		// Token: 0x04001800 RID: 6144
		private static readonly Lazy<RequestValidator> _customValidatorResolver = new Lazy<RequestValidator>(new Func<RequestValidator>(RequestValidator.GetCustomValidatorFromConfig));
	}
}
