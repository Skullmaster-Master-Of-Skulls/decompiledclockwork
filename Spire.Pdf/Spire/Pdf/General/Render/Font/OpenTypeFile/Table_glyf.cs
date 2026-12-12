using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x0200021B RID: 539
	public class Table_glyf : OpenTypeTable
	{
		// Token: 0x06000E9D RID: 3741 RVA: 0x000D7360 File Offset: 0x000D6360
		public Table_glyf(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x000D7378 File Offset: 0x000D6378
		public void BuildCache(OTFont fontOwner)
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
			this.m_cache = new Table_glyf.glyf_cache(this, fontOwner);
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x000D73C0 File Offset: 0x000D63C0
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 14;
			while (this.m_cache == null)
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
					throw new ApplicationException(PdfNamedAction.b("\ue28bﮍﲏﺑ뒓\uf295聯\uee99ﶛ뺝쎟쎡잣캥춧", num));
				}
			}
			return this.m_cache;
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x000D7428 File Offset: 0x000D6428
		public Table_glyf.header GetGlyphHeader(uint iGlyph, OTFont fontOwner)
		{
			int num = 17;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2 = -1;
					int num3 = 11;
					for (;;)
					{
						switch (num3)
						{
						case 0:
						{
							Table_glyf.header header = new Table_glyf.header((uint)num2, this.m_bufTable);
							num3 = 8;
							continue;
						}
						case 1:
						{
							Table_loca table_loca;
							if (table_loca != null)
							{
								num3 = 9;
								continue;
							}
							goto IL_007A;
						}
						case 2:
							goto IL_007A;
						case 3:
						{
							if (true)
							{
							}
							int num4;
							if (num4 != 0)
							{
								num3 = 12;
								continue;
							}
							goto IL_007A;
						}
						case 4:
							goto IL_0075;
						case 5:
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_007A;
							}
							if (false)
							{
							}
							Table_loca table_loca;
							if (table_loca != null)
							{
								num3 = 6;
								continue;
							}
							Table_glyf.header header;
							return header;
						}
						case 6:
							num3 = 7;
							continue;
						case 7:
						{
							bool flag;
							if (flag)
							{
								num3 = 0;
								continue;
							}
							Table_glyf.header header;
							return header;
						}
						case 8:
						{
							Table_glyf.header header;
							return header;
						}
						case 9:
							num3 = 13;
							continue;
						case 10:
							num3 = 3;
							continue;
						case 11:
						{
							if (iGlyph >= (uint)fontOwner.GetMaxpNumGlyphs())
							{
								num3 = 4;
								continue;
							}
							Table_glyf.header header = null;
							Table_loca table_loca = (Table_loca)fontOwner.GetTable(PdfNamedAction.b("\ue38eﺐ\uf092\uf494", num));
							bool flag = false;
							num3 = 1;
							continue;
						}
						case 12:
						{
							Table_loca table_loca;
							int num4;
							bool flag = table_loca.GetEntryGlyf((int)iGlyph, out num2, out num4, fontOwner);
							num3 = 2;
							continue;
						}
						case 13:
						{
							Table_loca table_loca;
							int num4;
							if (table_loca.GetEntryGlyf((int)iGlyph, out num2, out num4, fontOwner))
							{
								num3 = 10;
								continue;
							}
							goto IL_007A;
						}
						}
						break;
						IL_007A:
						num3 = 5;
					}
				}
				IL_0075:
				throw new ArgumentOutOfRangeException(iGlyph.ToString());
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x000D75F8 File Offset: 0x000D65F8
		public MBOBuffer Buffer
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
				return this.m_bufTable;
			}
		}

		// Token: 0x0200021C RID: 540
		public class CompositeGlyph
		{
			// Token: 0x06000EA2 RID: 3746 RVA: 0x000D763C File Offset: 0x000D663C
			public CompositeGlyph(Table_glyf.header h, uint offset, MBOBuffer bufTable)
			{
				this.ᜁ = h;
				this.ᜂ = offset;
				this.ᜀ = bufTable;
			}

			// Token: 0x06000EA3 RID: 3747 RVA: 0x000D7664 File Offset: 0x000D6664
			public uint CalcLength()
			{
				uint num;
				for (;;)
				{
					num = 0U;
					int num2 = 2;
					for (;;)
					{
						Table_glyf.CompositeGlyph compositeGlyph;
						switch (num2)
						{
						case 0:
							goto IL_008A;
						case 1:
							if (true)
							{
							}
							num += (uint)this.GetNumInstructions();
							num2 = 5;
							continue;
						case 2:
							if ((this.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_INSTRUCTIONS) != (Table_glyf.CompositeGlyph.Flags)0)
							{
								num2 = 1;
								continue;
							}
							goto IL_0068;
						case 3:
							goto IL_008A;
						case 4:
							if (compositeGlyph == null)
							{
								num2 = 6;
								continue;
							}
							goto IL_004E;
						case 5:
							goto IL_0068;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_004E;
							default:
								goto IL_00BB;
							}
							break;
						}
						break;
						IL_004E:
						num += compositeGlyph.GetCompositeGlyphLength();
						compositeGlyph = compositeGlyph.GetNextCompositeGlyph();
						num2 = 0;
						continue;
						IL_0068:
						compositeGlyph = this;
						num2 = 3;
						continue;
						IL_008A:
						num2 = 4;
					}
				}
				IL_00BB:
				if (false)
				{
				}
				return num;
			}

			// Token: 0x06000EA4 RID: 3748 RVA: 0x000D7740 File Offset: 0x000D6740
			public uint GetCompositeGlyphLength()
			{
				uint num;
				for (;;)
				{
					num = 4U;
					int num2 = 9;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if ((this.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_AN_X_AND_Y_SCALE) == Table_glyf.CompositeGlyph.Flags.WE_HAVE_A_TWO_BY_TWO)
							{
								num2 = 8;
								continue;
							}
							return num;
						case 1:
							num += 4U;
							num2 = 7;
							continue;
						case 2:
							goto IL_00AB;
						case 3:
							if ((this.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_A_SCALE) == Table_glyf.CompositeGlyph.Flags.WE_HAVE_A_SCALE)
							{
								num2 = 10;
								continue;
							}
							num2 = 5;
							continue;
						case 4:
							goto IL_0109;
						case 5:
							if ((this.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_AN_X_AND_Y_SCALE) == Table_glyf.CompositeGlyph.Flags.WE_HAVE_AN_X_AND_Y_SCALE)
							{
								if (true)
								{
								}
								num2 = 6;
								continue;
							}
							num2 = 0;
							continue;
						case 6:
							goto IL_0089;
						case 7:
							goto IL_0109;
						case 8:
							num += 8U;
							num2 = 2;
							continue;
						case 9:
							if ((this.flags & Table_glyf.CompositeGlyph.Flags.ARG_1_AND_2_ARE_WORDS) == Table_glyf.CompositeGlyph.Flags.ARG_1_AND_2_ARE_WORDS)
							{
								num2 = 1;
								continue;
							}
							num += 2U;
							num2 = 4;
							continue;
						case 10:
							goto IL_012D;
						}
						break;
						IL_0109:
						num2 = 3;
					}
				}
				IL_0089:
				return num + 4U;
				IL_00AB:
				return num;
				IL_012D:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					return num + 2U;
				}
				return num;
			}

			// Token: 0x06000EA5 RID: 3749 RVA: 0x000D7880 File Offset: 0x000D6880
			public byte GetInstruction(uint i)
			{
				int num = 3;
				switch (0)
				{
				default:
				{
					uint num4;
					for (;;)
					{
						Table_glyf.CompositeGlyph compositeGlyph2;
						Table_glyf.CompositeGlyph compositeGlyph;
						int num2;
						ushort num3;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00BC:
							compositeGlyph = compositeGlyph2;
							compositeGlyph2 = compositeGlyph.GetNextCompositeGlyph();
							num2 = 0;
							break;
						default:
							if (false)
							{
							}
							num3 = 0;
							num2 = 2;
							break;
						}
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_0116;
							case 1:
								if (i >= (uint)num3)
								{
									num2 = 7;
									continue;
								}
								goto IL_0136;
							case 2:
								if ((this.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_INSTRUCTIONS) == (Table_glyf.CompositeGlyph.Flags)0)
								{
									num2 = 4;
									continue;
								}
								compositeGlyph = this;
								compositeGlyph2 = this.GetNextCompositeGlyph();
								num2 = 3;
								continue;
							case 3:
								if (true)
								{
								}
								goto IL_0116;
							case 4:
								goto IL_007E;
							case 5:
								num4 = compositeGlyph.ᜂ + compositeGlyph.GetCompositeGlyphLength();
								num3 = this.ᜀ.GetUshort(num4);
								num2 = 1;
								continue;
							case 6:
								if (compositeGlyph2 == null)
								{
									num2 = 5;
									continue;
								}
								goto IL_00BC;
							case 7:
								goto IL_00BA;
							}
							break;
							IL_0116:
							num2 = 6;
						}
					}
					IL_007E:
					throw new ApplicationException(PdfNamedAction.b("횀욂\uda84쾆좈\udd8a좌킎\ud890\udd92요쎖쮘캚\ude9c쮞\ue8a0\ueca2\ueba4\uf4a6覨춪솬캮횰鎲\udcb4쒶馸\ud8ba톼\udabeꃀ뇂", num));
					IL_00BA:
					throw new ArgumentException();
					IL_0136:
					return this.ᜀ.GetByte(num4 + 2U);
				}
				}
			}

			// Token: 0x06000EA6 RID: 3750 RVA: 0x000D79D4 File Offset: 0x000D69D4
			public Table_glyf.CompositeGlyph GetNextCompositeGlyph()
			{
				Table_glyf.CompositeGlyph compositeGlyph;
				for (;;)
				{
					for (;;)
					{
						compositeGlyph = null;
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
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									uint num2 = this.ᜂ + this.GetCompositeGlyphLength();
									compositeGlyph = new Table_glyf.CompositeGlyph(this.ᜁ, num2, this.ᜀ);
									if (true)
									{
									}
									num = 2;
									continue;
								}
								case 1:
									if ((this.flags & Table_glyf.CompositeGlyph.Flags.MORE_COMPONENTS) == Table_glyf.CompositeGlyph.Flags.MORE_COMPONENTS)
									{
										num = 0;
										continue;
									}
									return compositeGlyph;
								case 2:
									return compositeGlyph;
								}
								break;
							}
							break;
						}
						}
					}
				}
				return compositeGlyph;
			}

			// Token: 0x06000EA7 RID: 3751 RVA: 0x000D7A74 File Offset: 0x000D6A74
			public ushort GetNumInstructions()
			{
				switch (0)
				{
				default:
				{
					ushort num;
					Table_glyf.CompositeGlyph compositeGlyph2;
					for (;;)
					{
						num = 0;
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								Table_glyf.CompositeGlyph compositeGlyph;
								if (compositeGlyph == null)
								{
									num2 = 5;
									continue;
								}
								compositeGlyph2 = compositeGlyph;
								compositeGlyph = compositeGlyph2.GetNextCompositeGlyph();
								num2 = 3;
								continue;
							}
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								default:
									goto IL_0091;
								}
								break;
							case 2:
							{
								if ((this.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_INSTRUCTIONS) == (Table_glyf.CompositeGlyph.Flags)0)
								{
									num2 = 1;
									continue;
								}
								compositeGlyph2 = this;
								Table_glyf.CompositeGlyph compositeGlyph = this.GetNextCompositeGlyph();
								num2 = 4;
								continue;
							}
							case 3:
								goto IL_00A1;
							case 4:
								goto IL_00A1;
							case 5:
								goto IL_00C6;
							}
							break;
							IL_00A1:
							num2 = 0;
						}
					}
					IL_0091:
					if (true)
					{
					}
					if (false)
					{
					}
					return num;
					IL_00C6:
					uint num3 = compositeGlyph2.ᜂ + compositeGlyph2.GetCompositeGlyphLength();
					return this.ᜀ.GetUshort(num3);
				}
				}
			}

			// Token: 0x170004AB RID: 1195
			// (get) Token: 0x06000EA8 RID: 3752 RVA: 0x000D7B64 File Offset: 0x000D6B64
			public ushort arg1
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
						if ((this.flags & Table_glyf.CompositeGlyph.Flags.ARG_1_AND_2_ARE_WORDS) != (Table_glyf.CompositeGlyph.Flags)0)
						{
							return this.ᜀ.GetUshort(this.ᜂ + 4U);
						}
						break;
					}
					return (ushort)this.ᜀ.GetByte(this.ᜂ + 4U);
				}
			}

			// Token: 0x170004AC RID: 1196
			// (get) Token: 0x06000EA9 RID: 3753 RVA: 0x000D7BD4 File Offset: 0x000D6BD4
			public ushort arg2
			{
				get
				{
					uint num;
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
						num = this.ᜂ + 4U;
						if ((this.flags & Table_glyf.CompositeGlyph.Flags.ARG_1_AND_2_ARE_WORDS) != (Table_glyf.CompositeGlyph.Flags)0)
						{
							num += 2U;
							return this.ᜀ.GetUshort(num);
						}
						break;
					}
					num += 1U;
					return (ushort)this.ᜀ.GetByte(num);
				}
			}

			// Token: 0x170004AD RID: 1197
			// (get) Token: 0x06000EAA RID: 3754 RVA: 0x000D7C48 File Offset: 0x000D6C48
			public Table_glyf.CompositeGlyph.Flags flags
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
					return (Table_glyf.CompositeGlyph.Flags)this.ᜀ.GetUshort(this.ᜂ);
				}
			}

			// Token: 0x170004AE RID: 1198
			// (get) Token: 0x06000EAB RID: 3755 RVA: 0x000D7C94 File Offset: 0x000D6C94
			public ushort glyphIndex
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
					return this.ᜀ.GetUshort(this.ᜂ + 2U);
				}
			}

			// Token: 0x170004AF RID: 1199
			// (get) Token: 0x06000EAC RID: 3756 RVA: 0x000D7CE4 File Offset: 0x000D6CE4
			public Matrix Maxtrix
			{
				get
				{
					switch (0)
					{
					default:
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
							int num = 1;
							for (;;)
							{
								PointF[] array;
								int num7;
								switch (num)
								{
								case 0:
									if ((this.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_AN_X_AND_Y_SCALE) != (Table_glyf.CompositeGlyph.Flags)0)
									{
										num = 16;
										continue;
									}
									num = 6;
									continue;
								case 2:
									goto IL_025E;
								case 3:
									goto IL_01AC;
								case 4:
								{
									float num2 = (float)this.xscale_2x2.ValAsShort / 16384f;
									float num3 = (float)this.scale01_2x2.ValAsShort / 16384f;
									float num4 = (float)this.scale10_2x2.ValAsShort / 16384f;
									float num5 = (float)this.yscale_2x2.ValAsShort / 16384f;
									this.ᜃ.Elements[0] = num2;
									this.ᜃ.Elements[1] = num3;
									this.ᜃ.Elements[2] = num4;
									this.ᜃ.Elements[3] = num5;
									if (true)
									{
									}
									num = 15;
									continue;
								}
								case 5:
									if ((this.flags & Table_glyf.CompositeGlyph.Flags.ARGS_ARE_XY_VALUES) != (Table_glyf.CompositeGlyph.Flags)0)
									{
										num = 14;
										continue;
									}
									array = new PointF[2];
									num = 13;
									continue;
								case 6:
									if ((this.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_A_TWO_BY_TWO) != (Table_glyf.CompositeGlyph.Flags)0)
									{
										num = 4;
										continue;
									}
									goto IL_03A6;
								case 7:
								{
									float num6 = (float)this.scale.ValAsShort / 16384f;
									this.ᜃ.Scale(num6, num6);
									num = 2;
									continue;
								}
								case 8:
									goto IL_034A;
								case 9:
									goto IL_034A;
								case 10:
									num7 = 16;
									goto IL_01B1;
								case 11:
									num7 = 256;
									goto IL_01B1;
								case 12:
									if ((this.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_A_SCALE) != (Table_glyf.CompositeGlyph.Flags)0)
									{
										num = 7;
										continue;
									}
									num = 0;
									continue;
								case 13:
									if ((this.flags & Table_glyf.CompositeGlyph.Flags.ARG_1_AND_2_ARE_WORDS) == (Table_glyf.CompositeGlyph.Flags)0)
									{
										num = 17;
										continue;
									}
									num = 11;
									continue;
								case 14:
									this.ᜃ.Elements[4] = (float)this.arg1;
									this.ᜃ.Elements[5] = (float)this.arg2;
									this.ᜃ.Translate((float)this.arg1, (float)this.arg2);
									num = 8;
									continue;
								case 15:
									goto IL_0348;
								case 16:
								{
									float num8 = (float)this.xscale.ValAsShort / 16384f;
									float num9 = (float)this.yscale.ValAsShort / 16384f;
									this.ᜃ.Scale(num8, num9);
									num = 3;
									continue;
								}
								case 17:
									num = 10;
									continue;
								case 18:
									goto IL_0099;
								}
								if (this.ᜃ != null)
								{
									num = 18;
									continue;
								}
								this.ᜃ = new Matrix();
								num = 5;
								continue;
								IL_01B1:
								int num10 = num7;
								array[0].X = (float)this.arg1 / (float)num10;
								array[0].Y = (float)this.arg1 % (float)num10;
								array[1].X = (float)this.arg2 / (float)num10;
								array[1].Y = (float)this.arg2 % (float)num10;
								num = 9;
								continue;
								IL_034A:
								num = 12;
							}
							IL_0099:
							break;
							IL_01AC:
							IL_025E:
							IL_0348:
							IL_03A6:
							return this.ᜃ;
						}
						}
						return this.ᜃ;
					}
				}
			}

			// Token: 0x170004B0 RID: 1200
			// (get) Token: 0x06000EAD RID: 3757 RVA: 0x000D80A0 File Offset: 0x000D70A0
			public bool HaveScale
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
					return (this.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_A_SCALE) != (Table_glyf.CompositeGlyph.Flags)0;
				}
			}

			// Token: 0x170004B1 RID: 1201
			// (get) Token: 0x06000EAE RID: 3758 RVA: 0x000D80EC File Offset: 0x000D70EC
			public OTF2Dot14 scale
			{
				get
				{
					int num = 0;
					int num2 = 3;
					uint num3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_004D;
						case 1:
							goto IL_00AF;
						case 2:
							goto IL_00AF;
						case 4:
							if ((this.flags & Table_glyf.CompositeGlyph.Flags.ARG_1_AND_2_ARE_WORDS) != (Table_glyf.CompositeGlyph.Flags)0)
							{
								num2 = 5;
								continue;
							}
							num3 += 2U;
							num2 = 1;
							continue;
						case 5:
							if (true)
							{
							}
							num3 += 4U;
							num2 = 2;
							continue;
						}
						if ((this.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_A_SCALE) == (Table_glyf.CompositeGlyph.Flags)0)
						{
							num2 = 0;
							continue;
						}
						num3 = this.ᜂ + 4U;
						num2 = 4;
						continue;
						IL_00AF:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_00C5;
						}
					}
					IL_004D:
					throw new ApplicationException(PdfNamedAction.b("⥽앿\udd81첃입\ude87쾉펋쾍쾏솑힓힕풗\udf99벛\uf89d첟쎡쎣蚥욧얩\ud8ab躭쎯ힱ삳", num));
					IL_00C5:
					if (false)
					{
					}
					return this.ᜀ.GetF2Dot14(num3);
				}
			}

			// Token: 0x170004B2 RID: 1202
			// (get) Token: 0x06000EAF RID: 3759 RVA: 0x000D81D0 File Offset: 0x000D71D0
			public OTF2Dot14 scale01_2x2
			{
				get
				{
					int num = 3;
					int num2 = 2;
					uint num3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00B0;
						case 1:
							num3 += 4U;
							num2 = 0;
							continue;
						case 3:
							goto IL_004E;
						case 4:
							if ((this.flags & Table_glyf.CompositeGlyph.Flags.ARG_1_AND_2_ARE_WORDS) != (Table_glyf.CompositeGlyph.Flags)0)
							{
								num2 = 1;
								continue;
							}
							num3 += 2U;
							num2 = 5;
							continue;
						case 5:
							goto IL_00B0;
						}
						if ((this.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_AN_X_AND_Y_SCALE) == (Table_glyf.CompositeGlyph.Flags)0)
						{
							num2 = 3;
							continue;
						}
						num3 = this.ᜂ + 4U;
						num2 = 4;
						continue;
						IL_00B0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_00C6;
						}
					}
					IL_004E:
					if (true)
					{
					}
					throw new ApplicationException(PdfNamedAction.b("횀욂\uda84쾆좈\udd8a좌킎킐\udd92쪔쾖욘\uda9a펜\udb9eﺠ甆瘝\uf4a6\ueaa8\ueaaa\ue1ac\ueaae醰햲\ud9b4횶\udeb8鮺펼킾뗀\ue3c2뛄ꋆ뷈", num));
					IL_00C6:
					if (false)
					{
					}
					num3 += 2U;
					return this.ᜀ.GetF2Dot14(num3);
				}
			}

			// Token: 0x170004B3 RID: 1203
			// (get) Token: 0x06000EB0 RID: 3760 RVA: 0x000D82BC File Offset: 0x000D72BC
			public OTF2Dot14 scale10_2x2
			{
				get
				{
					int num = 11;
					int num2 = 0;
					uint num3;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							if ((this.flags & Table_glyf.CompositeGlyph.Flags.ARG_1_AND_2_ARE_WORDS) != (Table_glyf.CompositeGlyph.Flags)0)
							{
								num2 = 4;
								continue;
							}
							num3 += 2U;
							num2 = 5;
							continue;
						case 2:
							goto IL_00B0;
						case 3:
							goto IL_004E;
						case 4:
							if (true)
							{
							}
							num3 += 4U;
							num2 = 2;
							continue;
						case 5:
							goto IL_00B0;
						}
						if ((this.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_AN_X_AND_Y_SCALE) == (Table_glyf.CompositeGlyph.Flags)0)
						{
							num2 = 3;
							continue;
						}
						num3 = this.ᜂ + 4U;
						num2 = 1;
						continue;
						IL_00B0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_00C6;
						}
					}
					IL_004E:
					throw new ApplicationException(PdfNamedAction.b("\ude88캊튌잎킐얒킔좖\ud898햚슜잞ﺠ\ue2a2\ueba4\ue3a6\uf6a8\uf2aa\uf2acﲮ\uf2b0\uf2b2領\uf2b6馸\uddba톼\udebeꛀ\ue3c2ꯄ\ua8c6뷈\uebca뻌\uaaceꗐ", num));
					IL_00C6:
					if (false)
					{
					}
					num3 += 4U;
					return this.ᜀ.GetF2Dot14(num3);
				}
			}

			// Token: 0x170004B4 RID: 1204
			// (get) Token: 0x06000EB1 RID: 3761 RVA: 0x000D83A8 File Offset: 0x000D73A8
			public OTF2Dot14 xscale
			{
				get
				{
					int num = 9;
					int num2 = 1;
					uint num3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00B0;
						case 2:
							if ((this.flags & Table_glyf.CompositeGlyph.Flags.ARG_1_AND_2_ARE_WORDS) != (Table_glyf.CompositeGlyph.Flags)0)
							{
								num2 = 3;
								continue;
							}
							num3 += 2U;
							num2 = 4;
							continue;
						case 3:
							num3 += 4U;
							num2 = 0;
							continue;
						case 4:
							goto IL_00B0;
						case 5:
							goto IL_004E;
						}
						if ((this.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_AN_X_AND_Y_SCALE) == (Table_glyf.CompositeGlyph.Flags)0)
						{
							num2 = 5;
							continue;
						}
						if (true)
						{
						}
						num3 = this.ᜂ + 4U;
						num2 = 2;
						continue;
						IL_00B0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_00C6;
						}
					}
					IL_004E:
					throw new ApplicationException(PdfNamedAction.b("킆첈풊얌캎자횒쪔횖힘쒚얜삞\ue0a0\ueda2\ue1a4\uf8a6\uf0a8\uf4aaﺬ\uecae\uf0b0ﾲ\uf0b4鞶\udfb8ힺ\udcbc\ud8be\ue1c0귂\uaac4돆\ue9c8룊\ua8cc믎", num));
					IL_00C6:
					if (false)
					{
					}
					return this.ᜀ.GetF2Dot14(num3);
				}
			}

			// Token: 0x170004B5 RID: 1205
			// (get) Token: 0x06000EB2 RID: 3762 RVA: 0x000D8490 File Offset: 0x000D7490
			public OTF2Dot14 xscale_2x2
			{
				get
				{
					int num = 5;
					int num2 = 1;
					uint num3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00B0;
						case 1:
							if (true)
							{
							}
							break;
						case 2:
							goto IL_00B0;
						case 3:
							if ((this.flags & Table_glyf.CompositeGlyph.Flags.ARG_1_AND_2_ARE_WORDS) != (Table_glyf.CompositeGlyph.Flags)0)
							{
								num2 = 5;
								continue;
							}
							num3 += 2U;
							num2 = 2;
							continue;
						case 4:
							goto IL_0056;
						case 5:
							num3 += 4U;
							num2 = 0;
							continue;
						}
						if ((this.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_AN_X_AND_Y_SCALE) == (Table_glyf.CompositeGlyph.Flags)0)
						{
							num2 = 4;
							continue;
						}
						num3 = this.ᜂ + 4U;
						num2 = 3;
						continue;
						IL_00B0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_00C6;
						}
					}
					IL_0056:
					throw new ApplicationException(PdfNamedAction.b("풂삄\ud886솈쪊\udb8c쪎캐튒\udb94좖솘쒚\udc9c톞\ue5a0ﲢﲤ\uf8a6直\ue8aa\uecac\ue3ae\uf4b0鎲펴\udbb6\ud8b8\udcba鶼톾껀럂\ue5c4듆곈뿊", num));
					IL_00C6:
					if (false)
					{
					}
					return this.ᜀ.GetF2Dot14(num3);
				}
			}

			// Token: 0x170004B6 RID: 1206
			// (get) Token: 0x06000EB3 RID: 3763 RVA: 0x000D8578 File Offset: 0x000D7578
			public OTF2Dot14 yscale
			{
				get
				{
					int num = 6;
					int num2 = 3;
					uint num3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00B0;
						case 1:
							if (true)
							{
							}
							goto IL_00B0;
						case 2:
							goto IL_004E;
						case 4:
							num3 += 4U;
							num2 = 0;
							continue;
						case 5:
							if ((this.flags & Table_glyf.CompositeGlyph.Flags.ARG_1_AND_2_ARE_WORDS) != (Table_glyf.CompositeGlyph.Flags)0)
							{
								num2 = 4;
								continue;
							}
							num3 += 2U;
							num2 = 1;
							continue;
						}
						if ((this.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_AN_X_AND_Y_SCALE) == (Table_glyf.CompositeGlyph.Flags)0)
						{
							num2 = 2;
							continue;
						}
						num3 = this.ᜂ + 4U;
						num2 = 5;
						continue;
						IL_00B0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_00C6;
						}
					}
					IL_004E:
					throw new ApplicationException(PdfNamedAction.b("펃쎅힇슉춋\ud88d햏춑햓\ud895잗슙쎛\udf9d\uee9f\ue6a1ﮣﾥ\uf7a7囹\uefab\uefadﲯ\uf7b1钳킵풷\udbb9\udbbb麽꺿귁냃\ue6c5믇꿉룋", num));
					IL_00C6:
					if (false)
					{
					}
					num3 += 2U;
					return this.ᜀ.GetF2Dot14(num3);
				}
			}

			// Token: 0x170004B7 RID: 1207
			// (get) Token: 0x06000EB4 RID: 3764 RVA: 0x000D8664 File Offset: 0x000D7664
			public OTF2Dot14 yscale_2x2
			{
				get
				{
					int num = 12;
					int num2 = 2;
					uint num3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00B0;
						case 1:
							goto IL_004E;
						case 3:
							if ((this.flags & Table_glyf.CompositeGlyph.Flags.ARG_1_AND_2_ARE_WORDS) != (Table_glyf.CompositeGlyph.Flags)0)
							{
								num2 = 5;
								continue;
							}
							num3 += 2U;
							num2 = 0;
							continue;
						case 4:
							goto IL_00B0;
						case 5:
							num3 += 4U;
							if (true)
							{
							}
							num2 = 4;
							continue;
						}
						if ((this.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_AN_X_AND_Y_SCALE) == (Table_glyf.CompositeGlyph.Flags)0)
						{
							num2 = 1;
							continue;
						}
						num3 = this.ᜂ + 4U;
						num2 = 3;
						continue;
						IL_00B0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_00C6;
						}
					}
					IL_004E:
					throw new ApplicationException(PdfNamedAction.b("\udd89즋톍\ud88f펑슓펕잗\udb99튛솝\uf89fﶡ\ue5a3\ue8a5\ueca7\uf5a9\uf5ab\uf1ad\ue3af\uf1b1\uf5b3蝹ﶷ骹\udabb튽ꆿꗁ\ue4c3\ua8c5Ꟈ뻉\ueccb뷍뗏ꛑ", num));
					IL_00C6:
					if (false)
					{
					}
					num3 += 6U;
					return this.ᜀ.GetF2Dot14(num3);
				}
			}

			// Token: 0x04000F0F RID: 3855
			private MBOBuffer ᜀ;

			// Token: 0x04000F10 RID: 3856
			private Table_glyf.header ᜁ;

			// Token: 0x04000F11 RID: 3857
			private uint ᜂ;

			// Token: 0x04000F12 RID: 3858
			private Matrix ᜃ;

			// Token: 0x0200021D RID: 541
			public enum FieldOffsets
			{
				// Token: 0x04000F14 RID: 3860
				argument1 = 4,
				// Token: 0x04000F15 RID: 3861
				flags = 0,
				// Token: 0x04000F16 RID: 3862
				glyphIndex = 2
			}

			// Token: 0x0200021E RID: 542
			public enum Flags
			{
				// Token: 0x04000F18 RID: 3864
				ARG_1_AND_2_ARE_WORDS = 1,
				// Token: 0x04000F19 RID: 3865
				ARGS_ARE_XY_VALUES,
				// Token: 0x04000F1A RID: 3866
				MORE_COMPONENTS = 32,
				// Token: 0x04000F1B RID: 3867
				NON_OVERLAPPING = 16,
				// Token: 0x04000F1C RID: 3868
				OVERLAP_COMPOUND = 1024,
				// Token: 0x04000F1D RID: 3869
				ROUND_XY_TO_GRID = 4,
				// Token: 0x04000F1E RID: 3870
				SCALED_COMPONENT_OFFSET = 2048,
				// Token: 0x04000F1F RID: 3871
				UNSCALED_COMPONENT_OFFSET = 4096,
				// Token: 0x04000F20 RID: 3872
				USE_MY_METRICS = 512,
				// Token: 0x04000F21 RID: 3873
				WE_HAVE_A_SCALE = 8,
				// Token: 0x04000F22 RID: 3874
				WE_HAVE_A_TWO_BY_TWO = 128,
				// Token: 0x04000F23 RID: 3875
				WE_HAVE_AN_X_AND_Y_SCALE = 64,
				// Token: 0x04000F24 RID: 3876
				WE_HAVE_INSTRUCTIONS = 256
			}
		}

		// Token: 0x0200021F RID: 543
		public enum FieldOffsets
		{
			// Token: 0x04000F26 RID: 3878
			nextAfterHeader = 10,
			// Token: 0x04000F27 RID: 3879
			numCont = 0,
			// Token: 0x04000F28 RID: 3880
			xMax = 6,
			// Token: 0x04000F29 RID: 3881
			xMin = 2,
			// Token: 0x04000F2A RID: 3882
			yMax = 8,
			// Token: 0x04000F2B RID: 3883
			yMin = 4
		}

		// Token: 0x02000220 RID: 544
		public class glyf_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06000EB5 RID: 3765 RVA: 0x000D8750 File Offset: 0x000D7750
			public glyf_cache(Table_glyf OwnerTable, OTFont OwnerFont)
			{
				for (uint num = 0U; num < (uint)OwnerFont.GetMaxpNumGlyphs(); num += 1U)
				{
					Table_glyf.header glyphHeader = OwnerTable.GetGlyphHeader(num, OwnerFont);
					if (glyphHeader == null)
					{
						this.m_arrGlyphs.Add(null);
					}
					else
					{
						Table_glyf.SimpleGlyph simpleGlyph = glyphHeader.GetSimpleGlyph();
						if (simpleGlyph != null)
						{
							Table_glyf.glyf_cache.glyph_simple glyph_simple = new Table_glyf.glyf_cache.glyph_simple(glyphHeader.numberOfContours, glyphHeader.xMin, glyphHeader.yMin, glyphHeader.xMax, glyphHeader.yMax);
							Table_glyf.SimpleGlyph.Coordinate[] decodedRelativeCoordinates = simpleGlyph.GetDecodedRelativeCoordinates();
							Table_glyf.glyf_cache.glyph_simple.Coordinate16 coordinate;
							coordinate.x = (coordinate.y = 0);
							uint num2 = 0U;
							while ((ulong)num2 < (ulong)((long)glyphHeader.numberOfContours))
							{
								uint num3 = 0U;
								if (num2 > 0U)
								{
									num3 = (uint)(simpleGlyph.GetEndPtOfContour(num2 - 1U) + 1);
								}
								uint endPtOfContour = (uint)simpleGlyph.GetEndPtOfContour(num2);
								int num4 = (int)(endPtOfContour - num3 + 1U);
								Table_glyf.glyf_cache.glyph_simple.contour contour = new Table_glyf.glyf_cache.glyph_simple.contour(num4);
								for (uint num5 = num3; num5 <= endPtOfContour; num5 += 1U)
								{
									Table_glyf.glyf_cache.glyph_simple.Coordinate16 coordinate2;
									coordinate2.x = coordinate.x + decodedRelativeCoordinates[(int)((UIntPtr)num5)].x;
									coordinate2.y = coordinate.y + decodedRelativeCoordinates[(int)((UIntPtr)num5)].y;
									coordinate2.bOnCurve = decodedRelativeCoordinates[(int)((UIntPtr)num5)].bOnCurve;
									contour.m_arrPoints.Add(coordinate2);
									coordinate = coordinate2;
								}
								glyph_simple.m_arrContours.Add(contour);
								glyph_simple.m_arrInstructions = new byte[(int)simpleGlyph.instructionLength];
								for (uint num6 = 0U; num6 < (uint)simpleGlyph.instructionLength; num6 += 1U)
								{
									glyph_simple.m_arrInstructions[(int)((UIntPtr)num6)] = simpleGlyph.GetInstruction(num6);
								}
								num2 += 1U;
							}
							this.m_arrGlyphs.Add(glyph_simple);
						}
						else
						{
							Table_glyf.CompositeGlyph compositeGlyph = glyphHeader.GetCompositeGlyph();
							if (compositeGlyph != null)
							{
								Table_glyf.glyf_cache.glyph_composite glyph_composite = new Table_glyf.glyf_cache.glyph_composite(glyphHeader.xMin, glyphHeader.yMin, glyphHeader.xMax, glyphHeader.yMax);
								if ((compositeGlyph.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_INSTRUCTIONS) != (Table_glyf.CompositeGlyph.Flags)0)
								{
									ushort numInstructions = compositeGlyph.GetNumInstructions();
									glyph_composite.m_arrInstructions = new byte[(int)numInstructions];
									for (uint num7 = 0U; num7 < (uint)numInstructions; num7 += 1U)
									{
										glyph_composite.m_arrInstructions[(int)((UIntPtr)num7)] = compositeGlyph.GetInstruction(num7);
									}
								}
								while (compositeGlyph != null)
								{
									Table_glyf.glyf_cache.glyph_composite.component component = new Table_glyf.glyf_cache.glyph_composite.component
									{
										flags = compositeGlyph.flags,
										glyphid = compositeGlyph.glyphIndex,
										arg1 = compositeGlyph.arg1,
										arg2 = compositeGlyph.arg2
									};
									if ((compositeGlyph.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_A_SCALE) != (Table_glyf.CompositeGlyph.Flags)0)
									{
										component.scale = compositeGlyph.scale;
									}
									else if ((compositeGlyph.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_AN_X_AND_Y_SCALE) != (Table_glyf.CompositeGlyph.Flags)0)
									{
										component.xscale = compositeGlyph.xscale;
										component.yscale = compositeGlyph.yscale;
									}
									else if ((compositeGlyph.flags & Table_glyf.CompositeGlyph.Flags.WE_HAVE_A_TWO_BY_TWO) != (Table_glyf.CompositeGlyph.Flags)0)
									{
										component.xscale_2x2 = compositeGlyph.xscale_2x2;
										component.scale01_2x2 = compositeGlyph.scale01_2x2;
										component.scale10_2x2 = compositeGlyph.scale10_2x2;
										component.yscale_2x2 = compositeGlyph.yscale_2x2;
									}
									glyph_composite.m_arrComponents.Add(component);
									compositeGlyph = compositeGlyph.GetNextCompositeGlyph();
								}
								this.m_arrGlyphs.Add(glyph_composite);
							}
						}
					}
				}
			}

			// Token: 0x06000EB6 RID: 3766 RVA: 0x000D8B1C File Offset: 0x000D7B1C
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

			// Token: 0x04000F2C RID: 3884
			public ArrayList m_arrGlyphs = new ArrayList();

			// Token: 0x02000221 RID: 545
			public class glyph_base
			{
				// Token: 0x06000EB7 RID: 3767 RVA: 0x000D8B58 File Offset: 0x000D7B58
				public glyph_base(short nContours, short xMin, short yMin, short xMax, short yMax)
				{
					this.m_numberOfContours = nContours;
					this.m_xMin = xMin;
					this.m_yMin = yMin;
					this.m_xMax = xMax;
					this.m_yMax = yMax;
				}

				// Token: 0x04000F2D RID: 3885
				private byte \u25D9\u0099\u00A7\u0090;

				// Token: 0x04000F2E RID: 3886
				private long \u2609ª\u0092\u0097;

				// Token: 0x04000F2F RID: 3887
				private byte \u2609\u00A3\u009F\u0086;

				// Token: 0x04000F30 RID: 3888
				private bool[] \u2609\u00AD\u009F\u0098;

				// Token: 0x04000F31 RID: 3889
				public short m_numberOfContours;

				// Token: 0x04000F32 RID: 3890
				public short m_xMax;

				// Token: 0x04000F33 RID: 3891
				public short m_xMin;

				// Token: 0x04000F34 RID: 3892
				public short m_yMax;

				// Token: 0x04000F35 RID: 3893
				public short m_yMin;
			}

			// Token: 0x02000222 RID: 546
			public class glyph_composite : Table_glyf.glyf_cache.glyph_base
			{
				// Token: 0x06000EB8 RID: 3768 RVA: 0x000D8B90 File Offset: 0x000D7B90
				public glyph_composite(short xMin, short yMin, short xMax, short yMax)
					: base(-1, xMin, yMin, xMax, yMax)
				{
					this.m_arrComponents = new ArrayList();
					this.m_arrInstructions = new byte[0];
				}

				// Token: 0x04000F36 RID: 3894
				public ArrayList m_arrComponents;

				// Token: 0x04000F37 RID: 3895
				public byte[] m_arrInstructions;

				// Token: 0x02000223 RID: 547
				public class component
				{
					// Token: 0x04000F38 RID: 3896
					public ushort arg1;

					// Token: 0x04000F39 RID: 3897
					public ushort arg2;

					// Token: 0x04000F3A RID: 3898
					private float \u2609\u009E\u00B0\u0080;

					// Token: 0x04000F3B RID: 3899
					public Table_glyf.CompositeGlyph.Flags flags;

					// Token: 0x04000F3C RID: 3900
					public ushort glyphid;

					// Token: 0x04000F3D RID: 3901
					public OTF2Dot14 scale;

					// Token: 0x04000F3E RID: 3902
					public OTF2Dot14 scale01_2x2;

					// Token: 0x04000F3F RID: 3903
					public OTF2Dot14 scale10_2x2;

					// Token: 0x04000F40 RID: 3904
					public OTF2Dot14 xscale;

					// Token: 0x04000F41 RID: 3905
					public OTF2Dot14 xscale_2x2;

					// Token: 0x04000F42 RID: 3906
					public OTF2Dot14 yscale;

					// Token: 0x04000F43 RID: 3907
					public OTF2Dot14 yscale_2x2;
				}
			}

			// Token: 0x02000224 RID: 548
			public class glyph_simple : Table_glyf.glyf_cache.glyph_base
			{
				// Token: 0x06000EBA RID: 3770 RVA: 0x000D8BD4 File Offset: 0x000D7BD4
				public glyph_simple(short nContours, short xMin, short yMin, short xMax, short yMax)
					: base(nContours, xMin, yMin, xMax, yMax)
				{
					this.m_arrContours = new ArrayList((int)nContours);
					this.m_arrInstructions = new byte[0];
				}

				// Token: 0x04000F44 RID: 3908
				public ArrayList m_arrContours;

				// Token: 0x04000F45 RID: 3909
				public byte[] m_arrInstructions;

				// Token: 0x02000225 RID: 549
				public class contour
				{
					// Token: 0x06000EBB RID: 3771 RVA: 0x000D8C08 File Offset: 0x000D7C08
					public contour(int nPoints)
					{
						this.m_arrPoints = new ArrayList(nPoints);
					}

					// Token: 0x04000F46 RID: 3910
					private long \u25D9\u008C\u0087\u0083;

					// Token: 0x04000F47 RID: 3911
					private float[] \u2593\u008A\u008B\u0097;

					// Token: 0x04000F48 RID: 3912
					private int \u2609\u00AE\u009C\u0093;

					// Token: 0x04000F49 RID: 3913
					private float[] \u2593\u0085\u0098\u009B;

					// Token: 0x04000F4A RID: 3914
					private float[] \u25D8\u008C\u0093\u00A8;

					// Token: 0x04000F4B RID: 3915
					public ArrayList m_arrPoints;
				}

				// Token: 0x02000226 RID: 550
				public struct Coordinate16
				{
					// Token: 0x04000F4C RID: 3916
					public short x;

					// Token: 0x04000F4D RID: 3917
					private long[] \u2593\u009B\u0090\u008B;

					// Token: 0x04000F4E RID: 3918
					public short y;

					// Token: 0x04000F4F RID: 3919
					private long \u2593\u00A1\u0091\u00A2;

					// Token: 0x04000F50 RID: 3920
					private string[] \u2460\u0086\u00AC\u0089;

					// Token: 0x04000F51 RID: 3921
					public bool bOnCurve;
				}
			}
		}

		// Token: 0x02000227 RID: 551
		public class header
		{
			// Token: 0x06000EBC RID: 3772 RVA: 0x000D8C28 File Offset: 0x000D7C28
			public header(uint offset, MBOBuffer bufTable)
			{
				this.m_offsetHeader = offset;
				this.ᜀ = bufTable;
			}

			// Token: 0x06000EBD RID: 3773 RVA: 0x000D8C4C File Offset: 0x000D7C4C
			public uint CalcGlyphLength()
			{
				uint num;
				for (;;)
				{
					num = 0U;
					int num2 = 1;
					for (;;)
					{
						Table_glyf.CompositeGlyph compositeGlyph;
						switch (num2)
						{
						case 0:
							goto IL_00F2;
						case 1:
							if (this.numberOfContours >= 0)
							{
								num2 = 5;
								continue;
							}
							if (true)
							{
							}
							compositeGlyph = null;
							compositeGlyph = new Table_glyf.CompositeGlyph(this, this.m_offsetHeader + 10U, this.ᜀ);
							num2 = 2;
							continue;
						case 2:
							if (compositeGlyph != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_00F4;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_007B;
							default:
							{
								if (false)
								{
								}
								Table_glyf.SimpleGlyph simpleGlyph;
								if (simpleGlyph != null)
								{
									num2 = 6;
									continue;
								}
								goto IL_00F4;
							}
							}
							break;
						case 4:
							goto IL_008F;
						case 5:
						{
							Table_glyf.SimpleGlyph simpleGlyph = null;
							simpleGlyph = new Table_glyf.SimpleGlyph(this, this.m_offsetHeader + 10U, this.ᜀ);
							num2 = 3;
							continue;
						}
						case 6:
						{
							Table_glyf.SimpleGlyph simpleGlyph;
							num = simpleGlyph.CalcLength();
							num2 = 4;
							continue;
						}
						case 7:
							goto IL_007B;
						}
						break;
						IL_007B:
						num = compositeGlyph.CalcLength();
						num2 = 0;
					}
				}
				IL_008F:
				IL_00F2:
				IL_00F4:
				return 10U + num;
			}

			// Token: 0x06000EBE RID: 3774 RVA: 0x000D8D5C File Offset: 0x000D7D5C
			public Table_glyf.CompositeGlyph GetCompositeGlyph()
			{
				Table_glyf.CompositeGlyph compositeGlyph;
				for (;;)
				{
					IL_0014:
					compositeGlyph = null;
					for (;;)
					{
						IL_0016:
						if (true)
						{
						}
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (this.numberOfContours >= 0)
								{
									return compositeGlyph;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0016;
								default:
									if (false)
									{
									}
									num = 1;
									continue;
								}
								break;
							case 1:
								compositeGlyph = new Table_glyf.CompositeGlyph(this, this.m_offsetHeader + 10U, this.ᜀ);
								num = 2;
								continue;
							case 2:
								return compositeGlyph;
							}
							goto IL_0014;
						}
					}
				}
				return compositeGlyph;
			}

			// Token: 0x06000EBF RID: 3775 RVA: 0x000D8DEC File Offset: 0x000D7DEC
			public Table_glyf.SimpleGlyph GetSimpleGlyph()
			{
				Table_glyf.SimpleGlyph simpleGlyph;
				for (;;)
				{
					IL_0014:
					simpleGlyph = null;
					for (;;)
					{
						IL_0016:
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								return simpleGlyph;
							case 1:
								if (this.numberOfContours < 0)
								{
									return simpleGlyph;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0016;
								default:
									if (false)
									{
									}
									num = 2;
									continue;
								}
								break;
							case 2:
								simpleGlyph = new Table_glyf.SimpleGlyph(this, this.m_offsetHeader + 10U, this.ᜀ);
								if (true)
								{
								}
								num = 0;
								continue;
							}
							goto IL_0014;
						}
					}
				}
				return simpleGlyph;
			}

			// Token: 0x170004B8 RID: 1208
			// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x000D8E7C File Offset: 0x000D7E7C
			public short numberOfContours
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
					return this.ᜀ.GetShort(this.m_offsetHeader);
				}
			}

			// Token: 0x170004B9 RID: 1209
			// (get) Token: 0x06000EC1 RID: 3777 RVA: 0x000D8EC8 File Offset: 0x000D7EC8
			public short xMax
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
					return this.ᜀ.GetShort(this.m_offsetHeader + 6U);
				}
			}

			// Token: 0x170004BA RID: 1210
			// (get) Token: 0x06000EC2 RID: 3778 RVA: 0x000D8F18 File Offset: 0x000D7F18
			public short xMin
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
					return this.ᜀ.GetShort(this.m_offsetHeader + 2U);
				}
			}

			// Token: 0x170004BB RID: 1211
			// (get) Token: 0x06000EC3 RID: 3779 RVA: 0x000D8F68 File Offset: 0x000D7F68
			public short yMax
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
					return this.ᜀ.GetShort(this.m_offsetHeader + 8U);
				}
			}

			// Token: 0x170004BC RID: 1212
			// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x000D8FB8 File Offset: 0x000D7FB8
			public short yMin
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
					return this.ᜀ.GetShort(this.m_offsetHeader + 4U);
				}
			}

			// Token: 0x04000F52 RID: 3922
			private MBOBuffer ᜀ;

			// Token: 0x04000F53 RID: 3923
			public uint m_offsetHeader;

			// Token: 0x02000228 RID: 552
			public enum FieldOffsets
			{
				// Token: 0x04000F55 RID: 3925
				numberOfContours,
				// Token: 0x04000F56 RID: 3926
				xMax = 6,
				// Token: 0x04000F57 RID: 3927
				xMin = 2,
				// Token: 0x04000F58 RID: 3928
				yMax = 8,
				// Token: 0x04000F59 RID: 3929
				yMin = 4
			}
		}

		// Token: 0x02000229 RID: 553
		public enum MaskFlagComponent : short
		{
			// Token: 0x04000F5B RID: 3931
			ARG_1_AND_2_ARE_WORDS = 1,
			// Token: 0x04000F5C RID: 3932
			ARGS_ARE_XY_VALUES,
			// Token: 0x04000F5D RID: 3933
			MORE_COMPONENTS = 32,
			// Token: 0x04000F5E RID: 3934
			OVERLAP_COMPOUND = 1024,
			// Token: 0x04000F5F RID: 3935
			RESERVED = 16,
			// Token: 0x04000F60 RID: 3936
			ROUND_XY_TO_GRID = 4,
			// Token: 0x04000F61 RID: 3937
			SCALED_COMPOSITE_OFFSET = 2048,
			// Token: 0x04000F62 RID: 3938
			UNSCALED_COMPONENT_OFFSET = 4096,
			// Token: 0x04000F63 RID: 3939
			USE_MY_METRICS = 512,
			// Token: 0x04000F64 RID: 3940
			WE_HAVE_A_SCALE = 8,
			// Token: 0x04000F65 RID: 3941
			WE_HAVE_A_TWO_BY_TWO = 128,
			// Token: 0x04000F66 RID: 3942
			WE_HAVE_AN_X_AND_Y_SCALE = 64,
			// Token: 0x04000F67 RID: 3943
			WE_HAVE_INSTRUCTIONS = 256
		}

		// Token: 0x0200022A RID: 554
		public enum MaskFlagKnot : byte
		{
			// Token: 0x04000F69 RID: 3945
			isOnCurve = 1,
			// Token: 0x04000F6A RID: 3946
			isXByte,
			// Token: 0x04000F6B RID: 3947
			isXSameOrPozitive = 16,
			// Token: 0x04000F6C RID: 3948
			isYByte = 4,
			// Token: 0x04000F6D RID: 3949
			isYSameOrPozitive = 32,
			// Token: 0x04000F6E RID: 3950
			toRepeat = 8
		}

		// Token: 0x0200022B RID: 555
		public class SimpleGlyph
		{
			// Token: 0x06000EC5 RID: 3781 RVA: 0x000D9008 File Offset: 0x000D8008
			public SimpleGlyph(Table_glyf.header h, uint offset, MBOBuffer bufTable)
			{
				this.ᜁ = h;
				this.ᜂ = offset;
				this.ᜀ = bufTable;
			}

			// Token: 0x06000EC6 RID: 3782 RVA: 0x000D9030 File Offset: 0x000D8030
			public uint CalcLength()
			{
				switch (0)
				{
				default:
				{
					uint num2;
					for (;;)
					{
						int num = (int)(this.GetEndPtOfContour((uint)(this.ᜁ.numberOfContours - 1)) + 1);
						Table_glyf.SimpleGlyph.Coordinate[] array = new Table_glyf.SimpleGlyph.Coordinate[num];
						byte[] array2 = new byte[num];
						num2 = this.ᜂ + (uint)(this.ᜁ.numberOfContours * 2) + 2U + (uint)this.instructionLength;
						uint num3 = 0U;
						int num4 = 28;
						for (;;)
						{
							short byte3;
							switch (num4)
							{
							case 0:
								goto IL_04BD;
							case 1:
								goto IL_0463;
							case 2:
								array[(int)((UIntPtr)num3)].bOnCurve = true;
								num4 = 41;
								continue;
							case 3:
								if (num3 == 0U)
								{
									num4 = 8;
									continue;
								}
								array[(int)((UIntPtr)num3)].y = array[(int)((IntPtr)((long)((ulong)(num3 - 1U))))].y;
								num4 = 22;
								continue;
							case 4:
								array[0].x = 0;
								num4 = 15;
								continue;
							case 5:
								if ((ulong)num3 >= (ulong)((long)num))
								{
									num4 = 46;
									continue;
								}
								num4 = 14;
								continue;
							case 6:
								goto IL_02D9;
							case 7:
								goto IL_0203;
							case 8:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_045E;
								default:
									if (false)
									{
									}
									array[0].y = 0;
									num4 = 9;
									continue;
								}
								break;
							case 9:
								goto IL_0615;
							case 10:
							{
								int num5;
								byte @byte;
								if (num5 >= (int)@byte)
								{
									num4 = 7;
									continue;
								}
								byte byte2;
								array2[(int)((UIntPtr)(num3++))] = byte2;
								num5++;
								num4 = 24;
								continue;
							}
							case 11:
								if ((array2[(int)((UIntPtr)num3)] & 2) != 0)
								{
									num4 = 29;
									continue;
								}
								num4 = 39;
								continue;
							case 12:
								goto IL_0581;
							case 13:
								num4 = 31;
								continue;
							case 14:
								if ((array2[(int)((UIntPtr)num3)] & 1) != 0)
								{
									num4 = 2;
									continue;
								}
								goto IL_029C;
							case 15:
								goto IL_0581;
							case 16:
								goto IL_050D;
							case 17:
								if ((array2[(int)((UIntPtr)num3)] & 16) != 0)
								{
									num4 = 48;
									continue;
								}
								array[(int)((UIntPtr)num3)].x = -byte3;
								num4 = 38;
								continue;
							case 18:
								goto IL_0463;
							case 19:
								num3 = 0U;
								num4 = 6;
								continue;
							case 20:
								goto IL_0581;
							case 21:
							{
								if ((ulong)num3 >= (ulong)((long)num))
								{
									num4 = 33;
									continue;
								}
								byte byte2 = this.ᜀ.GetByte(num2++);
								array2[(int)((UIntPtr)(num3++))] = byte2;
								num4 = 37;
								continue;
							}
							case 22:
								goto IL_0615;
							case 23:
								if ((array2[(int)((UIntPtr)num3)] & 4) != 0)
								{
									num4 = 35;
									continue;
								}
								num4 = 49;
								continue;
							case 24:
								goto IL_04BD;
							case 25:
								goto IL_0581;
							case 26:
								goto IL_02FB;
							case 27:
								num4 = 3;
								continue;
							case 28:
								goto IL_0203;
							case 29:
								byte3 = (short)this.ᜀ.GetByte(num2++);
								num4 = 17;
								continue;
							case 30:
							{
								byte @byte = this.ᜀ.GetByte(num2++);
								int num5 = 0;
								num4 = 0;
								continue;
							}
							case 31:
								if (num3 == 0U)
								{
									num4 = 4;
									continue;
								}
								array[(int)((UIntPtr)num3)].x = array[(int)((IntPtr)((long)((ulong)(num3 - 1U))))].x;
								num4 = 12;
								continue;
							case 32:
								goto IL_050D;
							case 33:
								num3 = 0U;
								num4 = 32;
								continue;
							case 34:
							{
								byte byte4;
								array[(int)((UIntPtr)num3)].y = (short)byte4;
								num4 = 43;
								continue;
							}
							case 35:
							{
								byte byte4 = this.ᜀ.GetByte(num2++);
								num4 = 44;
								continue;
							}
							case 36:
								goto IL_0615;
							case 37:
							{
								byte byte2;
								if ((byte2 & 8) != 0)
								{
									num4 = 30;
									continue;
								}
								goto IL_0203;
							}
							case 38:
								goto IL_0581;
							case 39:
								if ((array2[(int)((UIntPtr)num3)] & 16) != 0)
								{
									num4 = 13;
									continue;
								}
								array[(int)((UIntPtr)num3)].x = this.ᜀ.GetShort(num2);
								num2 += 2U;
								num4 = 20;
								continue;
							case 40:
								if ((ulong)num3 >= (ulong)((long)num))
								{
									num4 = 19;
									continue;
								}
								num4 = 11;
								continue;
							case 41:
								goto IL_029C;
							case 42:
								goto IL_0615;
							case 43:
								goto IL_0615;
							case 44:
							{
								if ((array2[(int)((UIntPtr)num3)] & 32) != 0)
								{
									num4 = 34;
									continue;
								}
								byte byte4;
								array[(int)((UIntPtr)num3)].y = (short)(-(short)byte4);
								num4 = 36;
								continue;
							}
							case 45:
								goto IL_02D9;
							case 46:
								num3 = 0U;
								num4 = 1;
								continue;
							case 47:
								if ((ulong)num3 >= (ulong)((long)num))
								{
									num4 = 26;
									continue;
								}
								num4 = 23;
								continue;
							case 48:
								goto IL_045E;
							case 49:
								if ((array2[(int)((UIntPtr)num3)] & 32) != 0)
								{
									num4 = 27;
									continue;
								}
								array[(int)((UIntPtr)num3)].y = this.ᜀ.GetShort(num2);
								num2 += 2U;
								num4 = 42;
								continue;
							}
							break;
							IL_0203:
							num4 = 21;
							continue;
							IL_029C:
							if (true)
							{
							}
							num3 += 1U;
							num4 = 16;
							continue;
							IL_02D9:
							num4 = 47;
							continue;
							IL_045E:
							array[(int)((UIntPtr)num3)].x = byte3;
							num4 = 25;
							continue;
							IL_0463:
							num4 = 40;
							continue;
							IL_04BD:
							num4 = 10;
							continue;
							IL_050D:
							num4 = 5;
							continue;
							IL_0581:
							num3 += 1U;
							num4 = 18;
							continue;
							IL_0615:
							num3 += 1U;
							num4 = 45;
						}
					}
					IL_02FB:
					return num2 - this.ᜂ;
				}
				}
			}

			// Token: 0x06000EC7 RID: 3783 RVA: 0x000D96B4 File Offset: 0x000D86B4
			public Table_glyf.SimpleGlyph.Coordinate[] GetDecodedRelativeCoordinates()
			{
				switch (0)
				{
				default:
				{
					Table_glyf.SimpleGlyph.Coordinate[] array;
					for (;;)
					{
						int num = (int)(this.GetEndPtOfContour((uint)(this.ᜁ.numberOfContours - 1)) + 1);
						array = new Table_glyf.SimpleGlyph.Coordinate[num];
						byte[] array2 = new byte[num];
						uint num2 = this.ᜂ + (uint)(this.ᜁ.numberOfContours * 2) + 2U + (uint)this.instructionLength;
						uint num3 = 0U;
						int num4 = 11;
						for (;;)
						{
							switch (num4)
							{
							case 0:
								goto IL_0582;
							case 1:
							{
								if ((ulong)num3 >= (ulong)((long)num))
								{
									num4 = 41;
									continue;
								}
								byte @byte = this.ᜀ.GetByte(num2++);
								array2[(int)((UIntPtr)(num3++))] = @byte;
								num4 = 22;
								continue;
							}
							case 2:
								goto IL_0441;
							case 3:
							{
								if ((array2[(int)((UIntPtr)num3)] & 16) != 0)
								{
									num4 = 26;
									continue;
								}
								byte byte2;
								array[(int)((UIntPtr)num3)].x = (short)(-(short)byte2);
								num4 = 18;
								continue;
							}
							case 4:
							{
								byte byte3;
								array[(int)((UIntPtr)num3)].y = (short)byte3;
								num4 = 9;
								continue;
							}
							case 5:
								if ((array2[(int)((UIntPtr)num3)] & 32) != 0)
								{
									num4 = 23;
									continue;
								}
								array[(int)((UIntPtr)num3)].y = this.ᜀ.GetShort(num2);
								num2 += 2U;
								num4 = 0;
								continue;
							case 6:
								if ((array2[(int)((UIntPtr)num3)] & 16) != 0)
								{
									num4 = 24;
									continue;
								}
								array[(int)((UIntPtr)num3)].x = this.ᜀ.GetShort(num2);
								num2 += 2U;
								num4 = 20;
								continue;
							case 7:
								goto IL_0290;
							case 8:
								goto IL_0441;
							case 9:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0453;
								default:
									if (false)
									{
									}
									goto IL_0582;
								}
								break;
							case 10:
								goto IL_0332;
							case 11:
								goto IL_0332;
							case 12:
								if ((ulong)num3 >= (ulong)((long)num))
								{
									num4 = 31;
									continue;
								}
								num4 = 16;
								continue;
							case 13:
							{
								byte byte4 = this.ᜀ.GetByte(num2++);
								int num5 = 0;
								num4 = 30;
								continue;
							}
							case 14:
								num3 = 0U;
								num4 = 33;
								continue;
							case 15:
								if ((ulong)num3 >= (ulong)((long)num))
								{
									num4 = 17;
									continue;
								}
								num4 = 36;
								continue;
							case 16:
								if ((array2[(int)((UIntPtr)num3)] & 4) != 0)
								{
									num4 = 40;
									continue;
								}
								num4 = 5;
								continue;
							case 17:
								num3 = 0U;
								num4 = 42;
								continue;
							case 18:
								goto IL_0441;
							case 19:
							{
								if ((array2[(int)((UIntPtr)num3)] & 32) != 0)
								{
									num4 = 4;
									continue;
								}
								byte byte3;
								array[(int)((UIntPtr)num3)].y = (short)(-(short)byte3);
								num4 = 28;
								continue;
							}
							case 20:
								goto IL_0441;
							case 21:
								goto IL_0353;
							case 22:
							{
								byte @byte;
								if ((@byte & 8) != 0)
								{
									num4 = 13;
									continue;
								}
								goto IL_0332;
							}
							case 23:
								array[(int)((UIntPtr)num3)].y = 0;
								num4 = 38;
								continue;
							case 24:
								array[(int)((UIntPtr)num3)].x = 0;
								num4 = 8;
								continue;
							case 25:
								array[(int)((UIntPtr)num3)].bOnCurve = true;
								num4 = 29;
								continue;
							case 26:
							{
								byte byte2;
								array[(int)((UIntPtr)num3)].x = (short)byte2;
								num4 = 2;
								continue;
							}
							case 27:
								goto IL_0353;
							case 28:
								goto IL_0582;
							case 29:
								if (true)
								{
								}
								goto IL_0458;
							case 30:
								goto IL_01B5;
							case 31:
								return array;
							case 32:
								if ((ulong)num3 >= (ulong)((long)num))
								{
									num4 = 14;
									continue;
								}
								num4 = 35;
								continue;
							case 33:
								goto IL_052C;
							case 34:
								goto IL_0453;
							case 35:
								if ((array2[(int)((UIntPtr)num3)] & 1) != 0)
								{
									num4 = 25;
									continue;
								}
								goto IL_0458;
							case 36:
								if ((array2[(int)((UIntPtr)num3)] & 2) != 0)
								{
									num4 = 37;
									continue;
								}
								num4 = 6;
								continue;
							case 37:
							{
								byte byte2 = this.ᜀ.GetByte(num2++);
								num4 = 3;
								continue;
							}
							case 38:
								goto IL_0582;
							case 39:
								goto IL_01B5;
							case 40:
							{
								byte byte3 = this.ᜀ.GetByte(num2++);
								num4 = 19;
								continue;
							}
							case 41:
								num3 = 0U;
								num4 = 27;
								continue;
							case 42:
								goto IL_0290;
							case 43:
							{
								byte byte4;
								int num5;
								if (num5 >= (int)byte4)
								{
									num4 = 10;
									continue;
								}
								byte @byte;
								array2[(int)((UIntPtr)(num3++))] = @byte;
								num5++;
								num4 = 39;
								continue;
							}
							}
							break;
							IL_01B5:
							num4 = 43;
							continue;
							IL_0290:
							num4 = 12;
							continue;
							IL_0332:
							num4 = 1;
							continue;
							IL_0353:
							num4 = 32;
							continue;
							IL_0441:
							num3 += 1U;
							num4 = 34;
							continue;
							IL_0458:
							num3 += 1U;
							num4 = 21;
							continue;
							IL_052C:
							num4 = 15;
							continue;
							IL_0453:
							goto IL_052C;
							IL_0582:
							num3 += 1U;
							num4 = 7;
						}
					}
					return array;
				}
				}
			}

			// Token: 0x06000EC8 RID: 3784 RVA: 0x000D9C5C File Offset: 0x000D8C5C
			public ushort GetEndPtOfContour(uint i)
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
				if ((ulong)i < (ulong)((long)this.ᜁ.numberOfContours))
				{
					return this.ᜀ.GetUshort(this.ᜂ + i * 2U);
				}
				IL_0038:
				if (true)
				{
				}
				throw new ArgumentOutOfRangeException();
			}

			// Token: 0x06000EC9 RID: 3785 RVA: 0x000D9CC4 File Offset: 0x000D8CC4
			public int[] GetEndPtOfContours()
			{
				int[] array;
				for (;;)
				{
					array = new int[(int)this.ᜁ.numberOfContours];
					int num = 0;
					int num2 = 3;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						case 1:
							goto IL_0022;
						default:
							goto IL_0022;
						}
						IL_005B:
						num2 = 2;
						continue;
						IL_0022:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							return array;
						case 1:
							goto IL_005B;
						case 2:
							if (num >= (int)this.ᜁ.numberOfContours)
							{
								num2 = 0;
								continue;
							}
							array[num] = (int)this.GetEndPtOfContour((uint)num);
							num++;
							if (true)
							{
							}
							num2 = 1;
							continue;
						case 3:
							goto IL_005B;
						}
						break;
					}
				}
				return array;
			}

			// Token: 0x06000ECA RID: 3786 RVA: 0x000D9D70 File Offset: 0x000D8D70
			public byte GetInstruction(uint i)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0039;
				}
				if (false)
				{
				}
				if (i < (uint)this.instructionLength)
				{
					uint num = this.ᜂ + (uint)(this.ᜁ.numberOfContours * 2) + 2U;
					return this.ᜀ.GetByte(num + i);
				}
				if (true)
				{
				}
				IL_0039:
				throw new ArgumentOutOfRangeException();
			}

			// Token: 0x170004BD RID: 1213
			// (get) Token: 0x06000ECB RID: 3787 RVA: 0x000D9DE4 File Offset: 0x000D8DE4
			public ushort instructionLength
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
					return this.ᜀ.GetUshort(this.ᜂ + (uint)(this.ᜁ.numberOfContours * 2));
				}
			}

			// Token: 0x04000F6F RID: 3951
			private MBOBuffer ᜀ;

			// Token: 0x04000F70 RID: 3952
			private Table_glyf.header ᜁ;

			// Token: 0x04000F71 RID: 3953
			private uint ᜂ;

			// Token: 0x0200022C RID: 556
			public struct Coordinate
			{
				// Token: 0x04000F72 RID: 3954
				public bool bOnCurve;

				// Token: 0x04000F73 RID: 3955
				private int[] \u2593\u0085\u00AD\u009B;

				// Token: 0x04000F74 RID: 3956
				private float \u2609\u008D\u008A\u00AE;

				// Token: 0x04000F75 RID: 3957
				public short x;

				// Token: 0x04000F76 RID: 3958
				public short y;
			}
		}
	}
}
