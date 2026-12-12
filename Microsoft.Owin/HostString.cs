using System;
using System.Globalization;

namespace Microsoft.Owin
{
	/// <summary>
	/// Represents the host portion of a Uri can be used to construct Uri's properly formatted and encoded for use in
	/// HTTP headers.
	/// </summary>
	// Token: 0x0200000A RID: 10
	public struct HostString : IEquatable<HostString>
	{
		/// <summary>
		/// Creates a new HostString without modification. The value should be Unicode rather than punycode, and may have a port.
		/// IPv4 and IPv6 addresses are also allowed, and also may have ports.
		/// </summary>
		/// <param name="value"></param>
		// Token: 0x0600003B RID: 59 RVA: 0x000024C7 File Offset: 0x000006C7
		public HostString(string value)
		{
			this._value = value;
		}

		/// <summary>
		/// Returns the original value from the constructor.
		/// </summary>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600003C RID: 60 RVA: 0x000024D0 File Offset: 0x000006D0
		public string Value
		{
			get
			{
				return this._value;
			}
		}

		/// <summary>
		/// Returns the value as normalized by ToUriComponent().
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600003D RID: 61 RVA: 0x000024D8 File Offset: 0x000006D8
		public override string ToString()
		{
			return this.ToUriComponent();
		}

		/// <summary>
		/// Returns the value properly formatted and encoded for use in a URI in a HTTP header.
		/// Any Unicode is converted to punycode. IPv6 addresses will have brackets added if they are missing.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600003E RID: 62 RVA: 0x000024E0 File Offset: 0x000006E0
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

		/// <summary>
		/// Creates a new HostString from the given uri component.
		/// Any punycode will be converted to Unicode.
		/// </summary>
		/// <param name="uriComponent"></param>
		/// <returns></returns>
		// Token: 0x0600003F RID: 63 RVA: 0x000025A0 File Offset: 0x000007A0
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

		/// <summary>
		/// Creates a new HostString from the host and port of the give Uri instance.
		/// Punycode will be converted to Unicode.
		/// </summary>
		/// <param name="uri"></param>
		/// <returns></returns>
		// Token: 0x06000040 RID: 64 RVA: 0x0000262F File Offset: 0x0000082F
		public static HostString FromUriComponent(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			return new HostString(uri.GetComponents(UriComponents.Host | UriComponents.StrongPort | UriComponents.NormalizedHost, UriFormat.Unescaped));
		}

		/// <summary>
		/// Compares the equality of the Value property, ignoring case.
		/// </summary>
		/// <param name="other"></param>
		/// <returns></returns>
		// Token: 0x06000041 RID: 65 RVA: 0x00002656 File Offset: 0x00000856
		public bool Equals(HostString other)
		{
			return string.Equals(this._value, other._value, StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Compares against the given object only if it is a HostString.
		/// </summary>
		/// <param name="obj"></param>
		/// <returns></returns>
		// Token: 0x06000042 RID: 66 RVA: 0x0000266B File Offset: 0x0000086B
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && obj is HostString && this.Equals((HostString)obj);
		}

		/// <summary>
		/// Gets a hash code for the value.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000043 RID: 67 RVA: 0x0000268E File Offset: 0x0000088E
		public override int GetHashCode()
		{
			if (this._value == null)
			{
				return 0;
			}
			return StringComparer.OrdinalIgnoreCase.GetHashCode(this._value);
		}

		/// <summary>
		/// Compares the two instances for equality.
		/// </summary>
		/// <param name="left"></param>
		/// <param name="right"></param>
		/// <returns></returns>
		// Token: 0x06000044 RID: 68 RVA: 0x000026AA File Offset: 0x000008AA
		public static bool operator ==(HostString left, HostString right)
		{
			return left.Equals(right);
		}

		/// <summary>
		/// Compares the two instances for inequality.
		/// </summary>
		/// <param name="left"></param>
		/// <param name="right"></param>
		/// <returns></returns>
		// Token: 0x06000045 RID: 69 RVA: 0x000026B4 File Offset: 0x000008B4
		public static bool operator !=(HostString left, HostString right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000005 RID: 5
		private readonly string _value;
	}
}
