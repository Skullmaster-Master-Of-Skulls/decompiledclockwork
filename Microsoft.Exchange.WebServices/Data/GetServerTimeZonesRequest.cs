using System;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a GetServerTimeZones request.
	/// </summary>
	// Token: 0x02000122 RID: 290
	internal class GetServerTimeZonesRequest : MultiResponseServiceRequest<GetServerTimeZonesResponse>
	{
		/// <summary>
		/// Validate request.
		/// </summary>
		// Token: 0x06000E32 RID: 3634 RVA: 0x0002BB6E File Offset: 0x0002AB6E
		internal override void Validate()
		{
			base.Validate();
			if (this.ids != null)
			{
				EwsUtilities.ValidateParamCollection(this.ids, "Ids");
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.GetServerTimeZonesRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		// Token: 0x06000E33 RID: 3635 RVA: 0x0002BB8E File Offset: 0x0002AB8E
		internal GetServerTimeZonesRequest(ExchangeService service)
			: base(service, ServiceErrorHandling.ThrowOnError)
		{
		}

		/// <summary>
		/// Creates the service response.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="responseIndex">Index of the response.</param>
		/// <returns>Service response.</returns>
		// Token: 0x06000E34 RID: 3636 RVA: 0x0002BB98 File Offset: 0x0002AB98
		internal override GetServerTimeZonesResponse CreateServiceResponse(ExchangeService service, int responseIndex)
		{
			return new GetServerTimeZonesResponse();
		}

		/// <summary>
		/// Gets the name of the response message XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000E35 RID: 3637 RVA: 0x0002BB9F File Offset: 0x0002AB9F
		internal override string GetResponseMessageXmlElementName()
		{
			return "GetServerTimeZonesResponseMessage";
		}

		/// <summary>
		/// Gets the expected response message count.
		/// </summary>
		/// <returns>Number of expected response messages.</returns>
		// Token: 0x06000E36 RID: 3638 RVA: 0x0002BBA6 File Offset: 0x0002ABA6
		internal override int GetExpectedResponseMessageCount()
		{
			return 1;
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000E37 RID: 3639 RVA: 0x0002BBA9 File Offset: 0x0002ABA9
		internal override string GetXmlElementName()
		{
			return "GetServerTimeZones";
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000E38 RID: 3640 RVA: 0x0002BBB0 File Offset: 0x0002ABB0
		internal override string GetResponseXmlElementName()
		{
			return "GetServerTimeZonesResponse";
		}

		/// <summary>
		/// Gets the minimum server version required to process this request.
		/// </summary>
		/// <returns>Exchange server version.</returns>
		// Token: 0x06000E39 RID: 3641 RVA: 0x0002BBB7 File Offset: 0x0002ABB7
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2010;
		}

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000E3A RID: 3642 RVA: 0x0002BBBC File Offset: 0x0002ABBC
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			if (this.Ids != null)
			{
				writer.WriteStartElement(XmlNamespace.Messages, "Ids");
				foreach (string text in this.ids)
				{
					writer.WriteElementValue(XmlNamespace.Types, "Id", text);
				}
				writer.WriteEndElement();
			}
		}

		/// <summary>
		/// Gets or sets the ids of the time zones that should be returned by the server.
		/// </summary>
		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x0002BC2C File Offset: 0x0002AC2C
		// (set) Token: 0x06000E3C RID: 3644 RVA: 0x0002BC34 File Offset: 0x0002AC34
		internal IEnumerable<string> Ids
		{
			get
			{
				return this.ids;
			}
			set
			{
				this.ids = value;
			}
		}

		// Token: 0x0400091A RID: 2330
		private IEnumerable<string> ids;
	}
}
