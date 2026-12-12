using System;
using System.CodeDom.Compiler;

namespace Microsoft.Owin.Infrastructure
{
	// Token: 0x02000026 RID: 38
	[GeneratedCode("App_Packages", "")]
	internal struct StringSegment : IEquatable<StringSegment>
	{
		// Token: 0x060000F2 RID: 242 RVA: 0x000040A8 File Offset: 0x000022A8
		public StringSegment(string buffer, int offset, int count)
		{
			this._buffer = buffer;
			this._offset = offset;
			this._count = count;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x000040BF File Offset: 0x000022BF
		public string Buffer
		{
			get
			{
				return this._buffer;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x000040C7 File Offset: 0x000022C7
		public int Offset
		{
			get
			{
				return this._offset;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x000040CF File Offset: 0x000022CF
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x000040D7 File Offset: 0x000022D7
		public string Value
		{
			get
			{
				if (this._offset != -1)
				{
					return this._buffer.Substring(this._offset, this._count);
				}
				return null;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x000040FB File Offset: 0x000022FB
		public bool HasValue
		{
			get
			{
				return this._offset != -1 && this._count != 0 && this._buffer != null;
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000411C File Offset: 0x0000231C
		public bool Equals(StringSegment other)
		{
			return string.Equals(this._buffer, other._buffer) && this._offset == other._offset && this._count == other._count;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00004152 File Offset: 0x00002352
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && obj is StringSegment && this.Equals((StringSegment)obj);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00004178 File Offset: 0x00002378
		public override int GetHashCode()
		{
			int num = ((this._buffer != null) ? this._buffer.GetHashCode() : 0);
			num = (num * 397) ^ this._offset;
			return (num * 397) ^ this._count;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000041BB File Offset: 0x000023BB
		public static bool operator ==(StringSegment left, StringSegment right)
		{
			return left.Equals(right);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000041C5 File Offset: 0x000023C5
		public static bool operator !=(StringSegment left, StringSegment right)
		{
			return !left.Equals(right);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000041D4 File Offset: 0x000023D4
		public bool StartsWith(string text, StringComparison comparisonType)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			int length = text.Length;
			return this.HasValue && this._count >= length && string.Compare(this._buffer, this._offset, text, 0, length, comparisonType) == 0;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00004224 File Offset: 0x00002424
		public bool EndsWith(string text, StringComparison comparisonType)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			int length = text.Length;
			return this.HasValue && this._count >= length && string.Compare(this._buffer, this._offset + this._count - length, text, 0, length, comparisonType) == 0;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000427C File Offset: 0x0000247C
		public bool Equals(string text, StringComparison comparisonType)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			int length = text.Length;
			return this.HasValue && this._count == length && string.Compare(this._buffer, this._offset, text, 0, length, comparisonType) == 0;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000042C9 File Offset: 0x000024C9
		public string Substring(int offset, int length)
		{
			return this._buffer.Substring(this._offset + offset, length);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000042DF File Offset: 0x000024DF
		public StringSegment Subsegment(int offset, int length)
		{
			return new StringSegment(this._buffer, this._offset + offset, length);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000042F5 File Offset: 0x000024F5
		public override string ToString()
		{
			return this.Value ?? string.Empty;
		}

		// Token: 0x04000075 RID: 117
		private readonly string _buffer;

		// Token: 0x04000076 RID: 118
		private readonly int _offset;

		// Token: 0x04000077 RID: 119
		private readonly int _count;
	}
}
