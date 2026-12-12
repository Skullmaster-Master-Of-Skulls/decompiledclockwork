using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Owin
{
	// Token: 0x0200013D RID: 317
	internal interface IFormCollection : IReadableStringCollection, IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
	{
	}
}
