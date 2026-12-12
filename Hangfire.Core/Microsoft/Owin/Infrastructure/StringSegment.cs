using System;
using System.CodeDom.Compiler;

namespace Microsoft.Owin.Infrastructure
{
	// Token: 0x02000153 RID: 339
	[GeneratedCode("App_Packages", "")]
	internal struct StringSegment : IEquatable<StringSegment>
	{
		// Token: 0x06000937 RID: 2359 RVA: 0x0001DE7C File Offset: 0x0001C07C
		public StringSegment(string buffer, int offset, int count)
		{
			this._buffer = buffer;
			this._offset = offset;
			this._count = count;
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x0001DE94 File Offset: 0x0001C094
		public string Buffer
		{
			get
			{
				return this._buffer;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x0001DE9C File Offset: 0x0001C09C
		public int Offset
		{
			get
			{
				return this._offset;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x0001DEA4 File Offset: 0x0001C0A4
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x0001DEAC File Offset: 0x0001C0AC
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

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x0001DED4 File Offset: 0x0001C0D4
		public bool HasValue
		{
			get
			{
				return this._offset != -1 && this._count != 0 && this._buffer != null;
			}
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0001DEFC File Offset: 0x0001C0FC
		public bool Equals(StringSegment other)
		{
			return string.Equals(this._buffer, other._buffer) && this._offset == other._offset && this._count == other._count;
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0001DF38 File Offset: 0x0001C138
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && obj is StringSegment && this.Equals((StringSegment)obj);
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0001DF64 File Offset: 0x0001C164
		public override int GetHashCode()
		{
			int num = ((this._buffer != null) ? this._buffer.GetHashCode() : 0);
			num = (num * 397) ^ this._offset;
			return (num * 397) ^ this._count;
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0001DFB4 File Offset: 0x0001C1B4
		public static bool operator ==(StringSegment left, StringSegment right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0001DFC0 File Offset: 0x0001C1C0
		public static bool operator !=(StringSegment left, StringSegment right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0001DFD0 File Offset: 0x0001C1D0
		public bool StartsWith(string text, StringComparison comparisonType)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			int length = text.Length;
			return this.HasValue && this._count >= length && string.Compare(this._buffer, this._offset, text, 0, length, comparisonType) == 0;
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0001E02C File Offset: 0x0001C22C
		public bool EndsWith(string text, StringComparison comparisonType)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			int length = text.Length;
			return this.HasValue && this._count >= length && string.Compare(this._buffer, this._offset + this._count - length, text, 0, length, comparisonType) == 0;
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0001E090 File Offset: 0x0001C290
		public bool Equals(string text, StringComparison comparisonType)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			int length = text.Length;
			return this.HasValue && this._count == length && string.Compare(this._buffer, this._offset, text, 0, length, comparisonType) == 0;
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0001E0EC File Offset: 0x0001C2EC
		public string Substring(int offset, int length)
		{
			return this._buffer.Substring(this._offset + offset, length);
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0001E104 File Offset: 0x0001C304
		public StringSegment Subsegment(int offset, int length)
		{
			return new StringSegment(this._buffer, this._offset + offset, length);
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0001E11C File Offset: 0x0001C31C
		public override string ToString()
		{
			return this.Value ?? string.Empty;
		}

		// Token: 0x040002EA RID: 746
		private readonly string _buffer;

		// Token: 0x040002EB RID: 747
		private readonly int _offset;

		// Token: 0x040002EC RID: 748
		private readonly int _count;
	}
}
