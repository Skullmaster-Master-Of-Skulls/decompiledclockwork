using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a GetHoldOnMailboxesRequest request.
	/// </summary>
	// Token: 0x02000116 RID: 278
	internal sealed class GetHoldOnMailboxesRequest : SimpleServiceRequestBase, IJsonSerializable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.GetHoldOnMailboxesRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		// Token: 0x06000DBE RID: 3518 RVA: 0x0002B326 File Offset: 0x0002A326
		internal GetHoldOnMailboxesRequest(ExchangeService service)
			: base(service)
		{
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000DBF RID: 3519 RVA: 0x0002B32F File Offset: 0x0002A32F
		internal override string GetResponseXmlElementName()
		{
			return "GetHoldOnMailboxesResponse";
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000DC0 RID: 3520 RVA: 0x0002B336 File Offset: 0x0002A336
		internal override string GetXmlElementName()
		{
			return "GetHoldOnMailboxes";
		}

		/// <summary>
		/// Validate request.
		/// </summary>
		// Token: 0x06000DC1 RID: 3521 RVA: 0x0002B33D File Offset: 0x0002A33D
		internal override void Validate()
		{
			base.Validate();
			if (string.IsNullOrEmpty(this.HoldId))
			{
				throw new ServiceValidationException(Strings.HoldIdParameterIsNotSpecified);
			}
		}

		/// <summary>
		/// Parses the response.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <returns>Response object.</returns>
		// Token: 0x06000DC2 RID: 3522 RVA: 0x0002B364 File Offset: 0x0002A364
		internal override object ParseResponse(EwsServiceXmlReader reader)
		{
			GetHoldOnMailboxesResponse getHoldOnMailboxesResponse = new GetHoldOnMailboxesResponse();
			getHoldOnMailboxesResponse.LoadFromXml(reader, this.GetResponseXmlElementName());
			return getHoldOnMailboxesResponse;
		}

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000DC3 RID: 3523 RVA: 0x0002B385 File Offset: 0x0002A385
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			writer.WriteElementValue(XmlNamespace.Messages, "HoldId", this.HoldId);
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000DC4 RID: 3524 RVA: 0x0002B399 File Offset: 0x0002A399
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2013;
		}

		/// <summary>
		/// Executes this request.
		/// </summary>
		/// <returns>Service response.</returns>
		// Token: 0x06000DC5 RID: 3525 RVA: 0x0002B39C File Offset: 0x0002A39C
		internal GetHoldOnMailboxesResponse Execute()
		{
			return (GetHoldOnMailboxesResponse)base.InternalExecute();
		}

		/// <summary>
		/// Creates a JSON representation of this object.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x06000DC6 RID: 3526 RVA: 0x0002B3B8 File Offset: 0x0002A3B8
		object IJsonSerializable.ToJson(ExchangeService service)
		{
			return new JsonObject();
		}

		/// <summary>
		/// Hold id
		/// </summary>
		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x0002B3CC File Offset: 0x0002A3CC
		// (set) Token: 0x06000DC8 RID: 3528 RVA: 0x0002B3D4 File Offset: 0x0002A3D4
		public string HoldId { get; set; }
	}
}
