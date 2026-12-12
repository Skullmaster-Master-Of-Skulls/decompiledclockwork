using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000355 RID: 853
	public class Table_hmtx : OpenTypeTable
	{
		// Token: 0x06001425 RID: 5157 RVA: 0x00101CBC File Offset: 0x00100CBC
		public Table_hmtx(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x00101CD4 File Offset: 0x00100CD4
		public Table_hmtx(OTTag tag, MBOBuffer buf, Table_hhea hheaTable, ushort nGlyphsInTheFont)
			: base(tag, buf)
		{
			this.m_hheaTable = hheaTable;
			this.m_nGlyphsInTheFont = nGlyphsInTheFont;
			this.m_nNumberOfHMetrics = this.m_hheaTable.numberOfHMetrics;
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x00101D0C File Offset: 0x00100D0C
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0070;
				case 2:
					goto IL_005C;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_005C:
					this.m_cache = new Table_hmtx.hmtx_cache(this);
					num = 0;
					break;
				default:
					if (false)
					{
					}
					if (this.m_cache != null)
					{
						goto IL_0072;
					}
					num = 2;
					break;
				}
			}
			IL_0070:
			IL_0072:
			return this.m_cache;
		}

		// Token: 0x06001428 RID: 5160 RVA: 0x00101D94 File Offset: 0x00100D94
		public Table_hmtx.longHorMetric GetHMetric(uint i, OTFont fontOwner)
		{
			int num = 6;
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
				if (i < (uint)this.GetNumberOfHMetrics(fontOwner))
				{
					return new Table_hmtx.longHorMetric
					{
						advanceWidth = this.m_bufTable.GetUshort(i * 4U),
						lsb = this.m_bufTable.GetShort(i * 4U + 2U)
					};
				}
				break;
			}
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ued83", num));
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x00101E2C File Offset: 0x00100E2C
		public Table_hmtx.longHorMetric GetOrLastHMetric(uint i, OTFont fontOwner)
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
				if (i < (uint)this.GetNumberOfHMetrics(fontOwner))
				{
					return new Table_hmtx.longHorMetric
					{
						advanceWidth = this.m_bufTable.GetUshort(i * 4U),
						lsb = this.m_bufTable.GetShort(i * 4U + 2U)
					};
				}
				break;
			}
			if (true)
			{
			}
			i = (uint)(this.GetNumberOfHMetrics(fontOwner) - 1);
			return new Table_hmtx.longHorMetric
			{
				advanceWidth = this.m_bufTable.GetUshort(i * 4U),
				lsb = this.m_bufTable.GetShort(i * 4U + 2U)
			};
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x00101EE4 File Offset: 0x00100EE4
		public short GetLeftSideBearing(uint i, OTFont fontOwner)
		{
			int num = 9;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (i < this.GetNumLeftSideBearingEntries(fontOwner))
				{
					uint numberOfHMetrics = (uint)this.GetNumberOfHMetrics(fontOwner);
					return this.m_bufTable.GetShort(numberOfHMetrics * 4U + i * 2U);
				}
				break;
			}
			if (true)
			{
			}
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uee86", num));
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x00101F64 File Offset: 0x00100F64
		protected ushort GetNumberOfHMetrics(OTFont fontOwner)
		{
			int num = 14;
			for (;;)
			{
				Table_hhea table_hhea = (Table_hhea)fontOwner.GetTable(PdfNamedAction.b("\ue48b\ue68d\uf58f\uf391", num));
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0051;
						default:
							goto IL_0083;
						}
						break;
					case 1:
						if (table_hhea != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_0095;
					case 2:
						goto IL_0051;
					}
					break;
					IL_0051:
					this.m_nNumberOfHMetrics = table_hhea.numberOfHMetrics;
					num2 = 0;
				}
			}
			IL_0083:
			if (false)
			{
			}
			IL_0095:
			return this.m_nNumberOfHMetrics;
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x0010200C File Offset: 0x0010100C
		public uint GetNumLeftSideBearingEntries(OTFont fontOwner)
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
			uint numberOfHMetrics = (uint)this.GetNumberOfHMetrics(fontOwner);
			return (uint)fontOwner.GetMaxpNumGlyphs() - numberOfHMetrics;
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x00102058 File Offset: 0x00101058
		public Table_hmtx.longHorMetric GetOrMakeHMetric(uint i)
		{
			int num = 17;
			int num2 = 1;
			Table_hmtx.longHorMetric longHorMetric;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (i < (uint)this.m_nNumberOfHMetrics)
					{
						num2 = 4;
						continue;
					}
					goto IL_0102;
				case 2:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006A;
					default:
						goto IL_0062;
					}
					break;
				case 3:
					goto IL_0100;
				case 4:
					goto IL_008C;
				case 5:
					if (i >= (uint)this.m_nGlyphsInTheFont)
					{
						num2 = 3;
						continue;
					}
					goto IL_006A;
				}
				if (this.m_nGlyphsInTheFont == 0)
				{
					num2 = 2;
					continue;
				}
				num2 = 5;
				continue;
				IL_006A:
				longHorMetric = new Table_hmtx.longHorMetric();
				num2 = 0;
			}
			IL_0062:
			if (false)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("솎\ue490ﺒ\uf794\uf296\ueb98뮚\uf29c咽膠\ue4a2즤\udea6\ud9a8쎪\udeac辮\ud9b0튲운鞶ힸ풺즼龾ꏀꛂꃄ꧆\ue9c8룊\ua8cc믎\uffd0", num));
			IL_008C:
			longHorMetric.advanceWidth = this.m_bufTable.GetUshort(i * 4U);
			longHorMetric.lsb = this.m_bufTable.GetShort(i * 4U + 2U);
			return longHorMetric;
			IL_0100:
			throw new ArgumentOutOfRangeException();
			IL_0102:
			longHorMetric.advanceWidth = this.m_bufTable.GetUshort((uint)((this.m_nNumberOfHMetrics - 1) * 4));
			longHorMetric.lsb = this.m_bufTable.GetShort((uint)(this.m_nNumberOfHMetrics * 4) + (i - (uint)this.m_nNumberOfHMetrics) * 2U);
			return longHorMetric;
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x001021A8 File Offset: 0x001011A8
		public Table_hmtx.longHorMetric GetOrMakeHMetric(uint i, OTFont fontOwner)
		{
			for (;;)
			{
				Table_hmtx.longHorMetric longHorMetric = null;
				this.m_nGlyphsInTheFont = fontOwner.GetMaxpNumGlyphs();
				this.m_nNumberOfHMetrics = this.GetNumberOfHMetrics(fontOwner);
				uint numLeftSideBearingEntries = this.GetNumLeftSideBearingEntries(fontOwner);
				uint num = (uint)(this.m_nNumberOfHMetrics * 4) + numLeftSideBearingEntries * 2U;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return longHorMetric;
					case 1:
						if (true)
						{
						}
						if (num == base.GetLength())
						{
							num2 = 4;
							continue;
						}
						return longHorMetric;
					case 2:
						goto IL_0065;
					case 3:
						goto IL_0054;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0054;
						default:
							if (false)
							{
							}
							longHorMetric = this.GetOrMakeHMetric(i);
							num2 = 0;
							continue;
						}
						break;
					}
					break;
					IL_0054:
					if (i >= (uint)this.m_nGlyphsInTheFont)
					{
						num2 = 2;
					}
					else
					{
						num2 = 1;
					}
				}
			}
			IL_0065:
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x0600142F RID: 5167 RVA: 0x00102284 File Offset: 0x00101284
		public bool IsMonospace(OTFont fontOwner)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					uint numberOfHMetrics = (uint)this.GetNumberOfHMetrics(fontOwner);
					int num = 4;
					for (;;)
					{
						uint num2;
						ushort num4;
						switch (num)
						{
						case 0:
						{
							uint num3;
							num2 = num3 + 1U;
							if (true)
							{
							}
							num = 6;
							continue;
						}
						case 1:
							num = 17;
							continue;
						case 2:
						{
							if (num2 >= numberOfHMetrics)
							{
								num = 15;
								continue;
							}
							ushort advanceWidth = this.GetHMetric(num2, fontOwner).advanceWidth;
							num = 13;
							continue;
						}
						case 3:
							goto IL_01CB;
						case 4:
							if (numberOfHMetrics > 2U)
							{
								num = 7;
								continue;
							}
							return true;
						case 5:
							goto IL_0159;
						case 6:
							goto IL_0159;
						case 7:
						{
							num4 = 0;
							uint num3 = 1U;
							uint num5 = num3;
							num = 14;
							continue;
						}
						case 8:
							return false;
						case 9:
						{
							if (num4 != 0)
							{
								num = 10;
								continue;
							}
							uint num5;
							num5 += 1U;
							num = 12;
							continue;
						}
						case 10:
						{
							uint num5;
							uint num3 = num5;
							num = 18;
							continue;
						}
						case 11:
						{
							uint num5;
							if (num5 >= numberOfHMetrics)
							{
								num = 3;
								continue;
							}
							num4 = this.GetHMetric(num5, fontOwner).advanceWidth;
							num = 9;
							continue;
						}
						case 12:
							goto IL_0194;
						case 13:
						{
							ushort advanceWidth;
							if (advanceWidth != 0)
							{
								num = 1;
								continue;
							}
							goto IL_00E6;
						}
						case 14:
							goto IL_0194;
						case 15:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01D7;
							default:
								goto IL_018C;
							}
							break;
						case 16:
							goto IL_01D7;
						case 17:
						{
							ushort advanceWidth;
							if (advanceWidth != num4)
							{
								num = 8;
								continue;
							}
							goto IL_00E6;
						}
						case 18:
							goto IL_01CB;
						}
						break;
						IL_00E6:
						num2 += 1U;
						num = 5;
						continue;
						IL_0159:
						num = 2;
						continue;
						IL_0194:
						num = 11;
						continue;
						IL_01CB:
						num = 16;
						continue;
						IL_01D7:
						if (num4 == 0)
						{
							return true;
						}
						num = 0;
					}
				}
				return false;
				IL_018C:
				if (false)
				{
				}
				return true;
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06001430 RID: 5168 RVA: 0x00102490 File Offset: 0x00101490
		// (set) Token: 0x06001431 RID: 5169 RVA: 0x001024D4 File Offset: 0x001014D4
		public Table_hhea hheaTable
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
				return this.m_hheaTable;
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
				this.m_hheaTable = value;
				this.m_nNumberOfHMetrics = this.m_hheaTable.numberOfHMetrics;
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06001432 RID: 5170 RVA: 0x00102528 File Offset: 0x00101528
		// (set) Token: 0x06001433 RID: 5171 RVA: 0x0010256C File Offset: 0x0010156C
		public ushort numOfGlyphsInTheFont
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
				return this.m_nGlyphsInTheFont;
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
				this.m_nGlyphsInTheFont = value;
			}
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06001434 RID: 5172 RVA: 0x001025B0 File Offset: 0x001015B0
		public ushort numOfHMetrics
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
				return this.m_nNumberOfHMetrics;
			}
		}

		// Token: 0x040013EA RID: 5098
		protected Table_hhea m_hheaTable;

		// Token: 0x040013EB RID: 5099
		protected ushort m_nGlyphsInTheFont;

		// Token: 0x040013EC RID: 5100
		protected ushort m_nNumberOfHMetrics;

		// Token: 0x02000356 RID: 854
		public enum FieldOffsets
		{

		}

		// Token: 0x02000357 RID: 855
		public class hmtx_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06001435 RID: 5173 RVA: 0x001025F4 File Offset: 0x001015F4
			public hmtx_cache(Table_hmtx OwnerTable)
			{
				this.m_hheaTable = OwnerTable.hheaTable;
				this.m_nGlyphsInTheFont = OwnerTable.numOfGlyphsInTheFont;
				this.m_nNumberOfHMetrics = OwnerTable.numOfHMetrics;
				this.m_longHorMetric = new ArrayList((int)this.m_nGlyphsInTheFont);
				for (ushort num = 0; num < this.m_nGlyphsInTheFont; num += 1)
				{
					this.m_longHorMetric.Add(OwnerTable.GetOrMakeHMetric((uint)num));
				}
			}

			// Token: 0x06001436 RID: 5174 RVA: 0x00102668 File Offset: 0x00101668
			public bool addLongHorMetric(ushort nIndex, short nLeftSideBearing)
			{
				int num = 11;
				if (nIndex < this.m_nNumberOfHMetrics)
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
						throw new ArgumentOutOfRangeException(PdfNamedAction.b("쮈\ue48a歷\ue78e놐\udf92\uf094\uf196\ued98좚\uf49cﮞ쒠\ue1a2삤욦\udba8슪쎬좮醰튲\udbb4펶馸諸\ud9bc즾ꃀ귂ꛄꋆ黈ꋊ꧌믎말\uf3d2듔ꗖ볘ﯚ꿜뫞郠離賤闦賨迪췬觮黰臲헴菶釸鋺軼\udffe搀洂焄甆瀈┊", num));
					}
				}
				return this.addToLongHorMetric(nIndex, 0, nLeftSideBearing);
			}

			// Token: 0x06001437 RID: 5175 RVA: 0x001026D4 File Offset: 0x001016D4
			public bool addLongHorMetric(ushort nIndex, ushort nAdvanceWidth, short nLeftSideBearing)
			{
				int num = 1;
				if (nIndex > this.m_nNumberOfHMetrics)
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
						throw new ArgumentOutOfRangeException(PdfNamedAction.b("ま\uef80\uef82ﲄꞆ얈\uee8a\ueb8cﮎ슐朗\uf194\uf296\udb98ﺚﲜ\ued9e좠춢스螦쪨쪪쎬辮펰횲閴쒶\udcb8쾺鎼", num));
					}
				}
				return this.addToLongHorMetric(nIndex, nAdvanceWidth, nLeftSideBearing);
			}

			// Token: 0x06001438 RID: 5176 RVA: 0x00102740 File Offset: 0x00101740
			protected bool addToLongHorMetric(ushort nIndex, ushort nAdvanceWidth, short nLeftSideBearing)
			{
				int num = 11;
				switch (0)
				{
				default:
				{
					bool flag;
					for (;;)
					{
						flag = true;
						int num2;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00B5:
							if (nIndex != this.m_nNumberOfHMetrics)
							{
								goto IL_0150;
							}
							num2 = 1;
							break;
						default:
							if (false)
							{
							}
							num2 = 4;
							break;
						}
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_008A;
							case 1:
								num2 = 7;
								continue;
							case 2:
								goto IL_00E5;
							case 3:
								goto IL_0120;
							case 4:
								if (nIndex >= this.m_nGlyphsInTheFont)
								{
									num2 = 0;
									continue;
								}
								num2 = 8;
								continue;
							case 5:
								num2 = 6;
								continue;
							case 6:
								goto IL_00B5;
							case 7:
								if (nAdvanceWidth != 0)
								{
									num2 = 2;
									continue;
								}
								goto IL_0150;
							case 8:
								if (nIndex >= this.m_nNumberOfHMetrics)
								{
									num2 = 5;
									continue;
								}
								goto IL_00E5;
							}
							break;
							IL_00E5:
							this.m_nNumberOfHMetrics += 1;
							Table_hhea.hhea_cache hhea_cache = (Table_hhea.hhea_cache)this.m_hheaTable.GetCache();
							hhea_cache.numberOfHMetrics += 1;
							num2 = 3;
						}
					}
					IL_008A:
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("\udd88力\ue48c\uea8e\uf590뎒\ue194\uf896릘漢列ﮞ膠슢薤\uf1a6첨\ud9aa\ud9ac욮튰튲\ud9b4鞶\uf4b8\udaba즼춾\ua8c0ꃂ\ue5c4돆ꛈ\uebca곌\uefceꇐ볒ꛔ뻖귘닚닜뇞쇠蓢韤苦裨鿪裬鷮퇰蟲鷴零韸\udbfa觼韾搀⌂欄爆搈椊栌紎ㄐ簒猔㜖帘眚搜漞䤠倢Ԥదनᨪ\u032c", num));
					IL_0120:
					if (true)
					{
					}
					IL_0150:
					this.m_nGlyphsInTheFont += 1;
					Table_hmtx.longHorMetric longHorMetric = new Table_hmtx.longHorMetric
					{
						advanceWidth = nAdvanceWidth,
						lsb = nLeftSideBearing
					};
					this.m_longHorMetric.Insert((int)nIndex, longHorMetric);
					this.m_bDirty = true;
					return flag;
				}
				}
			}

			// Token: 0x06001439 RID: 5177 RVA: 0x001028D8 File Offset: 0x001018D8
			public override OpenTypeTable GenerateTable()
			{
				int num = 10;
				MBOBuffer mbobuffer;
				for (;;)
				{
					mbobuffer = new MBOBuffer((uint)(this.m_nNumberOfHMetrics * 4 + (this.m_nGlyphsInTheFont - this.m_nNumberOfHMetrics) * 2));
					ushort num2 = 0;
					int num3 = 5;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (true)
							{
							}
							goto IL_005B;
						case 1:
							goto IL_005B;
						case 2:
							if (num2 >= this.m_nGlyphsInTheFont)
							{
								num3 = 6;
								continue;
							}
							num3 = 3;
							continue;
						case 3:
							if (num2 < this.m_nNumberOfHMetrics)
							{
								num3 = 4;
								continue;
							}
							mbobuffer.SetShort(((Table_hmtx.longHorMetric)this.m_longHorMetric[(int)num2]).lsb, (uint)((this.m_nNumberOfHMetrics - 1) * 4 + num2 * 2));
							num3 = 1;
							continue;
						case 4:
							goto IL_00E6;
						case 5:
							goto IL_00C2;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00E6;
							default:
								goto IL_0154;
							}
							break;
						case 7:
							goto IL_00C2;
						}
						break;
						IL_005B:
						num2 += 1;
						num3 = 7;
						continue;
						IL_00C2:
						num3 = 2;
						continue;
						IL_00E6:
						mbobuffer.SetUshort(((Table_hmtx.longHorMetric)this.m_longHorMetric[(int)num2]).advanceWidth, (uint)(num2 * 4));
						mbobuffer.SetShort(((Table_hmtx.longHorMetric)this.m_longHorMetric[(int)num2]).lsb, (uint)(num2 * 4 + 2));
						num3 = 0;
					}
				}
				IL_0154:
				if (false)
				{
				}
				return new Table_hmtx(PdfNamedAction.b("\ue087\ue789\uf88b\uf68d", num), mbobuffer);
			}

			// Token: 0x0600143A RID: 5178 RVA: 0x00102A64 File Offset: 0x00101A64
			public Table_hmtx.longHorMetric GetOrMakeHMetric(ushort nIndex)
			{
				int num = 10;
				Table_hmtx.longHorMetric longHorMetric;
				for (;;)
				{
					longHorMetric = new Table_hmtx.longHorMetric();
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_009F;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0094;
							default:
								goto IL_00BF;
							}
							break;
						case 2:
							if (nIndex >= this.m_nNumberOfHMetrics)
							{
								goto IL_0094;
							}
							goto IL_00D9;
						case 3:
							if (nIndex >= this.m_nGlyphsInTheFont)
							{
								num2 = 1;
								continue;
							}
							num2 = 2;
							continue;
						}
						break;
						IL_0094:
						num2 = 0;
					}
				}
				IL_009F:
				if (true)
				{
				}
				longHorMetric.advanceWidth = ((Table_hmtx.longHorMetric)this.m_longHorMetric[(int)(this.m_nNumberOfHMetrics - 1)]).advanceWidth;
				longHorMetric.lsb = ((Table_hmtx.longHorMetric)this.m_longHorMetric[(int)nIndex]).lsb;
				return longHorMetric;
				IL_00BF:
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\udc87\uf889\ue58b\ueb8d\uf48f늑\ue093秊뢗ﮙﾛﶝ얟톡힣蚥즧誩\ue4ab솭슯\udbb1캳隵\uf5b7\udbb9좻첽\ua9bfꇁ\ue4c3닅ꃇꯉ룋\ueecd듏뷑뇓ꗕ\uf8d7듙돛ꫝ샟蟡鳣迥鯧黩싫", num));
				IL_00D9:
				longHorMetric.advanceWidth = ((Table_hmtx.longHorMetric)this.m_longHorMetric[(int)nIndex]).advanceWidth;
				longHorMetric.lsb = ((Table_hmtx.longHorMetric)this.m_longHorMetric[(int)nIndex]).lsb;
				return longHorMetric;
			}

			// Token: 0x0600143B RID: 5179 RVA: 0x00102B90 File Offset: 0x00101B90
			public bool removeLongHorMetric(ushort nIndex)
			{
				int num = 1;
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
							if (nIndex < this.m_nNumberOfHMetrics)
							{
								num2 = 4;
								continue;
							}
							goto IL_00E3;
						case 1:
							goto IL_0052;
						case 2:
							goto IL_00AA;
						case 3:
							if (nIndex >= this.m_nGlyphsInTheFont)
							{
								if (true)
								{
								}
								num2 = 1;
								continue;
							}
							num2 = 0;
							continue;
						case 4:
						{
							this.m_nNumberOfHMetrics -= 1;
							Table_hhea.hhea_cache hhea_cache = (Table_hhea.hhea_cache)this.m_hheaTable.GetCache();
							hhea_cache.numberOfHMetrics -= 1;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								num2 = 2;
								continue;
							}
							break;
						}
						}
						break;
					}
				}
				IL_0052:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("⭾\uf380\uea82\ue084\ue386ꦈﾊ\ue28c꾎\ue390\uf692\uf894\uf896\uef98ﺚ붜ﺞ膠\uf5a2삤햦\udda8슪캬캮\uddb0鎲\uf8b4횶춸즺풼\udcbe\ue1c0럂귄ꛆ뷈\uebca꧌ꛎ뗐\uf3d2믔룖귘ﯚ룜\ua7de裠郢釤짦", num));
				IL_00AA:
				IL_00E3:
				this.m_nGlyphsInTheFont -= 1;
				this.m_longHorMetric.RemoveAt((int)nIndex);
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x0600143C RID: 5180 RVA: 0x00102CA4 File Offset: 0x00101CA4
			public bool setLongHorMetric(ushort nIndex, short nLeftSideBearing)
			{
				int num = 16;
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
								goto IL_006D;
							default:
								goto IL_008D;
							}
							break;
						case 1:
							if (nIndex >= this.m_nGlyphsInTheFont)
							{
								goto IL_006D;
							}
							goto IL_00A9;
						case 2:
							if (true)
							{
							}
							if (nIndex < this.m_nNumberOfHMetrics)
							{
								num2 = 0;
								continue;
							}
							num2 = 1;
							continue;
						case 3:
							goto IL_0075;
						}
						break;
						IL_006D:
						num2 = 3;
					}
				}
				IL_0075:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uda8d\ue28fﮑ\uf193\uf295뢗\uee99\uf39b뺝솟송잣쎥\udba7\ud9a9貫쾭邯缾\udbb3쒵톷삹鲻\uf3bdꆿ뛁뛃꿅ꯇ\ueac9룋ꛍ뇏ꛑ\uf4d3닕럗뿙꿛ﻝ軟跡郣웥跧鋩藫鷭蓯\udcf1", num));
				IL_008D:
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("욍ﾏ\ue091ﶓ\uec95뢗힙ﶛ\uea9d튟쮡잣蚥\udaa7쾩\uddab\udbad\ud9af삱톳억颷\ud8b9펻쪽\ua8bf\ue2c1裃ꏅ껇뻉鿋ꟍ듏럑雓돕맗꣙뗛냝蟟싡藣裥賧쫩귫諭蛯鏱髳闵鷷극闻髽瓿樁", num));
				IL_00A9:
				((Table_hmtx.longHorMetric)this.m_longHorMetric[(int)nIndex]).lsb = nLeftSideBearing;
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x0600143D RID: 5181 RVA: 0x00102D84 File Offset: 0x00101D84
			public bool setLongHorMetric(ushort nIndex, ushort nAdvanceWidth, short nLeftSideBearing)
			{
				int num = 7;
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
							if (nIndex >= this.m_nGlyphsInTheFont)
							{
								goto IL_0065;
							}
							goto IL_00A9;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0065;
							default:
								goto IL_008D;
							}
							break;
						case 2:
							if (nIndex >= this.m_nNumberOfHMetrics)
							{
								num2 = 1;
								continue;
							}
							num2 = 0;
							continue;
						case 3:
							goto IL_0075;
						}
						break;
						IL_0065:
						if (true)
						{
						}
						num2 = 3;
					}
				}
				IL_0075:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("톄\uf586\ue088\uee8a\ue98c꾎\ue590ﲒ떔\uf696滛\uf89a\uf89c\uec9e튠莢쒤螦\ue1a8쒪\udfac욮쮰鎲\uf8b4횶춸즺풼\udcbe\ue1c0럂귄ꛆ뷈\uebca꧌ꃎ듐ꃒ\uf5d4맖뛘꿚\ufddc뫞駠諢雤鏦쟨", num));
				IL_008D:
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("톄\uef86\uec88ꮊ얌\ue08e\ue390朗\uef94랖풘漢\ue99c\ued9e좠삢薤\udea6욨\udeaa\udfac辮얰솲체\udeb6ힸ\udcba鶼쮾껀\ue3c2뛄ꋆ뷈\uebca뿌\uaaceꃐꛒ볔ꗖ볘\ua8da\ufddc냞迠迢鳤쟦ꗨ軪诬鯮ꋰ髲釴鋶미黺鳼跾栀洂戄⤆", num));
				IL_00A9:
				((Table_hmtx.longHorMetric)this.m_longHorMetric[(int)nIndex]).advanceWidth = nAdvanceWidth;
				((Table_hmtx.longHorMetric)this.m_longHorMetric[(int)nIndex]).lsb = nLeftSideBearing;
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x040013EE RID: 5102
			private float \u25D9\u00AB\u008B\u007F;

			// Token: 0x040013EF RID: 5103
			protected Table_hhea m_hheaTable;

			// Token: 0x040013F0 RID: 5104
			protected ArrayList m_longHorMetric;

			// Token: 0x040013F1 RID: 5105
			private int \u25D9\u0083\u00AD\u0087;

			// Token: 0x040013F2 RID: 5106
			private bool[] \u2460\u00AD\u0091\u008A;

			// Token: 0x040013F3 RID: 5107
			protected ushort m_nGlyphsInTheFont;

			// Token: 0x040013F4 RID: 5108
			protected ushort m_nNumberOfHMetrics;
		}

		// Token: 0x02000358 RID: 856
		public class longHorMetric
		{
			// Token: 0x040013F5 RID: 5109
			private long \u25D8\u009F\u008D\u00AC;

			// Token: 0x040013F6 RID: 5110
			private bool \u25D8\u008E\u008E\u0084;

			// Token: 0x040013F7 RID: 5111
			private float[] \u2593\u00A3\u0081\u0088;

			// Token: 0x040013F8 RID: 5112
			public ushort advanceWidth;

			// Token: 0x040013F9 RID: 5113
			private bool \u2593\u00AC\u008D\u008C;

			// Token: 0x040013FA RID: 5114
			public short lsb;
		}
	}
}
