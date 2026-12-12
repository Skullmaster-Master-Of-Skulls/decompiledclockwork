using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.decoder
{
	// Token: 0x02000D20 RID: 3360
	public class MQDecoder
	{
		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x060065C6 RID: 26054 RVA: 0x0050EAA0 File Offset: 0x0050DAA0
		public virtual int NumCtxts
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
				return this.ᜆ.Length;
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x060065C7 RID: 26055 RVA: 0x0050EAE4 File Offset: 0x0050DAE4
		public virtual ByteInputBuffer ByteInputBuffer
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
				return this.ᜄ;
			}
		}

		// Token: 0x060065C8 RID: 26056 RVA: 0x0050EB28 File Offset: 0x0050DB28
		public MQDecoder(ByteInputBuffer iStream, int nrOfContexts, int[] initStates)
		{
			this.ᜄ = iStream;
			this.ᜆ = new int[nrOfContexts];
			this.ᜅ = new int[nrOfContexts];
			this.ᜌ = initStates;
			this.ᜀ();
			this.resetCtxts();
		}

		// Token: 0x060065C9 RID: 26057 RVA: 0x0050EB70 File Offset: 0x0050DB70
		internal bool ᜀ(int[] A_0, int A_1, uint A_2)
		{
			switch (0)
			{
			default:
			{
				int num;
				uint num5;
				for (;;)
				{
					num = this.ᜆ[A_1];
					uint num2 = MQDecoder.ᜀ[num];
					int num3 = 21;
					for (;;)
					{
						int num4;
						switch (num3)
						{
						case 0:
							if (this.ᜈ == 0U)
							{
								num3 = 36;
								continue;
							}
							goto IL_026C;
						case 1:
							goto IL_0657;
						case 2:
							if ((long)num4 >= (long)((ulong)A_2))
							{
								num3 = 38;
								continue;
							}
							num5 -= num2;
							num3 = 19;
							continue;
						case 3:
							if (true)
							{
							}
							if (num5 >= 32768U)
							{
								num3 = 40;
								continue;
							}
							goto IL_0164;
						case 4:
							if (this.ᜈ == 0U)
							{
								num3 = 27;
								continue;
							}
							goto IL_0433;
						case 5:
							this.ᜁ();
							num3 = 18;
							continue;
						case 6:
							goto IL_0433;
						case 7:
							if (num5 >= num2)
							{
								num3 = 32;
								continue;
							}
							A_0[num4] = 1 - this.ᜅ[A_1];
							num3 = 45;
							continue;
						case 8:
							if (this.ᜈ == 0U)
							{
								num3 = 16;
								continue;
							}
							goto IL_059C;
						case 9:
							goto IL_0320;
						case 10:
							goto IL_0636;
						case 11:
							this.ᜅ[A_1] = 1 - this.ᜅ[A_1];
							num3 = 25;
							continue;
						case 12:
							if (A_2 <= (this.ᜉ - 32768U) / num2 + 1U)
							{
								num3 = 30;
								continue;
							}
							goto IL_039E;
						case 13:
							if (A_2 <= (this.ᜉ - (this.ᜇ >> 16) - 1U) / num2)
							{
								num3 = 24;
								continue;
							}
							goto IL_039E;
						case 14:
							goto IL_0164;
						case 15:
							if (this.ᜉ >= 32768U)
							{
								num3 = 28;
								continue;
							}
							this.ᜆ[A_1] = MQDecoder.ᜁ[num];
							num3 = 29;
							continue;
						case 16:
							this.ᜁ();
							num3 = 34;
							continue;
						case 17:
							num5 = num2;
							A_0[num4] = this.ᜅ[A_1];
							num = MQDecoder.ᜁ[num];
							num2 = MQDecoder.ᜀ[num];
							num3 = 22;
							continue;
						case 18:
							goto IL_03CA;
						case 19:
							if (this.ᜇ >> 16 < num5)
							{
								num3 = 47;
								continue;
							}
							this.ᜇ -= num5 << 16;
							num3 = 37;
							continue;
						case 20:
							num3 = 13;
							continue;
						case 21:
							if (num2 < 16384U)
							{
								num3 = 20;
								continue;
							}
							goto IL_039E;
						case 22:
							if (this.ᜈ == 0U)
							{
								num3 = 35;
								continue;
							}
							goto IL_0402;
						case 23:
							if (num5 >= 32768U)
							{
								num3 = 41;
								continue;
							}
							goto IL_02F8;
						case 24:
							num3 = 12;
							continue;
						case 25:
							goto IL_01C3;
						case 26:
							goto IL_0657;
						case 27:
							this.ᜁ();
							num3 = 6;
							continue;
						case 28:
							goto IL_0597;
						case 29:
							if (this.ᜈ == 0U)
							{
								num3 = 5;
								continue;
							}
							goto IL_018C;
						case 30:
							this.ᜉ -= A_2 * num2;
							num3 = 15;
							continue;
						case 31:
							goto IL_0320;
						case 32:
							A_0[num4] = this.ᜅ[A_1];
							num = MQDecoder.ᜁ[num];
							num2 = MQDecoder.ᜀ[num];
							num3 = 4;
							continue;
						case 33:
							A_0[num4] = this.ᜅ[A_1];
							goto IL_03DA;
						case 34:
							goto IL_059C;
						case 35:
							this.ᜁ();
							num3 = 49;
							continue;
						case 36:
							this.ᜁ();
							num3 = 48;
							continue;
						case 37:
							if (num5 < num2)
							{
								num3 = 17;
								continue;
							}
							num5 = num2;
							A_0[num4] = 1 - this.ᜅ[A_1];
							num3 = 42;
							continue;
						case 38:
							goto IL_0341;
						case 39:
							goto IL_02F8;
						case 40:
							num3 = 50;
							continue;
						case 41:
							goto IL_0657;
						case 42:
							if (MQDecoder.ᜃ[num] == 1)
							{
								num3 = 11;
								continue;
							}
							goto IL_01C3;
						case 43:
							if (num5 >= 32768U)
							{
								num3 = 33;
								continue;
							}
							num3 = 7;
							continue;
						case 44:
							this.ᜅ[A_1] = 1 - this.ᜅ[A_1];
							num3 = 10;
							continue;
						case 45:
							if (MQDecoder.ᜃ[num] == 1)
							{
								num3 = 44;
								continue;
							}
							goto IL_0636;
						case 46:
							goto IL_0657;
						case 47:
							num3 = 43;
							continue;
						case 48:
							goto IL_026C;
						case 49:
							goto IL_0402;
						case 50:
							goto IL_0657;
						}
						break;
						IL_0164:
						num3 = 8;
						continue;
						IL_01C3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_03DA:
							num3 = 1;
							continue;
						default:
							if (false)
							{
							}
							num = MQDecoder.ᜂ[num];
							num2 = MQDecoder.ᜀ[num];
							num3 = 39;
							continue;
						}
						IL_026C:
						num5 <<= 1;
						this.ᜇ <<= 1;
						this.ᜈ -= 1U;
						num3 = 23;
						continue;
						IL_02F8:
						num3 = 0;
						continue;
						IL_0320:
						num3 = 2;
						continue;
						IL_039E:
						num5 = this.ᜉ;
						num4 = 0;
						num3 = 31;
						continue;
						IL_0402:
						num5 <<= 1;
						this.ᜇ <<= 1;
						this.ᜈ -= 1U;
						num3 = 46;
						continue;
						IL_0433:
						num5 <<= 1;
						this.ᜇ <<= 1;
						this.ᜈ -= 1U;
						num3 = 26;
						continue;
						IL_059C:
						num5 <<= 1;
						this.ᜇ <<= 1;
						this.ᜈ -= 1U;
						num3 = 3;
						continue;
						IL_0636:
						num = MQDecoder.ᜂ[num];
						num2 = MQDecoder.ᜀ[num];
						num3 = 14;
						continue;
						IL_0657:
						num4++;
						num3 = 9;
					}
				}
				IL_018C:
				this.ᜉ <<= 1;
				this.ᜇ <<= 1;
				this.ᜈ -= 1U;
				A_0[0] = this.ᜅ[A_1];
				return true;
				IL_0341:
				this.ᜉ = num5;
				this.ᜆ[A_1] = num;
				return false;
				IL_03CA:
				goto IL_018C;
				IL_0597:
				A_0[0] = this.ᜅ[A_1];
				return true;
			}
			}
		}

		// Token: 0x060065CA RID: 26058 RVA: 0x0050F254 File Offset: 0x0050E254
		public void decodeSymbols(int[] bits, int[] cX, int n)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = 0;
					int num2 = 10;
					for (;;)
					{
						uint num3;
						int num5;
						int num6;
						switch (num2)
						{
						case 0:
							goto IL_03F2;
						case 1:
							goto IL_03CA;
						case 2:
							this.ᜁ();
							num2 = 17;
							continue;
						case 3:
						{
							uint num4;
							if (num3 >= num4)
							{
								num2 = 7;
								continue;
							}
							bits[num] = 1 - this.ᜅ[num5];
							num2 = 31;
							continue;
						}
						case 4:
							if (this.ᜉ >= 32768U)
							{
								num2 = 6;
								continue;
							}
							num3 = this.ᜉ;
							num2 = 3;
							continue;
						case 5:
							goto IL_0423;
						case 6:
							bits[num] = this.ᜅ[num5];
							num2 = 28;
							continue;
						case 7:
							bits[num] = this.ᜅ[num5];
							this.ᜆ[num5] = MQDecoder.ᜁ[num6];
							num2 = 23;
							continue;
						case 8:
							num2 = 4;
							continue;
						case 9:
							return;
						case 10:
							goto IL_028D;
						case 11:
							goto IL_054D;
						case 12:
							if (this.ᜈ == 0U)
							{
								num2 = 15;
								continue;
							}
							goto IL_0423;
						case 13:
							goto IL_028D;
						case 14:
							if (MQDecoder.ᜃ[num6] == 1)
							{
								num2 = 25;
								continue;
							}
							goto IL_03F2;
						case 15:
							this.ᜁ();
							num2 = 5;
							continue;
						case 16:
							goto IL_02B2;
						case 17:
							goto IL_0217;
						case 18:
							if (num3 >= 32768U)
							{
								num2 = 29;
								continue;
							}
							goto IL_03CA;
						case 19:
							if (this.ᜈ == 0U)
							{
								num2 = 39;
								continue;
							}
							goto IL_054D;
						case 20:
							goto IL_01FA;
						case 21:
							if (this.ᜈ == 0U)
							{
								num2 = 40;
								continue;
							}
							goto IL_0245;
						case 22:
						{
							uint num4;
							num3 = num4;
							bits[num] = this.ᜅ[num5];
							this.ᜆ[num5] = MQDecoder.ᜁ[num6];
							num2 = 19;
							continue;
						}
						case 23:
							if (this.ᜈ == 0U)
							{
								num2 = 2;
								continue;
							}
							goto IL_0217;
						case 24:
						{
							uint num4;
							if (num3 < num4)
							{
								num2 = 22;
								continue;
							}
							num3 = num4;
							bits[num] = 1 - this.ᜅ[num5];
							num2 = 14;
							continue;
						}
						case 25:
							this.ᜅ[num5] = 1 - this.ᜅ[num5];
							num2 = 0;
							continue;
						case 26:
							this.ᜅ[num5] = 1 - this.ᜅ[num5];
							num2 = 33;
							continue;
						case 27:
							goto IL_01E7;
						case 28:
							goto IL_04C7;
						case 29:
							goto IL_01E7;
						case 30:
							if (this.ᜇ >> 16 < this.ᜉ)
							{
								num2 = 8;
								continue;
							}
							num3 = this.ᜉ;
							this.ᜇ -= num3 << 16;
							num2 = 24;
							continue;
						case 31:
							if (MQDecoder.ᜃ[num6] == 1)
							{
								num2 = 26;
								continue;
							}
							goto IL_049F;
						case 32:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01FA;
							default:
								if (false)
								{
								}
								goto IL_0245;
							}
							break;
						case 33:
							goto IL_049F;
						case 34:
							if (num3 >= 32768U)
							{
								num2 = 38;
								continue;
							}
							goto IL_02B2;
						case 35:
							goto IL_01FF;
						case 36:
						{
							if (num >= n)
							{
								num2 = 9;
								continue;
							}
							num5 = cX[num];
							num6 = this.ᜆ[num5];
							uint num4 = MQDecoder.ᜀ[num6];
							this.ᜉ -= num4;
							num2 = 30;
							continue;
						}
						case 37:
							goto IL_04C7;
						case 38:
							goto IL_01FF;
						case 39:
							this.ᜁ();
							num2 = 11;
							continue;
						case 40:
							this.ᜁ();
							num2 = 32;
							continue;
						}
						break;
						IL_01E7:
						this.ᜉ = num3;
						num2 = 20;
						continue;
						IL_01FF:
						this.ᜉ = num3;
						num2 = 37;
						continue;
						IL_0217:
						num3 <<= 1;
						this.ᜇ <<= 1;
						this.ᜈ -= 1U;
						num2 = 35;
						continue;
						IL_0245:
						num3 <<= 1;
						this.ᜇ <<= 1;
						this.ᜈ -= 1U;
						num2 = 18;
						continue;
						IL_028D:
						num2 = 36;
						continue;
						IL_02B2:
						num2 = 12;
						continue;
						IL_03CA:
						num2 = 21;
						continue;
						IL_03F2:
						this.ᜆ[num5] = MQDecoder.ᜂ[num6];
						num2 = 1;
						continue;
						IL_0423:
						num3 <<= 1;
						this.ᜇ <<= 1;
						this.ᜈ -= 1U;
						num2 = 34;
						continue;
						IL_049F:
						this.ᜆ[num5] = MQDecoder.ᜂ[num6];
						if (true)
						{
						}
						num2 = 16;
						continue;
						IL_04C7:
						num++;
						num2 = 13;
						continue;
						IL_01FA:
						goto IL_04C7;
						IL_054D:
						num3 <<= 1;
						this.ᜇ <<= 1;
						this.ᜈ -= 1U;
						num2 = 27;
					}
				}
				return;
			}
		}

		// Token: 0x060065CB RID: 26059 RVA: 0x0050F7E0 File Offset: 0x0050E7E0
		public int decodeSymbol(int context)
		{
			switch (0)
			{
			default:
			{
				int num4;
				for (;;)
				{
					int num = this.ᜆ[context];
					uint num2 = MQDecoder.ᜀ[num];
					this.ᜉ -= num2;
					int num3 = 8;
					for (;;)
					{
						uint num5;
						switch (num3)
						{
						case 0:
							if (this.ᜈ == 0U)
							{
								num3 = 16;
								continue;
							}
							goto IL_0499;
						case 1:
							num4 = this.ᜅ[context];
							num3 = 36;
							continue;
						case 2:
							goto IL_02A8;
						case 3:
							goto IL_041B;
						case 4:
							goto IL_0206;
						case 5:
							if (MQDecoder.ᜃ[num] == 1)
							{
								num3 = 13;
								continue;
							}
							goto IL_02CA;
						case 6:
							if (this.ᜈ == 0U)
							{
								num3 = 22;
								continue;
							}
							goto IL_0206;
						case 7:
							this.ᜅ[context] = 1 - this.ᜅ[context];
							num3 = 18;
							continue;
						case 8:
							if (this.ᜇ >> 16 < this.ᜉ)
							{
								num3 = 26;
								continue;
							}
							num5 = this.ᜉ;
							this.ᜇ -= num5 << 16;
							num3 = 21;
							continue;
						case 9:
							num5 = num2;
							num4 = this.ᜅ[context];
							this.ᜆ[context] = MQDecoder.ᜁ[num];
							num3 = 28;
							continue;
						case 10:
							return num4;
						case 11:
							this.ᜁ();
							num3 = 20;
							continue;
						case 12:
							goto IL_017F;
						case 13:
							this.ᜅ[context] = 1 - this.ᜅ[context];
							num3 = 27;
							continue;
						case 14:
							num4 = this.ᜅ[context];
							this.ᜆ[context] = MQDecoder.ᜁ[num];
							num3 = 31;
							continue;
						case 15:
							goto IL_024B;
						case 16:
							this.ᜁ();
							num3 = 17;
							continue;
						case 17:
							goto IL_0499;
						case 18:
							goto IL_03CD;
						case 19:
							if (MQDecoder.ᜃ[num] == 1)
							{
								num3 = 7;
								continue;
							}
							goto IL_03CD;
						case 20:
							goto IL_0263;
						case 21:
							if (num5 < num2)
							{
								num3 = 9;
								continue;
							}
							num5 = num2;
							num4 = 1 - this.ᜅ[context];
							num3 = 19;
							continue;
						case 22:
							this.ᜁ();
							num3 = 4;
							continue;
						case 23:
							if (num5 >= 32768U)
							{
								num3 = 30;
								continue;
							}
							goto IL_041B;
						case 24:
							if (num5 >= num2)
							{
								num3 = 14;
								continue;
							}
							num4 = 1 - this.ᜅ[context];
							num3 = 5;
							continue;
						case 25:
							return num4;
						case 26:
							num3 = 34;
							continue;
						case 27:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0252;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								goto IL_02CA;
							}
							break;
						case 28:
							if (this.ᜈ == 0U)
							{
								num3 = 35;
								continue;
							}
							goto IL_00FE;
						case 29:
							if (num5 >= 32768U)
							{
								num3 = 33;
								continue;
							}
							goto IL_017F;
						case 30:
							goto IL_024B;
						case 31:
							if (this.ᜈ == 0U)
							{
								num3 = 11;
								continue;
							}
							goto IL_0263;
						case 32:
							goto IL_00FE;
						case 33:
							goto IL_02A8;
						case 34:
							if (this.ᜉ >= 32768U)
							{
								num3 = 1;
								continue;
							}
							num5 = this.ᜉ;
							num3 = 24;
							continue;
						case 35:
							this.ᜁ();
							num3 = 32;
							continue;
						case 36:
							return num4;
						}
						break;
						IL_00FE:
						num5 <<= 1;
						this.ᜇ <<= 1;
						this.ᜈ -= 1U;
						num3 = 2;
						continue;
						IL_017F:
						num3 = 6;
						continue;
						IL_0206:
						num5 <<= 1;
						this.ᜇ <<= 1;
						this.ᜈ -= 1U;
						num3 = 29;
						continue;
						IL_0252:
						num3 = 10;
						continue;
						IL_024B:
						this.ᜉ = num5;
						goto IL_0252;
						IL_0263:
						num5 <<= 1;
						this.ᜇ <<= 1;
						this.ᜈ -= 1U;
						num3 = 15;
						continue;
						IL_02A8:
						this.ᜉ = num5;
						num3 = 25;
						continue;
						IL_02CA:
						this.ᜆ[context] = MQDecoder.ᜂ[num];
						num3 = 3;
						continue;
						IL_03CD:
						this.ᜆ[context] = MQDecoder.ᜂ[num];
						num3 = 12;
						continue;
						IL_041B:
						num3 = 0;
						continue;
						IL_0499:
						num5 <<= 1;
						this.ᜇ <<= 1;
						this.ᜈ -= 1U;
						num3 = 23;
					}
				}
				return num4;
			}
			}
		}

		// Token: 0x060065CC RID: 26060 RVA: 0x0050FCF4 File Offset: 0x0050ECF4
		public virtual bool checkPredTerm()
		{
			int num = 6;
			for (;;)
			{
				uint num2;
				switch (num)
				{
				case 0:
					goto IL_014A;
				case 1:
					if (this.ᜊ <= 143U)
					{
						num = 21;
						continue;
					}
					goto IL_0177;
				case 2:
					if (true)
					{
					}
					if (this.ᜈ == 0U)
					{
						num = 22;
						continue;
					}
					goto IL_0219;
				case 3:
					goto IL_0219;
				case 4:
					goto IL_02B1;
				case 5:
					if (this.ᜈ != 0U)
					{
						num = 4;
						continue;
					}
					goto IL_02B6;
				case 7:
					this.ᜊ = (uint)(this.ᜄ.read() & 255);
					num = 1;
					continue;
				case 8:
					num = 10;
					continue;
				case 9:
					return true;
				case 10:
					if (!this.ᜋ)
					{
						num = 7;
						continue;
					}
					goto IL_0177;
				case 11:
					return true;
				case 12:
					if (this.ᜈ == 1U)
					{
						num = 13;
						continue;
					}
					num = 24;
					continue;
				case 13:
					return false;
				case 14:
					if (!this.ᜋ)
					{
						num = 9;
						continue;
					}
					goto IL_02B6;
				case 15:
					if (!this.ᜋ)
					{
						num = 11;
						continue;
					}
					goto IL_0293;
				case 16:
					return true;
				case 17:
					if (this.ᜉ >= 32768U)
					{
						num = 20;
						continue;
					}
					goto IL_014A;
				case 18:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02B1;
					default:
						if (false)
						{
						}
						goto IL_0094;
					}
					break;
				case 19:
					num = 15;
					continue;
				case 20:
					return false;
				case 21:
					return true;
				case 22:
					this.ᜁ();
					num = 3;
					continue;
				case 23:
					if (this.ᜇ >> 16 < this.ᜉ)
					{
						num = 16;
						continue;
					}
					this.ᜇ -= this.ᜉ << 16;
					this.ᜉ = num2;
					num = 0;
					continue;
				case 24:
					if (this.ᜈ == 0U)
					{
						num = 8;
						continue;
					}
					goto IL_0094;
				}
				if (this.ᜊ != 255U)
				{
					num = 19;
					continue;
				}
				goto IL_0293;
				IL_0094:
				int num3 = (int)(this.ᜈ - 1U);
				num2 = 32768U >> num3;
				this.ᜉ -= num2;
				num = 23;
				continue;
				IL_014A:
				num = 2;
				continue;
				IL_0177:
				this.ᜈ = 8U;
				num = 18;
				continue;
				IL_0219:
				this.ᜉ <<= 1;
				this.ᜇ <<= 1;
				this.ᜈ -= 1U;
				num = 17;
				continue;
				IL_0293:
				num = 5;
				continue;
				IL_02B1:
				num = 14;
				continue;
				IL_02B6:
				num = 12;
			}
			return true;
		}

		// Token: 0x060065CD RID: 26061 RVA: 0x00510004 File Offset: 0x0050F004
		private void ᜁ()
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜊ = (uint)(this.ᜄ.read() & 255);
					num = 5;
					continue;
				case 1:
					goto IL_0130;
				case 2:
					if (this.ᜊ == 255U)
					{
						num = 0;
						continue;
					}
					goto IL_00B9;
				case 4:
					if (true)
					{
					}
					num = 2;
					continue;
				case 5:
					if (this.ᜊ > 143U)
					{
						num = 1;
						continue;
					}
					goto IL_0045;
				}
				if (this.ᜋ)
				{
					goto IL_0135;
				}
				num = 4;
			}
			for (;;)
			{
				IL_0130:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_007F;
				}
			}
			IL_007F:
			if (false)
			{
			}
			this.ᜋ = true;
			this.ᜈ = 8U;
			return;
			IL_0045:
			this.ᜇ += 65024U - (this.ᜊ << 9);
			this.ᜈ = 7U;
			return;
			IL_00B9:
			this.ᜊ = (uint)(this.ᜄ.read() & 255);
			this.ᜇ += 65280U - (this.ᜊ << 8);
			this.ᜈ = 8U;
			return;
			IL_0135:
			this.ᜈ = 8U;
		}

		// Token: 0x060065CE RID: 26062 RVA: 0x00510158 File Offset: 0x0050F158
		public void resetCtxt(int c)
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
			this.ᜆ[c] = this.ᜌ[c];
			this.ᜅ[c] = 0;
		}

		// Token: 0x060065CF RID: 26063 RVA: 0x005101AC File Offset: 0x0050F1AC
		public void resetCtxts()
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
			Array.Copy(this.ᜌ, 0, this.ᜆ, 0, this.ᜆ.Length);
			ArrayUtil.intArraySet(this.ᜅ, 0);
		}

		// Token: 0x060065D0 RID: 26064 RVA: 0x00510210 File Offset: 0x0050F210
		public void nextSegment(byte[] buf, int off, int len)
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
			this.ᜄ.setByteArray(buf, off, len);
			this.ᜀ();
		}

		// Token: 0x060065D1 RID: 26065 RVA: 0x00510260 File Offset: 0x0050F260
		private void ᜀ()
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
			this.ᜋ = false;
			this.ᜊ = (uint)(this.ᜄ.read() & 255);
			this.ᜇ = (this.ᜊ ^ 255U) << 16;
			this.ᜁ();
			this.ᜇ <<= 7;
			this.ᜈ -= 7U;
			this.ᜉ = 32768U;
		}

		// Token: 0x060065D2 RID: 26066 RVA: 0x005102FC File Offset: 0x0050F2FC
		// Note: this type is marked as 'beforefieldinit'.
		static MQDecoder()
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
			MQDecoder.ᜀ = new uint[]
			{
				22017U, 13313U, 6145U, 2753U, 1313U, 545U, 22017U, 21505U, 18433U, 14337U,
				12289U, 9217U, 7169U, 5633U, 22017U, 21505U, 20737U, 18433U, 14337U, 13313U,
				12289U, 10241U, 9217U, 8705U, 7169U, 6145U, 5633U, 5121U, 4609U, 4353U,
				2753U, 2497U, 2209U, 1313U, 1089U, 673U, 545U, 321U, 273U, 133U,
				73U, 37U, 21U, 9U, 5U, 1U, 22017U
			};
			MQDecoder.ᜁ = new int[]
			{
				1, 2, 3, 4, 5, 38, 7, 8, 9, 10,
				11, 12, 13, 29, 15, 16, 17, 18, 19, 20,
				21, 22, 23, 24, 25, 26, 27, 28, 29, 30,
				31, 32, 33, 34, 35, 36, 37, 38, 39, 40,
				41, 42, 43, 44, 45, 45, 46
			};
			MQDecoder.ᜂ = new int[]
			{
				1, 6, 9, 12, 29, 33, 6, 14, 14, 14,
				17, 18, 20, 21, 14, 14, 15, 16, 17, 18,
				19, 19, 20, 21, 22, 23, 24, 25, 26, 27,
				28, 29, 30, 31, 32, 33, 34, 35, 36, 37,
				38, 39, 40, 41, 42, 43, 46
			};
			MQDecoder.ᜃ = new int[]
			{
				1, 0, 0, 0, 0, 0, 1, 0, 0, 0,
				0, 0, 0, 0, 1, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 0, 0
			};
		}

		// Token: 0x04004BBA RID: 19386
		internal static readonly uint[] ᜀ;

		// Token: 0x04004BBB RID: 19387
		internal static readonly int[] ᜁ;

		// Token: 0x04004BBC RID: 19388
		internal static readonly int[] ᜂ;

		// Token: 0x04004BBD RID: 19389
		internal static readonly int[] ᜃ;

		// Token: 0x04004BBE RID: 19390
		private bool \u25D8\u0099\u0097\u00AE;

		// Token: 0x04004BBF RID: 19391
		internal ByteInputBuffer ᜄ;

		// Token: 0x04004BC0 RID: 19392
		internal int[] ᜅ;

		// Token: 0x04004BC1 RID: 19393
		private int \u25D9\u0083\u008B\u008D;

		// Token: 0x04004BC2 RID: 19394
		internal int[] ᜆ;

		// Token: 0x04004BC3 RID: 19395
		internal uint ᜇ;

		// Token: 0x04004BC4 RID: 19396
		internal uint ᜈ;

		// Token: 0x04004BC5 RID: 19397
		internal uint ᜉ;

		// Token: 0x04004BC6 RID: 19398
		private string[] \u2593\u00A0\u00AD\u0081;

		// Token: 0x04004BC7 RID: 19399
		internal uint ᜊ;

		// Token: 0x04004BC8 RID: 19400
		private bool[] \u25D8\u00AE\u00A7\u00B0;

		// Token: 0x04004BC9 RID: 19401
		private float \u2460\u00A4\u00AD\u0094;

		// Token: 0x04004BCA RID: 19402
		internal bool ᜋ;

		// Token: 0x04004BCB RID: 19403
		internal int[] ᜌ;
	}
}
