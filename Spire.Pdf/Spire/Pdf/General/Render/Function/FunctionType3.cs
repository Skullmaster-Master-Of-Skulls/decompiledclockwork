using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Function
{
	// Token: 0x020003C4 RID: 964
	public class FunctionType3 : PDFFunction
	{
		// Token: 0x06001652 RID: 5714 RVA: 0x001114E0 File Offset: 0x001104E0
		protected internal FunctionType3()
			: base(3)
		{
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x001114F4 File Offset: 0x001104F4
		internal override void Parse(spr\u23E2 obj)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				int num2 = 0;
				spr\u2077 spr_u2;
				int num3;
				for (;;)
				{
					spr\u23E2 spr_u23E;
					spr\u2077 spr_u;
					spr\u2077 spr_u3;
					spr\u23E2 spr_u23E4;
					spr\u2077 spr_u4;
					spr\u2077 spr_u5;
					int num6;
					spr\u2077 spr_u6;
					switch (num2)
					{
					case 1:
						goto IL_0596;
					case 2:
						goto IL_0596;
					case 3:
						return;
					case 4:
						if (!(spr_u23E is spr\u1736))
						{
							num2 = 9;
							continue;
						}
						num2 = 5;
						continue;
					case 5:
						spr_u = (spr_u23E as spr\u1736).ᜅ() as spr\u2077;
						goto IL_01ED;
					case 6:
						goto IL_00DC;
					case 7:
						goto IL_0216;
					case 8:
					{
						if (spr_u2.ᜈ() != num3 - 1)
						{
							num2 = 36;
							continue;
						}
						this.ᜁ = new float[spr_u2.ᜈ()];
						int num4 = 0;
						num2 = 22;
						continue;
					}
					case 9:
						num2 = 11;
						continue;
					case 10:
					{
						spr\u23E2 spr_u23E2;
						if (!(spr_u23E2 is spr\u1736))
						{
							num2 = 14;
							continue;
						}
						num2 = 26;
						continue;
					}
					case 11:
						spr_u = spr_u23E as spr\u2077;
						goto IL_01ED;
					case 12:
						goto IL_028F;
					case 13:
						goto IL_0404;
					case 14:
						num2 = 25;
						continue;
					case 15:
						if (spr_u23E == null)
						{
							num2 = 24;
							continue;
						}
						num2 = 4;
						continue;
					case 16:
					{
						int num5;
						if (num5 >= spr_u3.ᜈ())
						{
							num2 = 3;
							continue;
						}
						this.ᜂ[num5] = (spr_u3.ᜂ(num5) as spr\u22BC).ᜂ();
						num5++;
						num2 = 2;
						continue;
					}
					case 17:
					{
						num3 = this.ᜀ.Length;
						spr\u23E2 spr_u23E3 = spr\u1AFE.ᜁ(obj, PdfNamedAction.b("춈\ue48a\ue08c\uee8e\uf890ﶒ", num));
						num2 = 29;
						continue;
					}
					case 18:
						if (!(spr_u23E4 is spr\u1736))
						{
							num2 = 30;
							continue;
						}
						num2 = 20;
						continue;
					case 19:
					{
						if (spr_u3.ᜈ() != 2 * num3)
						{
							num2 = 7;
							continue;
						}
						this.ᜂ = new float[spr_u3.ᜈ()];
						int num5 = 0;
						num2 = 1;
						continue;
					}
					case 20:
						spr_u4 = (spr_u23E4 as spr\u1736).ᜅ() as spr\u2077;
						goto IL_038F;
					case 21:
						goto IL_0591;
					case 22:
						goto IL_028F;
					case 23:
						if (spr_u23E4 == null)
						{
							num2 = 21;
							continue;
						}
						num2 = 18;
						continue;
					case 24:
						goto IL_05F3;
					case 25:
					{
						spr\u23E2 spr_u23E2;
						spr_u5 = spr_u23E2 as spr\u2077;
						goto IL_03D6;
					}
					case 26:
					{
						spr\u23E2 spr_u23E2;
						spr_u5 = (spr_u23E2 as spr\u1736).ᜅ() as spr\u2077;
						goto IL_03D6;
					}
					case 27:
						goto IL_0404;
					case 28:
						if (num6 >= spr_u6.ᜈ())
						{
							num2 = 17;
							continue;
						}
						this.ᜀ[num6] = PDFFunction.ᜀ(spr_u6.ᜂ(num6));
						num6++;
						num2 = 13;
						continue;
					case 29:
					{
						if (true)
						{
						}
						spr\u23E2 spr_u23E3;
						if (spr_u23E3 == null)
						{
							num2 = 35;
							continue;
						}
						spr\u23E2 spr_u23E2 = spr\u1AFE.ᜁ(obj, PdfNamedAction.b("쮈\ue48a\uf88c\ue18e\uf590\ue092", num));
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02B5;
						default:
							if (false)
							{
							}
							num2 = 37;
							continue;
						}
						break;
					}
					case 30:
						num2 = 33;
						continue;
					case 31:
					{
						int num4;
						if (num4 >= spr_u2.ᜈ())
						{
							num2 = 34;
							continue;
						}
						this.ᜁ[num4] = (spr_u2.ᜂ(num4) as spr\u22BC).ᜂ();
						num4++;
						num2 = 12;
						continue;
					}
					case 32:
						goto IL_04BB;
					case 33:
						spr_u4 = spr_u23E4 as spr\u2077;
						goto IL_038F;
					case 34:
						goto IL_02B5;
					case 35:
						goto IL_025E;
					case 36:
						goto IL_03FF;
					case 37:
					{
						spr\u23E2 spr_u23E2;
						if (spr_u23E2 == null)
						{
							num2 = 32;
							continue;
						}
						num2 = 10;
						continue;
					}
					}
					if (base.NumInputs != 1)
					{
						num2 = 6;
						continue;
					}
					spr_u23E4 = spr\u1AFE.ᜁ(obj, PdfNamedAction.b("쾈ﺊ\ue38c\uec8e\ue590朗杖練\uea98", num));
					num2 = 23;
					continue;
					IL_01ED:
					spr_u3 = spr_u;
					num2 = 19;
					continue;
					IL_028F:
					num2 = 31;
					continue;
					IL_02B5:
					spr_u23E = spr\u1AFE.ᜁ(obj, PdfNamedAction.b("첈\ue58a\uee8c\ue08e\uf590\uf692", num));
					num2 = 15;
					continue;
					IL_038F:
					spr_u6 = spr_u4;
					this.ᜀ = new PDFFunction[spr_u6.ᜈ()];
					num6 = 0;
					num2 = 27;
					continue;
					IL_03D6:
					spr_u2 = spr_u5;
					num2 = 8;
					continue;
					IL_0404:
					num2 = 28;
					continue;
					IL_0596:
					num2 = 16;
				}
				IL_00DC:
				throw new Exception(PdfNamedAction.b("\udd88\uf28aﶌ\uea8e놐ꂒ떔\uf196\uec98\uf59aﺜ\ueb9e좠첢쮤螦욨얪솬횮醰튲횴풶\udcb8쮺즼첾\ue1c0ꋂ\ue5c4듆ꃈꗊ\uaaccꏎ듐\uf3d2볔맖꧘껚\ua9dc\uf3de쇠郢諤쟦귨蓪胬軮飰鷲헴蓶釸铺裼鏾攀⌂洄昆缈渊ⴌ攎搐怒愔㜖⬘㬚砜猞䐠丢䀤䤦崨堪", num));
				IL_0216:
				throw new Exception(PdfNamedAction.b("\udd88\ue38a\ue88cﶎ\uf490뎒\ue694ﾖ\uf698\uee9a\uf19cﮞ膠솢삤螦", num) + 2 * num3 + PdfNamedAction.b("ꦈﶊ\uec8c\ue38e\ue490\uf692\ue694랖\uf098\uf59a붜\uda9e쾠삢쪤쎦첨讪쮬삮쎰鎲솴\udfb6\udcb8鮺\udabc횾럀ꛂꯄ\ue7c6ꟈ뻊ꃌ귎듐ꇒ\uf5d4룖뿘ﯚ믜꫞迠胢釤軦蛨藪黬쇮", num));
				IL_025E:
				throw new Exception(PdfNamedAction.b("\ued88\ue48a\ue08c\uee8e\uf890ﶒ떔\ue596ﲘ\uea9a\ue89c\uf69e펠욢솤螦쾨쒪\udfac辮ힰ욲\udbb4풶춸튺튼톾\ue1c0럂별럆곈\uebcaﻌ\ueece", num));
				IL_03FF:
				throw new Exception(string.Concat(new object[]
				{
					PdfNamedAction.b("쮈\ue48a\uf88c\ue18e\uf590\ue092떔\uf696\ueb98\ue99aﲜ\ue69e膠쾢삤즦캨\udfaa얬辮", num),
					spr_u2.ᜈ(),
					PdfNamedAction.b("ꦈ\uf88a\ue58c\ue08e\ue490ﾒ\uf194랖ﮘﺚ붜", num),
					num3 - 1,
					PdfNamedAction.b("ꦈﲊ\ue48cﮎ戀뎒\uf394\ue296\uf798\uf89a\ue99c\uf69e캠춢횤螦좨\ud9aa\udfac캮좰鎲\ud9b4튶ힸ\udcba즼ힾ\ue1c0", num),
					this.ᜀ.Length
				}));
				IL_04BB:
				throw new Exception(PdfNamedAction.b("쮈\ue48a\uf88c\ue18e\uf590\ue092떔\ue596ﲘ\uea9a\ue89c\uf69e펠욢솤螦쾨쒪\udfac辮ힰ욲\udbb4풶춸튺튼톾\ue1c0럂별럆곈\uebcaﻌ\ueece", num));
				IL_0591:
				throw new Exception(PdfNamedAction.b("쾈ﺊ\ue38c\uec8e\ue590朗杖練\uea98뮚\uef9c爵킠횢첤햦첨쾪趬즮\udeb0솲閴톶첸햺\udebc쮾\ua8c0곂ꯄ\ue7c6뷈닊뷌\uaace\uf1d0\ue0d2\uf4d4", num));
				IL_05F3:
				throw new Exception(PdfNamedAction.b("첈\ue58a\uee8c\ue08e\uf590\uf692떔\ue596ﲘ\uea9a\ue89c\uf69e펠욢솤螦쾨쒪\udfac辮ힰ욲\udbb4풶춸튺튼톾\ue1c0럂별럆곈\uebcaﻌ\ueece", num));
			}
			}
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x00111AFC File Offset: 0x00110AFC
		protected internal override void DoFunction(float[] inputs, int inputOffset, float[] outputs, int outputOffset)
		{
			switch (0)
			{
			default:
			{
				float num;
				int num2;
				float num5;
				for (;;)
				{
					for (;;)
					{
						num = inputs[inputOffset];
						num2 = 0;
						int num3 = 9;
						for (;;)
						{
							float num4;
							switch (num3)
							{
							case 0:
								num4 = this.ᜁ[num2 - 1];
								goto IL_0134;
							case 1:
								goto IL_00CF;
							case 2:
								if (true)
								{
								}
								if (num2 != 0)
								{
									num3 = 6;
									continue;
								}
								num3 = 7;
								continue;
							case 3:
								goto IL_008B;
							case 4:
								num3 = 5;
								continue;
							case 5:
								if (num < this.ᜁ[num2])
								{
									num3 = 3;
									continue;
								}
								num2++;
								num3 = 1;
								continue;
							case 6:
								num3 = 0;
								continue;
							case 7:
								num4 = base.GetDomain(0);
								goto IL_0134;
							case 8:
								num3 = 11;
								continue;
							case 9:
								goto IL_00CF;
							case 10:
								if (num2 < this.ᜁ.Length)
								{
									num3 = 4;
									continue;
								}
								goto IL_008B;
							case 11:
								goto IL_0069;
							case 12:
								if (num2 == this.ᜁ.Length)
								{
									num3 = 13;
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
									num3 = 8;
									continue;
								}
								break;
							case 13:
								goto IL_007F;
							}
							break;
							IL_008B:
							num3 = 2;
							continue;
							IL_00CF:
							num3 = 10;
							continue;
							IL_0134:
							num5 = num4;
							num3 = 12;
						}
					}
				}
				IL_0069:
				float num6 = this.ᜁ[num2];
				goto IL_0191;
				IL_007F:
				num6 = base.GetDomain(1);
				IL_0191:
				float num7 = num6;
				float num8 = FunctionType0.Interpolate(num, num5, num7, this.ᜂ[num2 * 2], this.ᜂ[num2 * 2 + 1]);
				float[] array = new float[] { num8 };
				this.ᜀ[num2].Calculate(array, 0, outputs, outputOffset);
				return;
			}
			}
		}

		// Token: 0x04001551 RID: 5457
		private new PDFFunction[] ᜀ;

		// Token: 0x04001552 RID: 5458
		private byte[] \u2460\u009D\u009A\u008F;

		// Token: 0x04001553 RID: 5459
		private float \u2460\u00AD\u008A\u0081;

		// Token: 0x04001554 RID: 5460
		private float[] ᜁ;

		// Token: 0x04001555 RID: 5461
		private long \u25D8\u009A\u0089\u00AF;

		// Token: 0x04001556 RID: 5462
		private string[] \u25D8\u009B\u008D\u008B;

		// Token: 0x04001557 RID: 5463
		private string \u2609\u00A8\u0094\u0094;

		// Token: 0x04001558 RID: 5464
		private int[] \u2460\u008D\u0089\u0092;

		// Token: 0x04001559 RID: 5465
		private float[] ᜂ;
	}
}
