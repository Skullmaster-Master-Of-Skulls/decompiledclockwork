using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x0200022E RID: 558
	public class Table_post : OpenTypeTable
	{
		// Token: 0x06000ED3 RID: 3795 RVA: 0x000DAAC0 File Offset: 0x000D9AC0
		public Table_post(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
			this.m_nameOffsets = null;
			if (this.Version.GetUint() == 131072U && base.GetLength() >= 34U)
			{
				this.m_nNumberOfStrings = 0U;
				uint num;
				uint num2;
				for (num = (uint)(34 + this.numberOfGlyphs * 2); num < base.GetLength(); num += num2 + 1U)
				{
					this.m_nNumberOfStrings += 1U;
					num2 = (uint)this.m_bufTable.GetByte(num);
				}
				this.m_nameOffsets = new uint[this.m_nNumberOfStrings];
				num = (uint)(34 + this.numberOfGlyphs * 2);
				for (uint num3 = 0U; num3 < this.m_nNumberOfStrings; num3 += 1U)
				{
					this.m_nameOffsets[(int)((UIntPtr)num3)] = num;
					num2 = (uint)this.m_bufTable.GetByte(num);
					num += num2 + 1U;
				}
			}
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x000DABA0 File Offset: 0x000D9BA0
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 2;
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
						goto IL_0070;
					case 1:
						this.m_cache = new Table_post.post_cache(this);
						num = 0;
						continue;
					}
					if (this.m_cache != null)
					{
						goto IL_0072;
					}
					break;
				}
				num = 1;
			}
			IL_0070:
			IL_0072:
			return this.m_cache;
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x000DAC28 File Offset: 0x000D9C28
		public ushort GetGlyphNameIndex(ushort iGlyph)
		{
			for (;;)
			{
				OTFixed version = this.Version;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (iGlyph >= this.numberOfGlyphs)
						{
							num = 3;
							continue;
						}
						goto IL_0097;
					case 1:
						goto IL_006B;
					case 2:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0091;
						default:
							if (false)
							{
							}
							if (version.GetUint() != 131072U)
							{
								num = 1;
								continue;
							}
							num = 0;
							continue;
						}
						break;
					case 3:
						goto IL_008F;
					}
					break;
				}
			}
			IL_006B:
			goto IL_0091;
			IL_008F:
			throw new ArgumentOutOfRangeException();
			IL_0091:
			throw new InvalidOperationException();
			IL_0097:
			return this.m_bufTable.GetUshort((uint)(34 + iGlyph * 2));
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x000DACE0 File Offset: 0x000D9CE0
		public ushort GetGlyphNameIndex(string name)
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
						goto IL_0084;
					case 1:
						goto IL_0084;
					case 2:
						return 0;
					case 3:
						if (this.GetNameString(num) == name)
						{
							num2 = 5;
							continue;
						}
						goto IL_002C;
					case 4:
						if (true)
						{
						}
						if (num >= this.NumberOfStrings)
						{
							num2 = 2;
							continue;
						}
						num2 = 3;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002C;
						default:
							goto IL_005A;
						}
						break;
					}
					break;
					IL_002C:
					num += 1U;
					num2 = 1;
					continue;
					IL_0084:
					num2 = 4;
				}
			}
			IL_005A:
			if (false)
			{
			}
			return (ushort)num;
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x000DAD9C File Offset: 0x000D9D9C
		public byte[] GetName(uint i)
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
				if (this.Version.GetUint() != 131072U)
				{
					if (true)
					{
					}
					throw new InvalidOperationException();
				}
				break;
			}
			uint @byte = (uint)this.m_bufTable.GetByte(this.m_nameOffsets[(int)((UIntPtr)i)]);
			byte[] array = new byte[@byte + 1U];
			Buffer.BlockCopy(this.m_bufTable.GetBuffer(), (int)this.m_nameOffsets[(int)((UIntPtr)i)], array, 0, (int)(@byte + 1U));
			return array;
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x000DAE34 File Offset: 0x000D9E34
		public string GetNameString(uint i)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					OTFixed version = this.Version;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (version.GetUint() == 131072U)
							{
								string text = "";
								byte[] name = this.GetName(i);
								int num2 = 1;
								if (true)
								{
								}
								num = 1;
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
								num = 2;
								continue;
							}
							break;
						case 1:
							goto IL_00CB;
						case 2:
							goto IL_0072;
						case 3:
						{
							string text;
							return text;
						}
						case 4:
						{
							byte[] name;
							int num2;
							if (num2 > (int)name[0])
							{
								num = 3;
								continue;
							}
							string text;
							text += (char)name[num2];
							num2++;
							num = 5;
							continue;
						}
						case 5:
							goto IL_00CB;
						}
						break;
						IL_00CB:
						num = 4;
					}
				}
				IL_0072:
				throw new InvalidOperationException();
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000ED9 RID: 3801 RVA: 0x000DAF30 File Offset: 0x000D9F30
		public uint isFixedPitch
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
				return this.m_bufTable.GetUint(12U);
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000EDA RID: 3802 RVA: 0x000DAF78 File Offset: 0x000D9F78
		public OTFixed italicAngle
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
				return this.m_bufTable.GetFixed(4U);
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000EDB RID: 3803 RVA: 0x000DAFC0 File Offset: 0x000D9FC0
		public uint maxMemType1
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
				return this.m_bufTable.GetUint(28U);
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x000DB008 File Offset: 0x000DA008
		public uint maxMemType42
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
				return this.m_bufTable.GetUint(20U);
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000EDD RID: 3805 RVA: 0x000DB050 File Offset: 0x000DA050
		public uint minMemType1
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
				return this.m_bufTable.GetUint(24U);
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06000EDE RID: 3806 RVA: 0x000DB098 File Offset: 0x000DA098
		public uint minMemType42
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
				return this.m_bufTable.GetUint(16U);
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06000EDF RID: 3807 RVA: 0x000DB0E0 File Offset: 0x000DA0E0
		public ushort numberOfGlyphs
		{
			get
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
					if (this.Version.GetUint() != 131072U)
					{
						throw new InvalidOperationException();
					}
					break;
				}
				return this.m_bufTable.GetUshort(32U);
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x000DB148 File Offset: 0x000DA148
		public uint NumberOfStrings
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
				return this.m_nNumberOfStrings;
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000EE1 RID: 3809 RVA: 0x000DB18C File Offset: 0x000DA18C
		public short underlinePosition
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
				return this.m_bufTable.GetShort(8U);
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000EE2 RID: 3810 RVA: 0x000DB1D4 File Offset: 0x000DA1D4
		public short underlineThickness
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

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000EE3 RID: 3811 RVA: 0x000DB21C File Offset: 0x000DA21C
		public OTFixed Version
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
				return this.m_bufTable.GetFixed(0U);
			}
		}

		// Token: 0x04000F7D RID: 3965
		protected uint[] m_nameOffsets;

		// Token: 0x04000F7E RID: 3966
		protected uint m_nNumberOfStrings;

		// Token: 0x0200022F RID: 559
		public enum FieldOffsets
		{
			// Token: 0x04000F80 RID: 3968
			isFixedPitch = 12,
			// Token: 0x04000F81 RID: 3969
			italicAngle = 4,
			// Token: 0x04000F82 RID: 3970
			maxMemType1 = 28,
			// Token: 0x04000F83 RID: 3971
			maxMemType42 = 20,
			// Token: 0x04000F84 RID: 3972
			minMemType1 = 24,
			// Token: 0x04000F85 RID: 3973
			minMemType42 = 16,
			// Token: 0x04000F86 RID: 3974
			underlinePosition = 8,
			// Token: 0x04000F87 RID: 3975
			underlineThickness = 10,
			// Token: 0x04000F88 RID: 3976
			Version = 0
		}

		// Token: 0x02000230 RID: 560
		public enum FieldOffsetsVer2
		{
			// Token: 0x04000F8A RID: 3978
			glyphNameIndex = 34,
			// Token: 0x04000F8B RID: 3979
			numberOfGlyphs = 32
		}

		// Token: 0x02000231 RID: 561
		public class post_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06000EE4 RID: 3812 RVA: 0x000DB264 File Offset: 0x000DA264
			public post_cache(Table_post OwnerTable)
			{
				this.m_Version = OwnerTable.Version;
				this.m_italicAngle = OwnerTable.italicAngle;
				this.m_underlinePosition = OwnerTable.underlinePosition;
				this.m_underlineThickness = OwnerTable.underlineThickness;
				this.m_isFixedPitch = OwnerTable.isFixedPitch;
				this.m_minMemType42 = OwnerTable.minMemType42;
				this.m_maxMemType42 = OwnerTable.maxMemType42;
				this.m_minMemType1 = OwnerTable.minMemType1;
				this.m_maxMemType1 = OwnerTable.maxMemType1;
				if (this.m_Version.GetUint() == 131072U)
				{
					this.m_numberOfGlyphs = OwnerTable.numberOfGlyphs;
					this.m_glyphNameIndex = new ArrayList((int)this.m_numberOfGlyphs);
					for (ushort num = 0; num < this.m_numberOfGlyphs; num += 1)
					{
						this.m_glyphNameIndex.Add(OwnerTable.GetGlyphNameIndex(num));
					}
					this.m_names = new ArrayList((int)OwnerTable.NumberOfStrings);
					for (uint num2 = 0U; num2 < OwnerTable.NumberOfStrings; num2 += 1U)
					{
						this.m_names.Add(OwnerTable.GetNameString(num2));
					}
				}
			}

			// Token: 0x06000EE5 RID: 3813 RVA: 0x000DB380 File Offset: 0x000DA380
			public bool addNewGlyphIndexAndName(ushort nGlyphIndex, string sNameOfGlyph)
			{
				for (;;)
				{
					bool flag = false;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0064;
					default:
					{
						if (true)
						{
						}
						if (false)
						{
						}
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0064;
							case 1:
								return flag;
							case 2:
								this.m_names.Add(sNameOfGlyph);
								this.m_glyphNameIndex.Insert((int)(nGlyphIndex - 258), this.m_names.Count - 1);
								this.m_numberOfGlyphs += 1;
								this.m_bDirty = true;
								flag = true;
								num = 1;
								continue;
							case 3:
								if (this.m_Version.GetUint() != 131072U)
								{
									num = 0;
									continue;
								}
								num = 4;
								continue;
							case 4:
								if ((ushort)this.m_glyphNameIndex[(int)nGlyphIndex] > 257)
								{
									num = 2;
									continue;
								}
								return flag;
							}
							break;
						}
						break;
					}
					}
				}
				IL_0064:
				throw new InvalidOperationException();
			}

			// Token: 0x06000EE6 RID: 3814 RVA: 0x000DB490 File Offset: 0x000DA490
			public bool changeGlyphName(ushort nGlyphIndex, string sNameOfGlyph)
			{
				for (;;)
				{
					bool flag = false;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0064;
					default:
					{
						if (true)
						{
						}
						if (false)
						{
						}
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								return flag;
							case 1:
								this.m_names[(int)((ushort)this.m_glyphNameIndex[(int)nGlyphIndex] - 258)] = sNameOfGlyph;
								this.m_bDirty = true;
								flag = true;
								num = 0;
								continue;
							case 2:
								if (this.m_Version.GetUint() != 131072U)
								{
									num = 3;
									continue;
								}
								num = 4;
								continue;
							case 3:
								goto IL_0064;
							case 4:
								if ((ushort)this.m_glyphNameIndex[(int)nGlyphIndex] > 258)
								{
									num = 1;
									continue;
								}
								return flag;
							}
							break;
						}
						break;
					}
					}
				}
				IL_0064:
				throw new InvalidOperationException();
			}

			// Token: 0x06000EE7 RID: 3815 RVA: 0x000DB580 File Offset: 0x000DA580
			public override OpenTypeTable GenerateTable()
			{
				int num = 9;
				switch (0)
				{
				default:
				{
					MBOBuffer mbobuffer;
					for (;;)
					{
						uint num2 = 0U;
						int num3 = 6;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								if (this.m_Version.GetUint() == 131072U)
								{
									num3 = 11;
									continue;
								}
								goto IL_0392;
							case 1:
								goto IL_00E0;
							case 2:
								goto IL_028E;
							case 3:
								goto IL_020C;
							case 4:
							{
								int num4;
								if (num4 >= this.m_names.Count)
								{
									num3 = 17;
									continue;
								}
								uint num5;
								num5 += (uint)(((string)this.m_names[num4]).Length + 1);
								num4++;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_027D;
								default:
									if (false)
									{
									}
									num3 = 10;
									continue;
								}
								break;
							}
							case 5:
							{
								int num6;
								if (num6 >= (int)this.m_numberOfGlyphs)
								{
									num3 = 12;
									continue;
								}
								uint num7;
								mbobuffer.SetUshort((ushort)this.m_glyphNameIndex[num6], num7);
								num7 += 2U;
								num6++;
								num3 = 20;
								continue;
							}
							case 6:
								if (this.m_Version.GetUint() == 131072U)
								{
									num3 = 14;
									continue;
								}
								goto IL_028E;
							case 7:
							{
								int num8;
								num8++;
								num3 = 18;
								continue;
							}
							case 8:
							{
								int num8;
								if (num8 >= this.m_names.Count)
								{
									num3 = 3;
									continue;
								}
								string text = (string)this.m_names[num8];
								uint num7;
								mbobuffer.SetByte((byte)text.Length, num7);
								num7 += 1U;
								int num9 = 0;
								num3 = 13;
								continue;
							}
							case 9:
								goto IL_0135;
							case 10:
								goto IL_010A;
							case 11:
							{
								mbobuffer.SetUshort(this.m_numberOfGlyphs, 32U);
								uint num7 = 34U;
								int num6 = 0;
								num3 = 1;
								continue;
							}
							case 12:
							{
								int num8 = 0;
								goto IL_027D;
							}
							case 13:
								goto IL_0135;
							case 14:
							{
								uint num5 = 0U;
								int num4 = 0;
								num3 = 16;
								continue;
							}
							case 15:
								goto IL_01D8;
							case 16:
								goto IL_010A;
							case 17:
							{
								uint num5;
								num2 = (uint)(2 + this.m_numberOfGlyphs * 2) + num5;
								num3 = 2;
								continue;
							}
							case 18:
								goto IL_01D8;
							case 19:
							{
								string text;
								int num9;
								if (num9 >= text.Length)
								{
									num3 = 7;
									continue;
								}
								uint num7;
								mbobuffer.SetByte((byte)text[num9], num7);
								num7 += 1U;
								num9++;
								num3 = 9;
								continue;
							}
							case 20:
								goto IL_00E0;
							}
							break;
							IL_00E0:
							num3 = 5;
							continue;
							IL_010A:
							num3 = 4;
							continue;
							IL_0135:
							num3 = 19;
							continue;
							IL_01D8:
							num3 = 8;
							continue;
							IL_027D:
							num3 = 15;
							continue;
							IL_028E:
							mbobuffer = new MBOBuffer(32U + num2);
							mbobuffer.SetFixed(this.m_Version, 0U);
							mbobuffer.SetFixed(this.m_italicAngle, 4U);
							mbobuffer.SetShort(this.m_underlinePosition, 8U);
							mbobuffer.SetShort(this.m_underlineThickness, 10U);
							mbobuffer.SetShort(this.m_underlinePosition, 8U);
							mbobuffer.SetUint(this.m_isFixedPitch, 12U);
							mbobuffer.SetUint(this.m_minMemType42, 16U);
							mbobuffer.SetUint(this.m_maxMemType42, 20U);
							mbobuffer.SetUint(this.m_minMemType1, 24U);
							mbobuffer.SetUint(this.m_maxMemType1, 28U);
							if (true)
							{
							}
							num3 = 0;
						}
					}
					IL_020C:
					IL_0392:
					return new Table_post(PdfNamedAction.b("\uf786\ue688\uf88a歷", num), mbobuffer);
				}
				}
			}

			// Token: 0x06000EE8 RID: 3816 RVA: 0x000DB938 File Offset: 0x000DA938
			public bool removeGlyphIndexAndName(ushort nGlyphIndex)
			{
				for (;;)
				{
					bool flag = false;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_006C:
						num = 10;
						break;
					default:
						if (false)
						{
						}
						num = 1;
						break;
					}
					for (;;)
					{
						int num2;
						switch (num)
						{
						case 0:
							this.m_glyphNameIndex[num2] = (int)((ushort)this.m_glyphNameIndex[num2] - 1);
							num = 3;
							continue;
						case 1:
							if (this.m_Version.GetUint() != 131072U)
							{
								goto IL_006C;
							}
							num = 8;
							continue;
						case 2:
							goto IL_012B;
						case 3:
							goto IL_0133;
						case 4:
							if (num2 >= (int)this.m_numberOfGlyphs)
							{
								num = 2;
								continue;
							}
							num = 6;
							continue;
						case 5:
							goto IL_010C;
						case 6:
							if ((ushort)this.m_glyphNameIndex[num2] >= nGlyphIndex)
							{
								num = 0;
								continue;
							}
							goto IL_0133;
						case 7:
							if (true)
							{
							}
							goto IL_010C;
						case 8:
							if ((ushort)this.m_glyphNameIndex[(int)nGlyphIndex] <= 257)
							{
								num = 9;
								continue;
							}
							this.m_names.RemoveAt((int)((ushort)this.m_glyphNameIndex[(int)nGlyphIndex] - 258));
							this.m_glyphNameIndex.RemoveAt((int)nGlyphIndex);
							this.m_numberOfGlyphs -= 1;
							num2 = 0;
							num = 5;
							continue;
						case 9:
							return flag;
						case 10:
							goto IL_0074;
						}
						break;
						IL_010C:
						num = 4;
						continue;
						IL_0133:
						num2++;
						num = 7;
					}
				}
				IL_0074:
				throw new InvalidOperationException();
				IL_012B:
				this.m_bDirty = true;
				return true;
			}

			// Token: 0x170004C9 RID: 1225
			// (get) Token: 0x06000EE9 RID: 3817 RVA: 0x000DBAF4 File Offset: 0x000DAAF4
			// (set) Token: 0x06000EEA RID: 3818 RVA: 0x000DBB38 File Offset: 0x000DAB38
			public uint isFixedPitch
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
					return this.m_isFixedPitch;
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
					this.m_isFixedPitch = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004CA RID: 1226
			// (get) Token: 0x06000EEB RID: 3819 RVA: 0x000DBB84 File Offset: 0x000DAB84
			// (set) Token: 0x06000EEC RID: 3820 RVA: 0x000DBBC8 File Offset: 0x000DABC8
			public OTFixed italicAngle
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
					return this.m_italicAngle;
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
					this.m_italicAngle = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004CB RID: 1227
			// (get) Token: 0x06000EED RID: 3821 RVA: 0x000DBC14 File Offset: 0x000DAC14
			// (set) Token: 0x06000EEE RID: 3822 RVA: 0x000DBC58 File Offset: 0x000DAC58
			public uint maxMemType1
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
					return this.m_maxMemType1;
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
					this.m_maxMemType1 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004CC RID: 1228
			// (get) Token: 0x06000EEF RID: 3823 RVA: 0x000DBCA4 File Offset: 0x000DACA4
			// (set) Token: 0x06000EF0 RID: 3824 RVA: 0x000DBCE8 File Offset: 0x000DACE8
			public uint maxMemType42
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
					return this.m_maxMemType42;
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
					this.m_maxMemType42 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004CD RID: 1229
			// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x000DBD34 File Offset: 0x000DAD34
			// (set) Token: 0x06000EF2 RID: 3826 RVA: 0x000DBD78 File Offset: 0x000DAD78
			public uint minMemType1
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
					return this.m_minMemType1;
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
					this.m_minMemType1 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004CE RID: 1230
			// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x000DBDC4 File Offset: 0x000DADC4
			// (set) Token: 0x06000EF4 RID: 3828 RVA: 0x000DBE08 File Offset: 0x000DAE08
			public uint minMemType42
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
					return this.m_minMemType42;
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
					this.m_minMemType42 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004CF RID: 1231
			// (get) Token: 0x06000EF5 RID: 3829 RVA: 0x000DBE54 File Offset: 0x000DAE54
			public ushort numberOfGlyphs
			{
				get
				{
					if (this.m_Version.GetUint() == 131072U)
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
							return this.m_numberOfGlyphs;
						}
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x170004D0 RID: 1232
			// (get) Token: 0x06000EF6 RID: 3830 RVA: 0x000DBEB0 File Offset: 0x000DAEB0
			// (set) Token: 0x06000EF7 RID: 3831 RVA: 0x000DBEF4 File Offset: 0x000DAEF4
			public short underlinePosition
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
					return this.m_underlinePosition;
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
					this.m_underlinePosition = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004D1 RID: 1233
			// (get) Token: 0x06000EF8 RID: 3832 RVA: 0x000DBF40 File Offset: 0x000DAF40
			// (set) Token: 0x06000EF9 RID: 3833 RVA: 0x000DBF84 File Offset: 0x000DAF84
			public short underlineThickness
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
					return this.m_underlineThickness;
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
					this.m_underlineThickness = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004D2 RID: 1234
			// (get) Token: 0x06000EFA RID: 3834 RVA: 0x000DBFD0 File Offset: 0x000DAFD0
			// (set) Token: 0x06000EFB RID: 3835 RVA: 0x000DC014 File Offset: 0x000DB014
			public OTFixed Version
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
					return this.m_Version;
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
					this.m_Version = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x04000F8C RID: 3980
			protected ArrayList m_glyphNameIndex;

			// Token: 0x04000F8D RID: 3981
			private bool[] \u2593\u0084\u0097\u009F;

			// Token: 0x04000F8E RID: 3982
			protected uint m_isFixedPitch;

			// Token: 0x04000F8F RID: 3983
			protected OTFixed m_italicAngle;

			// Token: 0x04000F90 RID: 3984
			protected uint m_maxMemType1;

			// Token: 0x04000F91 RID: 3985
			protected uint m_maxMemType42;

			// Token: 0x04000F92 RID: 3986
			protected uint m_minMemType1;

			// Token: 0x04000F93 RID: 3987
			protected uint m_minMemType42;

			// Token: 0x04000F94 RID: 3988
			protected ArrayList m_names;

			// Token: 0x04000F95 RID: 3989
			protected ushort m_numberOfGlyphs;

			// Token: 0x04000F96 RID: 3990
			protected char[] m_offset;

			// Token: 0x04000F97 RID: 3991
			protected short m_underlinePosition;

			// Token: 0x04000F98 RID: 3992
			protected short m_underlineThickness;

			// Token: 0x04000F99 RID: 3993
			protected OTFixed m_Version;
		}
	}
}
