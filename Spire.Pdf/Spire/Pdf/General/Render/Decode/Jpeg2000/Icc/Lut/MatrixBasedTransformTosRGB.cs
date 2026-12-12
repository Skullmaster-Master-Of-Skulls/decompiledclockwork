using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Color;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Lut
{
	// Token: 0x02000F47 RID: 3911
	public class MatrixBasedTransformTosRGB
	{
		// Token: 0x0600744A RID: 29770 RVA: 0x005DF2C4 File Offset: 0x005DE2C4
		public override string ToString()
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				StringBuilder stringBuilder;
				StringBuilder stringBuilder2;
				for (;;)
				{
					for (;;)
					{
						stringBuilder = new StringBuilder(PdfNamedAction.b("펇잉\ued8b揄\ue28fﮑ\uec93풕聯\ue999鍊瞧\uf49f킡얣좥\udba7첩쎫\udcad\uddaf\ue6b1\udbb3억\ueab7ﶹﺻ蒽\ue0bf", num));
						stringBuilder2 = new StringBuilder(PdfNamedAction.b("ꢇꪉ", num));
						stringBuilder2.Append(MatrixBasedTransformTosRGB.\u1717).Append(PdfNamedAction.b("\ue387黎\ude8b즍튏힑\uec93\ue695\uf797\uf499鍊\uf09d풟龡蒣", num)).Append(Convert.ToString(0.4166666666666667));
						stringBuilder2.Append(MatrixBasedTransformTosRGB.\u1717).Append(PdfNamedAction.b("\ue387黎\ude8b즍튏솑\uf793\uf795\uf497ﾙ\udd9b\uf89d풟잡횣\ue3a5킧\udaa9醫躭", num)).Append(Convert.ToString(1.055));
						stringBuilder2.Append(MatrixBasedTransformTosRGB.\u1717).Append(PdfNamedAction.b("\ue387黎\ude8b즍튏삑\uf193\uf295\ued97蓮鍊\udf9d욟횡솣풥\ueda7튩\udcab鎭邯", num)).Append(Convert.ToString(0.055));
						stringBuilder2.Append(MatrixBasedTransformTosRGB.\u1717).Append(PdfNamedAction.b("\uec87ﶉ솋\uef8d\ue88f쒑\uf593歹\ued97ﾙ\uef9bꎝ肟", num)).Append(Convert.ToString(this.\u171E[0]))
							.Append(PdfNamedAction.b("ꒇꪉ", num))
							.Append(Convert.ToString(this.\u171E[1]))
							.Append(PdfNamedAction.b("ꒇꪉ", num))
							.Append(Convert.ToString(this.\u171E[2]));
						stringBuilder2.Append(MatrixBasedTransformTosRGB.\u1717).Append(PdfNamedAction.b("\uec87ﶉ\udf8b\ue68d憐\uf491\ue093삕聯\uf699\ue99bﮝ펟龡蒣", num)).Append(Convert.ToString(this.ᜟ[0]))
							.Append(PdfNamedAction.b("ꒇꪉ", num))
							.Append(Convert.ToString(this.ᜟ[1]))
							.Append(PdfNamedAction.b("ꒇꪉ", num))
							.Append(Convert.ToString(this.ᜟ[2]));
						stringBuilder2.Append(MatrixBasedTransformTosRGB.\u1717).Append(MatrixBasedTransformTosRGB.\u1717).Append(PdfNamedAction.b("\uee87욉曆揄궏늑", num))
							.Append(MatrixBasedTransformTosRGB.\u1717)
							.Append(ColorSpace.indent(PdfNamedAction.b("ꢇꪉ", num), PdfNamedAction.b("\uee87욉曆揄쮏삑톓튕얗ꞙ벛뺝", num) + this.\u171C[0].ToString()))
							.Append(MatrixBasedTransformTosRGB.\u1717)
							.Append(ColorSpace.indent(PdfNamedAction.b("ꢇꪉ", num), PdfNamedAction.b("\uee87욉曆揄쮏햑욓\ud895얗ꞙ벛뺝", num) + this.\u171C[1].ToString()))
							.Append(MatrixBasedTransformTosRGB.\u1717)
							.Append(ColorSpace.indent(PdfNamedAction.b("ꢇꪉ", num), PdfNamedAction.b("\uee87욉曆揄쮏킑\ud893쎕얗ꞙ벛뺝", num) + this.\u171C[2].ToString()));
						stringBuilder2.Append(MatrixBasedTransformTosRGB.\u1717).Append(MatrixBasedTransformTosRGB.\u1717).Append(PdfNamedAction.b("펇\ue789\ued8b揄\ue28fﮑ\uec93뚕", num));
						int num2 = 0;
						int num3 = 3;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								goto IL_0383;
							case 1:
								goto IL_039F;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									goto IL_0336;
								}
								break;
							case 3:
								goto IL_0383;
							case 4:
							{
								if (num2 >= 3)
								{
									num3 = 1;
									continue;
								}
								stringBuilder2.Append(MatrixBasedTransformTosRGB.\u1717).Append(PdfNamedAction.b("ꢇꪉ", num));
								int num4 = 0;
								num3 = 5;
								continue;
							}
							case 5:
								goto IL_0336;
							case 6:
								num2++;
								if (true)
								{
								}
								num3 = 0;
								continue;
							case 7:
							{
								int num4;
								if (num4 >= 3)
								{
									num3 = 6;
									continue;
								}
								stringBuilder2.Append(this.\u171B[3 * num2 + num4] + PdfNamedAction.b("ꢇꪉ겋", num));
								num4++;
								num3 = 2;
								continue;
							}
							}
							break;
							IL_0336:
							num3 = 7;
							continue;
							IL_0383:
							num3 = 4;
						}
					}
				}
				IL_039F:
				stringBuilder2.Append(PdfNamedAction.b("햇", num));
				stringBuilder2.Append(MatrixBasedTransformTosRGB.\u1717).Append(MatrixBasedTransformTosRGB.\u1717).Append(this.\u171D.ToString());
				stringBuilder.Append(ColorSpace.indent(PdfNamedAction.b("ꢇꪉ", num), stringBuilder2)).Append(PdfNamedAction.b("햇", num));
				return stringBuilder.Append(PdfNamedAction.b("햇", num)).ToString();
			}
			}
		}

		// Token: 0x0600744B RID: 29771 RVA: 0x005DF75C File Offset: 0x005DE75C
		public MatrixBasedTransformTosRGB(RestrictedICCProfile ricc, int[] dwMaxValue, int[] dwShiftValue)
		{
			int num = 1;
			this.\u171C = new LookUpTableFP[3];
			base..ctor();
			if (ricc.Type != 1)
			{
				throw new ArgumentException(PdfNamedAction.b("㉾\ue080\uf782\uf784\uee86\uf188즊\uec8cﲎ\uf490\uf792솔\ue596\uf898\uf59a\uee9c咽캠톢좤\uf3a6욨\ud8aaﾬ\ue8ae\uf3b0覲閴삶쮸풺펼\ud8be\ue1c0럂별럆곈\uebca蓌賎鋐菒\ua7d4룖뿘닚뇜뫞쇠郢郤韦駨蟪蓬諮闰", num));
			}
			this.\u171E = dwMaxValue;
			this.ᜟ = dwShiftValue;
			for (int i = 0; i < 3; i++)
			{
				this.\u171C[i] = LookUpTableFP.createInstance(ricc.trc[i], dwMaxValue[i] + 1);
			}
			this.\u171B = this.ᜀ(ricc, dwMaxValue);
			this.\u171D = LookUpTable32LinearSRGBtoSRGB.createInstance(dwMaxValue[0], dwMaxValue[0], 0.0031308, 12.92, 1.055, 0.4166666666666667, 0.055);
		}

		// Token: 0x0600744C RID: 29772 RVA: 0x005DF828 File Offset: 0x005DE828
		private double[] ᜀ(RestrictedICCProfile A_0, int[] A_1)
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
			double num = ICCXYZType.XYZToDouble(A_0.colorant[MatrixBasedTransformTosRGB.\u1718].x);
			double num2 = ICCXYZType.XYZToDouble(A_0.colorant[MatrixBasedTransformTosRGB.\u1719].x);
			double num3 = ICCXYZType.XYZToDouble(A_0.colorant[MatrixBasedTransformTosRGB.\u171A].x);
			double num4 = ICCXYZType.XYZToDouble(A_0.colorant[MatrixBasedTransformTosRGB.\u1718].y);
			double num5 = ICCXYZType.XYZToDouble(A_0.colorant[MatrixBasedTransformTosRGB.\u1719].y);
			double num6 = ICCXYZType.XYZToDouble(A_0.colorant[MatrixBasedTransformTosRGB.\u171A].y);
			double num7 = ICCXYZType.XYZToDouble(A_0.colorant[MatrixBasedTransformTosRGB.\u1718].z);
			double num8 = ICCXYZType.XYZToDouble(A_0.colorant[MatrixBasedTransformTosRGB.\u1719].z);
			double num9 = ICCXYZType.XYZToDouble(A_0.colorant[MatrixBasedTransformTosRGB.\u171A].z);
			return new double[]
			{
				(double)A_1[0] * (3.1337 * num + -1.6173 * num4 + -0.4907 * num7),
				(double)A_1[0] * (3.1337 * num2 + -1.6173 * num5 + -0.4907 * num8),
				(double)A_1[0] * (3.1337 * num3 + -1.6173 * num6 + -0.4907 * num9),
				(double)A_1[1] * (-0.9785 * num + 1.9162 * num4 + 0.0334 * num7),
				(double)A_1[1] * (-0.9785 * num2 + 1.9162 * num5 + 0.0334 * num8),
				(double)A_1[1] * (-0.9785 * num3 + 1.9162 * num6 + 0.0334 * num9),
				(double)A_1[2] * (0.072 * num + -0.229 * num4 + 1.4056 * num7),
				(double)A_1[2] * (0.072 * num2 + -0.229 * num5 + 1.4056 * num8),
				(double)A_1[2] * (0.072 * num3 + -0.229 * num6 + 1.4056 * num9)
			};
		}

		// Token: 0x0600744D RID: 29773 RVA: 0x005DFAE0 File Offset: 0x005DEAE0
		public virtual void apply(DataBlkInt[] inb, DataBlkInt[] outb)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int[][] array = new int[3][];
					int[][] array2 = new int[3][];
					int h = inb[0].h;
					int w = inb[0].w;
					int num = 32;
					for (;;)
					{
						int num2;
						int num3;
						int[] lut;
						int num4;
						float[][] array5;
						int num5;
						int[] array6;
						double num8;
						double num9;
						double num10;
						switch (num)
						{
						case 0:
							goto IL_05D7;
						case 1:
							goto IL_0443;
						case 2:
							goto IL_027E;
						case 3:
							goto IL_0295;
						case 4:
							if (num2 < 0)
							{
								num = 25;
								continue;
							}
							num = 19;
							continue;
						case 5:
							goto IL_027E;
						case 6:
						{
							int[] array3;
							array3[num3] = lut[0];
							num = 0;
							continue;
						}
						case 7:
						{
							if (num2 >= lut.Length)
							{
								if (true)
								{
								}
								num = 27;
								continue;
							}
							int[] array4;
							array4[num3] = lut[num2];
							num = 35;
							continue;
						}
						case 8:
							if (num4 >= 3)
							{
								num = 21;
								continue;
							}
							array5[num4] = new float[w * h];
							num4++;
							num = 31;
							continue;
						case 9:
							goto IL_05D7;
						case 10:
						{
							int[] array4;
							array4[num3] = lut[0];
							num = 43;
							continue;
						}
						case 11:
							if (this.ᜠ[0].Length < w * h)
							{
								num = 33;
								continue;
							}
							goto IL_030B;
						case 12:
							goto IL_0201;
						case 13:
							if (array2[num5].Length < array[num5].Length)
							{
								num = 22;
								continue;
							}
							goto IL_0335;
						case 14:
							goto IL_030B;
						case 15:
							goto IL_05D7;
						case 16:
							goto IL_0295;
						case 17:
						{
							if (num2 >= lut.Length)
							{
								num = 39;
								continue;
							}
							int[] array3;
							array3[num3] = lut[num2];
							num = 9;
							continue;
						}
						case 18:
							num = 11;
							continue;
						case 19:
							if (num2 >= lut.Length)
							{
								num = 24;
								continue;
							}
							array6[num3] = lut[num2];
							num = 2;
							continue;
						case 20:
							if (num2 < 0)
							{
								num = 6;
								continue;
							}
							num = 17;
							continue;
						case 21:
							this.ᜠ = array5;
							num = 14;
							continue;
						case 22:
							goto IL_0465;
						case 23:
							if (array2[num5] != null)
							{
								num = 38;
								continue;
							}
							goto IL_0465;
						case 24:
							goto IL_04D1;
						case 25:
							array6[num3] = lut[0];
							num = 41;
							continue;
						case 26:
						{
							float[] array7 = this.ᜠ[MatrixBasedTransformTosRGB.\u1718];
							float[] array8 = this.ᜠ[MatrixBasedTransformTosRGB.\u1719];
							float[] array9 = this.ᜠ[MatrixBasedTransformTosRGB.\u171A];
							int[] array4 = array2[MatrixBasedTransformTosRGB.\u1718];
							int[] array3 = array2[MatrixBasedTransformTosRGB.\u1719];
							array6 = array2[MatrixBasedTransformTosRGB.\u171A];
							lut = this.\u171D.lut;
							num3 = 0;
							int num6 = 0;
							num = 16;
							continue;
						}
						case 27:
						{
							int[] array4;
							array4[num3] = lut[lut.Length - 1];
							num = 34;
							continue;
						}
						case 28:
							goto IL_01BD;
						case 29:
						{
							int num7;
							if (num3 >= num7)
							{
								num = 45;
								continue;
							}
							float[] array7;
							num8 = (double)array7[num3];
							float[] array8;
							num9 = (double)array8[num3];
							float[] array9;
							num10 = (double)array9[num3];
							num2 = (int)(this.\u171B[0] * num8 + this.\u171B[1] * num9 + this.\u171B[2] * num10 + 0.5);
							num = 37;
							continue;
						}
						case 30:
							goto IL_0443;
						case 31:
							goto IL_01BD;
						case 32:
							if (this.ᜠ != null)
							{
								num = 18;
								continue;
							}
							goto IL_05BB;
						case 33:
							goto IL_05BB;
						case 34:
							goto IL_062C;
						case 35:
							goto IL_062C;
						case 36:
						{
							int num6;
							if (num6 >= inb[0].h)
							{
								num = 42;
								continue;
							}
							int num7 = num3 + inb[0].w;
							num = 40;
							continue;
						}
						case 37:
							if (num2 < 0)
							{
								num = 10;
								continue;
							}
							num = 7;
							continue;
						case 38:
							num = 13;
							continue;
						case 39:
						{
							int[] array3;
							array3[num3] = lut[lut.Length - 1];
							num = 15;
							continue;
						}
						case 40:
							goto IL_0201;
						case 41:
							goto IL_027E;
						case 42:
							return;
						case 43:
							goto IL_062C;
						case 44:
							if (num5 >= 3)
							{
								num = 26;
								continue;
							}
							array[num5] = (int[])inb[num5].Data;
							array2[num5] = (int[])outb[num5].Data;
							num = 23;
							continue;
						case 45:
						{
							int num6;
							num6++;
							num = 3;
							continue;
						}
						case 46:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_04D1;
							default:
								if (false)
								{
								}
								goto IL_0335;
							}
							break;
						}
						break;
						IL_01BD:
						num = 8;
						continue;
						IL_0201:
						num = 29;
						continue;
						IL_027E:
						num3++;
						num = 12;
						continue;
						IL_0295:
						num = 36;
						continue;
						IL_030B:
						num5 = 0;
						num = 30;
						continue;
						IL_0335:
						MatrixBasedTransformTosRGB.ᜀ(inb[num5], this.ᜠ[num5], this.\u171E[num5], this.\u171C[num5]);
						num5++;
						num = 1;
						continue;
						IL_0443:
						num = 44;
						continue;
						IL_0465:
						array2[num5] = new int[array[num5].Length];
						outb[num5].Data = array2[num5];
						num = 46;
						continue;
						IL_04D1:
						array6[num3] = lut[lut.Length - 1];
						num = 5;
						continue;
						IL_05BB:
						array5 = new float[3][];
						num4 = 0;
						num = 28;
						continue;
						IL_05D7:
						num2 = (int)(this.\u171B[6] * num8 + this.\u171B[7] * num9 + this.\u171B[8] * num10 + 0.5);
						num = 4;
						continue;
						IL_062C:
						num2 = (int)(this.\u171B[3] * num8 + this.\u171B[4] * num9 + this.\u171B[5] * num10 + 0.5);
						num = 20;
					}
				}
				return;
			}
		}

		// Token: 0x0600744E RID: 29774 RVA: 0x005E0188 File Offset: 0x005DF188
		public virtual void apply(DataBlkFloat[] inb, DataBlkFloat[] outb)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					float[][] array = new float[3][];
					float[][] array2 = new float[3][];
					int h = inb[0].h;
					int w = inb[0].w;
					int num = 16;
					for (;;)
					{
						int num2;
						int num5;
						int num6;
						float[][] array3;
						int num7;
						int[] lut;
						switch (num)
						{
						case 0:
							if (num2 < 0)
							{
								num = 23;
								continue;
							}
							num = 21;
							continue;
						case 1:
							goto IL_0209;
						case 2:
							goto IL_01C3;
						case 3:
							num = 39;
							continue;
						case 4:
							goto IL_059B;
						case 5:
						{
							int num3;
							if (num3 >= inb[0].h)
							{
								num = 32;
								continue;
							}
							int num4 = num5 + inb[0].w;
							num = 27;
							continue;
						}
						case 6:
							if (num6 >= 3)
							{
								num = 45;
								continue;
							}
							array3[num6] = new float[w * h];
							num6++;
							num = 2;
							continue;
						case 7:
							if (array2[num7].Length < array[num7].Length)
							{
								num = 18;
								continue;
							}
							goto IL_033F;
						case 8:
							goto IL_0636;
						case 9:
							goto IL_05B7;
						case 10:
							goto IL_0288;
						case 11:
							goto IL_029F;
						case 12:
							array2[0][num5] = (float)lut[0];
							num = 31;
							continue;
						case 13:
							array2[0][num5] = (float)lut[lut.Length - 1];
							num = 25;
							continue;
						case 14:
							array2[1][num5] = (float)lut[0];
							num = 9;
							continue;
						case 15:
						{
							lut = this.\u171D.lut;
							num5 = 0;
							int num3 = 0;
							num = 42;
							continue;
						}
						case 16:
							if (this.ᜠ != null)
							{
								num = 3;
								continue;
							}
							goto IL_059B;
						case 17:
							goto IL_0468;
						case 18:
							goto IL_048A;
						case 19:
							goto IL_0288;
						case 20:
							if (num7 >= 3)
							{
								num = 15;
								continue;
							}
							array[num7] = (float[])inb[num7].Data;
							array2[num7] = (float[])outb[num7].Data;
							num = 37;
							continue;
						case 21:
							if (num2 >= lut.Length)
							{
								num = 41;
								continue;
							}
							array2[2][num5] = (float)lut[num2];
							num = 46;
							continue;
						case 22:
							if (true)
							{
							}
							if (num2 >= lut.Length)
							{
								num = 29;
								continue;
							}
							array2[1][num5] = (float)lut[num2];
							num = 33;
							continue;
						case 23:
							array2[2][num5] = (float)lut[0];
							num = 10;
							continue;
						case 24:
							if (num2 >= lut.Length)
							{
								num = 13;
								continue;
							}
							array2[0][num5] = (float)lut[num2];
							num = 8;
							continue;
						case 25:
							goto IL_0636;
						case 26:
							goto IL_05B7;
						case 27:
							goto IL_0209;
						case 28:
						{
							int num3;
							num3++;
							num = 11;
							continue;
						}
						case 29:
							array2[1][num5] = (float)lut[lut.Length - 1];
							num = 26;
							continue;
						case 30:
						{
							int num4;
							if (num5 >= num4)
							{
								num = 28;
								continue;
							}
							num2 = (int)(this.\u171B[0] * (double)this.ᜠ[MatrixBasedTransformTosRGB.\u1718][num5] + this.\u171B[1] * (double)this.ᜠ[MatrixBasedTransformTosRGB.\u1719][num5] + this.\u171B[2] * (double)this.ᜠ[MatrixBasedTransformTosRGB.\u171A][num5] + 0.5);
							num = 44;
							continue;
						}
						case 31:
							goto IL_0636;
						case 32:
							return;
						case 33:
							goto IL_05B7;
						case 34:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_04F6;
							default:
								if (false)
								{
								}
								goto IL_033F;
							}
							break;
						case 35:
							goto IL_0315;
						case 36:
							if (num2 < 0)
							{
								num = 14;
								continue;
							}
							num = 22;
							continue;
						case 37:
							if (array2[num7] != null)
							{
								num = 43;
								continue;
							}
							goto IL_048A;
						case 38:
							goto IL_01C3;
						case 39:
							if (this.ᜠ[0].Length < w * h)
							{
								num = 4;
								continue;
							}
							goto IL_0315;
						case 40:
							goto IL_0468;
						case 41:
							goto IL_04F6;
						case 42:
							goto IL_029F;
						case 43:
							num = 7;
							continue;
						case 44:
							if (num2 < 0)
							{
								num = 12;
								continue;
							}
							num = 24;
							continue;
						case 45:
							this.ᜠ = array3;
							num = 35;
							continue;
						case 46:
							goto IL_0288;
						}
						break;
						IL_01C3:
						num = 6;
						continue;
						IL_0209:
						num = 30;
						continue;
						IL_0288:
						num5++;
						num = 1;
						continue;
						IL_029F:
						num = 5;
						continue;
						IL_0315:
						num7 = 0;
						num = 17;
						continue;
						IL_033F:
						MatrixBasedTransformTosRGB.ᜀ(inb[num7], this.ᜠ[num7], (float)this.\u171E[num7], this.\u171C[num7]);
						num7++;
						num = 40;
						continue;
						IL_0468:
						num = 20;
						continue;
						IL_048A:
						array2[num7] = new float[array[num7].Length];
						outb[num7].Data = array2[num7];
						num = 34;
						continue;
						IL_04F6:
						array2[2][num5] = (float)lut[lut.Length - 1];
						num = 19;
						continue;
						IL_059B:
						array3 = new float[3][];
						num6 = 0;
						num = 38;
						continue;
						IL_05B7:
						num2 = (int)(this.\u171B[6] * (double)this.ᜠ[MatrixBasedTransformTosRGB.\u1718][num5] + this.\u171B[7] * (double)this.ᜠ[MatrixBasedTransformTosRGB.\u1719][num5] + this.\u171B[8] * (double)this.ᜠ[MatrixBasedTransformTosRGB.\u171A][num5] + 0.5);
						num = 0;
						continue;
						IL_0636:
						num2 = (int)(this.\u171B[3] * (double)this.ᜠ[MatrixBasedTransformTosRGB.\u1718][num5] + this.\u171B[4] * (double)this.ᜠ[MatrixBasedTransformTosRGB.\u1719][num5] + this.\u171B[5] * (double)this.ᜠ[MatrixBasedTransformTosRGB.\u171A][num5] + 0.5);
						num = 36;
					}
				}
				return;
			}
		}

		// Token: 0x0600744F RID: 29775 RVA: 0x005E0864 File Offset: 0x005DF864
		private static void ᜀ(DataBlkInt A_0, float[] A_1, int A_2, LookUpTableFP A_3)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = 0;
					int[] array = (int[])A_0.Data;
					float[] lut = A_3.lut;
					int num2 = A_0.uly;
					int num3 = 11;
					for (;;)
					{
						int num4;
						int num6;
						switch (num3)
						{
						case 0:
							goto IL_007E;
						case 1:
							goto IL_013D;
						case 2:
							num4 = 0;
							num3 = 4;
							continue;
						case 3:
						{
							int num5;
							if (array[num5] < 0)
							{
								num3 = 2;
								continue;
							}
							num4 = array[num5];
							num3 = 1;
							continue;
						}
						case 4:
							goto IL_013D;
						case 5:
						{
							if (num6 >= A_0.ulx + A_0.w)
							{
								num3 = 8;
								continue;
							}
							int num5 = A_0.offset + (num2 - A_0.uly) * A_0.scanw + (num6 - A_0.ulx);
							num3 = 13;
							continue;
						}
						case 6:
							goto IL_015E;
						case 7:
							goto IL_007E;
						case 8:
							num2++;
							num3 = 6;
							continue;
						case 9:
							if (num2 >= A_0.uly + A_0.h)
							{
								num3 = 14;
								continue;
							}
							num6 = A_0.ulx;
							num3 = 0;
							continue;
						case 10:
							goto IL_013D;
						case 11:
							goto IL_015E;
						case 12:
							num4 = A_2;
							num3 = 10;
							continue;
						case 13:
						{
							int num5;
							if (array[num5] > A_2)
							{
								num3 = 12;
								continue;
							}
							num3 = 3;
							continue;
						}
						case 14:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								goto IL_01F1;
							}
							break;
						}
						break;
						IL_007E:
						num3 = 5;
						continue;
						IL_013D:
						A_1[num++] = lut[num4];
						num6++;
						num3 = 7;
						continue;
						IL_015E:
						num3 = 9;
					}
				}
				IL_01F1:
				if (false)
				{
				}
				return;
			}
		}

		// Token: 0x06007450 RID: 29776 RVA: 0x005E0A68 File Offset: 0x005DFA68
		private static void ᜀ(DataBlkFloat A_0, float[] A_1, float A_2, LookUpTableFP A_3)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = 0;
					float[] array = (float[])A_0.Data;
					float[] lut = A_3.lut;
					int num2 = A_0.uly;
					int num3 = 12;
					for (;;)
					{
						float num4;
						int num5;
						switch (num3)
						{
						case 0:
							num4 = A_2;
							num3 = 5;
							continue;
						case 1:
							if (num2 >= A_0.uly + A_0.h)
							{
								num3 = 7;
								continue;
							}
							num5 = A_0.ulx;
							num3 = 8;
							continue;
						case 2:
							num2++;
							num3 = 14;
							continue;
						case 3:
						{
							int num6;
							if (array[num6] > A_2)
							{
								num3 = 0;
								continue;
							}
							num3 = 13;
							continue;
						}
						case 4:
							goto IL_007E;
						case 5:
							goto IL_0145;
						case 6:
							num4 = 0f;
							num3 = 9;
							continue;
						case 7:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								goto IL_01FD;
							}
							break;
						case 8:
							goto IL_007E;
						case 9:
							goto IL_0145;
						case 10:
							goto IL_0145;
						case 11:
						{
							if (num5 >= A_0.ulx + A_0.w)
							{
								num3 = 2;
								continue;
							}
							int num6 = A_0.offset + (num2 - A_0.uly) * A_0.scanw + (num5 - A_0.ulx);
							if (true)
							{
							}
							num3 = 3;
							continue;
						}
						case 12:
							goto IL_0167;
						case 13:
						{
							int num6;
							if (array[num6] < 0f)
							{
								num3 = 6;
								continue;
							}
							num4 = array[num6];
							num3 = 10;
							continue;
						}
						case 14:
							goto IL_0167;
						}
						break;
						IL_007E:
						num3 = 11;
						continue;
						IL_0145:
						A_1[num++] = lut[(int)num4];
						num5++;
						num3 = 4;
						continue;
						IL_0167:
						num3 = 1;
					}
				}
				IL_01FD:
				if (false)
				{
				}
				return;
			}
		}

		// Token: 0x06007451 RID: 29777 RVA: 0x005E0C78 File Offset: 0x005DFC78
		static MatrixBasedTransformTosRGB()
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
			MatrixBasedTransformTosRGB.\u1717 = Environment.NewLine;
			MatrixBasedTransformTosRGB.\u1718 = 0;
			MatrixBasedTransformTosRGB.\u1719 = 1;
			MatrixBasedTransformTosRGB.\u171A = 2;
		}

		// Token: 0x04005FC6 RID: 24518
		private const double ᜀ = 3.1337;

		// Token: 0x04005FC7 RID: 24519
		private const double ᜁ = -1.6173;

		// Token: 0x04005FC8 RID: 24520
		private const double ᜂ = -0.4907;

		// Token: 0x04005FC9 RID: 24521
		private const double ᜃ = -0.9785;

		// Token: 0x04005FCA RID: 24522
		private const double ᜄ = 1.9162;

		// Token: 0x04005FCB RID: 24523
		private bool[] \u2593\u00A1\u0081\u008A;

		// Token: 0x04005FCC RID: 24524
		private const double ᜅ = 0.0334;

		// Token: 0x04005FCD RID: 24525
		private const double ᜆ = 0.072;

		// Token: 0x04005FCE RID: 24526
		private const double ᜇ = -0.229;

		// Token: 0x04005FCF RID: 24527
		private float \u25D9\u0082\u008D\u009F;

		// Token: 0x04005FD0 RID: 24528
		private const double ᜈ = 1.4056;

		// Token: 0x04005FD1 RID: 24529
		private const int ᜉ = 0;

		// Token: 0x04005FD2 RID: 24530
		private const int ᜊ = 1;

		// Token: 0x04005FD3 RID: 24531
		private const int ᜋ = 2;

		// Token: 0x04005FD4 RID: 24532
		private long \u2609\u00B0\u008F\u00A3;

		// Token: 0x04005FD5 RID: 24533
		private int \u2609\u0083\u0086\u00A6;

		// Token: 0x04005FD6 RID: 24534
		private const int ᜌ = 3;

		// Token: 0x04005FD7 RID: 24535
		private const int ᜍ = 4;

		// Token: 0x04005FD8 RID: 24536
		private const int ᜎ = 5;

		// Token: 0x04005FD9 RID: 24537
		private const int ᜏ = 6;

		// Token: 0x04005FDA RID: 24538
		private const int ᜐ = 7;

		// Token: 0x04005FDB RID: 24539
		private const int ᜑ = 8;

		// Token: 0x04005FDC RID: 24540
		private const double \u1712 = 0.4166666666666667;

		// Token: 0x04005FDD RID: 24541
		private const double \u1713 = 1.055;

		// Token: 0x04005FDE RID: 24542
		private const double \u1714 = 0.055;

		// Token: 0x04005FDF RID: 24543
		private const double \u1715 = 0.0031308;

		// Token: 0x04005FE0 RID: 24544
		private const double \u1716 = 12.92;

		// Token: 0x04005FE1 RID: 24545
		private static readonly string \u1717;

		// Token: 0x04005FE2 RID: 24546
		private static readonly int \u1718;

		// Token: 0x04005FE3 RID: 24547
		private static readonly int \u1719;

		// Token: 0x04005FE4 RID: 24548
		private static readonly int \u171A;

		// Token: 0x04005FE5 RID: 24549
		private double[] \u171B;

		// Token: 0x04005FE6 RID: 24550
		private LookUpTableFP[] \u171C;

		// Token: 0x04005FE7 RID: 24551
		private LookUpTable32LinearSRGBtoSRGB \u171D;

		// Token: 0x04005FE8 RID: 24552
		private int[] \u171E;

		// Token: 0x04005FE9 RID: 24553
		private int[] ᜟ;

		// Token: 0x04005FEA RID: 24554
		private float[][] ᜠ;
	}
}
