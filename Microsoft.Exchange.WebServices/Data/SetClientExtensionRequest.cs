using System;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a SetClientExtension request.
	/// </summary>
	// Token: 0x02000138 RID: 312
	internal sealed class SetClientExtensionRequest : MultiResponseServiceRequest<ServiceResponse>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.SetClientExtensionRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="actions">List of actions to execute.</param>
		// Token: 0x06000F26 RID: 3878 RVA: 0x0002D7A7 File Offset: 0x0002C7A7
		internal SetClientExtensionRequest(ExchangeService service, List<SetClientExtensionAction> actions)
			: base(service, ServiceErrorHandling.ThrowOnError)
		{
			this.actions = actions;
		}

		/// <summary>
		/// Validate request.
		/// </summary>
		// Token: 0x06000F27 RID: 3879 RVA: 0x0002D7B8 File Offset: 0x0002C7B8
		internal override void Validate()
		{
			base.Validate();
			EwsUtilities.ValidateParam(this.actions, "actions");
		}

		/// <summary>
		/// Creates the service response.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="responseIndex">Index of the response.</param>
		/// <returns>Service response.</returns>
		// Token: 0x06000F28 RID: 3880 RVA: 0x0002D7D0 File Offset: 0x0002C7D0
		internal override ServiceResponse CreateServiceResponse(ExchangeService service, int responseIndex)
		{
			return new ServiceResponse();
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000F29 RID: 3881 RVA: 0x0002D7D7 File Offset: 0x0002C7D7
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2013;
		}

		/// <summary>
		/// Gets the expected response message count.
		/// </summary>
		/// <returns>Number of expected response messages.</returns>
		// Token: 0x06000F2A RID: 3882 RVA: 0x0002D7DA File Offset: 0x0002C7DA
		internal override int GetExpectedResponseMessageCount()
		{
			return this.actions.Count;
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000F2B RID: 3883 RVA: 0x0002D7E7 File Offset: 0x0002C7E7
		internal override string GetXmlElementName()
		{
			return "SetClientExtension";
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000F2C RID: 3884 RVA: 0x0002D7EE File Offset: 0x0002C7EE
		internal override string GetResponseXmlElementName()
		{
			return "SetClientExtensionResponse";
		}

		/// <summary>
		/// Gets the name of the response message XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000F2D RID: 3885 RVA: 0x0002D7F5 File Offset: 0x0002C7F5
		internal override string GetResponseMessageXmlElementName()
		{
			return "SetClientExtensionResponseMessage";
		}

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000F2E RID: 3886 RVA: 0x0002D7FC File Offset: 0x0002C7FC
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			writer.WriteStartElement(XmlNamespace.Messages, "Actions");
			foreach (SetClientExtensionAction setClientExtensionAction in this.actions)
			{
				setClientExtensionAction.WriteToXml(writer, "Action");
			}
			writer.WriteEndElement();
		}

		/// <summary>
		/// Set action such as install, uninstall and configure. 
		/// </summary>
		// Token: 0x04000957 RID: 2391
		private readonly List<SetClientExtensionAction> actions;
	}
}
