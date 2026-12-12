using System;
using System.Globalization;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http.ValueProviders.Providers
{
	/// <summary>Represents a value provider for query strings that are contained in a <see cref="T:System.Collections.Specialized.NameValueCollection" /> object.</summary>
	// Token: 0x020001A3 RID: 419
	public class QueryStringValueProvider : NameValuePairsValueProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ValueProviders.Providers.QueryStringValueProvider" /> class.</summary>
		/// <param name="actionContext">An object that encapsulates information about the current HTTP request.</param>
		/// <param name="culture">An object that contains information about the target culture.</param>
		// Token: 0x06000A95 RID: 2709 RVA: 0x000238BF File Offset: 0x00021ABF
		public QueryStringValueProvider(HttpActionContext actionContext, CultureInfo culture)
			: base(actionContext.ControllerContext.Request.GetQueryNameValuePairs(), culture)
		{
		}
	}
}
