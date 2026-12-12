using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a MoveItem request.
	/// </summary>
	// Token: 0x02000131 RID: 305
	internal class MoveItemRequest : MoveCopyItemRequest<MoveCopyItemResponse>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.MoveItemRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="errorHandlingMode"> Indicates how errors should be handled.</param>
		// Token: 0x06000EC2 RID: 3778 RVA: 0x0002C975 File Offset: 0x0002B975
		internal MoveItemRequest(ExchangeService service, ServiceErrorHandling errorHandlingMode)
			: base(service, errorHandlingMode)
		{
		}

		/// <summary>
		/// Creates the service response.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="responseIndex">Index of the response.</param>
		/// <returns>Service response.</returns>
		// Token: 0x06000EC3 RID: 3779 RVA: 0x0002C97F File Offset: 0x0002B97F
		internal override MoveCopyItemResponse CreateServiceResponse(ExchangeService service, int responseIndex)
		{
			return new MoveCopyItemResponse();
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000EC4 RID: 3780 RVA: 0x0002C986 File Offset: 0x0002B986
		internal override string GetXmlElementName()
		{
			return "MoveItem";
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000EC5 RID: 3781 RVA: 0x0002C98D File Offset: 0x0002B98D
		internal override string GetResponseXmlElementName()
		{
			return "MoveItemResponse";
		}

		/// <summary>
		/// Gets the name of the response message XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000EC6 RID: 3782 RVA: 0x0002C994 File Offset: 0x0002B994
		internal override string GetResponseMessageXmlElementName()
		{
			return "MoveItemResponseMessage";
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000EC7 RID: 3783 RVA: 0x0002C99B File Offset: 0x0002B99B
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}
	}
}
