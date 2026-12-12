using System;
using System.CodeDom.Compiler;

namespace Microsoft.Owin.Infrastructure
{
	// Token: 0x02000021 RID: 33
	[GeneratedCode("App_Packages", "")]
	internal struct HeaderSegment : IEquatable<HeaderSegment>
	{
		// Token: 0x060000DA RID: 218 RVA: 0x00003B36 File Offset: 0x00001D36
		public HeaderSegment(StringSegment formatting, StringSegment data)
		{
			this._formatting = formatting;
			this._data = data;
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00003B46 File Offset: 0x00001D46
		public StringSegment Formatting
		{
			get
			{
				return this._formatting;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00003B4E File Offset: 0x00001D4E
		public StringSegment Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00003B58 File Offset: 0x00001D58
		public bool Equals(HeaderSegment other)
		{
			return this._formatting.Equals(other._formatting) && this._data.Equals(other._data);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00003B93 File Offset: 0x00001D93
		public override bool Equals(object obj)
		{
			return !object.ReferenceEquals(null, obj) && obj is HeaderSegment && this.Equals((HeaderSegment)obj);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00003BB8 File Offset: 0x00001DB8
		public override int GetHashCode()
		{
			return (this._formatting.GetHashCode() * 397) ^ this._data.GetHashCode();
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00003BF4 File Offset: 0x00001DF4
		public static bool operator ==(HeaderSegment left, HeaderSegment right)
		{
			return left.Equals(right);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00003BFE File Offset: 0x00001DFE
		public static bool operator !=(HeaderSegment left, HeaderSegment right)
		{
			return !left.Equals(right);
		}

		// Token: 0x0400005B RID: 91
		private readonly StringSegment _formatting;

		// Token: 0x0400005C RID: 92
		private readonly StringSegment _data;
	}
}
