using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Web;

namespace Microsoft.Owin.Host.SystemWeb.CallHeaders
{
	// Token: 0x0200002C RID: 44
	internal class AspNetRequestHeaders : IDictionary<string, string[]>, ICollection<KeyValuePair<string, string[]>>, IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
	{
		// Token: 0x060001E5 RID: 485 RVA: 0x0000B579 File Offset: 0x00009779
		internal AspNetRequestHeaders(HttpRequestBase httpRequest)
		{
			this._httpRequest = httpRequest;
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x0000B588 File Offset: 0x00009788
		public ICollection<string> Keys
		{
			get
			{
				return this.Headers.AllKeys;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000B5A3 File Offset: 0x000097A3
		public ICollection<string[]> Values
		{
			get
			{
				return this.Headers.AllKeys.Select<string, string[]>((string key) => this.Headers.GetValues(key)).ToList<string[]>();
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000B5C6 File Offset: 0x000097C6
		public int Count
		{
			get
			{
				return this.Headers.Count;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000B5D3 File Offset: 0x000097D3
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001EA RID: 490 RVA: 0x0000B5D6 File Offset: 0x000097D6
		private NameValueCollection Headers
		{
			get
			{
				return this._httpRequest.Headers;
			}
		}

		// Token: 0x17000076 RID: 118
		public string[] this[string key]
		{
			get
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				string[] array = this.Get(key);
				if (array == null)
				{
					throw new KeyNotFoundException(key);
				}
				return array;
			}
			set
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				this.Set(key, value);
			}
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000B62A File Offset: 0x0000982A
		private string[] Get(string key)
		{
			return this.Headers.GetValues(key);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000B638 File Offset: 0x00009838
		private void Set(string key, string[] values)
		{
			if (values == null || values.Length == 0)
			{
				this.Headers.Remove(key);
				return;
			}
			this.Headers.Set(key, values[0]);
			this.Add(key, values, 1);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000B667 File Offset: 0x00009867
		public void Add(KeyValuePair<string, string[]> item)
		{
			this.Add(item.Key, item.Value);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000B680 File Offset: 0x00009880
		public void Add(string key, string[] value)
		{
			if (this.ContainsKey(key))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.Exception_DuplicateKey, new object[] { key }));
			}
			this.Add(key, value, 0);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000B6C0 File Offset: 0x000098C0
		private void Add(string key, string[] value, int offset)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			while (offset < value.Length)
			{
				this.Headers.Add(key, value[offset]);
				offset++;
			}
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000B6F8 File Offset: 0x000098F8
		public bool ContainsKey(string key)
		{
			return this.Keys.Contains(key, StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000B70B File Offset: 0x0000990B
		public bool Remove(string key)
		{
			if (this.ContainsKey(key))
			{
				this.Headers.Remove(key);
				return true;
			}
			return false;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000B725 File Offset: 0x00009925
		public bool TryGetValue(string key, out string[] value)
		{
			value = this.Get(key);
			return value != null;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000B738 File Offset: 0x00009938
		public void Clear()
		{
			this.Headers.Clear();
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000B748 File Offset: 0x00009948
		public bool Contains(KeyValuePair<string, string[]> item)
		{
			string[] array;
			return this.TryGetValue(item.Key, out array) && object.ReferenceEquals(item.Value, array);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000B778 File Offset: 0x00009978
		public void CopyTo(KeyValuePair<string, string[]>[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (arrayIndex > this.Count - array.Length)
			{
				throw new ArgumentOutOfRangeException("arrayIndex", arrayIndex, string.Empty);
			}
			foreach (KeyValuePair<string, string[]> keyValuePair in this)
			{
				array[arrayIndex++] = keyValuePair;
			}
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000B7FC File Offset: 0x000099FC
		public bool Remove(KeyValuePair<string, string[]> item)
		{
			return this.Contains(item) && this.Remove(item.Key);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000B8F0 File Offset: 0x00009AF0
		public IEnumerator<KeyValuePair<string, string[]>> GetEnumerator()
		{
			for (int i = 0; i < this.Headers.Count; i++)
			{
				yield return new KeyValuePair<string, string[]>(this.Headers.Keys[i], this.Headers.GetValues(i));
			}
			yield break;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000B90C File Offset: 0x00009B0C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<KeyValuePair<string, string[]>>)this).GetEnumerator();
		}

		// Token: 0x040000CD RID: 205
		private readonly HttpRequestBase _httpRequest;
	}
}
