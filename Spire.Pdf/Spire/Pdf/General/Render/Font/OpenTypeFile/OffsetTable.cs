using System;
using System.Collections;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000374 RID: 884
	public class OffsetTable
	{
		// Token: 0x060014C1 RID: 5313 RVA: 0x00106500 File Offset: 0x00105500
		public OffsetTable(MBOBuffer buf)
		{
			this.m_buf = buf;
			this.DirectoryEntries = new ArrayList();
		}

		// Token: 0x060014C2 RID: 5314 RVA: 0x00106528 File Offset: 0x00105528
		public OffsetTable(OTFixed version, ushort nTables)
		{
			this.m_buf = new MBOBuffer(12U);
			this.sfntVersion = version;
			this.numTables = nTables;
			if (nTables != 0)
			{
				this.searchRange = util.MaxPower2LE(nTables) * 16;
				this.entrySelector = util.Log2(util.MaxPower2LE(nTables));
				this.rangeShift = nTables * 16 - this.searchRange;
			}
			this.DirectoryEntries = new ArrayList();
		}

		// Token: 0x060014C3 RID: 5315 RVA: 0x0010659C File Offset: 0x0010559C
		public uint CalcDirectoryEntriesChecksum()
		{
			uint num;
			for (;;)
			{
				num = 0U;
				int num2 = 0;
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0054;
					case 1:
						return num;
					case 2:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AD;
						default:
							if (false)
							{
							}
							goto IL_0054;
						}
						break;
					case 3:
					{
						if (num2 >= this.DirectoryEntries.Count)
						{
							num3 = 1;
							continue;
						}
						DirectoryEntry directoryEntry = (DirectoryEntry)this.DirectoryEntries[num2];
						num += directoryEntry.tag + directoryEntry.checkSum + directoryEntry.offset + directoryEntry.length;
						num2++;
						goto IL_00AD;
					}
					}
					break;
					IL_0054:
					num3 = 3;
					continue;
					IL_00AD:
					num3 = 0;
				}
			}
			return num;
		}

		// Token: 0x060014C4 RID: 5316 RVA: 0x00106664 File Offset: 0x00105664
		public uint CalcOffsetTableChecksum()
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
			return this.m_buf.CalcChecksum();
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x060014C5 RID: 5317 RVA: 0x001066AC File Offset: 0x001056AC
		// (set) Token: 0x060014C6 RID: 5318 RVA: 0x001066F4 File Offset: 0x001056F4
		public ushort entrySelector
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
				return this.m_buf.GetUshort(8U);
			}
			set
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
				this.m_buf.SetUshort(value, 8U);
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x060014C7 RID: 5319 RVA: 0x0010673C File Offset: 0x0010573C
		// (set) Token: 0x060014C8 RID: 5320 RVA: 0x00106784 File Offset: 0x00105784
		public ushort numTables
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
				return this.m_buf.GetUshort(4U);
			}
			set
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
				this.m_buf.SetUshort(value, 4U);
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x060014C9 RID: 5321 RVA: 0x001067CC File Offset: 0x001057CC
		// (set) Token: 0x060014CA RID: 5322 RVA: 0x00106814 File Offset: 0x00105814
		public ushort rangeShift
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
				return this.m_buf.GetUshort(10U);
			}
			set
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
				this.m_buf.SetUshort(value, 10U);
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x060014CB RID: 5323 RVA: 0x00106860 File Offset: 0x00105860
		// (set) Token: 0x060014CC RID: 5324 RVA: 0x001068A8 File Offset: 0x001058A8
		public ushort searchRange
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
				return this.m_buf.GetUshort(6U);
			}
			set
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
				this.m_buf.SetUshort(value, 6U);
			}
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x060014CD RID: 5325 RVA: 0x001068F0 File Offset: 0x001058F0
		// (set) Token: 0x060014CE RID: 5326 RVA: 0x00106938 File Offset: 0x00105938
		public OTFixed sfntVersion
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.m_buf.GetFixed(0U);
			}
			set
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
				this.m_buf.SetFixed(value, 0U);
			}
		}

		// Token: 0x04001449 RID: 5193
		public ArrayList DirectoryEntries;

		// Token: 0x0400144A RID: 5194
		public MBOBuffer m_buf;

		// Token: 0x02000375 RID: 885
		public enum FieldOffsets
		{
			// Token: 0x0400144C RID: 5196
			entrySelector = 8,
			// Token: 0x0400144D RID: 5197
			numTables = 4,
			// Token: 0x0400144E RID: 5198
			rangeShift = 10,
			// Token: 0x0400144F RID: 5199
			searchRange = 6,
			// Token: 0x04001450 RID: 5200
			sfntVersion = 0
		}
	}
}
