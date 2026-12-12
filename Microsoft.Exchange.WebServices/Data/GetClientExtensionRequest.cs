using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a GetClientExtension request.
	/// </summary>
	// Token: 0x0200010A RID: 266
	internal sealed class GetClientExtensionRequest : SimpleServiceRequestBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.GetClientExtensionRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="requestedExtensionIds">An array of requested extension IDs to return.</param>
		/// <param name="shouldReturnEnabledOnly">Whether enabled extension only should be returned, e.g. for user's
		/// OWA/Outlook activation scenario.</param>
		/// <param name="isUserScope">Whether it's called from admin or user scope</param>
		/// <param name="userId">Specifies optional (if called with user scope) user identity. This will allow to do proper
		/// filtering in cases where admin installs an extension for specific users only</param>
		/// <param name="userEnabledExtensionIds">Optional list of org extension IDs which user enabled. This is necessary for
		/// proper result filtering on the server end. E.g. if admin installed N extensions but didn't enable them, it does not
		/// make sense to return manifests for those which user never enabled either. Used only when asked
		/// for enabled extension only (activation scenario).</param>
		/// <param name="userDisabledExtensionIds">Optional list of org extension IDs which user disabled. This is necessary for
		/// proper result filtering on the server end. E.g. if admin installed N optional extensions and enabled them, it does
		/// not make sense to retrieve manifests for extensions which user disabled for him or herself. Used only when asked
		/// for enabled extension only (activation scenario).</param>
		/// <param name="isDebug">Whether it's called for debugging to retrieve org master table xml</param>
		// Token: 0x06000D44 RID: 3396 RVA: 0x0002A79B File Offset: 0x0002979B
		internal GetClientExtensionRequest(ExchangeService service, StringList requestedExtensionIds, bool shouldReturnEnabledOnly, bool isUserScope, string userId, StringList userEnabledExtensionIds, StringList userDisabledExtensionIds, bool isDebug)
			: base(service)
		{
			this.requestedExtensionIds = requestedExtensionIds;
			this.shouldReturnEnabledOnly = shouldReturnEnabledOnly;
			this.isUserScope = isUserScope;
			this.userId = userId;
			this.userEnabledExtensionIds = userEnabledExtensionIds;
			this.userDisabledExtensionIds = userDisabledExtensionIds;
			this.isDebug = isDebug;
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000D45 RID: 3397 RVA: 0x0002A7DA File Offset: 0x000297DA
		internal override string GetXmlElementName()
		{
			return "GetClientExtension";
		}

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000D46 RID: 3398 RVA: 0x0002A7E4 File Offset: 0x000297E4
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			if (this.requestedExtensionIds != null && this.requestedExtensionIds.Count > 0)
			{
				writer.WriteStartElement(XmlNamespace.Messages, "RequestedExtensionIds");
				this.requestedExtensionIds.WriteElementsToXml(writer);
				writer.WriteEndElement();
			}
			if (this.isUserScope)
			{
				writer.WriteStartElement(XmlNamespace.Messages, "UserParameters");
				writer.WriteAttributeValue("UserId", this.userId);
				if (this.shouldReturnEnabledOnly)
				{
					writer.WriteAttributeValue("EnabledOnly", this.shouldReturnEnabledOnly);
				}
				if (this.userEnabledExtensionIds != null && this.userEnabledExtensionIds.Count > 0)
				{
					writer.WriteStartElement(XmlNamespace.Types, "UserEnabledExtensions");
					this.userEnabledExtensionIds.WriteElementsToXml(writer);
					writer.WriteEndElement();
				}
				if (this.userDisabledExtensionIds != null && this.userDisabledExtensionIds.Count > 0)
				{
					writer.WriteStartElement(XmlNamespace.Types, "UserDisabledExtensions");
					this.userDisabledExtensionIds.WriteElementsToXml(writer);
					writer.WriteEndElement();
				}
				writer.WriteEndElement();
			}
			if (this.isDebug)
			{
				writer.WriteElementValue(XmlNamespace.Messages, "IsDebug", this.isDebug);
			}
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000D47 RID: 3399 RVA: 0x0002A8F8 File Offset: 0x000298F8
		internal override string GetResponseXmlElementName()
		{
			return "GetClientExtensionResponse";
		}

		/// <summary>
		/// Parses the response.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <returns>Response object.</returns>
		// Token: 0x06000D48 RID: 3400 RVA: 0x0002A900 File Offset: 0x00029900
		internal override object ParseResponse(EwsServiceXmlReader reader)
		{
			GetClientExtensionResponse getClientExtensionResponse = new GetClientExtensionResponse();
			getClientExtensionResponse.LoadFromXml(reader, "GetClientExtensionResponse");
			return getClientExtensionResponse;
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000D49 RID: 3401 RVA: 0x0002A920 File Offset: 0x00029920
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2013;
		}

		/// <summary>
		/// Executes this request.
		/// </summary>
		/// <returns>Service response.</returns>
		// Token: 0x06000D4A RID: 3402 RVA: 0x0002A924 File Offset: 0x00029924
		internal GetClientExtensionResponse Execute()
		{
			GetClientExtensionResponse getClientExtensionResponse = (GetClientExtensionResponse)base.InternalExecute();
			getClientExtensionResponse.ThrowIfNecessary();
			return getClientExtensionResponse;
		}

		/// <summary>
		/// The list of extension IDs to return. 
		/// </summary>
		// Token: 0x040008F1 RID: 2289
		private readonly StringList requestedExtensionIds;

		/// <summary>
		/// Whether enabled extension only should be returned. 
		/// </summary>
		// Token: 0x040008F2 RID: 2290
		private readonly bool shouldReturnEnabledOnly;

		/// <summary>
		/// Whether it's called from admin or user scope. 
		/// </summary>
		// Token: 0x040008F3 RID: 2291
		private readonly bool isUserScope;

		/// <summary>
		/// The user identity. 
		/// </summary>
		// Token: 0x040008F4 RID: 2292
		private readonly string userId;

		/// <summary>
		/// The list of org extension IDs which user enabled. 
		/// </summary>
		// Token: 0x040008F5 RID: 2293
		private readonly StringList userEnabledExtensionIds;

		/// <summary>
		/// The list of org extension IDs which user disabled. 
		/// </summary>
		// Token: 0x040008F6 RID: 2294
		private readonly StringList userDisabledExtensionIds;

		/// <summary>
		/// Whether it's called for debugging to retrieve org master table xml
		/// </summary>
		// Token: 0x040008F7 RID: 2295
		private readonly bool isDebug;
	}
}
