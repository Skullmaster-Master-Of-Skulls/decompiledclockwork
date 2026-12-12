using System;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x0200036A RID: 874
	public class Table_CFF : OpenTypeTable
	{
		// Token: 0x06001482 RID: 5250 RVA: 0x00104BC8 File Offset: 0x00103BC8
		public Table_CFF(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x00104BE0 File Offset: 0x00103BE0
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_005A;
				case 2:
					goto IL_006F;
				}
				if (true)
				{
				}
				if (this.m_cache != null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 1;
					continue;
				}
				IL_005A:
				this.m_cache = new Table_CFF.CFF_cache();
				num = 2;
			}
			IL_006F:
			return this.m_cache;
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06001484 RID: 5252 RVA: 0x00104C64 File Offset: 0x00103C64
		public byte hdrSize
		{
			get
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
				return this.m_bufTable.GetByte(2U);
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06001485 RID: 5253 RVA: 0x00104CAC File Offset: 0x00103CAC
		public byte major
		{
			get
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
				return this.m_bufTable.GetByte(0U);
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06001486 RID: 5254 RVA: 0x00104CF4 File Offset: 0x00103CF4
		public byte minor
		{
			get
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
				return this.m_bufTable.GetByte(1U);
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06001487 RID: 5255 RVA: 0x00104D3C File Offset: 0x00103D3C
		public byte offSize
		{
			get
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
				return this.m_bufTable.GetByte(3U);
			}
		}

		// Token: 0x0200036B RID: 875
		public class CFF_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06001488 RID: 5256 RVA: 0x00104D84 File Offset: 0x00103D84
			public override OpenTypeTable GenerateTable()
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
				return null;
			}
		}

		// Token: 0x0200036C RID: 876
		public enum FieldOffsets
		{
			// Token: 0x0400142B RID: 5163
			major,
			// Token: 0x0400142C RID: 5164
			minor,
			// Token: 0x0400142D RID: 5165
			hdrSize,
			// Token: 0x0400142E RID: 5166
			offSize
		}
	}
}
