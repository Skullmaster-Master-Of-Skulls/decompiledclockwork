using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// Gets extension data for an object during serialization.
	/// </summary>
	/// <param name="o">The object to set extension data on.</param>
	// Token: 0x0200007F RID: 127
	// (Invoke) Token: 0x0600067B RID: 1659
	public delegate IEnumerable<KeyValuePair<object, object>> ExtensionDataGetter(object o);
}
