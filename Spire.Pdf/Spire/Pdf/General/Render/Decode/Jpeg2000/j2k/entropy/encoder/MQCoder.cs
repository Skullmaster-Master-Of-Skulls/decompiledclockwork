using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.encoder
{
	// Token: 0x02000D2F RID: 3375
	public class MQCoder
	{
		// Token: 0x170007FB RID: 2043
		// (set) Token: 0x06006641 RID: 26177 RVA: 0x00528628 File Offset: 0x00527628
		public virtual int LenCalcType
		{
			set
			{
				int num = 1;
				for (;;)
				{
					IL_0009:
					int num2 = 18;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.ᜑ = new int[MQCoder.\u1716];
							num2 = 3;
							continue;
						case 1:
							if (this.ᜐ == null)
							{
								num2 = 20;
								continue;
							}
							goto IL_016B;
						case 2:
							this.\u1714 = new bool[MQCoder.\u1716];
							num2 = 10;
							continue;
						case 3:
							goto IL_01D3;
						case 4:
							num2 = 8;
							continue;
						case 5:
							goto IL_0129;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (false)
								{
								}
								if (this.\u1712 == null)
								{
									num2 = 21;
									continue;
								}
								goto IL_012B;
							}
							break;
						case 7:
							if (true)
							{
							}
							num2 = 19;
							continue;
						case 8:
							if (value != 1)
							{
								num2 = 7;
								continue;
							}
							goto IL_018E;
						case 9:
							if (this.\u1713 == null)
							{
								num2 = 17;
								continue;
							}
							goto IL_01AD;
						case 10:
							goto IL_0166;
						case 11:
							num2 = 1;
							continue;
						case 12:
							goto IL_01AD;
						case 13:
							if (this.\u1714 == null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0284;
						case 14:
							if (this.ᜑ == null)
							{
								num2 = 0;
								continue;
							}
							goto IL_01D3;
						case 15:
							goto IL_016B;
						case 16:
							goto IL_012B;
						case 17:
							this.\u1713 = new int[MQCoder.\u1716];
							num2 = 12;
							continue;
						case 19:
							if (value != 2)
							{
								num2 = 5;
								continue;
							}
							goto IL_018E;
						case 20:
							this.ᜐ = new int[MQCoder.\u1716];
							num2 = 15;
							continue;
						case 21:
							this.\u1712 = new int[MQCoder.\u1716];
							num2 = 16;
							continue;
						case 22:
							if (value == 2)
							{
								num2 = 11;
								continue;
							}
							goto IL_0284;
						}
						if (value != 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_018E;
						IL_012B:
						num2 = 9;
						continue;
						IL_016B:
						num2 = 14;
						continue;
						IL_018E:
						num2 = 22;
						continue;
						IL_01AD:
						num2 = 13;
						continue;
						IL_01D3:
						num2 = 6;
					}
				}
				IL_0129:
				throw new ArgumentException(PdfNamedAction.b("⩾\uef80\uf182\ue084\ue486\ue688\uec8a\ue38c\ue68e\ueb90\uf692\uf194랖\uf598ﺚ\uf39c\uf89e햠쮢薤쒦좨잪캬\udaae\uddb0튲솴\udeb6횸햺鶼쮾룀돂ꃄ\ue7c6\uaac8\ua4ca꧌\uaace\uebd0\uf3d2", num) + value);
				IL_0166:
				IL_0284:
				this.ᜏ = value;
			}
		}

		// Token: 0x170007FC RID: 2044
		// (set) Token: 0x06006642 RID: 26178 RVA: 0x005288C0 File Offset: 0x005278C0
		public virtual int TermType
		{
			set
			{
				int num = 9;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_006F;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0085;
						default:
							if (false)
							{
							}
							if (value != 1)
							{
								num2 = 7;
								continue;
							}
							goto IL_00DB;
						}
						break;
					case 2:
						if (value != 3)
						{
							num2 = 0;
							continue;
						}
						goto IL_00DB;
					case 4:
						num2 = 1;
						continue;
					case 5:
						if (value != 2)
						{
							num2 = 6;
							continue;
						}
						goto IL_00DB;
					case 6:
						goto IL_0085;
					case 7:
						num2 = 5;
						continue;
					}
					if (value != 0)
					{
						num2 = 4;
						continue;
					}
					goto IL_00DB;
					IL_0085:
					if (true)
					{
					}
					num2 = 2;
				}
				IL_006F:
				throw new ArgumentException(PdfNamedAction.b("튆\ue788力\ue88c\uec8eﺐ\uf492ﮔﺖ\ue398ﺚ列뾞햠욢\ud7a4쪦삨얪첬\udbae\ud8b0\udcb2\udbb4鞶춸슺춼\udabe\ue1c0ꃂ\uaac4ꏆ곈\uf1ca\uedcc", num) + value);
				IL_00DB:
				this.ᜎ = value;
			}
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06006643 RID: 26179 RVA: 0x005289B0 File Offset: 0x005279B0
		public virtual int NumCtxts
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
				return this.ᜆ.Length;
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06006644 RID: 26180 RVA: 0x005289F4 File Offset: 0x005279F4
		public virtual int NumCodedBytes
		{
			get
			{
				int num = 6;
				for (;;)
				{
					int num2 = this.ᜏ;
					int num3 = 6;
					for (;;)
					{
						switch (num3)
						{
						case 0:
						{
							int num4;
							if (11 - this.ᜈ + 16 <= num4)
							{
								num3 = 5;
								continue;
							}
							num3 = 7;
							continue;
						}
						case 1:
							if (27 - this.ᜈ <= 22)
							{
								num3 = 8;
								continue;
							}
							if (true)
							{
							}
							num3 = 3;
							continue;
						case 2:
							num3 = 14;
							continue;
						case 3:
							goto IL_01C4;
						case 4:
							goto IL_00D4;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00B7;
							default:
								if (false)
								{
								}
								num3 = 9;
								continue;
							}
							break;
						case 6:
							switch (num2)
							{
							case 0:
								num3 = 1;
								continue;
							case 1:
								num3 = 12;
								continue;
							case 2:
								goto IL_01E0;
							default:
								num3 = 2;
								continue;
							}
							break;
						case 7:
							goto IL_0149;
						case 8:
							num3 = 11;
							continue;
						case 9:
							goto IL_0122;
						case 10:
							goto IL_00D4;
						case 11:
							goto IL_0195;
						case 12:
						{
							if (this.ᜊ >= 254)
							{
								num3 = 13;
								continue;
							}
							int num4 = 23;
							num3 = 4;
							continue;
						}
						case 13:
						{
							int num4 = 22;
							goto IL_00B7;
						}
						case 14:
							goto IL_0080;
						}
						break;
						IL_00B7:
						num3 = 10;
						continue;
						IL_00D4:
						num3 = 0;
					}
				}
				IL_0080:
				throw new ApplicationException(PdfNamedAction.b("춃\uea85\ue487\uef89\ueb8b\uef8dﲏ늑\uf893\uf395\uf697ﶙ\ue89b\uf69d肟송얣쪥쮧\udfa9삫쾭쒯\udbb1\udbb3\ud8b5颷캹얻캽ꖿ\ue2c1ꟃ꧅곇꿉", num));
				IL_0122:
				return this.ᜌ + (this.ᜋ ? 1 : 0) + 1 + 3;
				IL_0149:
				return this.ᜌ + (this.ᜋ ? 1 : 0) + 1 + 4;
				IL_0195:
				return this.ᜌ + (this.ᜋ ? 1 : 0) + 1 + 3;
				IL_01C4:
				return this.ᜌ + (this.ᜋ ? 1 : 0) + 1 + 4;
				IL_01E0:
				this.ᜀ();
				return this.ᜌ;
			}
		}

		// Token: 0x06006645 RID: 26181 RVA: 0x00528C04 File Offset: 0x00527C04
		public MQCoder(ByteOutputBuffer oStream, int nrOfContexts, int[] init)
		{
			this.ᜄ = oStream;
			this.ᜆ = new int[nrOfContexts];
			this.ᜅ = new int[nrOfContexts];
			this.ᜍ = init;
			this.ᜉ = 32768;
			this.ᜇ = 0;
			if (this.ᜊ == 255)
			{
				this.ᜈ = 13;
			}
			else
			{
				this.ᜈ = 12;
			}
			this.resetCtxts();
			this.ᜊ = 0;
		}

		// Token: 0x06006646 RID: 26182 RVA: 0x00528C88 File Offset: 0x00527C88
		public void fastCodeSymbols(int bit, int ctxt, int n)
		{
			int num;
			int num4;
			for (;;)
			{
				IL_0000:
				switch (0)
				{
				default:
					for (;;)
					{
						num = this.ᜆ[ctxt];
						int num2 = MQCoder.ᜀ[num];
						int num3 = 29;
						for (;;)
						{
							int num5;
							int num6;
							switch (num3)
							{
							case 0:
								if (num4 < num2)
								{
									num3 = 24;
									continue;
								}
								this.ᜇ += num2;
								num3 = 33;
								continue;
							case 1:
								if (n <= 0)
								{
									num3 = 42;
									continue;
								}
								goto IL_0356;
							case 2:
								if (n <= 0)
								{
									num3 = 27;
									continue;
								}
								goto IL_0568;
							case 3:
								goto IL_01E1;
							case 4:
								if (num4 >= 32768)
								{
									num3 = 25;
									continue;
								}
								num3 = 0;
								continue;
							case 5:
								goto IL_0522;
							case 6:
								this.ᜁ();
								num3 = 11;
								continue;
							case 7:
								num3 = 36;
								continue;
							case 8:
								if (MQCoder.ᜃ[num] != 0)
								{
									num3 = 35;
									continue;
								}
								goto IL_0522;
							case 9:
								this.ᜁ();
								num3 = 31;
								continue;
							case 10:
								if (num4 < num2)
								{
									num3 = 12;
									continue;
								}
								num4 = num2;
								num3 = 16;
								continue;
							case 11:
								goto IL_032D;
							case 12:
								this.ᜇ += num2;
								num3 = 43;
								continue;
							case 13:
								if (n <= num5)
								{
									num3 = 44;
									continue;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0000;
								default:
									if (false)
									{
									}
									num4 = num5 * num2;
									this.ᜇ += num4;
									this.ᜉ -= num4;
									num = MQCoder.ᜁ[num];
									num2 = MQCoder.ᜀ[num];
									this.ᜉ <<= 1;
									this.ᜇ <<= 1;
									this.ᜈ--;
									num3 = 30;
									continue;
								}
								break;
							case 14:
								goto IL_032D;
							case 15:
								this.ᜇ <<= num6;
								this.ᜈ -= num6;
								num3 = 39;
								continue;
							case 16:
								goto IL_0453;
							case 17:
								if (num4 >= 32768)
								{
									num3 = 23;
									continue;
								}
								goto IL_016C;
							case 18:
								if (this.ᜈ == 0)
								{
									num3 = 38;
									continue;
								}
								return;
							case 19:
								if (this.ᜈ > num6)
								{
									num3 = 15;
									continue;
								}
								goto IL_0205;
							case 20:
								this.ᜇ <<= num6;
								this.ᜈ -= num6;
								num3 = 14;
								continue;
							case 21:
								goto IL_0167;
							case 22:
								num3 = 37;
								continue;
							case 23:
								num3 = 19;
								continue;
							case 24:
								num4 = num2;
								num3 = 48;
								continue;
							case 25:
								this.ᜇ += num2;
								num3 = 32;
								continue;
							case 26:
								if (bit == this.ᜅ[ctxt])
								{
									num3 = 45;
									continue;
								}
								num4 -= num2;
								num3 = 10;
								continue;
							case 27:
								return;
							case 28:
								if (this.ᜈ == 0)
								{
									num3 = 6;
									continue;
								}
								goto IL_032D;
							case 29:
								if (num2 <= 16384)
								{
									num3 = 22;
									continue;
								}
								goto IL_047D;
							case 30:
								if (this.ᜈ == 0)
								{
									num3 = 9;
									continue;
								}
								goto IL_04D8;
							case 31:
								goto IL_04D8;
							case 32:
								goto IL_032D;
							case 33:
								goto IL_05E6;
							case 34:
								if (this.ᜈ > num6)
								{
									num3 = 20;
									continue;
								}
								goto IL_0205;
							case 35:
								this.ᜅ[ctxt] = 1 - this.ᜅ[ctxt];
								num3 = 5;
								continue;
							case 36:
								if ((num5 = (this.ᜉ - 32768) / num2 + 1) > 1)
								{
									num3 = 47;
									continue;
								}
								goto IL_047D;
							case 37:
								if (bit == this.ᜅ[ctxt])
								{
									num3 = 7;
									continue;
								}
								goto IL_047D;
							case 38:
								this.ᜁ();
								num3 = 21;
								continue;
							case 39:
								goto IL_032D;
							case 40:
								goto IL_0356;
							case 41:
								if (this.ᜉ >= 32768)
								{
									num3 = 3;
									continue;
								}
								this.ᜆ[ctxt] = MQCoder.ᜁ[num];
								this.ᜉ <<= 1;
								this.ᜇ <<= 1;
								this.ᜈ--;
								num3 = 18;
								continue;
							case 42:
								goto IL_0351;
							case 43:
								goto IL_0453;
							case 44:
								num4 = n * num2;
								this.ᜉ -= num4;
								this.ᜇ += num4;
								num3 = 41;
								continue;
							case 45:
								num4 -= num2;
								num3 = 4;
								continue;
							case 46:
								goto IL_016C;
							case 47:
								goto IL_0568;
							case 48:
								goto IL_05E6;
							}
							break;
							IL_016C:
							num4 <<= 1;
							num6++;
							num3 = 17;
							continue;
							IL_0205:
							this.ᜇ <<= this.ᜈ;
							num6 -= this.ᜈ;
							this.ᜁ();
							num3 = 34;
							continue;
							IL_032D:
							n--;
							num3 = 1;
							continue;
							IL_0356:
							num3 = 26;
							continue;
							IL_0453:
							num3 = 8;
							continue;
							IL_047D:
							num4 = this.ᜉ;
							num3 = 40;
							continue;
							IL_04D8:
							n -= num5;
							num5 = (this.ᜉ - 32768) / num2 + 1;
							if (true)
							{
							}
							num3 = 2;
							continue;
							IL_0522:
							num = MQCoder.ᜂ[num];
							num2 = MQCoder.ᜀ[num];
							num6 = 0;
							num3 = 46;
							continue;
							IL_0568:
							num3 = 13;
							continue;
							IL_05E6:
							num = MQCoder.ᜁ[num];
							num2 = MQCoder.ᜀ[num];
							num4 <<= 1;
							this.ᜇ <<= 1;
							this.ᜈ--;
							num3 = 28;
						}
					}
					break;
				}
			}
			IL_0167:
			return;
			IL_01E1:
			this.ᜆ[ctxt] = num;
			return;
			IL_0351:
			this.ᜆ[ctxt] = num;
			this.ᜉ = num4;
		}

		// Token: 0x06006647 RID: 26183 RVA: 0x00529360 File Offset: 0x00528360
		public void codeSymbols(int[] bits, int[] cX, int n)
		{
			switch (0)
			{
			default:
			{
				int num;
				for (;;)
				{
					IL_00B6:
					num = this.ᜉ;
					int num2 = 0;
					int num3 = 20;
					for (;;)
					{
						int num6;
						int num7;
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
							int num4;
							switch (num3)
							{
							case 0:
								this.ᜇ <<= num4;
								this.ᜈ -= num4;
								num3 = 25;
								continue;
							case 1:
								goto IL_00D1;
							case 2:
								goto IL_01D5;
							case 3:
							{
								int num5;
								if (num < num5)
								{
									num3 = 9;
									continue;
								}
								num = num5;
								num3 = 14;
								continue;
							}
							case 4:
								this.ᜁ();
								num3 = 2;
								continue;
							case 5:
								this.ᜅ[num6] = 1 - this.ᜅ[num6];
								num3 = 29;
								continue;
							case 6:
								if (this.ᜈ > num4)
								{
									num3 = 31;
									continue;
								}
								goto IL_013A;
							case 7:
								if (true)
								{
								}
								goto IL_01D5;
							case 8:
								if (this.ᜈ == 0)
								{
									num3 = 4;
									continue;
								}
								goto IL_01D5;
							case 9:
							{
								int num5;
								this.ᜇ += num5;
								num3 = 28;
								continue;
							}
							case 10:
							{
								int num5;
								num -= num5;
								num3 = 13;
								continue;
							}
							case 11:
								goto IL_0268;
							case 12:
								goto IL_02EF;
							case 13:
								if (num >= 32768)
								{
									num3 = 22;
									continue;
								}
								num3 = 15;
								continue;
							case 14:
								goto IL_00FE;
							case 15:
							{
								int num5;
								if (num < num5)
								{
									num3 = 23;
									continue;
								}
								this.ᜇ += num5;
								num3 = 24;
								continue;
							}
							case 16:
								num3 = 27;
								continue;
							case 17:
								goto IL_01D5;
							case 18:
							{
								if (num2 >= n)
								{
									num3 = 11;
									continue;
								}
								num6 = cX[num2];
								num7 = this.ᜆ[num6];
								int num5 = MQCoder.ᜀ[num7];
								num3 = 26;
								continue;
							}
							case 19:
								if (MQCoder.ᜃ[num7] != 0)
								{
									num3 = 5;
									continue;
								}
								goto IL_03A6;
							case 20:
								goto IL_0248;
							case 21:
								if (num >= 32768)
								{
									num3 = 16;
									continue;
								}
								goto IL_00D1;
							case 22:
							{
								int num5;
								this.ᜇ += num5;
								num3 = 7;
								continue;
							}
							case 23:
							{
								int num5;
								num = num5;
								num3 = 12;
								continue;
							}
							case 24:
								goto IL_02EF;
							case 25:
								goto IL_01D5;
							case 26:
							{
								if (bits[num2] == this.ᜅ[num6])
								{
									num3 = 10;
									continue;
								}
								int num5;
								num -= num5;
								num3 = 3;
								continue;
							}
							case 27:
								if (this.ᜈ > num4)
								{
									num3 = 0;
									continue;
								}
								goto IL_013A;
							case 28:
								goto IL_00FE;
							case 29:
								goto IL_03A6;
							case 30:
								goto IL_0248;
							case 31:
								this.ᜇ <<= num4;
								this.ᜈ -= num4;
								num3 = 17;
								continue;
							}
							goto IL_00B6;
							IL_00D1:
							num <<= 1;
							num4++;
							num3 = 21;
							continue;
							IL_00FE:
							num3 = 19;
							continue;
							IL_013A:
							this.ᜇ <<= this.ᜈ;
							num4 -= this.ᜈ;
							this.ᜁ();
							num3 = 6;
							continue;
							IL_01D5:
							num2++;
							num3 = 30;
							continue;
							IL_0248:
							num3 = 18;
							continue;
							IL_03A6:
							this.ᜆ[num6] = MQCoder.ᜂ[num7];
							num4 = 0;
							num3 = 1;
							continue;
						}
						}
						IL_02EF:
						this.ᜆ[num6] = MQCoder.ᜁ[num7];
						num <<= 1;
						this.ᜇ <<= 1;
						this.ᜈ--;
						num3 = 8;
					}
				}
				IL_0268:
				this.ᜉ = num;
				return;
			}
			}
		}

		// Token: 0x06006648 RID: 26184 RVA: 0x005297B0 File Offset: 0x005287B0
		public void codeSymbol(int bit, int context)
		{
			switch (0)
			{
			default:
			{
				int num2;
				for (;;)
				{
					int num = this.ᜆ[context];
					num2 = MQCoder.ᜀ[num];
					int num3 = 1;
					for (;;)
					{
						IL_0010:
						int num4;
						int num5;
						switch (num3)
						{
						case 0:
							if (this.ᜈ > num4)
							{
								num3 = 4;
								continue;
							}
							goto IL_0232;
						case 1:
							if (bit == this.ᜅ[context])
							{
								num3 = 16;
								continue;
							}
							num5 = this.ᜉ;
							num5 -= num2;
							num3 = 10;
							continue;
						case 2:
							this.ᜅ[context] = 1 - this.ᜅ[context];
							num3 = 9;
							continue;
						case 3:
							this.ᜉ = num2;
							num3 = 13;
							continue;
						case 4:
							this.ᜇ <<= num4;
							this.ᜈ -= num4;
							num3 = 11;
							continue;
						case 5:
							goto IL_00BF;
						case 6:
							goto IL_02D2;
						case 7:
							num3 = 8;
							continue;
						case 8:
							if (this.ᜈ > num4)
							{
								num3 = 22;
								continue;
							}
							goto IL_0232;
						case 9:
							goto IL_01B1;
						case 10:
							if (num5 < num2)
							{
								num3 = 15;
								continue;
							}
							num5 = num2;
							num3 = 24;
							continue;
						case 11:
							goto IL_027D;
						case 12:
							if (MQCoder.ᜃ[num] != 0)
							{
								num3 = 2;
								continue;
							}
							goto IL_01B1;
						case 13:
							goto IL_02D4;
						case 14:
							while (this.ᜉ < 32768)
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
									num3 = 19;
									goto IL_0010;
								}
							}
							num3 = 6;
							continue;
						case 15:
							this.ᜇ += num2;
							num3 = 26;
							continue;
						case 16:
							this.ᜉ -= num2;
							num3 = 14;
							continue;
						case 17:
							goto IL_0290;
						case 18:
							if (true)
							{
							}
							goto IL_027D;
						case 19:
							if (this.ᜉ < num2)
							{
								num3 = 3;
								continue;
							}
							this.ᜇ += num2;
							num3 = 21;
							continue;
						case 20:
							if (this.ᜈ == 0)
							{
								num3 = 25;
								continue;
							}
							return;
						case 21:
							goto IL_02D4;
						case 22:
							this.ᜇ <<= num4;
							this.ᜈ -= num4;
							num3 = 18;
							continue;
						case 23:
							if (num5 >= 32768)
							{
								num3 = 7;
								continue;
							}
							goto IL_00BF;
						case 24:
							goto IL_00EC;
						case 25:
							goto IL_0330;
						case 26:
							goto IL_00EC;
						}
						break;
						IL_00BF:
						num5 <<= 1;
						num4++;
						num3 = 23;
						continue;
						IL_00EC:
						num3 = 12;
						continue;
						IL_01B1:
						this.ᜆ[context] = MQCoder.ᜂ[num];
						num4 = 0;
						num3 = 5;
						continue;
						IL_0232:
						this.ᜇ <<= this.ᜈ;
						num4 -= this.ᜈ;
						this.ᜁ();
						num3 = 0;
						continue;
						IL_027D:
						this.ᜉ = num5;
						num3 = 17;
						continue;
						IL_02D4:
						this.ᜆ[context] = MQCoder.ᜁ[num];
						this.ᜉ <<= 1;
						this.ᜇ <<= 1;
						this.ᜈ--;
						num3 = 20;
					}
				}
				IL_0290:
				return;
				IL_02D2:
				this.ᜇ += num2;
				return;
				IL_0330:
				this.ᜁ();
				return;
			}
			}
		}

		// Token: 0x06006649 RID: 26185 RVA: 0x00529B98 File Offset: 0x00528B98
		private void ᜁ()
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0157;
				case 1:
					goto IL_02B5;
				case 2:
					num = 8;
					continue;
				case 3:
					if (this.ᜇ < 134217728)
					{
						num = 2;
						continue;
					}
					this.ᜊ++;
					num = 13;
					continue;
				case 4:
					this.ᜄ.write(255);
					this.ᜋ = false;
					this.ᜌ++;
					num = 0;
					continue;
				case 6:
					goto IL_017F;
				case 7:
					num = 9;
					continue;
				case 8:
					if (this.ᜋ)
					{
						goto IL_02D0;
					}
					goto IL_00A7;
				case 9:
					if (this.ᜊ == 255)
					{
						num = 6;
						continue;
					}
					num = 3;
					continue;
				case 10:
					this.ᜄ.write(255);
					this.ᜋ = false;
					this.ᜌ++;
					num = 11;
					continue;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02D0;
					default:
						goto IL_0249;
					}
					break;
				case 12:
					if (this.ᜋ)
					{
						num = 4;
						continue;
					}
					goto IL_01B1;
				case 13:
					if (this.ᜊ == 255)
					{
						num = 1;
						continue;
					}
					num = 12;
					continue;
				}
				if (this.ᜌ >= 0)
				{
					num = 7;
					continue;
				}
				goto IL_02E0;
				IL_02D0:
				num = 10;
			}
			IL_00A7:
			this.ᜄ.write(this.ᜊ);
			this.ᜌ++;
			this.ᜊ = spr\u238D.ᜀ(this.ᜇ, 19);
			this.ᜇ &= 524287;
			this.ᜈ = 8;
			return;
			IL_0157:
			goto IL_01B1;
			IL_017F:
			this.ᜋ = true;
			this.ᜊ = spr\u238D.ᜀ(this.ᜇ, 20);
			this.ᜇ &= 1048575;
			this.ᜈ = 7;
			return;
			IL_01B1:
			this.ᜄ.write(this.ᜊ);
			this.ᜌ++;
			this.ᜊ = spr\u238D.ᜀ(this.ᜇ, 19) & 255;
			this.ᜇ &= 524287;
			this.ᜈ = 8;
			return;
			IL_0249:
			if (true)
			{
			}
			if (false)
			{
			}
			goto IL_00A7;
			IL_02B5:
			this.ᜋ = true;
			this.ᜇ &= 134217727;
			this.ᜊ = spr\u238D.ᜀ(this.ᜇ, 20);
			this.ᜇ &= 1048575;
			this.ᜈ = 7;
			return;
			IL_02E0:
			this.ᜊ = spr\u238D.ᜀ(this.ᜇ, 19);
			this.ᜇ &= 524287;
			this.ᜈ = 8;
			this.ᜌ++;
		}

		// Token: 0x0600664A RID: 26186 RVA: 0x00529EC0 File Offset: 0x00528EC0
		public virtual int terminate()
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				for (;;)
				{
					int num2 = this.ᜎ;
					int num3 = 39;
					for (;;)
					{
						int num5;
						int num6;
						int num7;
						int num8;
						int num10;
						switch (num3)
						{
						case 0:
							goto IL_04CB;
						case 1:
							goto IL_0194;
						case 2:
							goto IL_03D8;
						case 3:
							goto IL_04A0;
						case 4:
							goto IL_07B2;
						case 5:
							num3 = 50;
							continue;
						case 6:
							goto IL_0795;
						case 7:
							if (this.ᜊ == 255)
							{
								num3 = 12;
								continue;
							}
							num3 = 55;
							continue;
						case 8:
						{
							int num4;
							if (num4 <= 0)
							{
								num3 = 34;
								continue;
							}
							this.ᜁ();
							num4 -= this.ᜈ;
							this.ᜇ <<= this.ᜈ;
							num3 = 19;
							continue;
						}
						case 9:
							goto IL_0194;
						case 10:
							if (num5 <= 255)
							{
								num3 = 5;
								continue;
							}
							goto IL_03D8;
						case 11:
							if ((num6 & 134217728) != 0)
							{
								num3 = 48;
								continue;
							}
							goto IL_0143;
						case 12:
							this.ᜋ = true;
							num3 = 56;
							continue;
						case 13:
							goto IL_0200;
						case 14:
							if (num5 <= 127)
							{
								num3 = 54;
								continue;
							}
							goto IL_07B2;
						case 15:
							this.ᜄ.write(255);
							this.ᜋ = false;
							this.ᜌ++;
							num3 = 3;
							continue;
						case 16:
							num3 = 6;
							continue;
						case 17:
							num3 = 23;
							continue;
						case 18:
							goto IL_03D8;
						case 19:
							goto IL_0343;
						case 20:
							goto IL_063E;
						case 21:
							this.ᜊ |= (1 << -num7) - 1;
							num3 = 7;
							continue;
						case 22:
							this.ᜄ.write(num5);
							num3 = 28;
							continue;
						case 23:
							if (num5 == 255)
							{
								num3 = 47;
								continue;
							}
							num5++;
							num8 &= -134217729;
							num3 = 35;
							continue;
						case 24:
						{
							int num9;
							if (this.ᜇ >= num9)
							{
								num3 = 44;
								continue;
							}
							goto IL_0594;
						}
						case 25:
							goto IL_0143;
						case 26:
							num7 -= 8;
							num3 = 1;
							continue;
						case 27:
						{
							int num4;
							this.ᜊ |= (1 << -num4) - 1;
							num3 = 30;
							continue;
						}
						case 28:
							if (true)
							{
							}
							goto IL_068C;
						case 29:
							num3 = 14;
							continue;
						case 30:
							goto IL_06F8;
						case 31:
							if (num5 < 255)
							{
								num3 = 53;
								continue;
							}
							this.ᜋ = true;
							num10 -= num5;
							num10 <<= 7;
							num10 |= (num6 >> 20) & 127;
							num5 = (num8 >> 20) & 127;
							num8 &= 1048575;
							num6 &= 1048575;
							num8 <<= 7;
							num6 <<= 7;
							num3 = 38;
							continue;
						case 32:
							if (num7 > 0)
							{
								goto IL_0200;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0795;
							default:
								if (false)
								{
								}
								num3 = 21;
								continue;
							}
							break;
						case 33:
							if (num10 <= 127)
							{
								num3 = 4;
								continue;
							}
							goto IL_0815;
						case 34:
							num3 = 46;
							continue;
						case 35:
							goto IL_063E;
						case 36:
							goto IL_0343;
						case 37:
							if (this.ᜊ != 255)
							{
								num3 = 26;
								continue;
							}
							num7 -= 7;
							num3 = 9;
							continue;
						case 38:
							goto IL_0143;
						case 39:
							switch (num2)
							{
							case 0:
							{
								int num9 = this.ᜇ + this.ᜉ;
								this.ᜇ |= 65535;
								num3 = 24;
								continue;
							}
							case 1:
								num8 = this.ᜇ;
								num6 = this.ᜇ + this.ᜉ;
								num10 = (num5 = this.ᜊ);
								num8 <<= this.ᜈ;
								num6 <<= this.ᜈ;
								num3 = 45;
								continue;
							case 2:
							case 3:
							{
								int num4 = 11 - this.ᜈ + 1;
								this.ᜇ <<= this.ᜈ;
								num3 = 36;
								continue;
							}
							default:
								num3 = 49;
								continue;
							}
							break;
						case 40:
							goto IL_0143;
						case 41:
							goto IL_0373;
						case 42:
							if (this.ᜌ >= 0)
							{
								num3 = 22;
								continue;
							}
							goto IL_068C;
						case 43:
							goto IL_0594;
						case 44:
							this.ᜇ -= 32768;
							num3 = 43;
							continue;
						case 45:
							if ((num8 & 134217728) != 0)
							{
								num3 = 17;
								continue;
							}
							goto IL_063E;
						case 46:
						{
							int num4;
							if (num4 < 0)
							{
								num3 = 16;
								continue;
							}
							goto IL_06F8;
						}
						case 47:
							this.ᜋ = true;
							num5 = spr\u238D.ᜀ(num8, 20);
							num10 = spr\u238D.ᜀ(num6, 20);
							num8 &= 1048575;
							num6 &= 1048575;
							num8 <<= 7;
							num6 <<= 7;
							num3 = 20;
							continue;
						case 48:
							num10++;
							num6 &= -134217729;
							num3 = 40;
							continue;
						case 49:
							num3 = 41;
							continue;
						case 50:
							if (num10 <= 255)
							{
								num3 = 18;
								continue;
							}
							goto IL_0815;
						case 51:
							goto IL_070A;
						case 52:
							if (this.ᜋ)
							{
								num3 = 29;
								continue;
							}
							num3 = 10;
							continue;
						case 53:
							num3 = 42;
							continue;
						case 54:
							num3 = 33;
							continue;
						case 55:
							if (this.ᜋ)
							{
								num3 = 15;
								continue;
							}
							goto IL_04A0;
						case 56:
							goto IL_0301;
						}
						break;
						IL_0143:
						num3 = 52;
						continue;
						IL_0194:
						this.ᜁ();
						num3 = 32;
						continue;
						IL_0200:
						this.ᜇ <<= this.ᜈ;
						num3 = 37;
						continue;
						IL_0343:
						num3 = 8;
						continue;
						IL_03D8:
						num3 = 31;
						continue;
						IL_04A0:
						this.ᜄ.write(this.ᜊ);
						this.ᜌ++;
						num3 = 0;
						continue;
						IL_0594:
						num7 = 27 - this.ᜈ;
						num3 = 13;
						continue;
						IL_063E:
						num3 = 11;
						continue;
						IL_068C:
						this.ᜌ++;
						num10 -= num5;
						num10 <<= 8;
						num10 |= spr\u238D.ᜀ(num6, 19) & 255;
						num5 = spr\u238D.ᜀ(num8, 19) & 255;
						num8 &= 524287;
						num6 &= 524287;
						num8 <<= 8;
						num6 <<= 8;
						num3 = 25;
						continue;
						IL_06F8:
						this.ᜁ();
						num3 = 51;
						continue;
						IL_0795:
						if (this.ᜎ == 2)
						{
							num3 = 27;
							continue;
						}
						goto IL_06F8;
						IL_07B2:
						this.ᜄ.write(255);
						this.ᜌ++;
						this.ᜋ = false;
						num3 = 2;
					}
				}
				IL_0301:
				goto IL_0815;
				IL_0373:
				throw new ApplicationException(PdfNamedAction.b("쥿\uee81\ue883\ue385\uef87\ueb89\ue08b꺍\ue48f\uf791\ue693ﮕ\uf197\uf499ﶛ\uea9d즟춡쪣蚥\udca7펩\udcab쮭邯톱\udbb3튵\uddb7", num));
				IL_04CB:
				IL_070A:
				IL_0815:
				int num11 = this.ᜌ;
				this.ᜉ = 32768;
				this.ᜇ = 0;
				this.ᜊ = 0;
				this.ᜈ = 12;
				this.ᜋ = false;
				this.ᜌ = -1;
				return num11;
			}
			}
		}

		// Token: 0x0600664B RID: 26187 RVA: 0x0052A71C File Offset: 0x0052971C
		public void resetCtxt(int c)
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
			this.ᜆ[c] = this.ᜍ[c];
			this.ᜅ[c] = 0;
		}

		// Token: 0x0600664C RID: 26188 RVA: 0x0052A770 File Offset: 0x00529770
		public void resetCtxts()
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
			Array.Copy(this.ᜍ, 0, this.ᜆ, 0, this.ᜆ.Length);
			ArrayUtil.intArraySet(this.ᜅ, 0);
		}

		// Token: 0x0600664D RID: 26189 RVA: 0x0052A7D4 File Offset: 0x005297D4
		public void reset()
		{
			for (;;)
			{
				IL_0018:
				this.ᜄ.reset();
				this.ᜉ = 32768;
				this.ᜇ = 0;
				this.ᜊ = 0;
				for (;;)
				{
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00AE;
						case 1:
							goto IL_0073;
						case 2:
							this.ᜈ = 13;
							num = 0;
							continue;
						case 3:
							if (this.ᜊ == 255)
							{
								if (true)
								{
								}
								num = 2;
								continue;
							}
							this.ᜈ = 12;
							num = 1;
							continue;
						}
						goto IL_0018;
					}
					IL_0073:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0089;
					}
				}
			}
			IL_0089:
			if (false)
			{
			}
			IL_00AE:
			this.resetCtxts();
			this.ᜌ = -1;
			this.ᜋ = false;
			this.\u1715 = 0;
		}

		// Token: 0x0600664E RID: 26190 RVA: 0x0052A8AC File Offset: 0x005298AC
		private void ᜀ()
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_005B:
				object obj = this.ᜐ;
				this.ᜐ = new int[this.\u1715 + MQCoder.\u1717];
				Array.Copy((Array)obj, 0, this.ᜐ, 0, this.\u1715);
				obj = this.ᜑ;
				this.ᜑ = new int[this.\u1715 + MQCoder.\u1717];
				Array.Copy((Array)obj, 0, this.ᜑ, 0, this.\u1715);
				obj = this.\u1712;
				this.\u1712 = new int[this.\u1715 + MQCoder.\u1717];
				Array.Copy((Array)obj, 0, this.\u1712, 0, this.\u1715);
				obj = this.\u1713;
				this.\u1713 = new int[this.\u1715 + MQCoder.\u1717];
				Array.Copy((Array)obj, 0, this.\u1713, 0, this.\u1715);
				obj = this.\u1714;
				this.\u1714 = new bool[this.\u1715 + MQCoder.\u1717];
				Array.Copy((Array)obj, 0, this.\u1714, 0, this.\u1715);
				num = 0;
				break;
			}
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				num = 2;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0185;
				case 1:
					goto IL_005B;
				}
				if (this.\u1715 != this.ᜐ.Length)
				{
					break;
				}
				num = 1;
			}
			IL_0185:
			this.ᜐ[this.\u1715] = this.ᜇ;
			this.ᜑ[this.\u1715] = this.ᜈ;
			this.\u1712[this.\u1715] = this.ᜉ;
			this.\u1713[this.\u1715] = this.ᜊ;
			this.\u1714[this.\u1715] = this.ᜋ;
			this.\u1715++;
		}

		// Token: 0x0600664F RID: 26191 RVA: 0x0052AAB0 File Offset: 0x00529AB0
		public virtual void finishLengthCalculation(int[] rates, int n)
		{
			switch (0)
			{
			default:
			{
				int num = 47;
				for (;;)
				{
					int num2;
					int num4;
					int num5;
					int num6;
					int num7;
					bool flag;
					int num8;
					int num9;
					int num10;
					int num11;
					int num12;
					int num13;
					int num14;
					switch (num)
					{
					case 0:
					{
						if (num2 >= n)
						{
							num = 12;
							continue;
						}
						int num3 = this.ᜐ[num4];
						num5 = this.ᜐ[num4] + this.\u1712[num4];
						num6 = this.\u1713[num4];
						num7 = this.\u1713[num4];
						num3 <<= this.ᜑ[num4];
						num = 24;
						continue;
					}
					case 1:
						num = 31;
						continue;
					case 2:
						num8 = rates[num2] + (flag ? 1 : 0);
						num = 28;
						continue;
					case 3:
						num = 16;
						continue;
					case 4:
						if (num2 - 1 < 0)
						{
							num = 14;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0322;
						default:
							if (false)
							{
							}
							num = 38;
							continue;
						}
						break;
					case 5:
						rates[num2] = ((num8 >= num9) ? num8 : num9);
						num2++;
						num4++;
						num = 30;
						continue;
					case 6:
						num10 = rates[n];
						n--;
						num = 19;
						continue;
					case 7:
					{
						num6++;
						int num3;
						num3 &= 134217727;
						num = 46;
						continue;
					}
					case 8:
						if (true)
						{
						}
						goto IL_05A2;
					case 9:
						goto IL_034F;
					case 10:
						num = 27;
						continue;
					case 11:
						return;
					case 12:
						this.\u1715 = 0;
						num = 23;
						continue;
					case 13:
						num11 = 0;
						goto IL_0227;
					case 14:
						num = 13;
						continue;
					case 15:
					{
						if (num12 == 255)
						{
							num = 33;
							continue;
						}
						num6 <<= 8;
						int num3;
						num6 |= (num3 >> 19) & 255;
						num3 &= 524287;
						num3 <<= 8;
						num7 <<= 8;
						num7 |= (num5 >> 19) & 255;
						num5 &= 524287;
						num5 <<= 8;
						flag = false;
						num = 9;
						continue;
					}
					case 16:
						if (rates[n] <= num10)
						{
							num = 11;
							continue;
						}
						goto IL_0168;
					case 17:
						if (num8 >= num13)
						{
							num = 36;
							continue;
						}
						num = 26;
						continue;
					case 18:
						num = 41;
						continue;
					case 19:
						goto IL_0168;
					case 20:
						num = 48;
						continue;
					case 21:
						goto IL_0568;
					case 22:
						num8--;
						num = 21;
						continue;
					case 23:
						return;
					case 24:
					{
						int num3;
						if ((num3 & 134217728) != 0)
						{
							num = 7;
							continue;
						}
						goto IL_02C9;
					}
					case 25:
						num = 34;
						continue;
					case 26:
						if (flag)
						{
							num = 18;
							continue;
						}
						num = 42;
						continue;
					case 27:
						if (rates[n - 1] > rates[n])
						{
							num = 6;
							continue;
						}
						return;
					case 28:
						goto IL_034F;
					case 29:
						if (n >= 0)
						{
							num = 3;
							continue;
						}
						return;
					case 30:
						goto IL_05A2;
					case 31:
						if (num7 >= 128)
						{
							num = 22;
							continue;
						}
						goto IL_0449;
					case 32:
						if (num8 < num9)
						{
							num = 20;
							continue;
						}
						num = 39;
						continue;
					case 33:
					{
						num6 <<= 7;
						int num3;
						num6 |= (num3 >> 20) & 127;
						num3 &= 1048575;
						num3 <<= 7;
						num7 <<= 7;
						num7 |= (num5 >> 20) & 127;
						num5 &= 1048575;
						num5 <<= 7;
						flag = true;
						num = 43;
						continue;
					}
					case 34:
						if (n > 0)
						{
							num = 10;
							continue;
						}
						return;
					case 35:
						num7++;
						num5 &= 134217727;
						num = 40;
						continue;
					case 36:
						num8 = num13;
						num = 45;
						continue;
					case 37:
						if ((num5 & 134217728) != 0)
						{
							num = 35;
							continue;
						}
						goto IL_0317;
					case 38:
						num11 = rates[num2 - 1];
						goto IL_0227;
					case 39:
						num14 = this.ᜄ.getByte(num8);
						goto IL_0493;
					case 40:
						goto IL_0317;
					case 41:
						if (num6 < 128)
						{
							num = 1;
							continue;
						}
						goto IL_0449;
					case 42:
						if (num6 < 256)
						{
							num = 44;
							continue;
						}
						goto IL_0449;
					case 43:
						goto IL_034F;
					case 44:
						num = 50;
						continue;
					case 45:
						goto IL_0568;
					case 46:
						goto IL_02C9;
					case 48:
						num14 = 0;
						goto IL_0493;
					case 49:
						goto IL_0449;
					case 50:
						if (num7 < 256)
						{
							num = 49;
							continue;
						}
						goto IL_0568;
					}
					if (this.ᜏ != 2)
					{
						num = 25;
						continue;
					}
					num2 = n - this.\u1715;
					num = 4;
					continue;
					IL_0168:
					rates[n--] = num10;
					num = 29;
					continue;
					IL_0227:
					num9 = num11;
					num13 = rates[n];
					num4 = 0;
					num = 8;
					continue;
					IL_02C9:
					num5 <<= this.ᜑ[num4];
					num = 37;
					continue;
					IL_0322:
					num = 2;
					continue;
					IL_0317:
					flag = this.\u1714[num4];
					goto IL_0322;
					IL_034F:
					num = 17;
					continue;
					IL_0449:
					num = 32;
					continue;
					IL_0493:
					num12 = num14;
					num6 -= num12;
					num7 -= num12;
					num8++;
					num = 15;
					continue;
					IL_0568:
					num = 5;
					continue;
					IL_05A2:
					num = 0;
				}
				return;
			}
			}
		}

		// Token: 0x06006650 RID: 26192 RVA: 0x0052B098 File Offset: 0x0052A098
		// Note: this type is marked as 'beforefieldinit'.
		static MQCoder()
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
			MQCoder.ᜀ = new int[]
			{
				22017, 13313, 6145, 2753, 1313, 545, 22017, 21505, 18433, 14337,
				12289, 9217, 7169, 5633, 22017, 21505, 20737, 18433, 14337, 13313,
				12289, 10241, 9217, 8705, 7169, 6145, 5633, 5121, 4609, 4353,
				2753, 2497, 2209, 1313, 1089, 673, 545, 321, 273, 133,
				73, 37, 21, 9, 5, 1, 22017
			};
			MQCoder.ᜁ = new int[]
			{
				1, 2, 3, 4, 5, 38, 7, 8, 9, 10,
				11, 12, 13, 29, 15, 16, 17, 18, 19, 20,
				21, 22, 23, 24, 25, 26, 27, 28, 29, 30,
				31, 32, 33, 34, 35, 36, 37, 38, 39, 40,
				41, 42, 43, 44, 45, 45, 46
			};
			MQCoder.ᜂ = new int[]
			{
				1, 6, 9, 12, 29, 33, 6, 14, 14, 14,
				17, 18, 20, 21, 14, 14, 15, 16, 17, 18,
				19, 19, 20, 21, 22, 23, 24, 25, 26, 27,
				28, 29, 30, 31, 32, 33, 34, 35, 36, 37,
				38, 39, 40, 41, 42, 43, 46
			};
			MQCoder.ᜃ = new int[]
			{
				1, 0, 0, 0, 0, 0, 1, 0, 0, 0,
				0, 0, 0, 0, 1, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 0, 0
			};
			MQCoder.\u1716 = 32 * StdEntropyCoderOptions.NUM_PASSES;
			MQCoder.\u1717 = 4 * StdEntropyCoderOptions.NUM_PASSES;
		}

		// Token: 0x04004CD8 RID: 19672
		private string \u2609\u00A5\u008A\u00AF;

		// Token: 0x04004CD9 RID: 19673
		public const int LENGTH_LAZY = 0;

		// Token: 0x04004CDA RID: 19674
		public const int LENGTH_LAZY_GOOD = 1;

		// Token: 0x04004CDB RID: 19675
		public const int LENGTH_NEAR_OPT = 2;

		// Token: 0x04004CDC RID: 19676
		public const int TERM_FULL = 0;

		// Token: 0x04004CDD RID: 19677
		public const int TERM_NEAR_OPT = 1;

		// Token: 0x04004CDE RID: 19678
		public const int TERM_EASY = 2;

		// Token: 0x04004CDF RID: 19679
		public const int TERM_PRED_ER = 3;

		// Token: 0x04004CE0 RID: 19680
		internal static readonly int[] ᜀ;

		// Token: 0x04004CE1 RID: 19681
		internal static readonly int[] ᜁ;

		// Token: 0x04004CE2 RID: 19682
		internal static readonly int[] ᜂ;

		// Token: 0x04004CE3 RID: 19683
		internal static readonly int[] ᜃ;

		// Token: 0x04004CE4 RID: 19684
		internal ByteOutputBuffer ᜄ;

		// Token: 0x04004CE5 RID: 19685
		internal int[] ᜅ;

		// Token: 0x04004CE6 RID: 19686
		internal int[] ᜆ;

		// Token: 0x04004CE7 RID: 19687
		internal int ᜇ;

		// Token: 0x04004CE8 RID: 19688
		internal int ᜈ;

		// Token: 0x04004CE9 RID: 19689
		internal int ᜉ;

		// Token: 0x04004CEA RID: 19690
		internal int ᜊ;

		// Token: 0x04004CEB RID: 19691
		internal bool ᜋ;

		// Token: 0x04004CEC RID: 19692
		internal int ᜌ = -1;

		// Token: 0x04004CED RID: 19693
		internal int[] ᜍ;

		// Token: 0x04004CEE RID: 19694
		private byte \u2593\u00A2\u00A2\u0082;

		// Token: 0x04004CEF RID: 19695
		internal int ᜎ;

		// Token: 0x04004CF0 RID: 19696
		internal int ᜏ;

		// Token: 0x04004CF1 RID: 19697
		internal int[] ᜐ;

		// Token: 0x04004CF2 RID: 19698
		internal int[] ᜑ;

		// Token: 0x04004CF3 RID: 19699
		internal int[] \u1712;

		// Token: 0x04004CF4 RID: 19700
		internal int[] \u1713;

		// Token: 0x04004CF5 RID: 19701
		internal bool[] \u1714;

		// Token: 0x04004CF6 RID: 19702
		internal int \u1715;

		// Token: 0x04004CF7 RID: 19703
		internal static readonly int \u1716;

		// Token: 0x04004CF8 RID: 19704
		internal static readonly int \u1717;
	}
}
