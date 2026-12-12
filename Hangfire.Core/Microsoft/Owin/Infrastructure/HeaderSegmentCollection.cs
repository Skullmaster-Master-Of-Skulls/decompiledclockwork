using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Owin.Infrastructure
{
	// Token: 0x02000152 RID: 338
	[GeneratedCode("App_Packages", "")]
	internal struct HeaderSegmentCollection : IEnumerable<HeaderSegment>, IEnumerable, IEquatable<HeaderSegmentCollection>
	{
		// Token: 0x0600092E RID: 2350 RVA: 0x0001DDC8 File Offset: 0x0001BFC8
		public HeaderSegmentCollection(string[] headers)
		{
			this._headers = headers;
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0001DDD4 File Offset: 0x0001BFD4
		public bool Equals(HeaderSegmentCollection other)
		{
			return object.Equals(this._headers, other._headers);
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0001DDE8 File Offset: 0x0001BFE8
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && obj is HeaderSegmentCollection && this.Equals((HeaderSegmentCollection)obj);
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0001DE14 File Offset: 0x0001C014
		public override int GetHashCode()
		{
			if (this._headers == null)
			{
				return 0;
			}
			return this._headers.GetHashCode();
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0001DE30 File Offset: 0x0001C030
		public static bool operator ==(HeaderSegmentCollection left, HeaderSegmentCollection right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0001DE3C File Offset: 0x0001C03C
		public static bool operator !=(HeaderSegmentCollection left, HeaderSegmentCollection right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x0001DE4C File Offset: 0x0001C04C
		public HeaderSegmentCollection.Enumerator GetEnumerator()
		{
			return new HeaderSegmentCollection.Enumerator(this._headers);
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0001DE5C File Offset: 0x0001C05C
		IEnumerator<HeaderSegment> IEnumerable<HeaderSegment>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0001DE6C File Offset: 0x0001C06C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040002E9 RID: 745
		private readonly string[] _headers;

		// Token: 0x02000203 RID: 515
		internal struct Enumerator : IEnumerator<HeaderSegment>, IDisposable, IEnumerator
		{
			// Token: 0x06000CCA RID: 3274 RVA: 0x00029070 File Offset: 0x00027270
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

			// Token: 0x17000349 RID: 841
			// (get) Token: 0x06000CCB RID: 3275 RVA: 0x000290E0 File Offset: 0x000272E0
			public HeaderSegment Current
			{
				get
				{
					return new HeaderSegment(new StringSegment(this._header, this._leadingStart, this._leadingEnd - this._leadingStart), new StringSegment(this._header, this._valueStart, this._valueEnd - this._valueStart));
				}
			}

			// Token: 0x1700034A RID: 842
			// (get) Token: 0x06000CCC RID: 3276 RVA: 0x00029134 File Offset: 0x00027334
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x06000CCD RID: 3277 RVA: 0x00029144 File Offset: 0x00027344
			public void Dispose()
			{
			}

			// Token: 0x06000CCE RID: 3278 RVA: 0x00029148 File Offset: 0x00027348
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

			// Token: 0x06000CCF RID: 3279 RVA: 0x0002949C File Offset: 0x0002769C
			public void Reset()
			{
				this._index = 0;
				this._offset = 0;
				this._leadingStart = 0;
				this._leadingEnd = 0;
				this._valueStart = 0;
				this._valueEnd = 0;
			}

			// Token: 0x04000497 RID: 1175
			private readonly string[] _headers;

			// Token: 0x04000498 RID: 1176
			private int _index;

			// Token: 0x04000499 RID: 1177
			private string _header;

			// Token: 0x0400049A RID: 1178
			private int _headerLength;

			// Token: 0x0400049B RID: 1179
			private int _offset;

			// Token: 0x0400049C RID: 1180
			private int _leadingStart;

			// Token: 0x0400049D RID: 1181
			private int _leadingEnd;

			// Token: 0x0400049E RID: 1182
			private int _valueStart;

			// Token: 0x0400049F RID: 1183
			private int _valueEnd;

			// Token: 0x040004A0 RID: 1184
			private int _trailingStart;

			// Token: 0x040004A1 RID: 1185
			private HeaderSegmentCollection.Enumerator.Mode _mode;

			// Token: 0x040004A2 RID: 1186
			private static readonly string[] NoHeaders = new string[0];

			// Token: 0x02000226 RID: 550
			private enum Mode
			{
				// Token: 0x0400055A RID: 1370
				Leading,
				// Token: 0x0400055B RID: 1371
				Value,
				// Token: 0x0400055C RID: 1372
				ValueQuoted,
				// Token: 0x0400055D RID: 1373
				Trailing,
				// Token: 0x0400055E RID: 1374
				Produce
			}

			// Token: 0x02000227 RID: 551
			private enum Attr
			{
				// Token: 0x04000560 RID: 1376
				Value,
				// Token: 0x04000561 RID: 1377
				Quote,
				// Token: 0x04000562 RID: 1378
				Delimiter,
				// Token: 0x04000563 RID: 1379
				Whitespace
			}
		}
	}
}
