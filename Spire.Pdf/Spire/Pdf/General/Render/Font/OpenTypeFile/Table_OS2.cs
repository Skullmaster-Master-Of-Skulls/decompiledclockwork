using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000376 RID: 886
	public class Table_OS2 : OpenTypeTable
	{
		// Token: 0x060014CF RID: 5327 RVA: 0x00106980 File Offset: 0x00105980
		public Table_OS2(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x00106998 File Offset: 0x00105998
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
					this.m_cache = new Table_OS2.OS2_cache(this);
					num = 0;
					continue;
				}
				IL_001C:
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

		// Token: 0x060014D1 RID: 5329 RVA: 0x00106A20 File Offset: 0x00105A20
		public bool isUnicodeRangeBitSet(byte byBit)
		{
			int num = 15;
			bool flag;
			for (;;)
			{
				flag = false;
				int num2 = 12;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0135;
					case 1:
						goto IL_017B;
					case 2:
						num2 = 18;
						continue;
					case 3:
						goto IL_01DA;
					case 4:
						if (((ulong)this.ulUnicodeRange2 & (ulong)(1L << (int)((byBit - 32) & 31))) != 0UL)
						{
							num2 = 17;
							continue;
						}
						return flag;
					case 5:
						if (((ulong)this.ulUnicodeRange1 & (ulong)(1L << (int)(byBit & 31))) != 0UL)
						{
							num2 = 19;
							continue;
						}
						return flag;
					case 6:
						flag = true;
						num2 = 0;
						continue;
					case 7:
						flag = true;
						num2 = 3;
						continue;
					case 8:
						num2 = 4;
						continue;
					case 9:
						if (byBit < 32)
						{
							num2 = 10;
							continue;
						}
						num2 = 14;
						continue;
					case 10:
						num2 = 5;
						continue;
					case 11:
						goto IL_0078;
					case 12:
						if (byBit > 127)
						{
							num2 = 11;
							continue;
						}
						if (true)
						{
						}
						num2 = 9;
						continue;
					case 13:
						goto IL_0113;
					case 14:
						if (byBit < 64)
						{
							num2 = 8;
							continue;
						}
						num2 = 13;
						continue;
					case 15:
						goto IL_022F;
					case 16:
						if (((ulong)this.ulUnicodeRange4 & (ulong)(1L << (int)((byBit - 96) & 31))) == 0UL)
						{
							return flag;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0113;
						default:
							if (false)
							{
							}
							num2 = 6;
							continue;
						}
						break;
					case 17:
						flag = true;
						num2 = 15;
						continue;
					case 18:
						if (((ulong)this.ulUnicodeRange3 & (ulong)(1L << (int)((byBit - 64) & 31))) != 0UL)
						{
							num2 = 7;
							continue;
						}
						return flag;
					case 19:
						flag = true;
						num2 = 1;
						continue;
					}
					break;
					IL_0113:
					if (byBit < 96)
					{
						num2 = 2;
					}
					else
					{
						num2 = 16;
					}
				}
			}
			IL_0078:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\udb8c\uee8e\ufd90朗\uf194랖\udb98\uf29a\ue99c뾞펠욢풤튦첨\ud8aa\ud9ac辮킰솲킴鞶\ud8b8즺\ud8bc龾뗀곂\ue5c4\uf6c6\ufbc8ﳊ", num));
			IL_0135:
			return flag;
			IL_017B:
			return flag;
			IL_01DA:
			return flag;
			IL_022F:
			return flag;
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x060014D2 RID: 5330 RVA: 0x00106C64 File Offset: 0x00105C64
		public byte[] achVendID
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
				byte[] array = new byte[4];
				Buffer.BlockCopy(this.m_bufTable.GetBuffer(), 58, array, 0, 4);
				return array;
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x060014D3 RID: 5331 RVA: 0x00106CBC File Offset: 0x00105CBC
		public ushort fsSelection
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
				return this.m_bufTable.GetUshort(62U);
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x060014D4 RID: 5332 RVA: 0x00106D04 File Offset: 0x00105D04
		public ushort fsType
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
				return this.m_bufTable.GetUshort(8U);
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x060014D5 RID: 5333 RVA: 0x00106D4C File Offset: 0x00105D4C
		public byte panose_byte1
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
				return this.m_bufTable.GetByte(32U);
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x060014D6 RID: 5334 RVA: 0x00106D94 File Offset: 0x00105D94
		public byte panose_byte10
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
				return this.m_bufTable.GetByte(41U);
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x060014D7 RID: 5335 RVA: 0x00106DDC File Offset: 0x00105DDC
		public byte panose_byte2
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
				return this.m_bufTable.GetByte(33U);
			}
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x060014D8 RID: 5336 RVA: 0x00106E24 File Offset: 0x00105E24
		public byte panose_byte3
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
				return this.m_bufTable.GetByte(34U);
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x060014D9 RID: 5337 RVA: 0x00106E6C File Offset: 0x00105E6C
		public byte panose_byte4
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
				return this.m_bufTable.GetByte(35U);
			}
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x060014DA RID: 5338 RVA: 0x00106EB4 File Offset: 0x00105EB4
		public byte panose_byte5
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
				return this.m_bufTable.GetByte(36U);
			}
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x060014DB RID: 5339 RVA: 0x00106EFC File Offset: 0x00105EFC
		public byte panose_byte6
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
				return this.m_bufTable.GetByte(37U);
			}
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x060014DC RID: 5340 RVA: 0x00106F44 File Offset: 0x00105F44
		public byte panose_byte7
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
				return this.m_bufTable.GetByte(38U);
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x060014DD RID: 5341 RVA: 0x00106F8C File Offset: 0x00105F8C
		public byte panose_byte8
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
				return this.m_bufTable.GetByte(39U);
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x060014DE RID: 5342 RVA: 0x00106FD4 File Offset: 0x00105FD4
		public byte panose_byte9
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
				return this.m_bufTable.GetByte(40U);
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x060014DF RID: 5343 RVA: 0x0010701C File Offset: 0x0010601C
		public short sCapHeight
		{
			get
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
					if (this.version < 2)
					{
						throw new InvalidOperationException();
					}
					break;
				}
				return this.m_bufTable.GetShort(88U);
			}
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x060014E0 RID: 5344 RVA: 0x00107078 File Offset: 0x00106078
		public short sFamilyClass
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
				return this.m_bufTable.GetShort(30U);
			}
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x060014E1 RID: 5345 RVA: 0x001070C0 File Offset: 0x001060C0
		public short sTypoAscender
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
				return this.m_bufTable.GetShort(68U);
			}
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x060014E2 RID: 5346 RVA: 0x00107108 File Offset: 0x00106108
		public short sTypoDescender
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
				return this.m_bufTable.GetShort(70U);
			}
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x060014E3 RID: 5347 RVA: 0x00107150 File Offset: 0x00106150
		public short sTypoLineGap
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
				return this.m_bufTable.GetShort(72U);
			}
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x060014E4 RID: 5348 RVA: 0x00107198 File Offset: 0x00106198
		public short sxHeight
		{
			get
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
					if (this.version < 2)
					{
						if (true)
						{
						}
						throw new InvalidOperationException();
					}
					break;
				}
				return this.m_bufTable.GetShort(86U);
			}
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x060014E5 RID: 5349 RVA: 0x001071F4 File Offset: 0x001061F4
		public uint ulCodePageRange1
		{
			get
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
					if (this.version < 1)
					{
						if (true)
						{
						}
						throw new InvalidOperationException();
					}
					break;
				}
				return this.m_bufTable.GetUint(78U);
			}
		}

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x060014E6 RID: 5350 RVA: 0x00107250 File Offset: 0x00106250
		public uint ulCodePageRange2
		{
			get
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
					if (this.version < 1)
					{
						throw new InvalidOperationException();
					}
					break;
				}
				return this.m_bufTable.GetUint(82U);
			}
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x060014E7 RID: 5351 RVA: 0x001072AC File Offset: 0x001062AC
		public uint ulUnicodeRange1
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
				return this.m_bufTable.GetUint(42U);
			}
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x060014E8 RID: 5352 RVA: 0x001072F4 File Offset: 0x001062F4
		public uint ulUnicodeRange2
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
				return this.m_bufTable.GetUint(46U);
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x060014E9 RID: 5353 RVA: 0x0010733C File Offset: 0x0010633C
		public uint ulUnicodeRange3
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
				return this.m_bufTable.GetUint(50U);
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x060014EA RID: 5354 RVA: 0x00107384 File Offset: 0x00106384
		public uint ulUnicodeRange4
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
				return this.m_bufTable.GetUint(54U);
			}
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x060014EB RID: 5355 RVA: 0x001073CC File Offset: 0x001063CC
		public ushort usBreakChar
		{
			get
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
					if (this.version < 2)
					{
						if (true)
						{
						}
						throw new InvalidOperationException();
					}
					break;
				}
				return this.m_bufTable.GetUshort(92U);
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x060014EC RID: 5356 RVA: 0x00107428 File Offset: 0x00106428
		public ushort usDefaultChar
		{
			get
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
					if (this.version < 2)
					{
						if (true)
						{
						}
						throw new InvalidOperationException();
					}
					break;
				}
				return this.m_bufTable.GetUshort(90U);
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x060014ED RID: 5357 RVA: 0x00107484 File Offset: 0x00106484
		public ushort usFirstCharIndex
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
				return this.m_bufTable.GetUshort(64U);
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x060014EE RID: 5358 RVA: 0x001074CC File Offset: 0x001064CC
		public ushort usLastCharIndex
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
				return this.m_bufTable.GetUshort(66U);
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x060014EF RID: 5359 RVA: 0x00107514 File Offset: 0x00106514
		public ushort usMaxContext
		{
			get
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
					if (this.version < 2)
					{
						if (true)
						{
						}
						throw new InvalidOperationException();
					}
					break;
				}
				return this.m_bufTable.GetUshort(94U);
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x060014F0 RID: 5360 RVA: 0x00107570 File Offset: 0x00106570
		public ushort usWeightClass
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
				return this.m_bufTable.GetUshort(4U);
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x060014F1 RID: 5361 RVA: 0x001075B8 File Offset: 0x001065B8
		public ushort usWidthClass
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
				return this.m_bufTable.GetUshort(6U);
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x060014F2 RID: 5362 RVA: 0x00107600 File Offset: 0x00106600
		public ushort usWinAscent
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
				return this.m_bufTable.GetUshort(74U);
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x060014F3 RID: 5363 RVA: 0x00107648 File Offset: 0x00106648
		public ushort usWinDescent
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
				return this.m_bufTable.GetUshort(76U);
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x060014F4 RID: 5364 RVA: 0x00107690 File Offset: 0x00106690
		public ushort version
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

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x060014F5 RID: 5365 RVA: 0x001076D8 File Offset: 0x001066D8
		public short xAvgCharWidth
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
				return this.m_bufTable.GetShort(2U);
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x060014F6 RID: 5366 RVA: 0x00107720 File Offset: 0x00106720
		public short yStrikeoutPosition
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
				return this.m_bufTable.GetShort(28U);
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x060014F7 RID: 5367 RVA: 0x00107768 File Offset: 0x00106768
		public short yStrikeoutSize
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
				return this.m_bufTable.GetShort(26U);
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x060014F8 RID: 5368 RVA: 0x001077B0 File Offset: 0x001067B0
		public short ySubscriptXOffset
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
				return this.m_bufTable.GetShort(14U);
			}
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x060014F9 RID: 5369 RVA: 0x001077F8 File Offset: 0x001067F8
		public short ySubscriptXSize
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
				return this.m_bufTable.GetShort(10U);
			}
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x060014FA RID: 5370 RVA: 0x00107840 File Offset: 0x00106840
		public short ySubscriptYOffset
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
				return this.m_bufTable.GetShort(16U);
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x060014FB RID: 5371 RVA: 0x00107888 File Offset: 0x00106888
		public short ySubscriptYSize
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
				return this.m_bufTable.GetShort(12U);
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x060014FC RID: 5372 RVA: 0x001078D0 File Offset: 0x001068D0
		public short ySuperscriptXOffset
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
				return this.m_bufTable.GetShort(22U);
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x060014FD RID: 5373 RVA: 0x00107918 File Offset: 0x00106918
		public short ySuperscriptXSize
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
				return this.m_bufTable.GetShort(18U);
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x060014FE RID: 5374 RVA: 0x00107960 File Offset: 0x00106960
		public short ySuperscriptYOffset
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
				return this.m_bufTable.GetShort(24U);
			}
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x060014FF RID: 5375 RVA: 0x001079A8 File Offset: 0x001069A8
		public short ySuperscriptYSize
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
				return this.m_bufTable.GetShort(20U);
			}
		}

		// Token: 0x02000377 RID: 887
		public enum FieldOffsets
		{
			// Token: 0x04001452 RID: 5202
			achVendID = 58,
			// Token: 0x04001453 RID: 5203
			fsSelection = 62,
			// Token: 0x04001454 RID: 5204
			fsType = 8,
			// Token: 0x04001455 RID: 5205
			panose_byte1 = 32,
			// Token: 0x04001456 RID: 5206
			panose_byte10 = 41,
			// Token: 0x04001457 RID: 5207
			panose_byte2 = 33,
			// Token: 0x04001458 RID: 5208
			panose_byte3,
			// Token: 0x04001459 RID: 5209
			panose_byte4,
			// Token: 0x0400145A RID: 5210
			panose_byte5,
			// Token: 0x0400145B RID: 5211
			panose_byte6,
			// Token: 0x0400145C RID: 5212
			panose_byte7,
			// Token: 0x0400145D RID: 5213
			panose_byte8,
			// Token: 0x0400145E RID: 5214
			panose_byte9,
			// Token: 0x0400145F RID: 5215
			sCapHeight = 88,
			// Token: 0x04001460 RID: 5216
			sFamilyClass = 30,
			// Token: 0x04001461 RID: 5217
			sTypoAscender = 68,
			// Token: 0x04001462 RID: 5218
			sTypoDescender = 70,
			// Token: 0x04001463 RID: 5219
			sTypoLineGap = 72,
			// Token: 0x04001464 RID: 5220
			sxHeight = 86,
			// Token: 0x04001465 RID: 5221
			ulCodePageRange1 = 78,
			// Token: 0x04001466 RID: 5222
			ulCodePageRange2 = 82,
			// Token: 0x04001467 RID: 5223
			ulUnicodeRange1 = 42,
			// Token: 0x04001468 RID: 5224
			ulUnicodeRange2 = 46,
			// Token: 0x04001469 RID: 5225
			ulUnicodeRange3 = 50,
			// Token: 0x0400146A RID: 5226
			ulUnicodeRange4 = 54,
			// Token: 0x0400146B RID: 5227
			usBreakChar = 92,
			// Token: 0x0400146C RID: 5228
			usDefaultChar = 90,
			// Token: 0x0400146D RID: 5229
			usFirstCharIndex = 64,
			// Token: 0x0400146E RID: 5230
			usLastCharIndex = 66,
			// Token: 0x0400146F RID: 5231
			usMaxContext = 94,
			// Token: 0x04001470 RID: 5232
			usWeightClass = 4,
			// Token: 0x04001471 RID: 5233
			usWidthClass = 6,
			// Token: 0x04001472 RID: 5234
			usWinAscent = 74,
			// Token: 0x04001473 RID: 5235
			usWinDescent = 76,
			// Token: 0x04001474 RID: 5236
			version = 0,
			// Token: 0x04001475 RID: 5237
			xAvgCharWidth = 2,
			// Token: 0x04001476 RID: 5238
			yStrikeoutPosition = 28,
			// Token: 0x04001477 RID: 5239
			yStrikeoutSize = 26,
			// Token: 0x04001478 RID: 5240
			ySubscriptXOffset = 14,
			// Token: 0x04001479 RID: 5241
			ySubscriptXSize = 10,
			// Token: 0x0400147A RID: 5242
			ySubscriptYOffset = 16,
			// Token: 0x0400147B RID: 5243
			ySubscriptYSize = 12,
			// Token: 0x0400147C RID: 5244
			ySuperscriptXOffset = 22,
			// Token: 0x0400147D RID: 5245
			ySuperscriptXSize = 18,
			// Token: 0x0400147E RID: 5246
			ySuperscriptYOffset = 24,
			// Token: 0x0400147F RID: 5247
			ySuperscriptYSize = 20
		}

		// Token: 0x02000378 RID: 888
		public class OS2_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06001500 RID: 5376 RVA: 0x001079F0 File Offset: 0x001069F0
			public OS2_cache(Table_OS2 OwnerTable)
			{
				this.m_version = OwnerTable.version;
				this.m_xAvgCharWidth = OwnerTable.xAvgCharWidth;
				this.m_usWeightClass = OwnerTable.usWeightClass;
				this.m_usWidthClass = OwnerTable.usWidthClass;
				this.m_fsType = OwnerTable.fsType;
				this.m_ySubscriptXSize = OwnerTable.ySubscriptXSize;
				this.m_ySubscriptYSize = OwnerTable.ySubscriptYSize;
				this.m_ySubscriptXOffset = OwnerTable.ySubscriptXOffset;
				this.m_ySubscriptYOffset = OwnerTable.ySubscriptYOffset;
				this.m_ySuperscriptXSize = OwnerTable.ySuperscriptXSize;
				this.m_ySuperscriptYSize = OwnerTable.ySuperscriptYSize;
				this.m_ySuperscriptXOffset = OwnerTable.ySuperscriptXOffset;
				this.m_ySuperscriptYOffset = OwnerTable.ySuperscriptYOffset;
				this.m_yStrikeoutSize = OwnerTable.yStrikeoutSize;
				this.m_yStrikeoutPosition = OwnerTable.yStrikeoutPosition;
				this.m_sFamilyClass = OwnerTable.sFamilyClass;
				this.m_panose_byte1 = OwnerTable.panose_byte1;
				this.m_panose_byte2 = OwnerTable.panose_byte2;
				this.m_panose_byte3 = OwnerTable.panose_byte3;
				this.m_panose_byte4 = OwnerTable.panose_byte4;
				this.m_panose_byte5 = OwnerTable.panose_byte5;
				this.m_panose_byte6 = OwnerTable.panose_byte6;
				this.m_panose_byte7 = OwnerTable.panose_byte7;
				this.m_panose_byte8 = OwnerTable.panose_byte8;
				this.m_panose_byte9 = OwnerTable.panose_byte9;
				this.m_panose_byte10 = OwnerTable.panose_byte10;
				this.m_ulUnicodeRange1 = OwnerTable.ulUnicodeRange1;
				this.m_ulUnicodeRange2 = OwnerTable.ulUnicodeRange2;
				this.m_ulUnicodeRange3 = OwnerTable.ulUnicodeRange3;
				this.m_ulUnicodeRange4 = OwnerTable.ulUnicodeRange4;
				this.m_achVendID = OwnerTable.achVendID;
				this.m_fsSelection = OwnerTable.fsSelection;
				this.m_usFirstCharIndex = OwnerTable.usFirstCharIndex;
				this.m_usLastCharIndex = OwnerTable.usLastCharIndex;
				this.m_sTypoAscender = OwnerTable.sTypoAscender;
				this.m_sTypoDescender = OwnerTable.sTypoDescender;
				this.m_sTypoLineGap = OwnerTable.sTypoLineGap;
				this.m_usWinAscent = OwnerTable.usWinAscent;
				this.m_usWinDescent = OwnerTable.usWinDescent;
				if (this.version > 0)
				{
					this.m_ulCodePageRange1 = OwnerTable.ulCodePageRange1;
					this.m_ulCodePageRange2 = OwnerTable.ulCodePageRange2;
					if (this.version > 1)
					{
						this.m_sxHeight = OwnerTable.sxHeight;
						this.m_sCapHeight = OwnerTable.sCapHeight;
						this.m_usDefaultChar = OwnerTable.usDefaultChar;
						this.m_usBreakChar = OwnerTable.usBreakChar;
						this.m_usMaxContext = OwnerTable.usMaxContext;
					}
				}
			}

			// Token: 0x06001501 RID: 5377 RVA: 0x00107C44 File Offset: 0x00106C44
			public override OpenTypeTable GenerateTable()
			{
				int num = 7;
				MBOBuffer mbobuffer;
				for (;;)
				{
					ushort version = this.m_version;
					int num2 = 8;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							num2 = 10;
							continue;
						case 1:
							if (this.version > 1)
							{
								num2 = 13;
								continue;
							}
							goto IL_0417;
						case 2:
							goto IL_01C4;
						case 3:
							if (num3 >= 4)
							{
								num2 = 7;
								continue;
							}
							if (true)
							{
							}
							mbobuffer.SetByte(this.m_achVendID[num3], (uint)(58 + num3));
							num3++;
							num2 = 2;
							continue;
						case 4:
							goto IL_0237;
						case 5:
							mbobuffer.SetUint(this.m_ulCodePageRange1, 78U);
							mbobuffer.SetUint(this.m_ulCodePageRange2, 82U);
							num2 = 1;
							continue;
						case 6:
							if (this.version > 0)
							{
								num2 = 5;
								continue;
							}
							goto IL_0417;
						case 7:
							mbobuffer.SetUshort(this.m_fsSelection, 62U);
							mbobuffer.SetUshort(this.m_usFirstCharIndex, 64U);
							mbobuffer.SetUshort(this.m_usLastCharIndex, 66U);
							mbobuffer.SetShort(this.m_sTypoAscender, 68U);
							mbobuffer.SetShort(this.m_sTypoDescender, 70U);
							mbobuffer.SetShort(this.m_sTypoLineGap, 72U);
							mbobuffer.SetUshort(this.m_usWinAscent, 74U);
							mbobuffer.SetUshort(this.m_usWinDescent, 76U);
							num2 = 6;
							continue;
						case 8:
							switch (version)
							{
							case 0:
								mbobuffer = new MBOBuffer(78U);
								num2 = 12;
								continue;
							case 1:
								mbobuffer = new MBOBuffer(86U);
								num2 = 14;
								continue;
							}
							goto IL_006A;
						case 9:
							goto IL_0266;
						case 10:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_006A;
							}
							if (false)
							{
							}
							mbobuffer = new MBOBuffer(96U);
							num2 = 9;
							continue;
						case 11:
							goto IL_01C4;
						case 12:
							goto IL_0266;
						case 13:
							mbobuffer.SetShort(this.m_sxHeight, 86U);
							mbobuffer.SetShort(this.m_sCapHeight, 88U);
							mbobuffer.SetUshort(this.m_usDefaultChar, 90U);
							mbobuffer.SetUshort(this.m_usBreakChar, 92U);
							mbobuffer.SetUshort(this.m_usMaxContext, 94U);
							num2 = 4;
							continue;
						case 14:
							goto IL_0266;
						}
						break;
						IL_006A:
						num2 = 0;
						continue;
						IL_01C4:
						num2 = 3;
						continue;
						IL_0266:
						mbobuffer.SetUshort(this.m_version, 0U);
						mbobuffer.SetShort(this.m_xAvgCharWidth, 2U);
						mbobuffer.SetUshort(this.m_usWeightClass, 4U);
						mbobuffer.SetUshort(this.m_usWidthClass, 6U);
						mbobuffer.SetUshort(this.m_fsType, 8U);
						mbobuffer.SetShort(this.m_ySubscriptXSize, 10U);
						mbobuffer.SetShort(this.m_ySubscriptYSize, 12U);
						mbobuffer.SetShort(this.m_ySubscriptXOffset, 14U);
						mbobuffer.SetShort(this.m_ySubscriptYOffset, 16U);
						mbobuffer.SetShort(this.m_ySuperscriptXSize, 18U);
						mbobuffer.SetShort(this.m_ySuperscriptYSize, 20U);
						mbobuffer.SetShort(this.m_ySuperscriptXOffset, 22U);
						mbobuffer.SetShort(this.m_ySuperscriptYOffset, 24U);
						mbobuffer.SetShort(this.m_yStrikeoutSize, 26U);
						mbobuffer.SetShort(this.m_yStrikeoutPosition, 28U);
						mbobuffer.SetShort(this.m_sFamilyClass, 30U);
						mbobuffer.SetByte(this.m_panose_byte1, 32U);
						mbobuffer.SetByte(this.m_panose_byte2, 33U);
						mbobuffer.SetByte(this.m_panose_byte3, 34U);
						mbobuffer.SetByte(this.m_panose_byte4, 35U);
						mbobuffer.SetByte(this.m_panose_byte5, 36U);
						mbobuffer.SetByte(this.m_panose_byte6, 37U);
						mbobuffer.SetByte(this.m_panose_byte7, 38U);
						mbobuffer.SetByte(this.m_panose_byte8, 39U);
						mbobuffer.SetByte(this.m_panose_byte9, 40U);
						mbobuffer.SetByte(this.m_panose_byte10, 41U);
						mbobuffer.SetUint(this.m_ulUnicodeRange1, 42U);
						mbobuffer.SetUint(this.m_ulUnicodeRange2, 46U);
						mbobuffer.SetUint(this.m_ulUnicodeRange3, 50U);
						mbobuffer.SetUint(this.m_ulUnicodeRange4, 54U);
						num3 = 0;
						num2 = 11;
					}
				}
				IL_0237:
				IL_0417:
				return new Table_OS2(PdfNamedAction.b("쪄풆Ꚉ릊", num), mbobuffer);
			}

			// Token: 0x17000708 RID: 1800
			// (get) Token: 0x06001502 RID: 5378 RVA: 0x00108084 File Offset: 0x00107084
			// (set) Token: 0x06001503 RID: 5379 RVA: 0x001080C8 File Offset: 0x001070C8
			public byte[] achVendID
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
					return this.m_achVendID;
				}
				set
				{
					int num = 16;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0037;
					}
					if (false)
					{
					}
					if (value.Length == 4)
					{
						this.m_achVendID = value;
						this.m_bDirty = true;
						return;
					}
					IL_0037:
					if (true)
					{
					}
					throw new ApplicationException(PdfNamedAction.b("속ﺏﺑ\ued93뚕聯몙瀞\uf19d햟킡蒣쒥톧\udea9즫躭톯삱욳ힵ솷骹햻춽\ue0bfꏁ듃뛅\ua4c7ꏉ꿋꿍닏뻑뇓", num));
				}
			}

			// Token: 0x17000709 RID: 1801
			// (get) Token: 0x06001504 RID: 5380 RVA: 0x00108138 File Offset: 0x00107138
			// (set) Token: 0x06001505 RID: 5381 RVA: 0x0010817C File Offset: 0x0010717C
			public ushort fsSelection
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
					return this.m_fsSelection;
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
					this.m_fsSelection = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700070A RID: 1802
			// (get) Token: 0x06001506 RID: 5382 RVA: 0x001081C8 File Offset: 0x001071C8
			// (set) Token: 0x06001507 RID: 5383 RVA: 0x0010820C File Offset: 0x0010720C
			public ushort fsType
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
					return this.m_fsType;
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
					this.m_fsType = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700070B RID: 1803
			// (get) Token: 0x06001508 RID: 5384 RVA: 0x00108258 File Offset: 0x00107258
			// (set) Token: 0x06001509 RID: 5385 RVA: 0x0010829C File Offset: 0x0010729C
			public byte panose_byte1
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
					return this.m_panose_byte1;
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
					this.m_panose_byte1 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700070C RID: 1804
			// (get) Token: 0x0600150A RID: 5386 RVA: 0x001082E8 File Offset: 0x001072E8
			// (set) Token: 0x0600150B RID: 5387 RVA: 0x0010832C File Offset: 0x0010732C
			public byte panose_byte10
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
					return this.m_panose_byte10;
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
					this.m_panose_byte10 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700070D RID: 1805
			// (get) Token: 0x0600150C RID: 5388 RVA: 0x00108378 File Offset: 0x00107378
			// (set) Token: 0x0600150D RID: 5389 RVA: 0x001083BC File Offset: 0x001073BC
			public byte panose_byte2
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
					return this.m_panose_byte2;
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
					this.m_panose_byte2 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700070E RID: 1806
			// (get) Token: 0x0600150E RID: 5390 RVA: 0x00108408 File Offset: 0x00107408
			// (set) Token: 0x0600150F RID: 5391 RVA: 0x0010844C File Offset: 0x0010744C
			public byte panose_byte3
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
					return this.m_panose_byte3;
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
					this.m_panose_byte3 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700070F RID: 1807
			// (get) Token: 0x06001510 RID: 5392 RVA: 0x00108498 File Offset: 0x00107498
			// (set) Token: 0x06001511 RID: 5393 RVA: 0x001084DC File Offset: 0x001074DC
			public byte panose_byte4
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
					return this.m_panose_byte4;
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
					this.m_panose_byte4 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000710 RID: 1808
			// (get) Token: 0x06001512 RID: 5394 RVA: 0x00108528 File Offset: 0x00107528
			// (set) Token: 0x06001513 RID: 5395 RVA: 0x0010856C File Offset: 0x0010756C
			public byte panose_byte5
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
					return this.m_panose_byte5;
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
					this.m_panose_byte5 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000711 RID: 1809
			// (get) Token: 0x06001514 RID: 5396 RVA: 0x001085B8 File Offset: 0x001075B8
			// (set) Token: 0x06001515 RID: 5397 RVA: 0x001085FC File Offset: 0x001075FC
			public byte panose_byte6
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
					return this.m_panose_byte6;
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
					this.m_panose_byte6 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000712 RID: 1810
			// (get) Token: 0x06001516 RID: 5398 RVA: 0x00108648 File Offset: 0x00107648
			// (set) Token: 0x06001517 RID: 5399 RVA: 0x0010868C File Offset: 0x0010768C
			public byte panose_byte7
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
					return this.m_panose_byte7;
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
					this.m_panose_byte7 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000713 RID: 1811
			// (get) Token: 0x06001518 RID: 5400 RVA: 0x001086D8 File Offset: 0x001076D8
			// (set) Token: 0x06001519 RID: 5401 RVA: 0x0010871C File Offset: 0x0010771C
			public byte panose_byte8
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
					return this.m_panose_byte8;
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
					this.m_panose_byte8 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000714 RID: 1812
			// (get) Token: 0x0600151A RID: 5402 RVA: 0x00108768 File Offset: 0x00107768
			// (set) Token: 0x0600151B RID: 5403 RVA: 0x001087AC File Offset: 0x001077AC
			public byte panose_byte9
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
					return this.m_panose_byte9;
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
					this.m_panose_byte9 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000715 RID: 1813
			// (get) Token: 0x0600151C RID: 5404 RVA: 0x001087F8 File Offset: 0x001077F8
			// (set) Token: 0x0600151D RID: 5405 RVA: 0x0010884C File Offset: 0x0010784C
			public short sCapHeight
			{
				get
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0031;
					}
					if (false)
					{
					}
					if (this.m_version >= 2)
					{
						return this.m_sCapHeight;
					}
					IL_0031:
					if (true)
					{
					}
					throw new InvalidOperationException();
				}
				set
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0031;
					}
					if (false)
					{
					}
					if (this.m_version >= 2)
					{
						this.m_sCapHeight = value;
						this.m_bDirty = true;
						return;
					}
					IL_0031:
					if (true)
					{
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x17000716 RID: 1814
			// (get) Token: 0x0600151E RID: 5406 RVA: 0x001088A8 File Offset: 0x001078A8
			// (set) Token: 0x0600151F RID: 5407 RVA: 0x001088EC File Offset: 0x001078EC
			public short sFamilyClass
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
					return this.m_sFamilyClass;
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
					this.m_sFamilyClass = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000717 RID: 1815
			// (get) Token: 0x06001520 RID: 5408 RVA: 0x00108938 File Offset: 0x00107938
			// (set) Token: 0x06001521 RID: 5409 RVA: 0x0010897C File Offset: 0x0010797C
			public short sTypoAscender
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
					return this.m_sTypoAscender;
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
					this.m_sTypoAscender = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000718 RID: 1816
			// (get) Token: 0x06001522 RID: 5410 RVA: 0x001089C8 File Offset: 0x001079C8
			// (set) Token: 0x06001523 RID: 5411 RVA: 0x00108A0C File Offset: 0x00107A0C
			public short sTypoDescender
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
					return this.m_sTypoDescender;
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
					this.m_sTypoDescender = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000719 RID: 1817
			// (get) Token: 0x06001524 RID: 5412 RVA: 0x00108A58 File Offset: 0x00107A58
			// (set) Token: 0x06001525 RID: 5413 RVA: 0x00108A9C File Offset: 0x00107A9C
			public short sTypoLineGap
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
					return this.m_sTypoLineGap;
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
					this.m_sTypoLineGap = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700071A RID: 1818
			// (get) Token: 0x06001526 RID: 5414 RVA: 0x00108AE8 File Offset: 0x00107AE8
			// (set) Token: 0x06001527 RID: 5415 RVA: 0x00108B3C File Offset: 0x00107B3C
			public short sxHeight
			{
				get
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
						if (this.m_version >= 2)
						{
							return this.m_sxHeight;
						}
						break;
					}
					throw new InvalidOperationException();
				}
				set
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
					if (this.m_version >= 2)
					{
						this.m_sxHeight = value;
						this.m_bDirty = true;
						return;
					}
					IL_0039:
					throw new InvalidOperationException();
				}
			}

			// Token: 0x1700071B RID: 1819
			// (get) Token: 0x06001528 RID: 5416 RVA: 0x00108B98 File Offset: 0x00107B98
			// (set) Token: 0x06001529 RID: 5417 RVA: 0x00108BEC File Offset: 0x00107BEC
			public uint ulCodePageRange1
			{
				get
				{
					if (this.m_version < 1)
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
							throw new InvalidOperationException();
						}
					}
					if (true)
					{
					}
					return this.m_ulCodePageRange1;
				}
				set
				{
					if (this.m_version < 1)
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
							throw new InvalidOperationException();
						}
					}
					this.m_ulCodePageRange1 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700071C RID: 1820
			// (get) Token: 0x0600152A RID: 5418 RVA: 0x00108C48 File Offset: 0x00107C48
			// (set) Token: 0x0600152B RID: 5419 RVA: 0x00108C9C File Offset: 0x00107C9C
			public uint ulCodePageRange2
			{
				get
				{
					if (this.m_version < 1)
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
							throw new InvalidOperationException();
						}
					}
					return this.m_ulCodePageRange2;
				}
				set
				{
					if (this.m_version < 1)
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
							throw new InvalidOperationException();
						}
					}
					this.m_ulCodePageRange2 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700071D RID: 1821
			// (get) Token: 0x0600152C RID: 5420 RVA: 0x00108CF8 File Offset: 0x00107CF8
			// (set) Token: 0x0600152D RID: 5421 RVA: 0x00108D3C File Offset: 0x00107D3C
			public uint ulUnicodeRange1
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
					return this.m_ulUnicodeRange1;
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
					this.m_ulUnicodeRange1 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700071E RID: 1822
			// (get) Token: 0x0600152E RID: 5422 RVA: 0x00108D88 File Offset: 0x00107D88
			// (set) Token: 0x0600152F RID: 5423 RVA: 0x00108DCC File Offset: 0x00107DCC
			public uint ulUnicodeRange2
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
					return this.m_ulUnicodeRange2;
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
					this.m_ulUnicodeRange2 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700071F RID: 1823
			// (get) Token: 0x06001530 RID: 5424 RVA: 0x00108E18 File Offset: 0x00107E18
			// (set) Token: 0x06001531 RID: 5425 RVA: 0x00108E5C File Offset: 0x00107E5C
			public uint ulUnicodeRange3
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
					return this.m_ulUnicodeRange3;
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
					this.m_ulUnicodeRange3 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000720 RID: 1824
			// (get) Token: 0x06001532 RID: 5426 RVA: 0x00108EA8 File Offset: 0x00107EA8
			// (set) Token: 0x06001533 RID: 5427 RVA: 0x00108EEC File Offset: 0x00107EEC
			public uint ulUnicodeRange4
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
					return this.m_ulUnicodeRange4;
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
					this.m_ulUnicodeRange4 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000721 RID: 1825
			// (get) Token: 0x06001534 RID: 5428 RVA: 0x00108F38 File Offset: 0x00107F38
			// (set) Token: 0x06001535 RID: 5429 RVA: 0x00108F8C File Offset: 0x00107F8C
			public ushort usBreakChar
			{
				get
				{
					if (this.m_version < 2)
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
							throw new InvalidOperationException();
						}
					}
					return this.m_usBreakChar;
				}
				set
				{
					if (this.m_version < 2)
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
							throw new InvalidOperationException();
						}
					}
					this.m_usBreakChar = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000722 RID: 1826
			// (get) Token: 0x06001536 RID: 5430 RVA: 0x00108FE8 File Offset: 0x00107FE8
			// (set) Token: 0x06001537 RID: 5431 RVA: 0x0010903C File Offset: 0x0010803C
			public ushort usDefaultChar
			{
				get
				{
					if (this.m_version < 2)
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
							throw new InvalidOperationException();
						}
					}
					if (true)
					{
					}
					return this.m_usDefaultChar;
				}
				set
				{
					if (this.m_version < 2)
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
							throw new InvalidOperationException();
						}
					}
					this.m_usDefaultChar = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000723 RID: 1827
			// (get) Token: 0x06001538 RID: 5432 RVA: 0x00109098 File Offset: 0x00108098
			// (set) Token: 0x06001539 RID: 5433 RVA: 0x001090DC File Offset: 0x001080DC
			public ushort usFirstCharIndex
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
					return this.m_usFirstCharIndex;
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
					this.m_usFirstCharIndex = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000724 RID: 1828
			// (get) Token: 0x0600153A RID: 5434 RVA: 0x00109128 File Offset: 0x00108128
			// (set) Token: 0x0600153B RID: 5435 RVA: 0x0010916C File Offset: 0x0010816C
			public ushort usLastCharIndex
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
					return this.m_usLastCharIndex;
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
					this.m_usLastCharIndex = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000725 RID: 1829
			// (get) Token: 0x0600153C RID: 5436 RVA: 0x001091B8 File Offset: 0x001081B8
			// (set) Token: 0x0600153D RID: 5437 RVA: 0x0010920C File Offset: 0x0010820C
			public ushort usMaxContext
			{
				get
				{
					if (this.m_version < 2)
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
							throw new InvalidOperationException();
						}
					}
					return this.m_usMaxContext;
				}
				set
				{
					if (true)
					{
					}
					if (this.m_version < 2)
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
							throw new InvalidOperationException();
						}
					}
					this.m_usMaxContext = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000726 RID: 1830
			// (get) Token: 0x0600153E RID: 5438 RVA: 0x00109268 File Offset: 0x00108268
			// (set) Token: 0x0600153F RID: 5439 RVA: 0x001092AC File Offset: 0x001082AC
			public ushort usWeightClass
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
					return this.m_usWeightClass;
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
					this.m_usWeightClass = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000727 RID: 1831
			// (get) Token: 0x06001540 RID: 5440 RVA: 0x001092F8 File Offset: 0x001082F8
			// (set) Token: 0x06001541 RID: 5441 RVA: 0x0010933C File Offset: 0x0010833C
			public ushort usWidthClass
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
					return this.m_usWidthClass;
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
					this.m_usWidthClass = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000728 RID: 1832
			// (get) Token: 0x06001542 RID: 5442 RVA: 0x00109388 File Offset: 0x00108388
			// (set) Token: 0x06001543 RID: 5443 RVA: 0x001093CC File Offset: 0x001083CC
			public ushort usWinAscent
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
					return this.m_usWinAscent;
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
					this.m_usWinAscent = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000729 RID: 1833
			// (get) Token: 0x06001544 RID: 5444 RVA: 0x00109418 File Offset: 0x00108418
			// (set) Token: 0x06001545 RID: 5445 RVA: 0x0010945C File Offset: 0x0010845C
			public ushort usWinDescent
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
					return this.m_usWinDescent;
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
					this.m_usWinDescent = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700072A RID: 1834
			// (get) Token: 0x06001546 RID: 5446 RVA: 0x001094A8 File Offset: 0x001084A8
			// (set) Token: 0x06001547 RID: 5447 RVA: 0x001094EC File Offset: 0x001084EC
			public ushort version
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
					return this.m_version;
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
					this.m_version = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700072B RID: 1835
			// (get) Token: 0x06001548 RID: 5448 RVA: 0x00109538 File Offset: 0x00108538
			// (set) Token: 0x06001549 RID: 5449 RVA: 0x0010957C File Offset: 0x0010857C
			public short xAvgCharWidth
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
					return this.m_xAvgCharWidth;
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
					this.m_xAvgCharWidth = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700072C RID: 1836
			// (get) Token: 0x0600154A RID: 5450 RVA: 0x001095C8 File Offset: 0x001085C8
			// (set) Token: 0x0600154B RID: 5451 RVA: 0x0010960C File Offset: 0x0010860C
			public short yStrikeoutPosition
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
					return this.m_yStrikeoutPosition;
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
					this.m_yStrikeoutPosition = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700072D RID: 1837
			// (get) Token: 0x0600154C RID: 5452 RVA: 0x00109658 File Offset: 0x00108658
			// (set) Token: 0x0600154D RID: 5453 RVA: 0x0010969C File Offset: 0x0010869C
			public short yStrikeoutSize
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
					return this.m_yStrikeoutSize;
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
					this.m_yStrikeoutSize = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700072E RID: 1838
			// (get) Token: 0x0600154E RID: 5454 RVA: 0x001096E8 File Offset: 0x001086E8
			// (set) Token: 0x0600154F RID: 5455 RVA: 0x0010972C File Offset: 0x0010872C
			public short ySubscriptXOffset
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
					return this.m_ySubscriptXOffset;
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
					this.m_ySubscriptXOffset = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700072F RID: 1839
			// (get) Token: 0x06001550 RID: 5456 RVA: 0x00109778 File Offset: 0x00108778
			// (set) Token: 0x06001551 RID: 5457 RVA: 0x001097BC File Offset: 0x001087BC
			public short ySubscriptXSize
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
					return this.m_ySubscriptXSize;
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
					this.m_ySubscriptXSize = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000730 RID: 1840
			// (get) Token: 0x06001552 RID: 5458 RVA: 0x00109808 File Offset: 0x00108808
			// (set) Token: 0x06001553 RID: 5459 RVA: 0x0010984C File Offset: 0x0010884C
			public short ySubscriptYOffset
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
					return this.m_ySubscriptYOffset;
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
					this.m_ySubscriptYOffset = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000731 RID: 1841
			// (get) Token: 0x06001554 RID: 5460 RVA: 0x00109898 File Offset: 0x00108898
			// (set) Token: 0x06001555 RID: 5461 RVA: 0x001098DC File Offset: 0x001088DC
			public short ySubscriptYSize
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
					return this.m_ySubscriptYSize;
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
					this.m_ySubscriptYSize = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000732 RID: 1842
			// (get) Token: 0x06001556 RID: 5462 RVA: 0x00109928 File Offset: 0x00108928
			// (set) Token: 0x06001557 RID: 5463 RVA: 0x0010996C File Offset: 0x0010896C
			public short ySuperscriptXOffset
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
					return this.m_ySuperscriptXOffset;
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
					this.m_ySuperscriptXOffset = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000733 RID: 1843
			// (get) Token: 0x06001558 RID: 5464 RVA: 0x001099B8 File Offset: 0x001089B8
			// (set) Token: 0x06001559 RID: 5465 RVA: 0x001099FC File Offset: 0x001089FC
			public short ySuperscriptXSize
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
					return this.m_ySuperscriptXSize;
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
					this.m_ySuperscriptXSize = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000734 RID: 1844
			// (get) Token: 0x0600155A RID: 5466 RVA: 0x00109A48 File Offset: 0x00108A48
			// (set) Token: 0x0600155B RID: 5467 RVA: 0x00109A8C File Offset: 0x00108A8C
			public short ySuperscriptYOffset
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
					return this.m_ySuperscriptYOffset;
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
					this.m_ySuperscriptYOffset = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000735 RID: 1845
			// (get) Token: 0x0600155C RID: 5468 RVA: 0x00109AD8 File Offset: 0x00108AD8
			// (set) Token: 0x0600155D RID: 5469 RVA: 0x00109B1C File Offset: 0x00108B1C
			public short ySuperscriptYSize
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
					return this.m_ySuperscriptYSize;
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
					this.m_ySuperscriptYSize = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x04001480 RID: 5248
			protected byte[] m_achVendID;

			// Token: 0x04001481 RID: 5249
			protected ushort m_fsSelection;

			// Token: 0x04001482 RID: 5250
			protected ushort m_fsType;

			// Token: 0x04001483 RID: 5251
			protected byte m_panose_byte1;

			// Token: 0x04001484 RID: 5252
			protected byte m_panose_byte10;

			// Token: 0x04001485 RID: 5253
			protected byte m_panose_byte2;

			// Token: 0x04001486 RID: 5254
			protected byte m_panose_byte3;

			// Token: 0x04001487 RID: 5255
			protected byte m_panose_byte4;

			// Token: 0x04001488 RID: 5256
			private string \u25D9\u00A8\u00AE\u0094;

			// Token: 0x04001489 RID: 5257
			protected byte m_panose_byte5;

			// Token: 0x0400148A RID: 5258
			protected byte m_panose_byte6;

			// Token: 0x0400148B RID: 5259
			protected byte m_panose_byte7;

			// Token: 0x0400148C RID: 5260
			protected byte m_panose_byte8;

			// Token: 0x0400148D RID: 5261
			protected byte m_panose_byte9;

			// Token: 0x0400148E RID: 5262
			protected short m_sCapHeight;

			// Token: 0x0400148F RID: 5263
			protected short m_sFamilyClass;

			// Token: 0x04001490 RID: 5264
			protected short m_sTypoAscender;

			// Token: 0x04001491 RID: 5265
			protected short m_sTypoDescender;

			// Token: 0x04001492 RID: 5266
			protected short m_sTypoLineGap;

			// Token: 0x04001493 RID: 5267
			private string \u25D8\u0088\u00B0\u008F;

			// Token: 0x04001494 RID: 5268
			protected short m_sxHeight;

			// Token: 0x04001495 RID: 5269
			protected uint m_ulCodePageRange1;

			// Token: 0x04001496 RID: 5270
			protected uint m_ulCodePageRange2;

			// Token: 0x04001497 RID: 5271
			protected uint m_ulUnicodeRange1;

			// Token: 0x04001498 RID: 5272
			protected uint m_ulUnicodeRange2;

			// Token: 0x04001499 RID: 5273
			protected uint m_ulUnicodeRange3;

			// Token: 0x0400149A RID: 5274
			protected uint m_ulUnicodeRange4;

			// Token: 0x0400149B RID: 5275
			protected ushort m_usBreakChar;

			// Token: 0x0400149C RID: 5276
			protected ushort m_usDefaultChar;

			// Token: 0x0400149D RID: 5277
			protected ushort m_usFirstCharIndex;

			// Token: 0x0400149E RID: 5278
			protected ushort m_usLastCharIndex;

			// Token: 0x0400149F RID: 5279
			protected ushort m_usMaxContext;

			// Token: 0x040014A0 RID: 5280
			protected ushort m_usWeightClass;

			// Token: 0x040014A1 RID: 5281
			protected ushort m_usWidthClass;

			// Token: 0x040014A2 RID: 5282
			protected ushort m_usWinAscent;

			// Token: 0x040014A3 RID: 5283
			protected ushort m_usWinDescent;

			// Token: 0x040014A4 RID: 5284
			protected ushort m_version;

			// Token: 0x040014A5 RID: 5285
			protected short m_xAvgCharWidth;

			// Token: 0x040014A6 RID: 5286
			protected short m_yStrikeoutPosition;

			// Token: 0x040014A7 RID: 5287
			protected short m_yStrikeoutSize;

			// Token: 0x040014A8 RID: 5288
			protected short m_ySubscriptXOffset;

			// Token: 0x040014A9 RID: 5289
			protected short m_ySubscriptXSize;

			// Token: 0x040014AA RID: 5290
			protected short m_ySubscriptYOffset;

			// Token: 0x040014AB RID: 5291
			private byte[] \u2609\u00AB\u00A9\u008B;

			// Token: 0x040014AC RID: 5292
			protected short m_ySubscriptYSize;

			// Token: 0x040014AD RID: 5293
			protected short m_ySuperscriptXOffset;

			// Token: 0x040014AE RID: 5294
			protected short m_ySuperscriptXSize;

			// Token: 0x040014AF RID: 5295
			protected short m_ySuperscriptYOffset;

			// Token: 0x040014B0 RID: 5296
			protected short m_ySuperscriptYSize;
		}
	}
}
