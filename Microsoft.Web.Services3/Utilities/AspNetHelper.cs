using System;
using System.Globalization;
using System.Web;
using System.Web.Services.Protocols;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Referral;

namespace Microsoft.Web.Services3.Utilities
{
	// Token: 0x02000285 RID: 645
	internal class AspNetHelper
	{
		// Token: 0x060012BD RID: 4797 RVA: 0x00052C9A File Offset: 0x00051C9A
		internal static Uri GetActor(SoapContext context, HttpContext httpContext)
		{
			if (context.Addressing.To != null)
			{
				return context.Addressing.To.Value;
			}
			return httpContext.Request.Url;
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x00052CCC File Offset: 0x00051CCC
		internal static void SetDefaultAddressingProperties(SoapContext context, HttpContext httpContext)
		{
			HttpRequest request = httpContext.Request;
			AddressingHeaders addressing = context.Addressing;
			if (addressing.To == null)
			{
				addressing.To = request.Url;
			}
			if (addressing.Action == null)
			{
				string action = SoapHelper.GetAction(httpContext);
				if (action == null)
				{
					throw new SoapHeaderException(SR.GetString("WSE012", new object[] { "action" }), SoapException.ClientFaultCode);
				}
				addressing.SetSoapAction(action);
			}
			string text = request.UserHostAddress;
			if (text == null)
			{
				text = "unknownclient";
			}
			Via via;
			if (text.IndexOf(':') != -1)
			{
				via = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}://[{1}]/{2}", new object[]
				{
					request.Url.Scheme,
					text,
					context.GetHashCode()
				}));
			}
			else
			{
				via = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}://{1}/{2}", new object[]
				{
					request.Url.Scheme,
					text,
					context.GetHashCode()
				}));
			}
			context.Addressing.SetRequestHeaders(new Via(request.Url), via);
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x00052E14 File Offset: 0x00051E14
		internal static void DenySuspiciousMessages(HttpContext httpContext)
		{
			HttpRequest request = httpContext.Request;
			HttpResponse response = httpContext.Response;
			if (request.Url.IsLoopback && !(request.UserHostName == "localhost") && !(request.UserHostAddress == "127.0.0.1") && request.UserHostAddress != null && request.UserHostAddress.Length > 0 && !new UriBuilder
			{
				Host = request.UserHostAddress
			}.Uri.IsLoopback)
			{
				response.StatusCode = 400;
				response.End();
			}
		}
	}
}
