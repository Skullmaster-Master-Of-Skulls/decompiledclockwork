using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a GetItem request.
	/// </summary>
	// Token: 0x02000119 RID: 281
	internal sealed class GetItemRequest : GetItemRequestBase<GetItemResponse>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.GetItemRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="errorHandlingMode"> Indicates how errors should be handled.</param>
		// Token: 0x06000DDE RID: 3550 RVA: 0x0002B50F File Offset: 0x0002A50F
		internal GetItemRequest(ExchangeService service, ServiceErrorHandling errorHandlingMode)
			: base(service, errorHandlingMode)
		{
		}

		/// <summary>
		/// Creates the service response.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="responseIndex">Index of the response.</param>
		/// <returns>Service response.</returns>
		// Token: 0x06000DDF RID: 3551 RVA: 0x0002B519 File Offset: 0x0002A519
		internal override GetItemResponse CreateServiceResponse(ExchangeService service, int responseIndex)
		{
			return new GetItemResponse(base.ItemIds[responseIndex], base.PropertySet);
		}
	}
}
