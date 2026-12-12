using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy
{
	// Token: 0x02000E6E RID: 3694
	public class Progression
	{
		// Token: 0x06006D2D RID: 27949 RVA: 0x0058AEB0 File Offset: 0x00589EB0
		public Progression(int type, int cs, int ce, int rs, int re, int lye)
		{
			this.type = type;
			this.cs = cs;
			this.ce = ce;
			this.rs = rs;
			this.re = re;
			this.lye = lye;
		}

		// Token: 0x06006D2E RID: 27950 RVA: 0x0058AEF0 File Offset: 0x00589EF0
		public override string ToString()
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					for (;;)
					{
						text = PdfNamedAction.b("\uf47fﮁ\uf483\ue385떇ꪉ", num);
						int num2 = this.type;
						int num3 = 3;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								num3 = 1;
								continue;
							case 1:
								goto IL_0121;
							case 2:
								goto IL_018D;
							case 3:
								switch (num2)
								{
								case 0:
									text += PdfNamedAction.b("\uec7f\ue381ﶃ\ue385慎ꚉ겋", num);
									num3 = 6;
									continue;
								case 1:
									text += PdfNamedAction.b("\uf27f\ue781\uf783ꪅꢇ", num);
									num3 = 2;
									continue;
								case 2:
									text += PdfNamedAction.b("\uf27f\ue781\uf783ꮅ\uf887\ue589ﾋꊍ낏", num);
									num3 = 4;
									continue;
								case 3:
									if (true)
									{
									}
									text += PdfNamedAction.b("\uf07f\ued81\uf783ꮅ\ueb87\ue589\ue18bﺍ벏늑", num);
									num3 = 7;
									continue;
								case 4:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										text += PdfNamedAction.b("\uf07f\ued81\uf783ꮅ\ueb87\ue589\ue18bﺍ벏늑", num);
										num3 = 5;
										continue;
									}
									break;
								default:
									num3 = 0;
									continue;
								}
								break;
							case 4:
								goto IL_00D6;
							case 5:
								goto IL_0160;
							case 6:
								goto IL_00FC;
							case 7:
								goto IL_00B0;
							}
							break;
						}
					}
				}
				IL_00B0:
				IL_00D6:
				IL_00FC:
				goto IL_018F;
				IL_0121:
				throw new ApplicationException(PdfNamedAction.b("핿\uec81\uef83\ue885\ue787ﶉ\ue28b꺍\ue08f\ue091ﮓ\uf195\uea97ﾙ\uef9b\ued9d즟춡쪣蚥\udca7펩\udcab쮭", num));
				IL_0160:
				IL_018D:
				IL_018F:
				object obj = text;
				text = string.Concat(new object[]
				{
					obj,
					PdfNamedAction.b("\ue37f\ued81\ue983\uf685ꚇ낉겋", num),
					this.cs,
					PdfNamedAction.b("굿", num),
					this.ce,
					PdfNamedAction.b("걿ꊁ", num)
				});
				object obj2 = text;
				text = string.Concat(new object[]
				{
					obj2,
					PdfNamedAction.b("\uf27f\ue781\uf783ꢅ늇ꪉ", num),
					this.rs,
					PdfNamedAction.b("굿", num),
					this.re,
					PdfNamedAction.b("걿ꊁ", num)
				});
				return text + PdfNamedAction.b("\uec7f\ue381ﶃ\ue385慎낉겋ﮍ\ue08f늑\ue093秊뢗", num) + this.lye;
			}
			}
		}

		// Token: 0x04005A19 RID: 23065
		public int type;

		// Token: 0x04005A1A RID: 23066
		public int cs;

		// Token: 0x04005A1B RID: 23067
		private long \u2460\u009B\u008F\u00A1;

		// Token: 0x04005A1C RID: 23068
		public int ce;

		// Token: 0x04005A1D RID: 23069
		private string \u25D9ª\u009F\u0085;

		// Token: 0x04005A1E RID: 23070
		public int rs;

		// Token: 0x04005A1F RID: 23071
		private string \u2609\u0094\u0083\u0082;

		// Token: 0x04005A20 RID: 23072
		public int re;

		// Token: 0x04005A21 RID: 23073
		public int lye;
	}
}
