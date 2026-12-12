using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a GetDiscoverySearchConfigurationRequest.
	/// </summary>
	// Token: 0x02000110 RID: 272
	internal sealed class GetDiscoverySearchConfigurationRequest : SimpleServiceRequestBase, IJsonSerializable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.GetDiscoverySearchConfigurationRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		// Token: 0x06000D8B RID: 3467 RVA: 0x0002AFCA File Offset: 0x00029FCA
		internal GetDiscoverySearchConfigurationRequest(ExchangeService service)
			: base(service)
		{
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000D8C RID: 3468 RVA: 0x0002AFD3 File Offset: 0x00029FD3
		internal override string GetResponseXmlElementName()
		{
			return "GetDiscoverySearchConfigurationResponse";
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000D8D RID: 3469 RVA: 0x0002AFDA File Offset: 0x00029FDA
		internal override string GetXmlElementName()
		{
			return "GetDiscoverySearchConfiguration";
		}

		/// <summary>
		/// Parses the response.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <returns>Response object.</returns>
		// Token: 0x06000D8E RID: 3470 RVA: 0x0002AFE4 File Offset: 0x00029FE4
		internal override object ParseResponse(EwsServiceXmlReader reader)
		{
			GetDiscoverySearchConfigurationResponse getDiscoverySearchConfigurationResponse = new GetDiscoverySearchConfigurationResponse();
			getDiscoverySearchConfigurationResponse.LoadFromXml(reader, this.GetResponseXmlElementName());
			return getDiscoverySearchConfigurationResponse;
		}

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000D8F RID: 3471 RVA: 0x0002B008 File Offset: 0x0002A008
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			writer.WriteElementValue(XmlNamespace.Messages, "SearchId", this.SearchId ?? string.Empty);
			writer.WriteElementValue(XmlNamespace.Messages, "ExpandGroupMembership", this.ExpandGroupMembership.ToString().ToLower());
			writer.WriteElementValue(XmlNamespace.Messages, "InPlaceHoldConfigurationOnly", this.InPlaceHoldConfigurationOnly.ToString().ToLower());
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000D90 RID: 3472 RVA: 0x0002B06E File Offset: 0x0002A06E
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2013;
		}

		/// <summary>
		/// Executes this request.
		/// </summary>
		/// <returns>Service response.</returns>
		// Token: 0x06000D91 RID: 3473 RVA: 0x0002B074 File Offset: 0x0002A074
		internal GetDiscoverySearchConfigurationResponse Execute()
		{
			return (GetDiscoverySearchConfigurationResponse)base.InternalExecute();
		}

		/// <summary>
		/// Creates a JSON representation of this object.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x06000D92 RID: 3474 RVA: 0x0002B090 File Offset: 0x0002A090
		object IJsonSerializable.ToJson(ExchangeService service)
		{
			return new JsonObject();
		}

		/// <summary>
		/// Search Id
		/// </summary>
		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000D93 RID: 3475 RVA: 0x0002B0A4 File Offset: 0x0002A0A4
		// (set) Token: 0x06000D94 RID: 3476 RVA: 0x0002B0AC File Offset: 0x0002A0AC
		public string SearchId { get; set; }

		/// <summary>
		/// Expand group membership
		/// </summary>
		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x0002B0B5 File Offset: 0x0002A0B5
		// (set) Token: 0x06000D96 RID: 3478 RVA: 0x0002B0BD File Offset: 0x0002A0BD
		public bool ExpandGroupMembership { get; set; }

		/// <summary>
		/// In-Place hold configuration only
		/// </summary>
		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x0002B0C6 File Offset: 0x0002A0C6
		// (set) Token: 0x06000D98 RID: 3480 RVA: 0x0002B0CE File Offset: 0x0002A0CE
		public bool InPlaceHoldConfigurationOnly { get; set; }
	}
}
