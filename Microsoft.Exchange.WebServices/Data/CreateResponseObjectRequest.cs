using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a CreateItem request for a response object.
	/// </summary>
	// Token: 0x020000F7 RID: 247
	internal sealed class CreateResponseObjectRequest : CreateItemRequestBase<ServiceObject, CreateResponseObjectResponse>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.CreateResponseObjectRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="errorHandlingMode"> Indicates how errors should be handled.</param>
		// Token: 0x06000C6E RID: 3182 RVA: 0x00029027 File Offset: 0x00028027
		internal CreateResponseObjectRequest(ExchangeService service, ServiceErrorHandling errorHandlingMode)
			: base(service, errorHandlingMode)
		{
		}

		/// <summary>
		/// Creates the service response.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="responseIndex">Index of the response.</param>
		/// <returns>Service object.</returns>
		// Token: 0x06000C6F RID: 3183 RVA: 0x00029031 File Offset: 0x00028031
		internal override CreateResponseObjectResponse CreateServiceResponse(ExchangeService service, int responseIndex)
		{
			return new CreateResponseObjectResponse();
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000C70 RID: 3184 RVA: 0x00029038 File Offset: 0x00028038
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}
	}
}
