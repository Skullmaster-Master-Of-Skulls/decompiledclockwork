using System;
using Spire.Pdf.General.Render.Font.OpenTypeFile;

namespace Spire.Pdf.General.Render.Font.OpenTypeLookup
{
	// Token: 0x02000EA1 RID: 3745
	public class FeatureListTable
	{
		// Token: 0x06006DDE RID: 28126 RVA: 0x00592F54 File Offset: 0x00591F54
		public FeatureListTable(ushort offset, MBOBuffer bufTable)
		{
			this.m_offsetFeatureListTable = offset;
			this.m_bufTable = bufTable;
		}

		// Token: 0x06006DDF RID: 28127 RVA: 0x00592F78 File Offset: 0x00591F78
		public FeatureListTable.FeatureRecord GetFeatureRecord(uint i)
		{
			FeatureListTable.FeatureRecord featureRecord;
			for (;;)
			{
				featureRecord = null;
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						IL_00B9:
						uint num2;
						featureRecord = new FeatureListTable.FeatureRecord
						{
							FeatureTag = this.m_bufTable.GetTag(num2),
							FeatureTableOffset = this.m_bufTable.GetUshort(num2 + 4U)
						};
						num = 1;
						continue;
					}
					case 1:
						goto IL_00BB;
					case 2:
					{
						uint num2 = (uint)(this.m_offsetFeatureListTable + 2) + i * 6U;
						num = 3;
						continue;
					}
					case 3:
					{
						uint num2;
						if (num2 + 6U <= this.m_bufTable.GetLength())
						{
							num = 0;
							continue;
						}
						goto IL_00BB;
					}
					case 4:
						if (true)
						{
						}
						if (i < (uint)this.FeatureCount)
						{
							num = 2;
							continue;
						}
						goto IL_00BB;
					}
					break;
					IL_00BB:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B9;
					default:
						goto IL_00D1;
					}
				}
			}
			IL_00D1:
			if (false)
			{
			}
			return featureRecord;
		}

		// Token: 0x06006DE0 RID: 28128 RVA: 0x00593060 File Offset: 0x00592060
		public virtual FeatureTable GetFeatureTable(FeatureListTable.FeatureRecord fr)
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
			return new FeatureTable(this.m_offsetFeatureListTable + fr.FeatureTableOffset, this.m_bufTable);
		}

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x06006DE1 RID: 28129 RVA: 0x005930B4 File Offset: 0x005920B4
		public ushort FeatureCount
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
				return this.m_bufTable.GetUshort((uint)this.m_offsetFeatureListTable);
			}
		}

		// Token: 0x04005B81 RID: 23425
		protected MBOBuffer m_bufTable;

		// Token: 0x04005B82 RID: 23426
		protected ushort m_offsetFeatureListTable;

		// Token: 0x02000EA2 RID: 3746
		public class FeatureRecord
		{
			// Token: 0x04005B83 RID: 23427
			private long \u2593\u00A6\u00A2\u00A9;

			// Token: 0x04005B84 RID: 23428
			private long[] \u2460\u00A5\u0087\u0095;

			// Token: 0x04005B85 RID: 23429
			private int \u25D8ª\u00A4\u009B;

			// Token: 0x04005B86 RID: 23430
			public ushort FeatureTableOffset;

			// Token: 0x04005B87 RID: 23431
			public OTTag FeatureTag;
		}

		// Token: 0x02000EA3 RID: 3747
		public enum FieldOffsets
		{
			// Token: 0x04005B89 RID: 23433
			FeatureCount,
			// Token: 0x04005B8A RID: 23434
			FeatureRecordArray = 2
		}
	}
}
