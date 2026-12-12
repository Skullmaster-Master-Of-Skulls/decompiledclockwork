using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Owin
{
	// Token: 0x0200013E RID: 318
	internal class FormCollection : ReadableStringCollection, IFormCollection, IReadableStringCollection, IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
	{
		// Token: 0x06000862 RID: 2146 RVA: 0x0001C970 File Offset: 0x0001AB70
		public FormCollection(IDictionary<string, string[]> store)
			: base(store)
		{
		}
	}
}
