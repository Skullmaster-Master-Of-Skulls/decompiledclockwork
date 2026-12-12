using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a FindFolder request.
	/// </summary>
	// Token: 0x02000106 RID: 262
	internal sealed class FindFolderRequest : FindRequest<FindFolderResponse>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.FindFolderRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="errorHandlingMode"> Indicates how errors should be handled.</param>
		// Token: 0x06000D17 RID: 3351 RVA: 0x0002A126 File Offset: 0x00029126
		internal FindFolderRequest(ExchangeService service, ServiceErrorHandling errorHandlingMode)
			: base(service, errorHandlingMode)
		{
		}

		/// <summary>
		/// Creates the service response.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="responseIndex">Index of the response.</param>
		/// <returns>Service response.</returns>
		// Token: 0x06000D18 RID: 3352 RVA: 0x0002A130 File Offset: 0x00029130
		internal override FindFolderResponse CreateServiceResponse(ExchangeService service, int responseIndex)
		{
			return new FindFolderResponse(base.View.GetPropertySetOrDefault());
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000D19 RID: 3353 RVA: 0x0002A142 File Offset: 0x00029142
		internal override string GetXmlElementName()
		{
			return "FindFolder";
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000D1A RID: 3354 RVA: 0x0002A149 File Offset: 0x00029149
		internal override string GetResponseXmlElementName()
		{
			return "FindFolderResponse";
		}

		/// <summary>
		/// Gets the name of the response message XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000D1B RID: 3355 RVA: 0x0002A150 File Offset: 0x00029150
		internal override string GetResponseMessageXmlElementName()
		{
			return "FindFolderResponseMessage";
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000D1C RID: 3356 RVA: 0x0002A157 File Offset: 0x00029157
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}
	}
}
