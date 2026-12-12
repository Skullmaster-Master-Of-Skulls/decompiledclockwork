using System;

namespace System.Xml
{
	// Token: 0x020000AF RID: 175
	internal class IncrementalReadDummyDecoder : IncrementalReadDecoder
	{
		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x00016206 File Offset: 0x00014406
		internal override int DecodedCount
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x00016209 File Offset: 0x00014409
		internal override bool IsFull
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x0001620C File Offset: 0x0001440C
		internal override void SetNextOutputBuffer(Array array, int offset, int len)
		{
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x0001620E File Offset: 0x0001440E
		internal override int Decode(char[] chars, int startPos, int len)
		{
			return len;
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00016211 File Offset: 0x00014411
		internal override int Decode(string str, int startPos, int len)
		{
			return len;
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00016214 File Offset: 0x00014414
		internal override void Reset()
		{
		}
	}
}
