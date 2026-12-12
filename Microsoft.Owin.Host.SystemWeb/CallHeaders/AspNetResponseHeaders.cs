using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Web;

namespace Microsoft.Owin.Host.SystemWeb.CallHeaders
{
	// Token: 0x02000008 RID: 8
	internal class AspNetResponseHeaders : IDictionary<string, string[]>, ICollection<KeyValuePair<string, string[]>>, IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
	{
		// Token: 0x06000035 RID: 53 RVA: 0x000033DD File Offset: 0x000015DD
		internal AspNetResponseHeaders(HttpResponseBase response)
		{
			this._response = response;
			this._headers = response.Headers;
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000036 RID: 54 RVA: 0x000033F8 File Offset: 0x000015F8
		public ICollection<string> Keys
		{
			get
			{
				return this._headers.AllKeys;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00003413 File Offset: 0x00001613
		public ICollection<string[]> Values
		{
			get
			{
				return this._headers.AllKeys.Select<string, string[]>((string key) => this._headers.GetValues(key)).ToList<string[]>();
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00003436 File Offset: 0x00001636
		public int Count
		{
			get
			{
				return this._headers.Count;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00003443 File Offset: 0x00001643
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000015 RID: 21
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

		// Token: 0x0600003C RID: 60 RVA: 0x00003490 File Offset: 0x00001690
		private string[] Get(string key)
		{
			if (!"Content-Type".Equals(key, StringComparison.OrdinalIgnoreCase))
			{
				return this._headers.GetValues(key);
			}
			string contentType = this._response.ContentType;
			if (string.IsNullOrEmpty(contentType))
			{
				return null;
			}
			return new string[] { contentType };
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000034DC File Offset: 0x000016DC
		private void Set(string key, string[] values)
		{
			if ("Content-Type".Equals(key, StringComparison.OrdinalIgnoreCase) || "Cache-Control".Equals(key, StringComparison.OrdinalIgnoreCase))
			{
				this._headers.Remove(key);
				if (values != null)
				{
					this.Append(key, values, 0);
					return;
				}
			}
			else
			{
				if (values == null || values.Length == 0)
				{
					this._headers.Remove(key);
					return;
				}
				this._headers.Set(key, values[0]);
				this.Append(key, values, 1);
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000354B File Offset: 0x0000174B
		public void Add(KeyValuePair<string, string[]> item)
		{
			this.Add(item.Key, item.Value);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003564 File Offset: 0x00001764
		public void Add(string key, string[] value)
		{
			if (this.ContainsKey(key))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.Exception_DuplicateKey, new object[] { key }));
			}
			this.Append(key, value, 0);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000035A4 File Offset: 0x000017A4
		private void Append(string key, string[] value, int offset)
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
				this._response.AppendHeader(key, value[offset]);
				offset++;
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000035DC File Offset: 0x000017DC
		public bool ContainsKey(string key)
		{
			if ("Content-Type".Equals(key, StringComparison.OrdinalIgnoreCase))
			{
				return !string.IsNullOrEmpty(this._response.ContentType);
			}
			return this.Keys.Contains(key, StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003611 File Offset: 0x00001811
		public bool Remove(string key)
		{
			if (this.ContainsKey(key))
			{
				this.Set(key, null);
				return true;
			}
			return false;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003627 File Offset: 0x00001827
		public bool TryGetValue(string key, out string[] value)
		{
			value = this.Get(key);
			return value != null;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000363A File Offset: 0x0000183A
		public void Clear()
		{
			this._response.ClearHeaders();
			this._headers.Clear();
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003654 File Offset: 0x00001854
		public bool Contains(KeyValuePair<string, string[]> item)
		{
			string[] array;
			return this.TryGetValue(item.Key, out array) && object.ReferenceEquals(item.Value, array);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003684 File Offset: 0x00001884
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

		// Token: 0x06000047 RID: 71 RVA: 0x00003708 File Offset: 0x00001908
		public bool Remove(KeyValuePair<string, string[]> item)
		{
			return this.Contains(item) && this.Remove(item.Key);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003874 File Offset: 0x00001A74
		public IEnumerator<KeyValuePair<string, string[]>> GetEnumerator()
		{
			if (!string.IsNullOrEmpty(this._response.ContentType))
			{
				yield return new KeyValuePair<string, string[]>("Content-Type", new string[] { this._response.ContentType });
			}
			for (int i = 0; i < this._headers.Count; i++)
			{
				string key = this._headers.Keys[i];
				if (!"Content-Type".Equals(key, StringComparison.OrdinalIgnoreCase))
				{
					yield return new KeyValuePair<string, string[]>(key, this._headers.GetValues(i));
				}
			}
			yield break;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003890 File Offset: 0x00001A90
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<KeyValuePair<string, string[]>>)this).GetEnumerator();
		}

		// Token: 0x04000013 RID: 19
		private readonly HttpResponseBase _response;

		// Token: 0x04000014 RID: 20
		private readonly NameValueCollection _headers;
	}
}
