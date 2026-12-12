using System;
using Spire.Pdf.General.Render.Font.OpenTypeFile;

namespace Spire.Pdf.General.Render.Font.OpenTypeLookup
{
	// Token: 0x02000EA4 RID: 3748
	public class LookupListTable
	{
		// Token: 0x06006DE3 RID: 28131 RVA: 0x00593114 File Offset: 0x00592114
		public LookupListTable(ushort offset, MBOBuffer bufTable, OTTag tag)
		{
			this.m_offsetLookupListTable = offset;
			this.m_bufTable = bufTable;
			this.m_tag = tag;
		}

		// Token: 0x06006DE4 RID: 28132 RVA: 0x0059313C File Offset: 0x0059213C
		public ushort GetLookupOffset(uint i)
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
			return this.m_bufTable.GetUshort((uint)(this.m_offsetLookupListTable + 2) + i * 2U);
		}

		// Token: 0x06006DE5 RID: 28133 RVA: 0x00593190 File Offset: 0x00592190
		public virtual LookupTable GetLookupTable(uint i)
		{
			LookupTable lookupTable;
			for (;;)
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					lookupTable = null;
					num = 0;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (i < (uint)this.LookupCount)
						{
							num = 4;
							continue;
						}
						return lookupTable;
					case 1:
					{
						ushort num2;
						lookupTable = new LookupTable(num2, this.m_bufTable, this.m_tag);
						num = 3;
						continue;
					}
					case 2:
					{
						ushort num2;
						if ((long)(num2 + 6) <= (long)((ulong)this.m_bufTable.GetLength()))
						{
							num = 1;
							continue;
						}
						return lookupTable;
					}
					case 3:
						return lookupTable;
					case 4:
					{
						ushort num2 = this.m_offsetLookupListTable + this.GetLookupOffset(i);
						num = 2;
						continue;
					}
					}
					break;
				}
			}
			return lookupTable;
		}

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x06006DE6 RID: 28134 RVA: 0x0059325C File Offset: 0x0059225C
		public ushort LookupCount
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
				return this.m_bufTable.GetUshort((uint)this.m_offsetLookupListTable);
			}
		}

		// Token: 0x04005B8B RID: 23435
		protected MBOBuffer m_bufTable;

		// Token: 0x04005B8C RID: 23436
		protected ushort m_offsetLookupListTable;

		// Token: 0x04005B8D RID: 23437
		protected OTTag m_tag;

		// Token: 0x02000EA5 RID: 3749
		public enum FieldOffsets
		{
			// Token: 0x04005B8F RID: 23439
			LookupArray = 2,
			// Token: 0x04005B90 RID: 23440
			LookupCount = 0
		}
	}
}
