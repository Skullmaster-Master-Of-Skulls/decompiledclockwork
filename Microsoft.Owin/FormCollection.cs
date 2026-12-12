using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Owin
{
	/// <summary>
	/// Contains the parsed form values.
	/// </summary>
	// Token: 0x02000007 RID: 7
	public class FormCollection : ReadableStringCollection, IFormCollection, IReadableStringCollection, IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.FormCollection" /> class.
		/// </summary>
		/// <param name="store">The store for the form.</param>
		// Token: 0x06000012 RID: 18 RVA: 0x000022FA File Offset: 0x000004FA
		public FormCollection(IDictionary<string, string[]> store)
			: base(store)
		{
		}
	}
}
