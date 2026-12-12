using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000305 RID: 773
	public class Table_EBDT : OpenTypeTable
	{
		// Token: 0x0600130B RID: 4875 RVA: 0x000F8C04 File Offset: 0x000F7C04
		public Table_EBDT(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x000F8C1C File Offset: 0x000F7C1C
		public Table_EBDT.bigGlyphMetrics GetBigMetrics(Table_EBLC.indexSubTable cIndexSubTable, uint nGlyphIndex, uint nStartGlyphIndex)
		{
			switch (0)
			{
			default:
			{
				Table_EBDT.bigGlyphMetrics bigGlyphMetrics;
				for (;;)
				{
					bigGlyphMetrics = null;
					ushort indexFormat = cIndexSubTable.header.indexFormat;
					int imageFormat = (int)cIndexSubTable.header.imageFormat;
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (nGlyphIndex >= nStartGlyphIndex)
							{
								num = 3;
								continue;
							}
							return bigGlyphMetrics;
						case 1:
						{
							uint num2;
							bigGlyphMetrics = new Table_EBDT.bigGlyphMetrics
							{
								height = this.m_bufTable.GetByte(num2),
								width = this.m_bufTable.GetByte(num2 + 1U),
								horiBearingX = this.m_bufTable.GetSbyte(num2 + 2U),
								horiBearingY = this.m_bufTable.GetSbyte(num2 + 3U),
								horiAdvance = this.m_bufTable.GetByte(num2 + 4U),
								vertBearingX = this.m_bufTable.GetSbyte(num2 + 5U),
								vertBearingY = this.m_bufTable.GetSbyte(num2 + 6U),
								vertAdvance = this.m_bufTable.GetByte(num2 + 7U)
							};
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return bigGlyphMetrics;
							default:
								if (false)
								{
								}
								num = 7;
								continue;
							}
							break;
						}
						case 2:
							num = 8;
							continue;
						case 3:
						{
							if (true)
							{
							}
							uint num2 = this.ᜀ(cIndexSubTable, nGlyphIndex, nStartGlyphIndex);
							num = 5;
							continue;
						}
						case 4:
							if (imageFormat != 6)
							{
								num = 2;
								continue;
							}
							goto IL_00B1;
						case 5:
						{
							uint num2;
							if (num2 != 0U)
							{
								num = 1;
								continue;
							}
							return bigGlyphMetrics;
						}
						case 6:
							if (imageFormat == 9)
							{
								num = 10;
								continue;
							}
							return bigGlyphMetrics;
						case 7:
							return bigGlyphMetrics;
						case 8:
							if (imageFormat != 7)
							{
								num = 9;
								continue;
							}
							goto IL_00B1;
						case 9:
							num = 6;
							continue;
						case 10:
							goto IL_00B1;
						}
						break;
						IL_00B1:
						num = 0;
					}
				}
				return bigGlyphMetrics;
			}
			}
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x000F8E14 File Offset: 0x000F7E14
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					this.m_cache = new Table_EBDT.EBDT_cache(this);
					goto IL_004C;
				case 2:
					goto IL_0056;
				}
				if (true)
				{
				}
				if (this.m_cache == null)
				{
					num = 1;
					continue;
				}
				goto IL_0056;
				IL_004C:
				num = 2;
				continue;
				IL_0056:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004C;
				default:
					goto IL_006C;
				}
			}
			IL_006C:
			if (false)
			{
			}
			return this.m_cache;
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x000F8E9C File Offset: 0x000F7E9C
		public Table_EBDT.ebdtComponent GetComponent(Table_EBLC.indexSubTable cIndexSubTable, uint nGlyphIndex, uint nStartGlyphIndex, uint nComponent)
		{
			switch (0)
			{
			default:
			{
				Table_EBDT.ebdtComponent ebdtComponent;
				for (;;)
				{
					ebdtComponent = null;
					ushort indexFormat = cIndexSubTable.header.indexFormat;
					int imageFormat = (int)cIndexSubTable.header.imageFormat;
					int num = imageFormat;
					int num2 = 11;
					for (;;)
					{
						uint num3;
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							if (num3 == 0U)
							{
								num2 = 1;
								continue;
							}
							ebdtComponent = new Table_EBDT.ebdtComponent();
							num2 = 6;
							continue;
						case 1:
							return ebdtComponent;
						case 2:
							num3 += 8U + nComponent * 4U;
							num2 = 8;
							continue;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00A0;
							default:
								goto IL_01B0;
							}
							break;
						case 4:
							if (nGlyphIndex < nStartGlyphIndex)
							{
								num2 = 3;
								continue;
							}
							num3 = this.ᜀ(cIndexSubTable, nGlyphIndex, nStartGlyphIndex);
							num2 = 0;
							continue;
						case 5:
							goto IL_00E7;
						case 6:
							if (imageFormat == 8)
							{
								num2 = 2;
								continue;
							}
							num3 += 7U + nComponent * 4U;
							num2 = 9;
							continue;
						case 7:
							goto IL_0159;
						case 8:
							goto IL_0113;
						case 9:
							goto IL_0113;
						case 10:
							num2 = 5;
							continue;
						case 11:
							switch (num)
							{
							case 8:
							case 9:
								goto IL_00A0;
							default:
								num2 = 10;
								continue;
							}
							break;
						}
						break;
						IL_00A0:
						num2 = 4;
						continue;
						IL_0113:
						ebdtComponent.glyphCode = this.m_bufTable.GetUshort(num3);
						ebdtComponent.xOffset = this.m_bufTable.GetSbyte(num3 + 2U);
						ebdtComponent.yOffset = this.m_bufTable.GetSbyte(num3 + 3U);
						num2 = 7;
					}
				}
				IL_00E7:
				IL_0159:
				return ebdtComponent;
				IL_01B0:
				if (false)
				{
				}
				return ebdtComponent;
			}
			}
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x000F9064 File Offset: 0x000F8064
		public byte[] GetImageData(Table_EBLC.indexSubTable cIndexSubTable, uint nGlyphIndex, uint nStartGlyphIndex)
		{
			switch (0)
			{
			default:
			{
				byte[] array;
				for (;;)
				{
					ushort indexFormat = cIndexSubTable.header.indexFormat;
					int imageFormat = (int)cIndexSubTable.header.imageFormat;
					array = null;
					int num = 2;
					for (;;)
					{
						uint num2;
						uint num3;
						switch (num)
						{
						case 0:
							if (imageFormat == 7)
							{
								num = 5;
								continue;
							}
							goto IL_00D8;
						case 1:
						{
							if (num2 <= 0U)
							{
								num = 16;
								continue;
							}
							num3 = 0U;
							int num4 = imageFormat;
							num = 8;
							continue;
						}
						case 2:
							if (nGlyphIndex >= nStartGlyphIndex)
							{
								num = 9;
								continue;
							}
							return array;
						case 3:
							num = 13;
							continue;
						case 4:
							return array;
						case 5:
							goto IL_012C;
						case 6:
							num = 0;
							continue;
						case 7:
							num = 12;
							continue;
						case 8:
						{
							int num4;
							switch (num4)
							{
							case 1:
							case 2:
								num2 += 5U;
								num = 17;
								continue;
							default:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_020E;
								default:
									if (false)
									{
									}
									if (true)
									{
									}
									num = 3;
									continue;
								}
								break;
							}
							break;
						}
						case 9:
							num2 = this.ᜀ(cIndexSubTable, nGlyphIndex, nStartGlyphIndex);
							num = 1;
							continue;
						case 10:
							if (num3 > 0U)
							{
								num = 11;
								continue;
							}
							return array;
						case 11:
							array = new byte[num3];
							Buffer.BlockCopy(this.m_bufTable.GetBuffer(), (int)num2, array, 0, (int)num3);
							num = 4;
							continue;
						case 12:
							if (imageFormat != 6)
							{
								num = 6;
								continue;
							}
							goto IL_012C;
						case 13:
							goto IL_020E;
						case 14:
							if (imageFormat != 5)
							{
								num = 7;
								continue;
							}
							goto IL_00D8;
						case 15:
							goto IL_00D8;
						case 16:
							return array;
						case 17:
							goto IL_00D8;
						}
						break;
						IL_00D8:
						num3 = this.ᜀ(cIndexSubTable, nGlyphIndex, nStartGlyphIndex, num2);
						num = 10;
						continue;
						IL_012C:
						num2 += 8U;
						num = 15;
						continue;
						IL_020E:
						num = 14;
					}
				}
				return array;
			}
			}
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x000F9288 File Offset: 0x000F8288
		private uint ᜀ(Table_EBLC.indexSubTable A_0, uint A_1, uint A_2)
		{
			switch (0)
			{
			default:
			{
				uint num;
				Table_EBLC.indexSubTable4 indexSubTable;
				uint num4;
				uint num5;
				for (;;)
				{
					int indexFormat = (int)A_0.header.indexFormat;
					num = 0U;
					int num2 = indexFormat;
					int num3 = 2;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_01A1;
						case 1:
							goto IL_00C3;
						case 2:
							switch (num2)
							{
							case 1:
								goto IL_013C;
							case 2:
								goto IL_017F;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00A7;
								default:
									goto IL_0107;
								}
								break;
							case 4:
								indexSubTable = (Table_EBLC.indexSubTable4)A_0;
								num4 = 0U;
								num3 = 11;
								continue;
							case 5:
								num5 = 0U;
								num3 = 0;
								continue;
							default:
								num3 = 10;
								continue;
							}
							break;
						case 3:
							goto IL_01A1;
						case 4:
							goto IL_00C8;
						case 5:
							if ((uint)indexSubTable.GetCodeOffsetPair(num4).glyphCode == A_1)
							{
								num3 = 14;
								continue;
							}
							num4 += 1U;
							num3 = 4;
							continue;
						case 6:
							if (true)
							{
							}
							if (num5 >= ((Table_EBLC.indexSubTable5)A_0).numGlyphs)
							{
								num3 = 7;
								continue;
							}
							num3 = 9;
							continue;
						case 7:
							return num;
						case 8:
							if (num4 >= indexSubTable.numGlyphs)
							{
								num3 = 12;
								continue;
							}
							num3 = 5;
							continue;
						case 9:
							goto IL_00A7;
						case 10:
							num3 = 13;
							continue;
						case 11:
							goto IL_00C8;
						case 12:
							return num;
						case 13:
							return num;
						case 14:
							goto IL_0232;
						}
						break;
						IL_00A7:
						if ((uint)((Table_EBLC.indexSubTable5)A_0).GetGlyphCode(num5) == A_1)
						{
							num3 = 1;
							continue;
						}
						num5 += 1U;
						num3 = 3;
						continue;
						IL_00C8:
						num3 = 8;
						continue;
						IL_01A1:
						num3 = 6;
					}
				}
				IL_00C3:
				num = A_0.header.imageDataOffset + 4U + 8U + 4U;
				num += ((Table_EBLC.indexSubTable5)A_0).numGlyphs * 2U;
				return num + num5 * ((Table_EBLC.indexSubTable5)A_0).imageSize;
				IL_0107:
				if (false)
				{
				}
				return A_0.header.imageDataOffset + ((Table_EBLC.indexSubTable3)A_0).GetOffset(A_1 - A_2);
				IL_013C:
				return A_0.header.imageDataOffset + ((Table_EBLC.indexSubTable1)A_0).GetOffset(A_1 - A_2);
				IL_017F:
				num = A_0.header.imageDataOffset + 4U + 8U;
				return num + ((Table_EBLC.indexSubTable2)A_0).imageSize * (A_1 - A_2);
				IL_0232:
				return indexSubTable.header.imageDataOffset + (uint)indexSubTable.GetCodeOffsetPair(num4).offset;
			}
			}
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x000F951C File Offset: 0x000F851C
		private uint ᜀ(Table_EBLC.indexSubTable A_0, uint A_1, uint A_2, uint A_3)
		{
			switch (0)
			{
			default:
			{
				uint num;
				for (;;)
				{
					int indexFormat = (int)A_0.header.indexFormat;
					num = 0U;
					int num2 = indexFormat;
					int num3 = 4;
					for (;;)
					{
						uint num4;
						switch (num3)
						{
						case 0:
							goto IL_0103;
						case 1:
						{
							Table_EBLC.indexSubTable4 indexSubTable;
							if ((uint)indexSubTable.GetCodeOffsetPair(num4).glyphCode == A_1)
							{
								num3 = 5;
								continue;
							}
							goto IL_008B;
						}
						case 2:
							goto IL_0103;
						case 3:
						{
							Table_EBLC.indexSubTable4 indexSubTable;
							if (num4 >= indexSubTable.numGlyphs)
							{
								num3 = 8;
								continue;
							}
							if (true)
							{
							}
							num3 = 1;
							continue;
						}
						case 4:
							switch (num2)
							{
							case 1:
								goto IL_00CE;
							case 2:
								goto IL_0149;
							case 3:
								goto IL_0186;
							case 4:
							{
								Table_EBLC.indexSubTable4 indexSubTable = (Table_EBLC.indexSubTable4)A_0;
								num4 = 0U;
								num3 = 2;
								continue;
							}
							case 5:
								goto IL_0126;
							default:
								num3 = 6;
								continue;
							}
							break;
						case 5:
						{
							Table_EBLC.indexSubTable4 indexSubTable;
							num = indexSubTable.header.imageDataOffset + (uint)indexSubTable.GetCodeOffsetPair(num4 + 1U).offset;
							num -= A_3;
							num3 = 9;
							continue;
						}
						case 6:
							num3 = 7;
							continue;
						case 7:
							return num;
						case 8:
							return num;
						case 9:
							goto IL_008B;
						}
						break;
						IL_008B:
						num4 += 1U;
						num3 = 0;
						continue;
						IL_0103:
						num3 = 3;
					}
				}
				IL_00CE:
				num = A_0.header.imageDataOffset + ((Table_EBLC.indexSubTable1)A_0).GetOffset(A_1 + 1U - A_2);
				return num - A_3;
				IL_0126:
				return ((Table_EBLC.indexSubTable5)A_0).imageSize;
				IL_0149:
				return ((Table_EBLC.indexSubTable2)A_0).imageSize;
				IL_0186:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return num;
				default:
					if (false)
					{
					}
					num = A_0.header.imageDataOffset + ((Table_EBLC.indexSubTable3)A_0).GetOffset(A_1 + 1U - A_2);
					return num - A_3;
				}
				break;
			}
			}
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x000F96F0 File Offset: 0x000F86F0
		public ushort GetNumComponents(Table_EBLC.indexSubTable cIndexSubTable, uint nGlyphIndex, uint nStartGlyphIndex)
		{
			ushort num;
			uint num3;
			for (;;)
			{
				num = 0;
				ushort indexFormat = cIndexSubTable.header.indexFormat;
				int imageFormat = (int)cIndexSubTable.header.imageFormat;
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return num;
					case 1:
						if (imageFormat != 9)
						{
							num2 = 7;
							continue;
						}
						goto IL_00DD;
					case 2:
						goto IL_00D9;
					case 3:
						if (num3 == 0U)
						{
							num2 = 4;
							continue;
						}
						num2 = 5;
						continue;
					case 4:
						return num;
					case 5:
						if (imageFormat == 8)
						{
							num2 = 2;
							continue;
						}
						goto IL_0122;
					case 6:
						if (nGlyphIndex < nStartGlyphIndex)
						{
							num2 = 0;
							continue;
						}
						if (true)
						{
						}
						num3 = this.ᜀ(cIndexSubTable, nGlyphIndex, nStartGlyphIndex);
						num2 = 3;
						continue;
					case 7:
						return num;
					case 8:
						num2 = 1;
						continue;
					case 9:
						if (imageFormat != 8)
						{
							num2 = 8;
							continue;
						}
						goto IL_00DD;
					}
					break;
					IL_00DD:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return num;
					default:
						if (false)
						{
						}
						num2 = 6;
						break;
					}
				}
			}
			return num;
			IL_00D9:
			return this.m_bufTable.GetUshort(num3 + 5U + 1U);
			IL_0122:
			return this.m_bufTable.GetUshort(num3 + 8U);
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x000F9830 File Offset: 0x000F8830
		public Table_EBDT.smallGlyphMetrics GetSmallMetrics(Table_EBLC.indexSubTable cIndexSubTable, uint nGlyphIndex, uint nStartGlyphIndex)
		{
			switch (0)
			{
			default:
			{
				Table_EBDT.smallGlyphMetrics smallGlyphMetrics;
				for (;;)
				{
					smallGlyphMetrics = null;
					ushort indexFormat = cIndexSubTable.header.indexFormat;
					int imageFormat = (int)cIndexSubTable.header.imageFormat;
					int num = 5;
					for (;;)
					{
						switch (num)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0193;
							default:
								if (false)
								{
								}
								num = 10;
								continue;
							}
							break;
						case 1:
							goto IL_0193;
						case 2:
							if (nGlyphIndex >= nStartGlyphIndex)
							{
								num = 9;
								continue;
							}
							return smallGlyphMetrics;
						case 3:
							if (imageFormat != 2)
							{
								if (true)
								{
								}
								num = 0;
								continue;
							}
							goto IL_009C;
						case 4:
						{
							uint num2;
							smallGlyphMetrics = new Table_EBDT.smallGlyphMetrics
							{
								height = this.m_bufTable.GetByte(num2),
								width = this.m_bufTable.GetByte(num2 + 1U),
								BearingX = this.m_bufTable.GetSbyte(num2 + 2U),
								BearingY = this.m_bufTable.GetSbyte(num2 + 3U),
								Advance = this.m_bufTable.GetByte(num2 + 4U)
							};
							num = 8;
							continue;
						}
						case 5:
							if (imageFormat != 1)
							{
								num = 6;
								continue;
							}
							goto IL_009C;
						case 6:
							num = 3;
							continue;
						case 7:
						{
							uint num2;
							if (num2 != 0U)
							{
								num = 4;
								continue;
							}
							return smallGlyphMetrics;
						}
						case 8:
							return smallGlyphMetrics;
						case 9:
						{
							uint num2 = this.ᜀ(cIndexSubTable, nGlyphIndex, nStartGlyphIndex);
							num = 7;
							continue;
						}
						case 10:
							if (imageFormat == 8)
							{
								num = 1;
								continue;
							}
							return smallGlyphMetrics;
						}
						break;
						IL_009C:
						num = 2;
						continue;
						IL_0193:
						goto IL_009C;
					}
				}
				return smallGlyphMetrics;
			}
			}
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06001314 RID: 4884 RVA: 0x000F99E0 File Offset: 0x000F89E0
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

		// Token: 0x02000306 RID: 774
		public class bigGlyphMetrics : ICloneable
		{
			// Token: 0x06001315 RID: 4885 RVA: 0x000F9A28 File Offset: 0x000F8A28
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
				return new Table_EBDT.bigGlyphMetrics
				{
					height = this.height,
					width = this.width,
					horiBearingX = this.horiBearingX,
					horiBearingY = this.horiBearingY,
					horiAdvance = this.horiAdvance,
					vertBearingX = this.vertBearingX,
					vertBearingY = this.vertBearingY,
					vertAdvance = this.vertAdvance
				};
			}

			// Token: 0x040012F2 RID: 4850
			public const ushort bufSize = 8;

			// Token: 0x040012F3 RID: 4851
			public byte height;

			// Token: 0x040012F4 RID: 4852
			public byte horiAdvance;

			// Token: 0x040012F5 RID: 4853
			public sbyte horiBearingX;

			// Token: 0x040012F6 RID: 4854
			public sbyte horiBearingY;

			// Token: 0x040012F7 RID: 4855
			public byte vertAdvance;

			// Token: 0x040012F8 RID: 4856
			public sbyte vertBearingX;

			// Token: 0x040012F9 RID: 4857
			public sbyte vertBearingY;

			// Token: 0x040012FA RID: 4858
			public byte width;

			// Token: 0x02000307 RID: 775
			public enum FieldOffsets
			{
				// Token: 0x040012FC RID: 4860
				height,
				// Token: 0x040012FD RID: 4861
				width,
				// Token: 0x040012FE RID: 4862
				horiBearingX,
				// Token: 0x040012FF RID: 4863
				horiBearingY,
				// Token: 0x04001300 RID: 4864
				horiAdvance,
				// Token: 0x04001301 RID: 4865
				vertBearingX,
				// Token: 0x04001302 RID: 4866
				vertBearingY,
				// Token: 0x04001303 RID: 4867
				vertAdvance
			}
		}

		// Token: 0x02000308 RID: 776
		public class EBDT_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06001317 RID: 4887 RVA: 0x000F9AE0 File Offset: 0x000F8AE0
			public EBDT_cache(Table_EBDT OwnerTable)
			{
				this.m_version = OwnerTable.version;
			}

			// Token: 0x06001318 RID: 4888 RVA: 0x000F9B00 File Offset: 0x000F8B00
			public override OpenTypeTable GenerateTable()
			{
				int num = 6;
				if (this.m_newbuf == null)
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
						break;
					}
					throw new ArgumentNullException(PdfNamedAction.b("솃쒅첇\ude89겋\ued8d\uf18f\uf191ﲓ\uf395뢗\uf899\ue99b\uf89d욟잡횣蚥욧쾩즫쪭쎯銱삳\ud9b5颷\ud8b9\ud9bb麽뎿ꟁ냃\ue6c5\uaac7돉\ueccb뫍룏럑\uf4d3鏕髗雙鿛ﻝ菟菡蟣軥跧쫩諫蟭苯臱胳\ud8f5", num));
				}
				this.m_newbuf.SetFixed(this.m_version, 0U);
				return new Table_EBDT(PdfNamedAction.b("솃쒅첇\ude89", num), this.m_newbuf);
			}

			// Token: 0x06001319 RID: 4889 RVA: 0x000F9B94 File Offset: 0x000F8B94
			public void setCache(MBOBuffer newbuf)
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
				this.m_newbuf = newbuf;
			}

			// Token: 0x04001304 RID: 4868
			private string \u25D8\u00A8\u008D\u0091;

			// Token: 0x04001305 RID: 4869
			protected MBOBuffer m_newbuf;

			// Token: 0x04001306 RID: 4870
			private bool[] \u2460ª\u008A\u007F;

			// Token: 0x04001307 RID: 4871
			private string[] \u25D9\u0096\u0092\u009B;

			// Token: 0x04001308 RID: 4872
			private int[] \u2460\u00A6\u00A2\u007F;

			// Token: 0x04001309 RID: 4873
			protected OTFixed m_version;
		}

		// Token: 0x02000309 RID: 777
		public class ebdtComponent : ICloneable
		{
			// Token: 0x0600131A RID: 4890 RVA: 0x000F9BD8 File Offset: 0x000F8BD8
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
				return new Table_EBDT.ebdtComponent
				{
					glyphCode = this.glyphCode,
					xOffset = this.xOffset,
					yOffset = this.yOffset
				};
			}

			// Token: 0x0400130A RID: 4874
			public const ushort bufSize = 4;

			// Token: 0x0400130B RID: 4875
			public ushort glyphCode;

			// Token: 0x0400130C RID: 4876
			public sbyte xOffset;

			// Token: 0x0400130D RID: 4877
			public sbyte yOffset;

			// Token: 0x0200030A RID: 778
			public enum FieldOffsets
			{
				// Token: 0x0400130F RID: 4879
				glyphCode,
				// Token: 0x04001310 RID: 4880
				xOffset = 2,
				// Token: 0x04001311 RID: 4881
				yOffset
			}
		}

		// Token: 0x0200030B RID: 779
		public enum FieldOffsets
		{
			// Token: 0x04001313 RID: 4883
			StartOfData = 4,
			// Token: 0x04001314 RID: 4884
			version = 0
		}

		// Token: 0x0200030C RID: 780
		public class smallGlyphMetrics : ICloneable
		{
			// Token: 0x0600131C RID: 4892 RVA: 0x000F9C54 File Offset: 0x000F8C54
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
				return new Table_EBDT.smallGlyphMetrics
				{
					height = this.height,
					width = this.width,
					BearingX = this.BearingX,
					BearingY = this.BearingY,
					Advance = this.Advance
				};
			}

			// Token: 0x04001315 RID: 4885
			public const ushort bufSize = 5;

			// Token: 0x04001316 RID: 4886
			public byte Advance;

			// Token: 0x04001317 RID: 4887
			public sbyte BearingX;

			// Token: 0x04001318 RID: 4888
			public sbyte BearingY;

			// Token: 0x04001319 RID: 4889
			public byte height;

			// Token: 0x0400131A RID: 4890
			public byte width;

			// Token: 0x0200030D RID: 781
			public enum FieldOffsets
			{
				// Token: 0x0400131C RID: 4892
				height,
				// Token: 0x0400131D RID: 4893
				width,
				// Token: 0x0400131E RID: 4894
				BearingX,
				// Token: 0x0400131F RID: 4895
				BearingY,
				// Token: 0x04001320 RID: 4896
				Advance
			}
		}
	}
}
