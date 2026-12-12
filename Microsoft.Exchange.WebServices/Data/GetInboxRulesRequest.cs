using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a GetInboxRules request.
	/// </summary>
	// Token: 0x02000117 RID: 279
	internal sealed class GetInboxRulesRequest : SimpleServiceRequestBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.GetInboxRulesRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		// Token: 0x06000DC9 RID: 3529 RVA: 0x0002B3DD File Offset: 0x0002A3DD
		internal GetInboxRulesRequest(ExchangeService service)
			: base(service)
		{
		}

		/// <summary>
		/// Gets or sets the address of the mailbox from which to get the inbox rules.
		/// </summary>
		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x0002B3E6 File Offset: 0x0002A3E6
		// (set) Token: 0x06000DCB RID: 3531 RVA: 0x0002B3EE File Offset: 0x0002A3EE
		internal string MailboxSmtpAddress
		{
			get
			{
				return this.mailboxSmtpAddress;
			}
			set
			{
				this.mailboxSmtpAddress = value;
			}
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000DCC RID: 3532 RVA: 0x0002B3F7 File Offset: 0x0002A3F7
		internal override string GetXmlElementName()
		{
			return "GetInboxRules";
		}

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000DCD RID: 3533 RVA: 0x0002B3FE File Offset: 0x0002A3FE
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			if (!string.IsNullOrEmpty(this.mailboxSmtpAddress))
			{
				writer.WriteElementValue(XmlNamespace.Messages, "MailboxSmtpAddress", this.mailboxSmtpAddress);
			}
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000DCE RID: 3534 RVA: 0x0002B41F File Offset: 0x0002A41F
		internal override string GetResponseXmlElementName()
		{
			return "GetInboxRulesResponse";
		}

		/// <summary>
		/// Parses the response.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <returns>Response object.</returns>
		// Token: 0x06000DCF RID: 3535 RVA: 0x0002B428 File Offset: 0x0002A428
		internal override object ParseResponse(EwsServiceXmlReader reader)
		{
			GetInboxRulesResponse getInboxRulesResponse = new GetInboxRulesResponse();
			getInboxRulesResponse.LoadFromXml(reader, "GetInboxRulesResponse");
			return getInboxRulesResponse;
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000DD0 RID: 3536 RVA: 0x0002B448 File Offset: 0x0002A448
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2010_SP1;
		}

		/// <summary>
		/// Executes this request.
		/// </summary>
		/// <returns>Service response.</returns>
		// Token: 0x06000DD1 RID: 3537 RVA: 0x0002B44C File Offset: 0x0002A44C
		internal GetInboxRulesResponse Execute()
		{
			GetInboxRulesResponse getInboxRulesResponse = (GetInboxRulesResponse)base.InternalExecute();
			getInboxRulesResponse.ThrowIfNecessary();
			return getInboxRulesResponse;
		}

		/// <summary>
		/// The smtp address of the mailbox from which to get the inbox rules.
		/// </summary>
		// Token: 0x0400090C RID: 2316
		private string mailboxSmtpAddress;
	}
}
