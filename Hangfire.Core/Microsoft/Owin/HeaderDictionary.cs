using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Owin.Infrastructure;

namespace Microsoft.Owin
{
	// Token: 0x02000140 RID: 320
	internal class HeaderDictionary : IHeaderDictionary, IReadableStringCollection, IDictionary<string, string[]>, ICollection<KeyValuePair<string, string[]>>, IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
	{
		// Token: 0x0600086C RID: 2156 RVA: 0x0001C97C File Offset: 0x0001AB7C
		public HeaderDictionary(IDictionary<string, string[]> store)
		{
			if (store == null)
			{
				throw new ArgumentNullException("store");
			}
			this.Store = store;
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x0001C99C File Offset: 0x0001AB9C
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x0001C9A4 File Offset: 0x0001ABA4
		private IDictionary<string, string[]> Store { get; set; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x0001C9B0 File Offset: 0x0001ABB0
		public ICollection<string> Keys
		{
			get
			{
				return this.Store.Keys;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000870 RID: 2160 RVA: 0x0001C9C0 File Offset: 0x0001ABC0
		public ICollection<string[]> Values
		{
			get
			{
				return this.Store.Values;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x0001C9D0 File Offset: 0x0001ABD0
		public int Count
		{
			get
			{
				return this.Store.Count;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000872 RID: 2162 RVA: 0x0001C9E0 File Offset: 0x0001ABE0
		public bool IsReadOnly
		{
			get
			{
				return this.Store.IsReadOnly;
			}
		}

		// Token: 0x17000277 RID: 631
		public string this[string key]
		{
			get
			{
				return this.Get(key);
			}
			set
			{
				this.Set(key, value);
			}
		}

		// Token: 0x17000278 RID: 632
		string[] IDictionary<string, string[]>.this[string key]
		{
			get
			{
				return this.Store[key];
			}
			set
			{
				this.Store[key] = value;
			}
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x0001CA28 File Offset: 0x0001AC28
		public IEnumerator<KeyValuePair<string, string[]>> GetEnumerator()
		{
			return this.Store.GetEnumerator();
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x0001CA38 File Offset: 0x0001AC38
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0001CA40 File Offset: 0x0001AC40
		public string Get(string key)
		{
			return OwinHelpers.GetHeader(this.Store, key);
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0001CA50 File Offset: 0x0001AC50
		public IList<string> GetValues(string key)
		{
			return OwinHelpers.GetHeaderUnmodified(this.Store, key);
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0001CA60 File Offset: 0x0001AC60
		public IList<string> GetCommaSeparatedValues(string key)
		{
			IEnumerable<string> headerSplit = OwinHelpers.GetHeaderSplit(this.Store, key);
			if (headerSplit != null)
			{
				return headerSplit.ToList<string>();
			}
			return null;
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0001CA8C File Offset: 0x0001AC8C
		public void Append(string key, string value)
		{
			OwinHelpers.AppendHeader(this.Store, key, value);
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0001CA9C File Offset: 0x0001AC9C
		public void AppendValues(string key, params string[] values)
		{
			OwinHelpers.AppendHeaderUnmodified(this.Store, key, values);
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x0001CAAC File Offset: 0x0001ACAC
		public void AppendCommaSeparatedValues(string key, params string[] values)
		{
			OwinHelpers.AppendHeaderJoined(this.Store, key, values);
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0001CABC File Offset: 0x0001ACBC
		public void Set(string key, string value)
		{
			OwinHelpers.SetHeader(this.Store, key, value);
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0001CACC File Offset: 0x0001ACCC
		public void SetValues(string key, params string[] values)
		{
			OwinHelpers.SetHeaderUnmodified(this.Store, key, values);
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0001CADC File Offset: 0x0001ACDC
		public void SetCommaSeparatedValues(string key, params string[] values)
		{
			OwinHelpers.SetHeaderJoined(this.Store, key, values);
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x0001CAEC File Offset: 0x0001ACEC
		public void Add(string key, string[] value)
		{
			this.Store.Add(key, value);
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x0001CAFC File Offset: 0x0001ACFC
		public bool ContainsKey(string key)
		{
			return this.Store.ContainsKey(key);
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0001CB0C File Offset: 0x0001AD0C
		public bool Remove(string key)
		{
			return this.Store.Remove(key);
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x0001CB1C File Offset: 0x0001AD1C
		public bool TryGetValue(string key, out string[] value)
		{
			return this.Store.TryGetValue(key, out value);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x0001CB2C File Offset: 0x0001AD2C
		public void Add(KeyValuePair<string, string[]> item)
		{
			this.Store.Add(item);
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x0001CB3C File Offset: 0x0001AD3C
		public void Clear()
		{
			this.Store.Clear();
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x0001CB4C File Offset: 0x0001AD4C
		public bool Contains(KeyValuePair<string, string[]> item)
		{
			return this.Store.Contains(item);
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x0001CB5C File Offset: 0x0001AD5C
		public void CopyTo(KeyValuePair<string, string[]>[] array, int arrayIndex)
		{
			this.Store.CopyTo(array, arrayIndex);
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x0001CB6C File Offset: 0x0001AD6C
		public bool Remove(KeyValuePair<string, string[]> item)
		{
			return this.Store.Remove(item);
		}
	}
}
