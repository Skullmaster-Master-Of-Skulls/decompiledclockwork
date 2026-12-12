using System;
using System.Collections;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000038 RID: 56
	internal interface IWrappedCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000416 RID: 1046
		object UnderlyingCollection { get; }
	}
}
