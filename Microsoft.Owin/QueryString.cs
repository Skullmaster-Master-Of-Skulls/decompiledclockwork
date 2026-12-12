using System;

namespace Microsoft.Owin
{
	/// <summary>
	/// Provides correct handling for QueryString value when needed to reconstruct a request or redirect URI string
	/// </summary>
	// Token: 0x02000029 RID: 41
	public struct QueryString : IEquatable<QueryString>
	{
		/// <summary>
		/// Initialize the query string with a given value. This value must be in escaped and delimited format without
		/// a leading '?' character. 
		/// </summary>
		/// <param name="value">The query string to be assigned to the Value property.</param>
		// Token: 0x06000131 RID: 305 RVA: 0x00004F69 File Offset: 0x00003169
		public QueryString(string value)
		{
			this._value = value;
		}

		/// <summary>
		/// Initialize a query string with a single given parameter name and value. The value is 
		/// </summary>
		/// <param name="name">The unencoded parameter name</param>
		/// <param name="value">The unencoded parameter value</param>
		// Token: 0x06000132 RID: 306 RVA: 0x00004F72 File Offset: 0x00003172
		public QueryString(string name, string value)
		{
			this._value = Uri.EscapeDataString(name) + '=' + Uri.EscapeDataString(value);
		}

		/// <summary>
		/// The escaped query string without the leading '?' character
		/// </summary>
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00004F92 File Offset: 0x00003192
		public string Value
		{
			get
			{
				return this._value;
			}
		}

		/// <summary>
		/// True if the query string is not empty
		/// </summary>
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00004F9A File Offset: 0x0000319A
		public bool HasValue
		{
			get
			{
				return !string.IsNullOrWhiteSpace(this._value);
			}
		}

		/// <summary>
		/// Provides the query string escaped in a way which is correct for combining into the URI representation. 
		/// A leading '?' character will be prepended unless the Value is null or empty. Characters which are potentially
		/// dangerous are escaped.
		/// </summary>
		/// <returns>The query string value</returns>
		// Token: 0x06000135 RID: 309 RVA: 0x00004FAA File Offset: 0x000031AA
		public override string ToString()
		{
			return this.ToUriComponent();
		}

		/// <summary>
		/// Provides the query string escaped in a way which is correct for combining into the URI representation. 
		/// A leading '?' character will be prepended unless the Value is null or empty. Characters which are potentially
		/// dangerous are escaped.
		/// </summary>
		/// <returns>The query string value</returns>
		// Token: 0x06000136 RID: 310 RVA: 0x00004FB2 File Offset: 0x000031B2
		public string ToUriComponent()
		{
			if (!this.HasValue)
			{
				return string.Empty;
			}
			return "?" + this._value.Replace("#", "%23");
		}

		/// <summary>
		/// Returns an QueryString given the query as it is escaped in the URI format. The string MUST NOT contain any
		/// value that is not a query.
		/// </summary>
		/// <param name="uriComponent">The escaped query as it appears in the URI format.</param>
		/// <returns>The resulting QueryString</returns>
		// Token: 0x06000137 RID: 311 RVA: 0x00004FE1 File Offset: 0x000031E1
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

		/// <summary>
		/// Returns an QueryString given the query as from a Uri object. Relative Uri objects are not supported.
		/// </summary>
		/// <param name="uri">The Uri object</param>
		/// <returns>The resulting QueryString</returns>
		// Token: 0x06000138 RID: 312 RVA: 0x0000501D File Offset: 0x0000321D
		public static QueryString FromUriComponent(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			return new QueryString(uri.GetComponents(UriComponents.Query, UriFormat.UriEscaped));
		}

		/// <summary>
		/// Indicates whether the current instance is equal to the other instance.
		/// </summary>
		/// <param name="other"></param>
		/// <returns></returns>
		// Token: 0x06000139 RID: 313 RVA: 0x00005041 File Offset: 0x00003241
		public bool Equals(QueryString other)
		{
			return string.Equals(this._value, other._value);
		}

		/// <summary>
		/// Indicates whether the current instance is equal to the other instance.
		/// </summary>
		/// <param name="obj"></param>
		/// <returns></returns>
		// Token: 0x0600013A RID: 314 RVA: 0x00005055 File Offset: 0x00003255
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && obj is QueryString && this.Equals((QueryString)obj);
		}

		/// <summary>
		/// Returns the hash code for this instance.
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600013B RID: 315 RVA: 0x00005078 File Offset: 0x00003278
		public override int GetHashCode()
		{
			if (this._value == null)
			{
				return 0;
			}
			return this._value.GetHashCode();
		}

		/// <summary>
		/// Compares the two instances for equality.
		/// </summary>
		/// <param name="left"></param>
		/// <param name="right"></param>
		/// <returns></returns>
		// Token: 0x0600013C RID: 316 RVA: 0x0000508F File Offset: 0x0000328F
		public static bool operator ==(QueryString left, QueryString right)
		{
			return left.Equals(right);
		}

		/// <summary>
		/// Compares the two instances for inequality.
		/// </summary>
		/// <param name="left"></param>
		/// <param name="right"></param>
		/// <returns></returns>
		// Token: 0x0600013D RID: 317 RVA: 0x00005099 File Offset: 0x00003299
		public static bool operator !=(QueryString left, QueryString right)
		{
			return !left.Equals(right);
		}

		/// <summary>
		/// Represents the empty query string. This field is read-only.
		/// </summary>
		// Token: 0x04000083 RID: 131
		public static readonly QueryString Empty = new QueryString(string.Empty);

		// Token: 0x04000084 RID: 132
		private readonly string _value;
	}
}
