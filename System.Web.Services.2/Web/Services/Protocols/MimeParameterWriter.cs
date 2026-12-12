using System;
using System.IO;
using System.Net;
using System.Text;

namespace System.Web.Services.Protocols
{
	/// <summary>Provides a common base implementation for writers of out-going request parameters for Web service clients implemented using HTTP but without SOAP.</summary>
	// Token: 0x020000E7 RID: 231
	public abstract class MimeParameterWriter : MimeFormatter
	{
		/// <summary>Gets a value that indicates whether Web method parameter values are serialized to the out-going HTTP request body.</summary>
		/// <returns>
		///     <see langword="true" /> if the Web method parameter values are serialized to the out-going HTTP request body; otherwise <see langword="false" />.</returns>
		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x00007222 File Offset: 0x00005422
		public virtual bool UsesWriteRequest
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets or sets the encoding used to write parameters to the HTTP request.</summary>
		/// <returns>The encoding used to write parameters to the HTTP request.</returns>
		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x00002BE8 File Offset: 0x00000DE8
		// (set) Token: 0x060007D2 RID: 2002 RVA: 0x0000722D File Offset: 0x0000542D
		public virtual Encoding RequestEncoding
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		/// <summary>When overridden in a derived class, modifies the outgoing HTTP request's Uniform Request Locator (URL).</summary>
		/// <param name="url">The HTTP request's original Uniform Resource Locator (URL).</param>
		/// <param name="parameters">The Web method parameter values to be added to the URL, if necessary.</param>
		/// <returns>A <see cref="T:System.String" /> object that contains the modified, outgoing HTTP request's Uniform Request Locator (URL).</returns>
		// Token: 0x060007D3 RID: 2003 RVA: 0x0003A679 File Offset: 0x00038879
		public virtual string GetRequestUrl(string url, object[] parameters)
		{
			return url;
		}

		/// <summary>When overridden in a derived class, initializes the out-going HTTP request.</summary>
		/// <param name="request">The out-going request, where the <see cref="T:System.Net.WebRequest" /> class allows transport protocols besides HTTP.</param>
		/// <param name="values">The Web method parameter values.</param>
		// Token: 0x060007D4 RID: 2004 RVA: 0x0000722D File Offset: 0x0000542D
		public virtual void InitializeRequest(WebRequest request, object[] values)
		{
		}

		/// <summary>When overridden in a derived class, serializes Web method parameter values into a stream representing the outgoing HTTP request body.</summary>
		/// <param name="requestStream">An input stream for the outgoing HTTP request's body.</param>
		/// <param name="values">The Web method parameter values.</param>
		// Token: 0x060007D5 RID: 2005 RVA: 0x0000722D File Offset: 0x0000542D
		public virtual void WriteRequest(Stream requestStream, object[] values)
		{
		}
	}
}
