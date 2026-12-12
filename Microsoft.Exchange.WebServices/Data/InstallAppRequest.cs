using System;
using System.IO;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a InstallApp request.
	/// </summary>
	// Token: 0x0200012D RID: 301
	internal sealed class InstallAppRequest : SimpleServiceRequestBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.InstallAppRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="manifestStream">The manifest's plain text XML stream. </param>
		// Token: 0x06000E96 RID: 3734 RVA: 0x0002C69C File Offset: 0x0002B69C
		internal InstallAppRequest(ExchangeService service, Stream manifestStream)
			: base(service)
		{
			this.manifestStream = manifestStream;
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000E97 RID: 3735 RVA: 0x0002C6AC File Offset: 0x0002B6AC
		internal override string GetXmlElementName()
		{
			return "InstallApp";
		}

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000E98 RID: 3736 RVA: 0x0002C6B3 File Offset: 0x0002B6B3
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			writer.WriteStartElement(XmlNamespace.Messages, "Manifest");
			writer.WriteBase64ElementValue(this.manifestStream);
			writer.WriteEndElement();
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000E99 RID: 3737 RVA: 0x0002C6D3 File Offset: 0x0002B6D3
		internal override string GetResponseXmlElementName()
		{
			return "InstallAppResponse";
		}

		/// <summary>
		/// Parses the response.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <returns>Response object.</returns>
		// Token: 0x06000E9A RID: 3738 RVA: 0x0002C6DC File Offset: 0x0002B6DC
		internal override object ParseResponse(EwsServiceXmlReader reader)
		{
			InstallAppResponse installAppResponse = new InstallAppResponse();
			installAppResponse.LoadFromXml(reader, "InstallAppResponse");
			return installAppResponse;
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000E9B RID: 3739 RVA: 0x0002C6FC File Offset: 0x0002B6FC
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2013;
		}

		/// <summary>
		/// Executes this request.
		/// </summary>
		/// <returns>Service response.</returns>
		// Token: 0x06000E9C RID: 3740 RVA: 0x0002C700 File Offset: 0x0002B700
		internal InstallAppResponse Execute()
		{
			InstallAppResponse installAppResponse = (InstallAppResponse)base.InternalExecute();
			installAppResponse.ThrowIfNecessary();
			return installAppResponse;
		}

		/// <summary>
		/// The plain text manifest stream. 
		/// </summary>
		// Token: 0x04000939 RID: 2361
		private readonly Stream manifestStream;
	}
}
