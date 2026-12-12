using System;
using System.IO;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Function
{
	// Token: 0x020003C6 RID: 966
	public class FunctionType0 : PDFFunction
	{
		// Token: 0x0600165E RID: 5726 RVA: 0x001122DC File Offset: 0x001112DC
		protected internal FunctionType0()
			: base(0)
		{
			this.ᜂ = 1;
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x001122F8 File Offset: 0x001112F8
		internal override void Parse(spr\u23E2 obj)
		{
			int num = 1;
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u23E2 spr_u23E = spr\u1AFE.ᜁ(obj, PdfNamedAction.b("Ȿ\ue880廬\ue084", num));
					int num2 = 9;
					for (;;)
					{
						spr\u23E2 spr_u23E2;
						int num3;
						spr\u2077 spr_u;
						float[] array;
						spr\u23E2 spr_u23E5;
						spr\u2077 spr_u2;
						int[] array2;
						spr\u2077 spr_u3;
						float[] array3;
						int num4;
						spr\u2077 spr_u4;
						spr\u2077 spr_u5;
						int num5;
						spr\u2077 spr_u6;
						switch (num2)
						{
						case 0:
							if (!(spr_u23E2 is spr\u1736))
							{
								num2 = 2;
								continue;
							}
							num2 = 22;
							continue;
						case 1:
							goto IL_029C;
						case 2:
							num2 = 28;
							continue;
						case 3:
							goto IL_04F8;
						case 4:
							num2 = 12;
							continue;
						case 5:
						{
							spr\u23E2 spr_u23E3;
							if (spr_u23E3 == null)
							{
								num2 = 30;
								continue;
							}
							this.BitsPerSample = (spr_u23E3 as spr\u22BC).ᜀ();
							spr\u23E2 spr_u23E4 = spr\u1AFE.ᜁ(obj, PdfNamedAction.b("ま\uf380\ue782\ue084\uf586", num));
							num2 = 14;
							continue;
						}
						case 6:
						{
							spr\u23E2 spr_u23E4;
							this.Order = (spr_u23E4 as spr\u22BC).ᜀ();
							num2 = 35;
							continue;
						}
						case 7:
							goto IL_00EA;
						case 8:
							goto IL_04F8;
						case 9:
							if (spr_u23E == null)
							{
								num2 = 7;
								continue;
							}
							num2 = 29;
							continue;
						case 10:
							if (num3 >= spr_u.ᜈ())
							{
								num2 = 17;
								continue;
							}
							array[num3] = (spr_u.ᜂ(num3) as spr\u22BC).ᜂ();
							num3++;
							num2 = 3;
							continue;
						case 11:
							if (spr_u23E2 != null)
							{
								num2 = 33;
								continue;
							}
							goto IL_0523;
						case 12:
							spr_u2 = spr_u23E5 as spr\u2077;
							goto IL_04D7;
						case 13:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0114;
							default:
								if (false)
								{
								}
								goto IL_0484;
							}
							break;
						case 14:
						{
							spr\u23E2 spr_u23E4;
							if (spr_u23E4 != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_0388;
						}
						case 15:
						{
							this.Size = array2;
							spr\u23E2 spr_u23E3 = spr\u1AFE.ᜁ(obj, PdfNamedAction.b("㵾\ue880\uf782\uf684힆\uec88力\ude8c\uee8eﲐ\ue392璉\uf296", num));
							num2 = 5;
							continue;
						}
						case 16:
							if (spr_u23E5 != null)
							{
								num2 = 18;
								continue;
							}
							goto IL_0196;
						case 17:
							this.Encode = array;
							num2 = 21;
							continue;
						case 18:
							num2 = 20;
							continue;
						case 19:
							goto IL_0114;
						case 20:
							if (!(spr_u23E5 is spr\u1736))
							{
								num2 = 4;
								continue;
							}
							num2 = 19;
							continue;
						case 21:
							goto IL_0196;
						case 22:
							spr_u3 = (spr_u23E2 as spr\u1736).ᜅ() as spr\u2077;
							goto IL_0248;
						case 23:
							goto IL_021F;
						case 24:
							this.Decode = array3;
							num2 = 1;
							continue;
						case 25:
							if (num4 >= spr_u4.ᜈ())
							{
								num2 = 15;
								continue;
							}
							array2[num4] = (spr_u4.ᜂ(num4) as spr\u22BC).ᜀ();
							num4++;
							num2 = 23;
							continue;
						case 26:
							if (true)
							{
							}
							goto IL_0484;
						case 27:
							num2 = 34;
							continue;
						case 28:
							spr_u3 = spr_u23E2 as spr\u2077;
							goto IL_0248;
						case 29:
							if (!(spr_u23E is spr\u1736))
							{
								num2 = 27;
								continue;
							}
							num2 = 31;
							continue;
						case 30:
							goto IL_0334;
						case 31:
							spr_u5 = (spr_u23E as spr\u1736).ᜅ() as spr\u2077;
							goto IL_02D8;
						case 32:
							if (num5 >= spr_u6.ᜈ())
							{
								num2 = 24;
								continue;
							}
							array3[num5] = (spr_u6.ᜂ(num5) as spr\u22BC).ᜂ();
							num5++;
							num2 = 26;
							continue;
						case 33:
							num2 = 0;
							continue;
						case 34:
							spr_u5 = spr_u23E as spr\u2077;
							goto IL_02D8;
						case 35:
							goto IL_0388;
						case 36:
							goto IL_021F;
						}
						break;
						IL_0196:
						spr_u23E2 = spr\u1AFE.ᜁ(obj, PdfNamedAction.b("㭾\ue480\ue082\uea84\ue386\uec88", num));
						num2 = 11;
						continue;
						IL_021F:
						num2 = 25;
						continue;
						IL_0248:
						spr_u6 = spr_u3;
						array3 = new float[spr_u6.ᜈ()];
						num5 = 0;
						num2 = 13;
						continue;
						IL_02D8:
						spr_u4 = spr_u5;
						array2 = new int[spr_u4.ᜈ()];
						num4 = 0;
						num2 = 36;
						continue;
						IL_0388:
						spr_u23E5 = spr\u1AFE.ᜁ(obj, PdfNamedAction.b("㩾\uef80\ue082\uea84\ue386\uec88", num));
						num2 = 16;
						continue;
						IL_0484:
						num2 = 32;
						continue;
						IL_04D7:
						spr_u = spr_u2;
						array = new float[spr_u.ᜈ()];
						num3 = 0;
						num2 = 8;
						continue;
						IL_0114:
						spr_u2 = (spr_u23E5 as spr\u1736).ᜅ() as spr\u2077;
						goto IL_04D7;
						IL_04F8:
						num2 = 10;
					}
				}
				IL_00EA:
				throw new Exception(PdfNamedAction.b("Ȿ\ue880廬\ue084Ꞇﮈ\uee8aﲌ搜\uf890\ue192\uf094\uf396릘ﶚ\uf29c\ued9e膠얢키즦쪨\udfaa쒬삮\udfb0鎲솴캶즸\udeba鶼达\ue0c0", num));
				IL_029C:
				goto IL_0523;
				IL_0334:
				throw new Exception(PdfNamedAction.b("㵾\ue880\uf782\uf684힆\uec88力\ude8c\uee8eﲐ\ue392璉\uf296릘\ue99a\uf89c\uee9e풠쪢\ud7a4슦춨讪쮬삮쎰鎲펴슶ힸ\ud8ba즼횾껀귂\ue5c4돆냈믊\ua8cc\uefce\ue1d0\uf2d2", num));
				IL_0523:
				((obj as spr\u1736).ᜅ() as sprᩏ).ᜅ();
				this.Samples = this.ᜀ(((obj as spr\u1736).ᜅ() as sprᩏ).ᜆ());
				return;
			}
		}

		// Token: 0x06001660 RID: 5728 RVA: 0x00112860 File Offset: 0x00111860
		protected internal override void DoFunction(float[] inputs, int inputOffset, float[] outputs, int outputOffset)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					float[] array = new float[base.NumInputs];
					int num = 0;
					int num2 = 10;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							if (num3 >= base.NumOutputs)
							{
								num2 = 4;
								continue;
							}
							num2 = 11;
							continue;
						case 1:
							goto IL_007A;
						case 2:
							goto IL_0243;
						case 3:
							goto IL_0233;
						case 4:
						{
							int num4 = 0;
							num2 = 15;
							continue;
						}
						case 5:
							return;
						case 6:
							if (true)
							{
							}
							if (num >= base.NumInputs)
							{
								num2 = 7;
								continue;
							}
							array[num] = FunctionType0.Interpolate(inputs[num + inputOffset], base.GetDomain(2 * num), base.GetDomain(2 * num + 1), this.GetEncode(2 * num), this.GetEncode(2 * num + 1));
							array[num] = Math.Max(array[num], 0f);
							array[num] = Math.Min(array[num], (float)(this.ᜀ[num] - 1));
							num++;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0243;
							default:
								if (false)
								{
								}
								num2 = 13;
								continue;
							}
							break;
						case 7:
							num3 = 0;
							num2 = 1;
							continue;
						case 8:
							outputs[num3 + outputOffset] = this.ᜁ(array, num3);
							num2 = 3;
							continue;
						case 9:
							goto IL_0233;
						case 10:
							goto IL_00BC;
						case 11:
							if (this.Order == 1)
							{
								num2 = 8;
								continue;
							}
							outputs[num3 + outputOffset] = this.ᜀ(array, num3);
							num2 = 9;
							continue;
						case 12:
						{
							int num4;
							if (num4 >= outputs.Length)
							{
								num2 = 5;
								continue;
							}
							outputs[num4 + outputOffset] = FunctionType0.Interpolate(outputs[num4 + outputOffset], 0f, (float)Math.Pow(2.0, (double)this.BitsPerSample) - 1f, this.GetDecode(2 * num4), this.GetDecode(2 * num4 + 1));
							num4++;
							num2 = 14;
							continue;
						}
						case 13:
							goto IL_00BC;
						case 14:
							goto IL_01E1;
						case 15:
							goto IL_01E1;
						}
						break;
						IL_007A:
						num2 = 0;
						continue;
						IL_00BC:
						num2 = 6;
						continue;
						IL_01E1:
						num2 = 12;
						continue;
						IL_0233:
						num3++;
						num2 = 2;
						continue;
						IL_0243:
						goto IL_007A;
					}
				}
				return;
			}
		}

		// Token: 0x06001661 RID: 5729 RVA: 0x00112ADC File Offset: 0x00111ADC
		protected internal int GetSize(int dimension)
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
			return this.ᜀ[dimension];
		}

		// Token: 0x17000765 RID: 1893
		// (set) Token: 0x06001662 RID: 5730 RVA: 0x00112B20 File Offset: 0x00111B20
		protected internal int[] Size
		{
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
				this.ᜀ = value;
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06001663 RID: 5731 RVA: 0x00112B64 File Offset: 0x00111B64
		// (set) Token: 0x06001664 RID: 5732 RVA: 0x00112BA8 File Offset: 0x00111BA8
		protected internal int BitsPerSample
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

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06001665 RID: 5733 RVA: 0x00112BEC File Offset: 0x00111BEC
		// (set) Token: 0x06001666 RID: 5734 RVA: 0x00112C30 File Offset: 0x00111C30
		protected internal int Order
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

		// Token: 0x06001667 RID: 5735 RVA: 0x00112C74 File Offset: 0x00111C74
		protected internal float GetEncode(int i)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_005F;
				case 2:
					if (i % 2 == 0)
					{
						num = 0;
						continue;
					}
					goto IL_0086;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004A;
					default:
						goto IL_0077;
					}
					break;
				}
				if (true)
				{
				}
				if (this.ᜃ != null)
				{
					num = 3;
					continue;
				}
				IL_004A:
				num = 2;
			}
			IL_005F:
			return 0f;
			IL_0077:
			if (false)
			{
			}
			return this.ᜃ[i];
			IL_0086:
			return (float)(this.GetSize(i / 2) - 1);
		}

		// Token: 0x17000768 RID: 1896
		// (set) Token: 0x06001668 RID: 5736 RVA: 0x00112D14 File Offset: 0x00111D14
		protected internal float[] Encode
		{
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
				this.ᜃ = value;
			}
		}

		// Token: 0x06001669 RID: 5737 RVA: 0x00112D58 File Offset: 0x00111D58
		protected internal float GetDecode(int i)
		{
			for (;;)
			{
				if (true)
				{
				}
				if (this.ᜄ != null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0031;
				}
			}
			return this.ᜄ[i];
			IL_0031:
			if (false)
			{
			}
			return base.GetRange(i);
		}

		// Token: 0x17000769 RID: 1897
		// (set) Token: 0x0600166A RID: 5738 RVA: 0x00112DB0 File Offset: 0x00111DB0
		protected internal float[] Decode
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
				this.ᜄ = value;
			}
		}

		// Token: 0x0600166B RID: 5739 RVA: 0x00112DF4 File Offset: 0x00111DF4
		protected internal int GetSample(int[] values, int od)
		{
			int num2;
			for (;;)
			{
				int num = 1;
				num2 = 0;
				int num3 = 0;
				if (true)
				{
				}
				int num4 = 0;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_003A;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0048;
						default:
							if (false)
							{
							}
							goto IL_003A;
						}
						break;
					case 2:
						if (num3 >= values.Length)
						{
							goto IL_0048;
						}
						num2 += num * values[num3];
						num *= this.GetSize(num3);
						num3++;
						num4 = 1;
						continue;
					case 3:
						goto IL_0050;
					}
					break;
					IL_003A:
					num4 = 2;
					continue;
					IL_0048:
					num4 = 3;
				}
			}
			IL_0050:
			return this.ᜅ[num2][od];
		}

		// Token: 0x1700076A RID: 1898
		// (set) Token: 0x0600166C RID: 5740 RVA: 0x00112E9C File Offset: 0x00111E9C
		protected internal int[][] Samples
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
				this.ᜅ = value;
			}
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x00112EE0 File Offset: 0x00111EE0
		private int[][] ᜀ(Stream A_0)
		{
			switch (0)
			{
			default:
			{
				int[][] array;
				for (;;)
				{
					int num = 1;
					int num2 = 0;
					int num3 = 8;
					for (;;)
					{
						int num6;
						int num8;
						int num9;
						int num11;
						switch (num3)
						{
						case 0:
						{
							int num4 = 0;
							int num5;
							num5++;
							num3 = 5;
							continue;
						}
						case 1:
							goto IL_0146;
						case 2:
						{
							if (num6 <= 0)
							{
								num3 = 12;
								continue;
							}
							int num4;
							byte b;
							int num7 = (b >> 7 - num4) & 1;
							num8 |= num7 << num6 - 1;
							num3 = 20;
							continue;
						}
						case 3:
						{
							array = (int[][])spr\u1AFE.ᜀ(typeof(int), num, base.NumOutputs);
							int num4 = 0;
							int num5 = 0;
							num9 = 0;
							int num10 = 0;
							num3 = 17;
							continue;
						}
						case 4:
						{
							int num5;
							A_0.Position = (long)num5;
							byte b = (byte)A_0.ReadByte();
							num3 = 7;
							continue;
						}
						case 5:
							if (num6 > 1)
							{
								num3 = 4;
								continue;
							}
							goto IL_00AD;
						case 6:
						{
							if (num11 >= base.NumOutputs)
							{
								num3 = 18;
								continue;
							}
							num8 = 0;
							num6 = this.BitsPerSample;
							int num5;
							A_0.Position = (long)num5;
							byte b = (byte)A_0.ReadByte();
							num3 = 13;
							continue;
						}
						case 7:
							goto IL_00AD;
						case 8:
							goto IL_011D;
						case 9:
						{
							int num10;
							if (num10 >= base.NumInputs)
							{
								num3 = 22;
								continue;
							}
							int num12 = 0;
							num3 = 16;
							continue;
						}
						case 10:
							goto IL_00D8;
						case 11:
							if (num2 >= base.NumInputs)
							{
								num3 = 3;
								continue;
							}
							num *= this.GetSize(num2);
							num2++;
							num3 = 19;
							continue;
						case 12:
							goto IL_008D;
						case 13:
							goto IL_0307;
						case 14:
						{
							int num10;
							int num12;
							if (num12 >= this.GetSize(num10))
							{
								num3 = 15;
								continue;
							}
							num11 = 0;
							num3 = 23;
							continue;
						}
						case 15:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_008D;
							default:
							{
								if (false)
								{
								}
								int num10;
								num10++;
								num3 = 24;
								continue;
							}
							}
							break;
						case 16:
							goto IL_00D8;
						case 17:
							goto IL_01F1;
						case 18:
						{
							num9++;
							int num12;
							num12++;
							num3 = 10;
							continue;
						}
						case 19:
							goto IL_011D;
						case 20:
						{
							int num4;
							if (++num4 == 8)
							{
								num3 = 0;
								continue;
							}
							goto IL_00AD;
						}
						case 21:
							goto IL_0307;
						case 22:
							return array;
						case 23:
							goto IL_0146;
						case 24:
							if (true)
							{
							}
							goto IL_01F1;
						}
						break;
						IL_008D:
						array[num9][num11] = num8;
						num11++;
						num3 = 1;
						continue;
						IL_00AD:
						num6--;
						num3 = 21;
						continue;
						IL_00D8:
						num3 = 14;
						continue;
						IL_011D:
						num3 = 11;
						continue;
						IL_0146:
						num3 = 6;
						continue;
						IL_01F1:
						num3 = 9;
						continue;
						IL_0307:
						num3 = 2;
					}
				}
				return array;
			}
			}
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x00113218 File Offset: 0x00112218
		private float ᜁ(float[] A_0, int A_1)
		{
			switch (0)
			{
			default:
			{
				float num3;
				for (;;)
				{
					float[] array = new float[A_0.Length];
					int num = 0;
					int num2 = 13;
					for (;;)
					{
						if (true)
						{
						}
						int num10;
						switch (num2)
						{
						case 0:
							return num3;
						case 1:
							goto IL_0071;
						case 2:
							goto IL_015C;
						case 3:
							if (num >= array.Length)
							{
								num2 = 7;
								continue;
							}
							array[num] = (float)((double)A_0[num] - Math.Floor((double)A_0[num]));
							num++;
							num2 = 9;
							continue;
						case 4:
							goto IL_0071;
						case 5:
						{
							int num4;
							int num5;
							num4 |= 1 << num5;
							float num6 = this.ᜀ(A_0, num4, A_1);
							float num7;
							num3 += array[num5] * (num6 - num7);
							num7 = num3;
							array[num5] = -1f;
							int num8;
							num8++;
							num2 = 14;
							continue;
						}
						case 6:
						{
							int num8;
							if (num8 >= array.Length)
							{
								num2 = 0;
								continue;
							}
							int num5 = 0;
							float num9 = -1f;
							num10 = 0;
							num2 = 1;
							continue;
						}
						case 7:
						{
							int num4 = 0;
							num3 = this.ᜀ(A_0, num4, A_1);
							float num7 = num3;
							int num8 = 0;
							num2 = 10;
							continue;
						}
						case 8:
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
								float num9 = array[num10];
								int num5 = num10;
								num2 = 2;
								continue;
							}
							}
							break;
						case 9:
							goto IL_00C6;
						case 10:
							goto IL_0173;
						case 11:
							if (num10 >= array.Length)
							{
								num2 = 5;
								continue;
							}
							num2 = 12;
							continue;
						case 12:
						{
							float num9;
							if (array[num10] > num9)
							{
								num2 = 8;
								continue;
							}
							goto IL_015C;
						}
						case 13:
							goto IL_00C6;
						case 14:
							goto IL_0173;
						}
						break;
						IL_0071:
						num2 = 11;
						continue;
						IL_00C6:
						num2 = 3;
						continue;
						IL_015C:
						num10++;
						num2 = 4;
						continue;
						IL_0173:
						num2 = 6;
					}
				}
				return num3;
			}
			}
		}

		// Token: 0x0600166F RID: 5743 RVA: 0x00113420 File Offset: 0x00112420
		private float ᜀ(float[] A_0, int A_1)
		{
			int num = 18;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			Console.Out.WriteLine(PdfNamedAction.b("펏\ue791\uf693ﾕﮗ몙\uf59b\uf09d풟잡횣횥잧용춫\udaad\ud9af\uddb1\udab3隵횷햹좻麽뎿럁듃뛅Ꟈ룉룋ꯍ듏\uf3d1", num));
			return this.ᜁ(A_0, A_1);
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x00113484 File Offset: 0x00112484
		public static float Interpolate(float x, float xmin, float xmax, float ymin, float ymax)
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
			float num = (ymax - ymin) / (xmax - xmin);
			num *= x - xmin;
			return num + ymin;
		}

		// Token: 0x06001671 RID: 5745 RVA: 0x001134D4 File Offset: 0x001124D4
		private float ᜀ(float[] A_0, int A_1, int A_2)
		{
			int[] array;
			for (;;)
			{
				array = new int[A_0.Length];
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_007E;
					case 1:
						goto IL_00C0;
					case 2:
						goto IL_003D;
					case 3:
						goto IL_003D;
					case 4:
						if ((A_1 & (1 << num)) == 0)
						{
							num2 = 5;
							continue;
						}
						array[num] = (int)Math.Ceiling((double)A_0[num]);
						num2 = 2;
						continue;
					case 5:
						array[num] = (int)Math.Floor((double)A_0[num]);
						goto IL_00CF;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00CF;
						default:
							if (false)
							{
							}
							if (num >= array.Length)
							{
								num2 = 1;
								continue;
							}
							num2 = 4;
							continue;
						}
						break;
					case 7:
						goto IL_007E;
					}
					break;
					IL_003D:
					num++;
					num2 = 7;
					continue;
					IL_007E:
					num2 = 6;
					continue;
					IL_00CF:
					num2 = 3;
				}
			}
			IL_00C0:
			if (true)
			{
			}
			return (float)this.GetSample(array, A_2);
		}

		// Token: 0x0400155F RID: 5471
		protected internal const int LINEAR_INTERPOLATION = 1;

		// Token: 0x04001560 RID: 5472
		private string[] \u2593\u0088\u00AF\u0091;

		// Token: 0x04001561 RID: 5473
		protected internal const int CUBIC_INTERPOLATION = 3;

		// Token: 0x04001562 RID: 5474
		private new int[] ᜀ;

		// Token: 0x04001563 RID: 5475
		private int ᜁ;

		// Token: 0x04001564 RID: 5476
		private int ᜂ;

		// Token: 0x04001565 RID: 5477
		private float[] ᜃ;

		// Token: 0x04001566 RID: 5478
		private float[] ᜄ;

		// Token: 0x04001567 RID: 5479
		private int[][] ᜅ;
	}
}
