using System;
using System.Runtime.CompilerServices;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode
{
	// Token: 0x02000032 RID: 50
	public class CCITTFaxDecoder
	{
		// Token: 0x060001B1 RID: 433 RVA: 0x00066E18 File Offset: 0x00065E18
		public CCITTFaxDecoder(int fillOrder_0, int w_1, int h)
		{
			this.ᜍ = false;
			this.ᜏ = 0;
			this.\u1712 = 0;
			this.\u1713 = false;
			this.ᜎ = fillOrder_0;
			this.ᜌ = w_1;
			this.ᜉ = 0;
			this.ᜊ = 0;
			this.ᜐ = new int[w_1];
			this.ᜑ = new int[w_1];
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00066E7C File Offset: 0x00065E7C
		private bool ᜃ()
		{
			for (;;)
			{
				IL_0000:
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜉ != 0)
						{
							num = 1;
							continue;
						}
						return false;
					case 1:
						goto IL_008F;
					case 2:
						num = 0;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						}
						if (false)
						{
						}
						if (true)
						{
						}
						break;
					}
					if (!this.ᜍ)
					{
						return false;
					}
					num = 2;
				}
			}
			IL_008F:
			this.ᜊ++;
			this.ᜉ = 0;
			return true;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00066F1C File Offset: 0x00065F1C
		protected internal bool ConsumeEOL()
		{
			for (;;)
			{
				int num = this.ᜁ(12);
				if (num == 1)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002F;
				}
			}
			if (true)
			{
			}
			return true;
			IL_002F:
			if (false)
			{
			}
			this.ᜀ(12);
			return false;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00066F74 File Offset: 0x00065F74
		private int ᜂ()
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num3;
				for (;;)
				{
					IL_0080:
					int num2 = -1;
					num3 = 0;
					bool flag = false;
					int num4 = 6;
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
							switch (num4)
							{
							case 0:
							{
								int num5 = this.ᜁ(9);
								int num6 = (int)CCITTFaxDecoder.ᜇ[num5];
								int num7 = num6 & 1;
								int num8 = (int)(((uint)num6 >> 1) & 15U);
								num2 = (int)(((uint)num6 >> 5) & 2047U);
								num4 = 14;
								continue;
							}
							case 1:
								return num3;
							case 2:
							{
								int num7;
								if (num7 == 0)
								{
									num4 = 5;
									continue;
								}
								goto IL_01F3;
							}
							case 3:
								if (num2 == 100)
								{
									num4 = 0;
									continue;
								}
								num4 = 16;
								continue;
							case 4:
							{
								int num5 = this.ᜂ(2);
								int num6 = (int)CCITTFaxDecoder.ᜆ[num5];
								num2 = (int)(((uint)num6 >> 5) & 2047U);
								num3 += num2;
								int num8 = (int)(((uint)num6 >> 1) & 15U);
								this.ᜀ(2 - num8);
								flag = true;
								num4 = 8;
								continue;
							}
							case 5:
								flag = true;
								num4 = 15;
								continue;
							case 6:
								goto IL_01F3;
							case 7:
								goto IL_02BA;
							case 8:
								goto IL_01F3;
							case 9:
							{
								if (flag)
								{
									goto IL_0206;
								}
								int num5 = this.ᜂ(4);
								int num6 = (int)CCITTFaxDecoder.ᜅ[num5];
								int num7 = num6 & 1;
								int num8 = (int)(((uint)num6 >> 1) & 15U);
								num2 = (int)(((uint)num6 >> 5) & 2047U);
								num4 = 3;
								continue;
							}
							case 10:
								goto IL_01F3;
							case 11:
							{
								this.ᜀ(5);
								int num5 = this.ᜂ(4);
								int num6 = CCITTFaxDecoder.ᜄ[num5];
								int num8 = (int)(((uint)num6 >> 1) & 7U);
								num2 = (int)(((uint)num6 >> 4) & 4095U);
								num3 += num2;
								this.ᜀ(4 - num8);
								if (true)
								{
								}
								num4 = 10;
								continue;
							}
							case 12:
								goto IL_01F3;
							case 13:
							{
								int num8;
								if (num8 == 15)
								{
									num4 = 7;
									continue;
								}
								num3 += num2;
								this.ᜀ(9 - num8);
								num4 = 2;
								continue;
							}
							case 14:
							{
								int num8;
								if (num8 == 12)
								{
									num4 = 11;
									continue;
								}
								num4 = 13;
								continue;
							}
							case 15:
								goto IL_01F3;
							case 16:
							{
								if (num2 == 200)
								{
									num4 = 4;
									continue;
								}
								num3 += num2;
								int num8;
								this.ᜀ(4 - num8);
								flag = true;
								num4 = 12;
								continue;
							}
							}
							goto IL_0080;
							IL_01F3:
							num4 = 9;
							continue;
						}
						IL_0206:
						num4 = 1;
					}
				}
				return num3;
				IL_02BA:
				throw new Exception(PdfNamedAction.b("캊슌쎎놐\uf092杖\uf396ﲘ뮚\uea9c\uf09e펠잢薤슦잨좪슬\udaae\udfb0잲킴얶\udcb8\udfba鶼횾꿀\ue3c2蟄ꯆ\ua8c8\ua8caꛌ\uefceꏐꛒ믔淪", num));
			}
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00067244 File Offset: 0x00066244
		protected internal void DecodeNextScanline(byte[] buffer, int lineOffset, int bitOffset)
		{
			int num = 19;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2 = 0;
					int num3 = 0;
					int num4 = 0;
					bool flag = true;
					this.ᜏ = 0;
					int num5 = 6;
					for (;;)
					{
						switch (num5)
						{
						case 0:
							goto IL_02C6;
						case 1:
							goto IL_01E1;
						case 2:
							goto IL_0235;
						case 3:
						{
							if (true)
							{
							}
							int num6 = this.ᜁ(9);
							int num7 = (int)CCITTFaxDecoder.ᜇ[num6];
							num4 = num7 & 1;
							num2 = (int)(((uint)num7 >> 1) & 15U);
							num3 = (int)(((uint)num7 >> 5) & 2047U);
							num5 = 9;
							continue;
						}
						case 4:
							flag = false;
							this.ᜑ[this.ᜏ++] = bitOffset;
							num5 = 12;
							continue;
						case 5:
							if (num2 == 12)
							{
								num5 = 23;
								continue;
							}
							num5 = 13;
							continue;
						case 6:
							goto IL_02EA;
						case 7:
							if (bitOffset == this.ᜌ)
							{
								num5 = 18;
								continue;
							}
							goto IL_02C6;
						case 8:
							this.ᜃ();
							num5 = 2;
							continue;
						case 9:
							if (num2 == 12)
							{
								goto IL_0278;
							}
							num5 = 15;
							continue;
						case 10:
							num5 = 7;
							continue;
						case 11:
							if (num4 == 0)
							{
								num5 = 4;
								continue;
							}
							goto IL_039D;
						case 12:
							goto IL_039D;
						case 13:
							if (num2 == 0)
							{
								num5 = 1;
								continue;
							}
							num5 = 26;
							continue;
						case 14:
							goto IL_02C6;
						case 15:
							if (num2 == 15)
							{
								num5 = 16;
								continue;
							}
							this.ᜀ(buffer, lineOffset, bitOffset, num3);
							bitOffset += num3;
							this.ᜀ(9 - num2);
							num5 = 22;
							continue;
						case 16:
							goto IL_05B6;
						case 17:
							if (num3 == 200)
							{
								num5 = 33;
								continue;
							}
							this.ᜀ(buffer, lineOffset, bitOffset, num3);
							bitOffset += num3;
							this.ᜀ(4 - num2);
							flag = true;
							this.ᜑ[this.ᜏ++] = bitOffset;
							num5 = 14;
							continue;
						case 18:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0278;
							default:
								if (false)
								{
								}
								this.ᜃ();
								num5 = 32;
								continue;
							}
							break;
						case 19:
							if (bitOffset == this.ᜌ)
							{
								num5 = 8;
								continue;
							}
							goto IL_02EA;
						case 20:
							if (bitOffset >= this.ᜌ)
							{
								num5 = 29;
								continue;
							}
							goto IL_039D;
						case 21:
							goto IL_02C6;
						case 22:
							if (num4 == 0)
							{
								num5 = 28;
								continue;
							}
							goto IL_02C6;
						case 23:
						{
							int num8 = this.ᜂ(2);
							int num6 = ((num6 << 2) & 12) | num8;
							int num7 = CCITTFaxDecoder.ᜄ[num6];
							num2 = (int)(((uint)num7 >> 1) & 7U);
							num3 = (int)(((uint)num7 >> 4) & 4095U);
							bitOffset += num3;
							this.ᜀ(4 - num2);
							num5 = 36;
							continue;
						}
						case 24:
							num5 = 19;
							continue;
						case 25:
							goto IL_017A;
						case 26:
						{
							if (num2 == 15)
							{
								num5 = 25;
								continue;
							}
							int num7;
							num3 = (int)(((uint)num7 >> 5) & 2047U);
							bitOffset += num3;
							this.ᜀ(10 - num2);
							num5 = 11;
							continue;
						}
						case 27:
						{
							if (flag)
							{
								num5 = 24;
								continue;
							}
							int num6 = this.ᜂ(4);
							int num7 = (int)CCITTFaxDecoder.ᜅ[num6];
							num4 = num7 & 1;
							num2 = (int)(((uint)num7 >> 1) & 15U);
							num3 = (int)(((uint)num7 >> 5) & 2047U);
							num5 = 31;
							continue;
						}
						case 28:
							flag = true;
							this.ᜑ[this.ᜏ++] = bitOffset;
							num5 = 0;
							continue;
						case 29:
							goto IL_030E;
						case 30:
							goto IL_02C6;
						case 31:
							if (num3 == 100)
							{
								num5 = 3;
								continue;
							}
							num5 = 17;
							continue;
						case 32:
							goto IL_0441;
						case 33:
						{
							int num6 = this.ᜂ(2);
							int num7 = (int)CCITTFaxDecoder.ᜆ[num6];
							num3 = (int)(((uint)num7 >> 5) & 2047U);
							num2 = (int)(((uint)num7 >> 1) & 15U);
							this.ᜀ(buffer, lineOffset, bitOffset, num3);
							bitOffset += num3;
							this.ᜀ(2 - num2);
							flag = true;
							this.ᜑ[this.ᜏ++] = bitOffset;
							num5 = 30;
							continue;
						}
						case 34:
						{
							if (!flag)
							{
								num5 = 10;
								continue;
							}
							int num6 = this.ᜁ(10);
							int num7 = (int)CCITTFaxDecoder.ᜃ[num6];
							num4 = num7 & 1;
							num2 = (int)(((uint)num7 >> 1) & 15U);
							num5 = 5;
							continue;
						}
						case 35:
						{
							this.ᜀ(5);
							int num6 = this.ᜂ(4);
							int num7 = CCITTFaxDecoder.ᜄ[num6];
							num2 = (int)(((uint)num7 >> 1) & 7U);
							num3 = (int)(((uint)num7 >> 4) & 4095U);
							this.ᜀ(buffer, lineOffset, bitOffset, num3);
							bitOffset += num3;
							this.ᜀ(4 - num2);
							num5 = 21;
							continue;
						}
						case 36:
							goto IL_039D;
						}
						break;
						IL_0278:
						num5 = 35;
						continue;
						IL_02C6:
						num5 = 27;
						continue;
						IL_02EA:
						num5 = 20;
						continue;
						IL_039D:
						num5 = 34;
					}
				}
				IL_017A:
				this.ᜀ(10);
				return;
				IL_01E1:
				throw new Exception(PdfNamedAction.b("\ud890ﶒ\ue394\uf696\uf598\uf29a列뾞슠첢솤슦覨캪쎬첮\udeb0욲\udbb4쎶\udcb8즺\ud8bc\udbbe\uefc0", num));
				IL_0235:
				IL_030E:
				IL_0441:
				goto IL_05BB;
				IL_05B6:
				this.ᜀ(9);
				return;
				IL_05BB:
				this.ᜑ[this.ᜏ++] = bitOffset;
				return;
			}
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00067828 File Offset: 0x00066828
		public void DecodeT41D(byte[] buffer, byte[] compData, int startX, int height)
		{
			for (;;)
			{
				this.ᜋ = compData;
				int num = (this.ᜌ + 7) / 8;
				this.ᜉ = 0;
				this.ᜊ = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 3;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (num3 >= height)
						{
							num4 = 2;
							continue;
						}
						this.ConsumeEOL();
						this.DecodeNextScanline(buffer, num2, startX);
						num2 += num;
						num3++;
						if (true)
						{
						}
						num4 = 1;
						continue;
					case 1:
						goto IL_0046;
					case 2:
						goto IL_0065;
					case 3:
						goto IL_0046;
					}
					break;
					IL_0046:
					num4 = 0;
				}
			}
			for (;;)
			{
				IL_0065:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00AA;
				}
			}
			IL_00AA:
			if (false)
			{
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x000678E8 File Offset: 0x000668E8
		public void DecodeT42D(byte[] buffer, byte[] compData, int startX, int height)
		{
			int num = 18;
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜋ = compData;
					int num2 = (this.ᜌ + 7) / 8;
					this.ᜉ = 0;
					this.ᜊ = 0;
					int[] array = new int[2];
					int num3 = 0;
					int num4 = 11;
					for (;;)
					{
						int num7;
						int num8;
						int num10;
						bool flag;
						int num12;
						int num14;
						switch (num4)
						{
						case 0:
						{
							if (this.ᜀ(false) == 0)
							{
								num4 = 25;
								continue;
							}
							int num5;
							this.DecodeNextScanline(buffer, num5, startX);
							num4 = 17;
							continue;
						}
						case 1:
							goto IL_03C7;
						case 2:
							goto IL_011F;
						case 3:
						{
							int num6;
							if (num6 <= 8)
							{
								num4 = 14;
								continue;
							}
							goto IL_04FB;
						}
						case 4:
							goto IL_02EA;
						case 5:
							this.ᜀ(7 - num7);
							num4 = 23;
							continue;
						case 6:
						{
							int num6;
							if (num6 == 0)
							{
								num4 = 8;
								continue;
							}
							num4 = 22;
							continue;
						}
						case 7:
							goto IL_03C7;
						case 8:
							num4 = 28;
							continue;
						case 9:
							goto IL_020C;
						case 10:
							this.ᜑ[num3++] = num8;
							this.ᜏ = num3;
							num4 = 9;
							continue;
						case 11:
						{
							IL_00DA:
							if (this.ᜀ(true) != 1)
							{
								num4 = 27;
								continue;
							}
							int num5 = 0;
							this.DecodeNextScanline(buffer, num5, startX);
							num5 += num2;
							int num9 = 1;
							num4 = 4;
							continue;
						}
						case 12:
						{
							if (num8 >= this.ᜌ)
							{
								num4 = 10;
								continue;
							}
							this.ᜀ(num10, flag, array);
							int num11 = array[0];
							num12 = array[1];
							int num13 = this.ᜂ(7);
							num13 = (int)(CCITTFaxDecoder.ᜈ[num13] & byte.MaxValue);
							int num6 = (int)((uint)(num13 & 120) >> 3);
							num7 = num13 & 7;
							num4 = 6;
							continue;
						}
						case 13:
							return;
						case 14:
						{
							int num6;
							int num11;
							num14 = num11 + (num6 - 5);
							this.ᜑ[num3++] = num14;
							num4 = 21;
							continue;
						}
						case 15:
							goto IL_03C7;
						case 16:
							goto IL_03C7;
						case 17:
							goto IL_020C;
						case 18:
							goto IL_03A6;
						case 19:
							goto IL_011F;
						case 20:
						{
							int num9;
							if (num9 >= height)
							{
								num4 = 13;
								continue;
							}
							num4 = 0;
							continue;
						}
						case 21:
							if (!flag)
							{
								num4 = 26;
								continue;
							}
							goto IL_00F8;
						case 22:
						{
							int num6;
							if (num6 == 1)
							{
								num4 = 5;
								continue;
							}
							num4 = 3;
							continue;
						}
						case 23:
						{
							if (flag)
							{
								num4 = 31;
								continue;
							}
							int num15 = this.ᜂ();
							int num5;
							this.ᜀ(buffer, num5, num8, num15);
							num8 += num15;
							this.ᜑ[num3++] = num8;
							num15 = this.ᜁ();
							num8 += num15;
							this.ᜑ[num3++] = num8;
							num4 = 2;
							continue;
						}
						case 24:
							goto IL_02EA;
						case 25:
						{
							int[] array2 = this.ᜐ;
							this.ᜐ = this.ᜑ;
							this.ᜑ = array2;
							num3 = 0;
							num10 = -1;
							flag = true;
							num8 = startX;
							this.\u1712 = 0;
							num4 = 1;
							continue;
						}
						case 26:
						{
							int num5;
							this.ᜀ(buffer, num5, num8, num14 - num8);
							num4 = 30;
							continue;
						}
						case 27:
							goto IL_00F3;
						case 28:
							if (!flag)
							{
								num4 = 29;
								continue;
							}
							goto IL_03A6;
						case 29:
						{
							int num5;
							this.ᜀ(buffer, num5, num8, num12 - num8);
							num4 = 18;
							continue;
						}
						case 30:
							if (true)
							{
							}
							goto IL_00F8;
						case 31:
						{
							int num15 = this.ᜁ();
							num8 += num15;
							this.ᜑ[num3++] = num8;
							num15 = this.ᜂ();
							int num5;
							this.ᜀ(buffer, num5, num8, num15);
							num8 += num15;
							this.ᜑ[num3++] = num8;
							num4 = 19;
							continue;
						}
						}
						break;
						IL_00F8:
						num10 = (num8 = num14);
						flag = !flag;
						this.ᜀ(7 - num7);
						num4 = 7;
						continue;
						IL_011F:
						num10 = num8;
						num4 = 15;
						continue;
						IL_02EA:
						num4 = 20;
						continue;
						IL_03A6:
						num10 = (num8 = num12);
						this.ᜀ(7 - num7);
						num4 = 16;
						continue;
						IL_03C7:
						num4 = 12;
						continue;
						IL_020C:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00DA;
						default:
						{
							if (false)
							{
							}
							int num5;
							num5 += num2;
							int num9;
							num9++;
							num4 = 24;
							break;
						}
						}
					}
				}
				IL_00F3:
				throw new Exception(PdfNamedAction.b("횏ﮑ\ue693\ue595\uec97몙\uef9bﶝ솟첡좣쾥욧쾩貫쎭얯솱삳隵\udab7\udfb9鲻辽蒿\ue2c1ꇃ\ua8c5ꯇꗉ\ua8cbꯍ듏ﳑ", num));
				IL_04FB:
				throw new Exception(PdfNamedAction.b("\ud98fﲑ\ue293\uf795\uf497\uf399\uf89b뺝쎟춡삣쎥袧쾩슫춭\udfaf잱\udab3습\uddb7좹\ud9bb\udabd\ue0bf뗁곃꿅\ua4c7꿉\ueccb\uaacd뗏뇑믓닕뇗듙믛ﻝ틟ꛡ쓣臥髧藩駫黭탯쇱퓳闵韷韹賻賽旿焁眃挅氇⨉栋漍搏猑㨓", num));
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00067E04 File Offset: 0x00066E04
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void DecodeT6(byte[] buffer, byte[] compData, int startX, int height)
		{
			int num = 8;
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜋ = compData;
					int num2 = (this.ᜌ + 7) / 8;
					this.ᜉ = 0;
					this.ᜊ = 0;
					int[] array = new int[2];
					int[] array2 = this.ᜑ;
					this.ᜏ = 0;
					array2[this.ᜏ++] = this.ᜌ;
					array2[this.ᜏ++] = this.ᜌ;
					int num3 = 0;
					int num4 = 0;
					int num5 = 65;
					for (;;)
					{
						int num6;
						int num7;
						bool flag;
						int num8;
						int num9;
						int num10;
						bool flag2;
						int num12;
						int num13;
						int num14;
						switch (num5)
						{
						case 0:
							goto IL_06B5;
						case 1:
							if (num6 > this.ᜌ - num7)
							{
								num5 = 76;
								continue;
							}
							goto IL_0407;
						case 2:
							goto IL_02AF;
						case 3:
							goto IL_06FF;
						case 4:
							goto IL_0A2B;
						case 5:
							goto IL_06FF;
						case 6:
							if (!flag)
							{
								num5 = 63;
								continue;
							}
							goto IL_025F;
						case 7:
						{
							if (num4 >= height)
							{
								num5 = 66;
								continue;
							}
							num8 = -1;
							flag = true;
							int[] array3 = this.ᜐ;
							this.ᜐ = this.ᜑ;
							array2 = (this.ᜑ = array3);
							num9 = 0;
							num7 = startX;
							this.\u1712 = 0;
							num5 = 20;
							continue;
						}
						case 8:
							num10 -= 6;
							num5 = 18;
							continue;
						case 9:
							if (num10 == 5)
							{
								num5 = 75;
								continue;
							}
							num7 += num10;
							array2[num9++] = num7;
							this.ᜀ(buffer, num3, num7, 1);
							num7++;
							flag = false;
							num5 = 45;
							continue;
						case 10:
							goto IL_02AF;
						case 11:
							if (this.ᜂ(3) != 7)
							{
								num5 = 57;
								continue;
							}
							num10 = 0;
							flag2 = false;
							num5 = 79;
							continue;
						case 12:
							if (flag)
							{
								num5 = 26;
								continue;
							}
							num6 = this.ᜂ();
							num5 = 1;
							continue;
						case 13:
						{
							int num11;
							if (num11 == 11)
							{
								num5 = 78;
								continue;
							}
							this.ᜀ(7 - num12);
							num7 = this.ᜌ;
							if (true)
							{
							}
							num5 = 38;
							continue;
						}
						case 14:
							if (num13 > this.ᜌ)
							{
								num5 = 47;
								continue;
							}
							goto IL_074B;
						case 15:
							array2[num9++] = num7;
							num5 = 74;
							continue;
						case 16:
							goto IL_02AF;
						case 17:
							goto IL_08A3;
						case 18:
							if (!flag)
							{
								num5 = 29;
								continue;
							}
							goto IL_0A04;
						case 19:
							goto IL_04FA;
						case 20:
							goto IL_02AF;
						case 21:
							goto IL_09E1;
						case 22:
							goto IL_05EC;
						case 23:
							if (num14 > this.ᜌ)
							{
								num5 = 60;
								continue;
							}
							goto IL_06DF;
						case 24:
							if (num10 > 0)
							{
								num5 = 4;
								continue;
							}
							goto IL_04FA;
						case 25:
						{
							int num11;
							if (num11 == 1)
							{
								num5 = 58;
								continue;
							}
							num5 = 31;
							continue;
						}
						case 26:
							num6 = this.ᜁ();
							num7 += num6;
							array2[num9++] = num7;
							num6 = this.ᜂ();
							num5 = 56;
							continue;
						case 27:
							goto IL_02AF;
						case 28:
							goto IL_074B;
						case 29:
							num5 = 35;
							continue;
						case 30:
							goto IL_027A;
						case 31:
						{
							int num11;
							if (num11 <= 8)
							{
								num5 = 32;
								continue;
							}
							num5 = 13;
							continue;
						}
						case 32:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0A2B;
							default:
							{
								if (false)
								{
								}
								int num11;
								int num15;
								num14 = num15 + (num11 - 5);
								array2[num9++] = num14;
								num5 = 62;
								continue;
							}
							}
							break;
						case 33:
							num5 = 14;
							continue;
						case 34:
							this.ᜃ();
							num5 = 46;
							continue;
						case 35:
							if (num10 > 0)
							{
								num5 = 49;
								continue;
							}
							goto IL_0A04;
						case 36:
						{
							if (num7 >= this.ᜌ)
							{
								num5 = 34;
								continue;
							}
							this.ᜀ(num8, flag, array);
							int num15 = array[0];
							num13 = array[1];
							int num16 = this.ᜂ(7);
							num16 = (int)(CCITTFaxDecoder.ᜈ[num16] & byte.MaxValue);
							int num11 = (int)((uint)(num16 & 120) >> 3);
							num12 = num16 & 7;
							num5 = 61;
							continue;
						}
						case 37:
							num6 = this.ᜌ - num7;
							num5 = 53;
							continue;
						case 38:
							goto IL_02AF;
						case 39:
							goto IL_0727;
						case 40:
							if (this.ᜂ(1) == 1)
							{
								num5 = 80;
								continue;
							}
							num10++;
							num5 = 0;
							continue;
						case 41:
							num5 = 71;
							continue;
						case 42:
							if (num10 > 5)
							{
								num5 = 8;
								continue;
							}
							goto IL_047E;
						case 43:
							num5 = 2;
							continue;
						case 44:
							goto IL_047E;
						case 45:
							goto IL_0727;
						case 46:
							if (num9 <= this.ᜌ)
							{
								num5 = 69;
								continue;
							}
							goto IL_0328;
						case 47:
							num13 = this.ᜌ;
							num5 = 28;
							continue;
						case 48:
							goto IL_06DF;
						case 49:
							array2[num9++] = num7;
							num5 = 70;
							continue;
						case 50:
							goto IL_04AD;
						case 51:
							if (this.ᜂ(1) == 0)
							{
								num5 = 41;
								continue;
							}
							num5 = 54;
							continue;
						case 52:
							if (flag2)
							{
								num5 = 43;
								continue;
							}
							goto IL_06B5;
						case 53:
							goto IL_022E;
						case 54:
							if (flag)
							{
								num5 = 72;
								continue;
							}
							goto IL_08A3;
						case 55:
							if (!flag)
							{
								num5 = 33;
								continue;
							}
							goto IL_027A;
						case 56:
							if (num6 > this.ᜌ - num7)
							{
								num5 = 37;
								continue;
							}
							goto IL_022E;
						case 57:
							goto IL_0372;
						case 58:
							this.ᜀ(7 - num12);
							num5 = 12;
							continue;
						case 59:
							goto IL_05EC;
						case 60:
							num14 = this.ᜌ;
							num5 = 48;
							continue;
						case 61:
						{
							int num11;
							if (num11 == 0)
							{
								num5 = 77;
								continue;
							}
							num5 = 25;
							continue;
						}
						case 62:
							if (!flag)
							{
								num5 = 73;
								continue;
							}
							goto IL_04AD;
						case 63:
							array2[num9++] = num7;
							num5 = 67;
							continue;
						case 64:
							goto IL_0328;
						case 65:
							goto IL_09E1;
						case 66:
							return;
						case 67:
							goto IL_025F;
						case 68:
							goto IL_0407;
						case 69:
							array2[num9++] = num7;
							num5 = 64;
							continue;
						case 70:
							goto IL_0A04;
						case 71:
							if (!flag)
							{
								num5 = 15;
								continue;
							}
							goto IL_029B;
						case 72:
							array2[num9++] = num7;
							num5 = 17;
							continue;
						case 73:
							num5 = 23;
							continue;
						case 74:
							goto IL_029B;
						case 75:
							num5 = 6;
							continue;
						case 76:
							num6 = this.ᜌ - num7;
							num5 = 68;
							continue;
						case 77:
							num5 = 55;
							continue;
						case 78:
							num5 = 11;
							continue;
						case 79:
							goto IL_0727;
						case 80:
							num5 = 42;
							continue;
						}
						break;
						IL_022E:
						this.ᜀ(buffer, num3, num7, num6);
						num7 += num6;
						array2[num9++] = num7;
						num5 = 59;
						continue;
						IL_025F:
						num7 += num10;
						flag = true;
						num5 = 39;
						continue;
						IL_027A:
						num8 = (num7 = num13);
						this.ᜀ(7 - num12);
						num5 = 10;
						continue;
						IL_029B:
						flag = true;
						num5 = 5;
						continue;
						IL_02AF:
						num5 = 36;
						continue;
						IL_0328:
						this.ᜏ = num9;
						num3 += num2;
						num4++;
						num5 = 21;
						continue;
						IL_0407:
						this.ᜀ(buffer, num3, num7, num6);
						num7 += num6;
						array2[num9++] = num7;
						num6 = this.ᜁ();
						num7 += num6;
						array2[num9++] = num7;
						num5 = 22;
						continue;
						IL_047E:
						num5 = 9;
						continue;
						IL_04AD:
						num8 = (num7 = num14);
						flag = !flag;
						this.ᜀ(7 - num12);
						num5 = 16;
						continue;
						IL_04FA:
						num5 = 51;
						continue;
						IL_05EC:
						num8 = num7;
						num5 = 27;
						continue;
						IL_06B5:
						num5 = 40;
						continue;
						IL_06DF:
						this.ᜀ(buffer, num3, num7, num14 - num7);
						num5 = 50;
						continue;
						IL_06FF:
						flag2 = true;
						num5 = 44;
						continue;
						IL_0727:
						num5 = 52;
						continue;
						IL_074B:
						this.ᜀ(buffer, num3, num7, num13 - num7);
						num5 = 30;
						continue;
						IL_08A3:
						flag = false;
						num5 = 3;
						continue;
						IL_09E1:
						num5 = 7;
						continue;
						IL_0A04:
						num7 += num10;
						num5 = 24;
						continue;
						IL_0A2B:
						flag = true;
						num5 = 19;
					}
				}
				IL_0372:
				throw new Exception(PdfNamedAction.b("쾅\ue687ﲉ\ued8b\ue28d憐\uf691뒓\uf595\uf797ﺙ鍊뺝얟첡잣즥\udda7쒩\ud8ab쮭슯ힱ킳隵쾷특햻튽ꖿ\ue2c1ꃃꏅꯇꗉ\ua8cbꟍ뻏뗑\uf4d3\ue4d5鳗龎믛곝迟韡铣웥\udce7쫩迫臭鷯英蛳鏵请觹駻髽\u20ff昁攃爅椇␉", num));
			}
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00068844 File Offset: 0x00067844
		private int ᜁ()
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0082:
					goto IL_0197;
				default:
					if (false)
					{
					}
					goto IL_0070;
				}
				int num2;
				bool flag;
				int num9;
				for (;;)
				{
					IL_0035:
					switch (num2)
					{
					case 0:
						goto IL_0082;
					case 1:
						goto IL_013B;
					case 2:
					{
						if (!flag)
						{
							num2 = 12;
							continue;
						}
						if (true)
						{
						}
						int num3 = this.ᜁ(10);
						int num4 = (int)CCITTFaxDecoder.ᜃ[num3];
						int num5 = num4 & 1;
						int num6 = (int)(((uint)num4 >> 1) & 15U);
						num2 = 4;
						continue;
					}
					case 3:
						flag = false;
						num2 = 1;
						continue;
					case 4:
					{
						int num6;
						if (num6 == 12)
						{
							num2 = 7;
							continue;
						}
						num2 = 11;
						continue;
					}
					case 5:
					{
						int num5;
						if (num5 == 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_0197;
					}
					case 6:
						goto IL_012A;
					case 7:
					{
						int num7 = this.ᜂ(2);
						int num3 = ((num3 << 2) & 12) | num7;
						int num4 = CCITTFaxDecoder.ᜄ[num3];
						int num6 = (int)(((uint)num4 >> 1) & 7U);
						int num8 = (int)(((uint)num4 >> 4) & 4095U);
						num9 += num8;
						this.ᜀ(4 - num6);
						num2 = 6;
						continue;
					}
					case 8:
					{
						int num6;
						if (num6 == 15)
						{
							num2 = 10;
							continue;
						}
						int num4;
						int num8 = (int)(((uint)num4 >> 5) & 2047U);
						num9 += num8;
						this.ᜀ(10 - num6);
						num2 = 5;
						continue;
					}
					case 9:
						goto IL_01F4;
					case 10:
						goto IL_00DD;
					case 11:
					{
						int num6;
						if (num6 == 0)
						{
							num2 = 9;
							continue;
						}
						num2 = 8;
						continue;
					}
					case 12:
						return num9;
					}
					goto IL_0070;
				}
				IL_00DD:
				throw new Exception(PdfNamedAction.b("좌삎\udd90뎒\uf694\uf896ﶘﺚ붜\ue89e캠톢솤螦첨얪캬삮쒰\uddb2솴튶쮸\udeba\ud9bc龾\ua8c0귂\ue5c4郆ꇈꋊ만\uaace\uf1d0ꇒꃔ맖\uf7d8", num));
				IL_012A:
				IL_013B:
				goto IL_0197;
				IL_01F4:
				throw new Exception(PdfNamedAction.b("쒌\ue18e\ue790\uf292璉ﺖﶘ뮚ﺜ\uf09e얠욢薤슦잨좪슬\udaae\udfb0잲킴얶\udcb8\udfba鎼", num));
				IL_0070:
				num9 = 0;
				flag = true;
				num2 = 0;
				goto IL_0035;
				IL_0197:
				num2 = 2;
				goto IL_0035;
			}
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00068A4C File Offset: 0x00067A4C
		private void ᜀ(int A_0, bool A_1, int[] A_2)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int[] array = this.ᜐ;
					int num = this.ᜏ;
					int num2 = 11;
					for (;;)
					{
						int num3;
						int num4;
						int num5;
						switch (num2)
						{
						case 0:
							num3 &= -2;
							num2 = 8;
							continue;
						case 1:
							num4 = 0;
							goto IL_00B2;
						case 2:
							goto IL_0103;
						case 3:
						{
							if (num5 >= num)
							{
								num2 = 14;
								continue;
							}
							int num6 = array[num5];
							num2 = 7;
							continue;
						}
						case 4:
							if (A_1)
							{
								num2 = 0;
								continue;
							}
							num3 |= 1;
							num2 = 17;
							continue;
						case 5:
							if (num5 + 1 < num)
							{
								num2 = 6;
								continue;
							}
							return;
						case 6:
							A_2[1] = array[num5 + 1];
							num2 = 12;
							continue;
						case 7:
						{
							int num6;
							if (num6 > A_0)
							{
								num2 = 13;
								continue;
							}
							num5 += 2;
							num2 = 9;
							continue;
						}
						case 8:
							goto IL_0152;
						case 9:
							goto IL_0103;
						case 10:
							num2 = 1;
							continue;
						case 11:
							if (this.\u1712 <= 0)
							{
								num2 = 10;
								continue;
							}
							num2 = 15;
							continue;
						case 12:
							return;
						case 13:
						{
							this.\u1712 = num5;
							int num6;
							A_2[0] = num6;
							num2 = 16;
							continue;
						}
						case 14:
							goto IL_01C3;
						case 15:
							num4 = this.\u1712 - 1;
							goto IL_00B2;
						case 16:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00B3;
							default:
								if (false)
								{
								}
								goto IL_01C3;
							}
							break;
						case 17:
							goto IL_0152;
						}
						break;
						IL_00B3:
						if (true)
						{
						}
						num2 = 4;
						continue;
						IL_00B2:
						num3 = num4;
						goto IL_00B3;
						IL_0103:
						num2 = 3;
						continue;
						IL_0152:
						num5 = num3;
						num2 = 2;
						continue;
						IL_01C3:
						num2 = 5;
					}
				}
				return;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00068C40 File Offset: 0x00067C40
		// (set) Token: 0x060001BC RID: 444 RVA: 0x00068C84 File Offset: 0x00067C84
		public bool HasAlign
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
				return this.ᜍ;
			}
			set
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
				this.ᜍ = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00068CC8 File Offset: 0x00067CC8
		// (set) Token: 0x060001BE RID: 446 RVA: 0x00068D0C File Offset: 0x00067D0C
		public bool FillBits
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
				return this.\u1713;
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
				this.\u1713 = value;
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00068D50 File Offset: 0x00067D50
		private int ᜂ(int A_0)
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				int num5;
				for (;;)
				{
					int num2 = this.ᜋ.Length - 1;
					int num3 = this.ᜊ;
					int num4 = 17;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							if (this.ᜉ == 8)
							{
								goto IL_0284;
							}
							return num5;
						case 1:
							goto IL_009D;
						case 2:
							goto IL_009D;
						case 3:
							return num5;
						case 4:
							goto IL_016B;
						case 5:
							goto IL_009D;
						case 6:
						{
							int num6;
							int num7;
							int num8;
							num5 = (int)((uint)(num6 & CCITTFaxDecoder.ᜀ[num7]) >> num8);
							this.ᜉ += A_0;
							num4 = 0;
							continue;
						}
						case 7:
							this.ᜉ = 0;
							this.ᜊ++;
							num4 = 4;
							continue;
						case 8:
						{
							int num8;
							if (num8 >= 0)
							{
								num4 = 6;
								continue;
							}
							int num6;
							int num7;
							num5 = (num6 & CCITTFaxDecoder.ᜀ[num7]) << -num8;
							int num10;
							int num11;
							int num9 = (int)((uint)(num10 & CCITTFaxDecoder.ᜁ[num11]) >> 8 - num11);
							num5 |= num9;
							this.ᜊ++;
							this.ᜉ = num11;
							num4 = 3;
							continue;
						}
						case 9:
						{
							if (num3 == num2)
							{
								num4 = 11;
								continue;
							}
							int num10 = CCITTFaxDecoder.ᜂ[(int)(this.ᜋ[num3 + 1] & byte.MaxValue)];
							if (true)
							{
							}
							num4 = 2;
							continue;
						}
						case 10:
						{
							if (num3 == num2)
							{
								num4 = 12;
								continue;
							}
							int num10 = (int)this.ᜋ[num3 + 1];
							num4 = 1;
							continue;
						}
						case 11:
						{
							int num10 = 0;
							num4 = 5;
							continue;
						}
						case 12:
						{
							int num10 = 0;
							num4 = 14;
							continue;
						}
						case 13:
						{
							int num6 = CCITTFaxDecoder.ᜂ[(int)(this.ᜋ[num3] & byte.MaxValue)];
							num4 = 9;
							continue;
						}
						case 14:
							goto IL_009D;
						case 15:
						{
							int num6 = (int)this.ᜋ[num3];
							num4 = 10;
							continue;
						}
						case 16:
							if (this.ᜎ == 2)
							{
								num4 = 13;
								continue;
							}
							goto IL_0183;
						case 17:
							if (this.ᜎ == 1)
							{
								num4 = 15;
								continue;
							}
							num4 = 16;
							continue;
						}
						break;
						IL_009D:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0284:
							num4 = 7;
							break;
						default:
						{
							if (false)
							{
							}
							int num7 = 8 - this.ᜉ;
							int num11 = A_0 - num7;
							int num8 = num7 - A_0;
							num4 = 8;
							break;
						}
						}
					}
				}
				IL_016B:
				return num5;
				IL_0183:
				throw new Exception(PdfNamedAction.b("\uf386\ue888\uec8a권\ue28e\ue490\ue092\ue194랖ﮘﺚ붜爵좠힢춤슦\udba8讪鲬辮\udeb0솲閴薶鞸", num));
			}
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00069030 File Offset: 0x00068030
		private int ᜁ(int A_0)
		{
			int num = 6;
			int num10;
			int num13;
			for (;;)
			{
				IL_0009:
				switch (0)
				{
				default:
					for (;;)
					{
						int num2 = this.ᜋ.Length - 1;
						int num3 = this.ᜊ;
						int num4 = 4;
						for (;;)
						{
							int num5;
							int num7;
							int num8;
							int num9;
							switch (num4)
							{
							case 0:
							{
								if (num3 + 1 == num2)
								{
									num4 = 24;
									continue;
								}
								num5 = CCITTFaxDecoder.ᜂ[(int)(this.ᜋ[num3 + 1] & byte.MaxValue)];
								int num6 = CCITTFaxDecoder.ᜂ[(int)(this.ᜋ[num3 + 2] & byte.MaxValue)];
								num4 = 25;
								continue;
							}
							case 1:
								if (num7 > 8)
								{
									num4 = 16;
									continue;
								}
								goto IL_038B;
							case 2:
								goto IL_01D5;
							case 3:
								goto IL_018D;
							case 4:
								if (this.ᜎ == 1)
								{
									num4 = 12;
									continue;
								}
								num4 = 18;
								continue;
							case 5:
							{
								num5 = 0;
								int num6 = 0;
								num4 = 14;
								continue;
							}
							case 6:
								goto IL_01D5;
							case 7:
								if (num8 != 0)
								{
									num4 = 13;
									continue;
								}
								num4 = 8;
								continue;
							case 8:
								if (num7 == 8)
								{
									num4 = 11;
									continue;
								}
								this.ᜉ = num7;
								num4 = 9;
								continue;
							case 9:
								goto IL_02C5;
							case 10:
							{
								if (num3 + 1 == num2)
								{
									num4 = 19;
									continue;
								}
								num5 = (int)this.ᜋ[num3 + 1];
								int num6 = (int)this.ᜋ[num3 + 2];
								num4 = 6;
								continue;
							}
							case 11:
								this.ᜉ = 0;
								this.ᜊ++;
								num4 = 21;
								continue;
							case 12:
								num9 = (int)this.ᜋ[num3];
								num4 = 23;
								continue;
							case 13:
							{
								num10 <<= num8;
								int num6;
								int num11 = (int)((uint)(num6 & CCITTFaxDecoder.ᜁ[num8]) >> 8 - num8);
								num10 |= num11;
								this.ᜊ++;
								this.ᜉ = num8;
								num4 = 3;
								continue;
							}
							case 14:
								goto IL_01D5;
							case 15:
								goto IL_038B;
							case 16:
								num8 = num7 - 8;
								num7 = 8;
								num4 = 15;
								continue;
							case 17:
								goto IL_01D5;
							case 18:
								if (this.ᜎ == 2)
								{
									num4 = 20;
									continue;
								}
								goto IL_03E8;
							case 19:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0009;
								default:
								{
									if (false)
									{
									}
									num5 = (int)this.ᜋ[num3 + 1];
									int num6 = 0;
									num4 = 22;
									continue;
								}
								}
								break;
							case 20:
								num9 = CCITTFaxDecoder.ᜂ[(int)(this.ᜋ[num3] & byte.MaxValue)];
								num4 = 27;
								continue;
							case 21:
								goto IL_022E;
							case 22:
								goto IL_01D5;
							case 23:
								if (num3 == num2)
								{
									num4 = 26;
									continue;
								}
								num4 = 10;
								continue;
							case 24:
							{
								num5 = CCITTFaxDecoder.ᜂ[(int)(this.ᜋ[num3 + 1] & byte.MaxValue)];
								int num6 = 0;
								if (true)
								{
								}
								num4 = 2;
								continue;
							}
							case 25:
								goto IL_01D5;
							case 26:
							{
								num5 = 0;
								int num6 = 0;
								num4 = 17;
								continue;
							}
							case 27:
								if (num3 == num2)
								{
									num4 = 5;
									continue;
								}
								num4 = 0;
								continue;
							}
							break;
							IL_01D5:
							int num12 = 8 - this.ᜉ;
							num7 = A_0 - num12;
							num8 = 0;
							num4 = 1;
							continue;
							IL_038B:
							this.ᜊ++;
							num13 = (num9 & CCITTFaxDecoder.ᜀ[num12]) << A_0 - num12;
							num10 = (int)((uint)(num5 & CCITTFaxDecoder.ᜁ[num7]) >> 8 - num7);
							num4 = 7;
						}
					}
					break;
				}
			}
			IL_018D:
			IL_022E:
			IL_02C5:
			goto IL_0423;
			IL_03E8:
			throw new Exception(PdfNamedAction.b("\uf083\ue785\uef87ꪉ\ue18bﮍ\ue38f\ue691뒓\uf495ﶗ몙鍊\uf79d풟쪡솣풥袧鮩貫솭슯銱蚳颵", num));
			IL_0423:
			return num13 | num10;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0006946C File Offset: 0x0006846C
		private int ᜀ(bool A_0)
		{
			int num = 8;
			int num2 = 6;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					num2 = 3;
					continue;
				case 1:
					if (num3 != 0)
					{
						num2 = 7;
						continue;
					}
					num3 = this.ᜁ(8);
					num2 = 26;
					continue;
				case 2:
				{
					if (!this.\u1713)
					{
						num2 = 19;
						continue;
					}
					int num4 = 8 - this.ᜉ;
					num2 = 25;
					continue;
				}
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02B1;
					default:
						if (false)
						{
						}
						if (this.ᜁ(4) == 1)
						{
							num2 = 16;
							continue;
						}
						goto IL_02E0;
					}
					break;
				case 4:
					goto IL_02CA;
				case 5:
					if (this.ᜁ(8) != 0)
					{
						num2 = 17;
						continue;
					}
					goto IL_0164;
				case 7:
					goto IL_0138;
				case 8:
				{
					int num5;
					if (num5 != 1)
					{
						num2 = 10;
						continue;
					}
					goto IL_0326;
				}
				case 9:
					if (num3 == 1)
					{
						num2 = 11;
						continue;
					}
					num2 = 1;
					continue;
				case 10:
					goto IL_02FD;
				case 11:
					goto IL_0228;
				case 12:
					num2 = 23;
					continue;
				case 13:
					goto IL_02AC;
				case 14:
					if (A_0)
					{
						num2 = 12;
						continue;
					}
					goto IL_020B;
				case 15:
				{
					int num4;
					if (num4 < 4)
					{
						num2 = 27;
						continue;
					}
					goto IL_0164;
				}
				case 16:
					goto IL_01F5;
				case 17:
					goto IL_0324;
				case 18:
				{
					int num5;
					if (num5 == 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_02E0;
				}
				case 19:
				{
					int num5 = this.ᜁ(12);
					num2 = 20;
					continue;
				}
				case 20:
					if (A_0)
					{
						num2 = 22;
						continue;
					}
					goto IL_02E0;
				case 21:
					goto IL_00A7;
				case 22:
					num2 = 18;
					continue;
				case 23:
					if ((num3 & 240) == 16)
					{
						num2 = 24;
						continue;
					}
					goto IL_020B;
				case 24:
					goto IL_02B1;
				case 25:
				{
					int num4;
					if (this.ᜁ(num4) != 0)
					{
						num2 = 13;
						continue;
					}
					num2 = 15;
					continue;
				}
				case 26:
					goto IL_020B;
				case 27:
					num2 = 5;
					continue;
				}
				if (true)
				{
				}
				if (!this.ᜀ())
				{
					num2 = 21;
					continue;
				}
				num2 = 2;
				continue;
				IL_0164:
				num3 = this.ᜁ(8);
				num2 = 14;
				continue;
				IL_020B:
				num2 = 9;
				continue;
				IL_02B1:
				this.\u1713 = false;
				this.ᜀ(4);
				num2 = 4;
				continue;
				IL_02E0:
				num2 = 8;
			}
			IL_00A7:
			throw new Exception(PdfNamedAction.b("쎅잇욉겋\ue08dﾏ\ue691뒓\uf095\uf797\uef99\uf29b瞧", num));
			IL_0138:
			throw new Exception(PdfNamedAction.b("뚅ꢇ\ue889\ue58b揄\ue38f늑\uf193\uee95\ue897ﾙﾛ\uea9d얟욡蒣쒥춧첩쎫\udcad햯銱\uf1b3例\uf4b7", num));
			IL_01F5:
			this.\u1713 = true;
			return 1;
			IL_0228:
			goto IL_0326;
			IL_02AC:
			throw new Exception(PdfNamedAction.b("입\ue487\ue689겋\ue88d憐ﺑ\uf893뚕流\uf399\ue89b\ued9d肟튡횣쎥쮧쾩좫잭\udeaf햱钳\uf3b5\uf7b7\uf6b9鲻\uddbd꾿ꛁꇃ\ue6c5ꗇ뿉뿋뫍\uf0cf냑뇓\uf6d5\ue8d7\uf4d9", num));
			IL_02CA:
			goto IL_0326;
			IL_02FD:
			throw new Exception(PdfNamedAction.b("햅\ueb87\ueb89\ue28b\ue28d憐ﲑ\uf193뚕\uf597\uef99\uef9b\uea9d肟삡솣솥솧쒩貫\ud9ad\ud9af욱\udcb3隵ﶷ\uf5b9\uf0bb麽ꎿ귁ꃃꏅ\ue8c7뷉ꏋ볍듏ﳑ", num));
			IL_0324:
			throw new Exception(PdfNamedAction.b("입\ue487\ue689겋\ue88d憐ﺑ\uf893뚕流\uf399\ue89b\ued9d肟튡횣쎥쮧쾩좫잭\udeaf햱钳\uf3b5\uf7b7\uf6b9鲻\uddbd꾿ꛁꇃ\ue6c5ꗇ뿉뿋뫍\uf0cf냑뇓\uf6d5\ue8d7\uf4d9", num));
			IL_0326:
			return this.ᜂ(1);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x000697A8 File Offset: 0x000687A8
		private bool ᜀ()
		{
			for (;;)
			{
				IL_0000:
				for (;;)
				{
					IL_0050:
					int num = this.ᜋ.Length * 8 - 1;
					int num2 = this.ᜊ * 8 + this.ᜉ;
					int num3 = 4;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							switch (num3)
							{
							case 0:
								goto IL_008E;
							case 1:
							{
								if (num2 > num - 12)
								{
									num3 = 3;
									continue;
								}
								int num4 = this.ᜁ(12);
								num2 += 12;
								num3 = 2;
								continue;
							}
							case 2:
								goto IL_011D;
							case 3:
								return false;
							case 4:
								goto IL_00D1;
							case 5:
								goto IL_011D;
							case 6:
							{
								int num4;
								if (num4 != 1)
								{
									num3 = 9;
									continue;
								}
								goto IL_0077;
							}
							case 7:
							{
								int num4;
								if (num4 == 1)
								{
									num3 = 0;
									continue;
								}
								goto IL_00D1;
							}
							case 8:
								goto IL_0077;
							case 9:
								num3 = 10;
								continue;
							case 10:
							{
								if (num2 >= num)
								{
									num3 = 8;
									continue;
								}
								int num4 = ((num4 & 2047) << 1) | (this.ᜂ(1) & 1);
								num2++;
								num3 = 5;
								continue;
							}
							}
							goto IL_0050;
							IL_0077:
							num3 = 7;
							break;
							IL_00D1:
							num3 = 1;
							break;
							IL_011D:
							num3 = 6;
							break;
						}
					}
				}
			}
			IL_008E:
			if (true)
			{
			}
			this.ᜀ(12);
			return true;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00069900 File Offset: 0x00068900
		private void ᜀ(byte[] A_0, int A_1, int A_2, int A_3)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = 8 * A_1 + A_2;
					int num2 = num + A_3;
					int num3 = num >> 3;
					int num4 = num & 7;
					int num5 = 13;
					for (;;)
					{
						byte b;
						int num6;
						switch (num5)
						{
						case 0:
							goto IL_0093;
						case 1:
							if (num >= num2 - 7)
							{
								num5 = 10;
								continue;
							}
							A_0[num3++] = byte.MaxValue;
							num += 8;
							num5 = 4;
							continue;
						case 2:
							goto IL_0173;
						case 3:
							goto IL_01B6;
						case 4:
							goto IL_0093;
						case 5:
							if (num >= num2)
							{
								num5 = 14;
								continue;
							}
							b |= (byte)num6;
							num6 >>= 1;
							num++;
							if (true)
							{
							}
							num5 = 11;
							continue;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01B6;
							default:
								if (false)
								{
								}
								goto IL_0173;
							}
							break;
						case 7:
						{
							if (num >= num2)
							{
								num5 = 9;
								continue;
							}
							num3 = num >> 3;
							int num7 = num3;
							A_0[num7] |= (byte)(1 << 7 - (num & 7));
							num++;
							num5 = 2;
							continue;
						}
						case 8:
							num6 = 1 << 7 - num4;
							b = A_0[num3];
							num5 = 16;
							continue;
						case 9:
							return;
						case 10:
							num5 = 6;
							continue;
						case 11:
							goto IL_01AA;
						case 12:
							goto IL_00B9;
						case 13:
							if (num4 > 0)
							{
								num5 = 8;
								continue;
							}
							goto IL_00B9;
						case 14:
							goto IL_0194;
						case 15:
							num5 = 5;
							continue;
						case 16:
							goto IL_01AA;
						}
						break;
						IL_0093:
						num5 = 1;
						continue;
						IL_00B9:
						num3 = num >> 3;
						num5 = 0;
						continue;
						IL_0173:
						num5 = 7;
						continue;
						IL_0194:
						A_0[num3] = b;
						num5 = 12;
						continue;
						IL_01B6:
						if (num6 > 0)
						{
							num5 = 15;
							continue;
						}
						goto IL_0194;
						IL_01AA:
						num5 = 3;
					}
				}
				return;
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00069B18 File Offset: 0x00068B18
		private void ᜀ(int A_0)
		{
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0081:
				if (num >= 0)
				{
					if (true)
					{
					}
					this.ᜉ = num;
					return;
				}
				num2 = 0;
				break;
			default:
				if (false)
				{
				}
				num2 = 3;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_008D;
				case 1:
					goto IL_0070;
				case 2:
					this.ᜊ -= A_0 / 8;
					A_0 %= 8;
					num2 = 1;
					continue;
				case 4:
					goto IL_0081;
				}
				if (A_0 > 8)
				{
					num2 = 2;
					continue;
				}
				IL_0070:
				num = this.ᜉ - A_0;
				num2 = 4;
			}
			IL_008D:
			this.ᜊ--;
			this.ᜉ = 8 + num;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00069BE8 File Offset: 0x00068BE8
		// Note: this type is marked as 'beforefieldinit'.
		static CCITTFaxDecoder()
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
			CCITTFaxDecoder.ᜀ = new int[] { 0, 1, 3, 7, 15, 31, 63, 127, 255 };
			CCITTFaxDecoder.ᜁ = new int[] { 0, 128, 192, 224, 240, 248, 252, 254, 255 };
			CCITTFaxDecoder.ᜂ = new int[]
			{
				0, -128, 64, -64, 32, -96, 96, -32, 16, -112,
				80, -48, 48, -80, 112, -16, 8, -120, 72, -56,
				40, -88, 104, -24, 24, -104, 88, -40, 56, -72,
				120, -8, 4, -124, 68, -60, 36, -92, 100, -28,
				20, -108, 84, -44, 52, -76, 116, -12, 12, -116,
				76, -52, 44, -84, 108, -20, 28, -100, 92, -36,
				60, -68, 124, -4, 2, -126, 66, -62, 34, -94,
				98, -30, 18, -110, 82, -46, 50, -78, 114, -14,
				10, -118, 74, -54, 42, -86, 106, -22, 26, -102,
				90, -38, 58, -70, 122, -6, 6, -122, 70, -58,
				38, -90, 102, -26, 22, -106, 86, -42, 54, -74,
				118, -10, 14, -114, 78, -50, 46, -82, 110, -18,
				30, -98, 94, -34, 62, -66, 126, -2, 1, -127,
				65, -63, 33, -95, 97, -31, 17, -111, 81, -47,
				49, -79, 113, -15, 9, -119, 73, -55, 41, -87,
				105, -23, 25, -103, 89, -39, 57, -71, 121, -7,
				5, -123, 69, -59, 37, -91, 101, -27, 21, -107,
				85, -43, 53, -75, 117, -11, 13, -115, 77, -51,
				45, -83, 109, -19, 29, -99, 93, -35, 61, -67,
				125, -3, 3, -125, 67, -61, 35, -93, 99, -29,
				19, -109, 83, -45, 51, -77, 115, -13, 11, -117,
				75, -53, 43, -85, 107, -21, 27, -101, 91, -37,
				59, -69, 123, -5, 7, -121, 71, -57, 39, -89,
				103, -25, 23, -105, 87, -41, 55, -73, 119, -9,
				15, -113, 79, -49, 47, -81, 111, -17, 31, -97,
				95, -33, 63, -65, 127, -1
			};
			CCITTFaxDecoder.ᜃ = new short[]
			{
				6430, 6400, 6400, 6400, 3225, 3225, 3225, 3225, 944, 944,
				944, 944, 976, 976, 976, 976, 1456, 1456, 1456, 1456,
				1488, 1488, 1488, 1488, 718, 718, 718, 718, 718, 718,
				718, 718, 750, 750, 750, 750, 750, 750, 750, 750,
				1520, 1520, 1520, 1520, 1552, 1552, 1552, 1552, 428, 428,
				428, 428, 428, 428, 428, 428, 428, 428, 428, 428,
				428, 428, 428, 428, 654, 654, 654, 654, 654, 654,
				654, 654, 1072, 1072, 1072, 1072, 1104, 1104, 1104, 1104,
				1136, 1136, 1136, 1136, 1168, 1168, 1168, 1168, 1200, 1200,
				1200, 1200, 1232, 1232, 1232, 1232, 622, 622, 622, 622,
				622, 622, 622, 622, 1008, 1008, 1008, 1008, 1040, 1040,
				1040, 1040, 44, 44, 44, 44, 44, 44, 44, 44,
				44, 44, 44, 44, 44, 44, 44, 44, 396, 396,
				396, 396, 396, 396, 396, 396, 396, 396, 396, 396,
				396, 396, 396, 396, 1712, 1712, 1712, 1712, 1744, 1744,
				1744, 1744, 846, 846, 846, 846, 846, 846, 846, 846,
				1264, 1264, 1264, 1264, 1296, 1296, 1296, 1296, 1328, 1328,
				1328, 1328, 1360, 1360, 1360, 1360, 1392, 1392, 1392, 1392,
				1424, 1424, 1424, 1424, 686, 686, 686, 686, 686, 686,
				686, 686, 910, 910, 910, 910, 910, 910, 910, 910,
				1968, 1968, 1968, 1968, 2000, 2000, 2000, 2000, 2032, 2032,
				2032, 2032, 16, 16, 16, 16, 10257, 10257, 10257, 10257,
				12305, 12305, 12305, 12305, 330, 330, 330, 330, 330, 330,
				330, 330, 330, 330, 330, 330, 330, 330, 330, 330,
				330, 330, 330, 330, 330, 330, 330, 330, 330, 330,
				330, 330, 330, 330, 330, 330, 362, 362, 362, 362,
				362, 362, 362, 362, 362, 362, 362, 362, 362, 362,
				362, 362, 362, 362, 362, 362, 362, 362, 362, 362,
				362, 362, 362, 362, 362, 362, 362, 362, 878, 878,
				878, 878, 878, 878, 878, 878, 1904, 1904, 1904, 1904,
				1936, 1936, 1936, 1936, -18413, -18413, -16365, -16365, -14317, -14317,
				-10221, -10221, 590, 590, 590, 590, 590, 590, 590, 590,
				782, 782, 782, 782, 782, 782, 782, 782, 1584, 1584,
				1584, 1584, 1616, 1616, 1616, 1616, 1648, 1648, 1648, 1648,
				1680, 1680, 1680, 1680, 814, 814, 814, 814, 814, 814,
				814, 814, 1776, 1776, 1776, 1776, 1808, 1808, 1808, 1808,
				1840, 1840, 1840, 1840, 1872, 1872, 1872, 1872, 6157, 6157,
				6157, 6157, 6157, 6157, 6157, 6157, 6157, 6157, 6157, 6157,
				6157, 6157, 6157, 6157, -12275, -12275, -12275, -12275, -12275, -12275,
				-12275, -12275, -12275, -12275, -12275, -12275, -12275, -12275, -12275, -12275,
				14353, 14353, 14353, 14353, 16401, 16401, 16401, 16401, 22547, 22547,
				24595, 24595, 20497, 20497, 20497, 20497, 18449, 18449, 18449, 18449,
				26643, 26643, 28691, 28691, 30739, 30739, -32749, -32749, -30701, -30701,
				-28653, -28653, -26605, -26605, -24557, -24557, -22509, -22509, -20461, -20461,
				8207, 8207, 8207, 8207, 8207, 8207, 8207, 8207, 72, 72,
				72, 72, 72, 72, 72, 72, 72, 72, 72, 72,
				72, 72, 72, 72, 72, 72, 72, 72, 72, 72,
				72, 72, 72, 72, 72, 72, 72, 72, 72, 72,
				72, 72, 72, 72, 72, 72, 72, 72, 72, 72,
				72, 72, 72, 72, 72, 72, 72, 72, 72, 72,
				72, 72, 72, 72, 72, 72, 72, 72, 72, 72,
				72, 72, 104, 104, 104, 104, 104, 104, 104, 104,
				104, 104, 104, 104, 104, 104, 104, 104, 104, 104,
				104, 104, 104, 104, 104, 104, 104, 104, 104, 104,
				104, 104, 104, 104, 104, 104, 104, 104, 104, 104,
				104, 104, 104, 104, 104, 104, 104, 104, 104, 104,
				104, 104, 104, 104, 104, 104, 104, 104, 104, 104,
				104, 104, 104, 104, 104, 104, 4107, 4107, 4107, 4107,
				4107, 4107, 4107, 4107, 4107, 4107, 4107, 4107, 4107, 4107,
				4107, 4107, 4107, 4107, 4107, 4107, 4107, 4107, 4107, 4107,
				4107, 4107, 4107, 4107, 4107, 4107, 4107, 4107, 266, 266,
				266, 266, 266, 266, 266, 266, 266, 266, 266, 266,
				266, 266, 266, 266, 266, 266, 266, 266, 266, 266,
				266, 266, 266, 266, 266, 266, 266, 266, 266, 266,
				298, 298, 298, 298, 298, 298, 298, 298, 298, 298,
				298, 298, 298, 298, 298, 298, 298, 298, 298, 298,
				298, 298, 298, 298, 298, 298, 298, 298, 298, 298,
				298, 298, 524, 524, 524, 524, 524, 524, 524, 524,
				524, 524, 524, 524, 524, 524, 524, 524, 556, 556,
				556, 556, 556, 556, 556, 556, 556, 556, 556, 556,
				556, 556, 556, 556, 136, 136, 136, 136, 136, 136,
				136, 136, 136, 136, 136, 136, 136, 136, 136, 136,
				136, 136, 136, 136, 136, 136, 136, 136, 136, 136,
				136, 136, 136, 136, 136, 136, 136, 136, 136, 136,
				136, 136, 136, 136, 136, 136, 136, 136, 136, 136,
				136, 136, 136, 136, 136, 136, 136, 136, 136, 136,
				136, 136, 136, 136, 136, 136, 136, 136, 168, 168,
				168, 168, 168, 168, 168, 168, 168, 168, 168, 168,
				168, 168, 168, 168, 168, 168, 168, 168, 168, 168,
				168, 168, 168, 168, 168, 168, 168, 168, 168, 168,
				168, 168, 168, 168, 168, 168, 168, 168, 168, 168,
				168, 168, 168, 168, 168, 168, 168, 168, 168, 168,
				168, 168, 168, 168, 168, 168, 168, 168, 168, 168,
				168, 168, 460, 460, 460, 460, 460, 460, 460, 460,
				460, 460, 460, 460, 460, 460, 460, 460, 492, 492,
				492, 492, 492, 492, 492, 492, 492, 492, 492, 492,
				492, 492, 492, 492, 2059, 2059, 2059, 2059, 2059, 2059,
				2059, 2059, 2059, 2059, 2059, 2059, 2059, 2059, 2059, 2059,
				2059, 2059, 2059, 2059, 2059, 2059, 2059, 2059, 2059, 2059,
				2059, 2059, 2059, 2059, 2059, 2059, 200, 200, 200, 200,
				200, 200, 200, 200, 200, 200, 200, 200, 200, 200,
				200, 200, 200, 200, 200, 200, 200, 200, 200, 200,
				200, 200, 200, 200, 200, 200, 200, 200, 200, 200,
				200, 200, 200, 200, 200, 200, 200, 200, 200, 200,
				200, 200, 200, 200, 200, 200, 200, 200, 200, 200,
				200, 200, 200, 200, 200, 200, 200, 200, 200, 200,
				232, 232, 232, 232, 232, 232, 232, 232, 232, 232,
				232, 232, 232, 232, 232, 232, 232, 232, 232, 232,
				232, 232, 232, 232, 232, 232, 232, 232, 232, 232,
				232, 232, 232, 232, 232, 232, 232, 232, 232, 232,
				232, 232, 232, 232, 232, 232, 232, 232, 232, 232,
				232, 232, 232, 232, 232, 232, 232, 232, 232, 232,
				232, 232, 232, 232
			};
			CCITTFaxDecoder.ᜄ = new int[]
			{
				28679, 28679, 31752, 32777, 33801, 34825, 35849, 36873, 29703, 29703,
				30727, 30727, 37897, 38921, 39945, 40969
			};
			CCITTFaxDecoder.ᜅ = new short[]
			{
				3226, 6412, 200, 168, 38, 38, 134, 134, 100, 100,
				100, 100, 68, 68, 68, 68
			};
			CCITTFaxDecoder.ᜆ = new short[] { 292, 260, 226, 226 };
			CCITTFaxDecoder.ᜇ = new short[]
			{
				62, 62, 30, 30, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 3225, 3225, 3225, 3225, 3225, 3225, 3225, 3225,
				3225, 3225, 3225, 3225, 3225, 3225, 3225, 3225, 3225, 3225,
				3225, 3225, 3225, 3225, 3225, 3225, 3225, 3225, 3225, 3225,
				3225, 3225, 3225, 3225, 588, 588, 588, 588, 588, 588,
				588, 588, 1680, 1680, 20499, 22547, 24595, 26643, 1776, 1776,
				1808, 1808, -24557, -22509, -20461, -18413, 1904, 1904, 1936, 1936,
				-16365, -14317, 782, 782, 782, 782, 814, 814, 814, 814,
				-12269, -10221, 10257, 10257, 12305, 12305, 14353, 14353, 16403, 18451,
				1712, 1712, 1744, 1744, 28691, 30739, -32749, -30701, -28653, -26605,
				2061, 2061, 2061, 2061, 2061, 2061, 2061, 2061, 424, 424,
				424, 424, 424, 424, 424, 424, 424, 424, 424, 424,
				424, 424, 424, 424, 424, 424, 424, 424, 424, 424,
				424, 424, 424, 424, 424, 424, 424, 424, 424, 424,
				750, 750, 750, 750, 1616, 1616, 1648, 1648, 1424, 1424,
				1456, 1456, 1488, 1488, 1520, 1520, 1840, 1840, 1872, 1872,
				1968, 1968, 8209, 8209, 524, 524, 524, 524, 524, 524,
				524, 524, 556, 556, 556, 556, 556, 556, 556, 556,
				1552, 1552, 1584, 1584, 2000, 2000, 2032, 2032, 976, 976,
				1008, 1008, 1040, 1040, 1072, 1072, 1296, 1296, 1328, 1328,
				718, 718, 718, 718, 456, 456, 456, 456, 456, 456,
				456, 456, 456, 456, 456, 456, 456, 456, 456, 456,
				456, 456, 456, 456, 456, 456, 456, 456, 456, 456,
				456, 456, 456, 456, 456, 456, 326, 326, 326, 326,
				326, 326, 326, 326, 326, 326, 326, 326, 326, 326,
				326, 326, 326, 326, 326, 326, 326, 326, 326, 326,
				326, 326, 326, 326, 326, 326, 326, 326, 326, 326,
				326, 326, 326, 326, 326, 326, 326, 326, 326, 326,
				326, 326, 326, 326, 326, 326, 326, 326, 326, 326,
				326, 326, 326, 326, 326, 326, 326, 326, 326, 326,
				358, 358, 358, 358, 358, 358, 358, 358, 358, 358,
				358, 358, 358, 358, 358, 358, 358, 358, 358, 358,
				358, 358, 358, 358, 358, 358, 358, 358, 358, 358,
				358, 358, 358, 358, 358, 358, 358, 358, 358, 358,
				358, 358, 358, 358, 358, 358, 358, 358, 358, 358,
				358, 358, 358, 358, 358, 358, 358, 358, 358, 358,
				358, 358, 358, 358, 490, 490, 490, 490, 490, 490,
				490, 490, 490, 490, 490, 490, 490, 490, 490, 490,
				4113, 4113, 6161, 6161, 848, 848, 880, 880, 912, 912,
				944, 944, 622, 622, 622, 622, 654, 654, 654, 654,
				1104, 1104, 1136, 1136, 1168, 1168, 1200, 1200, 1232, 1232,
				1264, 1264, 686, 686, 686, 686, 1360, 1360, 1392, 1392,
				12, 12, 12, 12, 12, 12, 12, 12, 390, 390,
				390, 390, 390, 390, 390, 390, 390, 390, 390, 390,
				390, 390, 390, 390, 390, 390, 390, 390, 390, 390,
				390, 390, 390, 390, 390, 390, 390, 390, 390, 390,
				390, 390, 390, 390, 390, 390, 390, 390, 390, 390,
				390, 390, 390, 390, 390, 390, 390, 390, 390, 390,
				390, 390, 390, 390, 390, 390, 390, 390, 390, 390,
				390, 390
			};
			CCITTFaxDecoder.ᜈ = new byte[]
			{
				80, 88, 23, 71, 30, 30, 62, 62, 4, 4,
				4, 4, 4, 4, 4, 4, 11, 11, 11, 11,
				11, 11, 11, 11, 11, 11, 11, 11, 11, 11,
				11, 11, 35, 35, 35, 35, 35, 35, 35, 35,
				35, 35, 35, 35, 35, 35, 35, 35, 51, 51,
				51, 51, 51, 51, 51, 51, 51, 51, 51, 51,
				51, 51, 51, 51, 41, 41, 41, 41, 41, 41,
				41, 41, 41, 41, 41, 41, 41, 41, 41, 41,
				41, 41, 41, 41, 41, 41, 41, 41, 41, 41,
				41, 41, 41, 41, 41, 41, 41, 41, 41, 41,
				41, 41, 41, 41, 41, 41, 41, 41, 41, 41,
				41, 41, 41, 41, 41, 41, 41, 41, 41, 41,
				41, 41, 41, 41, 41, 41, 41, 41
			};
		}

		// Token: 0x04000217 RID: 535
		internal static int[] ᜀ;

		// Token: 0x04000218 RID: 536
		internal static int[] ᜁ;

		// Token: 0x04000219 RID: 537
		internal static int[] ᜂ;

		// Token: 0x0400021A RID: 538
		internal static short[] ᜃ;

		// Token: 0x0400021B RID: 539
		internal static int[] ᜄ;

		// Token: 0x0400021C RID: 540
		internal static short[] ᜅ;

		// Token: 0x0400021D RID: 541
		internal static short[] ᜆ;

		// Token: 0x0400021E RID: 542
		internal static short[] ᜇ;

		// Token: 0x0400021F RID: 543
		internal static byte[] ᜈ;

		// Token: 0x04000220 RID: 544
		private int ᜉ;

		// Token: 0x04000221 RID: 545
		private int ᜊ;

		// Token: 0x04000222 RID: 546
		private byte[] ᜋ;

		// Token: 0x04000223 RID: 547
		private int ᜌ;

		// Token: 0x04000224 RID: 548
		private bool ᜍ;

		// Token: 0x04000225 RID: 549
		private int ᜎ;

		// Token: 0x04000226 RID: 550
		private int ᜏ;

		// Token: 0x04000227 RID: 551
		private int[] ᜐ;

		// Token: 0x04000228 RID: 552
		private int[] ᜑ;

		// Token: 0x04000229 RID: 553
		private byte \u2460\u00AD\u00A8\u008C;

		// Token: 0x0400022A RID: 554
		private int \u1712;

		// Token: 0x0400022B RID: 555
		private bool \u1713;
	}
}
