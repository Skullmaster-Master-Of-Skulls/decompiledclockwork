using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a GetFolder request specialized to return ServiceResponse.
	/// </summary>
	// Token: 0x02000115 RID: 277
	internal sealed class GetFolderRequestForLoad : GetFolderRequestBase<ServiceResponse>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.GetFolderRequestForLoad" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="errorHandlingMode"> Indicates how errors should be handled.</param>
		// Token: 0x06000DBC RID: 3516 RVA: 0x0002B2FE File Offset: 0x0002A2FE
		internal GetFolderRequestForLoad(ExchangeService service, ServiceErrorHandling errorHandlingMode)
			: base(service, errorHandlingMode)
		{
		}

		/// <summary>
		/// Creates the service response.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="responseIndex">Index of the response.</param>
		/// <returns>Service response.</returns>
		// Token: 0x06000DBD RID: 3517 RVA: 0x0002B308 File Offset: 0x0002A308
		internal override ServiceResponse CreateServiceResponse(ExchangeService service, int responseIndex)
		{
			return new GetFolderResponse(base.FolderIds[responseIndex].GetFolder(), base.PropertySet);
		}
	}
}
