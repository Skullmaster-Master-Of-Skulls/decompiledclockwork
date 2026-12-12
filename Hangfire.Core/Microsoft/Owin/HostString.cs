using System;
using System.Globalization;

namespace Microsoft.Owin
{
	// Token: 0x02000141 RID: 321
	internal struct HostString : IEquatable<HostString>
	{
		// Token: 0x0600088B RID: 2187 RVA: 0x0001CB7C File Offset: 0x0001AD7C
		public HostString(string value)
		{
			this._value = value;
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x0001CB88 File Offset: 0x0001AD88
		public string Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x0001CB90 File Offset: 0x0001AD90
		public override string ToString()
		{
			return this.ToUriComponent();
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0001CB98 File Offset: 0x0001AD98
		public string ToUriComponent()
		{
			if (string.IsNullOrEmpty(this._value))
			{
				return string.Empty;
			}
			if (this._value.IndexOf('[') >= 0)
			{
				return this._value;
			}
			int num;
			if ((num = this._value.IndexOf(':')) >= 0 && num < this._value.Length - 1 && this._value.IndexOf(':', num + 1) >= 0)
			{
				return "[" + this._value + "]";
			}
			if (num >= 0)
			{
				string text = this._value.Substring(num);
				IdnMapping idnMapping = new IdnMapping();
				return idnMapping.GetAscii(this._value, 0, num) + text;
			}
			IdnMapping idnMapping2 = new IdnMapping();
			return idnMapping2.GetAscii(this._value);
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x0001CC70 File Offset: 0x0001AE70
		public static HostString FromUriComponent(string uriComponent)
		{
			int num;
			if (!string.IsNullOrEmpty(uriComponent) && uriComponent.IndexOf('[') < 0 && ((num = uriComponent.IndexOf(':')) < 0 || num >= uriComponent.Length - 1 || uriComponent.IndexOf(':', num + 1) < 0) && uriComponent.IndexOf("xn--", StringComparison.Ordinal) >= 0)
			{
				if (num >= 0)
				{
					string text = uriComponent.Substring(num);
					IdnMapping idnMapping = new IdnMapping();
					uriComponent = idnMapping.GetUnicode(uriComponent, 0, num) + text;
				}
				else
				{
					IdnMapping idnMapping2 = new IdnMapping();
					uriComponent = idnMapping2.GetUnicode(uriComponent);
				}
			}
			return new HostString(uriComponent);
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0001CD1C File Offset: 0x0001AF1C
		public static HostString FromUriComponent(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			return new HostString(uri.GetComponents(UriComponents.Host | UriComponents.StrongPort | UriComponents.NormalizedHost, UriFormat.Unescaped));
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x0001CD48 File Offset: 0x0001AF48
		public bool Equals(HostString other)
		{
			return string.Equals(this._value, other._value, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0001CD60 File Offset: 0x0001AF60
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && obj is HostString && this.Equals((HostString)obj);
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0001CD8C File Offset: 0x0001AF8C
		public override int GetHashCode()
		{
			if (this._value == null)
			{
				return 0;
			}
			return StringComparer.OrdinalIgnoreCase.GetHashCode(this._value);
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0001CDAC File Offset: 0x0001AFAC
		public static bool operator ==(HostString left, HostString right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x0001CDB8 File Offset: 0x0001AFB8
		public static bool operator !=(HostString left, HostString right)
		{
			return !left.Equals(right);
		}

		// Token: 0x040002BA RID: 698
		private readonly string _value;
	}
}
