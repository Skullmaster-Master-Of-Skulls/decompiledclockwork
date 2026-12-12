using System;
using Spire.Pdf.General.Render.Font.OpenTypeFile;

namespace Spire.Pdf.General.Render.Font.OpenTypeLookup
{
	// Token: 0x02000EAD RID: 3757
	public class LangSysTable
	{
		// Token: 0x06006DF7 RID: 28151 RVA: 0x00593A04 File Offset: 0x00592A04
		public LangSysTable(ushort offset, MBOBuffer bufTable)
		{
			this.m_offsetLangSysTable = offset;
			this.m_bufTable = bufTable;
		}

		// Token: 0x06006DF8 RID: 28152 RVA: 0x00593A28 File Offset: 0x00592A28
		public ushort GetFeatureIndex(uint i)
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
			uint num = (uint)(this.m_offsetLangSysTable + 6) + i * 2U;
			return this.m_bufTable.GetUshort(num);
		}

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06006DF9 RID: 28153 RVA: 0x00593A7C File Offset: 0x00592A7C
		public ushort FeatureCount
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
				return this.m_bufTable.GetUshort((uint)(this.m_offsetLangSysTable + 4));
			}
		}

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06006DFA RID: 28154 RVA: 0x00593ACC File Offset: 0x00592ACC
		public ushort LookupOrder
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
				return this.m_bufTable.GetUshort((uint)this.m_offsetLangSysTable);
			}
		}

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06006DFB RID: 28155 RVA: 0x00593B18 File Offset: 0x00592B18
		public ushort ReqFeatureIndex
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
				return this.m_bufTable.GetUshort((uint)(this.m_offsetLangSysTable + 2));
			}
		}

		// Token: 0x04005BAC RID: 23468
		protected MBOBuffer m_bufTable;

		// Token: 0x04005BAD RID: 23469
		protected ushort m_offsetLangSysTable;

		// Token: 0x02000EAE RID: 3758
		public enum FieldOffsets
		{
			// Token: 0x04005BAF RID: 23471
			FeatureCount = 4,
			// Token: 0x04005BB0 RID: 23472
			FeatureIndexArray = 6,
			// Token: 0x04005BB1 RID: 23473
			LookupOrder = 0,
			// Token: 0x04005BB2 RID: 23474
			ReqFeatureIndex = 2
		}
	}
}
