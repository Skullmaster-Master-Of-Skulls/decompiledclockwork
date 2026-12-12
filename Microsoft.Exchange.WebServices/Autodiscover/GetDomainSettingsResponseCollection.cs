using System;

namespace Microsoft.Exchange.WebServices.Autodiscover
{
	/// <summary>
	/// Represents a collection of responses to GetDomainSettings
	/// </summary>
	// Token: 0x0200001A RID: 26
	public sealed class GetDomainSettingsResponseCollection : AutodiscoverResponseCollection<GetDomainSettingsResponse>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Autodiscover.AutodiscoverResponseCollection`1" /> class.
		/// </summary>
		// Token: 0x06000125 RID: 293 RVA: 0x00006976 File Offset: 0x00005976
		internal GetDomainSettingsResponseCollection()
		{
		}

		/// <summary>
		/// Create a response instance.
		/// </summary>
		/// <returns>GetDomainSettingsResponse.</returns>
		// Token: 0x06000126 RID: 294 RVA: 0x0000697E File Offset: 0x0000597E
		internal override GetDomainSettingsResponse CreateResponseInstance()
		{
			return new GetDomainSettingsResponse();
		}

		/// <summary>
		/// Gets the name of the response collection XML element.
		/// </summary>
		/// <returns>Response collection XMl element name.</returns>
		// Token: 0x06000127 RID: 295 RVA: 0x00006985 File Offset: 0x00005985
		internal override string GetResponseCollectionXmlElementName()
		{
			return "DomainResponses";
		}

		/// <summary>
		/// Gets the name of the response instance XML element.
		/// </summary>
		/// <returns>Response instance XMl element name.</returns>
		// Token: 0x06000128 RID: 296 RVA: 0x0000698C File Offset: 0x0000598C
		internal override string GetResponseInstanceXmlElementName()
		{
			return "DomainResponse";
		}
	}
}
