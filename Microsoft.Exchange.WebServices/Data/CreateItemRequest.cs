using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a CreateItem request.
	/// </summary>
	// Token: 0x020000F6 RID: 246
	internal sealed class CreateItemRequest : CreateItemRequestBase<Item, ServiceResponse>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.CreateItemRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="errorHandlingMode"> Indicates how errors should be handled.</param>
		// Token: 0x06000C6A RID: 3178 RVA: 0x00028FAC File Offset: 0x00027FAC
		internal CreateItemRequest(ExchangeService service, ServiceErrorHandling errorHandlingMode)
			: base(service, errorHandlingMode)
		{
		}

		/// <summary>
		/// Creates the service response.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="responseIndex">Index of the response.</param>
		/// <returns>Service response.</returns>
		// Token: 0x06000C6B RID: 3179 RVA: 0x00028FB6 File Offset: 0x00027FB6
		internal override ServiceResponse CreateServiceResponse(ExchangeService service, int responseIndex)
		{
			return new CreateItemResponse((Item)EwsUtilities.GetEnumeratedObjectAt(base.Items, responseIndex));
		}

		/// <summary>
		/// Validate request..
		/// </summary>
		// Token: 0x06000C6C RID: 3180 RVA: 0x00028FD0 File Offset: 0x00027FD0
		internal override void Validate()
		{
			base.Validate();
			foreach (Item item in base.Items)
			{
				item.Validate();
			}
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000C6D RID: 3181 RVA: 0x00029024 File Offset: 0x00028024
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}
	}
}
