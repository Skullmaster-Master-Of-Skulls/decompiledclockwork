using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a UnpinTeamMailbox request.
	/// </summary>
	// Token: 0x02000144 RID: 324
	internal sealed class UnpinTeamMailboxRequest : SimpleServiceRequestBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.UnpinTeamMailboxRequest" /> class.
		/// </summary>
		/// <param name="service">The service</param>
		/// <param name="emailAddress">TeamMailbox email address</param>
		// Token: 0x06000FC2 RID: 4034 RVA: 0x0002E70D File Offset: 0x0002D70D
		public UnpinTeamMailboxRequest(ExchangeService service, EmailAddress emailAddress)
			: base(service)
		{
			if (emailAddress == null)
			{
				throw new ArgumentNullException("emailAddress");
			}
			this.emailAddress = emailAddress;
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000FC3 RID: 4035 RVA: 0x0002E72B File Offset: 0x0002D72B
		internal override string GetXmlElementName()
		{
			return "UnpinTeamMailbox";
		}

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000FC4 RID: 4036 RVA: 0x0002E732 File Offset: 0x0002D732
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			this.emailAddress.WriteToXml(writer, XmlNamespace.Messages, "EmailAddress");
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000FC5 RID: 4037 RVA: 0x0002E746 File Offset: 0x0002D746
		internal override string GetResponseXmlElementName()
		{
			return "UnpinTeamMailboxResponse";
		}

		/// <summary>
		/// Parses the response.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <returns>Response object.</returns>
		// Token: 0x06000FC6 RID: 4038 RVA: 0x0002E750 File Offset: 0x0002D750
		internal override object ParseResponse(EwsServiceXmlReader reader)
		{
			ServiceResponse serviceResponse = new ServiceResponse();
			serviceResponse.LoadFromXml(reader, this.GetResponseXmlElementName());
			return serviceResponse;
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000FC7 RID: 4039 RVA: 0x0002E771 File Offset: 0x0002D771
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2013;
		}

		/// <summary>
		/// Executes this request.
		/// </summary>
		/// <returns>Service response.</returns>
		// Token: 0x06000FC8 RID: 4040 RVA: 0x0002E774 File Offset: 0x0002D774
		internal ServiceResponse Execute()
		{
			ServiceResponse serviceResponse = (ServiceResponse)base.InternalExecute();
			serviceResponse.ThrowIfNecessary();
			return serviceResponse;
		}

		/// <summary>
		/// TeamMailbox email address
		/// </summary>
		// Token: 0x0400097A RID: 2426
		private readonly EmailAddress emailAddress;
	}
}
