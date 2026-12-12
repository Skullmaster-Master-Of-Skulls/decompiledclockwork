using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization
{
	// Token: 0x02000CFD RID: 3325
	public class QuantTypeSpec : ModuleSpec
	{
		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x060064CB RID: 25803 RVA: 0x005049FC File Offset: 0x005039FC
		public virtual bool FullyReversible
		{
			get
			{
				int num = 4;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
					{
						int num3;
						num3--;
						num2 = 3;
						continue;
					}
					case 2:
					{
						int num3;
						if (num3 < 0)
						{
							num2 = 5;
							continue;
						}
						int num4 = this.nComp - 1;
						num2 = 10;
						continue;
					}
					case 3:
						goto IL_00B3;
					case 4:
					{
						int num3 = this.nTiles - 1;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 11;
							continue;
						}
						break;
					}
					case 5:
						return true;
					case 6:
					{
						int num4;
						if (num4 < 0)
						{
							num2 = 1;
							continue;
						}
						num2 = 9;
						continue;
					}
					case 7:
						return false;
					case 8:
						goto IL_0101;
					case 9:
					{
						int num3;
						int num4;
						if (this.specValType[num3][num4] != 0)
						{
							num2 = 7;
							continue;
						}
						if (true)
						{
						}
						num4--;
						num2 = 8;
						continue;
					}
					case 10:
						goto IL_0101;
					case 11:
						goto IL_00B3;
					}
					if (((string)this.getDefault()).Equals(PdfNamedAction.b("\uf081\ue183\uf085\ued87\uf889ﾋ\ue78d\uf28fﺑ\uf193", num)))
					{
						num2 = 4;
						continue;
					}
					return false;
					IL_00B3:
					num2 = 2;
					continue;
					IL_0101:
					num2 = 6;
				}
				return true;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x060064CC RID: 25804 RVA: 0x00504B60 File Offset: 0x00503B60
		public virtual bool FullyNonReversible
		{
			get
			{
				int num = 10;
				for (;;)
				{
					int num2 = this.nTiles - 1;
					int num3 = 1;
					for (;;)
					{
						int num4;
						switch (num3)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0083;
							default:
								goto IL_0118;
							}
							break;
						case 1:
							goto IL_00BC;
						case 2:
							if (num4 < 0)
							{
								num3 = 6;
								continue;
							}
							num3 = 4;
							continue;
						case 3:
							goto IL_00BC;
						case 4:
							goto IL_0083;
						case 5:
							goto IL_004C;
						case 6:
							num2--;
							num3 = 3;
							continue;
						case 7:
							if (num2 < 0)
							{
								num3 = 9;
								continue;
							}
							num4 = this.nComp - 1;
							num3 = 5;
							continue;
						case 8:
							goto IL_004C;
						case 9:
							return true;
						}
						break;
						IL_004C:
						num3 = 2;
						continue;
						IL_0083:
						if (((string)this.getSpec(num2, num4)).Equals(PdfNamedAction.b("慎\uef89懲\ueb8d\ue28f\ue191ﶓ\uf495\uf497ﾙ", num)))
						{
							num3 = 0;
							continue;
						}
						if (true)
						{
						}
						num4--;
						num3 = 8;
						continue;
						IL_00BC:
						num3 = 7;
					}
				}
				return true;
				IL_0118:
				if (false)
				{
				}
				return false;
			}
		}

		// Token: 0x060064CD RID: 25805 RVA: 0x00504C90 File Offset: 0x00503C90
		public QuantTypeSpec(int nt, int nc, byte type)
			: base(nt, nc, type)
		{
		}

		// Token: 0x060064CE RID: 25806 RVA: 0x00504CA8 File Offset: 0x00503CA8
		public QuantTypeSpec(int nt, int nc, byte type, ParameterList pl)
		{
			int num = 2;
			base..ctor(nt, nc, type);
			string parameter = pl.getParameter(PdfNamedAction.b("텿\uf681ﶃ\uf685\ued87", num));
			if (parameter != null)
			{
				spr\u238D.ᜁ ᜁ = new spr\u238D.ᜁ(parameter);
				byte b = 0;
				bool[] array = null;
				bool[] array2 = null;
				while (ᜁ.ᜃ())
				{
					string text = ᜁ.ᜄ().ToLower();
					char c = text[0];
					switch (c)
					{
					case 'c':
						array2 = ModuleSpec.parseIdx(text, this.nComp);
						if (b == 2)
						{
							b = 3;
							continue;
						}
						b = 1;
						continue;
					case 'd':
					case 'e':
						break;
					default:
						switch (c)
						{
						case 'r':
							goto IL_0314;
						case 't':
							array = ModuleSpec.parseIdx(text, this.nTiles);
							if (b == 1)
							{
								b = 3;
								continue;
							}
							b = 2;
							continue;
						}
						throw new ArgumentException(PdfNamedAction.b("핿\uec81\uef83\ue885\ue787ﶉ\ue28b꺍\ue08f\uf391\ue693\uf795\uf597ﾙ\ue89bﮝ튟芡슣즥\udaa7誩讫莭\ue1af욱춳욵\uddb7鶹鲻톽낿뛁귃꧅ꛇ\uf0c9\ueccb", num) + text);
					}
					IL_0314:
					if (!text.ToUpper().Equals(PdfNamedAction.b("\uf27f\ue781\uf283\ue385慎黎\ue58b\uec8dﲏ\uf791", num).ToUpper()) && !text.ToUpper().Equals(PdfNamedAction.b("\ue47f\ue781\uf683\uef85ﺇ\uef89\ue88b", num).ToUpper()) && !text.ToUpper().Equals(PdfNamedAction.b("\ue57f嬨\uf483\ue985ﶇ\ue489\ue88b\ueb8d\uf48f", num).ToUpper()))
					{
						throw new ArgumentException(PdfNamedAction.b("핿\uec81\uef83\ue885\ue787ﶉ\ue28b꺍\ue08f\uf391\ue693\uf795\uf597ﾙ\ue89bﮝ튟芡슣즥\udaa7誩讫莭\ue1af욱춳욵\uddb7鶹鲻톽낿뛁귃꧅ꛇ\uf0c9\ueccb", num) + text);
					}
					if (pl.getBooleanParameter(PdfNamedAction.b("\uec7f\ued81\uf783\uf585\ue487\uef89ﾋﶍ", num)))
					{
						if (!text.ToUpper().Equals(PdfNamedAction.b("\ue47f\ue781\uf683\uef85ﺇ\uef89\ue88b", num).ToUpper()))
						{
							if (!text.ToUpper().Equals(PdfNamedAction.b("\ue57f嬨\uf483\ue985ﶇ\ue489\ue88b\ueb8d\uf48f", num).ToUpper()))
							{
								goto IL_020A;
							}
						}
						throw new ArgumentException(PdfNamedAction.b("썿\ue381\uea83\ue885\ue787ﺉ겋ﮍ\ue38f\uf791뒓\uf895\uf797\uf499벛\uec9d얟풡솣풥\udba7쎩캫슭햯銱얳쎵\ud9b7풹좻ힽ몿ꏁ냃꿅Ꟈ\ua4c9\ueccb맍맏ꛑ볓\uf6d5ￗ\uf7d9냛뇝鏟釡裣菥鯧駩쯫컭鿯英胳鿵韷铹", num));
					}
					IL_020A:
					if (b == 0)
					{
						this.setDefault(text);
					}
					else if (b == 2)
					{
						for (int i = array.Length - 1; i >= 0; i--)
						{
							if (array[i])
							{
								this.setTileDef(i, text);
							}
						}
					}
					else if (b == 1)
					{
						for (int j = array2.Length - 1; j >= 0; j--)
						{
							if (array2[j])
							{
								this.setCompDef(j, text);
							}
						}
					}
					else
					{
						for (int k = array.Length - 1; k >= 0; k--)
						{
							for (int l = array2.Length - 1; l >= 0; l--)
							{
								if (array[k] && array2[l])
								{
									this.setTileCompVal(k, l, text);
								}
							}
						}
					}
					b = 0;
					array = null;
					array2 = null;
				}
				if (this.getDefault() == null)
				{
					int num2 = 0;
					for (int m = nt - 1; m >= 0; m--)
					{
						for (int n = nc - 1; n >= 0; n--)
						{
							if (this.specValType[m][n] == 0)
							{
								num2++;
							}
						}
					}
					if (num2 != 0)
					{
						if (pl.getBooleanParameter(PdfNamedAction.b("\uec7f\ued81\uf783\uf585\ue487\uef89ﾋﶍ", num)))
						{
							this.setDefault(PdfNamedAction.b("\uf27f\ue781\uf283\ue385慎黎\ue58b\uec8dﲏ\uf791", num));
							return;
						}
						this.setDefault(PdfNamedAction.b("\ue57f嬨\uf483\ue985ﶇ\ue489\ue88b\ueb8d\uf48f", num));
						return;
					}
					else
					{
						this.setDefault(this.getTileCompVal(0, 0));
						switch (this.specValType[0][0])
						{
						case 1:
						{
							for (int num3 = nt - 1; num3 >= 0; num3--)
							{
								if (this.specValType[num3][0] == 1)
								{
									this.specValType[num3][0] = 0;
								}
							}
							this.compDef[0] = null;
							return;
						}
						case 2:
						{
							for (int num4 = nc - 1; num4 >= 0; num4--)
							{
								if (this.specValType[0][num4] == 2)
								{
									this.specValType[0][num4] = 0;
								}
							}
							this.tileDef[0] = null;
							return;
						}
						case 3:
							this.specValType[0][0] = 0;
							this.tileCompVal[PdfNamedAction.b("\uf47f늁\ue783뚅", num)] = null;
							break;
						default:
							return;
						}
					}
				}
				return;
			}
			if (pl.getBooleanParameter(PdfNamedAction.b("\uec7f\ued81\uf783\uf585\ue487\uef89ﾋﶍ", num)))
			{
				this.setDefault(PdfNamedAction.b("\uf27f\ue781\uf283\ue385慎黎\ue58b\uec8dﲏ\uf791", num));
				return;
			}
			this.setDefault(PdfNamedAction.b("\ue57f嬨\uf483\ue985ﶇ\ue489\ue88b\ueb8d\uf48f", num));
		}

		// Token: 0x060064CF RID: 25807 RVA: 0x00505204 File Offset: 0x00504204
		public virtual bool isDerived(int t, int c)
		{
			int num = 18;
			if (!((string)this.getTileCompVal(t, c)).Equals(PdfNamedAction.b("\uf48f\uf791\ue693ﾕ\uee97ﾙ\uf89b", num)))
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
					return false;
				}
			}
			return true;
		}

		// Token: 0x060064D0 RID: 25808 RVA: 0x00505270 File Offset: 0x00504270
		public virtual bool isReversible(int t, int c)
		{
			int num = 7;
			if (!((string)this.getTileCompVal(t, c)).Equals(PdfNamedAction.b("\uf784\ue286ﾈ\uee8aﾌﲎ\uf890\uf192璉\uf296", num)))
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
					return false;
				}
			}
			return true;
		}
	}
}
