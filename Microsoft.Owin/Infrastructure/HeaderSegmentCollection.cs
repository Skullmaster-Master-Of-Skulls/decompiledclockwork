using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Owin.Infrastructure
{
	// Token: 0x02000022 RID: 34
	[GeneratedCode("App_Packages", "")]
	internal struct HeaderSegmentCollection : IEnumerable<HeaderSegment>, IEnumerable, IEquatable<HeaderSegmentCollection>
	{
		// Token: 0x060000E2 RID: 226 RVA: 0x00003C0B File Offset: 0x00001E0B
		public HeaderSegmentCollection(string[] headers)
		{
			this._headers = headers;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00003C14 File Offset: 0x00001E14
		public bool Equals(HeaderSegmentCollection other)
		{
			return object.Equals(this._headers, other._headers);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00003C28 File Offset: 0x00001E28
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && obj is HeaderSegmentCollection && this.Equals((HeaderSegmentCollection)obj);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00003C4B File Offset: 0x00001E4B
		public override int GetHashCode()
		{
			if (this._headers == null)
			{
				return 0;
			}
			return this._headers.GetHashCode();
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00003C62 File Offset: 0x00001E62
		public static bool operator ==(HeaderSegmentCollection left, HeaderSegmentCollection right)
		{
			return left.Equals(right);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00003C6C File Offset: 0x00001E6C
		public static bool operator !=(HeaderSegmentCollection left, HeaderSegmentCollection right)
		{
			return !left.Equals(right);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00003C79 File Offset: 0x00001E79
		public HeaderSegmentCollection.Enumerator GetEnumerator()
		{
			return new HeaderSegmentCollection.Enumerator(this._headers);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00003C86 File Offset: 0x00001E86
		IEnumerator<HeaderSegment> IEnumerable<HeaderSegment>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00003C93 File Offset: 0x00001E93
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0400005D RID: 93
		private readonly string[] _headers;

		// Token: 0x02000023 RID: 35
		internal struct Enumerator : IEnumerator<HeaderSegment>, IDisposable, IEnumerator
		{
			// Token: 0x060000EB RID: 235 RVA: 0x00003CA0 File Offset: 0x00001EA0
			public Enumerator(string[] headers)
			{
				this._headers = headers ?? HeaderSegmentCollection.Enumerator.NoHeaders;
				this._header = string.Empty;
				this._headerLength = -1;
				this._index = -1;
				this._offset = -1;
				this._leadingStart = -1;
				this._leadingEnd = -1;
				this._valueStart = -1;
				this._valueEnd = -1;
				this._trailingStart = -1;
				this._mode = HeaderSegmentCollection.Enumerator.Mode.Leading;
			}

			// Token: 0x17000048 RID: 72
			// (get) Token: 0x060000EC RID: 236 RVA: 0x00003D08 File Offset: 0x00001F08
			public HeaderSegment Current
			{
				get
				{
					return new HeaderSegment(new StringSegment(this._header, this._leadingStart, this._leadingEnd - this._leadingStart), new StringSegment(this._header, this._valueStart, this._valueEnd - this._valueStart));
				}
			}

			// Token: 0x17000049 RID: 73
			// (get) Token: 0x060000ED RID: 237 RVA: 0x00003D56 File Offset: 0x00001F56
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x060000EE RID: 238 RVA: 0x00003D63 File Offset: 0x00001F63
			public void Dispose()
			{
			}

			// Token: 0x060000EF RID: 239 RVA: 0x00003D68 File Offset: 0x00001F68
			public bool MoveNext()
			{
				if (this._mode == HeaderSegmentCollection.Enumerator.Mode.Produce)
				{
					this._leadingStart = this._trailingStart;
					this._leadingEnd = -1;
					this._valueStart = -1;
					this._valueEnd = -1;
					this._trailingStart = -1;
					if (this._offset == this._headerLength && this._leadingStart != -1 && this._leadingStart != this._offset)
					{
						this._leadingEnd = this._offset;
						return true;
					}
					this._mode = HeaderSegmentCollection.Enumerator.Mode.Leading;
				}
				if (this._offset == this._headerLength)
				{
					this._index++;
					this._offset = -1;
					this._leadingStart = 0;
					this._leadingEnd = -1;
					this._valueStart = -1;
					this._valueEnd = -1;
					this._trailingStart = -1;
					if (this._index == this._headers.Length)
					{
						return false;
					}
					this._header = this._headers[this._index] ?? string.Empty;
					this._headerLength = this._header.Length;
				}
				do
				{
					this._offset++;
					char c = ((this._offset == this._headerLength) ? '\0' : this._header[this._offset]);
					HeaderSegmentCollection.Enumerator.Attr attr = (char.IsWhiteSpace(c) ? HeaderSegmentCollection.Enumerator.Attr.Whitespace : ((c == '"') ? HeaderSegmentCollection.Enumerator.Attr.Quote : ((c == ',' || c == '\0') ? HeaderSegmentCollection.Enumerator.Attr.Delimiter : HeaderSegmentCollection.Enumerator.Attr.Value)));
					switch (this._mode)
					{
					case HeaderSegmentCollection.Enumerator.Mode.Leading:
						switch (attr)
						{
						case HeaderSegmentCollection.Enumerator.Attr.Value:
							this._leadingEnd = this._offset;
							this._valueStart = this._offset;
							this._mode = HeaderSegmentCollection.Enumerator.Mode.Value;
							break;
						case HeaderSegmentCollection.Enumerator.Attr.Quote:
							this._leadingEnd = this._offset;
							this._valueStart = this._offset;
							this._mode = HeaderSegmentCollection.Enumerator.Mode.ValueQuoted;
							break;
						case HeaderSegmentCollection.Enumerator.Attr.Delimiter:
							this._leadingEnd = this._offset;
							this._mode = HeaderSegmentCollection.Enumerator.Mode.Produce;
							break;
						}
						break;
					case HeaderSegmentCollection.Enumerator.Mode.Value:
						switch (attr)
						{
						case HeaderSegmentCollection.Enumerator.Attr.Quote:
							this._mode = HeaderSegmentCollection.Enumerator.Mode.ValueQuoted;
							break;
						case HeaderSegmentCollection.Enumerator.Attr.Delimiter:
							this._valueEnd = this._offset;
							this._trailingStart = this._offset;
							this._mode = HeaderSegmentCollection.Enumerator.Mode.Produce;
							break;
						case HeaderSegmentCollection.Enumerator.Attr.Whitespace:
							this._valueEnd = this._offset;
							this._trailingStart = this._offset;
							this._mode = HeaderSegmentCollection.Enumerator.Mode.Trailing;
							break;
						}
						break;
					case HeaderSegmentCollection.Enumerator.Mode.ValueQuoted:
						switch (attr)
						{
						case HeaderSegmentCollection.Enumerator.Attr.Quote:
							this._mode = HeaderSegmentCollection.Enumerator.Mode.Value;
							break;
						case HeaderSegmentCollection.Enumerator.Attr.Delimiter:
							if (c == '\0')
							{
								this._valueEnd = this._offset;
								this._trailingStart = this._offset;
								this._mode = HeaderSegmentCollection.Enumerator.Mode.Produce;
							}
							break;
						}
						break;
					case HeaderSegmentCollection.Enumerator.Mode.Trailing:
						switch (attr)
						{
						case HeaderSegmentCollection.Enumerator.Attr.Value:
							this._trailingStart = -1;
							this._valueEnd = -1;
							this._mode = HeaderSegmentCollection.Enumerator.Mode.Value;
							break;
						case HeaderSegmentCollection.Enumerator.Attr.Quote:
							this._trailingStart = -1;
							this._valueEnd = -1;
							this._mode = HeaderSegmentCollection.Enumerator.Mode.ValueQuoted;
							break;
						case HeaderSegmentCollection.Enumerator.Attr.Delimiter:
							this._mode = HeaderSegmentCollection.Enumerator.Mode.Produce;
							break;
						}
						break;
					}
				}
				while (this._mode != HeaderSegmentCollection.Enumerator.Mode.Produce);
				return true;
			}

			// Token: 0x060000F0 RID: 240 RVA: 0x0000406F File Offset: 0x0000226F
			public void Reset()
			{
				this._index = 0;
				this._offset = 0;
				this._leadingStart = 0;
				this._leadingEnd = 0;
				this._valueStart = 0;
				this._valueEnd = 0;
			}

			// Token: 0x0400005E RID: 94
			private readonly string[] _headers;

			// Token: 0x0400005F RID: 95
			private int _index;

			// Token: 0x04000060 RID: 96
			private string _header;

			// Token: 0x04000061 RID: 97
			private int _headerLength;

			// Token: 0x04000062 RID: 98
			private int _offset;

			// Token: 0x04000063 RID: 99
			private int _leadingStart;

			// Token: 0x04000064 RID: 100
			private int _leadingEnd;

			// Token: 0x04000065 RID: 101
			private int _valueStart;

			// Token: 0x04000066 RID: 102
			private int _valueEnd;

			// Token: 0x04000067 RID: 103
			private int _trailingStart;

			// Token: 0x04000068 RID: 104
			private HeaderSegmentCollection.Enumerator.Mode _mode;

			// Token: 0x04000069 RID: 105
			private static readonly string[] NoHeaders = new string[0];

			// Token: 0x02000024 RID: 36
			private enum Mode
			{
				// Token: 0x0400006B RID: 107
				Leading,
				// Token: 0x0400006C RID: 108
				Value,
				// Token: 0x0400006D RID: 109
				ValueQuoted,
				// Token: 0x0400006E RID: 110
				Trailing,
				// Token: 0x0400006F RID: 111
				Produce
			}

			// Token: 0x02000025 RID: 37
			private enum Attr
			{
				// Token: 0x04000071 RID: 113
				Value,
				// Token: 0x04000072 RID: 114
				Quote,
				// Token: 0x04000073 RID: 115
				Delimiter,
				// Token: 0x04000074 RID: 116
				Whitespace
			}
		}
	}
}
