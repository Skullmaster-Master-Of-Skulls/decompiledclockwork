using System;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents response to generic Create request.
	/// </summary>
	// Token: 0x02000153 RID: 339
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class CreateResponseObjectResponse : CreateItemResponseBase
	{
		/// <summary>
		/// Gets Item instance.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <returns>Item.</returns>
		// Token: 0x0600104F RID: 4175 RVA: 0x0002FB73 File Offset: 0x0002EB73
		internal override Item GetObjectInstance(ExchangeService service, string xmlElementName)
		{
			return EwsUtilities.CreateEwsObjectFromXmlElementName<Item>(service, xmlElementName);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.CreateResponseObjectResponse" /> class.
		/// </summary>
		// Token: 0x06001050 RID: 4176 RVA: 0x0002FB7C File Offset: 0x0002EB7C
		internal CreateResponseObjectResponse()
		{
		}
	}
}
