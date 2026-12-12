using System;

namespace Microsoft.Exchange.WebServices.Auth
{
	/// <summary>
	/// Interface implemented by objects that provide a LocalizedString.
	/// </summary>
	// Token: 0x02000004 RID: 4
	internal interface ILocalizedString
	{
		/// <summary>
		/// Gets the LocalizedString held by this object.
		/// </summary>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000009 RID: 9
		LocalizedString LocalizedString { get; }
	}
}
