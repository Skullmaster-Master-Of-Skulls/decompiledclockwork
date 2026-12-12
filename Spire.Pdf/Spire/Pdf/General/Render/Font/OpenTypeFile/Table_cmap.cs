using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x0200037B RID: 891
	public class Table_cmap : OpenTypeTable
	{
		// Token: 0x06001563 RID: 5475 RVA: 0x00109CA0 File Offset: 0x00108CA0
		public Table_cmap(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x00109CB8 File Offset: 0x00108CB8
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0070;
				case 1:
					this.m_cache = new Table_cmap.cmap_cache(this);
					num = 0;
					continue;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0070;
				default:
					if (false)
					{
					}
					if (this.m_cache != null)
					{
						goto IL_0072;
					}
					num = 1;
					break;
				}
			}
			IL_0070:
			IL_0072:
			return this.m_cache;
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x00109D40 File Offset: 0x00108D40
		public Table_cmap.EncodingTableEntry GetEncodingTableEntry(uint i)
		{
			Table_cmap.EncodingTableEntry encodingTableEntry;
			for (;;)
			{
				IL_001C:
				uint num = 8U;
				encodingTableEntry = null;
				for (;;)
				{
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 4;
							continue;
						case 1:
							goto IL_00A9;
						case 2:
							encodingTableEntry = new Table_cmap.EncodingTableEntry
							{
								platformID = this.m_bufTable.GetUshort(4U + i * num),
								encodingID = this.m_bufTable.GetUshort(4U + i * num + 2U),
								offset = this.m_bufTable.GetUint(4U + i * num + 4U)
							};
							num2 = 1;
							continue;
						case 3:
							if (i < (uint)this.NumberOfEncodingTables)
							{
								if (true)
								{
								}
								num2 = 0;
								continue;
							}
							goto IL_00DA;
						case 4:
							if (4U + (i + 1U) * num <= this.m_bufTable.GetLength())
							{
								num2 = 2;
								continue;
							}
							goto IL_00DA;
						}
						goto IL_001C;
					}
					IL_00DA:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_00F0;
					}
					IL_00A9:
					goto IL_00DA;
				}
			}
			IL_00F0:
			if (false)
			{
			}
			return encodingTableEntry;
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x00109E44 File Offset: 0x00108E44
		public Table_cmap.EncodingTableEntry GetEncodingTableEntry(ushort platformID, ushort encodingID)
		{
			Table_cmap.EncodingTableEntry encodingTableEntry;
			for (;;)
			{
				uint num = 0U;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (encodingTableEntry.platformID == platformID)
						{
							num2 = 5;
							continue;
						}
						goto IL_0046;
					case 1:
						goto IL_00D0;
					case 2:
						goto IL_00B1;
					case 3:
						return encodingTableEntry;
					case 4:
						if (num >= (uint)this.NumberOfEncodingTables)
						{
							num2 = 1;
							continue;
						}
						encodingTableEntry = this.GetEncodingTableEntry(num);
						num2 = 8;
						continue;
					case 5:
						num2 = 9;
						continue;
					case 6:
						if (true)
						{
						}
						num2 = 0;
						continue;
					case 7:
						goto IL_00B1;
					case 8:
						if (encodingTableEntry != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_0046;
					case 9:
						if (encodingTableEntry.encodingID != encodingID)
						{
							goto IL_0046;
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
							num2 = 3;
							continue;
						}
						break;
					}
					break;
					IL_0046:
					num += 1U;
					num2 = 7;
					continue;
					IL_00B1:
					num2 = 4;
				}
			}
			return encodingTableEntry;
			IL_00D0:
			return null;
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x00109F58 File Offset: 0x00108F58
		public virtual Table_cmap.Subtable GetSubtable(Table_cmap.EncodingTableEntry ete)
		{
			for (;;)
			{
				Table_cmap.Subtable subtable = null;
				ushort num = ushort.MaxValue;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return subtable;
					case 1:
					{
						ushort num3;
						switch (num3)
						{
						case 0:
							goto IL_00E5;
						case 1:
						case 3:
						case 5:
						case 7:
						case 9:
						case 11:
							return subtable;
						case 2:
							goto IL_003A;
						case 4:
							goto IL_00CB;
						case 6:
							goto IL_002D;
						case 8:
							goto IL_010F;
						case 10:
							goto IL_00BE;
						case 12:
							goto IL_00D8;
						default:
							num2 = 3;
							continue;
						}
						break;
					}
					case 2:
					{
						try
						{
							num = this.m_bufTable.GetUshort(ete.offset);
							goto IL_0047;
						}
						catch
						{
							goto IL_0047;
						}
						goto IL_010F;
						IL_0047:
						ushort num3 = num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BC;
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
						goto IL_00BC;
					}
					break;
					IL_00BC:
					num2 = 0;
				}
			}
			IL_002D:
			return new Table_cmap.Format6(ete, this.m_bufTable);
			IL_003A:
			return new Table_cmap.Format2(ete, this.m_bufTable);
			IL_00BE:
			return new Table_cmap.Format10(ete, this.m_bufTable);
			IL_00CB:
			return new Table_cmap.Format4(ete, this.m_bufTable);
			IL_00D8:
			return new Table_cmap.Format12(ete, this.m_bufTable);
			IL_00E5:
			return new Table_cmap.Format0(ete, this.m_bufTable);
			IL_010F:
			if (true)
			{
			}
			return new Table_cmap.Format8(ete, this.m_bufTable);
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x0010A0AC File Offset: 0x001090AC
		public Table_cmap.Subtable GetSubtable(ushort platformID, ushort encodingID)
		{
			Table_cmap.Subtable subtable = null;
			try
			{
				for (;;)
				{
					Table_cmap.EncodingTableEntry encodingTableEntry = this.GetEncodingTableEntry(platformID, encodingID);
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_004C;
						case 1:
							subtable = this.GetSubtable(encodingTableEntry);
							num = 0;
							continue;
						case 2:
							goto IL_0070;
						case 3:
							if (encodingTableEntry != null)
							{
								num = 1;
								continue;
							}
							goto IL_004C;
						}
						break;
						IL_004C:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num = 2;
							break;
						}
					}
				}
				IL_0070:;
			}
			catch
			{
			}
			if (true)
			{
			}
			return subtable;
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06001569 RID: 5481 RVA: 0x0010A154 File Offset: 0x00109154
		public ushort NumberOfEncodingTables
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
				return this.m_bufTable.GetUshort(2U);
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x0600156A RID: 5482 RVA: 0x0010A19C File Offset: 0x0010919C
		public ushort TableVersionNumber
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
				return this.m_bufTable.GetUshort(0U);
			}
		}

		// Token: 0x0200037C RID: 892
		public class cmap_cache : OpenTypeTable.DataCache
		{
			// Token: 0x0600156B RID: 5483 RVA: 0x0010A1E4 File Offset: 0x001091E4
			public cmap_cache(Table_cmap OwnerTable)
			{
				for (uint num = 0U; num < (uint)OwnerTable.NumberOfEncodingTables; num += 1U)
				{
					Table_cmap.EncodingTableEntry encodingTableEntry = OwnerTable.GetEncodingTableEntry(num);
					Table_cmap.Subtable subtable = OwnerTable.GetSubtable(encodingTableEntry);
					Table_cmap.cmap_cache.CachedSubtable cachedSubtable = new Table_cmap.cmap_cache.CachedSubtable(encodingTableEntry.platformID, encodingTableEntry.encodingID)
					{
						m_CharToGlyphMap = subtable.GetMap()
					};
					this.ᜀ.Add(cachedSubtable);
				}
			}

			// Token: 0x0600156C RID: 5484 RVA: 0x0010A258 File Offset: 0x00109258
			public void AddChar(ushort platID, ushort encID, BigUn charcode, ushort glyphID)
			{
				int num = 15;
				for (;;)
				{
					Table_cmap.cmap_cache.CachedSubtable subtable = this.ᜀ.GetSubtable(platID, encID);
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							if (subtable == null)
							{
								num2 = 3;
								continue;
							}
							num2 = 4;
							continue;
						case 1:
						{
							uint[] array = new uint[(uint)charcode + 1U];
							Buffer.BlockCopy(subtable.m_CharToGlyphMap, 0, array, 0, subtable.m_CharToGlyphMap.Length * 4);
							subtable.m_CharToGlyphMap = array;
							num2 = 2;
							continue;
						}
						case 2:
							goto IL_0093;
						case 3:
							goto IL_004E;
						case 4:
							if ((ulong)(uint)charcode >= (ulong)((long)subtable.m_CharToGlyphMap.Length))
							{
								num2 = 1;
								continue;
							}
							goto IL_00D3;
						}
						break;
					}
				}
				IL_004E:
				throw new ApplicationException(PdfNamedAction.b("ﺌ搜\uf390\ue792\uf494\uf596\uf598ﺚ붜\uf19e캠힢薤솦욨\udeaa쎬쮮", num));
				IL_0093:
				IL_00D3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0093;
				default:
				{
					if (false)
					{
					}
					Table_cmap.cmap_cache.CachedSubtable subtable;
					subtable.m_CharToGlyphMap[(int)((UIntPtr)(uint)charcode)] = (uint)glyphID;
					this.m_bDirty = true;
					return;
				}
				}
			}

			// Token: 0x0600156D RID: 5485 RVA: 0x0010A36C File Offset: 0x0010936C
			public void AddSubtable(ushort platID, ushort encID)
			{
				int num = 7;
				if (this.ᜀ.GetSubtable(platID, encID) != null)
				{
					for (;;)
					{
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0042;
						}
					}
					IL_0042:
					if (false)
					{
					}
					throw new ApplicationException(PdfNamedAction.b("\ue484\uf386ﶈ\uee8a\ue08cﾎ\ue590\uf692\uf194랖\ued98\uf49a붜ﺞ얠잢薤쎦\udca8\udbaa솬욮튰튲솴튶馸좺좼\uddbe뗀ꋂꟄꯆ곈", num));
				}
				this.ᜀ.Add(new Table_cmap.cmap_cache.CachedSubtable(platID, encID));
				this.m_bDirty = true;
			}

			// Token: 0x0600156E RID: 5486 RVA: 0x0010A3F0 File Offset: 0x001093F0
			protected byte[] GenerateFormat0Subtable(uint[] map, ushort language)
			{
				MBOBuffer mbobuffer;
				for (;;)
				{
					mbobuffer = new MBOBuffer(262U);
					mbobuffer.SetUshort(0, 0U);
					mbobuffer.SetUshort(262, 2U);
					mbobuffer.SetUshort(language, 4U);
					int num = 0;
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0081:
						num2 = 1;
						break;
					default:
						if (false)
						{
						}
						num2 = 3;
						break;
					}
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (num >= 256)
							{
								goto IL_0081;
							}
							if (true)
							{
							}
							mbobuffer.SetByte((byte)map[num], (uint)(6 + num));
							num++;
							num2 = 2;
							continue;
						case 1:
							goto IL_008C;
						case 2:
							goto IL_0071;
						case 3:
							goto IL_0071;
						}
						break;
						IL_0071:
						num2 = 0;
					}
				}
				IL_008C:
				return mbobuffer.GetBuffer();
			}

			// Token: 0x0600156F RID: 5487 RVA: 0x0010A4B8 File Offset: 0x001094B8
			protected byte[] GenerateFormat12Subtable(uint[] map)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_02DA:
					goto IL_040D;
				default:
					if (false)
					{
					}
					switch (0)
					{
					default:
						goto IL_00C0;
					}
					break;
				}
				int num;
				uint num2;
				ArrayList arrayList;
				Table_cmap.cmap_cache.segment12 segment;
				MBOBuffer mbobuffer;
				bool flag;
				for (;;)
				{
					IL_0039:
					int num3;
					switch (num)
					{
					case 0:
						goto IL_036F;
					case 1:
						goto IL_021F;
					case 2:
						if (map[(int)((UIntPtr)num2)] + 1U == map[(int)((IntPtr)((long)((ulong)(num2 + 1U))))])
						{
							num = 27;
							continue;
						}
						goto IL_010B;
					case 3:
						goto IL_02C9;
					case 4:
						if (num3 >= arrayList.Count)
						{
							num = 3;
							continue;
						}
						segment = (Table_cmap.cmap_cache.segment12)arrayList[num3];
						mbobuffer.SetUint(segment.startCharCode, (uint)(16 + num3 * 12));
						mbobuffer.SetUint(segment.endCharCode, (uint)(16 + num3 * 12 + 4));
						mbobuffer.SetUint(segment.startGlyphID, (uint)(16 + num3 * 12 + 8));
						num3++;
						num = 18;
						continue;
					case 5:
						goto IL_02A4;
					case 6:
						goto IL_0224;
					case 7:
					{
						if ((ulong)num2 >= (ulong)((long)map.Length))
						{
							num = 22;
							continue;
						}
						flag = false;
						uint num4 = num2;
						num = 30;
						continue;
					}
					case 8:
						num = 13;
						continue;
					case 9:
						goto IL_014C;
					case 10:
						if ((ulong)num2 < (ulong)((long)(map.Length - 2)))
						{
							num = 11;
							continue;
						}
						num = 19;
						continue;
					case 11:
						num = 20;
						continue;
					case 12:
						num2 = segment.startCharCode;
						num = 10;
						continue;
					case 13:
						goto IL_036F;
					case 14:
						if ((ulong)num2 != (ulong)((long)(map.Length - 2)))
						{
							num = 21;
							continue;
						}
						goto IL_010B;
					case 15:
					{
						uint num4;
						segment.startCharCode = num4;
						flag = true;
						num = 6;
						continue;
					}
					case 16:
						goto IL_0123;
					case 17:
						goto IL_0224;
					case 18:
						goto IL_02A4;
					case 19:
						if ((ulong)num2 == (ulong)((long)(map.Length - 1)))
						{
							num = 24;
							continue;
						}
						goto IL_036F;
					case 20:
						goto IL_02DA;
					case 21:
						num2 += 1U;
						num = 1;
						continue;
					case 22:
						goto IL_0247;
					case 23:
						goto IL_014C;
					case 24:
						segment.endCharCode = num2;
						num = 0;
						continue;
					case 25:
					{
						uint num4;
						if ((ulong)num4 >= (ulong)((long)map.Length))
						{
							num = 17;
							continue;
						}
						num = 29;
						continue;
					}
					case 26:
						if (flag)
						{
							num = 12;
							continue;
						}
						goto IL_0247;
					case 27:
						if (true)
						{
						}
						num = 14;
						continue;
					case 28:
						goto IL_036F;
					case 29:
					{
						uint num4;
						if (map[(int)((UIntPtr)num4)] != 0U)
						{
							num = 15;
							continue;
						}
						num4 += 1U;
						num = 16;
						continue;
					}
					case 30:
						goto IL_0123;
					case 31:
						if ((ulong)num2 >= (ulong)((long)(map.Length - 1)))
						{
							num = 8;
							continue;
						}
						num = 2;
						continue;
					}
					goto IL_00C0;
					IL_010B:
					segment.endCharCode = num2;
					num = 28;
					continue;
					IL_0123:
					num = 25;
					continue;
					IL_014C:
					num = 7;
					continue;
					IL_0224:
					num = 26;
					continue;
					IL_0247:
					uint num5 = (uint)(16 + 12 * arrayList.Count);
					mbobuffer = new MBOBuffer(num5);
					mbobuffer.SetUshort(12, 0U);
					mbobuffer.SetUshort(0, 2U);
					mbobuffer.SetUint(num5, 4U);
					mbobuffer.SetUint(0U, 8U);
					mbobuffer.SetUint((uint)arrayList.Count, 12U);
					num3 = 0;
					num = 5;
					continue;
					IL_02A4:
					num = 4;
					continue;
					IL_036F:
					segment.startGlyphID = map[(int)((UIntPtr)segment.startCharCode)];
					arrayList.Add(segment);
					num2 = segment.endCharCode + 1U;
					segment = new Table_cmap.cmap_cache.segment12();
					num = 9;
				}
				IL_021F:
				goto IL_040D;
				IL_02C9:
				return mbobuffer.GetBuffer();
				IL_00C0:
				flag = false;
				num2 = 0U;
				arrayList = new ArrayList();
				segment = new Table_cmap.cmap_cache.segment12();
				num = 23;
				goto IL_0039;
				IL_040D:
				num = 31;
				goto IL_0039;
			}

			// Token: 0x06001570 RID: 5488 RVA: 0x0010A904 File Offset: 0x00109904
			protected byte[] GenerateFormat4Subtable(uint[] map)
			{
				switch (0)
				{
				default:
				{
					MBOBuffer mbobuffer;
					for (;;)
					{
						bool flag = false;
						uint num = 0U;
						ArrayList arrayList = new ArrayList();
						Table_cmap.cmap_cache.segment4 segment = new Table_cmap.cmap_cache.segment4();
						int num2 = 40;
						for (;;)
						{
							ushort num3;
							int num4;
							int num5;
							bool flag2;
							int num7;
							uint num9;
							Table_cmap.cmap_cache.segment4 segment5;
							uint num12;
							uint num14;
							uint num15;
							ushort num18;
							uint num23;
							uint num24;
							uint num25;
							switch (num2)
							{
							case 0:
								goto IL_0C89;
							case 1:
								if (num == 65535U)
								{
									num2 = 66;
									continue;
								}
								goto IL_0701;
							case 2:
								if (num < 65535U)
								{
									num2 = 20;
									continue;
								}
								num2 = 1;
								continue;
							case 3:
								if ((int)num3 >= num4)
								{
									num2 = 54;
									continue;
								}
								segment.glyphIdArray[(int)num3] = (ushort)map[(int)(segment.startCode + num3)];
								num3 += 1;
								num2 = 25;
								continue;
							case 4:
							{
								Table_cmap.cmap_cache.segment4 segment2 = new Table_cmap.cmap_cache.segment4
								{
									startCode = ushort.MaxValue,
									endCode = ushort.MaxValue,
									idDelta = 1
								};
								arrayList.Add(segment2);
								num2 = 50;
								continue;
							}
							case 5:
								goto IL_0445;
							case 6:
								goto IL_0C00;
							case 7:
								if (num5 + 3 < map.Length)
								{
									num2 = 86;
									continue;
								}
								goto IL_045C;
							case 8:
								if (num5 + 1 < map.Length)
								{
									num2 = 58;
									continue;
								}
								goto IL_0559;
							case 9:
							{
								uint num6;
								segment.startCode = (ushort)num6;
								flag = true;
								num2 = 65;
								continue;
							}
							case 10:
							{
								uint num6;
								if ((ulong)num6 >= (ulong)((long)map.Length))
								{
									num2 = 51;
									continue;
								}
								goto IL_0828;
							}
							case 11:
								if (flag2)
								{
									num2 = 4;
									continue;
								}
								goto IL_09C7;
							case 12:
								goto IL_0C61;
							case 13:
								num2 = 37;
								continue;
							case 14:
								goto IL_0C24;
							case 15:
								num2 = 31;
								continue;
							case 16:
								goto IL_0C4B;
							case 17:
							{
								if (num7 >= arrayList.Count)
								{
									num2 = 70;
									continue;
								}
								Table_cmap.cmap_cache.segment4 segment3 = (Table_cmap.cmap_cache.segment4)arrayList[num7];
								num2 = 73;
								continue;
							}
							case 18:
								goto IL_0623;
							case 19:
							{
								Table_cmap.cmap_cache.segment4 segment4 = (Table_cmap.cmap_cache.segment4)arrayList[arrayList.Count - 1];
								num2 = 80;
								continue;
							}
							case 20:
							{
								uint num8;
								segment.endCode = (ushort)((uint)segment.startCode + num8 - 1U);
								num = (uint)segment.endCode;
								num2 = 82;
								continue;
							}
							case 21:
								goto IL_037F;
							case 22:
								goto IL_0A6F;
							case 23:
								goto IL_045C;
							case 24:
								num = (uint)segment.startCode;
								num2 = 2;
								continue;
							case 25:
								goto IL_0A6F;
							case 26:
								num2 = 34;
								continue;
							case 27:
								if ((ulong)num9 >= (ulong)((long)arrayList.Count))
								{
									num2 = 55;
									continue;
								}
								segment5 = (Table_cmap.cmap_cache.segment4)arrayList[(int)num9];
								num2 = 56;
								continue;
							case 28:
								goto IL_07CF;
							case 29:
								num2 = 48;
								continue;
							case 30:
								if ((ushort)(map[num5 + 1] + 1U) == (ushort)map[num5 + 2])
								{
									num2 = 42;
									continue;
								}
								goto IL_0559;
							case 31:
								if (map[num5 + 1] != 0U)
								{
									num2 = 84;
									continue;
								}
								goto IL_045C;
							case 32:
							{
								short num10 = (short)(map[(int)segment.startCode] - (uint)segment.startCode);
								uint num8 = 1U;
								int num11 = (int)(segment.startCode + 1);
								num2 = 61;
								continue;
							}
							case 33:
							{
								short num10;
								int num11;
								if ((ushort)(num11 + (int)num10) == (ushort)map[num11])
								{
									num2 = 47;
									continue;
								}
								goto IL_04BE;
							}
							case 34:
								goto IL_045C;
							case 35:
								if (num5 + 2 < map.Length)
								{
									num2 = 13;
									continue;
								}
								num2 = 8;
								continue;
							case 36:
							{
								Table_cmap.cmap_cache.segment4 segment6;
								if (segment6.glyphIdArray != null)
								{
									num2 = 69;
									continue;
								}
								goto IL_0445;
							}
							case 37:
								if ((ushort)(map[num5] + 1U) == (ushort)map[num5 + 1])
								{
									num2 = 94;
									continue;
								}
								goto IL_0559;
							case 38:
								goto IL_0559;
							case 39:
							{
								int num11;
								if (num11 >= map.Length)
								{
									num2 = 78;
									continue;
								}
								num2 = 33;
								continue;
							}
							case 40:
								goto IL_0C61;
							case 41:
								if (num < 65535U)
								{
									num2 = 89;
									continue;
								}
								num2 = 71;
								continue;
							case 42:
								num2 = 87;
								continue;
							case 43:
								flag2 = false;
								num2 = 6;
								continue;
							case 44:
								goto IL_095F;
							case 45:
							{
								uint num8;
								if (num8 >= num12)
								{
									num2 = 24;
									continue;
								}
								num = (uint)segment.startCode;
								num2 = 41;
								continue;
							}
							case 46:
								goto IL_0623;
							case 47:
							{
								uint num8;
								num8 += 1U;
								int num11;
								num11++;
								num2 = 81;
								continue;
							}
							case 48:
								if (num5 + 1 < map.Length)
								{
									num2 = 15;
									continue;
								}
								goto IL_03B1;
							case 49:
								if (true)
								{
								}
								if (num5 >= map.Length)
								{
									num2 = 23;
									continue;
								}
								num2 = 98;
								continue;
							case 50:
								goto IL_09C7;
							case 51:
								goto IL_0AE4;
							case 52:
								goto IL_095F;
							case 53:
								goto IL_045C;
							case 54:
								arrayList.Add(segment);
								num = (uint)(segment.endCode + 1);
								segment = new Table_cmap.cmap_cache.segment4();
								num2 = 68;
								continue;
							case 55:
							{
								uint num13 = num14 + (uint)(2 * arrayList.Count);
								num15 = 0U;
								num2 = 14;
								continue;
							}
							case 56:
								if (segment5.glyphIdArray != null)
								{
									num2 = 62;
									continue;
								}
								goto IL_03DA;
							case 57:
								goto IL_0701;
							case 58:
								num2 = 75;
								continue;
							case 59:
								goto IL_03DA;
							case 60:
							{
								if ((ulong)num15 >= (ulong)((long)arrayList.Count))
								{
									num2 = 16;
									continue;
								}
								Table_cmap.cmap_cache.segment4 segment6 = (Table_cmap.cmap_cache.segment4)arrayList[(int)num15];
								num2 = 36;
								continue;
							}
							case 61:
								goto IL_08B2;
							case 62:
							{
								int num16;
								segment5.idRangeOffset = (ushort)(((long)arrayList.Count - (long)((ulong)num9) + (long)num16) * 2L);
								num16 += segment5.glyphIdArray.Length;
								num2 = 59;
								continue;
							}
							case 63:
								goto IL_037F;
							case 64:
								goto IL_0C89;
							case 65:
								goto IL_0AE4;
							case 66:
								segment.endCode = ushort.MaxValue;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0828;
								default:
									if (false)
									{
									}
									num2 = 57;
									continue;
								}
								break;
							case 67:
							{
								if ((ulong)num >= (ulong)((long)map.Length))
								{
									num2 = 88;
									continue;
								}
								flag = false;
								uint num6 = num;
								num2 = 83;
								continue;
							}
							case 68:
								goto IL_0C61;
							case 69:
							{
								uint num17 = 0U;
								num2 = 64;
								continue;
							}
							case 70:
							{
								mbobuffer = new MBOBuffer((uint)num18);
								ushort num19 = (ushort)(arrayList.Count * 2);
								ushort num20 = 2 * util.MaxPower2LE((ushort)arrayList.Count);
								ushort num21 = util.Log2(num20 / 2);
								ushort num22 = num19 - num20;
								mbobuffer.SetUshort(4, 0U);
								mbobuffer.SetUshort(num18, 2U);
								mbobuffer.SetUshort(0, 4U);
								mbobuffer.SetUshort(num19, 6U);
								mbobuffer.SetUshort(num20, 8U);
								mbobuffer.SetUshort(num21, 10U);
								mbobuffer.SetUshort(num22, 12U);
								num23 = 14U;
								num24 = (uint)(14 + 2 * arrayList.Count + 2);
								num25 = num24 + (uint)(2 * arrayList.Count);
								num14 = num25 + (uint)(2 * arrayList.Count);
								int num16 = 0;
								num9 = 0U;
								num2 = 74;
								continue;
							}
							case 71:
								if (num == 65535U)
								{
									num2 = 97;
									continue;
								}
								goto IL_037F;
							case 72:
								if (flag)
								{
									num2 = 32;
									continue;
								}
								goto IL_0934;
							case 73:
							{
								Table_cmap.cmap_cache.segment4 segment3;
								if (segment3.glyphIdArray != null)
								{
									num2 = 76;
									continue;
								}
								goto IL_08D9;
							}
							case 74:
								goto IL_07CF;
							case 75:
								if ((ushort)(map[num5] + 1U) != (ushort)map[num5 + 1])
								{
									num2 = 38;
									continue;
								}
								goto IL_045C;
							case 76:
							{
								Table_cmap.cmap_cache.segment4 segment3;
								num18 += (ushort)(segment3.glyphIdArray.Length * 2);
								num2 = 92;
								continue;
							}
							case 77:
								goto IL_0C24;
							case 78:
								goto IL_04BE;
							case 79:
							{
								uint num6;
								if (map[(int)((UIntPtr)num6)] != 0U)
								{
									num2 = 9;
									continue;
								}
								num6 += 1U;
								num2 = 95;
								continue;
							}
							case 80:
							{
								Table_cmap.cmap_cache.segment4 segment4;
								if (segment4.endCode == 65535)
								{
									num2 = 43;
									continue;
								}
								goto IL_0C00;
							}
							case 81:
								goto IL_08B2;
							case 82:
								goto IL_0701;
							case 83:
								goto IL_08F0;
							case 84:
								goto IL_03B1;
							case 85:
							{
								Table_cmap.cmap_cache.segment4 segment6;
								uint num17;
								if ((ulong)num17 >= (ulong)((long)segment6.glyphIdArray.Length))
								{
									num2 = 5;
									continue;
								}
								uint num13;
								mbobuffer.SetUshort(segment6.glyphIdArray[(int)((UIntPtr)num17)], num13);
								num13 += 2U;
								num17 += 1U;
								num2 = 0;
								continue;
							}
							case 86:
								num2 = 30;
								continue;
							case 87:
								if ((ushort)(map[num5 + 2] + 1U) == (ushort)map[num5 + 3])
								{
									num2 = 26;
									continue;
								}
								goto IL_0559;
							case 88:
								goto IL_0934;
							case 89:
								segment.endCode = (ushort)((uint)segment.startCode + num12 - 1U);
								num = (uint)segment.endCode;
								num2 = 21;
								continue;
							case 90:
								if ((ushort)(map[num5 + 1] + 1U) == (ushort)map[num5 + 2])
								{
									num2 = 93;
									continue;
								}
								goto IL_0559;
							case 91:
							{
								uint num8;
								if (num8 == 1U)
								{
									num2 = 99;
									continue;
								}
								goto IL_045C;
							}
							case 92:
								goto IL_08D9;
							case 93:
								num2 = 53;
								continue;
							case 94:
								num2 = 90;
								continue;
							case 95:
								goto IL_08F0;
							case 96:
								if (arrayList.Count != 0)
								{
									num2 = 19;
									continue;
								}
								goto IL_0C00;
							case 97:
								segment.endCode = ushort.MaxValue;
								num2 = 63;
								continue;
							case 98:
								if (map[num5] == 0U)
								{
									num2 = 29;
									continue;
								}
								num2 = 35;
								continue;
							case 99:
								num5 = (int)(segment.startCode + 1);
								num2 = 52;
								continue;
							}
							break;
							IL_037F:
							num4 = (int)(segment.endCode - segment.startCode + 1);
							segment.glyphIdArray = new ushort[num4];
							num3 = 0;
							num2 = 22;
							continue;
							IL_03B1:
							num2 = 7;
							continue;
							IL_03DA:
							mbobuffer.SetUshort(segment5.endCode, num23 + num9 * 2U);
							mbobuffer.SetUshort(segment5.startCode, num24 + num9 * 2U);
							mbobuffer.SetShort(segment5.idDelta, num25 + num9 * 2U);
							mbobuffer.SetUshort(segment5.idRangeOffset, num14 + num9 * 2U);
							num9 += 1U;
							num2 = 28;
							continue;
							IL_0445:
							num15 += 1U;
							num2 = 77;
							continue;
							IL_045C:
							num2 = 45;
							continue;
							IL_04BE:
							num12 = 1U;
							num2 = 91;
							continue;
							IL_0559:
							num12 += 1U;
							num5++;
							num2 = 44;
							continue;
							IL_0623:
							num2 = 17;
							continue;
							IL_0701:
							segment.idDelta = (short)(map[(int)segment.startCode] - (uint)segment.startCode);
							arrayList.Add(segment);
							num = (uint)(segment.endCode + 1);
							segment = new Table_cmap.cmap_cache.segment4();
							num2 = 12;
							continue;
							IL_07CF:
							num2 = 27;
							continue;
							IL_0828:
							num2 = 79;
							continue;
							IL_08B2:
							num2 = 39;
							continue;
							IL_08D9:
							num7++;
							num2 = 18;
							continue;
							IL_08F0:
							num2 = 10;
							continue;
							IL_0934:
							flag2 = true;
							num2 = 96;
							continue;
							IL_095F:
							num2 = 49;
							continue;
							IL_09C7:
							num18 = (ushort)(16 + 8 * arrayList.Count);
							num7 = 0;
							num2 = 46;
							continue;
							IL_0A6F:
							num2 = 3;
							continue;
							IL_0AE4:
							num2 = 72;
							continue;
							IL_0C00:
							num2 = 11;
							continue;
							IL_0C24:
							num2 = 60;
							continue;
							IL_0C61:
							num2 = 67;
							continue;
							IL_0C89:
							num2 = 85;
						}
					}
					IL_0C4B:
					return mbobuffer.GetBuffer();
				}
				}
			}

			// Token: 0x06001571 RID: 5489 RVA: 0x0010B5E8 File Offset: 0x0010A5E8
			public override OpenTypeTable GenerateTable()
			{
				int num = 18;
				switch (0)
				{
				default:
				{
					int num2 = 8;
					MBOBuffer mbobuffer;
					MBOBuffer mbobuffer2;
					for (;;)
					{
						ArrayList arrayList;
						uint num4;
						Table_cmap.cmap_cache.CachedSubtable cachedSubtable;
						int num5;
						byte[] array2;
						uint num7;
						int num8;
						switch (num2)
						{
						case 0:
						{
							int num3;
							if (num3 >= this.ᜀ.Count)
							{
								num2 = 10;
								continue;
							}
							byte[] array = (byte[])arrayList[num3];
							num4 += (uint)array.Length;
							num3++;
							num2 = 9;
							continue;
						}
						case 1:
							if (true)
							{
							}
							goto IL_027B;
						case 2:
							if (cachedSubtable.m_platID == 1)
							{
								num2 = 21;
								continue;
							}
							goto IL_01D6;
						case 3:
							goto IL_00F3;
						case 4:
							goto IL_012F;
						case 5:
						{
							mbobuffer = new MBOBuffer();
							sprK sprK = new sprK();
							MemoryStream memoryStream = sprK.ᜁ();
							num2 = 7;
							continue;
						}
						case 6:
							if (cachedSubtable.m_encID == 10)
							{
								num2 = 23;
								continue;
							}
							goto IL_02AA;
						case 7:
							try
							{
								MemoryStream memoryStream;
								memoryStream.Capacity = (int)memoryStream.Length;
								byte[] buffer = memoryStream.GetBuffer();
								mbobuffer.SetBuf(buffer);
								goto IL_02F8;
							}
							finally
							{
								num2 = 2;
								for (;;)
								{
									MemoryStream memoryStream;
									switch (num2)
									{
									case 0:
										goto IL_04CC;
									case 1:
										((IDisposable)memoryStream).Dispose();
										num2 = 0;
										continue;
									}
									if (memoryStream == null)
									{
										break;
									}
									num2 = 1;
								}
								IL_04CC:;
							}
							goto IL_04CF;
						case 9:
							goto IL_00C7;
						case 10:
							goto IL_04CF;
						case 11:
						{
							num4 = 4U;
							num4 += (uint)(8 * this.ᜀ.Count);
							int num3 = 0;
							num2 = 16;
							continue;
						}
						case 12:
							if (num5 >= this.ᜀ.Count)
							{
								num2 = 11;
								continue;
							}
							array2 = null;
							cachedSubtable = (Table_cmap.cmap_cache.CachedSubtable)this.ᜀ[num5];
							num2 = 29;
							continue;
						case 13:
						{
							int num6;
							if (num6 >= this.ᜀ.Count)
							{
								num2 = 28;
								continue;
							}
							byte[] array3 = (byte[])arrayList[num6];
							byte[] buffer2;
							Buffer.BlockCopy(array3, 0, buffer2, (int)num7, array3.Length);
							num7 += (uint)array3.Length;
							num6++;
							num2 = 1;
							continue;
						}
						case 14:
							goto IL_00F3;
						case 15:
							goto IL_0442;
						case 16:
							goto IL_00C7;
						case 17:
							array2 = this.GenerateFormat0Subtable(cachedSubtable.m_CharToGlyphMap, 0);
							num2 = 14;
							continue;
						case 18:
							goto IL_027B;
						case 19:
						{
							if (num8 >= this.ᜀ.Count)
							{
								num2 = 25;
								continue;
							}
							Table_cmap.cmap_cache.CachedSubtable cachedSubtable2 = (Table_cmap.cmap_cache.CachedSubtable)this.ᜀ[num8];
							uint num9 = (uint)(4 + num8 * 8);
							mbobuffer2.SetUshort(cachedSubtable2.m_platID, num9);
							mbobuffer2.SetUshort(cachedSubtable2.m_encID, num9 + 2U);
							mbobuffer2.SetUint(num7, num9 + 4U);
							byte[] array4 = (byte[])arrayList[num8];
							num7 += (uint)array4.Length;
							num8++;
							num2 = 24;
							continue;
						}
						case 20:
							if (cachedSubtable.m_encID == 0)
							{
								num2 = 17;
								continue;
							}
							goto IL_01D6;
						case 21:
							num2 = 20;
							continue;
						case 22:
							goto IL_00F3;
						case 23:
							array2 = this.GenerateFormat12Subtable(cachedSubtable.m_CharToGlyphMap);
							num2 = 3;
							continue;
						case 24:
							goto IL_012F;
						case 25:
						{
							byte[] buffer2 = mbobuffer2.GetBuffer();
							num7 = (uint)(4 + 8 * this.ᜀ.Count);
							int num6 = 0;
							num2 = 18;
							continue;
						}
						case 26:
							num2 = 6;
							continue;
						case 27:
							goto IL_0442;
						case 28:
							goto IL_02A5;
						case 29:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02A5;
							default:
								if (false)
								{
								}
								if (cachedSubtable.m_platID == 3)
								{
									num2 = 26;
									continue;
								}
								goto IL_02AA;
							}
							break;
						}
						if (this.ᜁ)
						{
							num2 = 5;
							continue;
						}
						arrayList = new ArrayList();
						num5 = 0;
						num2 = 15;
						continue;
						IL_00C7:
						num2 = 0;
						continue;
						IL_00F3:
						arrayList.Add(array2);
						num5++;
						num2 = 27;
						continue;
						IL_012F:
						num2 = 19;
						continue;
						IL_01D6:
						array2 = this.GenerateFormat4Subtable(cachedSubtable.m_CharToGlyphMap);
						num2 = 22;
						continue;
						IL_027B:
						num2 = 13;
						continue;
						IL_02AA:
						num2 = 2;
						continue;
						IL_0442:
						num2 = 12;
						continue;
						IL_04CF:
						mbobuffer2 = new MBOBuffer(num4);
						mbobuffer2.SetUshort(0, 0U);
						mbobuffer2.SetUshort((ushort)this.ᜀ.Count, 2U);
						num7 = (uint)(4 + 8 * this.ᜀ.Count);
						num8 = 0;
						num2 = 4;
					}
					IL_02A5:
					return new Table_cmap(PdfNamedAction.b("\uf38fﾑ\uf593\ue695", num), mbobuffer2);
					IL_02F8:
					return new Table_cmap(PdfNamedAction.b("\uf38fﾑ\uf593\ue695", num), mbobuffer);
				}
				}
			}

			// Token: 0x06001572 RID: 5490 RVA: 0x0010BB3C File Offset: 0x0010AB3C
			public ushort MapCharToGlyph(ushort platID, ushort encID, BigUn charcode)
			{
				int num = 9;
				Table_cmap.cmap_cache.CachedSubtable subtable;
				for (;;)
				{
					subtable = this.ᜀ.GetSubtable(platID, encID);
					if (subtable != null)
					{
						goto IL_005E;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0030;
					}
				}
				IL_0030:
				if (true)
				{
				}
				if (false)
				{
				}
				throw new ApplicationException(PdfNamedAction.b("\uf486ﲈ\ue98a歷\uee8e\uf390ﾒ\uf094랖\uf798\uf49a\ue99c뾞잠첢키즦춨", num));
				IL_005E:
				return (ushort)subtable.m_CharToGlyphMap[(int)((UIntPtr)(uint)charcode)];
			}

			// Token: 0x06001573 RID: 5491 RVA: 0x0010BBB8 File Offset: 0x0010ABB8
			public void RemoveChar(ushort platID, ushort encID, BigUn charcode)
			{
				int num = 3;
				Table_cmap.cmap_cache.CachedSubtable subtable;
				for (;;)
				{
					subtable = this.ᜀ.GetSubtable(platID, encID);
					if (subtable != null)
					{
						goto IL_005E;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0030;
					}
				}
				IL_0030:
				if (false)
				{
				}
				if (true)
				{
				}
				throw new ApplicationException(PdfNamedAction.b("\uf280\uf682\ue784\uf386\ue888\ue98a\ue18c\uea8e놐ﶒ杖\ue396릘ﶚ\uf29c\uea9e쾠잢", num));
				IL_005E:
				subtable.m_CharToGlyphMap[(int)((UIntPtr)(uint)charcode)] = 0U;
				this.m_bDirty = true;
			}

			// Token: 0x06001574 RID: 5492 RVA: 0x0010BC3C File Offset: 0x0010AC3C
			public void RemoveSubtable(ushort platID, ushort encID)
			{
				int num = 14;
				int subtableIndex;
				for (;;)
				{
					subtableIndex = this.ᜀ.GetSubtableIndex(platID, encID);
					if (subtableIndex == -1)
					{
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						break;
					}
					goto IL_005F;
				}
				if (false)
				{
				}
				throw new ApplicationException(PdfNamedAction.b("\ued8b揄\ue48f\uf791煉\ue695\uec97ﾙ\uf89b뺝풟춡蒣풥춧잩쎫\ud8ad햯銱\udab3\ud9b5횷\udfb9쒻ힽ뎿뛁ꗃ\ua8c5볇\ueac9뿋믍닏ꛑ뗓듕듗뿙", num));
				IL_005F:
				this.ᜀ.RemoveAt(subtableIndex);
				this.m_bDirty = true;
			}

			// Token: 0x040014B1 RID: 5297
			private Table_cmap.cmap_cache.SubtableArray ᜀ = new Table_cmap.cmap_cache.SubtableArray();

			// Token: 0x040014B2 RID: 5298
			internal bool ᜁ;

			// Token: 0x0200037D RID: 893
			public class CachedSubtable
			{
				// Token: 0x06001575 RID: 5493 RVA: 0x0010BCBC File Offset: 0x0010ACBC
				public CachedSubtable(ushort platID, ushort encID)
				{
					this.m_platID = platID;
					this.m_encID = encID;
				}

				// Token: 0x040014B3 RID: 5299
				public uint[] m_CharToGlyphMap;

				// Token: 0x040014B4 RID: 5300
				private byte[] \u25D9\u009A\u009B\u00A0;

				// Token: 0x040014B5 RID: 5301
				public ushort m_encID;

				// Token: 0x040014B6 RID: 5302
				private long \u2460\u008D\u008D\u0083;

				// Token: 0x040014B7 RID: 5303
				private int \u25D8\u0092\u00AE\u00A5;

				// Token: 0x040014B8 RID: 5304
				private int[] \u25D8\u009E\u0091\u00AB;

				// Token: 0x040014B9 RID: 5305
				public ushort m_platID;
			}

			// Token: 0x0200037E RID: 894
			protected class segment12
			{
				// Token: 0x040014BA RID: 5306
				public uint endCharCode;

				// Token: 0x040014BB RID: 5307
				public uint startCharCode;

				// Token: 0x040014BC RID: 5308
				public uint startGlyphID;
			}

			// Token: 0x0200037F RID: 895
			protected class segment4
			{
				// Token: 0x040014BD RID: 5309
				public ushort endCode;

				// Token: 0x040014BE RID: 5310
				public ushort[] glyphIdArray;

				// Token: 0x040014BF RID: 5311
				public short idDelta;

				// Token: 0x040014C0 RID: 5312
				public ushort idRangeOffset;

				// Token: 0x040014C1 RID: 5313
				public ushort startCode;
			}

			// Token: 0x02000380 RID: 896
			public class SubtableArray : ArrayList
			{
				// Token: 0x06001578 RID: 5496 RVA: 0x0010BD08 File Offset: 0x0010AD08
				public Table_cmap.cmap_cache.CachedSubtable GetSubtable(ushort platID, ushort encID)
				{
					for (;;)
					{
						int num = 0;
						int num2 = 1;
						for (;;)
						{
							Table_cmap.cmap_cache.CachedSubtable cachedSubtable;
							switch (num2)
							{
							case 0:
								if (cachedSubtable.m_platID == platID)
								{
									num2 = 5;
									continue;
								}
								goto IL_0034;
							case 1:
								goto IL_007E;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00C6;
								default:
									if (false)
									{
									}
									if (num >= this.Count)
									{
										num2 = 3;
										continue;
									}
									cachedSubtable = (Table_cmap.cmap_cache.CachedSubtable)this[num];
									num2 = 0;
									continue;
								}
								break;
							case 3:
								goto IL_00B9;
							case 4:
								return cachedSubtable;
							case 5:
								num2 = 6;
								continue;
							case 6:
								goto IL_00C6;
							case 7:
								goto IL_007E;
							}
							break;
							IL_0034:
							num++;
							if (true)
							{
							}
							num2 = 7;
							continue;
							IL_007E:
							num2 = 2;
							continue;
							IL_00C6:
							if (cachedSubtable.m_encID != encID)
							{
								goto IL_0034;
							}
							num2 = 4;
						}
					}
					IL_00B9:
					return null;
				}

				// Token: 0x06001579 RID: 5497 RVA: 0x0010BDF8 File Offset: 0x0010ADF8
				public int GetSubtableIndex(ushort platID, ushort encID)
				{
					for (;;)
					{
						int num = 0;
						int num2 = 1;
						for (;;)
						{
							Table_cmap.cmap_cache.CachedSubtable cachedSubtable;
							switch (num2)
							{
							case 0:
								num2 = 7;
								continue;
							case 1:
								goto IL_007E;
							case 2:
								return -1;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00C6;
								default:
									if (false)
									{
									}
									if (num >= this.Count)
									{
										num2 = 2;
										continue;
									}
									cachedSubtable = (Table_cmap.cmap_cache.CachedSubtable)this[num];
									num2 = 5;
									continue;
								}
								break;
							case 4:
								if (true)
								{
								}
								goto IL_007E;
							case 5:
								if (cachedSubtable.m_platID == platID)
								{
									num2 = 0;
									continue;
								}
								goto IL_0034;
							case 6:
								return num;
							case 7:
								goto IL_00C6;
							}
							break;
							IL_0034:
							num++;
							num2 = 4;
							continue;
							IL_007E:
							num2 = 3;
							continue;
							IL_00C6:
							if (cachedSubtable.m_encID != encID)
							{
								goto IL_0034;
							}
							num2 = 6;
						}
					}
					return -1;
				}
			}
		}

		// Token: 0x02000381 RID: 897
		public class EncodingTableEntry
		{
			// Token: 0x040014C2 RID: 5314
			private float \u2460\u008B\u00A4\u0097;

			// Token: 0x040014C3 RID: 5315
			public ushort encodingID;

			// Token: 0x040014C4 RID: 5316
			private string \u25D9\u009F\u0084\u009D;

			// Token: 0x040014C5 RID: 5317
			private float \u2593\u0081\u0097\u00A0;

			// Token: 0x040014C6 RID: 5318
			private bool \u2609\u008F\u00AD\u0086;

			// Token: 0x040014C7 RID: 5319
			public uint offset;

			// Token: 0x040014C8 RID: 5320
			private bool \u2460\u0080\u0098\u0085;

			// Token: 0x040014C9 RID: 5321
			public ushort platformID;
		}

		// Token: 0x02000382 RID: 898
		public enum FieldOffsets
		{
			// Token: 0x040014CB RID: 5323
			EncodingTableEntries = 4,
			// Token: 0x040014CC RID: 5324
			NumberOfEncodingTables = 2,
			// Token: 0x040014CD RID: 5325
			TableVersionNumber = 0
		}

		// Token: 0x02000383 RID: 899
		public abstract class Subtable
		{
			// Token: 0x0600157C RID: 5500 RVA: 0x0010BF10 File Offset: 0x0010AF10
			public Subtable(Table_cmap.EncodingTableEntry ete, MBOBuffer bufTable)
			{
				this.m_ete = ete;
				this.m_bufTable = bufTable;
			}

			// Token: 0x0600157D RID: 5501
			public abstract uint BytesInChar(byte[] chars, uint charindex);

			// Token: 0x0600157E RID: 5502
			public abstract uint[] GetMap();

			// Token: 0x0600157F RID: 5503 RVA: 0x0010BF34 File Offset: 0x0010AF34
			public uint MapCharToGlyph(byte[] chars, uint charindex)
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
				return this.MapCharToGlyph(chars, charindex, false);
			}

			// Token: 0x06001580 RID: 5504
			public abstract uint MapCharToGlyph(byte[] chars, uint charindex, bool bMBO);

			// Token: 0x06001581 RID: 5505
			public abstract uint MapCharToGlyph(uint c);

			// Token: 0x17000738 RID: 1848
			// (get) Token: 0x06001582 RID: 5506 RVA: 0x0010BF78 File Offset: 0x0010AF78
			public ushort format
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
					return this.m_bufTable.GetUshort(this.m_ete.offset);
				}
			}

			// Token: 0x17000739 RID: 1849
			// (get) Token: 0x06001583 RID: 5507
			public abstract uint language { get; }

			// Token: 0x1700073A RID: 1850
			// (get) Token: 0x06001584 RID: 5508
			public abstract uint length { get; }

			// Token: 0x040014CE RID: 5326
			private float \u2609\u00AB\u00A8\u008C;

			// Token: 0x040014CF RID: 5327
			private bool \u25D8\u0092\u008E\u008E;

			// Token: 0x040014D0 RID: 5328
			private float \u2593\u009D\u00AC\u00A3;

			// Token: 0x040014D1 RID: 5329
			public MBOBuffer m_bufTable;

			// Token: 0x040014D2 RID: 5330
			private long \u2593\u00A8\u0088\u00A9;

			// Token: 0x040014D3 RID: 5331
			private byte[] \u2609\u0095\u008A\u00A2;

			// Token: 0x040014D4 RID: 5332
			public Table_cmap.EncodingTableEntry m_ete;
		}

		// Token: 0x02000384 RID: 900
		public class Format0 : Table_cmap.Subtable
		{
			// Token: 0x06001585 RID: 5509 RVA: 0x0010BFCC File Offset: 0x0010AFCC
			public Format0(Table_cmap.EncodingTableEntry ete, MBOBuffer bufTable)
				: base(ete, bufTable)
			{
			}

			// Token: 0x06001586 RID: 5510 RVA: 0x0010BFE4 File Offset: 0x0010AFE4
			public override uint BytesInChar(byte[] chars, uint charindex)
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
				return 1U;
			}

			// Token: 0x06001587 RID: 5511 RVA: 0x0010C020 File Offset: 0x0010B020
			public uint GetGlyphID(uint n)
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
				return (uint)this.m_bufTable.GetByte(this.m_ete.offset + 6U + n);
			}

			// Token: 0x06001588 RID: 5512 RVA: 0x0010C078 File Offset: 0x0010B078
			public override uint MapCharToGlyph(uint c)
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
				return this.GetGlyphID(c);
			}

			// Token: 0x06001589 RID: 5513 RVA: 0x0010C0BC File Offset: 0x0010B0BC
			public override uint[] GetMap()
			{
				uint[] array;
				uint num;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_006F:
					array[(int)((UIntPtr)num)] = this.GetGlyphID(num);
					num += 1U;
					if (true)
					{
					}
					num2 = 0;
					break;
				default:
					if (false)
					{
					}
					goto IL_0034;
				}
				for (;;)
				{
					IL_001E:
					switch (num2)
					{
					case 0:
						goto IL_004B;
					case 1:
						if (num >= 256U)
						{
							num2 = 2;
							continue;
						}
						goto IL_006F;
					case 2:
						return array;
					case 3:
						goto IL_004B;
					}
					goto IL_0034;
					IL_004B:
					num2 = 1;
				}
				return array;
				IL_0034:
				array = new uint[256];
				num = 0U;
				num2 = 3;
				goto IL_001E;
			}

			// Token: 0x0600158A RID: 5514 RVA: 0x0010C15C File Offset: 0x0010B15C
			public override uint MapCharToGlyph(byte[] chars, uint charindex, bool bMBO)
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
				return this.GetGlyphID((uint)chars[(int)((UIntPtr)charindex)]);
			}

			// Token: 0x1700073B RID: 1851
			// (get) Token: 0x0600158B RID: 5515 RVA: 0x0010C1A4 File Offset: 0x0010B1A4
			public override uint language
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
					return (uint)this.m_bufTable.GetUshort(this.m_ete.offset + 4U);
				}
			}

			// Token: 0x1700073C RID: 1852
			// (get) Token: 0x0600158C RID: 5516 RVA: 0x0010C1F8 File Offset: 0x0010B1F8
			public override uint length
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
					return (uint)this.m_bufTable.GetUshort(this.m_ete.offset + 2U);
				}
			}

			// Token: 0x02000385 RID: 901
			public enum FieldOffsets
			{
				// Token: 0x040014D6 RID: 5334
				format,
				// Token: 0x040014D7 RID: 5335
				glyphIDArray = 6,
				// Token: 0x040014D8 RID: 5336
				language = 4,
				// Token: 0x040014D9 RID: 5337
				length = 2
			}
		}

		// Token: 0x02000386 RID: 902
		public class Format10 : Table_cmap.Subtable
		{
			// Token: 0x0600158D RID: 5517 RVA: 0x0010C24C File Offset: 0x0010B24C
			public Format10(Table_cmap.EncodingTableEntry ete, MBOBuffer bufTable)
				: base(ete, bufTable)
			{
			}

			// Token: 0x0600158E RID: 5518 RVA: 0x0010C264 File Offset: 0x0010B264
			public override uint BytesInChar(byte[] chars, uint charindex)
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
				return 4U;
			}

			// Token: 0x0600158F RID: 5519 RVA: 0x0010C2A0 File Offset: 0x0010B2A0
			public uint GetGlyph(uint i)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0039;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				if (i < this.numChars)
				{
					return (uint)this.m_bufTable.GetUshort(this.m_ete.offset + 20U + i * 2U);
				}
				IL_0039:
				throw new ArgumentOutOfRangeException();
			}

			// Token: 0x06001590 RID: 5520 RVA: 0x0010C30C File Offset: 0x0010B30C
			public override uint[] GetMap()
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
				return null;
			}

			// Token: 0x06001591 RID: 5521 RVA: 0x0010C348 File Offset: 0x0010B348
			public override uint MapCharToGlyph(uint char32)
			{
				uint num;
				for (;;)
				{
					IL_0038:
					num = 0U;
					int num2 = 0;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0038;
						default:
							if (false)
							{
							}
							switch (num2)
							{
							case 0:
								if (char32 >= this.startCharCode)
								{
									num2 = 3;
									continue;
								}
								return num;
							case 1:
								num = this.GetGlyph(char32 - this.startCharCode);
								num2 = 2;
								continue;
							case 2:
								return num;
							case 3:
								num2 = 4;
								continue;
							case 4:
								if (char32 <= this.startCharCode + this.numChars)
								{
									if (true)
									{
									}
									num2 = 1;
									continue;
								}
								return num;
							}
							goto IL_0038;
						}
					}
				}
				return num;
			}

			// Token: 0x06001592 RID: 5522 RVA: 0x0010C3FC File Offset: 0x0010B3FC
			public override uint MapCharToGlyph(byte[] chars, uint charindex, bool bMBO)
			{
				uint num;
				for (;;)
				{
					IL_0034:
					num = 0U;
					int num2 = 3;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0034;
						default:
							if (false)
							{
							}
							switch (num2)
							{
							case 0:
								num = (uint)(((int)chars[(int)((UIntPtr)charindex)] << 24) + ((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 1U))))] << 16) + ((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 2U))))] << 8) + (int)chars[(int)((IntPtr)((long)((ulong)(charindex + 3U))))]);
								num2 = 2;
								continue;
							case 1:
								goto IL_00A8;
							case 2:
								goto IL_00F5;
							case 3:
								if (bMBO)
								{
									num2 = 0;
									continue;
								}
								num = (uint)((int)chars[(int)((UIntPtr)charindex)] + ((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 1U))))] << 8) + ((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 2U))))] << 16) + ((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 3U))))] << 24));
								if (true)
								{
								}
								num2 = 1;
								continue;
							}
							goto IL_0034;
						}
					}
				}
				IL_00A8:
				IL_00F5:
				return this.MapCharToGlyph(num);
			}

			// Token: 0x1700073D RID: 1853
			// (get) Token: 0x06001593 RID: 5523 RVA: 0x0010C508 File Offset: 0x0010B508
			public override uint language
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
					return this.m_bufTable.GetUint(this.m_ete.offset + 8U);
				}
			}

			// Token: 0x1700073E RID: 1854
			// (get) Token: 0x06001594 RID: 5524 RVA: 0x0010C55C File Offset: 0x0010B55C
			public override uint length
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
					return this.m_bufTable.GetUint(this.m_ete.offset + 4U);
				}
			}

			// Token: 0x1700073F RID: 1855
			// (get) Token: 0x06001595 RID: 5525 RVA: 0x0010C5B0 File Offset: 0x0010B5B0
			public uint numChars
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
					return this.m_bufTable.GetUint(this.m_ete.offset + 16U);
				}
			}

			// Token: 0x17000740 RID: 1856
			// (get) Token: 0x06001596 RID: 5526 RVA: 0x0010C604 File Offset: 0x0010B604
			public ushort reserved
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
					return this.m_bufTable.GetUshort(this.m_ete.offset + 2U);
				}
			}

			// Token: 0x17000741 RID: 1857
			// (get) Token: 0x06001597 RID: 5527 RVA: 0x0010C658 File Offset: 0x0010B658
			public uint startCharCode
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
					return this.m_bufTable.GetUint(this.m_ete.offset + 12U);
				}
			}

			// Token: 0x02000387 RID: 903
			public enum FieldOffsets
			{
				// Token: 0x040014DB RID: 5339
				format,
				// Token: 0x040014DC RID: 5340
				glyphs = 20,
				// Token: 0x040014DD RID: 5341
				language = 8,
				// Token: 0x040014DE RID: 5342
				length = 4,
				// Token: 0x040014DF RID: 5343
				numChars = 16,
				// Token: 0x040014E0 RID: 5344
				reserved = 2,
				// Token: 0x040014E1 RID: 5345
				startCharCode = 12
			}
		}

		// Token: 0x02000388 RID: 904
		public class Format12 : Table_cmap.Subtable
		{
			// Token: 0x06001598 RID: 5528 RVA: 0x0010C6AC File Offset: 0x0010B6AC
			public Format12(Table_cmap.EncodingTableEntry ete, MBOBuffer bufTable)
				: base(ete, bufTable)
			{
			}

			// Token: 0x06001599 RID: 5529 RVA: 0x0010C6C4 File Offset: 0x0010B6C4
			public override uint BytesInChar(byte[] chars, uint charindex)
			{
				uint num;
				for (;;)
				{
					IL_0024:
					num = 2U;
					char c = (char)((int)chars[(int)((UIntPtr)charindex)] + ((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 1U))))] << 8));
					for (;;)
					{
						IL_003F:
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if ((long)chars.Length > (long)((ulong)(charindex + 3U)))
								{
									num2 = 6;
									continue;
								}
								return num;
							case 1:
								return num;
							case 2:
								if (this.IsHighSurrogate(c))
								{
									num2 = 3;
									continue;
								}
								return num;
							case 3:
								if (true)
								{
								}
								num2 = 0;
								continue;
							case 4:
							{
								char c2;
								if (this.IsLowSurrogate(c2))
								{
									num2 = 5;
									continue;
								}
								return num;
							}
							case 5:
								num = 4U;
								num2 = 1;
								continue;
							case 6:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003F;
								default:
								{
									if (false)
									{
									}
									char c2 = (char)((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 2U))))] + ((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 3U))))] << 8));
									num2 = 4;
									continue;
								}
								}
								break;
							}
							goto IL_0024;
						}
					}
				}
				return num;
			}

			// Token: 0x0600159A RID: 5530 RVA: 0x0010C7D8 File Offset: 0x0010B7D8
			public Table_cmap.Format12.Group GetGroup(uint i)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0039;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				if (i < this.nGroups)
				{
					return new Table_cmap.Format12.Group(this.m_ete.offset + 16U + i * 12U, this.m_bufTable);
				}
				IL_0039:
				throw new ArgumentOutOfRangeException();
			}

			// Token: 0x0600159B RID: 5531 RVA: 0x0010C844 File Offset: 0x0010B844
			public override uint[] GetMap()
			{
				switch (0)
				{
				default:
				{
					uint[] array;
					for (;;)
					{
						uint num = this.GetGroup(this.nGroups - 1U).endCharCode + 1U;
						array = new uint[num];
						uint num2 = 0U;
						int num3 = 6;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								goto IL_0071;
							case 1:
								goto IL_00B2;
							case 2:
							{
								uint num4;
								Table_cmap.Format12.Group group;
								if (num4 > group.endCharCode - group.startCharCode)
								{
									num3 = 5;
									continue;
								}
								array[(int)((UIntPtr)(group.startCharCode + num4))] = group.startGlyphID + num4;
								num4 += 1U;
								num3 = 0;
								continue;
							}
							case 3:
							{
								if (num2 >= this.nGroups)
								{
									num3 = 7;
									continue;
								}
								Table_cmap.Format12.Group group = this.GetGroup(num2);
								uint num4 = 0U;
								num3 = 4;
								continue;
							}
							case 4:
								goto IL_00B0;
							case 5:
								num2 += 1U;
								num3 = 1;
								continue;
							case 6:
								goto IL_00B2;
							case 7:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00B0;
								default:
									goto IL_00E9;
								}
								break;
							}
							break;
							IL_0071:
							num3 = 2;
							continue;
							IL_00B0:
							goto IL_0071;
							IL_00B2:
							num3 = 3;
						}
					}
					IL_00E9:
					if (false)
					{
					}
					if (true)
					{
					}
					return array;
				}
				}
			}

			// Token: 0x0600159C RID: 5532 RVA: 0x0010C984 File Offset: 0x0010B984
			public bool IsHighSurrogate(char c)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0030;
				}
				if (false)
				{
				}
				if (c < '\ud800')
				{
					return false;
				}
				IL_0030:
				if (true)
				{
				}
				return c <= '\udbff';
			}

			// Token: 0x0600159D RID: 5533 RVA: 0x0010C9D8 File Offset: 0x0010B9D8
			public bool IsLowSurrogate(char c)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0038;
				}
				if (false)
				{
				}
				if (c < '\udc00')
				{
					return false;
				}
				if (true)
				{
				}
				IL_0038:
				return c <= '\udfff';
			}

			// Token: 0x0600159E RID: 5534 RVA: 0x0010CA2C File Offset: 0x0010BA2C
			public override uint MapCharToGlyph(uint char32)
			{
				Table_cmap.Format12.Group group;
				for (;;)
				{
					uint num = 0U;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (num >= this.nGroups)
							{
								num2 = 6;
								continue;
							}
							group = this.GetGroup(num);
							num2 = 5;
							continue;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00C5;
							default:
								if (false)
								{
								}
								num2 = 2;
								continue;
							}
							break;
						case 2:
							goto IL_00C5;
						case 3:
							goto IL_007D;
						case 4:
							goto IL_00DC;
						case 5:
							if (char32 >= group.startCharCode)
							{
								num2 = 1;
								continue;
							}
							goto IL_0034;
						case 6:
							return 0U;
						case 7:
							if (true)
							{
							}
							goto IL_007D;
						}
						break;
						IL_0034:
						num += 1U;
						num2 = 7;
						continue;
						IL_007D:
						num2 = 0;
						continue;
						IL_00C5:
						if (char32 > group.endCharCode)
						{
							goto IL_0034;
						}
						num2 = 4;
					}
				}
				return 0U;
				IL_00DC:
				return group.startGlyphID + (char32 - group.startCharCode);
			}

			// Token: 0x0600159F RID: 5535 RVA: 0x0010CB28 File Offset: 0x0010BB28
			public override uint MapCharToGlyph(byte[] chars, uint charindex, bool bMBO)
			{
				uint num;
				for (;;)
				{
					num = 0U;
					int num2 = 3;
					for (;;)
					{
						char c;
						char c2;
						switch (num2)
						{
						case 0:
							goto IL_00F5;
						case 1:
							goto IL_00FA;
						case 2:
							goto IL_0113;
						case 3:
							if (this.BytesInChar(chars, charindex) == 2U)
							{
								num2 = 2;
								continue;
							}
							num2 = 9;
							continue;
						case 4:
							goto IL_010E;
						case 5:
							c = (char)(((int)chars[(int)((UIntPtr)charindex)] << 8) + (int)chars[(int)((IntPtr)((long)((ulong)(charindex + 1U))))]);
							c2 = (char)(((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 2U))))] << 8) + (int)chars[(int)((IntPtr)((long)((ulong)(charindex + 1U))))]);
							num2 = 10;
							continue;
						case 6:
							if (bMBO)
							{
								num2 = 7;
								continue;
							}
							num = (uint)((ushort)((int)chars[(int)((UIntPtr)charindex)] + ((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 1U))))] << 8)));
							num2 = 8;
							continue;
						case 7:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0113;
							default:
								if (false)
								{
								}
								num = (uint)((ushort)(((int)chars[(int)((UIntPtr)charindex)] << 8) + (int)chars[(int)((IntPtr)((long)((ulong)(charindex + 1U))))]));
								num2 = 0;
								continue;
							}
							break;
						case 8:
							goto IL_01BC;
						case 9:
							if (bMBO)
							{
								num2 = 5;
								continue;
							}
							c = (char)((int)chars[(int)((UIntPtr)charindex)] + ((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 1U))))] << 8));
							c2 = (char)((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 2U))))] + ((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 3U))))] << 8));
							num2 = 1;
							continue;
						case 10:
							if (true)
							{
							}
							goto IL_00FA;
						}
						break;
						IL_00FA:
						num = this.SurrogatePairToUnicodeScalar((uint)c, (uint)c2);
						num2 = 4;
						continue;
						IL_0113:
						num2 = 6;
					}
				}
				IL_00F5:
				IL_010E:
				IL_01BC:
				return this.MapCharToGlyph(num);
			}

			// Token: 0x060015A0 RID: 5536 RVA: 0x0010CD00 File Offset: 0x0010BD00
			public uint SurrogatePairToUnicodeScalar(uint SurrogateHigh, uint SurrogateLow)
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
				return (SurrogateHigh - 55296U) * 1024U + (SurrogateLow - 56320U) + 65536U;
			}

			// Token: 0x17000742 RID: 1858
			// (get) Token: 0x060015A1 RID: 5537 RVA: 0x0010CD58 File Offset: 0x0010BD58
			public override uint language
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
					return this.m_bufTable.GetUint(this.m_ete.offset + 8U);
				}
			}

			// Token: 0x17000743 RID: 1859
			// (get) Token: 0x060015A2 RID: 5538 RVA: 0x0010CDAC File Offset: 0x0010BDAC
			public override uint length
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
					return this.m_bufTable.GetUint(this.m_ete.offset + 4U);
				}
			}

			// Token: 0x17000744 RID: 1860
			// (get) Token: 0x060015A3 RID: 5539 RVA: 0x0010CE00 File Offset: 0x0010BE00
			public uint nGroups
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
					return this.m_bufTable.GetUint(this.m_ete.offset + 12U);
				}
			}

			// Token: 0x17000745 RID: 1861
			// (get) Token: 0x060015A4 RID: 5540 RVA: 0x0010CE54 File Offset: 0x0010BE54
			public ushort reserved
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
					return this.m_bufTable.GetUshort(this.m_ete.offset + 2U);
				}
			}

			// Token: 0x02000389 RID: 905
			public enum FieldOffsets
			{
				// Token: 0x040014E3 RID: 5347
				firstGroup = 16,
				// Token: 0x040014E4 RID: 5348
				format = 0,
				// Token: 0x040014E5 RID: 5349
				language = 8,
				// Token: 0x040014E6 RID: 5350
				length = 4,
				// Token: 0x040014E7 RID: 5351
				nGroups = 12,
				// Token: 0x040014E8 RID: 5352
				reserved = 2
			}

			// Token: 0x0200038A RID: 906
			public class Group
			{
				// Token: 0x060015A5 RID: 5541 RVA: 0x0010CEA8 File Offset: 0x0010BEA8
				public Group(uint offset, MBOBuffer bufTable)
				{
					this.ᜁ = offset;
					this.ᜀ = bufTable;
				}

				// Token: 0x17000746 RID: 1862
				// (get) Token: 0x060015A6 RID: 5542 RVA: 0x0010CECC File Offset: 0x0010BECC
				public uint endCharCode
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
						return this.ᜀ.GetUint(this.ᜁ + 4U);
					}
				}

				// Token: 0x17000747 RID: 1863
				// (get) Token: 0x060015A7 RID: 5543 RVA: 0x0010CF1C File Offset: 0x0010BF1C
				public uint startCharCode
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
						return this.ᜀ.GetUint(this.ᜁ);
					}
				}

				// Token: 0x17000748 RID: 1864
				// (get) Token: 0x060015A8 RID: 5544 RVA: 0x0010CF68 File Offset: 0x0010BF68
				public uint startGlyphID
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
						return this.ᜀ.GetUint(this.ᜁ + 8U);
					}
				}

				// Token: 0x040014E9 RID: 5353
				private MBOBuffer ᜀ;

				// Token: 0x040014EA RID: 5354
				private uint ᜁ;

				// Token: 0x0200038B RID: 907
				public enum FieldOffsets
				{
					// Token: 0x040014EC RID: 5356
					endCharCode = 4,
					// Token: 0x040014ED RID: 5357
					startCharCode = 0,
					// Token: 0x040014EE RID: 5358
					startGlyphID = 8
				}
			}
		}

		// Token: 0x0200038C RID: 908
		public class Format2 : Table_cmap.Subtable
		{
			// Token: 0x060015A9 RID: 5545 RVA: 0x0010CFB8 File Offset: 0x0010BFB8
			public Format2(Table_cmap.EncodingTableEntry ete, MBOBuffer bufTable)
				: base(ete, bufTable)
			{
			}

			// Token: 0x060015AA RID: 5546 RVA: 0x0010CFD0 File Offset: 0x0010BFD0
			public override uint BytesInChar(byte[] chars, uint charindex)
			{
				if (this.GetSubHeaderKey(chars[(int)((UIntPtr)charindex)]) / 8 != 0)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						return 2U;
					}
				}
				if (true)
				{
				}
				return 1U;
			}

			// Token: 0x060015AB RID: 5547 RVA: 0x0010D020 File Offset: 0x0010C020
			public override uint[] GetMap()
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

			// Token: 0x060015AC RID: 5548 RVA: 0x0010D05C File Offset: 0x0010C05C
			public Table_cmap.Format2.SubHeader GetSubHeader(ushort n)
			{
				Table_cmap.Format2.SubHeader subHeader;
				for (;;)
				{
					uint num = 8U;
					uint num2 = this.m_ete.offset + 518U + (uint)n * num;
					subHeader = null;
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							subHeader = new Table_cmap.Format2.SubHeader(num2, this.m_bufTable);
							num3 = 2;
							continue;
						case 1:
							if (num2 < this.m_bufTable.GetLength())
							{
								goto IL_0044;
							}
							return subHeader;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0044;
							default:
								goto IL_0083;
							}
							break;
						}
						break;
						IL_0044:
						num3 = 0;
					}
				}
				IL_0083:
				if (true)
				{
				}
				if (false)
				{
				}
				return subHeader;
			}

			// Token: 0x060015AD RID: 5549 RVA: 0x0010D100 File Offset: 0x0010C100
			public ushort GetSubHeaderKey(byte n)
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
				return this.m_bufTable.GetUshort(this.m_ete.offset + 6U + (uint)(n * 2));
			}

			// Token: 0x060015AE RID: 5550 RVA: 0x0010D158 File Offset: 0x0010C158
			public override uint MapCharToGlyph(uint c)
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
				return this.MapCharToGlyph(new byte[] { (byte)c }, 0U, false);
			}

			// Token: 0x060015AF RID: 5551 RVA: 0x0010D1A8 File Offset: 0x0010C1A8
			public override uint MapCharToGlyph(byte[] chars, uint charindex, bool bMBO)
			{
				int num = 0;
				switch (num)
				{
				default:
				{
					byte b;
					Table_cmap.Format2.SubHeader subHeader;
					ushort num2;
					byte b2;
					ushort num5;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						for (;;)
						{
							IL_002C:
							switch (num)
							{
							case 0:
								if ((ushort)b >= subHeader.firstCode)
								{
									num = 14;
									continue;
								}
								return (uint)num2;
							case 1:
							{
								ushort num3 = 2;
								ushort num4 = (ushort)((ulong)subHeader.GetFirstCodeGlyphOffset() + (ulong)((long)(((ushort)b2 - subHeader.firstCode) * num3)));
								num2 = this.m_bufTable.GetUshort((uint)num4);
								num = 8;
								continue;
							}
							case 2:
								if (subHeader != null)
								{
									num = 15;
									continue;
								}
								return (uint)num2;
							case 3:
								if ((ushort)b2 < subHeader.firstCode + subHeader.entryCount)
								{
									num = 1;
									continue;
								}
								return (uint)num2;
							case 4:
								goto IL_01D6;
							case 5:
								num = 6;
								continue;
							case 6:
								if ((ushort)b2 >= subHeader.firstCode)
								{
									num = 9;
									continue;
								}
								return (uint)num2;
							case 7:
								if (num5 == 0)
								{
									num = 5;
									continue;
								}
								num = 0;
								continue;
							case 8:
								goto IL_020E;
							case 9:
								num = 3;
								continue;
							case 10:
								num2 += (ushort)subHeader.idDelta;
								num = 4;
								continue;
							case 11:
							{
								ushort num6 = 2;
								ushort num7 = (ushort)((ulong)subHeader.GetFirstCodeGlyphOffset() + (ulong)((long)(((ushort)b - subHeader.firstCode) * num6)));
								num2 = this.m_bufTable.GetUshort((uint)num7);
								num = 13;
								continue;
							}
							case 12:
								if ((ushort)b < subHeader.firstCode + subHeader.entryCount)
								{
									if (true)
									{
									}
									num = 11;
									continue;
								}
								return (uint)num2;
							case 13:
								if (num2 != 0)
								{
									num = 10;
									continue;
								}
								return (uint)num2;
							case 14:
								num = 12;
								continue;
							case 15:
								num = 7;
								continue;
							}
							goto IL_0073;
						}
						return (uint)num2;
						IL_01D6:
						return (uint)num2;
						IL_020E:
						return (uint)num2;
					default:
						if (false)
						{
						}
						break;
					}
					IL_0073:
					b2 = chars[(int)((UIntPtr)charindex)];
					b = chars[(int)((IntPtr)((long)((ulong)(charindex + 1U))))];
					num2 = 0;
					num5 = this.GetSubHeaderKey(b2) / 8;
					subHeader = this.GetSubHeader(num5);
					num = 2;
					goto IL_002C;
				}
				}
			}

			// Token: 0x17000749 RID: 1865
			// (get) Token: 0x060015B0 RID: 5552 RVA: 0x0010D3F8 File Offset: 0x0010C3F8
			public override uint language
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
					return (uint)this.m_bufTable.GetUshort(this.m_ete.offset + 4U);
				}
			}

			// Token: 0x1700074A RID: 1866
			// (get) Token: 0x060015B1 RID: 5553 RVA: 0x0010D44C File Offset: 0x0010C44C
			public override uint length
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
					return (uint)this.m_bufTable.GetUshort(this.m_ete.offset + 2U);
				}
			}

			// Token: 0x0200038D RID: 909
			public enum FieldOffsets
			{
				// Token: 0x040014F0 RID: 5360
				format,
				// Token: 0x040014F1 RID: 5361
				language = 4,
				// Token: 0x040014F2 RID: 5362
				length = 2,
				// Token: 0x040014F3 RID: 5363
				subHeaderKeys = 6,
				// Token: 0x040014F4 RID: 5364
				subHeaders = 518
			}

			// Token: 0x0200038E RID: 910
			public class SubHeader
			{
				// Token: 0x060015B2 RID: 5554 RVA: 0x0010D4A0 File Offset: 0x0010C4A0
				public SubHeader(uint offsetSubheader, MBOBuffer bufTable)
				{
					this.firstCode = bufTable.GetUshort(offsetSubheader);
					this.entryCount = bufTable.GetUshort(offsetSubheader + 2U);
					this.idDelta = bufTable.GetShort(offsetSubheader + 4U);
					this.idRangeOffset = bufTable.GetUshort(offsetSubheader + 6U);
					this.ᜀ = offsetSubheader;
				}

				// Token: 0x060015B3 RID: 5555 RVA: 0x0010D4F4 File Offset: 0x0010C4F4
				public uint GetFirstCodeGlyphOffset()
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
					return this.ᜀ + 6U + (uint)this.idRangeOffset;
				}

				// Token: 0x040014F5 RID: 5365
				public ushort entryCount;

				// Token: 0x040014F6 RID: 5366
				private float[] \u2460\u00AC\u00A3\u0093;

				// Token: 0x040014F7 RID: 5367
				private byte[] \u2593\u0085\u00A2\u0081;

				// Token: 0x040014F8 RID: 5368
				public ushort firstCode;

				// Token: 0x040014F9 RID: 5369
				public short idDelta;

				// Token: 0x040014FA RID: 5370
				public ushort idRangeOffset;

				// Token: 0x040014FB RID: 5371
				private uint ᜀ;
			}
		}

		// Token: 0x0200038F RID: 911
		public class Format4 : Table_cmap.Subtable
		{
			// Token: 0x060015B4 RID: 5556 RVA: 0x0010D540 File Offset: 0x0010C540
			public Format4(Table_cmap.EncodingTableEntry ete, MBOBuffer bufTable)
				: base(ete, bufTable)
			{
			}

			// Token: 0x060015B5 RID: 5557 RVA: 0x0010D558 File Offset: 0x0010C558
			public override uint BytesInChar(byte[] chars, uint charindex)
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
				return 2U;
			}

			// Token: 0x060015B6 RID: 5558 RVA: 0x0010D594 File Offset: 0x0010C594
			public ushort GetEndCode(uint n)
			{
				ushort num;
				for (;;)
				{
					for (;;)
					{
						num = 0;
						ushort num2 = this.segCountX2 / 2;
						if (true)
						{
						}
						int num3 = 0;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								if (this.m_ete.offset + 14U + n * 2U >= this.m_bufTable.GetLength())
								{
									return num;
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
									num3 = 1;
									continue;
								}
								break;
							case 1:
								num = this.m_bufTable.GetUshort(this.m_ete.offset + 14U + n * 2U);
								num3 = 2;
								continue;
							case 2:
								return num;
							}
							break;
						}
					}
				}
				return num;
			}

			// Token: 0x060015B7 RID: 5559 RVA: 0x0010D64C File Offset: 0x0010C64C
			public ushort GetGlyphId(uint n)
			{
				ushort num;
				for (;;)
				{
					for (;;)
					{
						num = 0;
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if ((ulong)(this.m_ete.offset + 14U) + (ulong)((long)(this.segCountX2 * 4)) + 2UL + (ulong)(n * 2U) >= (ulong)this.m_bufTable.GetLength())
								{
									return num;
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
									num2 = 2;
									continue;
								}
								break;
							case 1:
								return num;
							case 2:
								num = this.m_bufTable.GetUshort((uint)((ulong)(this.m_ete.offset + 14U) + (ulong)((long)(this.segCountX2 * 4)) + 2UL) + n * 2U);
								if (true)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						}
					}
				}
				return num;
			}

			// Token: 0x060015B8 RID: 5560 RVA: 0x0010D71C File Offset: 0x0010C71C
			public short GetIdDelta(uint n)
			{
				short num;
				for (;;)
				{
					for (;;)
					{
						num = 0;
						ushort num2 = this.segCountX2 / 2;
						int num3 = 1;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								return num;
							case 1:
								if (this.m_ete.offset + 14U + (uint)this.segCountX2 + 2U + (uint)this.segCountX2 + n * 2U >= this.m_bufTable.GetLength())
								{
									return num;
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
									num3 = 2;
									continue;
								}
								break;
							case 2:
								num = this.m_bufTable.GetShort(this.m_ete.offset + 14U + (uint)this.segCountX2 + 2U + (uint)this.segCountX2 + n * 2U);
								if (true)
								{
								}
								num3 = 0;
								continue;
							}
							break;
						}
					}
				}
				return num;
			}

			// Token: 0x060015B9 RID: 5561 RVA: 0x0010D7F8 File Offset: 0x0010C7F8
			public ushort GetIdRangeOffset(uint n)
			{
				ushort num;
				for (;;)
				{
					for (;;)
					{
						num = 0;
						ushort num2 = this.segCountX2 / 2;
						int num3 = 2;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								return num;
							case 1:
								if (true)
								{
								}
								num = this.m_bufTable.GetUshort((uint)((ulong)(this.m_ete.offset + 14U) + (ulong)((long)(this.segCountX2 * 3)) + 2UL) + n * 2U);
								num3 = 0;
								continue;
							case 2:
								if ((ulong)(this.m_ete.offset + 14U) + (ulong)((long)(this.segCountX2 * 3)) + 2UL + (ulong)(n * 2U) >= (ulong)this.m_bufTable.GetLength())
								{
									return num;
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
									num3 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				return num;
			}

			// Token: 0x060015BA RID: 5562 RVA: 0x0010D8D4 File Offset: 0x0010C8D4
			public override uint[] GetMap()
			{
				switch (0)
				{
				default:
				{
					uint[] array;
					for (;;)
					{
						array = new uint[65536];
						int num = (int)(this.segCountX2 / 2);
						uint num2 = 0U;
						int num3 = 6;
						for (;;)
						{
							ushort num5;
							uint num6;
							switch (num3)
							{
							case 0:
							{
								ushort startCode;
								uint num4 = (uint)startCode;
								num3 = 14;
								continue;
							}
							case 1:
								goto IL_0083;
							case 2:
								num3 = 15;
								continue;
							case 3:
							{
								if (true)
								{
								}
								short idDelta;
								num5 += (ushort)idDelta;
								num3 = 1;
								continue;
							}
							case 4:
								goto IL_023E;
							case 5:
								if (num5 != 0)
								{
									num3 = 3;
									continue;
								}
								goto IL_0083;
							case 6:
								goto IL_018F;
							case 7:
								return array;
							case 8:
							{
								if ((ulong)num2 >= (ulong)((long)num))
								{
									num3 = 7;
									continue;
								}
								ushort startCode = this.GetStartCode(num2);
								ushort endCode = this.GetEndCode(num2);
								ushort idRangeOffset = this.GetIdRangeOffset(num2);
								short idDelta = this.GetIdDelta(num2);
								num3 = 12;
								continue;
							}
							case 9:
								goto IL_0207;
							case 10:
							{
								uint num4;
								ushort endCode;
								if (num4 > (uint)endCode)
								{
									num3 = 2;
									continue;
								}
								short idDelta;
								array[(int)((UIntPtr)num4)] = (uint)((ushort)((ulong)num4 + (ulong)((long)idDelta)));
								num4 += 1U;
								num3 = 4;
								continue;
							}
							case 11:
							{
								ushort endCode;
								if (num6 > (uint)endCode)
								{
									num3 = 13;
									continue;
								}
								uint num7 = (uint)(14 + this.segCountX2 * 3 + 2) + num2 * 2U;
								ushort startCode;
								ushort idRangeOffset;
								uint num8 = (uint)idRangeOffset + (num6 - (uint)startCode) * 2U + num7;
								num5 = this.m_bufTable.GetUshort(this.m_ete.offset + num8);
								num3 = 5;
								continue;
							}
							case 12:
							{
								ushort idRangeOffset;
								if (idRangeOffset == 0)
								{
									num3 = 0;
									continue;
								}
								ushort startCode;
								num6 = (uint)startCode;
								num3 = 9;
								continue;
							}
							case 13:
								goto IL_0150;
							case 14:
								IL_0171:
								goto IL_023E;
							case 15:
								goto IL_0150;
							case 16:
								goto IL_0207;
							case 17:
								goto IL_018F;
							}
							break;
							IL_0083:
							array[(int)((UIntPtr)num6)] = (uint)num5;
							num6 += 1U;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0171;
							default:
								if (false)
								{
								}
								num3 = 16;
								continue;
							}
							IL_0150:
							num2 += 1U;
							num3 = 17;
							continue;
							IL_018F:
							num3 = 8;
							continue;
							IL_0207:
							num3 = 11;
							continue;
							IL_023E:
							num3 = 10;
						}
					}
					return array;
				}
				}
			}

			// Token: 0x060015BB RID: 5563 RVA: 0x0010DB48 File Offset: 0x0010CB48
			public ushort GetStartCode(uint n)
			{
				ushort num;
				for (;;)
				{
					for (;;)
					{
						num = 0;
						ushort num2 = this.segCountX2 / 2;
						if (true)
						{
						}
						int num3 = 0;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								if (this.m_ete.offset + 14U + (uint)this.segCountX2 + 2U + n * 2U >= this.m_bufTable.GetLength())
								{
									return num;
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
									num3 = 1;
									continue;
								}
								break;
							case 1:
								num = this.m_bufTable.GetUshort(this.m_ete.offset + 14U + (uint)this.segCountX2 + 2U + n * 2U);
								num3 = 2;
								continue;
							case 2:
								return num;
							}
							break;
						}
					}
				}
				return num;
			}

			// Token: 0x060015BC RID: 5564 RVA: 0x0010DC14 File Offset: 0x0010CC14
			public override uint MapCharToGlyph(uint c)
			{
				switch (0)
				{
				default:
				{
					ushort num;
					short idDelta;
					for (;;)
					{
						num = 0;
						uint num2 = 0U;
						ushort num3 = this.GetEndCode(num2);
						int num4 = 0;
						for (;;)
						{
							ushort startCode;
							switch (num4)
							{
							case 0:
								goto IL_00A2;
							case 1:
								goto IL_00C6;
							case 2:
								num4 = 7;
								continue;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00F2;
								default:
									goto IL_0142;
								}
								break;
							case 4:
								goto IL_00A2;
							case 5:
							{
								ushort idRangeOffset;
								if (idRangeOffset == 0)
								{
									num4 = 14;
									continue;
								}
								uint num5 = (uint)(14 + this.segCountX2 * 3 + 2) + num2 * 2U;
								uint num6 = (uint)idRangeOffset + (c - (uint)startCode) * 2U + num5;
								num4 = 12;
								continue;
							}
							case 6:
							{
								if (true)
								{
								}
								ushort idRangeOffset = this.GetIdRangeOffset(num2);
								idDelta = this.GetIdDelta(num2);
								num4 = 5;
								continue;
							}
							case 7:
								if (num3 == 65535)
								{
									num4 = 11;
									continue;
								}
								num2 += 1U;
								num3 = this.GetEndCode(num2);
								goto IL_00F2;
							case 8:
								if ((uint)startCode <= c)
								{
									num4 = 6;
									continue;
								}
								return (uint)num;
							case 9:
								goto IL_00C6;
							case 10:
								num += (ushort)idDelta;
								num4 = 3;
								continue;
							case 11:
								goto IL_0208;
							case 12:
							{
								uint num6;
								if (this.m_ete.offset + num6 < this.m_bufTable.GetLength())
								{
									num4 = 16;
									continue;
								}
								num = 0;
								num4 = 9;
								continue;
							}
							case 13:
								if (num != 0)
								{
									num4 = 10;
									continue;
								}
								return (uint)num;
							case 14:
								goto IL_0183;
							case 15:
								if ((uint)num3 < c)
								{
									num4 = 2;
									continue;
								}
								goto IL_0208;
							case 16:
							{
								uint num6;
								num = this.m_bufTable.GetUshort(this.m_ete.offset + num6);
								num4 = 1;
								continue;
							}
							}
							break;
							IL_00A2:
							num4 = 15;
							continue;
							IL_00C6:
							num4 = 13;
							continue;
							IL_00F2:
							num4 = 4;
							continue;
							IL_0208:
							startCode = this.GetStartCode(num2);
							num4 = 8;
						}
					}
					IL_0142:
					if (false)
					{
					}
					return (uint)num;
					IL_0183:
					return (uint)((ushort)((ulong)c + (ulong)((long)idDelta)));
				}
				}
			}

			// Token: 0x060015BD RID: 5565 RVA: 0x0010DE58 File Offset: 0x0010CE58
			public override uint MapCharToGlyph(byte[] chars, uint charindex, bool bMBO)
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0047:
					num = 3;
					break;
				default:
					if (false)
					{
					}
					num = 0;
					break;
				}
				char c;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						break;
					case 1:
						goto IL_009F;
					case 2:
						goto IL_007C;
					case 3:
						c = (char)(((int)chars[(int)((UIntPtr)charindex)] << 8) + (int)chars[(int)((IntPtr)((long)((ulong)(charindex + 1U))))]);
						num = 1;
						continue;
					}
					if (bMBO)
					{
						goto IL_0047;
					}
					c = (char)((int)chars[(int)((UIntPtr)charindex)] + ((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 1U))))] << 8));
					num = 2;
				}
				IL_007C:
				IL_009F:
				return this.MapCharToGlyph((uint)c);
			}

			// Token: 0x1700074B RID: 1867
			// (get) Token: 0x060015BE RID: 5566 RVA: 0x0010DF10 File Offset: 0x0010CF10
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
					return this.m_bufTable.GetUshort(this.m_ete.offset + 10U);
				}
			}

			// Token: 0x1700074C RID: 1868
			// (get) Token: 0x060015BF RID: 5567 RVA: 0x0010DF64 File Offset: 0x0010CF64
			public override uint language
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
					return (uint)this.m_bufTable.GetUshort(this.m_ete.offset + 4U);
				}
			}

			// Token: 0x1700074D RID: 1869
			// (get) Token: 0x060015C0 RID: 5568 RVA: 0x0010DFB8 File Offset: 0x0010CFB8
			public override uint length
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
					return (uint)this.m_bufTable.GetUshort(this.m_ete.offset + 2U);
				}
			}

			// Token: 0x1700074E RID: 1870
			// (get) Token: 0x060015C1 RID: 5569 RVA: 0x0010E00C File Offset: 0x0010D00C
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
					return this.m_bufTable.GetUshort(this.m_ete.offset + 12U);
				}
			}

			// Token: 0x1700074F RID: 1871
			// (get) Token: 0x060015C2 RID: 5570 RVA: 0x0010E060 File Offset: 0x0010D060
			public ushort reservedPad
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
					return this.m_bufTable.GetUshort(this.m_ete.offset + 14U + (uint)this.segCountX2);
				}
			}

			// Token: 0x17000750 RID: 1872
			// (get) Token: 0x060015C3 RID: 5571 RVA: 0x0010E0BC File Offset: 0x0010D0BC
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
					return this.m_bufTable.GetUshort(this.m_ete.offset + 8U);
				}
			}

			// Token: 0x17000751 RID: 1873
			// (get) Token: 0x060015C4 RID: 5572 RVA: 0x0010E110 File Offset: 0x0010D110
			public ushort segCountX2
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
					return this.m_bufTable.GetUshort(this.m_ete.offset + 6U);
				}
			}

			// Token: 0x02000390 RID: 912
			public enum FieldOffsets
			{
				// Token: 0x040014FD RID: 5373
				endCode = 14,
				// Token: 0x040014FE RID: 5374
				entrySelector = 10,
				// Token: 0x040014FF RID: 5375
				format = 0,
				// Token: 0x04001500 RID: 5376
				language = 4,
				// Token: 0x04001501 RID: 5377
				length = 2,
				// Token: 0x04001502 RID: 5378
				rangeShift = 12,
				// Token: 0x04001503 RID: 5379
				searchRange = 8,
				// Token: 0x04001504 RID: 5380
				segCountX2 = 6
			}
		}

		// Token: 0x02000391 RID: 913
		public class Format6 : Table_cmap.Subtable
		{
			// Token: 0x060015C5 RID: 5573 RVA: 0x0010E164 File Offset: 0x0010D164
			public Format6(Table_cmap.EncodingTableEntry ete, MBOBuffer bufTable)
				: base(ete, bufTable)
			{
			}

			// Token: 0x060015C6 RID: 5574 RVA: 0x0010E17C File Offset: 0x0010D17C
			public override uint BytesInChar(byte[] chars, uint charindex)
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
				return 2U;
			}

			// Token: 0x060015C7 RID: 5575 RVA: 0x0010E1B8 File Offset: 0x0010D1B8
			public override uint[] GetMap()
			{
				uint[] array;
				for (;;)
				{
					array = new uint[65536];
					uint num = 0U;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (num >= (uint)this.entryCount)
							{
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00B1;
								}
								if (false)
								{
								}
								num2 = 1;
								continue;
							}
							uint num3 = (uint)this.firstCode + num;
							array[(int)((UIntPtr)num3)] = (uint)this.m_bufTable.GetUshort(this.m_ete.offset + 10U + num * 2U);
							num += 1U;
							num2 = 3;
							continue;
						}
						case 1:
							return array;
						case 2:
							if (true)
							{
							}
							goto IL_0037;
						case 3:
							goto IL_00B1;
						}
						break;
						IL_0037:
						num2 = 0;
						continue;
						IL_00B1:
						goto IL_0037;
					}
				}
				return array;
			}

			// Token: 0x060015C8 RID: 5576 RVA: 0x0010E27C File Offset: 0x0010D27C
			public override uint MapCharToGlyph(uint c)
			{
				ushort num;
				for (;;)
				{
					num = 0;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 4;
							continue;
						case 1:
							if (c >= (uint)this.firstCode)
							{
								num2 = 0;
								continue;
							}
							return (uint)num;
						case 2:
							return (uint)num;
						case 3:
						{
							for (;;)
							{
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									goto IL_005C;
								}
							}
							IL_005C:
							if (false)
							{
							}
							uint num3 = c - (uint)this.firstCode;
							num = this.m_bufTable.GetUshort(this.m_ete.offset + 10U + num3 * 2U);
							num2 = 2;
							continue;
						}
						case 4:
							if (true)
							{
							}
							if ((ulong)c < (ulong)((long)(this.firstCode + this.entryCount)))
							{
								num2 = 3;
								continue;
							}
							return (uint)num;
						}
						break;
					}
				}
				return (uint)num;
			}

			// Token: 0x060015C9 RID: 5577 RVA: 0x0010E358 File Offset: 0x0010D358
			public override uint MapCharToGlyph(byte[] chars, uint charindex, bool bMBO)
			{
				int num = 0;
				char c;
				for (;;)
				{
					switch (num)
					{
					case 1:
						c = (char)(((int)chars[(int)((UIntPtr)charindex)] << 8) + (int)chars[(int)((IntPtr)((long)((ulong)(charindex + 1U))))]);
						if (true)
						{
						}
						num = 3;
						continue;
					case 2:
						goto IL_0074;
					case 3:
						goto IL_00A2;
					}
					if (bMBO)
					{
						num = 1;
					}
					else
					{
						c = (char)((int)chars[(int)((UIntPtr)charindex)] + ((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 1U))))] << 8));
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A2;
						default:
							if (false)
							{
							}
							num = 2;
							break;
						}
					}
				}
				IL_0074:
				IL_00A2:
				return this.MapCharToGlyph((uint)c);
			}

			// Token: 0x17000752 RID: 1874
			// (get) Token: 0x060015CA RID: 5578 RVA: 0x0010E410 File Offset: 0x0010D410
			public ushort entryCount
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
					return this.m_bufTable.GetUshort(this.m_ete.offset + 8U);
				}
			}

			// Token: 0x17000753 RID: 1875
			// (get) Token: 0x060015CB RID: 5579 RVA: 0x0010E464 File Offset: 0x0010D464
			public ushort firstCode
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
					return this.m_bufTable.GetUshort(this.m_ete.offset + 6U);
				}
			}

			// Token: 0x17000754 RID: 1876
			// (get) Token: 0x060015CC RID: 5580 RVA: 0x0010E4B8 File Offset: 0x0010D4B8
			public override uint language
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
					return (uint)this.m_bufTable.GetUshort(this.m_ete.offset + 4U);
				}
			}

			// Token: 0x17000755 RID: 1877
			// (get) Token: 0x060015CD RID: 5581 RVA: 0x0010E50C File Offset: 0x0010D50C
			public override uint length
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
					return (uint)this.m_bufTable.GetUshort(this.m_ete.offset + 2U);
				}
			}

			// Token: 0x02000392 RID: 914
			public enum FieldOffsets
			{
				// Token: 0x04001506 RID: 5382
				entryCount = 8,
				// Token: 0x04001507 RID: 5383
				firstCode = 6,
				// Token: 0x04001508 RID: 5384
				format = 0,
				// Token: 0x04001509 RID: 5385
				glyphIDArray = 10,
				// Token: 0x0400150A RID: 5386
				language = 4,
				// Token: 0x0400150B RID: 5387
				length = 2
			}
		}

		// Token: 0x02000393 RID: 915
		public class Format8 : Table_cmap.Subtable
		{
			// Token: 0x060015CE RID: 5582 RVA: 0x0010E560 File Offset: 0x0010D560
			public Format8(Table_cmap.EncodingTableEntry ete, MBOBuffer bufTable)
				: base(ete, bufTable)
			{
			}

			// Token: 0x060015CF RID: 5583 RVA: 0x0010E578 File Offset: 0x0010D578
			public override uint BytesInChar(byte[] chars, uint charindex)
			{
				uint num;
				for (;;)
				{
					IL_0014:
					num = 2U;
					char c = (char)((int)chars[(int)((UIntPtr)charindex)] + ((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 1U))))] << 8));
					for (;;)
					{
						IL_002F:
						if (true)
						{
						}
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (this.is32((ushort)c))
								{
									num2 = 2;
									continue;
								}
								return num;
							case 1:
								return num;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_002F;
								default:
									if (false)
									{
									}
									num = 4U;
									num2 = 1;
									continue;
								}
								break;
							}
							goto IL_0014;
						}
					}
				}
				return num;
			}

			// Token: 0x060015D0 RID: 5584 RVA: 0x0010E60C File Offset: 0x0010D60C
			public Table_cmap.Format8.Group GetGroup(uint i)
			{
				if (i >= this.nGroups)
				{
					for (;;)
					{
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0029;
						}
					}
					IL_0029:
					if (false)
					{
					}
					throw new ArgumentOutOfRangeException();
				}
				return new Table_cmap.Format8.Group(this.m_ete.offset + 8208U + i * 12U, this.m_bufTable);
			}

			// Token: 0x060015D1 RID: 5585 RVA: 0x0010E67C File Offset: 0x0010D67C
			public override uint[] GetMap()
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
				return null;
			}

			// Token: 0x060015D2 RID: 5586 RVA: 0x0010E6B8 File Offset: 0x0010D6B8
			public bool is32(ushort i)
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
				return ((int)this.m_bufTable.GetByte(this.m_ete.offset + 12U + (uint)(i / 8)) & (1 << (int)(i % 8))) != 0;
			}

			// Token: 0x060015D3 RID: 5587 RVA: 0x0010E720 File Offset: 0x0010D720
			public override uint MapCharToGlyph(uint char32)
			{
				Table_cmap.Format8.Group group;
				for (;;)
				{
					uint num = 0U;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00E9;
						case 1:
							goto IL_0094;
						case 2:
							if (char32 <= group.endCharCode)
							{
								num2 = 0;
								continue;
							}
							goto IL_0034;
						case 3:
							return 0U;
						case 4:
							if (char32 >= group.startCharCode)
							{
								num2 = 6;
								continue;
							}
							goto IL_0034;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_006E;
							default:
								if (false)
								{
								}
								goto IL_0094;
							}
							break;
						case 6:
							num2 = 2;
							continue;
						case 7:
							if (num >= this.nGroups)
							{
								num2 = 3;
								continue;
							}
							goto IL_006E;
						}
						break;
						IL_0034:
						num += 1U;
						num2 = 5;
						continue;
						IL_006E:
						group = this.GetGroup(num);
						num2 = 4;
						continue;
						IL_0094:
						if (true)
						{
						}
						num2 = 7;
					}
				}
				return 0U;
				IL_00E9:
				return group.startGlyphID + (char32 - group.startCharCode);
			}

			// Token: 0x060015D4 RID: 5588 RVA: 0x0010E81C File Offset: 0x0010D81C
			public override uint MapCharToGlyph(byte[] chars, uint charindex, bool bMBO)
			{
				uint num;
				for (;;)
				{
					num = 0U;
					int num2 = 9;
					for (;;)
					{
						char c;
						char c2;
						switch (num2)
						{
						case 0:
							goto IL_00F0;
						case 1:
							goto IL_0102;
						case 2:
							if (bMBO)
							{
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									num2 = 5;
									continue;
								}
							}
							else
							{
								num = (uint)((ushort)((int)chars[(int)((UIntPtr)charindex)] + ((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 1U))))] << 8)));
							}
							num2 = 10;
							continue;
						case 3:
							goto IL_00EB;
						case 4:
							c = (char)(((int)chars[(int)((UIntPtr)charindex)] << 8) + (int)chars[(int)((IntPtr)((long)((ulong)(charindex + 1U))))]);
							c2 = (char)(((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 2U))))] << 8) + (int)chars[(int)((IntPtr)((long)((ulong)(charindex + 1U))))]);
							num2 = 6;
							continue;
						case 5:
							num = (uint)((ushort)(((int)chars[(int)((UIntPtr)charindex)] << 8) + (int)chars[(int)((IntPtr)((long)((ulong)(charindex + 1U))))]));
							num2 = 3;
							continue;
						case 6:
							goto IL_00F0;
						case 7:
							if (bMBO)
							{
								num2 = 4;
								continue;
							}
							c = (char)((int)chars[(int)((UIntPtr)charindex)] + ((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 1U))))] << 8));
							c2 = (char)((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 2U))))] + ((int)chars[(int)((IntPtr)((long)((ulong)(charindex + 3U))))] << 8));
							num2 = 0;
							continue;
						case 8:
							num2 = 2;
							continue;
						case 9:
							if (this.BytesInChar(chars, charindex) == 2U)
							{
								num2 = 8;
								continue;
							}
							if (true)
							{
							}
							num2 = 7;
							continue;
						case 10:
							goto IL_01BD;
						}
						break;
						IL_00F0:
						num = (uint)(c + ((uint)c2 << 16));
						num2 = 1;
					}
				}
				IL_00EB:
				IL_0102:
				IL_01BD:
				return this.MapCharToGlyph(num);
			}

			// Token: 0x17000756 RID: 1878
			// (get) Token: 0x060015D5 RID: 5589 RVA: 0x0010E9F4 File Offset: 0x0010D9F4
			public override uint language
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
					return this.m_bufTable.GetUint(this.m_ete.offset + 8U);
				}
			}

			// Token: 0x17000757 RID: 1879
			// (get) Token: 0x060015D6 RID: 5590 RVA: 0x0010EA48 File Offset: 0x0010DA48
			public override uint length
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
					return this.m_bufTable.GetUint(this.m_ete.offset + 4U);
				}
			}

			// Token: 0x17000758 RID: 1880
			// (get) Token: 0x060015D7 RID: 5591 RVA: 0x0010EA9C File Offset: 0x0010DA9C
			public uint nGroups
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
					return this.m_bufTable.GetUint(this.m_ete.offset + 8204U);
				}
			}

			// Token: 0x17000759 RID: 1881
			// (get) Token: 0x060015D8 RID: 5592 RVA: 0x0010EAF4 File Offset: 0x0010DAF4
			public ushort reserved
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
					return this.m_bufTable.GetUshort(this.m_ete.offset + 2U);
				}
			}

			// Token: 0x02000394 RID: 916
			public enum FieldOffsets
			{
				// Token: 0x0400150D RID: 5389
				firstGroup = 8208,
				// Token: 0x0400150E RID: 5390
				format = 0,
				// Token: 0x0400150F RID: 5391
				is32 = 12,
				// Token: 0x04001510 RID: 5392
				language = 8,
				// Token: 0x04001511 RID: 5393
				length = 4,
				// Token: 0x04001512 RID: 5394
				nGroups = 8204,
				// Token: 0x04001513 RID: 5395
				reserved = 2
			}

			// Token: 0x02000395 RID: 917
			public class Group
			{
				// Token: 0x060015D9 RID: 5593 RVA: 0x0010EB48 File Offset: 0x0010DB48
				public Group(uint offset, MBOBuffer bufTable)
				{
					this.ᜁ = offset;
					this.ᜀ = bufTable;
				}

				// Token: 0x1700075A RID: 1882
				// (get) Token: 0x060015DA RID: 5594 RVA: 0x0010EB6C File Offset: 0x0010DB6C
				public uint endCharCode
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
						return this.ᜀ.GetUint(this.ᜁ + 4U);
					}
				}

				// Token: 0x1700075B RID: 1883
				// (get) Token: 0x060015DB RID: 5595 RVA: 0x0010EBBC File Offset: 0x0010DBBC
				public uint startCharCode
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
						return this.ᜀ.GetUint(this.ᜁ);
					}
				}

				// Token: 0x1700075C RID: 1884
				// (get) Token: 0x060015DC RID: 5596 RVA: 0x0010EC08 File Offset: 0x0010DC08
				public uint startGlyphID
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
						return this.ᜀ.GetUint(this.ᜁ + 8U);
					}
				}

				// Token: 0x04001514 RID: 5396
				private MBOBuffer ᜀ;

				// Token: 0x04001515 RID: 5397
				private uint ᜁ;

				// Token: 0x02000396 RID: 918
				public enum FieldOffsets
				{
					// Token: 0x04001517 RID: 5399
					endCharCode = 4,
					// Token: 0x04001518 RID: 5400
					startCharCode = 0,
					// Token: 0x04001519 RID: 5401
					startGlyphID = 8
				}
			}
		}
	}
}
