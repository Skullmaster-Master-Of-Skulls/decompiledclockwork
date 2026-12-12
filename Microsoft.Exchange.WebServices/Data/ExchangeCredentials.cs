using System;
using System.IO;
using System.Net;
using System.Xml;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Base class of Exchange credential types.
	/// </summary>
	// Token: 0x020001CD RID: 461
	public abstract class ExchangeCredentials
	{
		/// <summary>
		/// Performs an implicit conversion from <see cref="T:System.Net.NetworkCredential" /> to <see cref="T:Microsoft.Exchange.WebServices.Data.ExchangeCredentials" />.
		/// This allows a NetworkCredential object to be implictly converted to an ExchangeCredential which is useful when setting
		/// credentials on an ExchangeService.
		/// </summary>
		/// <example>
		/// This operator allows you to type:
		/// <code>service.Credentials = new NetworkCredential("username","password");</code>
		/// instead of:
		/// <code>service.Credentials = new WebCredentials(new NetworkCredential("username","password"));</code>
		/// </example>
		/// <param name="credentials">The credentials.</param>
		/// <returns>The result of the conversion.</returns>
		// Token: 0x0600151B RID: 5403 RVA: 0x0003B6C5 File Offset: 0x0003A6C5
		public static implicit operator ExchangeCredentials(NetworkCredential credentials)
		{
			return new WebCredentials(credentials);
		}

		/// <summary>
		/// Performs an implicit conversion from <see cref="T:System.Net.CredentialCache" /> to <see cref="T:Microsoft.Exchange.WebServices.Data.ExchangeCredentials" />.
		/// This allows a CredentialCache object to be implictly converted to an ExchangeCredential which is useful when setting
		/// credentials on an ExchangeService.
		/// </summary>
		/// <example>
		/// Using these credentials:
		/// <code>CredentialCache credentials = new CredentialCache();</code>
		/// <code>credentials.Add(new Uri("http://www.contoso.com/"),"Basic",new NetworkCredential(user,pwd));</code>
		/// <code>credentials.Add(new Uri("http://www.contoso.com/"),"Digest", new NetworkCredential(user,pwd,domain));</code>
		/// This operator allows you to type:
		/// <code>service.Credentials = credentials;</code>
		/// instead of:
		/// <code>service.Credentials = new WebCredentials(credentials);</code>
		/// </example>
		/// <param name="credentials">The credentials.</param>
		/// <returns>The result of the conversion.</returns>
		// Token: 0x0600151C RID: 5404 RVA: 0x0003B6CD File Offset: 0x0003A6CD
		public static implicit operator ExchangeCredentials(CredentialCache credentials)
		{
			return new WebCredentials(credentials);
		}

		/// <summary>
		/// Return the url without suffix.
		/// </summary>
		/// <param name="url">The url</param>
		/// <returns>The absolute uri base.</returns>
		// Token: 0x0600151D RID: 5405 RVA: 0x0003B6D8 File Offset: 0x0003A6D8
		internal static string GetUriWithoutSuffix(Uri url)
		{
			string absoluteUri = url.AbsoluteUri;
			int num = absoluteUri.IndexOf("/wssecurity", StringComparison.OrdinalIgnoreCase);
			if (num != -1)
			{
				return absoluteUri.Substring(0, num);
			}
			return absoluteUri;
		}

		/// <summary>
		/// This method is called to pre-authenticate credentials before a service request is made.  
		/// </summary>
		// Token: 0x0600151E RID: 5406 RVA: 0x0003B707 File Offset: 0x0003A707
		internal virtual void PreAuthenticate()
		{
		}

		/// <summary>
		/// This method is called to apply credentials to a service request before the request is made.  
		/// </summary>
		/// <param name="request">The request.</param>
		// Token: 0x0600151F RID: 5407 RVA: 0x0003B709 File Offset: 0x0003A709
		internal virtual void PrepareWebRequest(IEwsHttpWebRequest request)
		{
		}

		/// <summary>
		/// Emit any extra necessary namespace aliases for the SOAP:header block.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06001520 RID: 5408 RVA: 0x0003B70B File Offset: 0x0003A70B
		internal virtual void EmitExtraSoapHeaderNamespaceAliases(XmlWriter writer)
		{
		}

		/// <summary>
		/// Serialize any extra necessary SOAP headers.
		/// This is used for authentication schemes that rely on WS-Security, or for endpoints requiring WS-Addressing.
		/// </summary>
		/// <param name="writer">The writer.</param>
		/// <param name="webMethodName">The Web method being called.</param>
		// Token: 0x06001521 RID: 5409 RVA: 0x0003B70D File Offset: 0x0003A70D
		internal virtual void SerializeExtraSoapHeaders(XmlWriter writer, string webMethodName)
		{
		}

		/// <summary>
		/// Serialize SOAP headers used for authentication schemes that rely on WS-Security
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06001522 RID: 5410 RVA: 0x0003B70F File Offset: 0x0003A70F
		internal virtual void SerializeWSSecurityHeaders(XmlWriter writer)
		{
		}

		/// <summary>
		/// Adjusts the URL endpoint based on the credentials.
		/// </summary>
		/// <param name="url">The URL.</param>
		/// <returns>Adjust URL.</returns>
		// Token: 0x06001523 RID: 5411 RVA: 0x0003B711 File Offset: 0x0003A711
		internal virtual Uri AdjustUrl(Uri url)
		{
			return new Uri(ExchangeCredentials.GetUriWithoutSuffix(url));
		}

		/// <summary>
		/// Gets the flag indicating whether any sign action need taken.
		/// </summary>
		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06001524 RID: 5412 RVA: 0x0003B71E File Offset: 0x0003A71E
		internal virtual bool NeedSignature
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Add the signature element to the memory stream.
		/// </summary>
		/// <param name="memoryStream">The memory stream.</param>
		// Token: 0x06001525 RID: 5413 RVA: 0x0003B721 File Offset: 0x0003A721
		internal virtual void Sign(MemoryStream memoryStream)
		{
			throw new InvalidOperationException();
		}
	}
}
