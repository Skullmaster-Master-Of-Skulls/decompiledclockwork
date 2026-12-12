using System;
using System.CodeDom.Compiler;

namespace Microsoft.Owin.Infrastructure
{
	// Token: 0x02000151 RID: 337
	[GeneratedCode("App_Packages", "")]
	internal struct HeaderSegment : IEquatable<HeaderSegment>
	{
		// Token: 0x06000926 RID: 2342 RVA: 0x0001DCDC File Offset: 0x0001BEDC
		public HeaderSegment(StringSegment formatting, StringSegment data)
		{
			this._formatting = formatting;
			this._data = data;
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x0001DCEC File Offset: 0x0001BEEC
		public StringSegment Formatting
		{
			get
			{
				return this._formatting;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x0001DCF4 File Offset: 0x0001BEF4
		public StringSegment Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0001DCFC File Offset: 0x0001BEFC
		public bool Equals(HeaderSegment other)
		{
			return this._formatting.Equals(other._formatting) && this._data.Equals(other._data);
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0001DD40 File Offset: 0x0001BF40
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && obj is HeaderSegment && this.Equals((HeaderSegment)obj);
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0001DD6C File Offset: 0x0001BF6C
		public override int GetHashCode()
		{
			return (this._formatting.GetHashCode() * 397) ^ this._data.GetHashCode();
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0001DDAC File Offset: 0x0001BFAC
		public static bool operator ==(HeaderSegment left, HeaderSegment right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x0001DDB8 File Offset: 0x0001BFB8
		public static bool operator !=(HeaderSegment left, HeaderSegment right)
		{
			return !left.Equals(right);
		}

		// Token: 0x040002E7 RID: 743
		private readonly StringSegment _formatting;

		// Token: 0x040002E8 RID: 744
		private readonly StringSegment _data;
	}
}
