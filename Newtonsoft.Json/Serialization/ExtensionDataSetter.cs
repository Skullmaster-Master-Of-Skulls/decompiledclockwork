using System;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// Sets extension data for an object during deserialization.
	/// </summary>
	/// <param name="o">The object to set extension data on.</param>
	/// <param name="key">The extension data key.</param>
	/// <param name="value">The extension data value.</param>
	// Token: 0x0200007E RID: 126
	// (Invoke) Token: 0x06000677 RID: 1655
	public delegate void ExtensionDataSetter(object o, string key, object value);
}
