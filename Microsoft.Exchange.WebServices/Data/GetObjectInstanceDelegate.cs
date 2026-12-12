using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Used to produce an instance of a service object based on XML element name.
	/// </summary>
	/// <typeparam name="T">ServiceObject type.</typeparam>
	/// <param name="service">Exchange service instance.</param>
	/// <param name="xmlElementName">XML element name.</param>
	/// <returns>Service object instance.</returns>
	// Token: 0x02000292 RID: 658
	// (Invoke) Token: 0x06001740 RID: 5952
	internal delegate T GetObjectInstanceDelegate<T>(ExchangeService service, string xmlElementName) where T : ServiceObject;
}
