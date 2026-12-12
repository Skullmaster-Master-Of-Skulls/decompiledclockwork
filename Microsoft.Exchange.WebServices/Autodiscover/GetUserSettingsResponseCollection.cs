using System;

namespace Microsoft.Exchange.WebServices.Autodiscover
{
	/// <summary>
	/// Represents a collection of responses to GetUserSettings
	/// </summary>
	// Token: 0x0200001C RID: 28
	public sealed class GetUserSettingsResponseCollection : AutodiscoverResponseCollection<GetUserSettingsResponse>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Autodiscover.AutodiscoverResponseCollection`1" /> class.
		/// </summary>
		// Token: 0x06000137 RID: 311 RVA: 0x00006CD6 File Offset: 0x00005CD6
		internal GetUserSettingsResponseCollection()
		{
		}

		/// <summary>
		/// Create a response instance.
		/// </summary>
		/// <returns>GetUserSettingsResponse.</returns>
		// Token: 0x06000138 RID: 312 RVA: 0x00006CDE File Offset: 0x00005CDE
		internal override GetUserSettingsResponse CreateResponseInstance()
		{
			return new GetUserSettingsResponse();
		}

		/// <summary>
		/// Gets the name of the response collection XML element.
		/// </summary>
		/// <returns>Response collection XMl element name.</returns>
		// Token: 0x06000139 RID: 313 RVA: 0x00006CE5 File Offset: 0x00005CE5
		internal override string GetResponseCollectionXmlElementName()
		{
			return "UserResponses";
		}

		/// <summary>
		/// Gets the name of the response instance XML element.
		/// </summary>
		/// <returns>Response instance XMl element name.</returns>
		// Token: 0x0600013A RID: 314 RVA: 0x00006CEC File Offset: 0x00005CEC
		internal override string GetResponseInstanceXmlElementName()
		{
			return "UserResponse";
		}
	}
}
