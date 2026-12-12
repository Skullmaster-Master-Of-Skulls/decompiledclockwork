using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Owin
{
	/// <summary>
	/// Contains the parsed form values.
	/// </summary>
	// Token: 0x02000006 RID: 6
	public interface IFormCollection : IReadableStringCollection, IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
	{
	}
}
