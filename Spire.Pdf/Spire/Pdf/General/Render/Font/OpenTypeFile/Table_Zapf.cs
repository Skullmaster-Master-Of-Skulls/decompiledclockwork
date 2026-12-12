using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x020001E4 RID: 484
	public class Table_Zapf : OpenTypeTable
	{
		// Token: 0x06000D8D RID: 3469 RVA: 0x000CF8F0 File Offset: 0x000CE8F0
		public Table_Zapf(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x000CF908 File Offset: 0x000CE908
		public override OpenTypeTable.DataCache GetCache()
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0024:
				if (true)
				{
				}
				goto IL_0040;
			default:
				if (false)
				{
				}
				num = 1;
				break;
			}
			for (;;)
			{
				IL_002E:
				switch (num)
				{
				case 0:
					goto IL_006F;
				case 1:
					goto IL_0024;
				case 2:
					this.m_cache = new Table_Zapf.Zapf_cache();
					num = 0;
					continue;
				}
				goto IL_0040;
			}
			IL_006F:
			goto IL_0071;
			IL_0040:
			if (this.m_cache == null)
			{
				num = 2;
				goto IL_002E;
			}
			IL_0071:
			return this.m_cache;
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x000CF98C File Offset: 0x000CE98C
		public Table_Zapf.GlyphInfo GetGlyphInfo(uint iGlyph, OTFont fontOwner)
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
			return new Table_Zapf.GlyphInfo(this.GetGlyphInfoOffset(iGlyph, fontOwner), this.m_bufTable);
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x000CF9DC File Offset: 0x000CE9DC
		public uint GetGlyphInfoOffset(uint iGlyph, OTFont fontOwner)
		{
			int num = 4;
			if (iGlyph >= (uint)fontOwner.GetMaxpNumGlyphs())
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
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ueb81쎃\uea85\uf187憎\ue48b", num));
				}
			}
			return this.m_bufTable.GetUint(8U + iGlyph * 4U);
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000D91 RID: 3473 RVA: 0x000CFA50 File Offset: 0x000CEA50
		public uint extraInfo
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
				return this.m_bufTable.GetUint(4U);
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000D92 RID: 3474 RVA: 0x000CFA98 File Offset: 0x000CEA98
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

		// Token: 0x020001E5 RID: 485
		public class FeatureInfo
		{
			// Token: 0x06000D93 RID: 3475 RVA: 0x000CFAE0 File Offset: 0x000CEAE0
			public FeatureInfo(uint offset, MBOBuffer bufTable)
			{
				this.ᜁ = offset;
				this.ᜀ = bufTable;
			}

			// Token: 0x04000DF2 RID: 3570
			private MBOBuffer ᜀ;

			// Token: 0x04000DF3 RID: 3571
			private uint ᜁ;

			// Token: 0x020001E6 RID: 486
			public enum FieldOffsets
			{
				// Token: 0x04000DF5 RID: 3573
				context,
				// Token: 0x04000DF6 RID: 3574
				nAATFeatures = 2,
				// Token: 0x04000DF7 RID: 3575
				sfntFontRunFeature = 4
			}
		}

		// Token: 0x020001E7 RID: 487
		public enum FieldOffsets
		{
			// Token: 0x04000DF9 RID: 3577
			extraInfo = 4,
			// Token: 0x04000DFA RID: 3578
			offsets = 8,
			// Token: 0x04000DFB RID: 3579
			version = 0
		}

		// Token: 0x020001E8 RID: 488
		public class GlyphInfo
		{
			// Token: 0x06000D94 RID: 3476 RVA: 0x000CFB04 File Offset: 0x000CEB04
			public GlyphInfo(uint offset, MBOBuffer bufTable)
			{
				this.ᜁ = offset;
				this.ᜀ = bufTable;
			}

			// Token: 0x06000D95 RID: 3477 RVA: 0x000CFB28 File Offset: 0x000CEB28
			public Table_Zapf.KindName GetKindName(uint i)
			{
				int num = 5;
				uint num3;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
					{
						if ((long)num2 >= (long)((ulong)i))
						{
							num = 2;
							continue;
						}
						Table_Zapf.KindName kindName = new Table_Zapf.KindName(num3, this.ᜀ);
						num3 += kindName.GetLength();
						num2++;
						num = 3;
						continue;
					}
					case 1:
						goto IL_0039;
					case 2:
						goto IL_00D7;
					case 3:
						goto IL_00BB;
					case 4:
						goto IL_00BB;
					}
					if (i >= (uint)this.nNames)
					{
						num = 1;
						continue;
					}
					num3 = (uint)((ulong)(this.ᜁ + 10U) + (ulong)((long)(this.n16BitUnicodes * 2)) + 2UL);
					num2 = 0;
					num = 4;
					continue;
					IL_00BB:
					num = 0;
				}
				IL_0039:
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
					break;
				}
				throw new ArgumentOutOfRangeException();
				IL_00D7:
				return new Table_Zapf.KindName(num3, this.ᜀ);
			}

			// Token: 0x06000D96 RID: 3478 RVA: 0x000CFC1C File Offset: 0x000CEC1C
			public ushort GetUnicodeCodePoint(uint i)
			{
				if (i >= (uint)this.n16BitUnicodes)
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
					throw new ArgumentOutOfRangeException();
				}
				return this.ᜀ.GetUshort(this.ᜁ + 10U + i * 2U);
			}

			// Token: 0x17000452 RID: 1106
			// (get) Token: 0x06000D97 RID: 3479 RVA: 0x000CFC80 File Offset: 0x000CEC80
			public uint featOffset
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
					return this.ᜀ.GetUint(this.ᜁ + 4U);
				}
			}

			// Token: 0x17000453 RID: 1107
			// (get) Token: 0x06000D98 RID: 3480 RVA: 0x000CFCD0 File Offset: 0x000CECD0
			public uint groupOffset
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
					return this.ᜀ.GetUint(this.ᜁ);
				}
			}

			// Token: 0x17000454 RID: 1108
			// (get) Token: 0x06000D99 RID: 3481 RVA: 0x000CFD1C File Offset: 0x000CED1C
			public ushort n16BitUnicodes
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
					return this.ᜀ.GetUshort(this.ᜁ + 8U);
				}
			}

			// Token: 0x17000455 RID: 1109
			// (get) Token: 0x06000D9A RID: 3482 RVA: 0x000CFD6C File Offset: 0x000CED6C
			public ushort nNames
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
					return this.ᜀ.GetUshort(this.ᜁ + 10U + (uint)(this.n16BitUnicodes * 2));
				}
			}

			// Token: 0x04000DFC RID: 3580
			private MBOBuffer ᜀ;

			// Token: 0x04000DFD RID: 3581
			private uint ᜁ;

			// Token: 0x020001E9 RID: 489
			public enum FieldOffsets
			{
				// Token: 0x04000DFF RID: 3583
				featOffset = 4,
				// Token: 0x04000E00 RID: 3584
				groupOffset = 0,
				// Token: 0x04000E01 RID: 3585
				n16BitUnicodes = 8,
				// Token: 0x04000E02 RID: 3586
				unicodes = 10
			}
		}

		// Token: 0x020001EA RID: 490
		public class GroupInfo
		{
			// Token: 0x06000D9B RID: 3483 RVA: 0x000CFDC4 File Offset: 0x000CEDC4
			public GroupInfo(uint offset, MBOBuffer bufTable)
			{
				this.ᜁ = offset;
				this.ᜀ = bufTable;
			}

			// Token: 0x06000D9C RID: 3484 RVA: 0x000CFDE8 File Offset: 0x000CEDE8
			public ushort Get16BitFlag(uint i)
			{
				int num = 16;
				int num2 = 3;
				uint num4;
				for (;;)
				{
					uint num3;
					switch (num2)
					{
					case 0:
						goto IL_00C2;
					case 1:
						goto IL_00DF;
					case 2:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C2;
						default:
							goto IL_00A8;
						}
						break;
					case 4:
					{
						if (num3 >= i)
						{
							num2 = 1;
							continue;
						}
						num4 += 2U;
						Table_Zapf.NamedGroup namedGroup = new Table_Zapf.NamedGroup(num4, this.ᜀ);
						num4 += namedGroup.GetLength();
						num3 += 1U;
						num2 = 0;
						continue;
					}
					case 5:
						goto IL_00C2;
					}
					if (!this.PrecededBy16BitFlag())
					{
						num2 = 2;
						continue;
					}
					num4 = this.ᜁ + 2U;
					num3 = 0U;
					num2 = 5;
					continue;
					IL_00C2:
					num2 = 4;
				}
				IL_00A8:
				if (false)
				{
				}
				throw new InvalidOperationException(PdfNamedAction.b("\ue78dﺏ\ue491\uf593歹\uf197ﺙ벛ﾝ풟횡솣쮥\ud8a7\udea9貫\udaad\udfaf銱튳펵첷\ud9b9풻麽\uf1bf\uf4c1\ue4c3蓅ꇇ뻉\ueccb裍볏돑돓", num));
				IL_00DF:
				return this.ᜀ.GetUshort(num4);
			}

			// Token: 0x06000D9D RID: 3485 RVA: 0x000CFEE4 File Offset: 0x000CEEE4
			public Table_Zapf.NamedGroup GetGroup(uint i)
			{
				int num = 3;
				uint num3;
				for (;;)
				{
					uint num2;
					switch (num)
					{
					case 0:
						if (num2 >= i)
						{
							num = 9;
							continue;
						}
						num = 8;
						continue;
					case 1:
						num3 += 2U;
						num = 10;
						continue;
					case 2:
						goto IL_0051;
					case 4:
						if (this.PrecededBy16BitFlag())
						{
							num = 5;
							continue;
						}
						goto IL_014A;
					case 5:
						num3 += 2U;
						num = 6;
						continue;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009C;
						default:
							goto IL_00DB;
						}
						break;
					case 7:
						goto IL_0056;
					case 8:
						if (this.PrecededBy16BitFlag())
						{
							num = 1;
							continue;
						}
						goto IL_006F;
					case 9:
						num = 4;
						continue;
					case 10:
						goto IL_006F;
					case 11:
						goto IL_009C;
					}
					if (i >= (uint)this.ActualNumberOfGroups)
					{
						num = 2;
						continue;
					}
					num3 = this.ᜁ + 2U;
					num2 = 0U;
					num = 7;
					continue;
					IL_0056:
					num = 0;
					continue;
					IL_009C:
					goto IL_0056;
					IL_006F:
					if (true)
					{
					}
					Table_Zapf.NamedGroup namedGroup = new Table_Zapf.NamedGroup(num3, this.ᜀ);
					num3 += namedGroup.GetLength();
					num2 += 1U;
					num = 11;
				}
				IL_0051:
				throw new ArgumentOutOfRangeException();
				IL_00DB:
				if (false)
				{
				}
				IL_014A:
				return new Table_Zapf.NamedGroup(num3, this.ᜀ);
			}

			// Token: 0x06000D9E RID: 3486 RVA: 0x000D0048 File Offset: 0x000CF048
			public bool PrecededBy16BitFlag()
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
				return (this.nGroups & 32768) == 32768;
			}

			// Token: 0x17000456 RID: 1110
			// (get) Token: 0x06000D9F RID: 3487 RVA: 0x000D0098 File Offset: 0x000CF098
			public ushort ActualNumberOfGroups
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
					return this.nGroups & 16383;
				}
			}

			// Token: 0x17000457 RID: 1111
			// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x000D00E0 File Offset: 0x000CF0E0
			public ushort nGroups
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
					return this.ᜀ.GetUshort(this.ᜁ);
				}
			}

			// Token: 0x04000E03 RID: 3587
			private int \u25D8\u009E\u0089\u0098;

			// Token: 0x04000E04 RID: 3588
			private MBOBuffer ᜀ;

			// Token: 0x04000E05 RID: 3589
			private byte[] \u25D9\u0092\u009F\u00A6;

			// Token: 0x04000E06 RID: 3590
			private string[] \u2460\u0098\u008E\u00A5;

			// Token: 0x04000E07 RID: 3591
			private string \u25D9\u0096\u00A6\u0091;

			// Token: 0x04000E08 RID: 3592
			private uint ᜁ;
		}

		// Token: 0x020001EB RID: 491
		public class GroupInfoGroup
		{
			// Token: 0x06000DA1 RID: 3489 RVA: 0x000D012C File Offset: 0x000CF12C
			public GroupInfoGroup(uint offset, MBOBuffer bufTable)
			{
				this.ᜁ = offset;
				this.ᜀ = bufTable;
			}

			// Token: 0x06000DA2 RID: 3490 RVA: 0x000D0150 File Offset: 0x000CF150
			public uint GetGroupOffset(uint i)
			{
				if (i >= (uint)this.ActualNumberOfGroups)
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
					IL_0039:
					throw new ArgumentOutOfRangeException();
				}
				return this.ᜀ.GetUint(this.ᜁ + 4U + i * 4U);
			}

			// Token: 0x17000458 RID: 1112
			// (get) Token: 0x06000DA3 RID: 3491 RVA: 0x000D01B4 File Offset: 0x000CF1B4
			public ushort ActualNumberOfGroups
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
					return this.nGroups & 16383;
				}
			}

			// Token: 0x17000459 RID: 1113
			// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x000D01FC File Offset: 0x000CF1FC
			public ushort nGroups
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
					return this.ᜀ.GetUshort(this.ᜁ);
				}
			}

			// Token: 0x1700045A RID: 1114
			// (get) Token: 0x06000DA5 RID: 3493 RVA: 0x000D0248 File Offset: 0x000CF248
			public ushort padding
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
					return this.ᜀ.GetUshort(this.ᜁ + 2U);
				}
			}

			// Token: 0x04000E09 RID: 3593
			private MBOBuffer ᜀ;

			// Token: 0x04000E0A RID: 3594
			private uint ᜁ;

			// Token: 0x020001EC RID: 492
			public enum FieldOffsets
			{
				// Token: 0x04000E0C RID: 3596
				groupOffsets = 4,
				// Token: 0x04000E0D RID: 3597
				nGroups = 0,
				// Token: 0x04000E0E RID: 3598
				padding = 2
			}
		}

		// Token: 0x020001ED RID: 493
		public class KindName
		{
			// Token: 0x06000DA6 RID: 3494 RVA: 0x000D0298 File Offset: 0x000CF298
			public KindName(uint offset, MBOBuffer bufTable)
			{
				this.ᜁ = offset;
				this.ᜀ = bufTable;
			}

			// Token: 0x06000DA7 RID: 3495 RVA: 0x000D02BC File Offset: 0x000CF2BC
			public ushort Get2byteValue()
			{
				int num = 0;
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
						case 1:
							num = 2;
							continue;
						case 2:
							if (this.Type > 127)
							{
								num = 3;
								continue;
							}
							goto IL_0084;
						case 3:
							goto IL_0082;
						}
						break;
					}
					IL_0044:
					if (this.Type >= 64)
					{
						num = 1;
						continue;
					}
					break;
					goto IL_0044;
				}
				IL_0062:
				throw new InvalidOperationException();
				IL_0082:
				goto IL_0062;
				IL_0084:
				return this.ᜀ.GetUshort(this.ᜁ + 1U);
			}

			// Token: 0x06000DA8 RID: 3496 RVA: 0x000D0360 File Offset: 0x000CF360
			public uint GetLength()
			{
				int num = 11;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_004D;
					case 1:
						if (this.Type < 128)
						{
							return 3U;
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
					case 2:
						goto IL_009C;
					}
					IL_0033:
					if (this.Type < 64)
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					num2 = 1;
					continue;
					goto IL_0033;
				}
				IL_004D:
				return (uint)(2 + this.PascalStringLength);
				IL_009C:
				throw new InvalidOperationException(PdfNamedAction.b("\ue088\ue78a\ue18c\uea8e\uf690\uf292璉랖튘\uf29a\uf39cﮞ\uefa0슢좤슦螨ﾪ풬\udfae풰", num));
			}

			// Token: 0x06000DA9 RID: 3497 RVA: 0x000D0418 File Offset: 0x000CF418
			public string GetString()
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_008F:
					goto IL_00A9;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
				for (;;)
				{
					IL_0030:
					switch (num)
					{
					case 0:
						goto IL_00A1;
					case 1:
					{
						string text;
						return text;
					}
					case 3:
						goto IL_008F;
					case 4:
						goto IL_0060;
					case 5:
					{
						if (true)
						{
						}
						uint num2;
						if (num2 >= (uint)this.PascalStringLength)
						{
							num = 1;
							continue;
						}
						string text;
						text += (char)this.ᜀ.GetByte(this.ᜁ + 2U + num2);
						num2 += 1U;
						num = 3;
						continue;
					}
					}
					if (this.Type >= 64)
					{
						num = 4;
					}
					else
					{
						string text = "";
						uint num2 = 0U;
						num = 0;
					}
				}
				IL_0060:
				throw new InvalidOperationException();
				IL_00A1:
				IL_00A9:
				num = 5;
				goto IL_0030;
			}

			// Token: 0x1700045B RID: 1115
			// (get) Token: 0x06000DAA RID: 3498 RVA: 0x000D04F8 File Offset: 0x000CF4F8
			public byte PascalStringLength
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
					return this.ᜀ.GetByte(this.ᜁ + 1U);
				}
			}

			// Token: 0x1700045C RID: 1116
			// (get) Token: 0x06000DAB RID: 3499 RVA: 0x000D0548 File Offset: 0x000CF548
			public byte Type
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
					return this.ᜀ.GetByte(this.ᜁ);
				}
			}

			// Token: 0x04000E0F RID: 3599
			private byte \u2593\u0097\u008F\u00A2;

			// Token: 0x04000E10 RID: 3600
			private float[] \u2609\u00A5\u0087\u0089;

			// Token: 0x04000E11 RID: 3601
			private MBOBuffer ᜀ;

			// Token: 0x04000E12 RID: 3602
			private string \u2593\u0084\u00AD\u0095;

			// Token: 0x04000E13 RID: 3603
			private uint ᜁ;
		}

		// Token: 0x020001EE RID: 494
		public class NamedGroup
		{
			// Token: 0x06000DAC RID: 3500 RVA: 0x000D0594 File Offset: 0x000CF594
			public NamedGroup(uint offset, MBOBuffer bufTable)
			{
				this.ᜁ = offset;
				this.ᜀ = bufTable;
			}

			// Token: 0x06000DAD RID: 3501 RVA: 0x000D05B8 File Offset: 0x000CF5B8
			public ushort GetGlyphIndex(uint i)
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
					if (i < (uint)this.nGlyphs)
					{
						return this.ᜀ.GetUshort(this.ᜁ + 4U + i * 2U);
					}
					break;
				}
				throw new ArgumentOutOfRangeException();
			}

			// Token: 0x06000DAE RID: 3502 RVA: 0x000D061C File Offset: 0x000CF61C
			public uint GetLength()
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
				return (uint)(4 + this.nGlyphs * 2);
			}

			// Token: 0x1700045D RID: 1117
			// (get) Token: 0x06000DAF RID: 3503 RVA: 0x000D0664 File Offset: 0x000CF664
			public ushort nameIndex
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
					return this.ᜀ.GetUshort(this.ᜁ);
				}
			}

			// Token: 0x1700045E RID: 1118
			// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x000D06B0 File Offset: 0x000CF6B0
			public ushort nGlyphs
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
					return this.ᜀ.GetUshort(this.ᜁ + 2U);
				}
			}

			// Token: 0x04000E14 RID: 3604
			private MBOBuffer ᜀ;

			// Token: 0x04000E15 RID: 3605
			private uint ᜁ;

			// Token: 0x020001EF RID: 495
			public enum FieldOffsets
			{
				// Token: 0x04000E17 RID: 3607
				glyphs = 4,
				// Token: 0x04000E18 RID: 3608
				nameIndex = 0,
				// Token: 0x04000E19 RID: 3609
				nGlyphs = 2
			}
		}

		// Token: 0x020001F0 RID: 496
		public class Zapf_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06000DB1 RID: 3505 RVA: 0x000D0700 File Offset: 0x000CF700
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
