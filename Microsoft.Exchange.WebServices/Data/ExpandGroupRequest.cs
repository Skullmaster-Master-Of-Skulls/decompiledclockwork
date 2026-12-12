using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an ExpandGroup request.
	/// </summary>
	// Token: 0x02000103 RID: 259
	internal class ExpandGroupRequest : MultiResponseServiceRequest<ExpandGroupResponse>
	{
		/// <summary>
		/// Validate request.
		/// </summary>
		// Token: 0x06000CE7 RID: 3303 RVA: 0x0002995C File Offset: 0x0002895C
		internal override void Validate()
		{
			base.Validate();
			EwsUtilities.ValidateParam(this.EmailAddress, "EmailAddress");
		}

		/// <summary>
		/// Creates the service response.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="responseIndex">Index of the response.</param>
		/// <returns>Service response.</returns>
		// Token: 0x06000CE8 RID: 3304 RVA: 0x00029974 File Offset: 0x00028974
		internal override ExpandGroupResponse CreateServiceResponse(ExchangeService service, int responseIndex)
		{
			return new ExpandGroupResponse();
		}

		/// <summary>
		/// Gets the expected response message count.
		/// </summary>
		/// <returns>Number of expected response messages.</returns>
		// Token: 0x06000CE9 RID: 3305 RVA: 0x0002997B File Offset: 0x0002897B
		internal override int GetExpectedResponseMessageCount()
		{
			return 1;
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000CEA RID: 3306 RVA: 0x0002997E File Offset: 0x0002897E
		internal override string GetXmlElementName()
		{
			return "ExpandDL";
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000CEB RID: 3307 RVA: 0x00029985 File Offset: 0x00028985
		internal override string GetResponseXmlElementName()
		{
			return "ExpandDLResponse";
		}

		/// <summary>
		/// Gets the name of the response message XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000CEC RID: 3308 RVA: 0x0002998C File Offset: 0x0002898C
		internal override string GetResponseMessageXmlElementName()
		{
			return "ExpandDLResponseMessage";
		}

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000CED RID: 3309 RVA: 0x00029993 File Offset: 0x00028993
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			if (this.EmailAddress != null)
			{
				this.EmailAddress.WriteToXml(writer, XmlNamespace.Messages, "Mailbox");
			}
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000CEE RID: 3310 RVA: 0x000299AF File Offset: 0x000289AF
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ExpandGroupRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		// Token: 0x06000CEF RID: 3311 RVA: 0x000299B2 File Offset: 0x000289B2
		internal ExpandGroupRequest(ExchangeService service)
			: base(service, ServiceErrorHandling.ThrowOnError)
		{
		}

		/// <summary>
		/// Gets or sets the email address.
		/// </summary>
		/// <value>The email address.</value>
		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x000299BC File Offset: 0x000289BC
		// (set) Token: 0x06000CF1 RID: 3313 RVA: 0x000299C4 File Offset: 0x000289C4
		public EmailAddress EmailAddress
		{
			get
			{
				return this.emailAddress;
			}
			set
			{
				this.emailAddress = value;
			}
		}

		// Token: 0x040008E0 RID: 2272
		private EmailAddress emailAddress;
	}
}
