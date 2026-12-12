using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000232 RID: 562
	public class Table_loca : OpenTypeTable
	{
		// Token: 0x06000EFC RID: 3836 RVA: 0x000DC060 File Offset: 0x000DB060
		public Table_loca(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
			this.ᜀ = -1;
			this.ᜁ = -1;
			this.ᜂ = -1;
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x000DC08C File Offset: 0x000DB08C
		protected int Format(OTFont fontOwner)
		{
			int num = 8;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					Table_head table_head;
					this.ᜀ = table_head.indexToLocFormat;
					num2 = 3;
					continue;
				}
				case 1:
				{
					Table_head table_head;
					if (table_head != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00C1;
				}
				case 2:
				{
					Table_head table_head = (Table_head)fontOwner.GetTable(PdfNamedAction.b("\uee85\ued87\ueb89\ue88b", num));
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C1;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				}
				case 3:
					goto IL_0069;
				}
				if (this.ᜀ != -1)
				{
					break;
				}
				if (true)
				{
				}
				num2 = 2;
			}
			IL_0069:
			IL_00C1:
			return (int)this.ᜀ;
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x000DC160 File Offset: 0x000DB160
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 1;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					switch (num)
					{
					case 0:
						goto IL_0065;
					case 2:
						this.m_cache = new Table_loca.loca_cache();
						goto IL_005D;
					}
					if (this.m_cache == null)
					{
						num = 2;
						continue;
					}
					goto IL_0071;
				}
				IL_005D:
				num = 0;
			}
			IL_0065:
			IL_0071:
			return this.m_cache;
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x000DC1E4 File Offset: 0x000DB1E4
		public bool GetEntryGlyf(int indexGlyph, out int offsStart, out int length, OTFont fontOwner)
		{
			switch (0)
			{
			default:
			{
				int num2;
				int num5;
				for (;;)
				{
					offsStart = -1;
					length = -1;
					int num = 16;
					for (;;)
					{
						int num4;
						int num6;
						switch (num)
						{
						case 0:
						{
							int num3;
							if (num2 >= num3)
							{
								num = 2;
								continue;
							}
							num = 4;
							continue;
						}
						case 1:
							goto IL_01EE;
						case 2:
							goto IL_0212;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00CD;
							default:
								goto IL_0140;
							}
							break;
						case 4:
							if (num4 >= 0)
							{
								goto IL_00CD;
							}
							goto IL_0094;
						case 5:
						{
							int num3;
							if (num4 != num3)
							{
								num = 18;
								continue;
							}
							goto IL_014C;
						}
						case 6:
						{
							if (!this.ᜀ(indexGlyph + 1, out num4, fontOwner))
							{
								num = 1;
								continue;
							}
							int num3 = this.LengthGlyf(fontOwner);
							num = 13;
							continue;
						}
						case 7:
							if (num5 < 0)
							{
								num = 3;
								continue;
							}
							goto IL_0217;
						case 8:
							num = 0;
							continue;
						case 9:
						{
							int num3;
							if (num4 > num3)
							{
								num = 10;
								continue;
							}
							goto IL_014C;
						}
						case 10:
							goto IL_0094;
						case 11:
							if (num2 >= 0)
							{
								if (true)
								{
								}
								num = 8;
								continue;
							}
							return false;
						case 12:
							num = 6;
							continue;
						case 13:
						{
							int num3;
							if (num3 == -1)
							{
								num = 14;
								continue;
							}
							num = 11;
							continue;
						}
						case 14:
							return false;
						case 15:
							num = 9;
							continue;
						case 16:
							if (this.ᜀ(indexGlyph, out num2, fontOwner))
							{
								num = 12;
								continue;
							}
							return false;
						case 17:
							if (indexGlyph == num6 - 2)
							{
								num = 19;
								continue;
							}
							return false;
						case 18:
							goto IL_0128;
						case 19:
							num = 5;
							continue;
						}
						break;
						IL_0094:
						num6 = this.NumEntry(fontOwner);
						num = 17;
						continue;
						IL_00CD:
						num = 15;
						continue;
						IL_014C:
						num5 = num4 - num2;
						num = 7;
					}
				}
				return false;
				IL_0128:
				return false;
				IL_0140:
				if (false)
				{
				}
				return false;
				IL_01EE:
				return false;
				IL_0212:
				return false;
				IL_0217:
				offsStart = num2;
				length = num5;
				return true;
			}
			}
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x000DC410 File Offset: 0x000DB410
		private bool ᜀ(int A_0, out int A_1, OTFont A_2)
		{
			for (;;)
			{
				A_1 = -1;
				int num = this.NumEntry(A_2);
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						int num4;
						if ((long)(num3 + num4) > (long)((ulong)base.GetLength()))
						{
							num2 = 10;
							continue;
						}
						num2 = 9;
						continue;
					}
					case 1:
						goto IL_00F4;
					case 2:
						goto IL_00B8;
					case 3:
					{
						if (A_0 >= num)
						{
							num2 = 11;
							continue;
						}
						int num4 = this.SizeEntry(A_2);
						num2 = 7;
						continue;
					}
					case 4:
						if (A_0 >= 0)
						{
							num2 = 6;
							continue;
						}
						return false;
					case 5:
						if (num == -1)
						{
							num2 = 8;
							continue;
						}
						num2 = 4;
						continue;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_011A;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 7:
					{
						int num4;
						if (num4 == -1)
						{
							goto IL_011A;
						}
						if (true)
						{
						}
						int num3 = num4 * A_0;
						num2 = 0;
						continue;
					}
					case 8:
						return false;
					case 9:
					{
						int num4;
						if (num4 == 2)
						{
							num2 = 12;
							continue;
						}
						int num3;
						A_1 = (int)this.m_bufTable.GetUint((uint)num3);
						num2 = 1;
						continue;
					}
					case 10:
						return false;
					case 11:
						goto IL_0144;
					case 12:
					{
						int num3;
						A_1 = (int)(2 * this.m_bufTable.GetUshort((uint)num3));
						num2 = 2;
						continue;
					}
					case 13:
						return false;
					}
					break;
					IL_011A:
					num2 = 13;
				}
			}
			return false;
			IL_00B8:
			IL_00F4:
			return true;
			IL_0144:
			return false;
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x000DC5A0 File Offset: 0x000DB5A0
		protected int LengthGlyf(OTFont fontOwner)
		{
			int num = 19;
			int num2 = 2;
			for (;;)
			{
				DirectoryEntry directoryEntry;
				switch (num2)
				{
				case 0:
					goto IL_00B7;
				case 1:
					if (directoryEntry != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00B9;
				case 3:
					if (true)
					{
					}
					directoryEntry = fontOwner.GetDirectoryEntry(PdfNamedAction.b("\uf690ﾒ\uec94\uf196", num));
					num2 = 1;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B7;
					default:
						goto IL_0074;
					}
					break;
				}
				if (this.ᜁ == -1)
				{
					num2 = 3;
					continue;
				}
				goto IL_00B9;
				IL_00B7:
				this.ᜁ = (int)directoryEntry.length;
				num2 = 4;
			}
			IL_0074:
			if (false)
			{
			}
			IL_00B9:
			return this.ᜁ;
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x000DC66C File Offset: 0x000DB66C
		public int NumEntry(OTFont fontOwner)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				num = this.SizeEntry(fontOwner);
				if (num == -1)
				{
					return -1;
				}
				break;
			}
			return (int)((ulong)this.m_bufTable.GetLength() / (ulong)((long)num));
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x000DC6C8 File Offset: 0x000DB6C8
		protected int NumGlyph(OTFont fontOwner)
		{
			int num = 5;
			int num2 = 2;
			for (;;)
			{
				Table_maxp table_maxp;
				switch (num2)
				{
				case 0:
					if (table_maxp != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_00C1;
				case 1:
					table_maxp = (Table_maxp)fontOwner.GetTable(PdfNamedAction.b("\uee82\ue484ﾆ麗", num));
					num2 = 0;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BF;
					default:
						goto IL_007F;
					}
					break;
				case 4:
					goto IL_00BF;
				}
				if (this.ᜂ == -1)
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				goto IL_00C1;
				IL_00BF:
				this.ᜂ = (int)table_maxp.NumGlyphs;
				num2 = 3;
			}
			IL_007F:
			if (false)
			{
			}
			IL_00C1:
			return this.ᜂ;
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x000DC79C File Offset: 0x000DB79C
		protected int SizeEntry(OTFont fontOwner)
		{
			for (;;)
			{
				IL_003C:
				this.Format(fontOwner);
				int num = 5;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return 4;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							num = 3;
							continue;
						case 1:
							return -1;
						case 2:
							goto IL_007E;
						case 3:
							if (this.ᜀ != 1)
							{
								num = 1;
								continue;
							}
							goto IL_005E;
						case 4:
							if (this.ᜀ != 0)
							{
								if (true)
								{
								}
								num = 2;
								continue;
							}
							return 2;
						case 5:
							if (this.ᜀ != 0)
							{
								num = 0;
								continue;
							}
							goto IL_005E;
						}
						goto IL_003C;
						IL_005E:
						num = 4;
						break;
					}
				}
			}
			IL_007E:
			return 4;
		}

		// Token: 0x04000F9A RID: 3994
		protected const int ValueInvalid = -1;

		// Token: 0x04000F9B RID: 3995
		private short ᜀ;

		// Token: 0x04000F9C RID: 3996
		private int ᜁ;

		// Token: 0x04000F9D RID: 3997
		private int ᜂ;

		// Token: 0x02000233 RID: 563
		public class loca_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06000F05 RID: 3845 RVA: 0x000DC85C File Offset: 0x000DB85C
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
	}
}
