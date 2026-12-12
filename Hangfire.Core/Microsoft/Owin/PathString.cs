using System;
using System.Linq;

namespace Microsoft.Owin
{
	// Token: 0x02000155 RID: 341
	internal struct PathString : IEquatable<PathString>
	{
		// Token: 0x06000961 RID: 2401 RVA: 0x0001E9E4 File Offset: 0x0001CBE4
		public PathString(string value)
		{
			if (!string.IsNullOrEmpty(value) && value[0] != '/')
			{
				throw new ArgumentException(Resources.Exception_PathMustStartWithSlash, "value");
			}
			this._value = value;
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000962 RID: 2402 RVA: 0x0001EA18 File Offset: 0x0001CC18
		public string Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x0001EA20 File Offset: 0x0001CC20
		public bool HasValue
		{
			get
			{
				return !string.IsNullOrEmpty(this._value);
			}
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0001EA30 File Offset: 0x0001CC30
		public override string ToString()
		{
			return this.ToUriComponent();
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0001EA38 File Offset: 0x0001CC38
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

		// Token: 0x06000966 RID: 2406 RVA: 0x0001EAA0 File Offset: 0x0001CCA0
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

		// Token: 0x06000967 RID: 2407 RVA: 0x0001EB24 File Offset: 0x0001CD24
		public static PathString FromUriComponent(string uriComponent)
		{
			return new PathString(Uri.UnescapeDataString(uriComponent));
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0001EB34 File Offset: 0x0001CD34
		public static PathString FromUriComponent(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			return new PathString("/" + uri.GetComponents(UriComponents.Path, UriFormat.Unescaped));
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x0001EB68 File Offset: 0x0001CD68
		public bool StartsWithSegments(PathString other)
		{
			string text = this.Value ?? string.Empty;
			string text2 = other.Value ?? string.Empty;
			return text.StartsWith(text2, StringComparison.OrdinalIgnoreCase) && (text.Length == text2.Length || text[text2.Length] == '/');
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0001EBD4 File Offset: 0x0001CDD4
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

		// Token: 0x0600096B RID: 2411 RVA: 0x0001EC64 File Offset: 0x0001CE64
		public PathString Add(PathString other)
		{
			return new PathString(this.Value + other.Value);
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x0001EC80 File Offset: 0x0001CE80
		public string Add(QueryString other)
		{
			return this.ToUriComponent() + other.ToUriComponent();
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x0001EC94 File Offset: 0x0001CE94
		public bool Equals(PathString other)
		{
			return string.Equals(this._value, other._value, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x0001ECAC File Offset: 0x0001CEAC
		public bool Equals(PathString other, StringComparison comparisonType)
		{
			return string.Equals(this._value, other._value, comparisonType);
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0001ECC4 File Offset: 0x0001CEC4
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && obj is PathString && this.Equals((PathString)obj, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0001ECF0 File Offset: 0x0001CEF0
		public override int GetHashCode()
		{
			if (this._value == null)
			{
				return 0;
			}
			return StringComparer.OrdinalIgnoreCase.GetHashCode(this._value);
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0001ED10 File Offset: 0x0001CF10
		public static bool operator ==(PathString left, PathString right)
		{
			return left.Equals(right, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x0001ED1C File Offset: 0x0001CF1C
		public static bool operator !=(PathString left, PathString right)
		{
			return !left.Equals(right, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x0001ED2C File Offset: 0x0001CF2C
		public static PathString operator +(PathString left, PathString right)
		{
			return left.Add(right);
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x0001ED38 File Offset: 0x0001CF38
		public static string operator +(PathString left, QueryString right)
		{
			return left.Add(right);
		}

		// Token: 0x040002F5 RID: 757
		private static Func<string, string> EscapeDataString = new Func<string, string>(Uri.EscapeDataString);

		// Token: 0x040002F6 RID: 758
		public static readonly PathString Empty = new PathString(string.Empty);

		// Token: 0x040002F7 RID: 759
		private readonly string _value;
	}
}
