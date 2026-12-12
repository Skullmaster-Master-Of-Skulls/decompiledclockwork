using System;
using Spire.Xls.Core.Spreadsheet.Collections;

namespace Spire.Xls.Collections
{
	// Token: 0x0200001A RID: 26
	public class HyperLinksCollection : XlsHyperLinksCollection
	{
		// Token: 0x06000219 RID: 537 RVA: 0x00012998 File Offset: 0x00011998
		internal HyperLinksCollection(spr\u2158 A_0, object A_1)
			: base(A_0, A_1)
		{
		}

		// Token: 0x0600021A RID: 538 RVA: 0x000129B0 File Offset: 0x000119B0
		internal HyperLinksCollection(spr\u2158 A_0, object A_1, bool A_2)
			: base(A_0, A_1, A_2)
		{
		}

		// Token: 0x170000E4 RID: 228
		public HyperLink this[int index]
		{
			get
			{
				int num = 9;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (index > base.Count - 1)
						{
							num2 = 3;
							continue;
						}
						goto IL_00A4;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005B;
						}
						if (false)
						{
						}
						if (true)
						{
						}
						break;
					case 2:
						num2 = 0;
						continue;
					case 3:
						goto IL_00A2;
					}
					goto IL_0057;
					IL_005B:
					num2 = 2;
					continue;
					IL_0057:
					if (index >= 0)
					{
						goto IL_005B;
					}
					break;
				}
				IL_0065:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("嘾⽀❂⁄㽆", num), RecordTableEnumerator.b("椾\u2040⽂い≆楈⡊ⱌⅎ㽐㱒⅔睖㭘㹚絜㍞Ѡ\u1062ᙤ䝦ᵨ\u036a౬Ů兰䍲啴ᙶ\u1778ὺ嵼\u187e\uf380\ue682\ue484\uf386\uec88力권ﮎ戀\uf292ﮔ랖\uda98\uf49a\ue89c\uf19e햠莢袤螦風", num));
				IL_00A2:
				goto IL_0065;
				IL_00A4:
				return base.List[index];
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00012A88 File Offset: 0x00011A88
		public HyperLink Add(CellRange range)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return (HyperLink)base.Add(range);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00012AD0 File Offset: 0x00011AD0
		public new int Add(HyperLink link)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return base.Add(link);
		}

		/// <summary>
		/// Gets hyperlinks for the specified range.
		/// </summary>
		/// <param name="range">range object.</param>
		/// <returns></returns>
		// Token: 0x0600021E RID: 542 RVA: 0x00012B14 File Offset: 0x00011B14
		public HyperLinksCollection GetRangeHyperlinks(CellRange range)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return (HyperLinksCollection)base.GetRangeHyperlinks(range);
		}
	}
}
