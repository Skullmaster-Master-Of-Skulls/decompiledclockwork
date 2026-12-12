using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000250 RID: 592
	public class Table_vmtx : OpenTypeTable
	{
		// Token: 0x06000F86 RID: 3974 RVA: 0x000DF348 File Offset: 0x000DE348
		public Table_vmtx(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
			this.m_nLongVerMetrics = 0;
			this.m_nGlyphsInTheFont = 0;
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x000DF36C File Offset: 0x000DE36C
		public Table_vmtx(OTTag tag, MBOBuffer buf, Table_vhea vheaTable, ushort nGlyphsInTheFont)
			: base(tag, buf)
		{
			this.m_vheaTable = vheaTable;
			this.m_nGlyphsInTheFont = nGlyphsInTheFont;
			this.m_nLongVerMetrics = this.m_vheaTable.numOfLongVerMetrics;
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x000DF3A4 File Offset: 0x000DE3A4
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.m_cache = new Table_vmtx.vmtx_cache(this);
					num = 1;
					continue;
				case 1:
					goto IL_0070;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0070;
					}
					if (false)
					{
					}
					if (true)
					{
					}
					break;
				}
				if (this.m_cache != null)
				{
					break;
				}
				num = 0;
			}
			IL_0070:
			return this.m_cache;
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x000DF42C File Offset: 0x000DE42C
		protected uint GetNumOfLongVerMetrics(OTFont fontOwner)
		{
			int num = 17;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_007A;
				case 2:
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
						Table_vhea table_vhea;
						this.m_nLongVerMetrics = table_vhea.numOfLongVerMetrics;
						num2 = 0;
						continue;
					}
					}
					break;
				case 3:
				{
					Table_vhea table_vhea;
					if (table_vhea != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_00C0;
				}
				case 4:
				{
					if (true)
					{
					}
					Table_vhea table_vhea = (Table_vhea)fontOwner.GetTable(PdfNamedAction.b("年戀\uf692\uf494", num));
					num2 = 3;
					continue;
				}
				}
				if (this.m_nLongVerMetrics != 0)
				{
					break;
				}
				num2 = 4;
			}
			IL_007A:
			IL_00C0:
			return (uint)this.m_nLongVerMetrics;
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x000DF500 File Offset: 0x000DE500
		public Table_vmtx.vMetric GetVMetric(uint i)
		{
			int num = 19;
			Table_vmtx.vMetric vMetric;
			for (;;)
			{
				vMetric = new Table_vmtx.vMetric();
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (i >= (uint)this.m_nGlyphsInTheFont)
						{
							num2 = 5;
							continue;
						}
						num2 = 4;
						continue;
					case 1:
						if (this.m_nGlyphsInTheFont == 0)
						{
							num2 = 2;
							continue;
						}
						if (true)
						{
						}
						num2 = 0;
						continue;
					case 2:
						goto IL_004A;
					case 3:
						goto IL_0084;
					case 4:
						if (i >= (uint)this.m_nLongVerMetrics)
						{
							goto IL_0102;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008C;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 5:
						goto IL_0100;
					}
					break;
				}
			}
			IL_004A:
			goto IL_008C;
			IL_0084:
			vMetric.advanceHeight = this.m_bufTable.GetUshort(i * 4U);
			vMetric.topSideBearing = this.m_bufTable.GetShort(i * 4U + 2U);
			return vMetric;
			IL_008C:
			throw new ArgumentException(PdfNamedAction.b("\udf90\ue692\uf894\uf596ﲘ\ue99a붜\uf09e잠莢\ue2a4쮦킨\udbaa얬\udcae醰\udbb2풴쒶馸햺튼쮾\ue1c0ꇂꃄꋆꟈ\uebca뻌\uaaceꗐ\ufdd2", num));
			IL_0100:
			throw new ArgumentOutOfRangeException();
			IL_0102:
			vMetric.advanceHeight = this.m_bufTable.GetUshort((uint)((this.m_nLongVerMetrics - 1) * 4));
			vMetric.topSideBearing = this.m_bufTable.GetShort((uint)(this.m_nLongVerMetrics * 4) + (i - (uint)this.m_nLongVerMetrics) * 2U);
			return vMetric;
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x000DF650 File Offset: 0x000DE650
		public Table_vmtx.vMetric GetVMetric(uint i, OTFont fontOwner)
		{
			for (;;)
			{
				new Table_vmtx.vMetric();
				this.m_nLongVerMetrics = (ushort)this.GetNumOfLongVerMetrics(fontOwner);
				this.m_nGlyphsInTheFont = fontOwner.GetMaxpNumGlyphs();
				if (i >= (uint)this.m_nGlyphsInTheFont)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0051;
				}
			}
			throw new ArgumentOutOfRangeException();
			IL_0051:
			if (true)
			{
			}
			if (false)
			{
			}
			return this.GetVMetric(i);
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06000F8C RID: 3980 RVA: 0x000DF6C4 File Offset: 0x000DE6C4
		// (set) Token: 0x06000F8D RID: 3981 RVA: 0x000DF708 File Offset: 0x000DE708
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

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06000F8E RID: 3982 RVA: 0x000DF74C File Offset: 0x000DE74C
		public ushort numOfLongVerMetrics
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
				return this.m_nLongVerMetrics;
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06000F8F RID: 3983 RVA: 0x000DF790 File Offset: 0x000DE790
		// (set) Token: 0x06000F90 RID: 3984 RVA: 0x000DF7D4 File Offset: 0x000DE7D4
		public Table_vhea vheaTable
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
				return this.m_vheaTable;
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
				this.m_vheaTable = value;
				this.m_nLongVerMetrics = this.m_vheaTable.numOfLongVerMetrics;
			}
		}

		// Token: 0x04001004 RID: 4100
		protected ushort m_nGlyphsInTheFont;

		// Token: 0x04001005 RID: 4101
		protected ushort m_nLongVerMetrics;

		// Token: 0x04001006 RID: 4102
		protected Table_vhea m_vheaTable;

		// Token: 0x02000251 RID: 593
		public class vMetric
		{
			// Token: 0x04001007 RID: 4103
			private float \u2609\u008D\u00AF\u00B0;

			// Token: 0x04001008 RID: 4104
			private byte[] \u25D9\u008A\u0091\u009C;

			// Token: 0x04001009 RID: 4105
			public ushort advanceHeight;

			// Token: 0x0400100A RID: 4106
			private byte[] \u2609\u0099\u0093\u0096;

			// Token: 0x0400100B RID: 4107
			public short topSideBearing;
		}

		// Token: 0x02000252 RID: 594
		public class vmtx_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06000F92 RID: 3986 RVA: 0x000DF83C File Offset: 0x000DE83C
			public vmtx_cache(Table_vmtx OwnerTable)
			{
				this.m_vheaTable = OwnerTable.vheaTable;
				this.m_nGlyphsInTheFont = OwnerTable.numOfGlyphsInTheFont;
				this.m_nLongVerMetrics = OwnerTable.numOfLongVerMetrics;
				this.m_vMetric = new ArrayList((int)this.m_nGlyphsInTheFont);
				for (ushort num = 0; num < this.m_nGlyphsInTheFont; num += 1)
				{
					this.m_vMetric.Add(OwnerTable.GetVMetric((uint)num));
				}
			}

			// Token: 0x06000F93 RID: 3987 RVA: 0x000DF8B0 File Offset: 0x000DE8B0
			protected bool addToVerticalMetric(ushort nIndex, ushort nAdvanceHeight, short nTopSideBearing)
			{
				int num = 3;
				switch (0)
				{
				default:
				{
					bool flag;
					for (;;)
					{
						flag = true;
						int num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (true)
								{
								}
								num2 = 7;
								continue;
							case 1:
								if (nIndex <= this.m_nGlyphsInTheFont)
								{
									num2 = 0;
									continue;
								}
								goto IL_0172;
							case 2:
								num2 = 3;
								continue;
							case 3:
								if (nAdvanceHeight != 0)
								{
									goto IL_00C4;
								}
								goto IL_0111;
							case 4:
								goto IL_0078;
							case 5:
								num2 = 6;
								continue;
							case 6:
								if (nIndex == this.m_nLongVerMetrics)
								{
									num2 = 2;
									continue;
								}
								goto IL_0111;
							case 7:
								if (nIndex < this.m_nLongVerMetrics)
								{
									goto IL_0078;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00C4;
								default:
									if (false)
									{
									}
									num2 = 5;
									continue;
								}
								break;
							case 8:
								goto IL_00B3;
							}
							break;
							IL_0078:
							this.m_nLongVerMetrics += 1;
							Table_vhea.vhea_cache vhea_cache = (Table_vhea.vhea_cache)this.m_vheaTable.GetCache();
							vhea_cache.numOfLongVerMetrics += 1;
							num2 = 8;
							continue;
							IL_00C4:
							num2 = 4;
						}
					}
					IL_00B3:
					IL_0111:
					this.m_nGlyphsInTheFont += 1;
					Table_vmtx.vMetric vMetric = new Table_vmtx.vMetric
					{
						advanceHeight = nAdvanceHeight,
						topSideBearing = nTopSideBearing
					};
					this.m_vMetric.Insert((int)nIndex, vMetric);
					this.m_bDirty = true;
					return flag;
					IL_0172:
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("햀\uf182\uec84\ue286\ued88ꮊ歷\ue08e놐\uf292\uf194\uf396릘漢붜즞쒠톢톤캦쪨쪪솬辮ﲰ튲솴얶킸\ud8ba鶼쮾껀\ue3c2꓄\ue7c6마\ua4ca뻌ꛎꗐ뫒뫔맖律볚꿜뫞胠韢胤闦짨鿪藬軮鿰폲致鿶鳸\udbfa鏼諾氀愂怄甆⤈搊欌⼎嘐缒气朖焘栚㴜㐞Ġሢତ", num));
				}
				}
			}

			// Token: 0x06000F94 RID: 3988 RVA: 0x000DFA44 File Offset: 0x000DEA44
			public bool addVerticalMetric(ushort nIndex, short nTopSideBearing)
			{
				int num = 9;
				if (nIndex >= this.m_nLongVerMetrics)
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
						if (false)
						{
						}
						return this.addToVerticalMetric(nIndex, 0, nTopSideBearing);
					}
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("펆ﮈ\ue28a\ue88c\ueb8e놐\ue792杖랖\uf898ﾚ列뾞삠莢횤캦잨첪솬쪮醰얲풴얶킸\udaba\udfbc펾꓀\ue3c2鏄ꋆ믈뿊\ua4cc곎냐뿒\uf5d4髖룘꿚꿜뛞苠쏢蓤闦鯨諪铬쿮藰鳲헴零\ud9f8鿺鋼諾挀漂怄✆栈礊缌渎栐㌒攔砖樘爚検瘞丠䴢ତ", num));
			}

			// Token: 0x06000F95 RID: 3989 RVA: 0x000DFAB0 File Offset: 0x000DEAB0
			public bool addVerticalMetric(ushort nIndex, ushort nAdvanceHeight, short nTopSideBearing)
			{
				int num = 4;
				if (nIndex <= this.m_nLongVerMetrics)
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
						return this.addToVerticalMetric(nIndex, nAdvanceHeight, nTopSideBearing);
					}
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("횁\uf683\uef85\ued87\uee89겋揄ﾏ늑\uf593\uf295ﲗ몙ﶛ뺝쒟춡톣쒥쒧쾩貫\ud8ad톯삱\uddb3ힵ\udab7횹\ud9bb麽隿ꟁ뛃닅ꇇ꧉귋ꋍ\uf0cf鿑뗓ꋕ\uaad7동뿛ﻝ臟郡難蟥釧쫩飫臭탯鏱퓳藵釷铹鯻鋽旿∁攃琅稇欉甋⸍怏紑朓缕気猙猛瀝ฟ", num));
			}

			// Token: 0x06000F96 RID: 3990 RVA: 0x000DFB1C File Offset: 0x000DEB1C
			public override OpenTypeTable GenerateTable()
			{
				int num = 10;
				MBOBuffer mbobuffer;
				for (;;)
				{
					IL_0031:
					mbobuffer = new MBOBuffer((uint)(this.m_nLongVerMetrics * 4 + (this.m_nGlyphsInTheFont - this.m_nLongVerMetrics) * 2));
					ushort num2 = 0;
					for (;;)
					{
						IL_0051:
						int num3 = 7;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								goto IL_00CC;
							case 1:
								goto IL_010A;
							case 2:
								mbobuffer.SetUshort(((Table_vmtx.vMetric)this.m_vMetric[(int)num2]).advanceHeight, (uint)(num2 * 4));
								mbobuffer.SetShort(((Table_vmtx.vMetric)this.m_vMetric[(int)num2]).topSideBearing, (uint)(num2 * 4 + 2));
								num3 = 4;
								continue;
							case 3:
								goto IL_005B;
							case 4:
								goto IL_005B;
							case 5:
								if (num2 < this.m_nLongVerMetrics)
								{
									num3 = 2;
									continue;
								}
								mbobuffer.SetShort(((Table_vmtx.vMetric)this.m_vMetric[(int)num2]).topSideBearing, (uint)((this.m_nLongVerMetrics - 1) * 4 + num2 * 2));
								num3 = 3;
								continue;
							case 6:
								if (num2 < this.m_nGlyphsInTheFont)
								{
									num3 = 5;
									continue;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0051;
								default:
									if (false)
									{
									}
									num3 = 1;
									continue;
								}
								break;
							case 7:
								goto IL_00CC;
							}
							goto IL_0031;
							IL_005B:
							num2 += 1;
							num3 = 0;
							continue;
							IL_00CC:
							num3 = 6;
						}
					}
				}
				IL_010A:
				if (true)
				{
				}
				return new Table_vmtx(PdfNamedAction.b("ﺇ\ue789\uf88b\uf68d", num), mbobuffer);
			}

			// Token: 0x06000F97 RID: 3991 RVA: 0x000DFCA8 File Offset: 0x000DECA8
			public Table_vmtx.vMetric getVMetric(ushort nIndex)
			{
				int num = 10;
				Table_vmtx.vMetric vMetric;
				for (;;)
				{
					vMetric = new Table_vmtx.vMetric();
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_004A;
						case 1:
							goto IL_00D3;
						case 2:
							if (nIndex >= this.m_nLongVerMetrics)
							{
								num2 = 1;
								continue;
							}
							goto IL_00EC;
						case 3:
							if (nIndex >= this.m_nGlyphsInTheFont)
							{
								num2 = 0;
								continue;
							}
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					}
				}
				for (;;)
				{
					IL_00D3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0065;
					}
				}
				IL_0065:
				if (false)
				{
				}
				vMetric.advanceHeight = ((Table_vmtx.vMetric)this.m_vMetric[(int)(this.m_nLongVerMetrics - 1)]).advanceHeight;
				vMetric.topSideBearing = ((Table_vmtx.vMetric)this.m_vMetric[(int)nIndex]).topSideBearing;
				return vMetric;
				IL_004A:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\udc87\uf889\ue58b\ueb8d\uf48f늑\ue093秊뢗ﮙﾛﶝ얟톡힣蚥즧誩磌쮭슯욱\uddb3햵\ud9b7횹鲻\uf3bdꆿ뛁뛃꿅ꯇ\ueac9룋ꛍ뇏ꛑ\uf4d3닕뇗뻙ﳛ냝迟雡쓣菥郧菩鿫髭\udeef", num));
				IL_00EC:
				vMetric.advanceHeight = ((Table_vmtx.vMetric)this.m_vMetric[(int)nIndex]).advanceHeight;
				vMetric.topSideBearing = ((Table_vmtx.vMetric)this.m_vMetric[(int)nIndex]).topSideBearing;
				return vMetric;
			}

			// Token: 0x06000F98 RID: 3992 RVA: 0x000DFDDC File Offset: 0x000DEDDC
			public bool removeVerticalMetric(ushort nIndex)
			{
				int num = 11;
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
							goto IL_0071;
						case 1:
							num2 = 4;
							continue;
						case 2:
							goto IL_00AB;
						case 3:
							if (nIndex < this.m_nGlyphsInTheFont)
							{
								if (true)
								{
								}
								num2 = 1;
								continue;
							}
							goto IL_00ED;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0071;
							default:
								if (false)
								{
								}
								if (nIndex < this.m_nLongVerMetrics)
								{
									num2 = 0;
									continue;
								}
								goto IL_004D;
							}
							break;
						}
						break;
						IL_0071:
						this.m_nLongVerMetrics -= 1;
						Table_vhea.vhea_cache vhea_cache = (Table_vhea.vhea_cache)this.m_vheaTable.GetCache();
						vhea_cache.numOfLongVerMetrics -= 1;
						num2 = 2;
					}
				}
				IL_004D:
				this.m_nGlyphsInTheFont -= 1;
				this.m_vMetric.RemoveAt((int)nIndex);
				this.m_bDirty = true;
				return flag;
				IL_00AB:
				goto IL_004D;
				IL_00ED:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\udd88力\ue48c\uea8e\uf590뎒\ue194\uf896릘\ue99a\uf89c\uf29e캠햢삤螦좨讪ﮬ쪮쎰잲\udcb4풶\ud8b8ힺ鶼\uf2beꃀ럂럄껆\uaac8\uebca만\ua7ce냐\ua7d2\uf5d4돖냘뿚\ufddc뇞軠韢엤苦釨苪黬鯮\udff0", num));
			}

			// Token: 0x06000F99 RID: 3993 RVA: 0x000DFEF8 File Offset: 0x000DEEF8
			public bool setVMetric(ushort nIndex, short nTopSideBearing)
			{
				int num = 18;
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
							if (nIndex >= this.m_nGlyphsInTheFont)
							{
								num2 = 1;
								continue;
							}
							goto IL_00B6;
						case 1:
							goto IL_009E;
						case 2:
							goto IL_004E;
						case 3:
							if (true)
							{
							}
							if (nIndex < this.m_nLongVerMetrics)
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
				for (;;)
				{
					IL_009E:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0066;
					}
				}
				IL_0066:
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("쒏\ue091ﶓ\uf395ﲗ몙\ue89b\uf19d肟쎡잣얥춧\ud9a9\udfab躭톯銱\ue2b3펵쪷캹햻\uddbdꆿ껁\ue4c3诅꧇뻉뻋ꟍ돏\uf2d1ꃓ뻕맗껙ﳛ뫝迟蟡韣웥蛧藩飫컭闯諱鷳藵賷퓹", num));
				IL_004E:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("쒏晴\uf193뚕캗ﾙ\uee9b\uea9d즟송얣쪥袧\ue7a9춫\udaad슯\udbb1ힳ隵솷햹즻첽\ue0bf뛁뛃뿅ꇇ\ua4c9ꯋ\ueecd\ua4cf뷑\uf4d3ꗕ뷗껙ﳛ곝藟鏡釣迥髧迩鿫컭鋯鷱胳黵\ud8f7껹鏻軽叿欁怃挅䨇漉洋簍礏簑猓㘕礗琙砛㸝感䘡刣䜥䘧䤩䤫昭唯嬱匳帵䰷ᐹ", num));
				IL_00B6:
				((Table_vmtx.vMetric)this.m_vMetric[(int)nIndex]).topSideBearing = nTopSideBearing;
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x06000F9A RID: 3994 RVA: 0x000DFFDC File Offset: 0x000DEFDC
			public bool setVMetric(ushort nIndex, ushort nAdvanceHeight, short nTopSideBearing)
			{
				int num = 5;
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
							if (nIndex >= this.m_nGlyphsInTheFont)
							{
								num2 = 1;
								continue;
							}
							goto IL_00B6;
						case 1:
							goto IL_009E;
						case 2:
							goto IL_0046;
						case 3:
							if (nIndex >= this.m_nLongVerMetrics)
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
				for (;;)
				{
					IL_009E:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_005E;
					}
				}
				IL_005E:
				if (false)
				{
				}
				if (true)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("힂\uf784\uee86\uec88\uef8a권ﮎﺐ뎒\uf494\uf496滛ﺚ\uee9c\uec9e膠슢薤\uf1a6첨\ud9aa\ud9ac욮튰튲\ud9b4鞶\uf4b8\udaba즼춾\ua8c0ꃂ\ue5c4돆ꇈ\uaaca만\uefce뗐볒냔ꓖ律뗚닜ꯞ쇠蛢鷤軦髨鿪쏬", num));
				IL_0046:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("힂\ued84\ue286ꦈ\udd8a\ue88cﶎ\ue590朗\uf694\uf696\uf598뮚킜ﺞ햠톢첤쒦覨튪슬\udaae쎰鎲솴얶삸튺펼\ud8be\ue1c0럂\uaac4\ue7c6뫈껊만\uefceꏐ뛒ꓔꋖ냘\ua9da룜곞쇠賢诤详部쯪飬鳮铰胲헴ꏶ雸诺껼雾攀昂䜄戆栈礊搌愎瘐㴒", num));
				IL_00B6:
				((Table_vmtx.vMetric)this.m_vMetric[(int)nIndex]).advanceHeight = nAdvanceHeight;
				((Table_vmtx.vMetric)this.m_vMetric[(int)nIndex]).topSideBearing = nTopSideBearing;
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x17000513 RID: 1299
			// (get) Token: 0x06000F9B RID: 3995 RVA: 0x000E00D8 File Offset: 0x000DF0D8
			public ushort numOfLongVerMetrics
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
					return this.m_nLongVerMetrics;
				}
			}

			// Token: 0x0400100C RID: 4108
			private bool \u2609\u0081\u00A5\u008A;

			// Token: 0x0400100D RID: 4109
			private bool \u25D8\u0084\u008C\u00AC;

			// Token: 0x0400100E RID: 4110
			protected ushort m_nGlyphsInTheFont;

			// Token: 0x0400100F RID: 4111
			private float[] \u2609\u0093\u0093\u0083;

			// Token: 0x04001010 RID: 4112
			private byte[] \u25D9\u0093\u00AE\u009D;

			// Token: 0x04001011 RID: 4113
			protected ushort m_nLongVerMetrics;

			// Token: 0x04001012 RID: 4114
			protected Table_vhea m_vheaTable;

			// Token: 0x04001013 RID: 4115
			protected ArrayList m_vMetric;
		}
	}
}
