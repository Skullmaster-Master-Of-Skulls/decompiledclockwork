using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000060 RID: 96
	internal struct StringReference
	{
		// Token: 0x170000CC RID: 204
		public char this[int i]
		{
			get
			{
				return this._chars[i];
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x00018987 File Offset: 0x00016B87
		public char[] Chars
		{
			get
			{
				return this._chars;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0001898F File Offset: 0x00016B8F
		public int StartIndex
		{
			get
			{
				return this._startIndex;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x00018997 File Offset: 0x00016B97
		public int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0001899F File Offset: 0x00016B9F
		public StringReference(char[] chars, int startIndex, int length)
		{
			this._chars = chars;
			this._startIndex = startIndex;
			this._length = length;
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x000189B6 File Offset: 0x00016BB6
		public override string ToString()
		{
			return new string(this._chars, this._startIndex, this._length);
		}

		// Token: 0x040001F5 RID: 501
		private readonly char[] _chars;

		// Token: 0x040001F6 RID: 502
		private readonly int _startIndex;

		// Token: 0x040001F7 RID: 503
		private readonly int _length;
	}
}
