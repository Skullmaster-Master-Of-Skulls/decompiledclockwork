using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Owin
{
	// Token: 0x0200013B RID: 315
	internal interface IReadableStringCollection : IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
	{
		// Token: 0x1700026E RID: 622
		string this[string key] { get; }

		// Token: 0x06000858 RID: 2136
		string Get(string key);

		// Token: 0x06000859 RID: 2137
		IList<string> GetValues(string key);
	}
}
