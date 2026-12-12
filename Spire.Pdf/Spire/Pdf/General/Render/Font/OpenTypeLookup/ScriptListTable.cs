using System;
using Spire.Pdf.General.Render.Font.OpenTypeFile;

namespace Spire.Pdf.General.Render.Font.OpenTypeLookup
{
	// Token: 0x02000EA6 RID: 3750
	public class ScriptListTable
	{
		// Token: 0x06006DE7 RID: 28135 RVA: 0x005932A8 File Offset: 0x005922A8
		public ScriptListTable(ushort offset, MBOBuffer bufTable)
		{
			this.m_offsetScriptListTable = offset;
			this.m_bufTable = bufTable;
		}

		// Token: 0x06006DE8 RID: 28136 RVA: 0x005932CC File Offset: 0x005922CC
		public ScriptListTable.ScriptRecord GetScriptRecord(uint i)
		{
			ScriptListTable.ScriptRecord scriptRecord;
			for (;;)
			{
				for (;;)
				{
					scriptRecord = null;
					if (true)
					{
					}
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
							{
								if (false)
								{
								}
								uint num2 = (uint)(this.m_offsetScriptListTable + 2) + i * 6U;
								scriptRecord = new ScriptListTable.ScriptRecord
								{
									ScriptTag = this.m_bufTable.GetTag(num2),
									ScriptTableOffset = this.m_bufTable.GetUshort(num2 + 4U)
								};
								num = 2;
								continue;
							}
							}
							break;
						case 1:
							if (i < (uint)this.ScriptCount)
							{
								num = 0;
								continue;
							}
							return scriptRecord;
						case 2:
							return scriptRecord;
						}
						break;
					}
				}
			}
			return scriptRecord;
		}

		// Token: 0x06006DE9 RID: 28137 RVA: 0x00593384 File Offset: 0x00592384
		public virtual ScriptTable GetScriptTable(ScriptListTable.ScriptRecord sr)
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
			return new ScriptTable(this.m_offsetScriptListTable + sr.ScriptTableOffset, this.m_bufTable);
		}

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x06006DEA RID: 28138 RVA: 0x005933D8 File Offset: 0x005923D8
		public ushort ScriptCount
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
				return this.m_bufTable.GetUshort((uint)this.m_offsetScriptListTable);
			}
		}

		// Token: 0x04005B91 RID: 23441
		protected MBOBuffer m_bufTable;

		// Token: 0x04005B92 RID: 23442
		protected ushort m_offsetScriptListTable;

		// Token: 0x02000EA7 RID: 3751
		public enum FieldOffsets
		{
			// Token: 0x04005B94 RID: 23444
			ScriptCount,
			// Token: 0x04005B95 RID: 23445
			ScriptRecords = 2
		}

		// Token: 0x02000EA8 RID: 3752
		public class ScriptRecord
		{
			// Token: 0x04005B96 RID: 23446
			private int \u25D8\u009D\u009F\u009F;

			// Token: 0x04005B97 RID: 23447
			public ushort ScriptTableOffset;

			// Token: 0x04005B98 RID: 23448
			private byte \u2593\u00AC\u00A1\u0088;

			// Token: 0x04005B99 RID: 23449
			private int \u2460\u0082\u0080\u00A2;

			// Token: 0x04005B9A RID: 23450
			private string[] \u25D8\u0096\u0096\u008C;

			// Token: 0x04005B9B RID: 23451
			private int[] \u2609\u0093\u008C\u00A3;

			// Token: 0x04005B9C RID: 23452
			public OTTag ScriptTag;
		}
	}
}
