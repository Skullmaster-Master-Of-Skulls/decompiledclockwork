using System;
using System.Collections;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000041 RID: 65
	internal interface IWrappedDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000477 RID: 1143
		object UnderlyingDictionary { get; }
	}
}
