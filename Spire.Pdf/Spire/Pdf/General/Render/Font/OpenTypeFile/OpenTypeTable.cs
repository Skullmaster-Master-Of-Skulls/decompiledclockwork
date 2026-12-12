using System;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x020001E2 RID: 482
	public abstract class OpenTypeTable
	{
		// Token: 0x06000D83 RID: 3459 RVA: 0x000CF52C File Offset: 0x000CE52C
		public OpenTypeTable(OTTag tag, MBOBuffer buf)
		{
			this.m_tag = new OTTag(tag);
			this.m_bufTable = buf;
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x000CF558 File Offset: 0x000CE558
		public virtual uint CalcChecksum()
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
			return this.m_bufTable.CalcChecksum();
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x000CF5A0 File Offset: 0x000CE5A0
		public MBOBuffer GetBuffer()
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
			return this.m_bufTable;
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x000CF5E4 File Offset: 0x000CE5E4
		public virtual OpenTypeTable.DataCache GetCache()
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
			return this.m_cache;
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x000CF628 File Offset: 0x000CE628
		public uint GetLength()
		{
			uint num;
			for (;;)
			{
				num = 0U;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						IL_001E:
						if (this.m_bufTable != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0046;
					case 1:
						num = this.m_bufTable.GetLength();
						num2 = 2;
						continue;
					case 2:
						goto IL_0046;
					}
					break;
					IL_0046:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_001E;
					default:
						goto IL_0066;
					}
				}
			}
			IL_0066:
			if (true)
			{
			}
			if (false)
			{
			}
			return num;
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x000CF6AC File Offset: 0x000CE6AC
		public OTTag GetTag()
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
			return this.m_tag;
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x000CF6F0 File Offset: 0x000CE6F0
		public bool MatchDirectoryEntry(DirectoryEntry de)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00B8:
				num = 2;
				break;
			default:
				if (false)
				{
				}
				goto IL_0048;
			}
			bool flag;
			for (;;)
			{
				IL_001E:
				switch (num)
				{
				case 0:
					return flag;
				case 1:
					flag = false;
					num = 0;
					continue;
				case 2:
					goto IL_00D4;
				case 3:
					goto IL_0077;
				case 4:
					flag = false;
					num = 3;
					continue;
				case 5:
					if (!this.MatchFileOffsetLength(de.offset, de.length))
					{
						num = 1;
						continue;
					}
					return flag;
				case 6:
					if (de.tag != this.m_tag)
					{
						if (true)
						{
						}
						num = 8;
						continue;
					}
					goto IL_00D4;
				case 7:
					if (de.checkSum != this.CalcChecksum())
					{
						num = 4;
						continue;
					}
					goto IL_0077;
				case 8:
					goto IL_0075;
				}
				goto IL_0048;
				IL_0077:
				num = 5;
				continue;
				IL_00D4:
				num = 7;
			}
			IL_0075:
			flag = false;
			goto IL_00B8;
			IL_0048:
			flag = true;
			num = 6;
			goto IL_001E;
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x000CF7F8 File Offset: 0x000CE7F8
		public bool MatchFileOffsetLength(uint offset, uint length)
		{
			bool flag;
			for (;;)
			{
				for (;;)
				{
					flag = true;
					int num = 5;
					for (;;)
					{
						switch (num)
						{
						case 0:
							flag = false;
							num = 7;
							continue;
						case 1:
							goto IL_0044;
						case 2:
							if (offset != (uint)this.m_bufTable.GetFilePos())
							{
								num = 4;
								continue;
							}
							goto IL_0044;
						case 3:
							return false;
						case 4:
							flag = false;
							num = 1;
							continue;
						case 5:
							if (this.m_bufTable == null)
							{
								num = 3;
								continue;
							}
							num = 2;
							continue;
						case 6:
							if (length != this.m_bufTable.GetLength())
							{
								num = 0;
								continue;
							}
							goto IL_00BA;
						case 7:
							goto IL_0091;
						}
						break;
						IL_0044:
						if (true)
						{
						}
						num = 6;
					}
				}
				IL_00BA:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_00D0;
				}
				IL_0091:
				goto IL_00BA;
			}
			return false;
			IL_00D0:
			if (false)
			{
			}
			return flag;
		}

		// Token: 0x04000DE9 RID: 3561
		public MBOBuffer m_bufTable;

		// Token: 0x04000DEA RID: 3562
		protected OpenTypeTable.DataCache m_cache;

		// Token: 0x04000DEB RID: 3563
		public OTTag m_tag;

		// Token: 0x020001E3 RID: 483
		public abstract class DataCache
		{
			// Token: 0x06000D8B RID: 3467
			public abstract OpenTypeTable GenerateTable();

			// Token: 0x04000DEC RID: 3564
			private byte \u25D8\u0089\u00A6\u00A7;

			// Token: 0x04000DED RID: 3565
			private string \u2609\u00B0\u0089\u0099;

			// Token: 0x04000DEE RID: 3566
			private int \u25D8\u008A\u0087\u00AD;

			// Token: 0x04000DEF RID: 3567
			private bool[] \u2593\u00A1\u0096ª;

			// Token: 0x04000DF0 RID: 3568
			private long[] \u25D8\u0090\u0080\u0098;

			// Token: 0x04000DF1 RID: 3569
			protected bool m_bDirty;
		}
	}
}
