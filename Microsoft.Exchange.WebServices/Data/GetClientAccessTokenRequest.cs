using System;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a GetClientAccessToken request.
	/// </summary>
	// Token: 0x02000109 RID: 265
	internal sealed class GetClientAccessTokenRequest : MultiResponseServiceRequest<GetClientAccessTokenResponse>, IJsonSerializable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.GetClientAccessTokenRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="errorHandlingMode"> Indicates how errors should be handled.</param>
		// Token: 0x06000D38 RID: 3384 RVA: 0x0002A5D6 File Offset: 0x000295D6
		internal GetClientAccessTokenRequest(ExchangeService service, ServiceErrorHandling errorHandlingMode)
			: base(service, errorHandlingMode)
		{
		}

		/// <summary>
		/// Creates the service response.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="responseIndex">Index of the response.</param>
		/// <returns>Response object.</returns>
		// Token: 0x06000D39 RID: 3385 RVA: 0x0002A5E0 File Offset: 0x000295E0
		internal override GetClientAccessTokenResponse CreateServiceResponse(ExchangeService service, int responseIndex)
		{
			return new GetClientAccessTokenResponse(this.TokenRequests[responseIndex].Id, this.TokenRequests[responseIndex].TokenType);
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000D3A RID: 3386 RVA: 0x0002A601 File Offset: 0x00029601
		internal override string GetXmlElementName()
		{
			return "GetClientAccessToken";
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>Xml element name.</returns>
		// Token: 0x06000D3B RID: 3387 RVA: 0x0002A608 File Offset: 0x00029608
		internal override string GetResponseXmlElementName()
		{
			return "GetClientAccessTokenResponse";
		}

		/// <summary>
		/// Gets the name of the response message XML element.
		/// </summary>
		/// <returns>Xml element name.</returns>
		// Token: 0x06000D3C RID: 3388 RVA: 0x0002A60F File Offset: 0x0002960F
		internal override string GetResponseMessageXmlElementName()
		{
			return "GetClientAccessTokenResponseMessage";
		}

		/// <summary>
		/// Gets the expected response message count.
		/// </summary>
		/// <returns>Number of items in response.</returns>
		// Token: 0x06000D3D RID: 3389 RVA: 0x0002A616 File Offset: 0x00029616
		internal override int GetExpectedResponseMessageCount()
		{
			return this.TokenRequests.Length;
		}

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000D3E RID: 3390 RVA: 0x0002A620 File Offset: 0x00029620
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			writer.WriteStartElement(XmlNamespace.Messages, "TokenRequests");
			foreach (ClientAccessTokenRequest clientAccessTokenRequest in this.TokenRequests)
			{
				writer.WriteStartElement(XmlNamespace.Types, "TokenRequest");
				writer.WriteElementValue(XmlNamespace.Types, "Id", clientAccessTokenRequest.Id);
				writer.WriteElementValue(XmlNamespace.Types, "TokenType", clientAccessTokenRequest.TokenType);
				if (!string.IsNullOrEmpty(clientAccessTokenRequest.Scope))
				{
					writer.WriteElementValue(XmlNamespace.Types, "Scope", clientAccessTokenRequest.Scope);
				}
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
		}

		/// <summary>
		/// Creates a JSON representation of this object.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x06000D3F RID: 3391 RVA: 0x0002A6B4 File Offset: 0x000296B4
		object IJsonSerializable.ToJson(ExchangeService service)
		{
			List<object> list = new List<object>();
			foreach (ClientAccessTokenRequest clientAccessTokenRequest in this.TokenRequests)
			{
				JsonObject jsonObject = new JsonObject();
				jsonObject.AddTypeParameter("TokenRequest");
				jsonObject.Add("Id", clientAccessTokenRequest.Id);
				jsonObject.Add("TokenType", clientAccessTokenRequest.TokenType);
				if (!string.IsNullOrEmpty(clientAccessTokenRequest.Scope))
				{
					jsonObject.Add("Scope", clientAccessTokenRequest.Scope);
				}
				list.Add(jsonObject);
			}
			return new JsonObject { 
			{
				"TokenRequests",
				list.ToArray()
			} };
		}

		/// <summary>
		/// Validate request.
		/// </summary>
		// Token: 0x06000D40 RID: 3392 RVA: 0x0002A75D File Offset: 0x0002975D
		internal override void Validate()
		{
			base.Validate();
			if (this.TokenRequests == null || this.TokenRequests.Length == 0)
			{
				throw new ServiceValidationException(Strings.HoldIdParameterIsNotSpecified);
			}
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000D41 RID: 3393 RVA: 0x0002A787 File Offset: 0x00029787
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2013;
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000D42 RID: 3394 RVA: 0x0002A78A File Offset: 0x0002978A
		// (set) Token: 0x06000D43 RID: 3395 RVA: 0x0002A792 File Offset: 0x00029792
		internal ClientAccessTokenRequest[] TokenRequests { get; set; }
	}
}
