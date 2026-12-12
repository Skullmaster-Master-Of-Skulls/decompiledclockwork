using System;
using System.IO;
using System.Net;

namespace System.Web.Services.Protocols
{
	/// <summary>Provides a minimal reader of incoming response return values for Web service clients implemented using HTTP but without SOAP. </summary>
	// Token: 0x020000C3 RID: 195
	public class AnyReturnReader : MimeReturnReader
	{
		/// <summary>Initializes an instance of the <see cref="T:System.Web.Services.Protocols.AnyReturnReader" /> class.</summary>
		/// <param name="o">Another instance of the <see cref="T:System.Web.Services.Protocols.AnyReturnReader" /> class, on which the <see cref="M:System.Web.Services.Protocols.AnyReturnReader.GetInitializer(System.Web.Services.Protocols.LogicalMethodInfo)" /> method was previously called.</param>
		// Token: 0x060006C0 RID: 1728 RVA: 0x0000722D File Offset: 0x0000542D
		public override void Initialize(object o)
		{
		}

		/// <summary>Returns the parameter passed to the <see cref="M:System.Web.Services.Protocols.AnyReturnReader.Initialize(System.Object)" /> method.</summary>
		/// <param name="methodInfo">A <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" />  that indicates the Web method for which the initializer is obtained.</param>
		/// <returns>The parameter passed to the <see cref="M:System.Web.Services.Protocols.AnyReturnReader.Initialize(System.Object)" /> method.</returns>
		// Token: 0x060006C1 RID: 1729 RVA: 0x00036523 File Offset: 0x00034723
		public override object GetInitializer(LogicalMethodInfo methodInfo)
		{
			if (methodInfo.IsVoid)
			{
				return null;
			}
			return this;
		}

		/// <summary>Returns the input HTTP response stream.</summary>
		/// <param name="response">A representation of the HTTP response sent by a Web service, containing the output message for an operation.</param>
		/// <param name="responseStream">An output stream whose content is the body of the HTTP response represented by the <paramref name="response" /> parameter.</param>
		/// <returns>The input HTTP response stream.</returns>
		// Token: 0x060006C2 RID: 1730 RVA: 0x00036530 File Offset: 0x00034730
		public override object Read(WebResponse response, Stream responseStream)
		{
			return responseStream;
		}
	}
}
