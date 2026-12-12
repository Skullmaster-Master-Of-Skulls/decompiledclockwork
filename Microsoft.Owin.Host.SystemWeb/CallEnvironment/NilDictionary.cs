using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Owin.Host.SystemWeb.CallEnvironment
{
	// Token: 0x0200002B RID: 43
	internal class NilDictionary : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x0000B4F0 File Offset: 0x000096F0
		public int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0000B4F3 File Offset: 0x000096F3
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000B4F6 File Offset: 0x000096F6
		public ICollection<string> Keys
		{
			get
			{
				return NilDictionary.EmptyKeys;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000B4FD File Offset: 0x000096FD
		public ICollection<object> Values
		{
			get
			{
				return NilDictionary.EmptyValues;
			}
		}

		// Token: 0x17000070 RID: 112
		public object this[string key]
		{
			get
			{
				throw new KeyNotFoundException(key);
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000B513 File Offset: 0x00009713
		public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			return NilDictionary.EmptyKeyValuePairs.GetEnumerator();
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000B51F File Offset: 0x0000971F
		IEnumerator IEnumerable.GetEnumerator()
		{
			return NilDictionary.EmptyKeyValuePairs.GetEnumerator();
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000B52B File Offset: 0x0000972B
		public void Add(KeyValuePair<string, object> item)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000B532 File Offset: 0x00009732
		public void Clear()
		{
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000B534 File Offset: 0x00009734
		public bool Contains(KeyValuePair<string, object> item)
		{
			return false;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000B537 File Offset: 0x00009737
		public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
		{
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000B539 File Offset: 0x00009739
		public bool Remove(KeyValuePair<string, object> item)
		{
			return false;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000B53C File Offset: 0x0000973C
		public bool ContainsKey(string key)
		{
			return false;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000B53F File Offset: 0x0000973F
		public void Add(string key, object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000B546 File Offset: 0x00009746
		public bool Remove(string key)
		{
			return false;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000B549 File Offset: 0x00009749
		public bool TryGetValue(string key, out object value)
		{
			value = null;
			return false;
		}

		// Token: 0x040000CA RID: 202
		private static readonly string[] EmptyKeys = new string[0];

		// Token: 0x040000CB RID: 203
		private static readonly object[] EmptyValues = new object[0];

		// Token: 0x040000CC RID: 204
		private static readonly IEnumerable<KeyValuePair<string, object>> EmptyKeyValuePairs = Enumerable.Empty<KeyValuePair<string, object>>();
	}
}
