using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a GetRooms request.
	/// </summary>
	// Token: 0x02000120 RID: 288
	internal sealed class GetRoomsRequest : SimpleServiceRequestBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.GetRoomsRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		// Token: 0x06000E1D RID: 3613 RVA: 0x0002BA14 File Offset: 0x0002AA14
		internal GetRoomsRequest(ExchangeService service)
			: base(service)
		{
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000E1E RID: 3614 RVA: 0x0002BA1D File Offset: 0x0002AA1D
		internal override string GetXmlElementName()
		{
			return "GetRooms";
		}

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000E1F RID: 3615 RVA: 0x0002BA24 File Offset: 0x0002AA24
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			this.RoomList.WriteToXml(writer, XmlNamespace.Messages, "RoomList");
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000E20 RID: 3616 RVA: 0x0002BA38 File Offset: 0x0002AA38
		internal override string GetResponseXmlElementName()
		{
			return "GetRoomsResponse";
		}

		/// <summary>
		/// Parses the response.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <returns>Response object.</returns>
		// Token: 0x06000E21 RID: 3617 RVA: 0x0002BA40 File Offset: 0x0002AA40
		internal override object ParseResponse(EwsServiceXmlReader reader)
		{
			GetRoomsResponse getRoomsResponse = new GetRoomsResponse();
			getRoomsResponse.LoadFromXml(reader, "GetRoomsResponse");
			return getRoomsResponse;
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000E22 RID: 3618 RVA: 0x0002BA60 File Offset: 0x0002AA60
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2010;
		}

		/// <summary>
		/// Executes this request.
		/// </summary>
		/// <returns>Service response.</returns>
		// Token: 0x06000E23 RID: 3619 RVA: 0x0002BA64 File Offset: 0x0002AA64
		internal GetRoomsResponse Execute()
		{
			GetRoomsResponse getRoomsResponse = (GetRoomsResponse)base.InternalExecute();
			getRoomsResponse.ThrowIfNecessary();
			return getRoomsResponse;
		}

		/// <summary>
		/// Gets or sets the room list to retrieve rooms from.
		/// </summary>
		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000E24 RID: 3620 RVA: 0x0002BA84 File Offset: 0x0002AA84
		// (set) Token: 0x06000E25 RID: 3621 RVA: 0x0002BA8C File Offset: 0x0002AA8C
		internal EmailAddress RoomList
		{
			get
			{
				return this.roomList;
			}
			set
			{
				this.roomList = value;
			}
		}

		// Token: 0x04000917 RID: 2327
		private EmailAddress roomList;
	}
}
