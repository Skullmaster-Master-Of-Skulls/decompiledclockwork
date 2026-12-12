using System;
using Spire.Pdf.General.Render.Font.OpenTypeFile;

namespace Spire.Pdf.General.Render.Font.OpenTypeLookup
{
	// Token: 0x02000E96 RID: 3734
	public class ScriptTable
	{
		// Token: 0x06006DCB RID: 28107 RVA: 0x005926D4 File Offset: 0x005916D4
		public ScriptTable(ushort offset, MBOBuffer bufTable)
		{
			this.m_offsetScriptTable = offset;
			this.m_bufTable = bufTable;
		}

		// Token: 0x06006DCC RID: 28108 RVA: 0x005926F8 File Offset: 0x005916F8
		public virtual LangSysTable GetDefaultLangSysTable()
		{
			LangSysTable langSysTable;
			for (;;)
			{
				langSysTable = null;
				if (true)
				{
				}
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0064;
					case 1:
						langSysTable = new LangSysTable(this.m_offsetScriptTable + this.DefaultLangSysOffset, this.m_bufTable);
						num = 0;
						continue;
					case 2:
						if (this.DefaultLangSysOffset != 0)
						{
							num = 1;
							continue;
						}
						return langSysTable;
					}
					break;
				}
			}
			IL_0064:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				break;
			}
			return langSysTable;
		}

		// Token: 0x06006DCD RID: 28109 RVA: 0x00592788 File Offset: 0x00591788
		public ScriptTable.LangSysRecord GetLangSysRecord(uint i)
		{
			ScriptTable.LangSysRecord langSysRecord;
			for (;;)
			{
				langSysRecord = null;
				if (true)
				{
				}
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0089;
					case 1:
						if (i < (uint)this.LangSysCount)
						{
							num = 2;
							continue;
						}
						return langSysRecord;
					case 2:
					{
						uint num2 = (uint)(this.m_offsetScriptTable + 4) + i * 6U;
						langSysRecord = new ScriptTable.LangSysRecord
						{
							LangSysTag = this.m_bufTable.GetTag(num2),
							LangSysOffset = this.m_bufTable.GetUshort(num2 + 4U)
						};
						num = 0;
						continue;
					}
					}
					break;
				}
			}
			IL_0089:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				break;
			}
			return langSysRecord;
		}

		// Token: 0x06006DCE RID: 28110 RVA: 0x00592840 File Offset: 0x00591840
		public virtual LangSysTable GetLangSysTable(ScriptTable.LangSysRecord lsr)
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
			return new LangSysTable(this.m_offsetScriptTable + lsr.LangSysOffset, this.m_bufTable);
		}

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x06006DCF RID: 28111 RVA: 0x00592894 File Offset: 0x00591894
		public ushort DefaultLangSysOffset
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
				return this.m_bufTable.GetUshort((uint)this.m_offsetScriptTable);
			}
		}

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06006DD0 RID: 28112 RVA: 0x005928E0 File Offset: 0x005918E0
		public ushort LangSysCount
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
				return this.m_bufTable.GetUshort((uint)(this.m_offsetScriptTable + 2));
			}
		}

		// Token: 0x04005B59 RID: 23385
		protected MBOBuffer m_bufTable;

		// Token: 0x04005B5A RID: 23386
		protected ushort m_offsetScriptTable;

		// Token: 0x02000E97 RID: 3735
		public enum FieldOffsets
		{
			// Token: 0x04005B5C RID: 23388
			DefaultLangSysOffset,
			// Token: 0x04005B5D RID: 23389
			LangSysCount = 2,
			// Token: 0x04005B5E RID: 23390
			LangSysRecord = 4
		}

		// Token: 0x02000E98 RID: 3736
		public class LangSysRecord
		{
			// Token: 0x04005B5F RID: 23391
			public ushort LangSysOffset;

			// Token: 0x04005B60 RID: 23392
			private float[] \u25D9\u00A7\u0087\u0082;

			// Token: 0x04005B61 RID: 23393
			private long[] \u2460\u00A0\u008F\u0089;

			// Token: 0x04005B62 RID: 23394
			private float \u2609\u0086\u00A7\u0092;

			// Token: 0x04005B63 RID: 23395
			private float[] \u25D8\u008C\u00A5\u00A4;

			// Token: 0x04005B64 RID: 23396
			public OTTag LangSysTag;
		}
	}
}
