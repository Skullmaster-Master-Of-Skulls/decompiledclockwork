using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Owin
{
	// Token: 0x0200013F RID: 319
	internal interface IHeaderDictionary : IReadableStringCollection, IDictionary<string, string[]>, ICollection<KeyValuePair<string, string[]>>, IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
	{
		// Token: 0x17000271 RID: 625
		string this[string key] { get; set; }

		// Token: 0x06000865 RID: 2149
		IList<string> GetCommaSeparatedValues(string key);

		// Token: 0x06000866 RID: 2150
		void Append(string key, string value);

		// Token: 0x06000867 RID: 2151
		void AppendValues(string key, params string[] values);

		// Token: 0x06000868 RID: 2152
		void AppendCommaSeparatedValues(string key, params string[] values);

		// Token: 0x06000869 RID: 2153
		void Set(string key, string value);

		// Token: 0x0600086A RID: 2154
		void SetValues(string key, params string[] values);

		// Token: 0x0600086B RID: 2155
		void SetCommaSeparatedValues(string key, params string[] values);
	}
}
