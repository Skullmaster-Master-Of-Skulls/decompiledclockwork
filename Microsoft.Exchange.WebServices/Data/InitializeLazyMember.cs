using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Delegate called to perform the actual initialization of the member
	/// </summary>
	/// <typeparam name="T">Wrapped lazy member type</typeparam>
	/// <returns>Newly instantiated and initialized member</returns>
	// Token: 0x020000DC RID: 220
	// (Invoke) Token: 0x06000B1D RID: 2845
	internal delegate T InitializeLazyMember<T>();
}
