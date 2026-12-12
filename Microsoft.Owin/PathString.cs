using System;
using System.Linq;

namespace Microsoft.Owin
{
	/// <summary>
	/// Provides correct escaping for Path and PathBase values when needed to reconstruct a request or redirect URI string
	/// </summary>
	// Token: 0x02000028 RID: 40
	public struct PathString : IEquatable<PathString>
	{
		/// <summary>
		/// Initialize the path string with a given value. This value must be in un-escaped format. Use
		/// PathString.FromUriComponent(value) if you have a path value which is in an escaped format.
		/// </summary>
		/// <param name="value">The unescaped path to be assigned to the Value property.</param>
		// Token: 0x0600011C RID: 284 RVA: 0x00004C6B File Offset: 0x00002E6B
		public PathString(string value)
		{
			if (!string.IsNullOrEmpty(value) && value[0] != '/')
			{
				throw new ArgumentException(Resources.Exception_PathMustStartWithSlash, "value");
			}
			this._value = value;
		}

		/// <summary>
		/// The unescaped path value
		/// </summary>
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00004C97 File Offset: 0x00002E97
		public string Value
		{
			get
			{
				return this._value;
			}
		}

		/// <summary>
		/// True if the path is not empty
		/// </summary>
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00004C9F File Offset: 0x00002E9F
		public bool HasValue
		{
			get
			{
				return !string.IsNullOrEmpty(this._value);
			}
		}

		/// <summary>
		/// Provides the path string escaped in a way which is correct for combining into the URI representation. 
		/// </summary>
		/// <returns>The escaped path value</returns>
		// Token: 0x0600011F RID: 287 RVA: 0x00004CAF File Offset: 0x00002EAF
		public override string ToString()
		{
			return this.ToUriComponent();
		}

		/// <summary>
		/// Provides the path string escaped in a way which is correct for combining into the URI representation.
		/// </summary>
		/// <returns>The escaped path value</returns>
		// Token: 0x06000120 RID: 288 RVA: 0x00004CB8 File Offset: 0x00002EB8
		public string ToUriComponent()
		{
			if (!this.HasValue)
			{
				return string.Empty;
			}
			if (PathString.RequiresEscaping(this._value))
			{
				return string.Join("/", this._value.Split(new char[] { '/' }).Select<string, string>(PathString.EscapeDataString));
			}
			return this._value;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00004D14 File Offset: 0x00002F14
		private static bool RequiresEscaping(string value)
		{
			foreach (char c in value)
			{
				if (('a' > c || c > 'z') && ('A' > c || c > 'Z') && ('0' > c || c > '9') && c != '/' && c != '-' && c != '_')
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Returns an PathString given the path as it is escaped in the URI format. The string MUST NOT contain any
		/// value that is not a path.
		/// </summary>
		/// <param name="uriComponent">The escaped path as it appears in the URI format.</param>
		/// <returns>The resulting PathString</returns>
		// Token: 0x06000122 RID: 290 RVA: 0x00004D71 File Offset: 0x00002F71
		public static PathString FromUriComponent(string uriComponent)
		{
			return new PathString(Uri.UnescapeDataString(uriComponent));
		}

		/// <summary>
		/// Returns an PathString given the path as from a Uri object. Relative Uri objects are not supported.
		/// </summary>
		/// <param name="uri">The Uri object</param>
		/// <returns>The resulting PathString</returns>
		// Token: 0x06000123 RID: 291 RVA: 0x00004D7E File Offset: 0x00002F7E
		public static PathString FromUriComponent(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			return new PathString("/" + uri.GetComponents(UriComponents.Path, UriFormat.Unescaped));
		}

		/// <summary>
		/// Checks if this instance starts with or exactly matches the other instance. Only full segments are matched.
		/// </summary>
		/// <param name="other"></param>
		/// <returns></returns>
		// Token: 0x06000124 RID: 292 RVA: 0x00004DAC File Offset: 0x00002FAC
		public bool StartsWithSegments(PathString other)
		{
			string text = this.Value ?? string.Empty;
			string text2 = other.Value ?? string.Empty;
			return text.StartsWith(text2, StringComparison.OrdinalIgnoreCase) && (text.Length == text2.Length || text[text2.Length] == '/');
		}

		/// <summary>
		/// Checks if this instance starts with or exactly matches the other instance. Only full segments are matched.
		/// </summary>
		/// <param name="other"></param>
		/// <param name="remaining">Any remaining segments from this instance not included in the other instance.</param>
		/// <returns></returns>
		// Token: 0x06000125 RID: 293 RVA: 0x00004E08 File Offset: 0x00003008
		public bool StartsWithSegments(PathString other, out PathString remaining)
		{
			string text = this.Value ?? string.Empty;
			string text2 = other.Value ?? string.Empty;
			if (text.StartsWith(text2, StringComparison.OrdinalIgnoreCase) && (text.Length == text2.Length || text[text2.Length] == '/'))
			{
				remaining = new PathString(text.Substring(text2.Length));
				return true;
			}
			remaining = PathString.Empty;
			return false;
		}

		/// <summary>
		/// Adds two PathString instances into a combined PathString value. 
		/// </summary>
		/// <returns>The combined PathString value</returns>
		// Token: 0x06000126 RID: 294 RVA: 0x00004E83 File Offset: 0x00003083
		public PathString Add(PathString other)
		{
			return new PathString(this.Value + other.Value);
		}

		/// <summary>
		/// Combines a PathString and QueryString into the joined URI formatted string value. 
		/// </summary>
		/// <returns>The joined URI formatted string value</returns>
		// Token: 0x06000127 RID: 295 RVA: 0x00004E9C File Offset: 0x0000309C
		public string Add(QueryString other)
		{
			return this.ToUriComponent() + other.ToUriComponent();
		}

		/// <summary>
		/// Compares this PathString value to another value. The default comparison is StringComparison.OrdinalIgnoreCase.
		/// </summary>
		/// <param name="other">The second PathString for comparison.</param>
		/// <returns>True if both PathString values are equal</returns>
		// Token: 0x06000128 RID: 296 RVA: 0x00004EB0 File Offset: 0x000030B0
		public bool Equals(PathString other)
		{
			return string.Equals(this._value, other._value, StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Compares this PathString value to another value using a specific StringComparison type
		/// </summary>
		/// <param name="other">The second PathString for comparison</param>
		/// <param name="comparisonType">The StringComparison type to use</param>
		/// <returns>True if both PathString values are equal</returns>
		// Token: 0x06000129 RID: 297 RVA: 0x00004EC5 File Offset: 0x000030C5
		public bool Equals(PathString other, StringComparison comparisonType)
		{
			return string.Equals(this._value, other._value, comparisonType);
		}

		/// <summary>
		/// Compares this PathString value to another value. The default comparison is StringComparison.OrdinalIgnoreCase.
		/// </summary>
		/// <param name="obj">The second PathString for comparison.</param>
		/// <returns>True if both PathString values are equal</returns>
		// Token: 0x0600012A RID: 298 RVA: 0x00004EDA File Offset: 0x000030DA
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && obj is PathString && this.Equals((PathString)obj, StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Returns the hash code for the PathString value. The hash code is provided by the OrdinalIgnoreCase implementation.
		/// </summary>
		/// <returns>The hash code</returns>
		// Token: 0x0600012B RID: 299 RVA: 0x00004EFE File Offset: 0x000030FE
		public override int GetHashCode()
		{
			if (this._value == null)
			{
				return 0;
			}
			return StringComparer.OrdinalIgnoreCase.GetHashCode(this._value);
		}

		/// <summary>
		/// Operator call through to Equals
		/// </summary>
		/// <param name="left">The left parameter</param>
		/// <param name="right">The right parameter</param>
		/// <returns>True if both PathString values are equal</returns>
		// Token: 0x0600012C RID: 300 RVA: 0x00004F1A File Offset: 0x0000311A
		public static bool operator ==(PathString left, PathString right)
		{
			return left.Equals(right, StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Operator call through to Equals
		/// </summary>
		/// <param name="left">The left parameter</param>
		/// <param name="right">The right parameter</param>
		/// <returns>True if both PathString values are not equal</returns>
		// Token: 0x0600012D RID: 301 RVA: 0x00004F25 File Offset: 0x00003125
		public static bool operator !=(PathString left, PathString right)
		{
			return !left.Equals(right, StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Operator call through to Add
		/// </summary>
		/// <param name="left">The left parameter</param>
		/// <param name="right">The right parameter</param>
		/// <returns>The PathString combination of both values</returns>
		// Token: 0x0600012E RID: 302 RVA: 0x00004F33 File Offset: 0x00003133
		public static PathString operator +(PathString left, PathString right)
		{
			return left.Add(right);
		}

		/// <summary>
		/// Operator call through to Add
		/// </summary>
		/// <param name="left">The left parameter</param>
		/// <param name="right">The right parameter</param>
		/// <returns>The PathString combination of both values</returns>
		// Token: 0x0600012F RID: 303 RVA: 0x00004F3D File Offset: 0x0000313D
		public static string operator +(PathString left, QueryString right)
		{
			return left.Add(right);
		}

		// Token: 0x04000080 RID: 128
		private static Func<string, string> EscapeDataString = new Func<string, string>(Uri.EscapeDataString);

		/// <summary>
		/// Represents the empty path. This field is read-only.
		/// </summary>
		// Token: 0x04000081 RID: 129
		public static readonly PathString Empty = new PathString(string.Empty);

		// Token: 0x04000082 RID: 130
		private readonly string _value;
	}
}
