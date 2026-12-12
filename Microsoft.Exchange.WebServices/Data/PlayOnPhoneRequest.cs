using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a PlayOnPhone request.
	/// </summary>
	// Token: 0x02000134 RID: 308
	internal sealed class PlayOnPhoneRequest : SimpleServiceRequestBase, IJsonSerializable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.PlayOnPhoneRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		// Token: 0x06000EE6 RID: 3814 RVA: 0x0002CD1D File Offset: 0x0002BD1D
		internal PlayOnPhoneRequest(ExchangeService service)
			: base(service)
		{
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000EE7 RID: 3815 RVA: 0x0002CD26 File Offset: 0x0002BD26
		internal override string GetXmlElementName()
		{
			return "PlayOnPhone";
		}

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000EE8 RID: 3816 RVA: 0x0002CD2D File Offset: 0x0002BD2D
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			this.itemId.WriteToXml(writer, XmlNamespace.Messages, "ItemId");
			writer.WriteElementValue(XmlNamespace.Messages, "DialString", this.dialString);
		}

		/// <summary>
		/// Creates a JSON representation of this object.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x06000EE9 RID: 3817 RVA: 0x0002CD54 File Offset: 0x0002BD54
		object IJsonSerializable.ToJson(ExchangeService service)
		{
			return new JsonObject
			{
				{
					"ItemId",
					this.ItemId.InternalToJson(service)
				},
				{ "DialString", this.dialString }
			};
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000EEA RID: 3818 RVA: 0x0002CD90 File Offset: 0x0002BD90
		internal override string GetResponseXmlElementName()
		{
			return "PlayOnPhoneResponse";
		}

		/// <summary>
		/// Parses the response.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <returns>Response object.</returns>
		// Token: 0x06000EEB RID: 3819 RVA: 0x0002CD98 File Offset: 0x0002BD98
		internal override object ParseResponse(EwsServiceXmlReader reader)
		{
			PlayOnPhoneResponse playOnPhoneResponse = new PlayOnPhoneResponse(base.Service);
			playOnPhoneResponse.LoadFromXml(reader, "PlayOnPhoneResponse");
			return playOnPhoneResponse;
		}

		/// <summary>
		/// Parses the response.
		/// </summary>
		/// <param name="jsonBody">The json body.</param>
		/// <returns>Response object.</returns>
		// Token: 0x06000EEC RID: 3820 RVA: 0x0002CDC0 File Offset: 0x0002BDC0
		internal override object ParseResponse(JsonObject jsonBody)
		{
			PlayOnPhoneResponse playOnPhoneResponse = new PlayOnPhoneResponse(base.Service);
			playOnPhoneResponse.LoadFromJson(jsonBody, base.Service);
			return playOnPhoneResponse;
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000EED RID: 3821 RVA: 0x0002CDE7 File Offset: 0x0002BDE7
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2010;
		}

		/// <summary>
		/// Executes this request.
		/// </summary>
		/// <returns>Service response.</returns>
		// Token: 0x06000EEE RID: 3822 RVA: 0x0002CDEC File Offset: 0x0002BDEC
		internal PlayOnPhoneResponse Execute()
		{
			PlayOnPhoneResponse playOnPhoneResponse = (PlayOnPhoneResponse)base.InternalExecute();
			playOnPhoneResponse.ThrowIfNecessary();
			return playOnPhoneResponse;
		}

		/// <summary>
		/// Gets or sets the item id of the message to play.
		/// </summary>
		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000EEF RID: 3823 RVA: 0x0002CE0C File Offset: 0x0002BE0C
		// (set) Token: 0x06000EF0 RID: 3824 RVA: 0x0002CE14 File Offset: 0x0002BE14
		internal ItemId ItemId
		{
			get
			{
				return this.itemId;
			}
			set
			{
				this.itemId = value;
			}
		}

		/// <summary>
		/// Gets or sets the dial string.
		/// </summary>
		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x0002CE1D File Offset: 0x0002BE1D
		// (set) Token: 0x06000EF2 RID: 3826 RVA: 0x0002CE25 File Offset: 0x0002BE25
		internal string DialString
		{
			get
			{
				return this.dialString;
			}
			set
			{
				this.dialString = value;
			}
		}

		// Token: 0x04000948 RID: 2376
		private ItemId itemId;

		// Token: 0x04000949 RID: 2377
		private string dialString;
	}
}
