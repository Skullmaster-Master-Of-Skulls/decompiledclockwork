using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Function
{
	// Token: 0x02000397 RID: 919
	public abstract class PDFFunction
	{
		// Token: 0x060015DD RID: 5597 RVA: 0x0010EC58 File Offset: 0x0010DC58
		protected internal PDFFunction(int type_0)
		{
			this.ᜀ = type_0;
		}

		// Token: 0x060015DE RID: 5598 RVA: 0x0010EC74 File Offset: 0x0010DC74
		internal static PDFFunction ᜀ(spr\u23E2 A_0)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				PDFFunction pdffunction;
				int num3;
				for (;;)
				{
					float[] array = null;
					float[] array2 = null;
					spr\u23E2 spr_u23E = spr\u1AFE.ᜁ(A_0, PdfNamedAction.b("잀\uf682\ueb84\ue486ﶈ\ue28a\ue28c\ue18e얐\uea92\ue594\uf296", num));
					int num2 = 8;
					for (;;)
					{
						spr\u2077 spr_u;
						int num4;
						spr\u2077 spr_u2;
						spr\u2077 spr_u3;
						int num5;
						spr\u2077 spr_u4;
						int num6;
						switch (num2)
						{
						case 0:
							goto IL_04A0;
						case 1:
						{
							spr\u23E2 spr_u23E2 = spr\u1AFE.ᜁ(A_0, PdfNamedAction.b("펀\ue282\ueb84\ue086\uec88", num));
							num2 = 10;
							continue;
						}
						case 2:
							goto IL_04A5;
						case 3:
							goto IL_04A5;
						case 4:
							num2 = 12;
							continue;
						case 5:
							goto IL_0283;
						case 6:
						{
							spr\u23E2 spr_u23E2;
							if (spr_u23E2 == null)
							{
								num2 = 17;
								continue;
							}
							pdffunction = new FunctionType0();
							num2 = 35;
							continue;
						}
						case 7:
							goto IL_03B7;
						case 8:
						{
							if (spr_u23E == null)
							{
								num2 = 27;
								continue;
							}
							num3 = (spr_u23E as spr\u22BC).ᜀ();
							spr\u23E2 spr_u23E3 = spr\u1AFE.ᜁ(A_0, PdfNamedAction.b("얀\uec82\ue884\ue686\ue088\ue58a", num));
							num2 = 31;
							continue;
						}
						case 9:
							goto IL_01DC;
						case 10:
						{
							spr\u23E2 spr_u23E2;
							if (spr_u23E2 != null)
							{
								num2 = 24;
								continue;
							}
							goto IL_0112;
						}
						case 11:
						{
							spr\u23E2 spr_u23E2;
							spr_u = (spr_u23E2 as spr\u1736).ᜅ() as spr\u2077;
							goto IL_040D;
						}
						case 12:
						{
							spr\u23E2 spr_u23E2;
							spr_u = spr_u23E2 as spr\u2077;
							goto IL_040D;
						}
						case 13:
							goto IL_01DC;
						case 14:
							if (num4 >= spr_u2.ᜈ())
							{
								num2 = 21;
								continue;
							}
							array2[num4] = (spr_u2.ᜂ(num4) as spr\u22BC).ᜂ();
							num4++;
							num2 = 13;
							continue;
						case 15:
						{
							spr\u23E2 spr_u23E3;
							spr_u3 = (spr_u23E3 as spr\u1736).ᜅ() as spr\u2077;
							goto IL_02B4;
						}
						case 16:
						{
							spr\u23E2 spr_u23E2;
							if (spr_u23E2 == null)
							{
								num2 = 28;
								continue;
							}
							pdffunction = new FunctionType4();
							num2 = 2;
							continue;
						}
						case 17:
							goto IL_04EB;
						case 18:
						{
							spr\u23E2 spr_u23E3;
							spr_u3 = spr_u23E3 as spr\u2077;
							goto IL_02B4;
						}
						case 19:
						{
							spr\u23E2 spr_u23E3;
							if (!(spr_u23E3 is spr\u1736))
							{
								num2 = 22;
								continue;
							}
							num2 = 15;
							continue;
						}
						case 20:
							goto IL_03B2;
						case 21:
							goto IL_0202;
						case 22:
							num2 = 18;
							continue;
						case 23:
							if (num5 >= spr_u4.ᜈ())
							{
								num2 = 1;
								continue;
							}
							array[num5] = (spr_u4.ᜂ(num5) as spr\u22BC).ᜂ();
							num5++;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0202;
							default:
								if (false)
								{
								}
								num2 = 7;
								continue;
							}
							break;
						case 24:
							num2 = 29;
							continue;
						case 25:
							pdffunction.Range = array2;
							num2 = 5;
							continue;
						case 26:
							num2 = 20;
							continue;
						case 27:
							goto IL_00F6;
						case 28:
							goto IL_0342;
						case 29:
						{
							spr\u23E2 spr_u23E2;
							if (!(spr_u23E2 is spr\u1736))
							{
								num2 = 4;
								continue;
							}
							num2 = 11;
							continue;
						}
						case 30:
							goto IL_04A5;
						case 31:
						{
							spr\u23E2 spr_u23E3;
							if (spr_u23E3 == null)
							{
								num2 = 0;
								continue;
							}
							num2 = 19;
							continue;
						}
						case 32:
							switch (num6)
							{
							case 0:
								num2 = 6;
								continue;
							case 1:
								goto IL_01BD;
							case 2:
								pdffunction = new FunctionType2();
								num2 = 30;
								continue;
							case 3:
								pdffunction = new FunctionType3();
								num2 = 3;
								continue;
							case 4:
								num2 = 16;
								continue;
							default:
								num2 = 26;
								continue;
							}
							break;
						case 33:
							goto IL_03B7;
						case 34:
							if (array2 != null)
							{
								num2 = 25;
								continue;
							}
							goto IL_04F0;
						case 35:
							goto IL_04A5;
						}
						break;
						IL_0112:
						num6 = num3;
						num2 = 32;
						continue;
						IL_0202:
						if (true)
						{
						}
						goto IL_0112;
						IL_01DC:
						num2 = 14;
						continue;
						IL_02B4:
						spr_u4 = spr_u3;
						array = new float[spr_u4.ᜈ()];
						num5 = 0;
						num2 = 33;
						continue;
						IL_03B7:
						num2 = 23;
						continue;
						IL_040D:
						spr_u2 = spr_u;
						array2 = new float[spr_u2.ᜈ()];
						num4 = 0;
						num2 = 9;
						continue;
						IL_04A5:
						pdffunction.Domain = array;
						num2 = 34;
					}
				}
				IL_00F6:
				throw new Exception(PdfNamedAction.b("쾀\uec82ꖄ솆ﲈ\ue58a\uee8cﮎ\uf890ﲒﮔ쎖\ue098\ueb9a\uf89c뾞튠펢삤쒦삨춪쒬쪮햰鎲\udcb4\ud9b6馸\uddba좼톾ꋀ럂계\ua8c6ꟈ\ueaca", num));
				IL_01BD:
				throw new Exception(PdfNamedAction.b("풀\ued82\uf684\uf286麗ﮊ\ue28cﶎ\ue590\uf692\uf194랖ﾘ\uee9a\uf39cﲞ햠쪢쪤즦覨\udfaa풬\udfae풰覲閴", num) + num3);
				IL_0283:
				goto IL_04F0;
				IL_0342:
				throw new Exception(PdfNamedAction.b("쾀\uec82ꖄ햆\ue888\ue58a\uea8c\uea8e놐\ue092\ue594\uf296滛\uf29aﮜ\uf69e쒠잢薤캦잨讪怜횮솰횲閴莶馸ﶺ좼톾ꋀ럂계\ua8c6ꟈ\ueaca", num));
				IL_03B2:
				goto IL_01BD;
				IL_04A0:
				throw new Exception(PdfNamedAction.b("쾀\uec82ꖄ쎆\ue688\ue68a\uec8c\ue68eﾐ뎒\ue694\ue796ﲘ\uf89a\uf49c咽좠욢솤螦삨얪趬즮쒰\uddb2횴쎶킸풺펼麾", num));
				IL_04EB:
				throw new Exception(PdfNamedAction.b("쾀\uec82ꖄ햆\ue888\ue58a\uea8c\uea8e놐\ue092\ue594\uf296滛\uf29aﮜ\uf69e쒠잢薤캦잨讪怜횮솰횲閴螶馸ﶺ좼톾ꋀ럂계\ua8c6ꟈ\ueaca", num));
				IL_04F0:
				pdffunction.Parse(A_0);
				return pdffunction;
			}
			}
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x060015DF RID: 5599 RVA: 0x0010F17C File Offset: 0x0010E17C
		public int Type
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
				return this.ᜀ;
			}
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x060015E0 RID: 5600 RVA: 0x0010F1C0 File Offset: 0x0010E1C0
		public int NumInputs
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
				return this.ᜁ.Length / 2;
			}
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x060015E1 RID: 5601 RVA: 0x0010F208 File Offset: 0x0010E208
		public int NumOutputs
		{
			get
			{
				if (this.ᜂ != null)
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
						return this.ᜂ.Length / 2;
					}
				}
				return 0;
			}
		}

		// Token: 0x060015E2 RID: 5602 RVA: 0x0010F25C File Offset: 0x0010E25C
		protected internal float GetDomain(int i)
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
			return this.ᜁ[(i > this.ᜁ.Length - 1) ? (this.ᜁ.Length - 1) : i];
		}

		// Token: 0x17000760 RID: 1888
		// (set) Token: 0x060015E3 RID: 5603 RVA: 0x0010F2BC File Offset: 0x0010E2BC
		protected internal float[] Domain
		{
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
				this.ᜁ = value;
			}
		}

		// Token: 0x060015E4 RID: 5604 RVA: 0x0010F300 File Offset: 0x0010E300
		protected internal float GetRange(int i)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0074;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				case 1:
					goto IL_0081;
				case 3:
					goto IL_0074;
				}
				if (this.ᜂ == null)
				{
					if (true)
					{
					}
					num = 0;
					continue;
				}
				goto IL_0083;
				IL_0074:
				if (i % 2 != 0)
				{
					break;
				}
				num = 1;
			}
			return float.MaxValue;
			IL_0081:
			return float.MinValue;
			IL_0083:
			return this.ᜂ[i];
		}

		// Token: 0x17000761 RID: 1889
		// (set) Token: 0x060015E5 RID: 5605 RVA: 0x0010F398 File Offset: 0x0010E398
		protected internal float[] Range
		{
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
				this.ᜂ = value;
			}
		}

		// Token: 0x060015E6 RID: 5606 RVA: 0x0010F3DC File Offset: 0x0010E3DC
		public float[] Calculate(float[] inputs)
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
			float[] array = new float[this.NumOutputs];
			this.Calculate(inputs, 0, array, 0);
			return array;
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x0010F430 File Offset: 0x0010E430
		public float[] Calculate(float[] inputs, int inputOffset, float[] outputs, int outputOffset)
		{
			int num = 7;
			int num2 = 0;
			for (;;)
			{
				int num4;
				switch (num2)
				{
				case 1:
				{
					int num3;
					if (num3 >= outputs.Length)
					{
						num2 = 5;
						continue;
					}
					outputs[num3] = Math.Max(outputs[num3], this.GetRange(2 * num3));
					outputs[num3] = Math.Min(outputs[num3], this.GetRange(2 * num3 + 1));
					num3++;
					goto IL_015D;
				}
				case 2:
					if (outputs.Length - outputOffset < this.NumOutputs)
					{
						num2 = 8;
						continue;
					}
					goto IL_018B;
				case 3:
					if (this.ᜂ != null)
					{
						num2 = 9;
						continue;
					}
					goto IL_018B;
				case 4:
					if (num4 >= inputs.Length)
					{
						num2 = 6;
						continue;
					}
					inputs[num4] = Math.Max(inputs[num4], this.GetDomain(2 * num4));
					inputs[num4] = Math.Min(inputs[num4], this.GetDomain(2 * num4 + 1));
					num4++;
					num2 = 7;
					continue;
				case 5:
					goto IL_0186;
				case 6:
				{
					this.DoFunction(inputs, inputOffset, outputs, outputOffset);
					int num3 = 0;
					num2 = 12;
					continue;
				}
				case 7:
					goto IL_01C0;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_015D;
					default:
						goto IL_0202;
					}
					break;
				case 9:
					num2 = 2;
					continue;
				case 10:
					goto IL_01C0;
				case 11:
					goto IL_006E;
				case 12:
					goto IL_00EE;
				case 13:
					goto IL_00EE;
				case 14:
					if (this.ᜂ != null)
					{
						num2 = 15;
						continue;
					}
					return outputs;
				case 15:
					num2 = 1;
					continue;
				}
				if (inputs.Length - inputOffset < this.NumInputs)
				{
					num2 = 11;
					continue;
				}
				num2 = 3;
				continue;
				IL_00EE:
				num2 = 14;
				continue;
				IL_015D:
				num2 = 13;
				continue;
				IL_018B:
				num4 = 0;
				num2 = 10;
				continue;
				IL_01C0:
				if (true)
				{
				}
				num2 = 4;
			}
			IL_006E:
			throw new ArgumentException(PdfNamedAction.b("튄\uf586\ue688\ue58a\uea8c꾎ﾐ\ue692\uf894\uf596ﲘ\ue99a붜\uf09e잠莢첤즦\ud9a8\udeaa\ud9ac\udcae醰잲\udab4鞶\udfb8캺펼\udcbe뗀ꫂ\uaac4꧆\ue8c8", num));
			IL_0186:
			return outputs;
			IL_0202:
			if (false)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("튄\uf586\ue688\ue58a\uea8c꾎ﾐ\ue692\uf894\uf596ﲘ\ue99a붜\uf09e잠莢쪤튦\udda8\udbaa\ud8ac\udbae슰鎲펴\ud8b6쮸鮺\udbbc쪾꿀ꃂ뇄껆ꛈꗊ\ueccc", num));
		}

		// Token: 0x060015E8 RID: 5608
		protected internal abstract void DoFunction(float[] inputs, int inputOffset, float[] outputs, int outputOffset);

		// Token: 0x060015E9 RID: 5609
		internal abstract void Parse(spr\u23E2 obj);

		// Token: 0x0400151A RID: 5402
		public const int TYPE_0 = 0;

		// Token: 0x0400151B RID: 5403
		public const int TYPE_2 = 2;

		// Token: 0x0400151C RID: 5404
		private bool \u25D9\u007F\u0093\u0093;

		// Token: 0x0400151D RID: 5405
		public const int TYPE_3 = 3;

		// Token: 0x0400151E RID: 5406
		public const int TYPE_4 = 4;

		// Token: 0x0400151F RID: 5407
		private int ᜀ;

		// Token: 0x04001520 RID: 5408
		private bool \u2609\u00A8\u0086\u00A1;

		// Token: 0x04001521 RID: 5409
		private int[] \u2609\u0092\u0098\u0091;

		// Token: 0x04001522 RID: 5410
		private long[] \u2593\u00A2\u00AE\u0096;

		// Token: 0x04001523 RID: 5411
		private byte \u2460\u00B0\u0098\u00A7;

		// Token: 0x04001524 RID: 5412
		private float[] ᜁ;

		// Token: 0x04001525 RID: 5413
		private float[] ᜂ;
	}
}
