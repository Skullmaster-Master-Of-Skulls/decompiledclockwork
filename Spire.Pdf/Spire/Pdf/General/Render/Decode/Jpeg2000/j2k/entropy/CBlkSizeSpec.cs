using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy
{
	// Token: 0x02000E71 RID: 3697
	public class CBlkSizeSpec : ModuleSpec
	{
		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x06006D36 RID: 27958 RVA: 0x0058C740 File Offset: 0x0058B740
		public virtual int MaxCBlkWidth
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
				return this.ᜁ;
			}
		}

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x06006D37 RID: 27959 RVA: 0x0058C784 File Offset: 0x0058B784
		public virtual int MaxCBlkHeight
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
				return this.ᜂ;
			}
		}

		// Token: 0x06006D38 RID: 27960 RVA: 0x0058C7C8 File Offset: 0x0058B7C8
		public CBlkSizeSpec(int nt, int nc, byte type)
			: base(nt, nc, type)
		{
		}

		// Token: 0x06006D39 RID: 27961 RVA: 0x0058C7E0 File Offset: 0x0058B7E0
		public CBlkSizeSpec(int nt, int nc, byte type, ParameterList pl)
		{
			int num = 0;
			base..ctor(nt, nc, type);
			bool flag = true;
			string parameter = pl.getParameter(PdfNamedAction.b("㵽\ue27f\uee81\uef83\uf585\ue187\uf089", num));
			spr\u238D.ᜁ ᜁ = new spr\u238D.ᜁ(parameter);
			byte b = 0;
			bool[] array = null;
			bool[] array2 = null;
			string text = null;
			while (ᜁ.ᜃ())
			{
				text = ᜁ.ᜄ();
				char c = text[0];
				if (c != 'c')
				{
					if (c == 't')
					{
						array = ModuleSpec.parseIdx(text, this.nTiles);
						if (b == 1)
						{
							b = 3;
						}
						else
						{
							b = 2;
						}
					}
					else
					{
						if (!char.IsDigit(text[0]))
						{
							string text2 = PdfNamedAction.b("㱽\ue17f\ue681ꒃ\ue585\ue787\ue489ﾋ揄\ue28f\ue791\uf793\ue295\uf197\uf599\uf29b뺝욟춡횣蚥\ud8a7쮩\udeab쾭\uddafힱ삳펵쪷肹鲻", num) + text;
							throw new ArgumentException(text2);
						}
						int[] array3;
						for (;;)
						{
							array3 = new int[2];
							try
							{
								array3[0] = int.Parse(text);
								if (array3[0] > StdEntropyCoderOptions.MAX_CB_DIM)
								{
									string text2 = PdfNamedAction.b("好썿\ue081\ue883\ued85ﮇ\ue389\uf68bꦍ낏\ufd91\ue493\ue295\uf197\uf599\uf29b뺝骟芡킣캥춧誩쾫솭풯ힱ馳풵풷햹\udfbb햽\ue7bf뇁\ue4c3뇅ꇇ껉룋ꛍ\uf0cf뇑뗓룕뛗뗙\ua8dbﻝ苟蟡쓣臥髧迩跫髭闯胱퓳苵郷鯹鋻\udefd", num) + StdEntropyCoderOptions.MAX_CB_DIM;
									throw new ArgumentException(text2);
								}
								if (array3[0] < StdEntropyCoderOptions.MIN_CB_DIM)
								{
									string text2 = PdfNamedAction.b("好썿\ue081\ue883\ued85ﮇ\ue389\uf68bꦍ낏\ufd91\ue493\ue295\uf197\uf599\uf29b뺝骟芡킣캥춧誩쾫솭풯ힱ馳풵풷햹\udfbb햽\ue7bf뇁\ue4c3뇅ꇇ껉룋ꛍ\uf0cf뇑뗓룕뛗뗙\ua8dbﻝ苟蟡쓣諥跧駩鿫컭蓯髱闳飵\ud8f7", num) + StdEntropyCoderOptions.MIN_CB_DIM;
									throw new ArgumentException(text2);
								}
								if (array3[0] != 1 << MathUtil.log2(array3[0]))
								{
									string text2 = PdfNamedAction.b("好썿\ue081\ue883\ued85ﮇ\ue389\uf68bꦍ낏\ufd91\ue493\ue295\uf197\uf599\uf29b뺝骟芡킣캥춧誩쾫솭풯ힱ馳풵풷햹\udfbb햽\ue7bf뇁\ue4c3뇅ꇇ껉룋ꛍ\uf0cf뿑ꇓꗕ곗龎뻛믝샟菡쓣雥蟧鷩觫鳭탯鷱鋳훵쫷", num);
									throw new ArgumentException(text2);
								}
								goto IL_01FB;
							}
							catch (FormatException)
							{
								string text2 = PdfNamedAction.b("好썿\ue081\ue883\ued85ﮇ\ue389\uf68bꦍ낏\ufd91\ue493\ue295\uf197\uf599\uf29b뺝骟芡킣캥춧誩쾫솭풯ힱ馳풵풷햹\udfbb햽\ue7bf뇁\ue4c3뇅ꇇ껉룋ꛍ\uf0cf뇑믓ꏕ듗뻙ﳛ냝迟雡쓣蓥跧쫩鳫迭苯臱釳鋵훷", num);
								throw new ArgumentException(text2);
							}
							goto IL_018D;
							try
							{
								IL_01FB:
								text = ᜁ.ᜄ();
								goto IL_0267;
							}
							catch (ArgumentOutOfRangeException)
							{
								string text2 = PdfNamedAction.b("好썿\ue081\ue883\ued85ﮇ\ue389\uf68bꦍ낏\ufd91\ue493\ue295\uf197\uf599\uf29b뺝骟芡잣즥\udda7용좫躭\udeaf\uddb1삳隵좷\udbb9캻춽ꖿ\ue2c1냃껅귇\ueac9꿋ꇍ듏럑陸듕듗뗙뿛뗝쟟釡쓣軥跧菩诫蛭蓯", num);
								throw new ArgumentException(text2);
							}
							goto IL_021E;
							try
							{
								IL_0267:
								array3[1] = int.Parse(text);
								if (array3[1] > StdEntropyCoderOptions.MAX_CB_DIM)
								{
									string text2 = PdfNamedAction.b("好썿\ue081\ue883\ued85ﮇ\ue389\uf68bꦍ낏\ufd91\ue493\ue295\uf197\uf599\uf29b뺝骟芡킣캥춧誩쾫솭풯ힱ馳풵풷햹\udfbb햽\ue7bf뇁\ue4c3껅귇ꏉꯋꛍ\ua4cf\uf2d1럓럕뛗듙돛ꫝ샟胡臣웥迧飩觫迭蓯韱蛳훵賷鋹鷻都\u20ff", num) + StdEntropyCoderOptions.MAX_CB_DIM;
									throw new ArgumentException(text2);
								}
								if (array3[1] < StdEntropyCoderOptions.MIN_CB_DIM)
								{
									string text2 = PdfNamedAction.b("好썿\ue081\ue883\ued85ﮇ\ue389\uf68bꦍ낏\ufd91\ue493\ue295\uf197\uf599\uf29b뺝骟芡킣캥춧誩쾫솭풯ힱ馳풵풷햹\udfbb햽\ue7bf뇁\ue4c3껅귇ꏉꯋꛍ\ua4cf\uf2d1럓럕뛗듙돛ꫝ샟胡臣웥蓧迩鿫鷭탯蛱鳳韵雷\udaf9", num) + StdEntropyCoderOptions.MIN_CB_DIM;
									throw new ArgumentException(text2);
								}
								if (array3[1] != 1 << MathUtil.log2(array3[1]))
								{
									string text2 = PdfNamedAction.b("好썿\ue081\ue883\ued85ﮇ\ue389\uf68bꦍ낏\ufd91\ue493\ue295\uf197\uf599\uf29b뺝骟芡킣캥춧誩쾫솭풯ힱ馳풵풷햹\udfbb햽\ue7bf뇁\ue4c3껅귇ꏉꯋꛍ\ua4cf\uf2d1맓ꏕꯗ껙ﳛ볝藟싡藣웥飧藩鯫语苯틱鯳郵\ud8f7죹", num);
									throw new ArgumentException(text2);
								}
								if (array3[0] * array3[1] > StdEntropyCoderOptions.MAX_CB_AREA)
								{
									string text2 = PdfNamedAction.b("好썿\ue081\ue883\ued85ﮇ\ue389\uf68bꦍ낏\ufd91\ue493\ue295\uf197\uf599\uf29b뺝骟芡\uf0a3캥춧誩쾫솭풯ힱ馳풵풷햹\udfbb햽\ue7bf뇁\ue4c3Ʂ뫇꿉귋\ueecd\uf8cf믑䀘돕\uf6d7龎ꯛ럝蓟雡賣쳥胧迩藫觭飯蛱\uddf3훵鯷鯹鋻都濿瘁␃搅洇⨉欋簍甏猑怓猕樗㨙栛瘝䄟䰡У", num) + StdEntropyCoderOptions.MAX_CB_AREA;
									throw new ArgumentException(text2);
								}
								goto IL_03E3;
							}
							catch (FormatException)
							{
								string text2 = PdfNamedAction.b("好썿\ue081\ue883\ued85ﮇ\ue389\uf68bꦍ낏\ufd91\ue493\ue295\uf197\uf599\uf29b뺝骟芡킣캥춧誩쾫솭풯ힱ馳풵풷햹\udfbb햽\ue7bf뇁\ue4c3껅귇ꏉꯋꛍ\ua4cf\uf2d1럓맕귗뛙룛ﻝ軟跡郣웥諧迩쳫黭釯胱蟳鏵鳷퓹", num);
								throw new ArgumentException(text2);
							}
						}
						IL_019C:
						int i;
						if (i < 0)
						{
							continue;
						}
						int j = array2.Length - 1;
						goto IL_03B5;
						IL_03E3:
						if (array3[0] > this.ᜁ)
						{
							this.ᜁ = array3[0];
						}
						if (array3[1] > this.ᜂ)
						{
							this.ᜂ = array3[1];
						}
						if (flag)
						{
							this.setDefault(array3);
							flag = false;
						}
						switch (b)
						{
						case 0:
							this.setDefault(array3);
							continue;
						case 1:
							for (j = array2.Length - 1; j >= 0; j--)
							{
								if (array2[j])
								{
									this.setCompDef(j, array3);
								}
							}
							continue;
						case 2:
							for (i = array.Length - 1; i >= 0; i--)
							{
								if (array[i])
								{
									this.setTileDef(i, array3);
								}
							}
							continue;
						default:
							i = array.Length - 1;
							goto IL_019C;
						}
						IL_03B5:
						if (j < 0)
						{
							i--;
							goto IL_019C;
						}
						if (array[i])
						{
							goto IL_018D;
						}
						IL_00B6:
						j--;
						goto IL_03B5;
						IL_018D:
						if (!array2[j])
						{
							goto IL_00B6;
						}
						IL_021E:
						this.setTileCompVal(i, j, array3);
						goto IL_00B6;
					}
				}
				else
				{
					array2 = ModuleSpec.parseIdx(text, this.nComp);
					if (b == 2)
					{
						b = 3;
					}
					else
					{
						b = 1;
					}
				}
			}
		}

		// Token: 0x06006D3A RID: 27962 RVA: 0x0058CC84 File Offset: 0x0058BC84
		public virtual int getCBlkWidth(byte type, int t, int c)
		{
			int[] array;
			for (;;)
			{
				IL_0024:
				array = null;
				for (;;)
				{
					IL_0028:
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 2;
							continue;
						case 1:
							goto IL_0065;
						case 2:
							goto IL_008C;
						case 3:
							switch (type)
							{
							case 0:
								array = (int[])this.getDefault();
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0028;
								default:
									if (true)
									{
									}
									if (false)
									{
									}
									num = 4;
									continue;
								}
								break;
							case 1:
								array = (int[])this.getCompDef(c);
								num = 6;
								continue;
							case 2:
								array = (int[])this.getTileDef(t);
								num = 1;
								continue;
							case 3:
								array = (int[])this.getTileCompVal(t, c);
								num = 5;
								continue;
							default:
								num = 0;
								continue;
							}
							break;
						case 4:
							goto IL_00EE;
						case 5:
							goto IL_00A7;
						case 6:
							goto IL_007F;
						}
						goto IL_0024;
					}
				}
			}
			IL_0065:
			IL_007F:
			IL_008C:
			IL_00A7:
			IL_00EE:
			return array[0];
		}

		// Token: 0x06006D3B RID: 27963 RVA: 0x0058CD84 File Offset: 0x0058BD84
		public virtual int getCBlkHeight(byte type, int t, int c)
		{
			int[] array;
			for (;;)
			{
				IL_0024:
				array = null;
				for (;;)
				{
					IL_0028:
					int num = 5;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_008C;
						case 1:
							num = 0;
							continue;
						case 2:
							goto IL_0065;
						case 3:
							goto IL_007F;
						case 4:
							goto IL_00A7;
						case 5:
							switch (type)
							{
							case 0:
								array = (int[])this.getDefault();
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0028;
								default:
									if (true)
									{
									}
									if (false)
									{
									}
									num = 6;
									continue;
								}
								break;
							case 1:
								array = (int[])this.getCompDef(c);
								num = 3;
								continue;
							case 2:
								array = (int[])this.getTileDef(t);
								num = 2;
								continue;
							case 3:
								array = (int[])this.getTileCompVal(t, c);
								num = 4;
								continue;
							default:
								num = 1;
								continue;
							}
							break;
						case 6:
							goto IL_00EE;
						}
						goto IL_0024;
					}
				}
			}
			IL_0065:
			IL_007F:
			IL_008C:
			IL_00A7:
			IL_00EE:
			return array[1];
		}

		// Token: 0x06006D3C RID: 27964 RVA: 0x0058CE84 File Offset: 0x0058BE84
		public override void setDefault(object value_Renamed)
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
			base.setDefault(value_Renamed);
			this.ᜀ((int[])value_Renamed);
		}

		// Token: 0x06006D3D RID: 27965 RVA: 0x0058CED4 File Offset: 0x0058BED4
		public override void setTileDef(int t, object value_Renamed)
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
			base.setTileDef(t, value_Renamed);
			this.ᜀ((int[])value_Renamed);
		}

		// Token: 0x06006D3E RID: 27966 RVA: 0x0058CF24 File Offset: 0x0058BF24
		public override void setCompDef(int c, object value_Renamed)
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
			base.setCompDef(c, value_Renamed);
			this.ᜀ((int[])value_Renamed);
		}

		// Token: 0x06006D3F RID: 27967 RVA: 0x0058CF74 File Offset: 0x0058BF74
		public override void setTileCompVal(int t, int c, object value_Renamed)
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
			base.setTileCompVal(t, c, value_Renamed);
			this.ᜀ((int[])value_Renamed);
		}

		// Token: 0x06006D40 RID: 27968 RVA: 0x0058CFC4 File Offset: 0x0058BFC4
		private void ᜀ(int[] A_0)
		{
			int num = 3;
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
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						goto IL_0094;
					case 1:
						return;
					case 2:
						goto IL_0074;
					case 4:
						this.ᜂ = A_0[1];
						num = 1;
						continue;
					case 5:
						if (A_0[1] > this.ᜂ)
						{
							num = 4;
							continue;
						}
						return;
					}
					if (A_0[0] > this.ᜁ)
					{
						num = 0;
						continue;
					}
					IL_0074:
					num = 5;
					continue;
				}
				IL_0094:
				this.ᜁ = A_0[0];
				num = 2;
			}
		}

		// Token: 0x04005A27 RID: 23079
		private long \u2460\u009C\u0092\u00A8;

		// Token: 0x04005A28 RID: 23080
		private int[] \u2593\u00A3\u00B0\u0098;

		// Token: 0x04005A29 RID: 23081
		private const string ᜀ = "Cblksiz";

		// Token: 0x04005A2A RID: 23082
		private int ᜁ;

		// Token: 0x04005A2B RID: 23083
		private int ᜂ;
	}
}
