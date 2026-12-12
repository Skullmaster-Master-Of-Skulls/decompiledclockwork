using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x020001F1 RID: 497
	public class Table_EBLC : OpenTypeTable
	{
		// Token: 0x06000DB3 RID: 3507 RVA: 0x000D0750 File Offset: 0x000CF750
		public Table_EBLC(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x000D0768 File Offset: 0x000CF768
		public Table_EBLC(OTTag tag, MBOBuffer buf, Table_EBDT tableEDBT)
			: base(tag, buf)
		{
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x000D0780 File Offset: 0x000CF780
		public Table_EBLC.bitmapSizeTable GetBitmapSizeTable(uint i)
		{
			switch (0)
			{
			default:
			{
				Table_EBLC.bitmapSizeTable bitmapSizeTable;
				for (;;)
				{
					if (true)
					{
					}
					bitmapSizeTable = null;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return bitmapSizeTable;
						case 1:
							if (i < this.numSizes)
							{
								num = 2;
								continue;
							}
							return bitmapSizeTable;
						case 2:
						{
							bitmapSizeTable = new Table_EBLC.bitmapSizeTable();
							uint num2 = 8U + i * 48U;
							bitmapSizeTable.indexSubTableArrayOffset = this.m_bufTable.GetUint(num2);
							bitmapSizeTable.indexTablesSize = this.m_bufTable.GetUint(num2 + 4U);
							bitmapSizeTable.numberOfIndexSubTables = this.m_bufTable.GetUint(num2 + 8U);
							bitmapSizeTable.colorRef = this.m_bufTable.GetUint(num2 + 12U);
							uint num3 = num2 + 16U;
							bitmapSizeTable.hori.ascender = this.m_bufTable.GetSbyte(num3);
							bitmapSizeTable.hori.descender = this.m_bufTable.GetSbyte(num3 + 1U);
							bitmapSizeTable.hori.widthMax = this.m_bufTable.GetByte(num3 + 2U);
							bitmapSizeTable.hori.caretSlopeNumerator = this.m_bufTable.GetSbyte(num3 + 3U);
							bitmapSizeTable.hori.caretSlopeDenominator = this.m_bufTable.GetSbyte(num3 + 4U);
							bitmapSizeTable.hori.caretOffset = this.m_bufTable.GetSbyte(num3 + 5U);
							bitmapSizeTable.hori.minOriginSB = this.m_bufTable.GetSbyte(num3 + 6U);
							bitmapSizeTable.hori.minAdvanceSB = this.m_bufTable.GetSbyte(num3 + 7U);
							bitmapSizeTable.hori.maxBeforeBL = this.m_bufTable.GetSbyte(num3 + 8U);
							bitmapSizeTable.hori.minAfterBL = this.m_bufTable.GetSbyte(num3 + 9U);
							bitmapSizeTable.hori.pad1 = this.m_bufTable.GetSbyte(num3 + 10U);
							bitmapSizeTable.hori.pad2 = this.m_bufTable.GetSbyte(num3 + 11U);
							uint num4 = num2 + 28U;
							bitmapSizeTable.vert.ascender = this.m_bufTable.GetSbyte(num4);
							bitmapSizeTable.vert.descender = this.m_bufTable.GetSbyte(num4 + 1U);
							bitmapSizeTable.vert.widthMax = this.m_bufTable.GetByte(num4 + 2U);
							bitmapSizeTable.vert.caretSlopeNumerator = this.m_bufTable.GetSbyte(num4 + 3U);
							bitmapSizeTable.vert.caretSlopeDenominator = this.m_bufTable.GetSbyte(num4 + 4U);
							bitmapSizeTable.vert.caretOffset = this.m_bufTable.GetSbyte(num4 + 5U);
							bitmapSizeTable.vert.minOriginSB = this.m_bufTable.GetSbyte(num4 + 6U);
							bitmapSizeTable.vert.minAdvanceSB = this.m_bufTable.GetSbyte(num4 + 7U);
							bitmapSizeTable.vert.maxBeforeBL = this.m_bufTable.GetSbyte(num4 + 8U);
							bitmapSizeTable.vert.minAfterBL = this.m_bufTable.GetSbyte(num4 + 9U);
							bitmapSizeTable.vert.pad1 = this.m_bufTable.GetSbyte(num4 + 10U);
							bitmapSizeTable.vert.pad2 = this.m_bufTable.GetSbyte(num4 + 11U);
							bitmapSizeTable.startGlyphIndex = this.m_bufTable.GetUshort(num2 + 40U);
							bitmapSizeTable.endGlyphIndex = this.m_bufTable.GetUshort(num2 + 42U);
							bitmapSizeTable.ppemX = this.m_bufTable.GetByte(num2 + 44U);
							bitmapSizeTable.ppemY = this.m_bufTable.GetByte(num2 + 45U);
							bitmapSizeTable.bitDepth = this.m_bufTable.GetByte(num2 + 46U);
							bitmapSizeTable.flags = this.m_bufTable.GetSbyte(num2 + 47U);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						}
						}
						break;
					}
				}
				return bitmapSizeTable;
			}
			}
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x000D0B50 File Offset: 0x000CFB50
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0070;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0068;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						break;
					}
					break;
				case 2:
					this.m_cache = new Table_EBLC.EBLC_cache(this);
					goto IL_0068;
				}
				if (this.m_cache == null)
				{
					num = 2;
					continue;
				}
				break;
				IL_0068:
				num = 0;
			}
			IL_0070:
			return this.m_cache;
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x000D0BD8 File Offset: 0x000CFBD8
		public Table_EBLC.indexSubTable GetIndexSubTable(Table_EBLC.bitmapSizeTable bss, Table_EBLC.indexSubTableArray ista)
		{
			switch (0)
			{
			default:
			{
				Table_EBLC.indexSubTable indexSubTable;
				uint num;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0462;
					default:
					{
						if (false)
						{
						}
						indexSubTable = null;
						num = bss.indexSubTableArrayOffset + ista.additionalOffsetToIndexSubtable;
						ushort @ushort = this.m_bufTable.GetUshort(num);
						int num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								num2 = 2;
								continue;
							case 1:
								switch (@ushort)
								{
								case 1:
									goto IL_0462;
								case 2:
									goto IL_011B;
								case 3:
									goto IL_04C7;
								case 4:
									goto IL_0091;
								case 5:
									goto IL_02AF;
								default:
									num2 = 0;
									continue;
								}
								break;
							case 2:
								return indexSubTable;
							}
							break;
						}
						break;
					}
					}
				}
				IL_0091:
				Table_EBLC.indexSubTable4 indexSubTable2 = new Table_EBLC.indexSubTable4(num, this.m_bufTable);
				indexSubTable = indexSubTable2;
				indexSubTable.header = new Table_EBLC.indexSubHeader();
				indexSubTable.header.indexFormat = this.m_bufTable.GetUshort(num);
				indexSubTable.header.imageFormat = this.m_bufTable.GetUshort(num + 2U);
				indexSubTable.header.imageDataOffset = this.m_bufTable.GetUint(num + 4U);
				indexSubTable2.numGlyphs = this.m_bufTable.GetUint(num + Table_EBLC.indexSubTable.headerLength);
				return indexSubTable;
				IL_011B:
				Table_EBLC.indexSubTable2 indexSubTable3 = new Table_EBLC.indexSubTable2(num, this.m_bufTable);
				indexSubTable = indexSubTable3;
				indexSubTable3.bigMetrics = new Table_EBDT.bigGlyphMetrics();
				indexSubTable.header = new Table_EBLC.indexSubHeader();
				indexSubTable.header.indexFormat = this.m_bufTable.GetUshort(num);
				indexSubTable.header.imageFormat = this.m_bufTable.GetUshort(num + 2U);
				indexSubTable.header.imageDataOffset = this.m_bufTable.GetUint(num + 4U);
				indexSubTable3.imageSize = this.m_bufTable.GetUint(num + Table_EBLC.indexSubTable.headerLength);
				indexSubTable3.bigMetrics.height = this.m_bufTable.GetByte(num + Table_EBLC.indexSubTable.headerLength + 4U);
				indexSubTable3.bigMetrics.width = this.m_bufTable.GetByte(num + Table_EBLC.indexSubTable.headerLength + 5U);
				indexSubTable3.bigMetrics.horiBearingX = this.m_bufTable.GetSbyte(num + Table_EBLC.indexSubTable.headerLength + 6U);
				indexSubTable3.bigMetrics.horiBearingY = this.m_bufTable.GetSbyte(num + Table_EBLC.indexSubTable.headerLength + 7U);
				indexSubTable3.bigMetrics.horiAdvance = this.m_bufTable.GetByte(num + Table_EBLC.indexSubTable.headerLength + 8U);
				indexSubTable3.bigMetrics.vertBearingX = this.m_bufTable.GetSbyte(num + Table_EBLC.indexSubTable.headerLength + 9U);
				indexSubTable3.bigMetrics.vertBearingY = this.m_bufTable.GetSbyte(num + Table_EBLC.indexSubTable.headerLength + 10U);
				indexSubTable3.bigMetrics.vertAdvance = this.m_bufTable.GetByte(num + Table_EBLC.indexSubTable.headerLength + 11U);
				return indexSubTable;
				IL_02AF:
				if (true)
				{
				}
				Table_EBLC.indexSubTable5 indexSubTable4 = new Table_EBLC.indexSubTable5(num, this.m_bufTable);
				indexSubTable = indexSubTable4;
				indexSubTable4.bigMetrics = new Table_EBDT.bigGlyphMetrics();
				indexSubTable.header = new Table_EBLC.indexSubHeader();
				indexSubTable.header.indexFormat = this.m_bufTable.GetUshort(num);
				indexSubTable.header.imageFormat = this.m_bufTable.GetUshort(num + 2U);
				indexSubTable.header.imageDataOffset = this.m_bufTable.GetUint(num + 4U);
				indexSubTable4.imageSize = this.m_bufTable.GetUint(num + Table_EBLC.indexSubTable.headerLength);
				indexSubTable4.bigMetrics.height = this.m_bufTable.GetByte(num + Table_EBLC.indexSubTable.headerLength + 4U);
				indexSubTable4.bigMetrics.width = this.m_bufTable.GetByte(num + Table_EBLC.indexSubTable.headerLength + 5U);
				indexSubTable4.bigMetrics.horiBearingX = this.m_bufTable.GetSbyte(num + Table_EBLC.indexSubTable.headerLength + 6U);
				indexSubTable4.bigMetrics.horiBearingY = this.m_bufTable.GetSbyte(num + Table_EBLC.indexSubTable.headerLength + 7U);
				indexSubTable4.bigMetrics.horiAdvance = this.m_bufTable.GetByte(num + Table_EBLC.indexSubTable.headerLength + 8U);
				indexSubTable4.bigMetrics.vertBearingX = this.m_bufTable.GetSbyte(num + Table_EBLC.indexSubTable.headerLength + 9U);
				indexSubTable4.bigMetrics.vertBearingY = this.m_bufTable.GetSbyte(num + Table_EBLC.indexSubTable.headerLength + 10U);
				indexSubTable4.bigMetrics.vertAdvance = this.m_bufTable.GetByte(num + Table_EBLC.indexSubTable.headerLength + 11U);
				indexSubTable4.numGlyphs = this.m_bufTable.GetUint(num + Table_EBLC.indexSubTable.headerLength + 12U);
				return indexSubTable;
				IL_0462:
				Table_EBLC.indexSubTable1 indexSubTable5 = new Table_EBLC.indexSubTable1(num, this.m_bufTable);
				indexSubTable = indexSubTable5;
				indexSubTable.header = new Table_EBLC.indexSubHeader();
				indexSubTable.header.indexFormat = this.m_bufTable.GetUshort(num);
				indexSubTable.header.imageFormat = this.m_bufTable.GetUshort(num + 2U);
				indexSubTable.header.imageDataOffset = this.m_bufTable.GetUint(num + 4U);
				return indexSubTable;
				IL_04C7:
				Table_EBLC.indexSubTable3 indexSubTable6 = new Table_EBLC.indexSubTable3(num, this.m_bufTable);
				indexSubTable = indexSubTable6;
				indexSubTable.header = new Table_EBLC.indexSubHeader();
				indexSubTable.header.indexFormat = this.m_bufTable.GetUshort(num);
				indexSubTable.header.imageFormat = this.m_bufTable.GetUshort(num + 2U);
				indexSubTable.header.imageDataOffset = this.m_bufTable.GetUint(num + 4U);
				return indexSubTable;
			}
			}
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x000D1114 File Offset: 0x000D0114
		public Table_EBLC.indexSubTableArray[] GetIndexSubTableArray(Table_EBLC.bitmapSizeTable bss)
		{
			Table_EBLC.indexSubTableArray[] array;
			for (;;)
			{
				array = null;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						uint num2;
						if (num2 >= bss.numberOfIndexSubTables)
						{
							num = 5;
							continue;
						}
						array[(int)((UIntPtr)num2)] = new Table_EBLC.indexSubTableArray();
						array[(int)((UIntPtr)num2)].firstGlyphIndex = this.m_bufTable.GetUshort(bss.indexSubTableArrayOffset + num2 * 8U);
						array[(int)((UIntPtr)num2)].lastGlyphIndex = this.m_bufTable.GetUshort(bss.indexSubTableArrayOffset + num2 * 8U + 2U);
						array[(int)((UIntPtr)num2)].additionalOffsetToIndexSubtable = this.m_bufTable.GetUint(bss.indexSubTableArrayOffset + num2 * 8U + 4U);
						num2 += 1U;
						num = 2;
						continue;
					}
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return array;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							goto IL_0057;
						}
						break;
					case 2:
						goto IL_0057;
					case 3:
						if (bss.indexSubTableArrayOffset < this.m_bufTable.GetLength())
						{
							num = 4;
							continue;
						}
						return array;
					case 4:
					{
						array = new Table_EBLC.indexSubTableArray[bss.numberOfIndexSubTables];
						uint num2 = 0U;
						num = 1;
						continue;
					}
					case 5:
						return array;
					}
					break;
					IL_0057:
					num = 0;
				}
			}
			return array;
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x000D1258 File Offset: 0x000D0258
		public Table_EBDT getTableEDBT()
		{
			int num = 4;
			if (this.m_tableEDBT == null)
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
					if (true)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("횁\ue583\ue485\ue487\uef89겋쮍풏킑삓뚕\uf097ﮙ\uef9b뺝캟춡킣蚥쪧쾩즫삭邯솱톳습隷", num));
				}
			}
			return this.m_tableEDBT;
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x000D12C0 File Offset: 0x000D02C0
		public bool setTableEDBT(Table_EBDT tableEDBT)
		{
			int num = 17;
			bool flag = true;
			if (tableEDBT == null)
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
					throw new ArgumentNullException(PdfNamedAction.b("ﮎ\uf090\uf192璉\uf296\udc98\udf9a\udf9c쮞膠쮢쒤풦覨얪슬\udbae醰톲킴튶ힸ鮺캼\udabe뗀\ue3c2꓄꧆귈\uebca\ua4cc볎\uf1d0뷒ꃔ믖뗘\uf5da", num));
				}
			}
			this.m_tableEDBT = tableEDBT;
			return flag;
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06000DBB RID: 3515 RVA: 0x000D132C File Offset: 0x000D032C
		public uint numSizes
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
				return this.m_bufTable.GetUint(4U);
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06000DBC RID: 3516 RVA: 0x000D1374 File Offset: 0x000D0374
		public OTFixed version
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
				return this.m_bufTable.GetFixed(0U);
			}
		}

		// Token: 0x04000E1A RID: 3610
		protected Table_EBDT m_tableEDBT;

		// Token: 0x020001F2 RID: 498
		public class bitmapSizeTable
		{
			// Token: 0x04000E1B RID: 3611
			public const ushort bufSize = 48;

			// Token: 0x04000E1C RID: 3612
			public byte bitDepth;

			// Token: 0x04000E1D RID: 3613
			public uint colorRef;

			// Token: 0x04000E1E RID: 3614
			public ushort endGlyphIndex;

			// Token: 0x04000E1F RID: 3615
			public sbyte flags;

			// Token: 0x04000E20 RID: 3616
			public Table_EBLC.sbitLineMetrics hori = new Table_EBLC.sbitLineMetrics();

			// Token: 0x04000E21 RID: 3617
			public uint indexSubTableArrayOffset;

			// Token: 0x04000E22 RID: 3618
			public uint indexTablesSize;

			// Token: 0x04000E23 RID: 3619
			public uint numberOfIndexSubTables;

			// Token: 0x04000E24 RID: 3620
			public byte ppemX;

			// Token: 0x04000E25 RID: 3621
			public byte ppemY;

			// Token: 0x04000E26 RID: 3622
			public ushort startGlyphIndex;

			// Token: 0x04000E27 RID: 3623
			public Table_EBLC.sbitLineMetrics vert = new Table_EBLC.sbitLineMetrics();

			// Token: 0x020001F3 RID: 499
			public enum FieldOffsets
			{
				// Token: 0x04000E29 RID: 3625
				bitDepth = 46,
				// Token: 0x04000E2A RID: 3626
				colorRef = 12,
				// Token: 0x04000E2B RID: 3627
				endGlyphIndex = 42,
				// Token: 0x04000E2C RID: 3628
				flags = 47,
				// Token: 0x04000E2D RID: 3629
				hori = 16,
				// Token: 0x04000E2E RID: 3630
				indexSubTableArrayOffset = 0,
				// Token: 0x04000E2F RID: 3631
				indexTablesSize = 4,
				// Token: 0x04000E30 RID: 3632
				numberOfIndexSubTables = 8,
				// Token: 0x04000E31 RID: 3633
				ppemX = 44,
				// Token: 0x04000E32 RID: 3634
				ppemY,
				// Token: 0x04000E33 RID: 3635
				startGlyphIndex = 40,
				// Token: 0x04000E34 RID: 3636
				vert = 28
			}
		}

		// Token: 0x020001F4 RID: 500
		public class EBLC_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06000DBE RID: 3518 RVA: 0x000D13E8 File Offset: 0x000D03E8
			public EBLC_cache(Table_EBLC OwnerTable)
			{
				this.m_version = OwnerTable.version;
				this.m_numSizes = OwnerTable.numSizes;
				this.m_tableEBDT = OwnerTable.getTableEDBT();
				this.m_bitmapSizeTables = new ArrayList((int)this.m_numSizes);
				for (uint num = 0U; num < this.m_numSizes; num += 1U)
				{
					Table_EBLC.bitmapSizeTable bitmapSizeTable = OwnerTable.GetBitmapSizeTable(num);
					this.m_bitmapSizeTables.Add(new Table_EBLC.EBLC_cache.bitmapSizeTableCache(OwnerTable, bitmapSizeTable));
				}
			}

			// Token: 0x06000DBF RID: 3519 RVA: 0x000D1460 File Offset: 0x000D0460
			public bool addBitmapSizeTableCache(uint nIndex, Table_EBLC.EBLC_cache.bitmapSizeTableCache bstc)
			{
				int num = 18;
				for (;;)
				{
					bool flag = true;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (nIndex > this.m_numSizes)
							{
								num2 = 1;
								continue;
							}
							goto IL_00A3;
						case 1:
							goto IL_006F;
						case 2:
							goto IL_003E;
						case 3:
							if (true)
							{
							}
							if (bstc == null)
							{
								num2 = 2;
								continue;
							}
							num2 = 0;
							continue;
						}
						break;
					}
				}
				IL_003E:
				throw new ArgumentNullException(PdfNamedAction.b("톏\ue091\uf393\ue395\uf597ﾙ\uf29b\uea9d肟송얣좥袧쒩쎫\udaad邯킱톳隵횷쾹킻튽", num));
				IL_006F:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_00A3:
					this.m_bitmapSizeTables.Insert((int)nIndex, bstc.Clone());
					this.m_numSizes += 1U;
					this.m_bDirty = true;
					bool flag;
					return flag;
				}
				default:
					if (false)
					{
					}
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("ﺏ\udb91望\uf295ﶗ\ue299벛\uf79d펟芡쮣펥\udca7誩쎫좭邯삱햳\ud8b5\udfb7\udfb9銻", num));
				}
			}

			// Token: 0x06000DC0 RID: 3520 RVA: 0x000D1544 File Offset: 0x000D0544
			public override OpenTypeTable GenerateTable()
			{
				int num = 14;
				switch (0)
				{
				default:
				{
					MBOBuffer mbobuffer;
					MBOBuffer mbobuffer2;
					for (;;)
					{
						uint num2 = 8U;
						ushort num3 = 0;
						int num4 = 17;
						for (;;)
						{
							uint num5;
							uint num6;
							Table_EBLC.EBLC_cache.indexSubTableArrayCache indexSubTableArrayCache;
							uint num10;
							int num14;
							switch (num4)
							{
							case 0:
								mbobuffer.SetUshort((ushort)num5, num6 + Table_EBLC.indexSubTable.headerLength + (uint)((indexSubTableArrayCache.lastGlyphIndex - indexSubTableArrayCache.firstGlyphIndex + 1) * 2));
								num4 = 26;
								continue;
							case 1:
								goto IL_0BED;
							case 2:
								goto IL_06B8;
							case 3:
							{
								ushort num7;
								if (num7 <= indexSubTableArrayCache.lastGlyphIndex)
								{
									num4 = 29;
									continue;
								}
								goto IL_05A7;
							}
							case 4:
							{
								uint num8;
								mbobuffer2 = new MBOBuffer(num8);
								mbobuffer.SetFixed(this.m_version, 0U);
								mbobuffer.SetUint(this.m_numSizes, 4U);
								uint num9 = 8U + 48U * this.m_numSizes;
								num10 = 4U;
								ushort num11 = 0;
								num4 = 13;
								continue;
							}
							case 5:
								goto IL_06B8;
							case 6:
								goto IL_0338;
							case 7:
							{
								Table_EBLC.EBLC_cache.indexSubTableCache4 indexSubTableCache;
								mbobuffer.SetUshort(0, num6 + 12U + indexSubTableCache.numGlyphs * 4U);
								mbobuffer.SetUshort((ushort)num5, num6 + 12U + indexSubTableCache.numGlyphs * 4U + 2U);
								num4 = 37;
								continue;
							}
							case 8:
								num4 = 18;
								continue;
							case 9:
							{
								int num12;
								Table_EBLC.EBLC_cache.bitmapSizeTableCache bitmapSizeTableCache;
								if ((long)num12 >= (long)((ulong)bitmapSizeTableCache.numberOfIndexSubTables))
								{
									num4 = 38;
									continue;
								}
								Table_EBLC.EBLC_cache.indexSubTableArrayCache indexSubTableArrayCache2 = bitmapSizeTableCache.getIndexSubTableArrayCache(num12);
								uint num8;
								num8 += indexSubTableArrayCache2.indexSubTable.imageDataSize();
								num12++;
								num4 = 10;
								continue;
							}
							case 10:
								goto IL_04B3;
							case 11:
							{
								ushort num11;
								if ((uint)num11 >= this.m_numSizes)
								{
									num4 = 21;
									continue;
								}
								Table_EBLC.EBLC_cache.bitmapSizeTableCache bitmapSizeTableCache2 = (Table_EBLC.EBLC_cache.bitmapSizeTableCache)this.m_bitmapSizeTables[(int)num11];
								uint num13 = (uint)(8 + num11 * 48);
								uint num9;
								mbobuffer.SetUint(num9, num13);
								mbobuffer.SetUint(bitmapSizeTableCache2.indexSubTablesSize, num13 + 4U);
								mbobuffer.SetUint(bitmapSizeTableCache2.numberOfIndexSubTables, num13 + 8U);
								mbobuffer.SetUint(bitmapSizeTableCache2.colorRef, num13 + 12U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.hori.ascender, num13 + 16U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.hori.descender, num13 + 16U + 1U);
								mbobuffer.SetByte(bitmapSizeTableCache2.hori.widthMax, num13 + 16U + 2U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.hori.caretSlopeNumerator, num13 + 16U + 3U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.hori.caretSlopeDenominator, num13 + 16U + 4U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.hori.caretOffset, num13 + 16U + 5U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.hori.minOriginSB, num13 + 16U + 6U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.hori.minAdvanceSB, num13 + 16U + 7U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.hori.maxBeforeBL, num13 + 16U + 8U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.hori.minAfterBL, num13 + 16U + 9U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.hori.pad1, num13 + 16U + 10U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.hori.pad2, num13 + 16U + 11U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.vert.ascender, num13 + 16U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.vert.descender, num13 + 16U + 1U);
								mbobuffer.SetByte(bitmapSizeTableCache2.vert.widthMax, num13 + 16U + 2U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.vert.caretSlopeNumerator, num13 + 16U + 3U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.vert.caretSlopeDenominator, num13 + 16U + 4U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.vert.caretOffset, num13 + 16U + 5U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.vert.minOriginSB, num13 + 16U + 6U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.vert.minAdvanceSB, num13 + 16U + 7U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.vert.maxBeforeBL, num13 + 16U + 8U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.vert.minAfterBL, num13 + 16U + 9U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.vert.pad1, num13 + 16U + 10U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.vert.pad2, num13 + 16U + 11U);
								mbobuffer.SetUshort(bitmapSizeTableCache2.startGlyphIndex, num13 + 40U);
								mbobuffer.SetUshort(bitmapSizeTableCache2.endGlyphIndex, num13 + 42U);
								mbobuffer.SetByte(bitmapSizeTableCache2.ppemX, num13 + 44U);
								mbobuffer.SetByte(bitmapSizeTableCache2.ppemY, num13 + 45U);
								mbobuffer.SetByte(bitmapSizeTableCache2.bitDepth, num13 + 46U);
								mbobuffer.SetSbyte(bitmapSizeTableCache2.flags, num13 + 47U);
								num6 = num9 + bitmapSizeTableCache2.numberOfIndexSubTables * 8U;
								num14 = 0;
								num4 = 35;
								continue;
							}
							case 12:
							{
								mbobuffer = new MBOBuffer(num2);
								uint num8 = 4U;
								ushort num15 = 0;
								num4 = 41;
								continue;
							}
							case 13:
								goto IL_0338;
							case 14:
							{
								ushort num15;
								if ((uint)num15 >= this.m_numSizes)
								{
									num4 = 4;
									continue;
								}
								Table_EBLC.EBLC_cache.bitmapSizeTableCache bitmapSizeTableCache = (Table_EBLC.EBLC_cache.bitmapSizeTableCache)this.m_bitmapSizeTables[(int)num15];
								int num12 = 0;
								num4 = 40;
								continue;
							}
							case 15:
								goto IL_0293;
							case 16:
								mbobuffer.SetUint(num5, num6 + Table_EBLC.indexSubTable.headerLength + (uint)((indexSubTableArrayCache.lastGlyphIndex - indexSubTableArrayCache.firstGlyphIndex + 1) * 4));
								num4 = 27;
								continue;
							case 17:
								goto IL_0BED;
							case 18:
								goto IL_05A7;
							case 19:
								goto IL_0266;
							case 20:
								goto IL_00F4;
							case 21:
								goto IL_035D;
							case 22:
								goto IL_0305;
							case 23:
							{
								ushort num16;
								Table_EBLC.EBLC_cache.indexSubTableCache5 indexSubTableCache2;
								if ((uint)num16 >= indexSubTableCache2.numGlyphs)
								{
									if (true)
									{
									}
									num4 = 34;
									continue;
								}
								mbobuffer.SetUshort(indexSubTableCache2.getGlyphCode(num16), num6 + 12U + 8U + 4U + (uint)(num16 * 2));
								Table_EBLC.EBLC_cache.imageCache imageCache = indexSubTableCache2.getImageCache(indexSubTableCache2.getGlyphCode(num16));
								this.ᜀ(mbobuffer2, num10 + num5, imageCache, indexSubTableArrayCache.indexSubTable.imageFormat);
								num5 += imageCache.imageDataSize();
								num16 += 1;
								num4 = 22;
								continue;
							}
							case 24:
							{
								ushort indexFormat;
								switch (indexFormat)
								{
								case 1:
								{
									Table_EBLC.EBLC_cache.indexSubTableCache1 indexSubTableCache3 = (Table_EBLC.EBLC_cache.indexSubTableCache1)indexSubTableArrayCache.indexSubTable;
									ushort num17 = indexSubTableArrayCache.firstGlyphIndex;
									num4 = 30;
									continue;
								}
								case 2:
								{
									Table_EBLC.EBLC_cache.indexSubTableCache2 indexSubTableCache4 = (Table_EBLC.EBLC_cache.indexSubTableCache2)indexSubTableArrayCache.indexSubTable;
									mbobuffer.SetUint(indexSubTableCache4.imageSize, num6 + Table_EBLC.indexSubTable.headerLength);
									mbobuffer.SetByte(indexSubTableCache4.bigMetrics.height, num6 + 12U);
									mbobuffer.SetByte(indexSubTableCache4.bigMetrics.width, num6 + 12U + 1U);
									mbobuffer.SetSbyte(indexSubTableCache4.bigMetrics.horiBearingX, num6 + 12U + 2U);
									mbobuffer.SetSbyte(indexSubTableCache4.bigMetrics.horiBearingY, num6 + 12U + 3U);
									mbobuffer.SetByte(indexSubTableCache4.bigMetrics.horiAdvance, num6 + 12U + 4U);
									mbobuffer.SetSbyte(indexSubTableCache4.bigMetrics.vertBearingX, num6 + 12U + 5U);
									mbobuffer.SetSbyte(indexSubTableCache4.bigMetrics.vertBearingY, num6 + 12U + 6U);
									mbobuffer.SetByte(indexSubTableCache4.bigMetrics.vertAdvance, num6 + 12U + 7U);
									ushort num7 = indexSubTableArrayCache.firstGlyphIndex;
									num4 = 5;
									continue;
								}
								case 3:
								{
									Table_EBLC.EBLC_cache.indexSubTableCache3 indexSubTableCache5 = (Table_EBLC.EBLC_cache.indexSubTableCache3)indexSubTableArrayCache.indexSubTable;
									ushort num18 = indexSubTableArrayCache.firstGlyphIndex;
									num4 = 36;
									continue;
								}
								case 4:
								{
									Table_EBLC.EBLC_cache.indexSubTableCache4 indexSubTableCache = (Table_EBLC.EBLC_cache.indexSubTableCache4)indexSubTableArrayCache.indexSubTable;
									mbobuffer.SetUint(indexSubTableCache.numGlyphs, num6 + Table_EBLC.indexSubTable.headerLength);
									ushort num19 = 0;
									num4 = 33;
									continue;
								}
								case 5:
								{
									Table_EBLC.EBLC_cache.indexSubTableCache5 indexSubTableCache2 = (Table_EBLC.EBLC_cache.indexSubTableCache5)indexSubTableArrayCache.indexSubTable;
									mbobuffer.SetUint(indexSubTableCache2.imageSize, num6 + Table_EBLC.indexSubTable.headerLength);
									mbobuffer.SetByte(indexSubTableCache2.bigMetrics.height, num6 + 12U);
									mbobuffer.SetByte(indexSubTableCache2.bigMetrics.width, num6 + 12U + 1U);
									mbobuffer.SetSbyte(indexSubTableCache2.bigMetrics.horiBearingX, num6 + 12U + 2U);
									mbobuffer.SetSbyte(indexSubTableCache2.bigMetrics.horiBearingY, num6 + 12U + 3U);
									mbobuffer.SetByte(indexSubTableCache2.bigMetrics.horiAdvance, num6 + 12U + 4U);
									mbobuffer.SetSbyte(indexSubTableCache2.bigMetrics.vertBearingX, num6 + 12U + 5U);
									mbobuffer.SetSbyte(indexSubTableCache2.bigMetrics.vertBearingY, num6 + 12U + 6U);
									mbobuffer.SetByte(indexSubTableCache2.bigMetrics.vertAdvance, num6 + 12U + 7U);
									mbobuffer.SetUint(indexSubTableCache2.numGlyphs, num6 + 12U + 8U);
									ushort num16 = 0;
									num4 = 31;
									continue;
								}
								default:
									num4 = 8;
									continue;
								}
								break;
							}
							case 25:
							{
								ushort num7;
								Table_EBLC.EBLC_cache.indexSubTableCache2 indexSubTableCache4;
								Table_EBLC.EBLC_cache.imageCache imageCache2 = indexSubTableCache4.getImageCache(num7, indexSubTableArrayCache.firstGlyphIndex);
								this.ᜀ(mbobuffer2, num10 + num5, imageCache2, indexSubTableArrayCache.indexSubTable.imageFormat);
								num5 += imageCache2.imageDataSize();
								num7 += 1;
								num4 = 2;
								continue;
							}
							case 26:
								goto IL_05A7;
							case 27:
								goto IL_05A7;
							case 28:
							{
								ushort num17;
								if (num17 > indexSubTableArrayCache.lastGlyphIndex)
								{
									num4 = 16;
									continue;
								}
								ushort num20 = num17 - indexSubTableArrayCache.firstGlyphIndex;
								mbobuffer.SetUint(num5, num6 + Table_EBLC.indexSubTable.headerLength + (uint)(num20 * 4));
								Table_EBLC.EBLC_cache.indexSubTableCache1 indexSubTableCache3;
								Table_EBLC.EBLC_cache.imageCache imageCache3 = indexSubTableCache3.getImageCache(num17, indexSubTableArrayCache.firstGlyphIndex);
								this.ᜀ(mbobuffer2, num10 + num5, imageCache3, indexSubTableArrayCache.indexSubTable.imageFormat);
								num5 += imageCache3.imageDataSize();
								num17 += 1;
								num4 = 15;
								continue;
							}
							case 29:
								num4 = 25;
								continue;
							case 30:
								goto IL_0293;
							case 31:
								goto IL_0305;
							case 32:
							{
								Table_EBLC.EBLC_cache.bitmapSizeTableCache bitmapSizeTableCache2;
								if ((long)num14 >= (long)((ulong)bitmapSizeTableCache2.numberOfIndexSubTables))
								{
									num4 = 46;
									continue;
								}
								indexSubTableArrayCache = bitmapSizeTableCache2.getIndexSubTableArrayCache(num14);
								uint num9;
								mbobuffer.SetUshort(indexSubTableArrayCache.firstGlyphIndex, num9 + (uint)(num14 * 8));
								mbobuffer.SetUshort(indexSubTableArrayCache.lastGlyphIndex, num9 + 2U + (uint)(num14 * 8));
								mbobuffer.SetUint(num6 - num9, num9 + 4U + (uint)(num14 * 8));
								mbobuffer.SetUshort(indexSubTableArrayCache.indexSubTable.indexFormat, num6);
								mbobuffer.SetUshort(indexSubTableArrayCache.indexSubTable.imageFormat, num6 + 2U);
								mbobuffer.SetUint(num10, num6 + 4U);
								num5 = 0U;
								ushort indexFormat = indexSubTableArrayCache.indexSubTable.indexFormat;
								num4 = 24;
								continue;
							}
							case 33:
								goto IL_0738;
							case 34:
								goto IL_05A7;
							case 35:
								goto IL_0266;
							case 36:
								goto IL_00F4;
							case 37:
								goto IL_05A7;
							case 38:
							{
								ushort num15;
								num15 += 1;
								num4 = 45;
								continue;
							}
							case 39:
								goto IL_0738;
							case 40:
								goto IL_04B3;
							case 41:
								goto IL_0154;
							case 42:
							{
								if ((uint)num3 >= this.m_numSizes)
								{
									num4 = 12;
									continue;
								}
								Table_EBLC.EBLC_cache.bitmapSizeTableCache bitmapSizeTableCache3 = (Table_EBLC.EBLC_cache.bitmapSizeTableCache)this.m_bitmapSizeTables[(int)num3];
								num2 += 48U;
								num2 += bitmapSizeTableCache3.indexSubTablesSize;
								num3 += 1;
								num4 = 1;
								continue;
							}
							case 43:
							{
								Table_EBLC.EBLC_cache.indexSubTableCache4 indexSubTableCache;
								ushort num19;
								if ((uint)num19 >= indexSubTableCache.numGlyphs)
								{
									num4 = 7;
									continue;
								}
								mbobuffer.SetUshort(indexSubTableCache.getGlyphCode(num19), num6 + 12U + (uint)(num19 * 4));
								mbobuffer.SetUshort((ushort)num5, (uint)((ulong)(num6 + 12U) + (ulong)((long)(num19 * 4)) + 2UL));
								Table_EBLC.EBLC_cache.imageCache imageCache4 = indexSubTableCache.getImageCache(indexSubTableCache.getGlyphCode(num19));
								this.ᜀ(mbobuffer2, num10 + num5, imageCache4, indexSubTableArrayCache.indexSubTable.imageFormat);
								num5 += imageCache4.imageDataSize();
								num19 += 1;
								num4 = 39;
								continue;
							}
							case 44:
							{
								ushort num18;
								if (num18 > indexSubTableArrayCache.lastGlyphIndex)
								{
									num4 = 0;
									continue;
								}
								ushort num21 = num18 - indexSubTableArrayCache.firstGlyphIndex;
								mbobuffer.SetUshort((ushort)num5, num6 + Table_EBLC.indexSubTable.headerLength + (uint)(num21 * 2));
								Table_EBLC.EBLC_cache.indexSubTableCache3 indexSubTableCache5;
								Table_EBLC.EBLC_cache.imageCache imageCache5 = indexSubTableCache5.getImageCache(num18, indexSubTableArrayCache.firstGlyphIndex);
								this.ᜀ(mbobuffer2, num10 + num5, imageCache5, indexSubTableArrayCache.indexSubTable.imageFormat);
								num5 += imageCache5.imageDataSize();
								num18 += 1;
								num4 = 20;
								continue;
							}
							case 45:
								goto IL_0154;
							case 46:
							{
								uint num9;
								Table_EBLC.EBLC_cache.bitmapSizeTableCache bitmapSizeTableCache2;
								num9 += bitmapSizeTableCache2.indexSubTablesSize;
								ushort num11;
								num11 += 1;
								num4 = 6;
								continue;
							}
							}
							break;
							IL_00F4:
							num4 = 44;
							continue;
							IL_0154:
							num4 = 14;
							continue;
							IL_0266:
							num4 = 32;
							continue;
							IL_0293:
							num4 = 28;
							continue;
							IL_06B8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0293;
							default:
								if (false)
								{
								}
								num4 = 3;
								continue;
							}
							IL_0305:
							num4 = 23;
							continue;
							IL_0338:
							num4 = 11;
							continue;
							IL_04B3:
							num4 = 9;
							continue;
							IL_05A7:
							num10 += num5;
							num6 += indexSubTableArrayCache.indexSubTable.indexSubTableSize();
							num14++;
							num4 = 19;
							continue;
							IL_0738:
							num4 = 43;
							continue;
							IL_0BED:
							num4 = 42;
						}
					}
					IL_035D:
					((Table_EBDT.EBDT_cache)this.m_tableEBDT.GetCache()).setCache(mbobuffer2);
					return new Table_EBLC(PdfNamedAction.b("즋첍\udc8f톑", num), mbobuffer);
				}
				}
			}

			// Token: 0x06000DC1 RID: 3521 RVA: 0x000D234C File Offset: 0x000D134C
			public Table_EBLC.EBLC_cache.bitmapSizeTableCache getBitmapSizeTableCache(int nIndex)
			{
				int num = 18;
				while ((long)nIndex < (long)((ulong)this.m_numSizes))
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
						return (Table_EBLC.EBLC_cache.bitmapSizeTableCache)((Table_EBLC.EBLC_cache.bitmapSizeTableCache)this.m_bitmapSizeTables[nIndex]).Clone();
					}
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("ﺏ\udb91望\uf295ﶗ\ue299벛\uf79d펟芡쮣펥\udca7誩쎫좭邯삱햳\ud8b5\udfb7\udfb9銻", num));
			}

			// Token: 0x06000DC2 RID: 3522 RVA: 0x000D23CC File Offset: 0x000D13CC
			public bool removeBitmapSizeTableCache(uint nIndex)
			{
				int num = 7;
				bool flag;
				for (;;)
				{
					flag = true;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0046;
						case 1:
							goto IL_0096;
						case 2:
							if (this.m_numSizes != 1U)
							{
								goto IL_00B6;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0096;
							default:
								if (false)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						case 3:
							if (nIndex >= this.m_numSizes)
							{
								num2 = 0;
								continue;
							}
							num2 = 2;
							continue;
						}
						break;
					}
				}
				IL_0046:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ueb84캆\ue788\uef8a\ue88c\uf78e놐朗\ue694랖\uf698\uee9a\ue99c뾞캠얢薤햦좨얪쪬쪮龰", num));
				IL_0096:
				if (true)
				{
				}
				throw new ArgumentException(PdfNamedAction.b("톄\uef86\uec88力\ue88c꾎戀\uf292\ue694랖\ued98\uf49a붜ﶞ쒠莢쒤펦覨잪좬캮슰잲閴\ud8b6ힸ\udeba鶼ﶾ\ua8c0럂\ua8c4ꛆ마飊\ua4cc뗎듐蟒듔뗖뗘뻚", num));
				IL_00B6:
				this.m_bitmapSizeTables.RemoveAt((int)nIndex);
				this.m_numSizes -= 1U;
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x06000DC3 RID: 3523 RVA: 0x000D24B4 File Offset: 0x000D14B4
			public bool setBitmapSizeTableCache(int nIndex, Table_EBLC.EBLC_cache.bitmapSizeTableCache bstc)
			{
				int num = 9;
				bool flag;
				for (;;)
				{
					flag = true;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (bstc == null)
							{
								num2 = 2;
								continue;
							}
							num2 = 3;
							continue;
						case 1:
							goto IL_009A;
						case 2:
							goto IL_0040;
						case 3:
							if ((long)nIndex < (long)((ulong)this.m_numSizes))
							{
								goto IL_00B2;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_009A;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				IL_0040:
				throw new ArgumentNullException(PdfNamedAction.b("욆ﮈ\uec8a\uf88c\ue28e\uf490ﶒ\ue194랖滛漢\uf39c뾞쾠첢톤螦쮨캪趬솮쒰\udfb2\ud9b4", num));
				IL_009A:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue986삈\ue58a\ue98c\uea8e\ue990뎒ﲔ\ue496릘\uf49a\ue89c\ueb9e膠첢쎤螦\udba8쪪쎬좮풰鶲", num));
				IL_00B2:
				this.m_bitmapSizeTables[nIndex] = bstc.Clone();
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x06000DC4 RID: 3524 RVA: 0x000D2590 File Offset: 0x000D1590
			private void ᜀ(MBOBuffer A_0, uint A_1, Table_EBLC.EBLC_cache.imageCache A_2, ushort A_3)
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
					switch (0)
					{
					default:
					{
						for (;;)
						{
							int num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00B1;
								case 1:
									goto IL_00B1;
								case 2:
									goto IL_0369;
								case 3:
									goto IL_00DF;
								case 4:
									switch (A_3)
									{
									case 1:
										goto IL_02E1;
									case 2:
									{
										Table_EBLC.EBLC_cache.imageCache2 imageCache = (Table_EBLC.EBLC_cache.imageCache2)A_2;
										A_0.SetByte(imageCache.smallMetrics.height, A_1);
										A_0.SetByte(imageCache.smallMetrics.width, A_1 + 1U);
										A_0.SetSbyte(imageCache.smallMetrics.BearingX, A_1 + 2U);
										A_0.SetSbyte(imageCache.smallMetrics.BearingY, A_1 + 3U);
										A_0.SetByte(imageCache.smallMetrics.Advance, A_1 + 4U);
										Buffer.BlockCopy(imageCache.imageData, 0, A_0.GetBuffer(), (int)(A_1 + 5U), imageCache.imageData.Length);
										num = 6;
										continue;
									}
									case 3:
									case 4:
										return;
									case 5:
										goto IL_0542;
									case 6:
										goto IL_0569;
									case 7:
										goto IL_0392;
									case 8:
									{
										Table_EBLC.EBLC_cache.imageCache8 imageCache2 = (Table_EBLC.EBLC_cache.imageCache8)A_2;
										A_0.SetByte(imageCache2.smallMetrics.height, A_1);
										A_0.SetByte(imageCache2.smallMetrics.width, A_1 + 1U);
										A_0.SetSbyte(imageCache2.smallMetrics.BearingX, A_1 + 2U);
										A_0.SetSbyte(imageCache2.smallMetrics.BearingY, A_1 + 3U);
										A_0.SetByte(imageCache2.smallMetrics.Advance, A_1 + 4U);
										A_0.SetByte(0, A_1 + 5U);
										A_0.SetUshort(imageCache2.numComponents, A_1 + 5U + 1U);
										ushort num2 = 0;
										num = 1;
										continue;
									}
									case 9:
									{
										Table_EBLC.EBLC_cache.imageCache9 imageCache3 = (Table_EBLC.EBLC_cache.imageCache9)A_2;
										A_0.SetByte(imageCache3.bigMetrics.height, A_1);
										A_0.SetByte(imageCache3.bigMetrics.width, A_1 + 1U);
										A_0.SetSbyte(imageCache3.bigMetrics.horiBearingX, A_1 + 2U);
										A_0.SetSbyte(imageCache3.bigMetrics.horiBearingY, A_1 + 3U);
										A_0.SetByte(imageCache3.bigMetrics.horiAdvance, A_1 + 4U);
										A_0.SetSbyte(imageCache3.bigMetrics.vertBearingX, A_1 + 5U);
										A_0.SetSbyte(imageCache3.bigMetrics.vertBearingY, A_1 + 6U);
										A_0.SetByte(imageCache3.bigMetrics.vertAdvance, A_1 + 7U);
										A_0.SetUshort(imageCache3.numComponents, A_1 + 8U);
										ushort num3 = 0;
										num = 2;
										continue;
									}
									default:
										num = 9;
										continue;
									}
									break;
								case 5:
									goto IL_0369;
								case 6:
									goto IL_0215;
								case 7:
									return;
								case 8:
								{
									Table_EBLC.EBLC_cache.imageCache9 imageCache3;
									ushort num3;
									if (num3 >= imageCache3.numComponents)
									{
										num = 7;
										continue;
									}
									Table_EBDT.ebdtComponent component = imageCache3.getComponent(num3);
									A_0.SetUshort(component.glyphCode, A_1 + 8U + 2U + (uint)(4 * num3));
									A_0.SetSbyte(component.xOffset, (uint)((ulong)(A_1 + 8U + 2U) + (ulong)((long)(4 * num3)) + 2UL));
									A_0.SetSbyte(component.yOffset, (uint)((ulong)(A_1 + 8U + 2U) + (ulong)((long)(4 * num3)) + 3UL));
									num3 += 1;
									num = 5;
									continue;
								}
								case 9:
									return;
								case 10:
								{
									Table_EBLC.EBLC_cache.imageCache8 imageCache2;
									ushort num2;
									if (num2 >= imageCache2.numComponents)
									{
										if (true)
										{
										}
										num = 3;
										continue;
									}
									Table_EBDT.ebdtComponent component2 = imageCache2.getComponent(num2);
									A_0.SetUshort(component2.glyphCode, A_1 + 5U + 3U + (uint)(4 * num2));
									A_0.SetSbyte(component2.xOffset, (uint)((ulong)(A_1 + 5U + 3U) + (ulong)((long)(4 * num2)) + 2UL));
									A_0.SetSbyte(component2.yOffset, (uint)((ulong)(A_1 + 5U + 3U) + (ulong)((long)(4 * num2)) + 3UL));
									num2 += 1;
									num = 0;
									continue;
								}
								}
								break;
								IL_00B1:
								num = 10;
								continue;
								IL_0369:
								num = 8;
							}
						}
						return;
						IL_00DF:
						break;
						IL_0215:
						return;
						IL_02E1:
						Table_EBLC.EBLC_cache.imageCache1 imageCache4 = (Table_EBLC.EBLC_cache.imageCache1)A_2;
						A_0.SetByte(imageCache4.smallMetrics.height, A_1);
						A_0.SetByte(imageCache4.smallMetrics.width, A_1 + 1U);
						A_0.SetSbyte(imageCache4.smallMetrics.BearingX, A_1 + 2U);
						A_0.SetSbyte(imageCache4.smallMetrics.BearingY, A_1 + 3U);
						A_0.SetByte(imageCache4.smallMetrics.Advance, A_1 + 4U);
						Buffer.BlockCopy(imageCache4.imageData, 0, A_0.GetBuffer(), (int)(A_1 + 5U), imageCache4.imageData.Length);
						return;
						IL_0392:
						Table_EBLC.EBLC_cache.imageCache7 imageCache5 = (Table_EBLC.EBLC_cache.imageCache7)A_2;
						A_0.SetByte(imageCache5.bigMetrics.height, A_1);
						A_0.SetByte(imageCache5.bigMetrics.width, A_1 + 1U);
						A_0.SetSbyte(imageCache5.bigMetrics.horiBearingX, A_1 + 2U);
						A_0.SetSbyte(imageCache5.bigMetrics.horiBearingY, A_1 + 3U);
						A_0.SetByte(imageCache5.bigMetrics.horiAdvance, A_1 + 4U);
						A_0.SetSbyte(imageCache5.bigMetrics.vertBearingX, A_1 + 5U);
						A_0.SetSbyte(imageCache5.bigMetrics.vertBearingY, A_1 + 6U);
						A_0.SetByte(imageCache5.bigMetrics.vertAdvance, A_1 + 7U);
						Buffer.BlockCopy(imageCache5.imageData, 0, A_0.GetBuffer(), (int)(A_1 + 8U), imageCache5.imageData.Length);
						return;
						IL_0542:
						Table_EBLC.EBLC_cache.imageCache5 imageCache6 = (Table_EBLC.EBLC_cache.imageCache5)A_2;
						Buffer.BlockCopy(imageCache6.imageData, 0, A_0.GetBuffer(), (int)A_1, imageCache6.imageData.Length);
						return;
						IL_0569:
						Table_EBLC.EBLC_cache.imageCache6 imageCache7 = (Table_EBLC.EBLC_cache.imageCache6)A_2;
						A_0.SetByte(imageCache7.bigMetrics.height, A_1);
						A_0.SetByte(imageCache7.bigMetrics.width, A_1 + 1U);
						A_0.SetSbyte(imageCache7.bigMetrics.horiBearingX, A_1 + 2U);
						A_0.SetSbyte(imageCache7.bigMetrics.horiBearingY, A_1 + 3U);
						A_0.SetByte(imageCache7.bigMetrics.horiAdvance, A_1 + 4U);
						A_0.SetSbyte(imageCache7.bigMetrics.vertBearingX, A_1 + 5U);
						A_0.SetSbyte(imageCache7.bigMetrics.vertBearingY, A_1 + 6U);
						A_0.SetByte(imageCache7.bigMetrics.vertAdvance, A_1 + 7U);
						Buffer.BlockCopy(imageCache7.imageData, 0, A_0.GetBuffer(), (int)(A_1 + 8U), imageCache7.imageData.Length);
						return;
					}
					}
					break;
				}
			}

			// Token: 0x04000E35 RID: 3637
			protected ArrayList m_bitmapSizeTables;

			// Token: 0x04000E36 RID: 3638
			protected uint m_numSizes;

			// Token: 0x04000E37 RID: 3639
			protected Table_EBDT m_tableEBDT;

			// Token: 0x04000E38 RID: 3640
			protected OTFixed m_version;

			// Token: 0x020001F5 RID: 501
			public class bitmapSizeTableCache : ICloneable
			{
				// Token: 0x06000DC5 RID: 3525 RVA: 0x000D2BD4 File Offset: 0x000D1BD4
				public bitmapSizeTableCache()
				{
				}

				// Token: 0x06000DC6 RID: 3526 RVA: 0x000D2BE8 File Offset: 0x000D1BE8
				public bitmapSizeTableCache(Table_EBLC OwnerTable, Table_EBLC.bitmapSizeTable bst)
				{
					this.m_numberOfIndexSubTables = bst.numberOfIndexSubTables;
					this.m_indexSubTableArray = new ArrayList((int)this.m_numberOfIndexSubTables);
					Table_EBLC.indexSubTableArray[] indexSubTableArray = OwnerTable.GetIndexSubTableArray(bst);
					int num = 0;
					while ((long)num < (long)((ulong)this.m_numberOfIndexSubTables))
					{
						Table_EBLC.EBLC_cache.indexSubTableCache indexSubTableCache = this.ᜀ(OwnerTable, bst, indexSubTableArray[num]);
						Table_EBLC.EBLC_cache.indexSubTableArrayCache indexSubTableArrayCache = new Table_EBLC.EBLC_cache.indexSubTableArrayCache(indexSubTableArray[num].firstGlyphIndex, indexSubTableArray[num].lastGlyphIndex, indexSubTableCache);
						this.m_indexSubTableArray.Add(indexSubTableArrayCache);
						OwnerTable.GetIndexSubTable(bst, indexSubTableArray[num]);
						Table_EBLC.indexSubTableArray indexSubTableArray2 = indexSubTableArray[num];
						indexSubTableArray2.additionalOffsetToIndexSubtable += bst.indexSubTableArrayOffset;
						num++;
					}
					this.m_colorRef = bst.colorRef;
					this.hori = bst.hori;
					this.vert = bst.vert;
					this.m_startGlyphIndex = bst.startGlyphIndex;
					this.m_endGlyphIndex = bst.endGlyphIndex;
					this.ppemX = bst.ppemX;
					this.ppemY = bst.ppemY;
					this.bitDepth = bst.bitDepth;
					this.flags = bst.flags;
				}

				// Token: 0x06000DC7 RID: 3527 RVA: 0x000D2CF8 File Offset: 0x000D1CF8
				public bool addIndexSubTableArrayCache(int nIndex, Table_EBLC.EBLC_cache.indexSubTableArrayCache istac)
				{
					int num = 16;
					bool flag;
					for (;;)
					{
						IL_003D:
						if (true)
						{
						}
						flag = true;
						for (;;)
						{
							IL_0047:
							int num2 = 1;
							for (;;)
							{
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0047;
								default:
									if (false)
									{
									}
									switch (num2)
									{
									case 0:
										if ((long)nIndex > (long)((ulong)this.numberOfIndexSubTables))
										{
											num2 = 2;
											continue;
										}
										goto IL_00B2;
									case 1:
										if (istac == null)
										{
											num2 = 3;
											continue;
										}
										num2 = 0;
										continue;
									case 2:
										goto IL_009A;
									case 3:
										goto IL_0064;
									}
									goto IL_003D;
								}
							}
						}
					}
					IL_0064:
					throw new ArgumentNullException(PdfNamedAction.b("쾍\ue28f\uf591\ue193ﮕﶗ\uf499\ue89b뺝쎟쎡쪣蚥욧얩\ud8ab躭튯ힱ钳\ud8b5춷횹킻", num));
					IL_009A:
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue08d\ud98fﲑ\uf093\uf395\ue097몙\uf59b\ued9d肟춡톣튥袧얩쪫躭슯펱\udab3통\uddb7钹", num));
					IL_00B2:
					this.m_indexSubTableArray.Insert(nIndex, istac.Clone());
					this.m_numberOfIndexSubTables += 1U;
					this.ᜀ();
					return flag;
				}

				// Token: 0x06000DC8 RID: 3528 RVA: 0x000D2DE0 File Offset: 0x000D1DE0
				private void ᜀ()
				{
					int num;
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0071:
						if (true)
						{
						}
						num++;
						num2 = 3;
						break;
					default:
						if (false)
						{
						}
						goto IL_004C;
					}
					ushort num3;
					ushort num4;
					for (;;)
					{
						IL_001E:
						switch (num2)
						{
						case 0:
							num3 = ((Table_EBLC.indexSubTableArray)this.m_indexSubTableArray[0]).lastGlyphIndex;
							num2 = 8;
							continue;
						case 1:
							if ((long)num >= (long)((ulong)this.numberOfIndexSubTables))
							{
								num2 = 5;
								continue;
							}
							num2 = 4;
							continue;
						case 2:
							if (((Table_EBLC.indexSubTableArray)this.m_indexSubTableArray[0]).lastGlyphIndex > num3)
							{
								num2 = 0;
								continue;
							}
							goto IL_0071;
						case 3:
							goto IL_00E9;
						case 4:
							if (((Table_EBLC.indexSubTableArray)this.m_indexSubTableArray[0]).firstGlyphIndex < num4)
							{
								num2 = 7;
								continue;
							}
							goto IL_0087;
						case 5:
							goto IL_0114;
						case 6:
							goto IL_00E9;
						case 7:
							num4 = ((Table_EBLC.indexSubTableArray)this.m_indexSubTableArray[0]).firstGlyphIndex;
							num2 = 9;
							continue;
						case 8:
							goto IL_015F;
						case 9:
							goto IL_0087;
						}
						goto IL_004C;
						IL_0087:
						num2 = 2;
						continue;
						IL_00E9:
						num2 = 1;
					}
					IL_0114:
					this.m_startGlyphIndex = num4;
					this.m_endGlyphIndex = num3;
					return;
					IL_015F:
					goto IL_0071;
					IL_004C:
					num4 = ((Table_EBLC.indexSubTableArray)this.m_indexSubTableArray[0]).firstGlyphIndex;
					num3 = 0;
					num = 0;
					num2 = 6;
					goto IL_001E;
				}

				// Token: 0x06000DC9 RID: 3529 RVA: 0x000D2F60 File Offset: 0x000D1F60
				public object Clone()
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
					Table_EBLC.EBLC_cache.bitmapSizeTableCache bitmapSizeTableCache = new Table_EBLC.EBLC_cache.bitmapSizeTableCache();
					bitmapSizeTableCache.m_numberOfIndexSubTables = this.m_numberOfIndexSubTables;
					bitmapSizeTableCache.m_indexSubTableArray = (ArrayList)this.m_indexSubTableArray.Clone();
					bitmapSizeTableCache.hori = this.hori;
					bitmapSizeTableCache.vert = this.vert;
					bitmapSizeTableCache.colorRef = this.colorRef;
					bitmapSizeTableCache.m_startGlyphIndex = this.m_startGlyphIndex;
					bitmapSizeTableCache.m_endGlyphIndex = this.m_endGlyphIndex;
					bitmapSizeTableCache.ppemX = this.ppemX;
					bitmapSizeTableCache.ppemY = this.ppemY;
					bitmapSizeTableCache.bitDepth = this.bitDepth;
					bitmapSizeTableCache.flags = this.flags;
					return null;
				}

				// Token: 0x06000DCA RID: 3530 RVA: 0x000D3030 File Offset: 0x000D2030
				private Table_EBLC.EBLC_cache.imageCache ᜀ(Table_EBDT A_0, Table_EBLC.indexSubTable A_1, uint A_2, uint A_3)
				{
					switch (0)
					{
					default:
					{
						Table_EBDT.smallGlyphMetrics smallMetrics;
						ushort numComponents;
						ArrayList arrayList;
						Table_EBDT.bigGlyphMetrics bigMetrics;
						ushort numComponents2;
						ArrayList arrayList2;
						for (;;)
						{
							Table_EBLC.EBLC_cache.imageCache imageCache = null;
							ushort imageFormat = A_1.header.imageFormat;
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0094;
									default:
										if (false)
										{
										}
										goto IL_012D;
									}
									break;
								case 1:
									goto IL_014E;
								case 2:
									switch (imageFormat)
									{
									case 1:
										goto IL_0111;
									case 2:
										goto IL_00CD;
									case 3:
									case 4:
										return imageCache;
									case 5:
										goto IL_01DE;
									case 6:
										goto IL_01FF;
									case 7:
										goto IL_015F;
									case 8:
									{
										if (true)
										{
										}
										smallMetrics = A_0.GetSmallMetrics(A_1, A_2, A_3);
										numComponents = A_0.GetNumComponents(A_1, A_2, A_3);
										arrayList = new ArrayList((int)numComponents);
										uint num2 = 0U;
										num = 0;
										continue;
									}
									case 9:
									{
										bigMetrics = A_0.GetBigMetrics(A_1, A_2, A_3);
										numComponents2 = A_0.GetNumComponents(A_1, A_2, A_3);
										arrayList2 = new ArrayList((int)numComponents2);
										uint num3 = 0U;
										num = 6;
										continue;
									}
									default:
										num = 9;
										continue;
									}
									break;
								case 3:
								{
									uint num3;
									if (num3 >= (uint)numComponents2)
									{
										num = 4;
										continue;
									}
									arrayList2.Add(A_0.GetComponent(A_1, A_2, A_3, num3));
									num3 += 1U;
									num = 10;
									continue;
								}
								case 4:
									goto IL_01AA;
								case 5:
									goto IL_012D;
								case 6:
									goto IL_017F;
								case 7:
									return imageCache;
								case 8:
								{
									uint num2;
									if (num2 >= (uint)numComponents)
									{
										num = 1;
										continue;
									}
									arrayList.Add(A_0.GetComponent(A_1, A_2, A_3, num2));
									num2 += 1U;
									num = 5;
									continue;
								}
								case 9:
									goto IL_0094;
								case 10:
									goto IL_017F;
								}
								break;
								IL_0094:
								num = 7;
								continue;
								IL_012D:
								num = 8;
								continue;
								IL_017F:
								num = 3;
							}
						}
						IL_00CD:
						Table_EBDT.smallGlyphMetrics smallMetrics2 = A_0.GetSmallMetrics(A_1, A_2, A_3);
						return new Table_EBLC.EBLC_cache.imageCache2(smallMetrics2, A_0.GetImageData(A_1, A_2, A_3));
						IL_0111:
						Table_EBDT.smallGlyphMetrics smallMetrics3 = A_0.GetSmallMetrics(A_1, A_2, A_3);
						return new Table_EBLC.EBLC_cache.imageCache1(smallMetrics3, A_0.GetImageData(A_1, A_2, A_3));
						IL_014E:
						return new Table_EBLC.EBLC_cache.imageCache8(smallMetrics, numComponents, arrayList);
						IL_015F:
						Table_EBDT.bigGlyphMetrics bigMetrics2 = A_0.GetBigMetrics(A_1, A_2, A_3);
						return new Table_EBLC.EBLC_cache.imageCache7(bigMetrics2, A_0.GetImageData(A_1, A_2, A_3));
						IL_01AA:
						return new Table_EBLC.EBLC_cache.imageCache9(bigMetrics, numComponents2, arrayList2);
						IL_01DE:
						return new Table_EBLC.EBLC_cache.imageCache5(A_0.GetImageData(A_1, A_2, A_3));
						IL_01FF:
						Table_EBDT.bigGlyphMetrics bigMetrics3 = A_0.GetBigMetrics(A_1, A_2, A_3);
						return new Table_EBLC.EBLC_cache.imageCache6(bigMetrics3, A_0.GetImageData(A_1, A_2, A_3));
					}
					}
				}

				// Token: 0x06000DCB RID: 3531 RVA: 0x000D32B4 File Offset: 0x000D22B4
				private Table_EBLC.EBLC_cache.indexSubTableCache ᜀ(Table_EBLC A_0, Table_EBLC.bitmapSizeTable A_1, Table_EBLC.indexSubTableArray A_2)
				{
					switch (0)
					{
					default:
					{
						Table_EBLC.indexSubTable indexSubTable;
						ArrayList arrayList;
						ArrayList arrayList2;
						ArrayList arrayList3;
						ArrayList arrayList4;
						ArrayList arrayList5;
						ArrayList arrayList6;
						ArrayList arrayList7;
						uint imageSize;
						Table_EBDT.bigGlyphMetrics bigMetrics;
						for (;;)
						{
							indexSubTable = A_0.GetIndexSubTable(A_1, A_2);
							Table_EBDT tableEDBT = A_0.getTableEDBT();
							ushort indexFormat = indexSubTable.header.indexFormat;
							int num = 17;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_021C;
								case 1:
									goto IL_0243;
								case 2:
									goto IL_0366;
								case 3:
									goto IL_01ED;
								case 4:
									goto IL_011C;
								case 5:
									goto IL_0305;
								case 6:
								{
									uint num2;
									if (num2 > (uint)A_2.lastGlyphIndex)
									{
										num = 2;
										continue;
									}
									arrayList.Add(this.ᜀ(tableEDBT, indexSubTable, num2, (uint)A_2.firstGlyphIndex));
									num2 += 1U;
									num = 15;
									continue;
								}
								case 7:
									goto IL_0305;
								case 8:
									goto IL_01ED;
								case 9:
									goto IL_0327;
								case 10:
									if (true)
									{
									}
									num = 11;
									continue;
								case 11:
									goto IL_033D;
								case 12:
								{
									uint num3;
									if (num3 > (uint)A_2.lastGlyphIndex)
									{
										num = 14;
										continue;
									}
									arrayList2.Add(this.ᜀ(tableEDBT, indexSubTable, num3, (uint)A_2.firstGlyphIndex));
									num3 += 1U;
									num = 20;
									continue;
								}
								case 13:
								{
									uint num4;
									if (num4 >= ((Table_EBLC.indexSubTable5)indexSubTable).numGlyphs)
									{
										num = 1;
										continue;
									}
									ushort glyphCode = ((Table_EBLC.indexSubTable5)indexSubTable).GetGlyphCode(num4);
									arrayList3.Add(glyphCode);
									arrayList4.Add(this.ᜀ(tableEDBT, indexSubTable, (uint)glyphCode, (uint)A_2.firstGlyphIndex));
									num4 += 1U;
									num = 22;
									continue;
								}
								case 14:
									goto IL_0167;
								case 15:
									goto IL_0342;
								case 16:
									goto IL_0217;
								case 17:
									switch (indexFormat)
									{
									case 1:
									{
										arrayList = new ArrayList();
										uint num2 = (uint)A_2.firstGlyphIndex;
										num = 18;
										continue;
									}
									case 2:
									{
										arrayList5 = new ArrayList();
										uint num5 = (uint)A_2.firstGlyphIndex;
										goto IL_0286;
									}
									case 3:
									{
										arrayList2 = new ArrayList();
										uint num3 = (uint)A_2.firstGlyphIndex;
										num = 4;
										continue;
									}
									case 4:
									{
										arrayList6 = new ArrayList();
										arrayList7 = new ArrayList();
										uint num6 = 0U;
										num = 3;
										continue;
									}
									case 5:
									{
										arrayList4 = new ArrayList();
										imageSize = ((Table_EBLC.indexSubTable5)indexSubTable).imageSize;
										bigMetrics = ((Table_EBLC.indexSubTable5)indexSubTable).bigMetrics;
										arrayList3 = new ArrayList();
										uint num4 = 0U;
										num = 0;
										continue;
									}
									default:
										num = 10;
										continue;
									}
									break;
								case 18:
									goto IL_0342;
								case 19:
								{
									uint num5;
									if (num5 > (uint)A_2.lastGlyphIndex)
									{
										num = 9;
										continue;
									}
									arrayList5.Add(this.ᜀ(tableEDBT, indexSubTable, num5, (uint)A_2.firstGlyphIndex));
									num5 += 1U;
									num = 5;
									continue;
								}
								case 20:
									goto IL_011C;
								case 21:
								{
									uint num6;
									if (num6 >= ((Table_EBLC.indexSubTable4)indexSubTable).numGlyphs)
									{
										num = 16;
										continue;
									}
									ushort glyphCode2 = ((Table_EBLC.indexSubTable4)indexSubTable).GetCodeOffsetPair(num6).glyphCode;
									arrayList7.Add(glyphCode2);
									arrayList6.Add(this.ᜀ(tableEDBT, indexSubTable, (uint)glyphCode2, (uint)A_2.firstGlyphIndex));
									num6 += 1U;
									num = 8;
									continue;
								}
								case 22:
									goto IL_021C;
								}
								break;
								IL_011C:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									IL_0286:
									num = 7;
									continue;
								default:
									if (false)
									{
									}
									num = 12;
									continue;
								}
								IL_01ED:
								num = 21;
								continue;
								IL_021C:
								num = 13;
								continue;
								IL_0305:
								num = 19;
								continue;
								IL_0342:
								num = 6;
							}
						}
						IL_0167:
						return new Table_EBLC.EBLC_cache.indexSubTableCache3(indexSubTable.header.indexFormat, indexSubTable.header.imageFormat, arrayList2);
						IL_0217:
						return new Table_EBLC.EBLC_cache.indexSubTableCache4(indexSubTable.header.indexFormat, indexSubTable.header.imageFormat, arrayList6, arrayList7);
						IL_0243:
						return new Table_EBLC.EBLC_cache.indexSubTableCache5(indexSubTable.header.indexFormat, indexSubTable.header.imageFormat, arrayList4, imageSize, bigMetrics, arrayList3);
						IL_0327:
						uint imageSize2 = ((Table_EBLC.indexSubTable2)indexSubTable).imageSize;
						return new Table_EBLC.EBLC_cache.indexSubTableCache2(indexSubTable.header.indexFormat, indexSubTable.header.imageFormat, arrayList5, imageSize2, ((Table_EBLC.indexSubTable2)indexSubTable).bigMetrics);
						IL_033D:
						return null;
						IL_0366:
						return new Table_EBLC.EBLC_cache.indexSubTableCache1(indexSubTable.header.indexFormat, indexSubTable.header.imageFormat, arrayList);
					}
					}
				}

				// Token: 0x06000DCC RID: 3532 RVA: 0x000D3734 File Offset: 0x000D2734
				public Table_EBLC.EBLC_cache.indexSubTableArrayCache getIndexSubTableArrayCache(int nIndex)
				{
					int num = 18;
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
						if ((long)nIndex < (long)((ulong)this.numberOfIndexSubTables))
						{
							return (Table_EBLC.EBLC_cache.indexSubTableArrayCache)((Table_EBLC.EBLC_cache.indexSubTableArrayCache)this.m_indexSubTableArray[nIndex]).Clone();
						}
						break;
					}
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("ﺏ\udb91望\uf295ﶗ\ue299벛\uf79d펟芡쮣펥\udca7誩쎫좭邯삱햳\ud8b5\udfb7\udfb9銻", num));
				}

				// Token: 0x06000DCD RID: 3533 RVA: 0x000D37B4 File Offset: 0x000D27B4
				public bool removeIndexSubTableArrayCache(int nIndex)
				{
					int num = 17;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						if (true)
						{
						}
						if (false)
						{
						}
						bool flag = true;
						if ((long)nIndex < (long)((ulong)this.numberOfIndexSubTables))
						{
							this.m_indexSubTableArray.RemoveAt(nIndex);
							this.m_numberOfIndexSubTables -= 1U;
							this.ᜀ();
							return flag;
						}
						break;
					}
					}
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue18e\ud890ﶒ\uf194\uf296\ue198뮚\uf49c\uec9e膠첢키펦覨쒪쮬辮쎰튲\udbb4킶\udcb8閺", num));
				}

				// Token: 0x06000DCE RID: 3534 RVA: 0x000D3840 File Offset: 0x000D2840
				public bool setIndexSubTableArrayCache(int nIndex, Table_EBLC.EBLC_cache.indexSubTableArrayCache istac)
				{
					int num = 8;
					bool flag;
					for (;;)
					{
						flag = true;
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0040;
								default:
									if (true)
									{
									}
									if (false)
									{
									}
									if ((long)nIndex >= (long)((ulong)this.numberOfIndexSubTables))
									{
										num2 = 3;
										continue;
									}
									goto IL_00B2;
								}
								break;
							case 1:
								goto IL_0040;
							case 2:
								if (istac == null)
								{
									num2 = 1;
									continue;
								}
								num2 = 0;
								continue;
							case 3:
								goto IL_009A;
							}
							break;
						}
					}
					IL_0040:
					throw new ArgumentNullException(PdfNamedAction.b("입慎\ued89曆\ue38d\uf58fﲑ\ue093뚕ﮗﮙ\uf29b뺝캟춡킣蚥쪧쾩貫삭얯\udeb1\ud8b3", num));
					IL_009A:
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue885솇\ue489\ue88b\ueb8d\ue88f늑ﶓ\ue595뢗\uf599\ue99b\uea9d肟춡슣蚥\udaa7쮩슫즭햯鲱", num));
					IL_00B2:
					this.m_indexSubTableArray[nIndex] = istac.Clone();
					this.ᜀ();
					return flag;
				}

				// Token: 0x17000461 RID: 1121
				// (get) Token: 0x06000DCF RID: 3535 RVA: 0x000D3918 File Offset: 0x000D2918
				// (set) Token: 0x06000DD0 RID: 3536 RVA: 0x000D395C File Offset: 0x000D295C
				public byte bitDepth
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
						return this.m_bitDepth;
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
						this.m_bitDepth = value;
					}
				}

				// Token: 0x17000462 RID: 1122
				// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x000D39A0 File Offset: 0x000D29A0
				// (set) Token: 0x06000DD2 RID: 3538 RVA: 0x000D39E4 File Offset: 0x000D29E4
				public uint colorRef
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
						return this.m_colorRef;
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
						this.m_colorRef = value;
					}
				}

				// Token: 0x17000463 RID: 1123
				// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x000D3A28 File Offset: 0x000D2A28
				public ushort endGlyphIndex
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
						return this.m_endGlyphIndex;
					}
				}

				// Token: 0x17000464 RID: 1124
				// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x000D3A6C File Offset: 0x000D2A6C
				// (set) Token: 0x06000DD5 RID: 3541 RVA: 0x000D3AB0 File Offset: 0x000D2AB0
				public sbyte flags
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
						return this.m_flags;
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
						this.m_flags = value;
					}
				}

				// Token: 0x17000465 RID: 1125
				// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x000D3AF4 File Offset: 0x000D2AF4
				// (set) Token: 0x06000DD7 RID: 3543 RVA: 0x000D3B40 File Offset: 0x000D2B40
				public Table_EBLC.sbitLineMetrics hori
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
						return (Table_EBLC.sbitLineMetrics)this.m_hori.Clone();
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
						this.m_hori = (Table_EBLC.sbitLineMetrics)value.Clone();
					}
				}

				// Token: 0x17000466 RID: 1126
				// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x000D3B8C File Offset: 0x000D2B8C
				public uint indexSubTablesSize
				{
					get
					{
						uint num;
						for (;;)
						{
							IL_003E:
							if (true)
							{
							}
							num = 0U;
							int num2 = 0;
							int num3 = 0;
							for (;;)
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
									switch (num3)
									{
									case 0:
										goto IL_0054;
									case 1:
										if ((long)num2 >= (long)((ulong)this.numberOfIndexSubTables))
										{
											num3 = 2;
											continue;
										}
										num += 8U;
										num += ((Table_EBLC.EBLC_cache.indexSubTableArrayCache)this.m_indexSubTableArray[num2]).indexSubTable.indexSubTableSize();
										num2++;
										goto IL_0097;
									case 2:
										return num;
									case 3:
										goto IL_0054;
									}
									goto IL_003E;
									IL_0054:
									num3 = 1;
									continue;
								}
								IL_0097:
								num3 = 3;
							}
						}
						return num;
					}
				}

				// Token: 0x17000467 RID: 1127
				// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x000D3C40 File Offset: 0x000D2C40
				public uint numberOfIndexSubTables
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
						return this.m_numberOfIndexSubTables;
					}
				}

				// Token: 0x17000468 RID: 1128
				// (get) Token: 0x06000DDA RID: 3546 RVA: 0x000D3C84 File Offset: 0x000D2C84
				// (set) Token: 0x06000DDB RID: 3547 RVA: 0x000D3CC8 File Offset: 0x000D2CC8
				public byte ppemX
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
						return this.m_ppemX;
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
						this.m_ppemX = value;
					}
				}

				// Token: 0x17000469 RID: 1129
				// (get) Token: 0x06000DDC RID: 3548 RVA: 0x000D3D0C File Offset: 0x000D2D0C
				// (set) Token: 0x06000DDD RID: 3549 RVA: 0x000D3D50 File Offset: 0x000D2D50
				public byte ppemY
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
						return this.m_ppemY;
					}
					set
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
						this.m_ppemY = value;
					}
				}

				// Token: 0x1700046A RID: 1130
				// (get) Token: 0x06000DDE RID: 3550 RVA: 0x000D3D94 File Offset: 0x000D2D94
				public ushort startGlyphIndex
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
						return this.m_startGlyphIndex;
					}
				}

				// Token: 0x1700046B RID: 1131
				// (get) Token: 0x06000DDF RID: 3551 RVA: 0x000D3DD8 File Offset: 0x000D2DD8
				// (set) Token: 0x06000DE0 RID: 3552 RVA: 0x000D3E24 File Offset: 0x000D2E24
				public Table_EBLC.sbitLineMetrics vert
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
						return (Table_EBLC.sbitLineMetrics)this.m_vert.Clone();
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
						this.m_vert = (Table_EBLC.sbitLineMetrics)value.Clone();
					}
				}

				// Token: 0x04000E39 RID: 3641
				protected byte m_bitDepth;

				// Token: 0x04000E3A RID: 3642
				protected uint m_colorRef;

				// Token: 0x04000E3B RID: 3643
				protected ushort m_endGlyphIndex;

				// Token: 0x04000E3C RID: 3644
				protected sbyte m_flags;

				// Token: 0x04000E3D RID: 3645
				protected Table_EBLC.sbitLineMetrics m_hori;

				// Token: 0x04000E3E RID: 3646
				protected ArrayList m_indexSubTableArray;

				// Token: 0x04000E3F RID: 3647
				protected uint m_numberOfIndexSubTables;

				// Token: 0x04000E40 RID: 3648
				protected byte m_ppemX;

				// Token: 0x04000E41 RID: 3649
				private byte \u2609\u00A1\u009B\u008F;

				// Token: 0x04000E42 RID: 3650
				private string \u25D8\u0082\u0096\u008C;

				// Token: 0x04000E43 RID: 3651
				protected byte m_ppemY;

				// Token: 0x04000E44 RID: 3652
				private int[] \u2593\u00AE\u00A2\u0091;

				// Token: 0x04000E45 RID: 3653
				protected ushort m_startGlyphIndex;

				// Token: 0x04000E46 RID: 3654
				private byte \u25D8\u00A5\u0092\u0080;

				// Token: 0x04000E47 RID: 3655
				private string[] \u25D9\u0089\u0090\u008B;

				// Token: 0x04000E48 RID: 3656
				private float \u25D8\u0082\u0087\u008F;

				// Token: 0x04000E49 RID: 3657
				protected Table_EBLC.sbitLineMetrics m_vert;
			}

			// Token: 0x020001F6 RID: 502
			public abstract class imageCache : ICloneable
			{
				// Token: 0x06000DE2 RID: 3554
				public abstract object Clone();

				// Token: 0x06000DE3 RID: 3555
				public abstract uint imageDataSize();
			}

			// Token: 0x020001F7 RID: 503
			public class imageCache1 : Table_EBLC.EBLC_cache.imageCache
			{
				// Token: 0x06000DE4 RID: 3556 RVA: 0x000D3E84 File Offset: 0x000D2E84
				public imageCache1(Table_EBDT.smallGlyphMetrics cSmallMetrics, byte[] bImageData)
				{
					this.smallMetrics = cSmallMetrics;
					this.imageData = bImageData;
				}

				// Token: 0x06000DE5 RID: 3557 RVA: 0x000D3EA8 File Offset: 0x000D2EA8
				public override object Clone()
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
					return new Table_EBLC.EBLC_cache.imageCache1(this.smallMetrics, this.imageData);
				}

				// Token: 0x06000DE6 RID: 3558 RVA: 0x000D3EF4 File Offset: 0x000D2EF4
				public override uint imageDataSize()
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
					uint num = 5U;
					return num + (uint)this.m_imageData.Length;
				}

				// Token: 0x1700046C RID: 1132
				// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x000D3F3C File Offset: 0x000D2F3C
				// (set) Token: 0x06000DE8 RID: 3560 RVA: 0x000D3F88 File Offset: 0x000D2F88
				public byte[] imageData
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
						return (byte[])this.m_imageData.Clone();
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
						this.m_imageData = (byte[])value.Clone();
					}
				}

				// Token: 0x1700046D RID: 1133
				// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x000D3FD4 File Offset: 0x000D2FD4
				// (set) Token: 0x06000DEA RID: 3562 RVA: 0x000D4020 File Offset: 0x000D3020
				public Table_EBDT.smallGlyphMetrics smallMetrics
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
						return (Table_EBDT.smallGlyphMetrics)this.m_smallMetrics.Clone();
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
						this.m_smallMetrics = (Table_EBDT.smallGlyphMetrics)value.Clone();
					}
				}

				// Token: 0x04000E4A RID: 3658
				protected byte[] m_imageData;

				// Token: 0x04000E4B RID: 3659
				private bool[] \u25D9\u0089\u00A2\u0098;

				// Token: 0x04000E4C RID: 3660
				private bool[] \u2593\u00A6\u00A7\u00AE;

				// Token: 0x04000E4D RID: 3661
				private string \u2460\u00A3\u008C\u0092;

				// Token: 0x04000E4E RID: 3662
				private long[] \u2609\u0094ª\u009D;

				// Token: 0x04000E4F RID: 3663
				private long \u2460\u00AB\u009B\u00A5;

				// Token: 0x04000E50 RID: 3664
				private float \u2593\u008A\u00A1\u008C;

				// Token: 0x04000E51 RID: 3665
				protected Table_EBDT.smallGlyphMetrics m_smallMetrics;
			}

			// Token: 0x020001F8 RID: 504
			public class imageCache2 : Table_EBLC.EBLC_cache.imageCache
			{
				// Token: 0x06000DEB RID: 3563 RVA: 0x000D406C File Offset: 0x000D306C
				public imageCache2(Table_EBDT.smallGlyphMetrics cSmallMetrics, byte[] bImageData)
				{
					this.smallMetrics = cSmallMetrics;
					this.imageData = bImageData;
				}

				// Token: 0x06000DEC RID: 3564 RVA: 0x000D4090 File Offset: 0x000D3090
				public override object Clone()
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
					return new Table_EBLC.EBLC_cache.imageCache2(this.smallMetrics, this.imageData);
				}

				// Token: 0x06000DED RID: 3565 RVA: 0x000D40DC File Offset: 0x000D30DC
				public override uint imageDataSize()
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
					return (uint)this.m_imageData.Length;
				}

				// Token: 0x1700046E RID: 1134
				// (get) Token: 0x06000DEE RID: 3566 RVA: 0x000D4120 File Offset: 0x000D3120
				// (set) Token: 0x06000DEF RID: 3567 RVA: 0x000D416C File Offset: 0x000D316C
				public byte[] imageData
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
						return (byte[])this.m_imageData.Clone();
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
						this.m_imageData = (byte[])value.Clone();
					}
				}

				// Token: 0x1700046F RID: 1135
				// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x000D41B8 File Offset: 0x000D31B8
				// (set) Token: 0x06000DF1 RID: 3569 RVA: 0x000D4204 File Offset: 0x000D3204
				public Table_EBDT.smallGlyphMetrics smallMetrics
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
						return (Table_EBDT.smallGlyphMetrics)this.m_smallMetrics.Clone();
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
						this.m_smallMetrics = (Table_EBDT.smallGlyphMetrics)value.Clone();
					}
				}

				// Token: 0x04000E52 RID: 3666
				private byte \u25D9\u00A5\u00A3\u00A7;

				// Token: 0x04000E53 RID: 3667
				private float \u25D9\u00A9\u0098\u00AE;

				// Token: 0x04000E54 RID: 3668
				protected byte[] m_imageData;

				// Token: 0x04000E55 RID: 3669
				private byte \u25D8\u0095\u008C\u0093;

				// Token: 0x04000E56 RID: 3670
				private float[] \u2593\u008F\u0099\u008B;

				// Token: 0x04000E57 RID: 3671
				private int[] \u25D9\u00A1\u00A7\u008F;

				// Token: 0x04000E58 RID: 3672
				private int[] \u2609\u008A\u0097\u0093;

				// Token: 0x04000E59 RID: 3673
				protected Table_EBDT.smallGlyphMetrics m_smallMetrics;
			}

			// Token: 0x020001F9 RID: 505
			public class imageCache5 : Table_EBLC.EBLC_cache.imageCache
			{
				// Token: 0x06000DF2 RID: 3570 RVA: 0x000D4250 File Offset: 0x000D3250
				public imageCache5(byte[] bImageData)
				{
					this.imageData = bImageData;
				}

				// Token: 0x06000DF3 RID: 3571 RVA: 0x000D426C File Offset: 0x000D326C
				public override object Clone()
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
					return new Table_EBLC.EBLC_cache.imageCache5(this.imageData);
				}

				// Token: 0x06000DF4 RID: 3572 RVA: 0x000D42B4 File Offset: 0x000D32B4
				public override uint imageDataSize()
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
					return (uint)this.m_imageData.Length;
				}

				// Token: 0x17000470 RID: 1136
				// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x000D42F8 File Offset: 0x000D32F8
				// (set) Token: 0x06000DF6 RID: 3574 RVA: 0x000D4344 File Offset: 0x000D3344
				public byte[] imageData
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
						return (byte[])this.m_imageData.Clone();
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
						this.m_imageData = (byte[])value.Clone();
					}
				}

				// Token: 0x04000E5A RID: 3674
				private float \u2609\u008A\u00A5\u0082;

				// Token: 0x04000E5B RID: 3675
				private byte \u2609\u009E\u0086\u0092;

				// Token: 0x04000E5C RID: 3676
				protected byte[] m_imageData;
			}

			// Token: 0x020001FA RID: 506
			public class imageCache6 : Table_EBLC.EBLC_cache.imageCache
			{
				// Token: 0x06000DF7 RID: 3575 RVA: 0x000D4390 File Offset: 0x000D3390
				public imageCache6(Table_EBDT.bigGlyphMetrics cBigMetrics, byte[] bImageData)
				{
					this.bigMetrics = cBigMetrics;
					this.imageData = bImageData;
				}

				// Token: 0x06000DF8 RID: 3576 RVA: 0x000D43B4 File Offset: 0x000D33B4
				public override object Clone()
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
					return new Table_EBLC.EBLC_cache.imageCache6(this.bigMetrics, this.imageData);
				}

				// Token: 0x06000DF9 RID: 3577 RVA: 0x000D4400 File Offset: 0x000D3400
				public override uint imageDataSize()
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
					uint num = 8U;
					return num + (uint)this.m_imageData.Length;
				}

				// Token: 0x17000471 RID: 1137
				// (get) Token: 0x06000DFA RID: 3578 RVA: 0x000D4448 File Offset: 0x000D3448
				// (set) Token: 0x06000DFB RID: 3579 RVA: 0x000D4494 File Offset: 0x000D3494
				public Table_EBDT.bigGlyphMetrics bigMetrics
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
						return (Table_EBDT.bigGlyphMetrics)this.m_bigMetrics.Clone();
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
						this.m_bigMetrics = (Table_EBDT.bigGlyphMetrics)value.Clone();
					}
				}

				// Token: 0x17000472 RID: 1138
				// (get) Token: 0x06000DFC RID: 3580 RVA: 0x000D44E0 File Offset: 0x000D34E0
				// (set) Token: 0x06000DFD RID: 3581 RVA: 0x000D452C File Offset: 0x000D352C
				public byte[] imageData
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
						return (byte[])this.m_imageData.Clone();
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
						this.m_imageData = (byte[])value.Clone();
					}
				}

				// Token: 0x04000E5D RID: 3677
				protected Table_EBDT.bigGlyphMetrics m_bigMetrics;

				// Token: 0x04000E5E RID: 3678
				private byte[] \u2609\u00AC\u0090\u0093;

				// Token: 0x04000E5F RID: 3679
				protected byte[] m_imageData;
			}

			// Token: 0x020001FB RID: 507
			public class imageCache7 : Table_EBLC.EBLC_cache.imageCache
			{
				// Token: 0x06000DFE RID: 3582 RVA: 0x000D4578 File Offset: 0x000D3578
				public imageCache7(Table_EBDT.bigGlyphMetrics cBigMetrics, byte[] bImageData)
				{
					this.bigMetrics = cBigMetrics;
					this.imageData = bImageData;
				}

				// Token: 0x06000DFF RID: 3583 RVA: 0x000D459C File Offset: 0x000D359C
				public override object Clone()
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
					return new Table_EBLC.EBLC_cache.imageCache7(this.bigMetrics, this.imageData);
				}

				// Token: 0x06000E00 RID: 3584 RVA: 0x000D45E8 File Offset: 0x000D35E8
				public override uint imageDataSize()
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
					uint num = 8U;
					return num + (uint)this.m_imageData.Length;
				}

				// Token: 0x17000473 RID: 1139
				// (get) Token: 0x06000E01 RID: 3585 RVA: 0x000D4630 File Offset: 0x000D3630
				// (set) Token: 0x06000E02 RID: 3586 RVA: 0x000D467C File Offset: 0x000D367C
				public Table_EBDT.bigGlyphMetrics bigMetrics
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
						return (Table_EBDT.bigGlyphMetrics)this.m_bigMetrics.Clone();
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
						this.m_bigMetrics = (Table_EBDT.bigGlyphMetrics)value.Clone();
					}
				}

				// Token: 0x17000474 RID: 1140
				// (get) Token: 0x06000E03 RID: 3587 RVA: 0x000D46C8 File Offset: 0x000D36C8
				// (set) Token: 0x06000E04 RID: 3588 RVA: 0x000D4714 File Offset: 0x000D3714
				public byte[] imageData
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
						return (byte[])this.m_imageData.Clone();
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
						this.m_imageData = (byte[])value.Clone();
					}
				}

				// Token: 0x04000E60 RID: 3680
				private byte \u2609\u0091\u008B\u009E;

				// Token: 0x04000E61 RID: 3681
				private long[] \u25D9\u0092\u0093\u009C;

				// Token: 0x04000E62 RID: 3682
				protected Table_EBDT.bigGlyphMetrics m_bigMetrics;

				// Token: 0x04000E63 RID: 3683
				private bool[] \u2609\u0082\u00A9\u0084;

				// Token: 0x04000E64 RID: 3684
				private float[] \u25D8\u00A5\u0093\u00A5;

				// Token: 0x04000E65 RID: 3685
				private float[] \u25D8\u0096\u00A6\u00AF;

				// Token: 0x04000E66 RID: 3686
				protected byte[] m_imageData;
			}

			// Token: 0x020001FC RID: 508
			public class imageCache8 : Table_EBLC.EBLC_cache.imageCache
			{
				// Token: 0x06000E05 RID: 3589 RVA: 0x000D4760 File Offset: 0x000D3760
				public imageCache8(Table_EBDT.smallGlyphMetrics cSmallMetrics, ushort nNumComponents, ArrayList cComponentArray)
				{
					this.smallMetrics = cSmallMetrics;
					this.numComponents = nNumComponents;
					this.m_componentArray = (ArrayList)cComponentArray.Clone();
				}

				// Token: 0x06000E06 RID: 3590 RVA: 0x000D4794 File Offset: 0x000D3794
				public override object Clone()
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
					return new Table_EBLC.EBLC_cache.imageCache8(this.smallMetrics, this.numComponents, this.m_componentArray);
				}

				// Token: 0x06000E07 RID: 3591 RVA: 0x000D47E8 File Offset: 0x000D37E8
				public Table_EBDT.ebdtComponent getComponent(ushort nIndex)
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
					return (Table_EBDT.ebdtComponent)this.m_componentArray[(int)nIndex];
				}

				// Token: 0x06000E08 RID: 3592 RVA: 0x000D4834 File Offset: 0x000D3834
				public override uint imageDataSize()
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
					uint num = 5U;
					num += 1U;
					num += 2U;
					return num + (uint)(this.numComponents * 4);
				}

				// Token: 0x17000475 RID: 1141
				// (get) Token: 0x06000E09 RID: 3593 RVA: 0x000D4884 File Offset: 0x000D3884
				// (set) Token: 0x06000E0A RID: 3594 RVA: 0x000D48C8 File Offset: 0x000D38C8
				public ushort numComponents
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
						return this.m_numComponents;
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
						this.m_numComponents = value;
					}
				}

				// Token: 0x17000476 RID: 1142
				// (get) Token: 0x06000E0B RID: 3595 RVA: 0x000D490C File Offset: 0x000D390C
				// (set) Token: 0x06000E0C RID: 3596 RVA: 0x000D4958 File Offset: 0x000D3958
				public Table_EBDT.smallGlyphMetrics smallMetrics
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
						return (Table_EBDT.smallGlyphMetrics)this.m_smallMetrics.Clone();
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
						this.m_smallMetrics = (Table_EBDT.smallGlyphMetrics)value.Clone();
					}
				}

				// Token: 0x04000E67 RID: 3687
				private string \u2460ª\u0086\u009B;

				// Token: 0x04000E68 RID: 3688
				private string[] \u25D8\u00AF\u009A\u0093;

				// Token: 0x04000E69 RID: 3689
				private byte \u2593\u0080\u009C\u0088;

				// Token: 0x04000E6A RID: 3690
				protected ArrayList m_componentArray;

				// Token: 0x04000E6B RID: 3691
				protected ushort m_numComponents;

				// Token: 0x04000E6C RID: 3692
				protected Table_EBDT.smallGlyphMetrics m_smallMetrics;
			}

			// Token: 0x020001FD RID: 509
			public class imageCache9 : Table_EBLC.EBLC_cache.imageCache
			{
				// Token: 0x06000E0D RID: 3597 RVA: 0x000D49A4 File Offset: 0x000D39A4
				public imageCache9(Table_EBDT.bigGlyphMetrics cBigMetrics, ushort nNumComponents, ArrayList cComponentArray)
				{
					this.bigMetrics = cBigMetrics;
					this.numComponents = nNumComponents;
					this.m_componentArray = (ArrayList)cComponentArray.Clone();
				}

				// Token: 0x06000E0E RID: 3598 RVA: 0x000D49D8 File Offset: 0x000D39D8
				public override object Clone()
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
					return new Table_EBLC.EBLC_cache.imageCache9(this.bigMetrics, this.numComponents, this.m_componentArray);
				}

				// Token: 0x06000E0F RID: 3599 RVA: 0x000D4A2C File Offset: 0x000D3A2C
				public Table_EBDT.ebdtComponent getComponent(ushort nIndex)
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
					return (Table_EBDT.ebdtComponent)this.m_componentArray[(int)nIndex];
				}

				// Token: 0x06000E10 RID: 3600 RVA: 0x000D4A78 File Offset: 0x000D3A78
				public override uint imageDataSize()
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
					uint num = 8U;
					num += 2U;
					return num + (uint)(this.numComponents * 4);
				}

				// Token: 0x17000477 RID: 1143
				// (get) Token: 0x06000E11 RID: 3601 RVA: 0x000D4AC4 File Offset: 0x000D3AC4
				// (set) Token: 0x06000E12 RID: 3602 RVA: 0x000D4B10 File Offset: 0x000D3B10
				public Table_EBDT.bigGlyphMetrics bigMetrics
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
						return (Table_EBDT.bigGlyphMetrics)this.m_bigMetrics.Clone();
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
						this.m_bigMetrics = (Table_EBDT.bigGlyphMetrics)value.Clone();
					}
				}

				// Token: 0x17000478 RID: 1144
				// (get) Token: 0x06000E13 RID: 3603 RVA: 0x000D4B5C File Offset: 0x000D3B5C
				// (set) Token: 0x06000E14 RID: 3604 RVA: 0x000D4BA0 File Offset: 0x000D3BA0
				public ushort numComponents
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
						return this.m_numComponents;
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
						this.m_numComponents = value;
					}
				}

				// Token: 0x04000E6D RID: 3693
				private int \u2460\u0081\u00A3\u008B;

				// Token: 0x04000E6E RID: 3694
				private bool \u2593\u008A\u00A6\u0086;

				// Token: 0x04000E6F RID: 3695
				protected Table_EBDT.bigGlyphMetrics m_bigMetrics;

				// Token: 0x04000E70 RID: 3696
				protected ArrayList m_componentArray;

				// Token: 0x04000E71 RID: 3697
				private string \u25D8\u0091\u0085\u0090;

				// Token: 0x04000E72 RID: 3698
				private long \u2593\u0094\u00A7\u00AF;

				// Token: 0x04000E73 RID: 3699
				protected ushort m_numComponents;
			}

			// Token: 0x020001FE RID: 510
			public class indexSubTableArrayCache : ICloneable
			{
				// Token: 0x06000E15 RID: 3605 RVA: 0x000D4BE4 File Offset: 0x000D3BE4
				public indexSubTableArrayCache(ushort nFirstGlyphIndex, ushort nLastGlyphIndex, Table_EBLC.EBLC_cache.indexSubTableCache istc)
				{
					this.firstGlyphIndex = nFirstGlyphIndex;
					this.lastGlyphIndex = nLastGlyphIndex;
					this.indexSubTable = istc;
				}

				// Token: 0x06000E16 RID: 3606 RVA: 0x000D4C0C File Offset: 0x000D3C0C
				public object Clone()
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
					return new Table_EBLC.EBLC_cache.indexSubTableArrayCache(this.firstGlyphIndex, this.lastGlyphIndex, this.indexSubTable);
				}

				// Token: 0x17000479 RID: 1145
				// (get) Token: 0x06000E17 RID: 3607 RVA: 0x000D4C60 File Offset: 0x000D3C60
				// (set) Token: 0x06000E18 RID: 3608 RVA: 0x000D4CA4 File Offset: 0x000D3CA4
				public ushort firstGlyphIndex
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
						return this.m_firstGlyphIndex;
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
						this.m_firstGlyphIndex = value;
					}
				}

				// Token: 0x1700047A RID: 1146
				// (get) Token: 0x06000E19 RID: 3609 RVA: 0x000D4CE8 File Offset: 0x000D3CE8
				// (set) Token: 0x06000E1A RID: 3610 RVA: 0x000D4D34 File Offset: 0x000D3D34
				public Table_EBLC.EBLC_cache.indexSubTableCache indexSubTable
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
						return (Table_EBLC.EBLC_cache.indexSubTableCache)this.m_indexSubTable.Clone();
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
						this.m_indexSubTable = (Table_EBLC.EBLC_cache.indexSubTableCache)value.Clone();
					}
				}

				// Token: 0x1700047B RID: 1147
				// (get) Token: 0x06000E1B RID: 3611 RVA: 0x000D4D80 File Offset: 0x000D3D80
				// (set) Token: 0x06000E1C RID: 3612 RVA: 0x000D4DC4 File Offset: 0x000D3DC4
				public ushort lastGlyphIndex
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
						return this.m_lastGlyphIndex;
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
						this.m_lastGlyphIndex = value;
					}
				}

				// Token: 0x04000E74 RID: 3700
				private long \u25D8\u008B\u0087\u00A0;

				// Token: 0x04000E75 RID: 3701
				protected ushort m_firstGlyphIndex;

				// Token: 0x04000E76 RID: 3702
				protected Table_EBLC.EBLC_cache.indexSubTableCache m_indexSubTable;

				// Token: 0x04000E77 RID: 3703
				private string \u25D9\u008B\u0082\u0089;

				// Token: 0x04000E78 RID: 3704
				private long[] \u25D9\u00AD\u0080\u00A1;

				// Token: 0x04000E79 RID: 3705
				protected ushort m_lastGlyphIndex;
			}

			// Token: 0x020001FF RID: 511
			public abstract class indexSubTableCache : ICloneable
			{
				// Token: 0x06000E1D RID: 3613 RVA: 0x000D4E08 File Offset: 0x000D3E08
				public indexSubTableCache(ushort nIndexFormat, ushort nImageFormat, ArrayList cImageCache)
				{
					this.indexFormat = nIndexFormat;
					this.imageFormat = nImageFormat;
					this.m_imageCache = (ArrayList)cImageCache.Clone();
				}

				// Token: 0x06000E1E RID: 3614
				public abstract object Clone();

				// Token: 0x06000E1F RID: 3615 RVA: 0x000D4E3C File Offset: 0x000D3E3C
				public uint imageDataSize()
				{
					uint num;
					for (;;)
					{
						IL_0018:
						num = 0U;
						int num2 = 0;
						for (;;)
						{
							IL_001C:
							int num3 = 0;
							for (;;)
							{
								switch (num3)
								{
								case 0:
									if (true)
									{
									}
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_001C;
									default:
										if (false)
										{
										}
										goto IL_004A;
									}
									break;
								case 1:
								{
									if (num2 >= this.m_imageCache.Count)
									{
										num3 = 3;
										continue;
									}
									Table_EBLC.EBLC_cache.imageCache imageCache = (Table_EBLC.EBLC_cache.imageCache)this.m_imageCache[num2];
									num += imageCache.imageDataSize();
									num2++;
									num3 = 2;
									continue;
								}
								case 2:
									goto IL_004A;
								case 3:
									return num;
								}
								goto IL_0018;
								IL_004A:
								num3 = 1;
							}
						}
					}
					return num;
				}

				// Token: 0x06000E20 RID: 3616
				public abstract uint indexSubTableSize();

				// Token: 0x1700047C RID: 1148
				// (get) Token: 0x06000E21 RID: 3617 RVA: 0x000D4EEC File Offset: 0x000D3EEC
				// (set) Token: 0x06000E22 RID: 3618 RVA: 0x000D4F30 File Offset: 0x000D3F30
				public ushort imageFormat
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
						return this.m_imageFormat;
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
						this.m_imageFormat = value;
					}
				}

				// Token: 0x1700047D RID: 1149
				// (get) Token: 0x06000E23 RID: 3619 RVA: 0x000D4F74 File Offset: 0x000D3F74
				// (set) Token: 0x06000E24 RID: 3620 RVA: 0x000D4FB8 File Offset: 0x000D3FB8
				public ushort indexFormat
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
						return this.m_indexFormat;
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
						this.m_indexFormat = value;
					}
				}

				// Token: 0x04000E7A RID: 3706
				protected ArrayList m_imageCache;

				// Token: 0x04000E7B RID: 3707
				protected ushort m_imageFormat;

				// Token: 0x04000E7C RID: 3708
				private byte \u2593\u00A2\u0099\u0097;

				// Token: 0x04000E7D RID: 3709
				private long \u25D9\u00A1\u008E\u00AE;

				// Token: 0x04000E7E RID: 3710
				private int[] \u25D8\u0092\u0085\u009D;

				// Token: 0x04000E7F RID: 3711
				private long[] \u2593\u0090\u0087\u0086;

				// Token: 0x04000E80 RID: 3712
				protected ushort m_indexFormat;
			}

			// Token: 0x02000200 RID: 512
			public class indexSubTableCache1 : Table_EBLC.EBLC_cache.indexSubTableCache
			{
				// Token: 0x06000E25 RID: 3621 RVA: 0x000D4FFC File Offset: 0x000D3FFC
				public indexSubTableCache1(ushort nIndexFormat, ushort nImageFormat, ArrayList cImageCache)
					: base(nIndexFormat, nImageFormat, cImageCache)
				{
				}

				// Token: 0x06000E26 RID: 3622 RVA: 0x000D5014 File Offset: 0x000D4014
				public override object Clone()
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
					return new Table_EBLC.EBLC_cache.indexSubTableCache1(base.indexFormat, base.imageFormat, this.m_imageCache);
				}

				// Token: 0x06000E27 RID: 3623 RVA: 0x000D5068 File Offset: 0x000D4068
				public Table_EBLC.EBLC_cache.imageCache getImageCache(ushort nGylphIndex, ushort nFirstGlyphIndex)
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
					return (Table_EBLC.EBLC_cache.imageCache)this.m_imageCache[(int)(nGylphIndex - nFirstGlyphIndex)];
				}

				// Token: 0x06000E28 RID: 3624 RVA: 0x000D50B8 File Offset: 0x000D40B8
				public override uint indexSubTableSize()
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
					return (uint)(8 + (this.m_imageCache.Count + 1) * 4);
				}
			}

			// Token: 0x02000201 RID: 513
			public class indexSubTableCache2 : Table_EBLC.EBLC_cache.indexSubTableCache
			{
				// Token: 0x06000E29 RID: 3625 RVA: 0x000D5104 File Offset: 0x000D4104
				public indexSubTableCache2(ushort nIndexFormat, ushort nImageFormat, ArrayList cImageCache, uint nImageSize, Table_EBDT.bigGlyphMetrics cBigMetrics)
					: base(nIndexFormat, nImageFormat, cImageCache)
				{
					this.imageSize = nImageSize;
					this.bigMetrics = cBigMetrics;
				}

				// Token: 0x06000E2A RID: 3626 RVA: 0x000D512C File Offset: 0x000D412C
				public override object Clone()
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
					return new Table_EBLC.EBLC_cache.indexSubTableCache2(base.indexFormat, base.imageFormat, this.m_imageCache, this.imageSize, this.bigMetrics);
				}

				// Token: 0x06000E2B RID: 3627 RVA: 0x000D518C File Offset: 0x000D418C
				public Table_EBLC.EBLC_cache.imageCache getImageCache(ushort nGylphIndex, ushort nFirstGlyphIndex)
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
					return (Table_EBLC.EBLC_cache.imageCache)this.m_imageCache[(int)(nGylphIndex - nFirstGlyphIndex)];
				}

				// Token: 0x06000E2C RID: 3628 RVA: 0x000D51DC File Offset: 0x000D41DC
				public override uint indexSubTableSize()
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
					return 20U;
				}

				// Token: 0x1700047E RID: 1150
				// (get) Token: 0x06000E2D RID: 3629 RVA: 0x000D521C File Offset: 0x000D421C
				// (set) Token: 0x06000E2E RID: 3630 RVA: 0x000D5268 File Offset: 0x000D4268
				public Table_EBDT.bigGlyphMetrics bigMetrics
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
						return (Table_EBDT.bigGlyphMetrics)this.m_bigMetrics.Clone();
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
						this.m_bigMetrics = (Table_EBDT.bigGlyphMetrics)value.Clone();
					}
				}

				// Token: 0x1700047F RID: 1151
				// (get) Token: 0x06000E2F RID: 3631 RVA: 0x000D52B4 File Offset: 0x000D42B4
				// (set) Token: 0x06000E30 RID: 3632 RVA: 0x000D52F8 File Offset: 0x000D42F8
				public uint imageSize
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
						return this.m_imageSize;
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
						this.m_imageSize = value;
					}
				}

				// Token: 0x04000E81 RID: 3713
				protected Table_EBDT.bigGlyphMetrics m_bigMetrics;

				// Token: 0x04000E82 RID: 3714
				private bool[] \u25D9\u00AE\u008A\u00A5;

				// Token: 0x04000E83 RID: 3715
				protected uint m_imageSize;
			}

			// Token: 0x02000202 RID: 514
			public class indexSubTableCache3 : Table_EBLC.EBLC_cache.indexSubTableCache
			{
				// Token: 0x06000E31 RID: 3633 RVA: 0x000D533C File Offset: 0x000D433C
				public indexSubTableCache3(ushort nIndexFormat, ushort nImageFormat, ArrayList cImageCache)
					: base(nIndexFormat, nImageFormat, cImageCache)
				{
				}

				// Token: 0x06000E32 RID: 3634 RVA: 0x000D5354 File Offset: 0x000D4354
				public override object Clone()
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
					return new Table_EBLC.EBLC_cache.indexSubTableCache3(base.indexFormat, base.imageFormat, this.m_imageCache);
				}

				// Token: 0x06000E33 RID: 3635 RVA: 0x000D53A8 File Offset: 0x000D43A8
				public Table_EBLC.EBLC_cache.imageCache getImageCache(ushort nGylphIndex, ushort nFirstGlyphIndex)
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
					return (Table_EBLC.EBLC_cache.imageCache)this.m_imageCache[(int)(nGylphIndex - nFirstGlyphIndex)];
				}

				// Token: 0x06000E34 RID: 3636 RVA: 0x000D53F8 File Offset: 0x000D43F8
				public override uint indexSubTableSize()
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
					return (uint)(8 + (this.m_imageCache.Count + 1) * 2);
				}
			}

			// Token: 0x02000203 RID: 515
			public class indexSubTableCache4 : Table_EBLC.EBLC_cache.indexSubTableCache
			{
				// Token: 0x06000E35 RID: 3637 RVA: 0x000D5444 File Offset: 0x000D4444
				public indexSubTableCache4(ushort nIndexFormat, ushort nImageFormat, ArrayList cImageCache, ArrayList cGlyphCode)
					: base(nIndexFormat, nImageFormat, cImageCache)
				{
					this.m_glyphCode = (ArrayList)cGlyphCode.Clone();
				}

				// Token: 0x06000E36 RID: 3638 RVA: 0x000D546C File Offset: 0x000D446C
				public override object Clone()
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
					return new Table_EBLC.EBLC_cache.indexSubTableCache4(base.indexFormat, base.imageFormat, this.m_imageCache, this.m_glyphCode);
				}

				// Token: 0x06000E37 RID: 3639 RVA: 0x000D54C4 File Offset: 0x000D44C4
				public ushort getGlyphCode(ushort nIndex)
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
					return (ushort)this.m_glyphCode[(int)nIndex];
				}

				// Token: 0x06000E38 RID: 3640 RVA: 0x000D5510 File Offset: 0x000D4510
				public Table_EBLC.EBLC_cache.imageCache getImageCache(ushort nGylphCode)
				{
					Table_EBLC.EBLC_cache.imageCache imageCache;
					for (;;)
					{
						imageCache = null;
						ushort num = 0;
						int num2 = 5;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_0032;
							case 1:
								return imageCache;
							case 2:
								goto IL_0079;
							case 3:
								imageCache = (Table_EBLC.EBLC_cache.imageCache)this.m_imageCache[(int)num];
								num2 = 0;
								continue;
							case 4:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0032;
								}
								if (true)
								{
								}
								if (false)
								{
								}
								if ((uint)num >= this.numGlyphs)
								{
									num2 = 1;
									continue;
								}
								num2 = 6;
								continue;
							case 5:
								goto IL_0079;
							case 6:
								if (nGylphCode == this.getGlyphCode(num))
								{
									num2 = 3;
									continue;
								}
								goto IL_0032;
							}
							break;
							IL_0032:
							num += 1;
							num2 = 2;
							continue;
							IL_0079:
							num2 = 4;
						}
					}
					return imageCache;
				}

				// Token: 0x06000E39 RID: 3641 RVA: 0x000D55E4 File Offset: 0x000D45E4
				public override uint indexSubTableSize()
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
					return 12U + (this.numGlyphs + 1U) * 4U;
				}

				// Token: 0x17000480 RID: 1152
				// (get) Token: 0x06000E3A RID: 3642 RVA: 0x000D562C File Offset: 0x000D462C
				public uint numGlyphs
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
						return (uint)this.m_glyphCode.Count;
					}
				}

				// Token: 0x04000E84 RID: 3716
				private bool \u25D9\u0088\u00A5\u008D;

				// Token: 0x04000E85 RID: 3717
				private long \u2460\u0089\u00A6\u009B;

				// Token: 0x04000E86 RID: 3718
				private float \u25D8\u0095\u0093\u0085;

				// Token: 0x04000E87 RID: 3719
				protected ArrayList m_glyphCode;
			}

			// Token: 0x02000204 RID: 516
			public class indexSubTableCache5 : Table_EBLC.EBLC_cache.indexSubTableCache
			{
				// Token: 0x06000E3B RID: 3643 RVA: 0x000D5674 File Offset: 0x000D4674
				public indexSubTableCache5(ushort nIndexFormat, ushort nImageFormat, ArrayList cImageCache, uint nImageSize, Table_EBDT.bigGlyphMetrics cBigMetrics, ArrayList cGlyphCode)
					: base(nIndexFormat, nImageFormat, cImageCache)
				{
					this.imageSize = nImageSize;
					this.bigMetrics = cBigMetrics;
					this.m_glyphCode = (ArrayList)cGlyphCode.Clone();
				}

				// Token: 0x06000E3C RID: 3644 RVA: 0x000D56AC File Offset: 0x000D46AC
				public override object Clone()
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
					return new Table_EBLC.EBLC_cache.indexSubTableCache5(base.indexFormat, base.imageFormat, this.m_imageCache, this.imageSize, this.bigMetrics, this.m_glyphCode);
				}

				// Token: 0x06000E3D RID: 3645 RVA: 0x000D5710 File Offset: 0x000D4710
				public ushort getGlyphCode(ushort nIndex)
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
					return (ushort)this.m_glyphCode[(int)nIndex];
				}

				// Token: 0x06000E3E RID: 3646 RVA: 0x000D575C File Offset: 0x000D475C
				public Table_EBLC.EBLC_cache.imageCache getImageCache(ushort nGylphCode)
				{
					ushort num;
					Table_EBLC.EBLC_cache.imageCache imageCache;
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0093:
						imageCache = (Table_EBLC.EBLC_cache.imageCache)this.m_imageCache[(int)num];
						num2 = 6;
						break;
					default:
						if (false)
						{
						}
						goto IL_0040;
					}
					for (;;)
					{
						IL_001E:
						switch (num2)
						{
						case 0:
							goto IL_0093;
						case 1:
							if (nGylphCode == this.getGlyphCode(num))
							{
								num2 = 0;
								continue;
							}
							goto IL_004E;
						case 2:
							goto IL_0095;
						case 3:
							if ((uint)num >= this.numGlyphs)
							{
								num2 = 4;
								continue;
							}
							num2 = 1;
							continue;
						case 4:
							return imageCache;
						case 5:
							goto IL_0095;
						case 6:
							goto IL_004E;
						}
						goto IL_0040;
						IL_004E:
						num += 1;
						num2 = 5;
						continue;
						IL_0095:
						if (true)
						{
						}
						num2 = 3;
					}
					return imageCache;
					IL_0040:
					imageCache = null;
					num = 0;
					num2 = 2;
					goto IL_001E;
				}

				// Token: 0x06000E3F RID: 3647 RVA: 0x000D5834 File Offset: 0x000D4834
				public override uint indexSubTableSize()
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
					return (uint)(24 + this.m_glyphCode.Count * 2);
				}

				// Token: 0x17000481 RID: 1153
				// (get) Token: 0x06000E40 RID: 3648 RVA: 0x000D5880 File Offset: 0x000D4880
				// (set) Token: 0x06000E41 RID: 3649 RVA: 0x000D58CC File Offset: 0x000D48CC
				public Table_EBDT.bigGlyphMetrics bigMetrics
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
						return (Table_EBDT.bigGlyphMetrics)this.m_bigMetrics.Clone();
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
						this.m_bigMetrics = (Table_EBDT.bigGlyphMetrics)value.Clone();
					}
				}

				// Token: 0x17000482 RID: 1154
				// (get) Token: 0x06000E42 RID: 3650 RVA: 0x000D5918 File Offset: 0x000D4918
				// (set) Token: 0x06000E43 RID: 3651 RVA: 0x000D595C File Offset: 0x000D495C
				public uint imageSize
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
						return this.m_imageSize;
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
						this.m_imageSize = value;
					}
				}

				// Token: 0x17000483 RID: 1155
				// (get) Token: 0x06000E44 RID: 3652 RVA: 0x000D59A0 File Offset: 0x000D49A0
				public uint numGlyphs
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
						return (uint)this.m_glyphCode.Count;
					}
				}

				// Token: 0x04000E88 RID: 3720
				protected Table_EBDT.bigGlyphMetrics m_bigMetrics;

				// Token: 0x04000E89 RID: 3721
				private byte[] \u2460\u00AF\u0097\u00A5;

				// Token: 0x04000E8A RID: 3722
				private long[] \u25D8\u00AE\u008B\u009A;

				// Token: 0x04000E8B RID: 3723
				private float[] \u2609\u008D\u009E\u008A;

				// Token: 0x04000E8C RID: 3724
				private string \u2460\u0089\u00AF\u0080;

				// Token: 0x04000E8D RID: 3725
				private byte[] \u25D9\u0089\u0096\u00A9;

				// Token: 0x04000E8E RID: 3726
				protected ArrayList m_glyphCode;

				// Token: 0x04000E8F RID: 3727
				protected uint m_imageSize;
			}
		}

		// Token: 0x02000205 RID: 517
		public enum FieldOffsets
		{
			// Token: 0x04000E91 RID: 3729
			FirstbitmapSizeTable = 8,
			// Token: 0x04000E92 RID: 3730
			numSizes = 4,
			// Token: 0x04000E93 RID: 3731
			version = 0
		}

		// Token: 0x02000206 RID: 518
		public class indexSubHeader
		{
			// Token: 0x04000E94 RID: 3732
			public uint imageDataOffset;

			// Token: 0x04000E95 RID: 3733
			public ushort imageFormat;

			// Token: 0x04000E96 RID: 3734
			public ushort indexFormat;

			// Token: 0x02000207 RID: 519
			public enum FieldOffsets
			{
				// Token: 0x04000E98 RID: 3736
				imageDataOffset = 4,
				// Token: 0x04000E99 RID: 3737
				imageFormat = 2,
				// Token: 0x04000E9A RID: 3738
				indexFormat = 0
			}
		}

		// Token: 0x02000208 RID: 520
		public class indexSubTable
		{
			// Token: 0x06000E46 RID: 3654 RVA: 0x000D59FC File Offset: 0x000D49FC
			public indexSubTable(uint indexSubTableOffset, MBOBuffer EBLCTableBuf)
			{
				this.ᜁ = indexSubTableOffset;
				this.ᜀ = EBLCTableBuf;
			}

			// Token: 0x06000E47 RID: 3655 RVA: 0x000D5A20 File Offset: 0x000D4A20
			// Note: this type is marked as 'beforefieldinit'.
			static indexSubTable()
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
				Table_EBLC.indexSubTable.headerLength = 8U;
			}

			// Token: 0x04000E9B RID: 3739
			public Table_EBLC.indexSubHeader header;

			// Token: 0x04000E9C RID: 3740
			public static uint headerLength;

			// Token: 0x04000E9D RID: 3741
			private byte \u2593\u007F\u00A4\u00A2;

			// Token: 0x04000E9E RID: 3742
			internal MBOBuffer ᜀ;

			// Token: 0x04000E9F RID: 3743
			internal uint ᜁ;
		}

		// Token: 0x02000209 RID: 521
		public class indexSubTable1 : Table_EBLC.indexSubTable
		{
			// Token: 0x06000E48 RID: 3656 RVA: 0x000D5A64 File Offset: 0x000D4A64
			public indexSubTable1(uint indexSubTableOffset, MBOBuffer EBLCTableBuf)
				: base(indexSubTableOffset, EBLCTableBuf)
			{
			}

			// Token: 0x06000E49 RID: 3657 RVA: 0x000D5A7C File Offset: 0x000D4A7C
			public uint GetOffset(uint arrayIndex)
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
				return this.ᜀ.GetUint(this.ᜁ + Table_EBLC.indexSubTable.headerLength + arrayIndex * 4U);
			}
		}

		// Token: 0x0200020A RID: 522
		public class indexSubTable2 : Table_EBLC.indexSubTable
		{
			// Token: 0x06000E4A RID: 3658 RVA: 0x000D5AD4 File Offset: 0x000D4AD4
			public indexSubTable2(uint indexSubTableOffset, MBOBuffer EBLCTableBuf)
				: base(indexSubTableOffset, EBLCTableBuf)
			{
			}

			// Token: 0x04000EA0 RID: 3744
			private string \u2460\u00AEª\u0084;

			// Token: 0x04000EA1 RID: 3745
			private long[] \u2593\u00B0\u00A5\u00A6;

			// Token: 0x04000EA2 RID: 3746
			public Table_EBDT.bigGlyphMetrics bigMetrics;

			// Token: 0x04000EA3 RID: 3747
			private int[] \u2609\u0093\u008C\u0082;

			// Token: 0x04000EA4 RID: 3748
			public uint imageSize;
		}

		// Token: 0x0200020B RID: 523
		public class indexSubTable3 : Table_EBLC.indexSubTable
		{
			// Token: 0x06000E4B RID: 3659 RVA: 0x000D5AEC File Offset: 0x000D4AEC
			public indexSubTable3(uint indexSubTableOffset, MBOBuffer EBLCTableBuf)
				: base(indexSubTableOffset, EBLCTableBuf)
			{
			}

			// Token: 0x06000E4C RID: 3660 RVA: 0x000D5B04 File Offset: 0x000D4B04
			public uint GetOffset(uint arrayIndex)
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
				return (uint)this.ᜀ.GetUshort(this.ᜁ + Table_EBLC.indexSubTable.headerLength + arrayIndex * 2U);
			}
		}

		// Token: 0x0200020C RID: 524
		public class indexSubTable4 : Table_EBLC.indexSubTable
		{
			// Token: 0x06000E4D RID: 3661 RVA: 0x000D5B5C File Offset: 0x000D4B5C
			public indexSubTable4(uint indexSubTableOffset, MBOBuffer EBLCTableBuf)
				: base(indexSubTableOffset, EBLCTableBuf)
			{
			}

			// Token: 0x06000E4E RID: 3662 RVA: 0x000D5B74 File Offset: 0x000D4B74
			public Table_EBLC.indexSubTable4.codeOffsetPair GetCodeOffsetPair(uint i)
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
				return new Table_EBLC.indexSubTable4.codeOffsetPair
				{
					glyphCode = this.ᜀ.GetUshort(this.ᜁ + Table_EBLC.indexSubTable.headerLength + 4U + 4U * i),
					offset = this.ᜀ.GetUshort(this.ᜁ + Table_EBLC.indexSubTable.headerLength + 4U + 4U * i + 2U)
				};
			}

			// Token: 0x04000EA5 RID: 3749
			public uint numGlyphs;

			// Token: 0x0200020D RID: 525
			public class codeOffsetPair
			{
				// Token: 0x04000EA6 RID: 3750
				private bool \u25D8\u00AE\u009A\u0083;

				// Token: 0x04000EA7 RID: 3751
				private byte[] \u2460ª\u00A6\u009E;

				// Token: 0x04000EA8 RID: 3752
				private int[] \u25D9\u0091\u0091\u009D;

				// Token: 0x04000EA9 RID: 3753
				private byte \u2609ª\u0089\u0081;

				// Token: 0x04000EAA RID: 3754
				private long \u25D8\u0095\u00A7\u00A3;

				// Token: 0x04000EAB RID: 3755
				private float[] \u2609\u0099\u009E\u0088;

				// Token: 0x04000EAC RID: 3756
				public ushort glyphCode;

				// Token: 0x04000EAD RID: 3757
				public ushort offset;
			}
		}

		// Token: 0x0200020E RID: 526
		public class indexSubTable5 : Table_EBLC.indexSubTable
		{
			// Token: 0x06000E50 RID: 3664 RVA: 0x000D5C14 File Offset: 0x000D4C14
			public indexSubTable5(uint indexSubTableOffset, MBOBuffer EBLCTableBuf)
				: base(indexSubTableOffset, EBLCTableBuf)
			{
			}

			// Token: 0x06000E51 RID: 3665 RVA: 0x000D5C2C File Offset: 0x000D4C2C
			public ushort GetGlyphCode(uint i)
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
				uint num = this.ᜁ + Table_EBLC.indexSubTable.headerLength + 4U + 8U + 4U;
				return this.ᜀ.GetUshort(num + i * 2U);
			}

			// Token: 0x04000EAE RID: 3758
			private long \u2460\u009E\u009D\u00A1;

			// Token: 0x04000EAF RID: 3759
			private string[] \u2460\u00A6\u0083\u0096;

			// Token: 0x04000EB0 RID: 3760
			private byte \u2460\u008A\u0093\u0091;

			// Token: 0x04000EB1 RID: 3761
			private string[] \u25D9\u00A2\u0082\u0092;

			// Token: 0x04000EB2 RID: 3762
			private bool[] \u2609\u008E\u0086\u009C;

			// Token: 0x04000EB3 RID: 3763
			private byte[] \u2593\u00A3ª\u00A2;

			// Token: 0x04000EB4 RID: 3764
			public Table_EBDT.bigGlyphMetrics bigMetrics;

			// Token: 0x04000EB5 RID: 3765
			public uint imageSize;

			// Token: 0x04000EB6 RID: 3766
			public uint numGlyphs;
		}

		// Token: 0x0200020F RID: 527
		public class indexSubTableArray
		{
			// Token: 0x04000EB7 RID: 3767
			public const ushort bufSize = 8;

			// Token: 0x04000EB8 RID: 3768
			public uint additionalOffsetToIndexSubtable;

			// Token: 0x04000EB9 RID: 3769
			public ushort firstGlyphIndex;

			// Token: 0x04000EBA RID: 3770
			public ushort lastGlyphIndex;

			// Token: 0x02000210 RID: 528
			public enum FieldOffsets
			{
				// Token: 0x04000EBC RID: 3772
				additionalOffsetToIndexSubtable = 4,
				// Token: 0x04000EBD RID: 3773
				firstGlyphIndex = 0,
				// Token: 0x04000EBE RID: 3774
				lastGlyphIndex = 2
			}
		}

		// Token: 0x02000211 RID: 529
		public class sbitLineMetrics : ICloneable
		{
			// Token: 0x06000E53 RID: 3667 RVA: 0x000D5CA0 File Offset: 0x000D4CA0
			public object Clone()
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
				return new Table_EBLC.sbitLineMetrics
				{
					ascender = this.ascender,
					descender = this.descender,
					widthMax = this.widthMax,
					caretSlopeNumerator = this.caretSlopeNumerator,
					caretSlopeDenominator = this.caretSlopeDenominator,
					caretOffset = this.caretOffset,
					minOriginSB = this.minOriginSB,
					minAdvanceSB = this.minAdvanceSB,
					maxBeforeBL = this.maxBeforeBL,
					minAfterBL = this.minAfterBL,
					pad1 = this.pad1,
					pad2 = this.pad2
				};
			}

			// Token: 0x04000EBF RID: 3775
			public sbyte ascender;

			// Token: 0x04000EC0 RID: 3776
			public sbyte caretOffset;

			// Token: 0x04000EC1 RID: 3777
			public sbyte caretSlopeDenominator;

			// Token: 0x04000EC2 RID: 3778
			public sbyte caretSlopeNumerator;

			// Token: 0x04000EC3 RID: 3779
			public sbyte descender;

			// Token: 0x04000EC4 RID: 3780
			public sbyte maxBeforeBL;

			// Token: 0x04000EC5 RID: 3781
			public sbyte minAdvanceSB;

			// Token: 0x04000EC6 RID: 3782
			public sbyte minAfterBL;

			// Token: 0x04000EC7 RID: 3783
			public sbyte minOriginSB;

			// Token: 0x04000EC8 RID: 3784
			public sbyte pad1;

			// Token: 0x04000EC9 RID: 3785
			public sbyte pad2;

			// Token: 0x04000ECA RID: 3786
			public byte widthMax;

			// Token: 0x02000212 RID: 530
			public enum FieldOffsets
			{
				// Token: 0x04000ECC RID: 3788
				ascender,
				// Token: 0x04000ECD RID: 3789
				descender,
				// Token: 0x04000ECE RID: 3790
				widthMax,
				// Token: 0x04000ECF RID: 3791
				caretSlopeNumerator,
				// Token: 0x04000ED0 RID: 3792
				caretSlopeDenominator,
				// Token: 0x04000ED1 RID: 3793
				caretOffset,
				// Token: 0x04000ED2 RID: 3794
				minOriginSB,
				// Token: 0x04000ED3 RID: 3795
				minAdvanceSB,
				// Token: 0x04000ED4 RID: 3796
				maxBeforeBL,
				// Token: 0x04000ED5 RID: 3797
				minAfterBL,
				// Token: 0x04000ED6 RID: 3798
				pad1,
				// Token: 0x04000ED7 RID: 3799
				pad2
			}
		}
	}
}
