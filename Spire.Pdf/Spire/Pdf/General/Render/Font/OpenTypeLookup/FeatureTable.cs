using System;
using Spire.Pdf.General.Render.Font.OpenTypeFile;

namespace Spire.Pdf.General.Render.Font.OpenTypeLookup
{
	// Token: 0x02000E9F RID: 3743
	public class FeatureTable
	{
		// Token: 0x06006DDA RID: 28122 RVA: 0x00592E40 File Offset: 0x00591E40
		public FeatureTable(ushort offset, MBOBuffer bufTable)
		{
			this.m_offsetFeatureTable = offset;
			this.m_bufTable = bufTable;
		}

		// Token: 0x06006DDB RID: 28123 RVA: 0x00592E64 File Offset: 0x00591E64
		public ushort GetLookupListIndex(uint i)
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
			uint num = (uint)(this.m_offsetFeatureTable + 4) + i * 2U;
			return this.m_bufTable.GetUshort(num);
		}

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x06006DDC RID: 28124 RVA: 0x00592EB8 File Offset: 0x00591EB8
		public ushort FeatureParams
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
				return this.m_bufTable.GetUshort((uint)this.m_offsetFeatureTable);
			}
		}

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x06006DDD RID: 28125 RVA: 0x00592F04 File Offset: 0x00591F04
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
				return this.m_bufTable.GetUshort((uint)(this.m_offsetFeatureTable + 2));
			}
		}

		// Token: 0x04005B7B RID: 23419
		protected MBOBuffer m_bufTable;

		// Token: 0x04005B7C RID: 23420
		protected ushort m_offsetFeatureTable;

		// Token: 0x02000EA0 RID: 3744
		public enum FieldOffsets
		{
			// Token: 0x04005B7E RID: 23422
			FeatureParams,
			// Token: 0x04005B7F RID: 23423
			LookupCount = 2,
			// Token: 0x04005B80 RID: 23424
			LookupListIndexArray = 4
		}
	}
}
