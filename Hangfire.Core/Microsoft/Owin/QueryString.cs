using System;

namespace Microsoft.Owin
{
	// Token: 0x02000156 RID: 342
	internal struct QueryString : IEquatable<QueryString>
	{
		// Token: 0x06000976 RID: 2422 RVA: 0x0001ED68 File Offset: 0x0001CF68
		public QueryString(string value)
		{
			this._value = value;
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x0001ED74 File Offset: 0x0001CF74
		public QueryString(string name, string value)
		{
			this._value = Uri.EscapeDataString(name) + '=' + Uri.EscapeDataString(value);
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x0001ED94 File Offset: 0x0001CF94
		public string Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000979 RID: 2425 RVA: 0x0001ED9C File Offset: 0x0001CF9C
		public bool HasValue
		{
			get
			{
				return !string.IsNullOrWhiteSpace(this._value);
			}
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0001EDAC File Offset: 0x0001CFAC
		public override string ToString()
		{
			return this.ToUriComponent();
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x0001EDB4 File Offset: 0x0001CFB4
		public string ToUriComponent()
		{
			if (!this.HasValue)
			{
				return string.Empty;
			}
			return "?" + this._value.Replace("#", "%23");
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x0001EDE8 File Offset: 0x0001CFE8
		public static QueryString FromUriComponent(string uriComponent)
		{
			if (string.IsNullOrEmpty(uriComponent))
			{
				return new QueryString(string.Empty);
			}
			if (uriComponent[0] != '?')
			{
				throw new ArgumentException(Resources.Exception_QueryStringMustStartWithDelimiter, "uriComponent");
			}
			return new QueryString(uriComponent.Substring(1));
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x0001EE3C File Offset: 0x0001D03C
		public static QueryString FromUriComponent(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			return new QueryString(uri.GetComponents(UriComponents.Query, UriFormat.UriEscaped));
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x0001EE64 File Offset: 0x0001D064
		public bool Equals(QueryString other)
		{
			return string.Equals(this._value, other._value);
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x0001EE78 File Offset: 0x0001D078
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && obj is QueryString && this.Equals((QueryString)obj);
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x0001EEA4 File Offset: 0x0001D0A4
		public override int GetHashCode()
		{
			if (this._value == null)
			{
				return 0;
			}
			return this._value.GetHashCode();
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x0001EEC0 File Offset: 0x0001D0C0
		public static bool operator ==(QueryString left, QueryString right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x0001EECC File Offset: 0x0001D0CC
		public static bool operator !=(QueryString left, QueryString right)
		{
			return !left.Equals(right);
		}

		// Token: 0x040002F8 RID: 760
		public static readonly QueryString Empty = new QueryString(string.Empty);

		// Token: 0x040002F9 RID: 761
		private readonly string _value;
	}
}
