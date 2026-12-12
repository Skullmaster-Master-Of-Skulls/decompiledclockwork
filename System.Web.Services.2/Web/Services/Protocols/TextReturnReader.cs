using System;
using System.IO;
using System.Net;
using System.Security.Permissions;

namespace System.Web.Services.Protocols
{
	/// <summary>Reads return values from HTTP response text for Web service clients implemented using HTTP but without SOAP.</summary>
	// Token: 0x0200011F RID: 287
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class TextReturnReader : MimeReturnReader
	{
		/// <summary>Initializes an instance.</summary>
		/// <param name="o">A <see cref="T:System.Web.Services.Protocols.PatternMatcher" /> object for the return type of the Web method being invoked.</param>
		// Token: 0x060009CC RID: 2508 RVA: 0x000441D0 File Offset: 0x000423D0
		public override void Initialize(object o)
		{
			this.matcher = (PatternMatcher)o;
		}

		/// <summary>Returns an initializer for the specified method.</summary>
		/// <param name="methodInfo">A <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> that specifies the Web method for which the initializer is obtained.</param>
		/// <returns>An initializer for the specified method</returns>
		// Token: 0x060009CD RID: 2509 RVA: 0x000441DE File Offset: 0x000423DE
		public override object GetInitializer(LogicalMethodInfo methodInfo)
		{
			return new PatternMatcher(methodInfo.ReturnType);
		}

		/// <summary>Parses text contained in the HTTP response.</summary>
		/// <param name="response">A <see cref="T:System.Net.WebResponse" /> object  containing the output message for an operation.</param>
		/// <param name="responseStream">A <see cref="T:System.IO.Stream" /> whose content is the body of the HTTP response represented by the <paramref name="response" /> parameter.</param>
		/// <returns>An object containing the deserialized Web method return value.</returns>
		// Token: 0x060009CE RID: 2510 RVA: 0x000441EC File Offset: 0x000423EC
		public override object Read(WebResponse response, Stream responseStream)
		{
			object obj;
			try
			{
				string text = RequestResponseUtils.ReadResponse(response);
				obj = this.matcher.Match(text);
			}
			finally
			{
				response.Close();
			}
			return obj;
		}

		// Token: 0x040005EB RID: 1515
		private PatternMatcher matcher;
	}
}
