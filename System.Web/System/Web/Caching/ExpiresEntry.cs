using System;
using System.Runtime.InteropServices;

namespace System.Web.Caching
{
	// Token: 0x0200089A RID: 2202
	[StructLayout(LayoutKind.Explicit)]
	internal struct ExpiresEntry
	{
		// Token: 0x0400355C RID: 13660
		[FieldOffset(0)]
		internal DateTime _utcExpires;

		// Token: 0x0400355D RID: 13661
		[FieldOffset(0)]
		internal ExpiresEntryRef _next;

		// Token: 0x0400355E RID: 13662
		[FieldOffset(4)]
		internal int _cFree;

		// Token: 0x0400355F RID: 13663
		[FieldOffset(8)]
		internal CacheEntry _cacheEntry;
	}
}
