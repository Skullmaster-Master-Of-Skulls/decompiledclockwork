using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000254 RID: 596
	public class OTFont
	{
		// Token: 0x06000FA9 RID: 4009 RVA: 0x000E064C File Offset: 0x000DF64C
		public OTFont()
		{
			this.ᜀ = false;
			this.m_file = null;
			this.MemBasedTables = new ArrayList();
			this.m_OutlineType = OTFont.OutlineType.OUTLINE_INVALID;
			this.m_OffsetTable = new OffsetTable(new OTFixed(1, 0), 0);
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x000E0694 File Offset: 0x000DF694
		public OTFont(OpenTypeFile f)
		{
			this.ᜀ = false;
			this.m_file = f;
			this.m_FontFileNumber = 0U;
			this.m_OffsetTable = null;
			this.m_maxpNumGlyphs = 0;
			this.m_arrUnicodeToGlyph_3_0 = null;
			this.m_arrUnicodeToGlyph_3_1 = null;
			this.m_arrUnicodeToGlyph_3_10 = null;
			this.m_bContainsMsSymbolEncodedCmap = false;
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x000E06E8 File Offset: 0x000DF6E8
		public OTFont(OpenTypeFile f, uint FontFileNumber, OffsetTable ot, OTFont.OutlineType outlineType)
		{
			this.ᜀ = false;
			this.m_file = f;
			this.m_FontFileNumber = FontFileNumber;
			this.m_OffsetTable = ot;
			this.m_OutlineType = outlineType;
			this.m_maxpNumGlyphs = 0;
			this.m_arrUnicodeToGlyph_3_0 = null;
			this.m_arrUnicodeToGlyph_3_1 = null;
			this.m_arrUnicodeToGlyph_3_10 = null;
			this.m_bContainsMsSymbolEncodedCmap = false;
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x000E0744 File Offset: 0x000DF744
		public void AddTable(OpenTypeTable t)
		{
			int num = 2;
			int num2 = 2;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					return;
				case 1:
					if (!(text == PdfNamedAction.b("\ue77f\uee81ﶃ\ue085", num)))
					{
						num2 = 6;
						continue;
					}
					this.m_OutlineType = OTFont.OutlineType.OUTLINE_TRUETYPE;
					num2 = 0;
					continue;
				case 3:
					goto IL_0055;
				case 4:
				{
					if (this.GetDirectoryEntry(t.m_tag) != null)
					{
						num2 = 9;
						continue;
					}
					DirectoryEntry directoryEntry = new DirectoryEntry
					{
						tag = new OTTag(t.m_tag.GetBytes()),
						checkSum = t.CalcChecksum(),
						offset = 0U,
						length = t.GetLength()
					};
					this.m_OffsetTable.DirectoryEntries.Add(directoryEntry);
					this.m_OffsetTable.numTables = this.m_OffsetTable.numTables + 1;
					this.MemBasedTables.Add(t);
					num2 = 8;
					continue;
				}
				case 5:
					num2 = 1;
					continue;
				case 6:
					return;
				case 7:
					goto IL_0063;
				case 8:
					if ((text = t.m_tag) != null)
					{
						num2 = 10;
						continue;
					}
					return;
				case 9:
					goto IL_00CB;
				case 10:
					num2 = 7;
					continue;
				}
				if (this.m_file != null)
				{
					num2 = 3;
					continue;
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
					num2 = 4;
					continue;
				}
				IL_0063:
				if (text == PdfNamedAction.b("썿쒁슃ꚅ", num))
				{
					goto IL_00D0;
				}
				if (true)
				{
				}
				num2 = 5;
			}
			IL_0055:
			throw new ApplicationException(PdfNamedAction.b("\ue17f\uf681\uf083\ue385\ue587憎\uf88b\ueb8d\uf48f늑\ue093秊뢗ﮙ\uf89b瞧肟쎡蒣튥즧좩삫쮭邯욱\udbb3隵\ud9b7骹\udabbힽ겿ꟁ\ue9c3꓅꧇막꧋\uaacd\uf0cf鷑胓郕럗듙\ua8dbﻝ迟胡軣菥诧黩", num));
			IL_00CB:
			throw new ArgumentException(PdfNamedAction.b("\uf47f\uea81\ue183ꚅﮇ憎\ue98b\ued8d憐\uf491ﶓ\uf395ﲗ몙\ue89bﾝ슟캡솣蚥즧용\udeab쮭톯횱춳隵\uddb7승햻춽뒿뇁\ue4c3꿅ꛇ\ueac9룋ꛍ뗏\uf2d1닓맕뛗껙", num));
			IL_00D0:
			this.m_OutlineType = OTFont.OutlineType.OUTLINE_POSTSCRIPT;
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x000E0944 File Offset: 0x000DF944
		public uint CalcChecksum()
		{
			switch (0)
			{
			default:
			{
				uint num;
				for (;;)
				{
					num = 0U;
					num += this.m_OffsetTable.CalcOffsetTableChecksum();
					num += this.m_OffsetTable.CalcDirectoryEntriesChecksum();
					int num2 = 4;
					for (;;)
					{
						int num3;
						uint num4;
						switch (num2)
						{
						case 0:
						{
							if (num3 >= this.m_OffsetTable.DirectoryEntries.Count)
							{
								num2 = 6;
								continue;
							}
							DirectoryEntry directoryEntry = (DirectoryEntry)this.m_OffsetTable.DirectoryEntries[num3];
							OpenTypeTable table = this.GetTable(directoryEntry);
							num4 = 0U;
							num2 = 8;
							continue;
						}
						case 1:
							goto IL_00E3;
						case 2:
							num3 = 0;
							num2 = 5;
							continue;
						case 3:
							goto IL_0078;
						case 4:
							goto IL_0062;
						case 5:
							goto IL_00E3;
						case 6:
							return num;
						case 7:
						{
							OpenTypeTable table;
							num4 = table.CalcChecksum();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0062;
							default:
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							break;
						}
						case 8:
						{
							OpenTypeTable table;
							if (table != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0078;
						}
						}
						break;
						IL_0062:
						if (this.m_OffsetTable != null)
						{
							num2 = 2;
							continue;
						}
						return num;
						IL_0078:
						if (true)
						{
						}
						num += num4;
						num3++;
						num2 = 1;
						continue;
						IL_00E3:
						num2 = 0;
					}
				}
				return num;
			}
			}
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x000E0AA8 File Offset: 0x000DFAA8
		public bool ContainsLatinOnly()
		{
			for (;;)
			{
				bool flag = true;
				int num = 9;
				for (;;)
				{
					uint num2;
					switch (num)
					{
					case 0:
						goto IL_00B0;
					case 1:
						if (this.m_arrUnicodeToGlyph_3_1[(int)((UIntPtr)num2)] != 0U)
						{
							num = 6;
							continue;
						}
						goto IL_00DF;
					case 2:
						flag = false;
						num = 4;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00DF;
						default:
							if (false)
							{
							}
							this.FastMapUnicodeToGlyphID(' ');
							num2 = 592U;
							num = 8;
							continue;
						}
						break;
					case 4:
						goto IL_0079;
					case 5:
						if (num2 >= 65535U)
						{
							num = 10;
							continue;
						}
						num = 1;
						continue;
					case 6:
						return false;
					case 7:
						if (flag)
						{
							num = 3;
							continue;
						}
						return flag;
					case 8:
						goto IL_00B0;
					case 9:
						if (this.ContainsMsSymbolEncodedCmap())
						{
							num = 2;
							continue;
						}
						goto IL_0079;
					case 10:
						return flag;
					}
					break;
					IL_0079:
					num = 7;
					continue;
					IL_00B0:
					num = 5;
					continue;
					IL_00DF:
					if (true)
					{
					}
					num2 += 1U;
					num = 0;
				}
			}
			return false;
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x000E0BCC File Offset: 0x000DFBCC
		public bool ContainsMsSymbolEncodedCmap()
		{
			int num = 11;
			for (;;)
			{
				IL_0009:
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00F8;
					case 1:
					{
						Table_cmap table_cmap = (Table_cmap)this.GetTable(PdfNamedAction.b("\uea88\ue68a\uec8cﾎ", num));
						num2 = 6;
						continue;
					}
					case 2:
					{
						Table_cmap table_cmap;
						if (table_cmap.GetEncodingTableEntry(3, 0) != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_00E6;
					}
					case 3:
						this.m_bContainsMsSymbolEncodedCmap = true;
						num2 = 5;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						default:
							if (false)
							{
							}
							goto IL_00E6;
						}
						break;
					case 6:
					{
						Table_cmap table_cmap;
						if (table_cmap != null)
						{
							num2 = 7;
							continue;
						}
						goto IL_00E6;
					}
					case 7:
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					if (!this.ᜀ)
					{
						num2 = 1;
						continue;
					}
					goto IL_00FA;
					IL_00E6:
					this.ᜀ = true;
					num2 = 0;
				}
			}
			IL_00F8:
			IL_00FA:
			return this.m_bContainsMsSymbolEncodedCmap;
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x000E0CDC File Offset: 0x000DFCDC
		public bool ContainsPostScriptOutlines()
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
			return this.m_OutlineType == OTFont.OutlineType.OUTLINE_POSTSCRIPT;
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x000E0D20 File Offset: 0x000DFD20
		public bool ContainsSymbolsOnly()
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				bool flag;
				for (;;)
				{
					IL_005C:
					flag = this.ContainsMsSymbolEncodedCmap();
					for (;;)
					{
						int num2 = 6;
						for (;;)
						{
							ushort num4;
							switch (num2)
							{
							case 0:
								if (true)
								{
								}
								goto IL_01A6;
							case 1:
								try
								{
									uint num3 = this.FastMapUnicodeToGlyphID((char)num4);
									goto IL_0179;
								}
								catch
								{
									goto IL_0179;
								}
								goto IL_01A6;
								IL_0179:
								num2 = 2;
								continue;
							case 2:
							{
								uint num3;
								if (num3 != 0U)
								{
									num2 = 14;
									continue;
								}
								goto IL_01A6;
							}
							case 3:
								flag = true;
								num2 = 5;
								continue;
							case 4:
								goto IL_0080;
							case 5:
								goto IL_015B;
							case 6:
								if (!flag)
								{
									num2 = 10;
									continue;
								}
								return flag;
							case 7:
							{
								if (num4 > 61695)
								{
									num2 = 9;
									continue;
								}
								uint num3 = 0U;
								num2 = 1;
								continue;
							}
							case 8:
								goto IL_0080;
							case 9:
								num2 = 11;
								continue;
							case 10:
							{
								int num5 = 0;
								num4 = 61440;
								num2 = 8;
								continue;
							}
							case 11:
								if (this.GetTable(PdfNamedAction.b("\ue587\ueb89\uf48bﺍ", num)) != null)
								{
									num2 = 13;
									continue;
								}
								return flag;
							case 12:
							{
								int num5;
								if (num5 == (int)this.GetMaxpNumGlyphs())
								{
									num2 = 3;
									continue;
								}
								return flag;
							}
							case 13:
								num2 = 12;
								continue;
							case 14:
							{
								int num5;
								num5++;
								num2 = 0;
								continue;
							}
							}
							goto IL_005C;
							IL_0080:
							num2 = 7;
							continue;
							IL_01A6:
							num4 += 1;
							num2 = 4;
						}
						IL_015B:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0171;
						}
					}
				}
				IL_0171:
				if (false)
				{
				}
				return flag;
			}
			}
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x000E0EFC File Offset: 0x000DFEFC
		public bool ContainsTrueTypeOutlines()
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
			return this.m_OutlineType == OTFont.OutlineType.OUTLINE_TRUETYPE;
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x000E0F40 File Offset: 0x000DFF40
		public uint FastMapUnicode32ToGlyphID(uint c)
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				uint num2;
				for (;;)
				{
					num2 = uint.MaxValue;
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
						{
							uint num4;
							Table_cmap.Format12.Group group;
							if (num4 > group.endCharCode - group.startCharCode)
							{
								num3 = 16;
								continue;
							}
							this.m_arrUnicodeToGlyph_3_10[(int)((UIntPtr)(group.startCharCode + num4))] = group.startGlyphID + num4;
							num4 += 1U;
							num3 = 3;
							continue;
						}
						case 1:
							if (this.m_arrUnicodeToGlyph_3_10 == null)
							{
								num3 = 5;
								continue;
							}
							goto IL_00FC;
						case 2:
						{
							uint num5 = 0U;
							num3 = 11;
							continue;
						}
						case 3:
							goto IL_0167;
						case 4:
						{
							IL_021C:
							uint num5;
							Table_cmap.Format12 format;
							if (num5 >= format.nGroups)
							{
								num3 = 13;
								continue;
							}
							Table_cmap.Format12.Group group = format.GetGroup(num5);
							uint num4 = 0U;
							num3 = 18;
							continue;
						}
						case 5:
						{
							Table_cmap table_cmap = (Table_cmap)this.GetTable(PdfNamedAction.b("\ue486\ue488\uea8aﶌ", num));
							num3 = 12;
							continue;
						}
						case 6:
							goto IL_0210;
						case 7:
							return num2;
						case 8:
							num2 = this.m_arrUnicodeToGlyph_3_10[(int)((UIntPtr)c)];
							num3 = 7;
							continue;
						case 9:
						{
							uint num6;
							uint num7;
							if (num6 >= num7)
							{
								num3 = 2;
								continue;
							}
							this.m_arrUnicodeToGlyph_3_10[(int)((UIntPtr)num6)] = 0U;
							num6 += 1U;
							num3 = 15;
							continue;
						}
						case 10:
							if (this.m_arrUnicodeToGlyph_3_10 != null)
							{
								num3 = 8;
								continue;
							}
							return num2;
						case 11:
							if (true)
							{
							}
							goto IL_0210;
						case 12:
						{
							Table_cmap table_cmap;
							if (table_cmap != null)
							{
								num3 = 14;
								continue;
							}
							goto IL_00FC;
						}
						case 13:
							goto IL_00FC;
						case 14:
						{
							Table_cmap table_cmap;
							Table_cmap.Format12 format = (Table_cmap.Format12)table_cmap.GetSubtable(3, 10);
							uint num7 = format.GetGroup(format.nGroups - 1U).endCharCode + 1U;
							this.m_arrUnicodeToGlyph_3_10 = new uint[num7];
							uint num6 = 0U;
							num3 = 17;
							continue;
						}
						case 15:
							goto IL_0255;
						case 16:
						{
							uint num5;
							num5 += 1U;
							num3 = 6;
							continue;
						}
						case 17:
							goto IL_0255;
						case 18:
							goto IL_0167;
						}
						break;
						IL_00FC:
						num3 = 10;
						continue;
						IL_0167:
						num3 = 0;
						continue;
						IL_0210:
						num3 = 4;
						continue;
						IL_0255:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_021C;
						default:
							if (false)
							{
							}
							num3 = 9;
							break;
						}
					}
				}
				return num2;
			}
			}
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x000E11F0 File Offset: 0x000E01F0
		public uint FastMapUnicodeToGlyphID(char c)
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				uint num2;
				for (;;)
				{
					num2 = uint.MaxValue;
					uint num3 = (uint)c;
					int num4 = 20;
					for (;;)
					{
						ushort num5;
						byte[] array;
						switch (num4)
						{
						case 0:
							num4 = 17;
							continue;
						case 1:
						{
							if (num5 >= 65535)
							{
								num4 = 5;
								continue;
							}
							array[0] = (byte)num5;
							array[1] = (byte)(num5 >> 8);
							Table_cmap.Subtable subtable;
							uint num6 = subtable.MapCharToGlyph(array, 0U);
							num4 = 8;
							continue;
						}
						case 2:
						{
							Table_cmap.Subtable subtable;
							if (subtable != null)
							{
								num4 = 0;
								continue;
							}
							goto IL_0230;
						}
						case 3:
							goto IL_0134;
						case 4:
							goto IL_0208;
						case 5:
							goto IL_0230;
						case 6:
						{
							Table_cmap.Subtable subtable;
							if (subtable.format != 6)
							{
								num4 = 16;
								continue;
							}
							goto IL_0329;
						}
						case 7:
							goto IL_0329;
						case 8:
						{
							uint num6;
							if (num6 != 0U)
							{
								num4 = 9;
								continue;
							}
							goto IL_0274;
						}
						case 9:
						{
							uint num6;
							this.m_arrUnicodeToGlyph_3_1[(int)num5] = num6;
							num4 = 23;
							continue;
						}
						case 10:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry;
							if (encodingTableEntry != null)
							{
								num4 = 18;
								continue;
							}
							goto IL_0230;
						}
						case 11:
						{
							Table_cmap table_cmap;
							if (table_cmap != null)
							{
								num4 = 24;
								continue;
							}
							goto IL_0230;
						}
						case 12:
						{
							this.m_arrUnicodeToGlyph_3_1 = new uint[65536];
							uint num7 = 0U;
							num4 = 25;
							continue;
						}
						case 13:
						{
							uint num7;
							if (num7 > 65535U)
							{
								num4 = 22;
								continue;
							}
							this.m_arrUnicodeToGlyph_3_1[(int)((UIntPtr)num7)] = 0U;
							num7 += 1U;
							num4 = 4;
							continue;
						}
						case 14:
							num4 = 6;
							continue;
						case 15:
							if (this.m_arrUnicodeToGlyph_3_1 != null)
							{
								num4 = 19;
								continue;
							}
							return num2;
						case 16:
							num3 = (uint)(c + '\uf000');
							goto IL_00D9;
						case 17:
						{
							Table_cmap.Subtable subtable;
							if (subtable.format > 0)
							{
								num4 = 14;
								continue;
							}
							goto IL_0329;
						}
						case 18:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry;
							Table_cmap table_cmap;
							Table_cmap.Subtable subtable = table_cmap.GetSubtable(encodingTableEntry);
							num4 = 2;
							continue;
						}
						case 19:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00D9;
							default:
								if (false)
								{
								}
								num2 = this.m_arrUnicodeToGlyph_3_1[(int)((UIntPtr)num3)];
								num4 = 26;
								continue;
							}
							break;
						case 20:
							if (this.m_arrUnicodeToGlyph_3_1 == null)
							{
								num4 = 12;
								continue;
							}
							goto IL_0230;
						case 21:
							goto IL_0134;
						case 22:
						{
							Table_cmap table_cmap = (Table_cmap)this.GetTable(PdfNamedAction.b("\uec8eﲐ\uf292\ue594", num));
							num4 = 11;
							continue;
						}
						case 23:
							goto IL_0274;
						case 24:
						{
							if (true)
							{
							}
							Table_cmap table_cmap;
							Table_cmap.EncodingTableEntry encodingTableEntry = table_cmap.GetEncodingTableEntry(3, 0);
							num4 = 10;
							continue;
						}
						case 25:
							goto IL_0208;
						case 26:
							return num2;
						}
						break;
						IL_00D9:
						num4 = 7;
						continue;
						IL_0134:
						num4 = 1;
						continue;
						IL_0208:
						num4 = 13;
						continue;
						IL_0230:
						num4 = 15;
						continue;
						IL_0274:
						num5 += 1;
						num4 = 21;
						continue;
						IL_0329:
						array = new byte[2];
						num5 = 0;
						num4 = 3;
					}
				}
				return num2;
			}
			}
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x000E1544 File Offset: 0x000E0544
		public uint FastMapCharToGlyphID(char c, bool remapFont)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				Table_cmap.Subtable subtable;
				uint num3;
				for (;;)
				{
					Table_cmap table_cmap = (Table_cmap)this.GetTable(PdfNamedAction.b("\ue37f\uef81\ue583\uf685", num));
					int num2 = 9;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00CF;
						case 1:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry;
							if (encodingTableEntry != null)
							{
								num2 = 24;
								continue;
							}
							goto IL_02F4;
						}
						case 2:
							if (subtable != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_02F4;
						case 3:
							num3 |= 61440U;
							num2 = 12;
							continue;
						case 4:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry = table_cmap.GetEncodingTableEntry(3, 1);
							num2 = 21;
							continue;
						}
						case 5:
							if (subtable.format > 0)
							{
								num2 = 19;
								continue;
							}
							goto IL_0237;
						case 6:
							num2 = 27;
							continue;
						case 7:
							num3 = (uint)c;
							goto IL_00D7;
						case 8:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry = table_cmap.GetEncodingTableEntry(1, 1);
							num2 = 26;
							continue;
						}
						case 9:
						{
							if (table_cmap == null)
							{
								num2 = 0;
								continue;
							}
							Table_cmap.EncodingTableEntry encodingTableEntry = table_cmap.GetEncodingTableEntry(3, 0);
							bool flag = false;
							num2 = 25;
							continue;
						}
						case 10:
						{
							bool flag = true;
							num2 = 15;
							continue;
						}
						case 11:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry;
							if (encodingTableEntry == null)
							{
								num2 = 18;
								continue;
							}
							goto IL_028C;
						}
						case 12:
							goto IL_01C2;
						case 13:
							num2 = 5;
							continue;
						case 14:
							if (subtable.format != 6)
							{
								num2 = 6;
								continue;
							}
							goto IL_0237;
						case 15:
							goto IL_00FA;
						case 16:
							if (remapFont)
							{
								num2 = 13;
								continue;
							}
							goto IL_0237;
						case 17:
						{
							bool flag = true;
							num2 = 22;
							continue;
						}
						case 18:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry = table_cmap.GetEncodingTableEntry(1, 0);
							num2 = 23;
							continue;
						}
						case 19:
							num2 = 14;
							continue;
						case 20:
						{
							if (true)
							{
							}
							Table_cmap.EncodingTableEntry encodingTableEntry;
							if (encodingTableEntry == null)
							{
								num2 = 8;
								continue;
							}
							goto IL_00FA;
						}
						case 21:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry;
							if (encodingTableEntry != null)
							{
								num2 = 17;
								continue;
							}
							goto IL_01F0;
						}
						case 22:
							goto IL_01F0;
						case 23:
							goto IL_028C;
						case 24:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry;
							subtable = table_cmap.GetSubtable(encodingTableEntry);
							num2 = 2;
							continue;
						}
						case 25:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry;
							if (encodingTableEntry == null)
							{
								num2 = 4;
								continue;
							}
							goto IL_01F0;
						}
						case 26:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry;
							if (encodingTableEntry != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_00FA;
						}
						case 27:
						{
							bool flag;
							if (!flag)
							{
								num2 = 3;
								continue;
							}
							goto IL_0237;
						}
						}
						break;
						IL_00D7:
						num2 = 16;
						continue;
						IL_02F4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D7;
						default:
							goto IL_030A;
						}
						IL_00FA:
						num2 = 1;
						continue;
						IL_01F0:
						num2 = 11;
						continue;
						IL_028C:
						num2 = 20;
					}
				}
				IL_00CF:
				return (uint)(c | '\uf000');
				IL_01C2:
				IL_0237:
				return subtable.MapCharToGlyph(num3);
				IL_030A:
				if (false)
				{
				}
				return (uint)c;
			}
			}
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x000E1864 File Offset: 0x000E0864
		public uint MapCharToGlyphID(char c, bool remapFont)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				Table_cmap.Subtable subtable;
				uint num3;
				for (;;)
				{
					Table_cmap table_cmap = (Table_cmap)this.GetTable(PdfNamedAction.b("\uea88\ue68a\uec8cﾎ", num));
					if (true)
					{
					}
					int num2 = 21;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							bool flag = true;
							num2 = 26;
							continue;
						}
						case 1:
							goto IL_01CA;
						case 2:
							num2 = 27;
							continue;
						case 3:
							if (subtable != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_02EE;
						case 4:
							num3 |= 61440U;
							num2 = 1;
							continue;
						case 5:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry = table_cmap.GetEncodingTableEntry(1, 0);
							num2 = 18;
							continue;
						}
						case 6:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry;
							if (encodingTableEntry == null)
							{
								num2 = 5;
								continue;
							}
							goto IL_028E;
						}
						case 7:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry;
							if (encodingTableEntry != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_02EE;
						}
						case 8:
							if (subtable.format > 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_023F;
						case 9:
							return (uint)c;
						case 10:
							num3 = (uint)c;
							goto IL_00DF;
						case 11:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry;
							subtable = table_cmap.GetSubtable(encodingTableEntry);
							num2 = 3;
							continue;
						}
						case 12:
							num2 = 8;
							continue;
						case 13:
							if (remapFont)
							{
								num2 = 12;
								continue;
							}
							goto IL_023F;
						case 14:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry;
							if (encodingTableEntry == null)
							{
								num2 = 19;
								continue;
							}
							goto IL_01F8;
						}
						case 15:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry;
							if (encodingTableEntry != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_01F8;
						}
						case 16:
						{
							bool flag = true;
							num2 = 22;
							continue;
						}
						case 17:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry;
							if (encodingTableEntry != null)
							{
								num2 = 16;
								continue;
							}
							goto IL_0102;
						}
						case 18:
							goto IL_028E;
						case 19:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry = table_cmap.GetEncodingTableEntry(3, 1);
							num2 = 15;
							continue;
						}
						case 20:
							num2 = 23;
							continue;
						case 21:
						{
							if (table_cmap == null)
							{
								num2 = 9;
								continue;
							}
							Table_cmap.EncodingTableEntry encodingTableEntry = table_cmap.GetEncodingTableEntry(3, 0);
							bool flag = false;
							num2 = 14;
							continue;
						}
						case 22:
							goto IL_0102;
						case 23:
						{
							bool flag;
							if (!flag)
							{
								num2 = 4;
								continue;
							}
							goto IL_023F;
						}
						case 24:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry;
							if (encodingTableEntry == null)
							{
								num2 = 25;
								continue;
							}
							goto IL_0102;
						}
						case 25:
						{
							Table_cmap.EncodingTableEntry encodingTableEntry = table_cmap.GetEncodingTableEntry(1, 1);
							num2 = 17;
							continue;
						}
						case 26:
							goto IL_01F8;
						case 27:
							if (subtable.format != 6)
							{
								num2 = 20;
								continue;
							}
							goto IL_023F;
						}
						break;
						IL_00DF:
						num2 = 13;
						continue;
						IL_02EE:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00DF;
						default:
							goto IL_0304;
						}
						IL_0102:
						num2 = 7;
						continue;
						IL_01F8:
						num2 = 6;
						continue;
						IL_028E:
						num2 = 24;
					}
				}
				return (uint)c;
				IL_01CA:
				IL_023F:
				return subtable.MapCharToGlyph(num3);
				IL_0304:
				if (false)
				{
				}
				return (uint)c;
			}
			}
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x000E1B7C File Offset: 0x000E0B7C
		public DirectoryEntry GetDirectoryEntry(OTTag tag)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_0092;
				case 2:
				{
					if (true)
					{
					}
					int num2 = 0;
					num = 5;
					continue;
				}
				case 3:
				{
					int num2;
					if (num2 >= this.m_OffsetTable.DirectoryEntries.Count)
					{
						num = 4;
						continue;
					}
					DirectoryEntry directoryEntry = (DirectoryEntry)this.m_OffsetTable.DirectoryEntries[num2];
					goto IL_00D4;
				}
				case 4:
					goto IL_00BB;
				case 5:
					goto IL_0092;
				case 6:
				{
					DirectoryEntry directoryEntry;
					if (directoryEntry.tag == tag)
					{
						num = 7;
						continue;
					}
					int num2;
					num2++;
					num = 1;
					continue;
				}
				case 7:
				{
					DirectoryEntry directoryEntry;
					return directoryEntry;
				}
				}
				if (this.m_OffsetTable == null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D4;
				default:
					if (false)
					{
					}
					num = 2;
					continue;
				}
				IL_0092:
				num = 3;
				continue;
				IL_00D4:
				num = 6;
			}
			IL_00BB:
			return null;
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x000E1C84 File Offset: 0x000E0C84
		public DirectoryEntry GetDirectoryEntry(ushort i)
		{
			DirectoryEntry directoryEntry;
			for (;;)
			{
				directoryEntry = null;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 4;
						continue;
					case 1:
						if (true)
						{
						}
						if (this.m_OffsetTable != null)
						{
							num = 0;
							continue;
						}
						return directoryEntry;
					case 2:
						directoryEntry = (DirectoryEntry)this.m_OffsetTable.DirectoryEntries[(int)i];
						num = 3;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A0;
						default:
							goto IL_007F;
						}
						break;
					case 4:
						if (i < this.m_OffsetTable.numTables)
						{
							goto IL_00A0;
						}
						return directoryEntry;
					}
					break;
					IL_00A0:
					num = 2;
				}
			}
			IL_007F:
			if (false)
			{
			}
			return directoryEntry;
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x000E1D40 File Offset: 0x000E0D40
		public OpenTypeFile GetFile()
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
			return this.m_file;
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x000E1D84 File Offset: 0x000E0D84
		public uint GetFontIndexInFile()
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
			return this.m_FontFileNumber;
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x000E1DC8 File Offset: 0x000E0DC8
		public DateTime GetFontModifiedDate()
		{
			int num = 8;
			if (true)
			{
			}
			DateTime modifiedDateTime = new DateTime(1904, 1, 1);
			try
			{
				for (;;)
				{
					Table_head table_head = (Table_head)this.GetTable(PdfNamedAction.b("\uee85\ued87\ueb89\ue88b", num));
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_007E;
						case 1:
							if (table_head != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_007E;
						case 2:
							modifiedDateTime = table_head.GetModifiedDateTime();
							num2 = 0;
							continue;
						case 3:
							goto IL_00A2;
						}
						break;
						IL_007E:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A2;
						default:
							if (false)
							{
							}
							num2 = 3;
							break;
						}
					}
				}
				IL_00A2:;
			}
			catch
			{
			}
			return modifiedDateTime;
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x000E1E98 File Offset: 0x000E0E98
		public string GetFontName()
		{
			int num = 3;
			string text;
			for (;;)
			{
				text = null;
				Table_name table_name = (Table_name)this.GetTable(PdfNamedAction.b("\uef80\ue282\ue884\ue286", num));
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (table_name != null)
						{
							num2 = 1;
							continue;
						}
						return text;
					case 1:
						text = table_name.GetNameString();
						num2 = 2;
						continue;
					case 2:
						goto IL_0062;
					}
					break;
				}
			}
			IL_0062:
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
				break;
			}
			return text;
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x000E1F38 File Offset: 0x000E0F38
		public string GetFontVersion()
		{
			int num = 8;
			string text;
			for (;;)
			{
				text = null;
				Table_name table_name = (Table_name)this.GetTable(PdfNamedAction.b("\ue885\ue987\ue789\ue98b", num));
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						text = table_name.GetVersionString();
						num2 = 2;
						continue;
					case 1:
						if (true)
						{
						}
						if (table_name != null)
						{
							num2 = 0;
							continue;
						}
						return text;
					case 2:
						goto IL_0074;
					}
					break;
				}
			}
			IL_0074:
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
			return text;
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x000E1FD8 File Offset: 0x000E0FD8
		public ushort GetMaxpNumGlyphs()
		{
			int num = 10;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00AD;
				case 1:
				{
					IL_0047:
					Table_maxp table_maxp = (Table_maxp)this.GetTable(PdfNamedAction.b("\ue587\ueb89\uf48bﺍ", num));
					num2 = 4;
					continue;
				}
				case 2:
					goto IL_00AB;
				case 4:
				{
					Table_maxp table_maxp;
					if (table_maxp == null)
					{
						num2 = 2;
						continue;
					}
					this.m_maxpNumGlyphs = table_maxp.NumGlyphs;
					num2 = 0;
					continue;
				}
				}
				if (this.m_maxpNumGlyphs == 0)
				{
					num2 = 1;
					continue;
				}
				IL_00AD:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0047;
				default:
					goto IL_00C3;
				}
			}
			IL_00AB:
			throw new InvalidOperationException(PdfNamedAction.b("\ue587\ueb89\uf48bﺍ낏\ue691\uf593\uf495\uf497ﾙ벛\uf39d즟톡힣쾥욧충貫솭슯銱\uddb3\ud8b5캷\udbb9킻ힽ꒿", num));
			IL_00C3:
			if (false)
			{
			}
			if (true)
			{
			}
			return this.m_maxpNumGlyphs;
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x000E20BC File Offset: 0x000E10BC
		public ushort GetNumTables()
		{
			ushort num;
			for (;;)
			{
				if (true)
				{
				}
				num = 0;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = this.m_OffsetTable.numTables;
						num2 = 2;
						continue;
					case 1:
						if (this.m_OffsetTable != null)
						{
							num2 = 0;
							continue;
						}
						return num;
					case 2:
						goto IL_0056;
					}
					break;
				}
			}
			IL_0056:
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
			return num;
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x000E2140 File Offset: 0x000E1140
		public OffsetTable GetOffsetTable()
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
			return this.m_OffsetTable;
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x000E2184 File Offset: 0x000E1184
		protected OpenTypeTable GetTable(DirectoryEntry de)
		{
			int num = 6;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					goto IL_0101;
				case 1:
				{
					OpenTypeTable openTypeTable;
					if (de.tag == openTypeTable.m_tag)
					{
						num = 4;
						continue;
					}
					num2++;
					num = 3;
					continue;
				}
				case 2:
					goto IL_00EA;
				case 3:
					goto IL_00BC;
				case 4:
				{
					OpenTypeTable openTypeTable;
					return openTypeTable;
				}
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0101;
					default:
						goto IL_0059;
					}
					break;
				case 7:
				{
					if (num2 >= this.MemBasedTables.Count)
					{
						num = 2;
						continue;
					}
					OpenTypeTable openTypeTable = (OpenTypeTable)this.MemBasedTables[num2];
					num = 1;
					continue;
				}
				}
				if (this.m_file != null)
				{
					num = 5;
					continue;
				}
				if (true)
				{
				}
				num2 = 0;
				num = 0;
				continue;
				IL_00BC:
				num = 7;
				continue;
				IL_0101:
				goto IL_00BC;
			}
			IL_0059:
			if (false)
			{
			}
			return this.m_file.GetTableManager().GetTable(this, de);
			IL_00EA:
			return null;
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x000E2298 File Offset: 0x000E1298
		public OpenTypeTable GetTable(OTTag tag)
		{
			OpenTypeTable openTypeTable;
			for (;;)
			{
				openTypeTable = null;
				DirectoryEntry directoryEntry = this.GetDirectoryEntry(tag);
				int num = 0;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						if (directoryEntry != null)
						{
							num = 1;
							continue;
						}
						return openTypeTable;
					case 1:
						openTypeTable = this.GetTable(directoryEntry);
						num = 2;
						continue;
					case 2:
						goto IL_0055;
					}
					break;
				}
			}
			IL_0055:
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
			return openTypeTable;
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x000E231C File Offset: 0x000E131C
		public OpenTypeTable GetTable(ushort i)
		{
			OpenTypeTable openTypeTable;
			for (;;)
			{
				openTypeTable = null;
				DirectoryEntry directoryEntry = this.GetDirectoryEntry(i);
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						openTypeTable = this.GetTable(directoryEntry);
						num = 1;
						continue;
					case 1:
						goto IL_0043;
					case 2:
						if (directoryEntry != null)
						{
							num = 0;
							continue;
						}
						return openTypeTable;
					}
					break;
				}
			}
			IL_0043:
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
				break;
			}
			return openTypeTable;
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x000E23A0 File Offset: 0x000E13A0
		public char MapGlyphIDToUnicode(uint nGlyphID, char Start)
		{
			char c;
			for (;;)
			{
				c = Start;
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.FastMapUnicodeToGlyphID(c) == nGlyphID)
						{
							num = 4;
							continue;
						}
						c += '\u0001';
						num = 1;
						continue;
					case 1:
						goto IL_0059;
					case 2:
						if (c < '\uffff')
						{
							num = 0;
							continue;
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
							num = 3;
							continue;
						}
						break;
					case 3:
						goto IL_009A;
					case 4:
						return c;
					case 5:
						goto IL_0059;
					}
					break;
					IL_0059:
					num = 2;
				}
			}
			return c;
			IL_009A:
			if (true)
			{
			}
			return char.MaxValue;
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x000E2458 File Offset: 0x000E1458
		public uint MapGlyphIDToUnicode32(uint nGlyphID, uint Start)
		{
			uint num;
			for (;;)
			{
				uint maxValue = uint.MaxValue;
				this.FastMapUnicode32ToGlyphID(0U);
				num = Start;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return maxValue;
					case 1:
						if ((ulong)num < (ulong)((long)this.m_arrUnicodeToGlyph_3_10.Length))
						{
							num2 = 3;
							continue;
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
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 2:
						return num;
					case 3:
						if (this.FastMapUnicode32ToGlyphID(num) == nGlyphID)
						{
							num2 = 2;
							continue;
						}
						num += 1U;
						num2 = 5;
						continue;
					case 4:
						goto IL_0062;
					case 5:
						goto IL_0062;
					}
					break;
					IL_0062:
					num2 = 1;
				}
			}
			return num;
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x000E2518 File Offset: 0x000E1518
		public static OTFont ReadFont(OpenTypeFile file, uint FontFileNumber, uint filepos)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				OTFont otfont;
				OffsetTable offsetTable;
				OTFont.OutlineType outlineType;
				for (;;)
				{
					otfont = null;
					offsetTable = OTFont.ReadOffsetTable(file, filepos);
					int num2 = 4;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
						{
							string text;
							if (!(text == PdfNamedAction.b("\uec8a\ue18c\uf68e\uf790", num)))
							{
								num2 = 6;
								continue;
							}
							goto IL_0125;
						}
						case 1:
							goto IL_013B;
						case 2:
							goto IL_00E3;
						case 3:
							goto IL_007B;
						case 4:
							if (offsetTable != null)
							{
								num2 = 3;
								continue;
							}
							return otfont;
						case 5:
							num2 = 0;
							continue;
						case 6:
							num2 = 2;
							continue;
						case 7:
							num2 = 13;
							continue;
						case 8:
							if ((int)offsetTable.numTables != offsetTable.DirectoryEntries.Count)
							{
								num2 = 11;
								continue;
							}
							outlineType = OTFont.OutlineType.OUTLINE_INVALID;
							num3 = 0;
							num2 = 1;
							continue;
						case 9:
						{
							if (num3 >= offsetTable.DirectoryEntries.Count)
							{
								num2 = 14;
								continue;
							}
							DirectoryEntry directoryEntry = (DirectoryEntry)offsetTable.DirectoryEntries[num3];
							num2 = 10;
							continue;
						}
						case 10:
						{
							string text;
							DirectoryEntry directoryEntry;
							if ((text = directoryEntry.tag) != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_00E3;
						}
						case 11:
							goto IL_0123;
						case 12:
							goto IL_013B;
						case 13:
						{
							string text;
							if (!(text == PdfNamedAction.b("좊쮌즎놐", num)))
							{
								num2 = 5;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_007B;
							default:
								goto IL_0093;
							}
							break;
						}
						case 14:
							goto IL_0161;
						}
						break;
						IL_007B:
						num2 = 8;
						continue;
						IL_00E3:
						num3++;
						num2 = 12;
						continue;
						IL_013B:
						num2 = 9;
					}
				}
				IL_0093:
				if (false)
				{
				}
				if (true)
				{
				}
				outlineType = OTFont.OutlineType.OUTLINE_POSTSCRIPT;
				return new OTFont(file, FontFileNumber, offsetTable, outlineType);
				IL_0123:
				return otfont;
				IL_0125:
				outlineType = OTFont.OutlineType.OUTLINE_TRUETYPE;
				return new OTFont(file, FontFileNumber, offsetTable, outlineType);
				IL_0161:
				return new OTFont(file, FontFileNumber, offsetTable, outlineType);
			}
			}
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x000E2734 File Offset: 0x000E1734
		protected static OffsetTable ReadOffsetTable(OpenTypeFile file, uint filepos)
		{
			switch (0)
			{
			default:
			{
				OffsetTable offsetTable;
				for (;;)
				{
					offsetTable = null;
					MBOBuffer mbobuffer = file.ReadPaddedBuffer(filepos, 12U);
					int num = 11;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 3;
							continue;
						case 1:
							return offsetTable;
						case 2:
							goto IL_00BE;
						case 3:
							if (OpenTypeFile.IsValidSfntVersion(mbobuffer.GetUint(0U)))
							{
								num = 4;
								continue;
							}
							goto IL_016C;
						case 4:
							offsetTable = new OffsetTable(mbobuffer);
							num = 6;
							continue;
						case 5:
							if (offsetTable != null)
							{
								num = 9;
								continue;
							}
							return offsetTable;
						case 6:
							goto IL_016C;
						case 7:
						{
							int num2;
							if (num2 >= (int)offsetTable.numTables)
							{
								num = 1;
								continue;
							}
							uint num3 = filepos + 12U + (uint)(num2 * 16);
							MBOBuffer mbobuffer2 = file.ReadPaddedBuffer(num3, 16U);
							num = 10;
							continue;
						}
						case 8:
							goto IL_00BE;
						case 9:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_016C;
							default:
							{
								if (false)
								{
								}
								int num2 = 0;
								num = 8;
								continue;
							}
							}
							break;
						case 10:
						{
							MBOBuffer mbobuffer2;
							if (mbobuffer2 == null)
							{
								num = 12;
								continue;
							}
							DirectoryEntry directoryEntry = new DirectoryEntry(mbobuffer2);
							offsetTable.DirectoryEntries.Add(directoryEntry);
							int num2;
							num2++;
							num = 2;
							continue;
						}
						case 11:
							if (mbobuffer != null)
							{
								num = 0;
								continue;
							}
							goto IL_016C;
						case 12:
							return offsetTable;
						}
						break;
						IL_00BE:
						num = 7;
						continue;
						IL_016C:
						num = 5;
					}
				}
				return offsetTable;
			}
			}
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x000E28D8 File Offset: 0x000E18D8
		public void RemoveTable(OTTag tag)
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				int num2 = 9;
				for (;;)
				{
					int num4;
					switch (num2)
					{
					case 0:
					{
						DirectoryEntry directoryEntry;
						if (tag == directoryEntry.tag)
						{
							num2 = 4;
							continue;
						}
						int num3;
						num3++;
						num2 = 3;
						continue;
					}
					case 1:
						this.MemBasedTables.RemoveAt(num4);
						num2 = 23;
						continue;
					case 2:
					{
						int num3;
						if (num3 >= this.m_OffsetTable.DirectoryEntries.Count)
						{
							if (true)
							{
							}
							num2 = 24;
							continue;
						}
						DirectoryEntry directoryEntry = (DirectoryEntry)this.m_OffsetTable.DirectoryEntries[num3];
						num2 = 0;
						continue;
					}
					case 3:
						goto IL_02C4;
					case 4:
					{
						int num3;
						this.m_OffsetTable.DirectoryEntries.RemoveAt(num3);
						this.m_OffsetTable.numTables = this.m_OffsetTable.numTables - 1;
						num2 = 5;
						continue;
					}
					case 5:
						goto IL_0348;
					case 6:
						num2 = 21;
						continue;
					case 7:
						goto IL_02BF;
					case 8:
						goto IL_0165;
					case 10:
						goto IL_00A6;
					case 11:
						return;
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0105;
						default:
						{
							if (false)
							{
							}
							string text;
							if ((text = tag) != null)
							{
								num2 = 6;
								continue;
							}
							return;
						}
						}
						break;
					case 13:
					{
						string text;
						if (!(text == PdfNamedAction.b("\ue086\ue588\uf28a\ueb8c", num)))
						{
							num2 = 11;
							continue;
						}
						this.m_OutlineType = OTFont.OutlineType.OUTLINE_INVALID;
						num2 = 16;
						continue;
					}
					case 14:
						goto IL_00A1;
					case 15:
						goto IL_02C4;
					case 16:
						goto IL_022B;
					case 17:
					{
						if (num4 >= this.MemBasedTables.Count)
						{
							num2 = 10;
							continue;
						}
						OpenTypeTable openTypeTable = (OpenTypeTable)this.MemBasedTables[num4];
						num2 = 20;
						continue;
					}
					case 18:
						goto IL_0165;
					case 19:
					{
						if (this.GetDirectoryEntry(tag) == null)
						{
							num2 = 7;
							continue;
						}
						int num3 = 0;
						num2 = 15;
						continue;
					}
					case 20:
					{
						OpenTypeTable openTypeTable;
						if (tag == openTypeTable.m_tag)
						{
							num2 = 1;
							continue;
						}
						num4++;
						num2 = 8;
						continue;
					}
					case 21:
					{
						string text;
						if (!(text == PdfNamedAction.b("쒆쾈춊권", num)))
						{
							num2 = 22;
							continue;
						}
						goto IL_0190;
					}
					case 22:
						num2 = 13;
						continue;
					case 23:
						goto IL_0105;
					case 24:
						goto IL_0348;
					}
					if (this.m_file != null)
					{
						num2 = 14;
						continue;
					}
					num2 = 19;
					continue;
					IL_00A6:
					num2 = 12;
					continue;
					IL_0105:
					goto IL_00A6;
					IL_0165:
					num2 = 17;
					continue;
					IL_02C4:
					num2 = 2;
					continue;
					IL_0348:
					num4 = 0;
					num2 = 18;
				}
				IL_00A1:
				throw new ApplicationException(PdfNamedAction.b("\ue686ﶈﾊ\ue88c\ue28e\ue190\ue792\uf094\uf396릘\uef9a\uf29c뾞펠욢좤좦\udfa8캪趬캮醰잲풴햶햸\udeba鶼\ud9be돀곂\ua8c4\ue7c6\ua8c8\uebcaꯌꛎ뷐뛒\uf8d4뗖룘\ua8da룜믞쇠곢뇤ꇦ蛨藪駬쿮黰釲鿴鋶髸迺", num));
				IL_0190:
				this.m_OutlineType = OTFont.OutlineType.OUTLINE_INVALID;
				return;
				IL_022B:
				return;
				IL_02BF:
				throw new ArgumentException(PdfNamedAction.b("\uf386\ue188\uee8a권ﲎ\ue190\uf692\uf694ﺖﾘ\uf29a\uf89cﮞ膠힢쒤얦얨캪趬쮮\udeb0횲운\ud9b6麸쾺鶼\udbbe껀ꛂ뛄꧆\ueec8뿊\uedcc\uaace꧐뫒ꛔꏖ律닚돜\uffde闠询胤쟦迨蓪菬鯮", num));
			}
			}
		}

		// Token: 0x04001017 RID: 4119
		private bool ᜀ;

		// Token: 0x04001018 RID: 4120
		protected uint[] m_arrUnicodeToGlyph_3_0;

		// Token: 0x04001019 RID: 4121
		protected uint[] m_arrUnicodeToGlyph_3_1;

		// Token: 0x0400101A RID: 4122
		protected uint[] m_arrUnicodeToGlyph_3_10;

		// Token: 0x0400101B RID: 4123
		protected bool m_bContainsMsSymbolEncodedCmap;

		// Token: 0x0400101C RID: 4124
		protected OpenTypeFile m_file;

		// Token: 0x0400101D RID: 4125
		protected uint m_FontFileNumber;

		// Token: 0x0400101E RID: 4126
		protected ushort m_maxpNumGlyphs;

		// Token: 0x0400101F RID: 4127
		protected OffsetTable m_OffsetTable;

		// Token: 0x04001020 RID: 4128
		protected OTFont.OutlineType m_OutlineType;

		// Token: 0x04001021 RID: 4129
		protected ArrayList MemBasedTables;

		// Token: 0x04001022 RID: 4130
		private bool ᜁ;

		// Token: 0x02000255 RID: 597
		public enum OutlineType
		{
			// Token: 0x04001024 RID: 4132
			OUTLINE_INVALID,
			// Token: 0x04001025 RID: 4133
			OUTLINE_TRUETYPE,
			// Token: 0x04001026 RID: 4134
			OUTLINE_POSTSCRIPT
		}
	}
}
