using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a FindItem request.
	/// </summary>
	/// <typeparam name="TItem">The type of the item.</typeparam>
	// Token: 0x02000107 RID: 263
	internal sealed class FindItemRequest<TItem> : FindRequest<FindItemResponse<TItem>> where TItem : Item
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.FindItemRequest`1" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="errorHandlingMode"> Indicates how errors should be handled.</param>
		// Token: 0x06000D1D RID: 3357 RVA: 0x0002A15A File Offset: 0x0002915A
		internal FindItemRequest(ExchangeService service, ServiceErrorHandling errorHandlingMode)
			: base(service, errorHandlingMode)
		{
		}

		/// <summary>
		/// Gets the group by clause.
		/// </summary>
		/// <returns>The group by clause, null if the request does not have or support grouping.</returns>
		// Token: 0x06000D1E RID: 3358 RVA: 0x0002A164 File Offset: 0x00029164
		internal override Grouping GetGroupBy()
		{
			return this.GroupBy;
		}

		/// <summary>
		/// Creates the service response.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="responseIndex">Index of the response.</param>
		/// <returns>Service response.</returns>
		// Token: 0x06000D1F RID: 3359 RVA: 0x0002A16C File Offset: 0x0002916C
		internal override FindItemResponse<TItem> CreateServiceResponse(ExchangeService service, int responseIndex)
		{
			return new FindItemResponse<TItem>(this.GroupBy != null, base.View.GetPropertySetOrDefault());
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000D20 RID: 3360 RVA: 0x0002A18A File Offset: 0x0002918A
		internal override string GetXmlElementName()
		{
			return "FindItem";
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000D21 RID: 3361 RVA: 0x0002A191 File Offset: 0x00029191
		internal override string GetResponseXmlElementName()
		{
			return "FindItemResponse";
		}

		/// <summary>
		/// Gets the name of the response message XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000D22 RID: 3362 RVA: 0x0002A198 File Offset: 0x00029198
		internal override string GetResponseMessageXmlElementName()
		{
			return "FindItemResponseMessage";
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000D23 RID: 3363 RVA: 0x0002A19F File Offset: 0x0002919F
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// Gets or sets the group by.
		/// </summary>
		/// <value>The group by.</value>
		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000D24 RID: 3364 RVA: 0x0002A1A2 File Offset: 0x000291A2
		// (set) Token: 0x06000D25 RID: 3365 RVA: 0x0002A1AA File Offset: 0x000291AA
		public Grouping GroupBy
		{
			get
			{
				return this.groupBy;
			}
			set
			{
				this.groupBy = value;
			}
		}

		// Token: 0x040008EB RID: 2283
		private Grouping groupBy;
	}
}
