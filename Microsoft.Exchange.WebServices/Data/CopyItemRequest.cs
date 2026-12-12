using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a CopyItem request.
	/// </summary>
	// Token: 0x020000F1 RID: 241
	internal class CopyItemRequest : MoveCopyItemRequest<MoveCopyItemResponse>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.CopyItemRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="errorHandlingMode"> Indicates how errors should be handled.</param>
		// Token: 0x06000C2F RID: 3119 RVA: 0x00028953 File Offset: 0x00027953
		internal CopyItemRequest(ExchangeService service, ServiceErrorHandling errorHandlingMode)
			: base(service, errorHandlingMode)
		{
		}

		/// <summary>
		/// Creates the service response.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="responseIndex">Index of the response.</param>
		/// <returns>Service response.</returns>
		// Token: 0x06000C30 RID: 3120 RVA: 0x0002895D File Offset: 0x0002795D
		internal override MoveCopyItemResponse CreateServiceResponse(ExchangeService service, int responseIndex)
		{
			return new MoveCopyItemResponse();
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000C31 RID: 3121 RVA: 0x00028964 File Offset: 0x00027964
		internal override string GetXmlElementName()
		{
			return "CopyItem";
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000C32 RID: 3122 RVA: 0x0002896B File Offset: 0x0002796B
		internal override string GetResponseXmlElementName()
		{
			return "CopyItemResponse";
		}

		/// <summary>
		/// Gets the name of the response message XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000C33 RID: 3123 RVA: 0x00028972 File Offset: 0x00027972
		internal override string GetResponseMessageXmlElementName()
		{
			return "CopyItemResponseMessage";
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000C34 RID: 3124 RVA: 0x00028979 File Offset: 0x00027979
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}
	}
}
