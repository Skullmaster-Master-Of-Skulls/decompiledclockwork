using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a SetEncryptionConfiguration request.
	/// </summary>
	// Token: 0x02000139 RID: 313
	internal sealed class SetEncryptionConfigurationRequest : SimpleServiceRequestBase
	{
		/// <summary>
		/// The base64 encoding of the image
		/// </summary>
		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000F2F RID: 3887 RVA: 0x0002D868 File Offset: 0x0002C868
		public string ImageBase64
		{
			get
			{
				return this.imageBase64;
			}
		}

		/// <summary>
		/// The EmailText
		/// </summary>
		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000F30 RID: 3888 RVA: 0x0002D870 File Offset: 0x0002C870
		public string EmailText
		{
			get
			{
				return this.emailText;
			}
		}

		/// <summary>
		/// The PortalText
		/// </summary>
		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000F31 RID: 3889 RVA: 0x0002D878 File Offset: 0x0002C878
		public string PortalText
		{
			get
			{
				return this.portalText;
			}
		}

		/// <summary>
		/// The DisclaimerText
		/// </summary>
		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000F32 RID: 3890 RVA: 0x0002D880 File Offset: 0x0002C880
		public string DisclaimerText
		{
			get
			{
				return this.disclaimerText;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.SetEncryptionConfigurationRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="imageBase64">The base64 encoding of the image</param>
		/// <param name="emailText">The email text</param>
		/// <param name="portalText">The portal text</param>
		/// <param name="disclaimerText">The disclaimer text</param>
		// Token: 0x06000F33 RID: 3891 RVA: 0x0002D888 File Offset: 0x0002C888
		internal SetEncryptionConfigurationRequest(ExchangeService service, string imageBase64, string emailText, string portalText, string disclaimerText)
			: base(service)
		{
			this.emailText = emailText;
			this.portalText = portalText;
			this.imageBase64 = imageBase64;
			this.disclaimerText = disclaimerText;
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000F34 RID: 3892 RVA: 0x0002D8AF File Offset: 0x0002C8AF
		internal override string GetXmlElementName()
		{
			return "SetEncryptionConfiguration";
		}

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000F35 RID: 3893 RVA: 0x0002D8B8 File Offset: 0x0002C8B8
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			writer.WriteElementValue(XmlNamespace.Messages, "ImageBase64", this.ImageBase64);
			writer.WriteElementValue(XmlNamespace.Messages, "EmailText", this.EmailText);
			writer.WriteElementValue(XmlNamespace.Messages, "PortalText", this.PortalText);
			writer.WriteElementValue(XmlNamespace.Messages, "DisclaimerText", this.disclaimerText);
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000F36 RID: 3894 RVA: 0x0002D90D File Offset: 0x0002C90D
		internal override string GetResponseXmlElementName()
		{
			return "SetEncryptionConfigurationResponse";
		}

		/// <summary>
		/// Parses the response.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <returns>Response object.</returns>
		// Token: 0x06000F37 RID: 3895 RVA: 0x0002D914 File Offset: 0x0002C914
		internal override object ParseResponse(EwsServiceXmlReader reader)
		{
			SetEncryptionConfigurationResponse setEncryptionConfigurationResponse = new SetEncryptionConfigurationResponse();
			setEncryptionConfigurationResponse.LoadFromXml(reader, this.GetResponseXmlElementName());
			return setEncryptionConfigurationResponse;
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000F38 RID: 3896 RVA: 0x0002D935 File Offset: 0x0002C935
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2013;
		}

		/// <summary>
		/// Executes this request.
		/// </summary>
		/// <returns>Service response.</returns>
		// Token: 0x06000F39 RID: 3897 RVA: 0x0002D938 File Offset: 0x0002C938
		internal ServiceResponse Execute()
		{
			SetEncryptionConfigurationResponse setEncryptionConfigurationResponse = (SetEncryptionConfigurationResponse)base.InternalExecute();
			setEncryptionConfigurationResponse.ThrowIfNecessary();
			return setEncryptionConfigurationResponse;
		}

		/// <summary>
		/// The base64 encoding of the image
		/// </summary>
		// Token: 0x04000958 RID: 2392
		private readonly string imageBase64;

		/// <summary>
		/// The email text
		/// </summary>
		// Token: 0x04000959 RID: 2393
		private readonly string emailText;

		/// <summary>
		/// The portal text
		/// </summary>
		// Token: 0x0400095A RID: 2394
		private readonly string portalText;

		/// <summary>
		/// The disclaimer text
		/// </summary>
		// Token: 0x0400095B RID: 2395
		private readonly string disclaimerText;
	}
}
