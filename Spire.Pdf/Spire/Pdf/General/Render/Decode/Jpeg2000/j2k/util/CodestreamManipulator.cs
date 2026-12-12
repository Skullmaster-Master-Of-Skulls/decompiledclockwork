using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util
{
	// Token: 0x02000CEE RID: 3310
	public class CodestreamManipulator
	{
		// Token: 0x06006465 RID: 25701 RVA: 0x004FE6C4 File Offset: 0x004FD6C4
		private void ᜁ()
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
			this.ᜉ = new int[this.ᜄ];
		}

		// Token: 0x06006466 RID: 25702 RVA: 0x004FE710 File Offset: 0x004FD710
		public CodestreamManipulator(string outname, int nt, int pptp, bool ppm, bool ppt, bool tempSop, bool tempEph)
		{
			this.ᜁ();
			this.ᜆ = outname;
			this.ᜄ = nt;
			this.ᜅ = pptp;
			this.ᜀ = ppm;
			this.ᜁ = ppt;
			this.ᜂ = tempSop;
			this.ᜃ = tempEph;
		}

		// Token: 0x06006467 RID: 25703 RVA: 0x004FE760 File Offset: 0x004FD760
		public virtual int doCodestreamManipulation()
		{
			int num = 7;
			int num2;
			for (;;)
			{
				num2 = 0;
				this.ᜉ = new int[this.ᜄ];
				this.ᜌ = new byte[this.ᜄ][][];
				this.ᜍ = new byte[this.ᜄ][];
				this.ᜎ = new byte[this.ᜄ][][];
				this.ᜏ = new byte[this.ᜄ][][];
				this.ᜐ = new byte[this.ᜄ][][];
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return 0;
					case 1:
						if (!this.ᜀ)
						{
							if (true)
							{
							}
							num3 = 3;
							continue;
						}
						goto IL_0121;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D0;
						default:
							if (false)
							{
							}
							if (!this.ᜁ)
							{
								num3 = 5;
								continue;
							}
							goto IL_0121;
						}
						break;
					case 3:
						num3 = 2;
						continue;
					case 4:
						goto IL_00D0;
					case 5:
						num3 = 4;
						continue;
					}
					break;
					IL_00D0:
					if (this.ᜅ != 0)
					{
						goto IL_0121;
					}
					num3 = 0;
				}
			}
			return 0;
			IL_0121:
			BEBufferedRandomAccessFile bebufferedRandomAccessFile = new BEBufferedRandomAccessFile(this.ᜆ, PdfNamedAction.b("\uf784\uf086ꊈ", num));
			num2 -= bebufferedRandomAccessFile.length();
			this.ᜂ(bebufferedRandomAccessFile);
			this.ᜁ(bebufferedRandomAccessFile);
			bebufferedRandomAccessFile.close();
			bebufferedRandomAccessFile = new BEBufferedRandomAccessFile(this.ᜆ, PdfNamedAction.b("\uf784\uf086", num));
			this.ᜀ();
			this.ᜀ(bebufferedRandomAccessFile);
			bebufferedRandomAccessFile.flush();
			num2 += bebufferedRandomAccessFile.length();
			bebufferedRandomAccessFile.close();
			return num2;
		}

		// Token: 0x06006468 RID: 25704 RVA: 0x004FE904 File Offset: 0x004FD904
		private void ᜂ(BufferedRandomAccessFile A_0)
		{
			switch (0)
			{
			default:
			{
				ArrayList arrayList;
				for (;;)
				{
					int num = 0;
					int num2 = 0;
					arrayList = ArrayList.Synchronized(new ArrayList(10));
					short num3 = (short)A_0.readUnsignedShort();
					num3 = (short)A_0.readUnsignedShort();
					int num4 = 30;
					for (;;)
					{
						int num6;
						int num7;
						int num10;
						int num11;
						int num12;
						switch (num4)
						{
						case 0:
						{
							arrayList.Add(A_0.Pos);
							int num5;
							this.ᜉ[num5]++;
							num++;
							A_0.skipBytes(4);
							num6 += 4;
							num4 = 29;
							continue;
						}
						case 1:
							goto IL_0411;
						case 2:
							num7 &= 251;
							num4 = 34;
							continue;
						case 3:
							num = 0;
							num2 = 0;
							num6 = A_0.Pos;
							num4 = 19;
							continue;
						case 4:
							if (num3 == -111)
							{
								num4 = 0;
								continue;
							}
							goto IL_036E;
						case 5:
							if (this.ᜃ)
							{
								num4 = 2;
								continue;
							}
							goto IL_014C;
						case 6:
							goto IL_0293;
						case 7:
							goto IL_026F;
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02D9;
							default:
							{
								if (false)
								{
								}
								int num5;
								num5++;
								num4 = 7;
								continue;
							}
							}
							break;
						case 9:
							goto IL_01DB;
						case 10:
							goto IL_012A;
						case 11:
						{
							int num8;
							if (num6 >= num8)
							{
								num4 = 8;
								continue;
							}
							int num9 = (int)A_0.readUnsignedByte();
							num4 = 17;
							continue;
						}
						case 12:
							if (this.ᜃ)
							{
								num4 = 35;
								continue;
							}
							goto IL_012A;
						case 13:
							if (num3 == -112)
							{
								num4 = 36;
								continue;
							}
							goto IL_02D9;
						case 14:
							if (num3 == -174)
							{
								num4 = 24;
								continue;
							}
							goto IL_051B;
						case 15:
							goto IL_0411;
						case 16:
							num10 &= 253;
							num4 = 31;
							continue;
						case 17:
						{
							int num9;
							if (num9 == 255)
							{
								num4 = 39;
								continue;
							}
							goto IL_025A;
						}
						case 18:
							if (this.ᜂ)
							{
								num4 = 27;
								continue;
							}
							goto IL_0198;
						case 19:
							goto IL_01DB;
						case 20:
							if (this.ᜂ)
							{
								num4 = 16;
								continue;
							}
							goto IL_04C3;
						case 21:
							goto IL_051B;
						case 22:
							if (num3 == -110)
							{
								num4 = 26;
								continue;
							}
							goto IL_025A;
						case 23:
						{
							int num5;
							if (num5 >= this.ᜄ)
							{
								num4 = 6;
								continue;
							}
							A_0.readUnsignedShort();
							num11 = A_0.Pos;
							arrayList.Add(A_0.Pos);
							A_0.readInt();
							num12 = A_0.readInt();
							A_0.readUnsignedShort();
							int num8 = num11 + num12 - 2;
							num3 = (short)A_0.readUnsignedShort();
							num4 = 1;
							continue;
						}
						case 24:
							num10 = (int)A_0.readUnsignedByte();
							num4 = 20;
							continue;
						case 25:
							goto IL_032B;
						case 26:
							arrayList.Add(A_0.Pos);
							num2++;
							num4 = 38;
							continue;
						case 27:
							num7 &= 253;
							if (true)
							{
							}
							num4 = 28;
							continue;
						case 28:
							goto IL_0198;
						case 29:
							goto IL_036E;
						case 30:
							goto IL_032B;
						case 31:
							goto IL_04C3;
						case 32:
							goto IL_026F;
						case 33:
							goto IL_0237;
						case 34:
							goto IL_014C;
						case 35:
							num10 &= 251;
							num4 = 10;
							continue;
						case 36:
						{
							num11 = A_0.Pos;
							A_0.seek(num11 - 2);
							int num5 = 0;
							num4 = 32;
							continue;
						}
						case 37:
							if (num3 == -174)
							{
								num4 = 40;
								continue;
							}
							goto IL_0237;
						case 38:
							goto IL_025A;
						case 39:
						{
							int num9;
							num3 = (short)((num9 << 8) + (int)A_0.readUnsignedByte());
							num6++;
							num4 = 4;
							continue;
						}
						case 40:
							num7 = (int)A_0.readUnsignedByte();
							num4 = 18;
							continue;
						case 41:
							if (num3 == -109)
							{
								num4 = 3;
								continue;
							}
							num11 = A_0.Pos;
							num12 = A_0.readUnsignedShort();
							num4 = 14;
							continue;
						}
						break;
						IL_012A:
						A_0.seek(num11 + 2);
						A_0.write(num10);
						num4 = 21;
						continue;
						IL_014C:
						A_0.seek(num11 + 2);
						A_0.write(num7);
						num4 = 33;
						continue;
						IL_0198:
						num4 = 5;
						continue;
						IL_01DB:
						num4 = 11;
						continue;
						IL_0237:
						A_0.seek(num11 + num12);
						num3 = (short)A_0.readUnsignedShort();
						num4 = 25;
						continue;
						IL_025A:
						num6++;
						num4 = 9;
						continue;
						IL_026F:
						num4 = 23;
						continue;
						IL_02D9:
						num11 = A_0.Pos;
						num12 = A_0.readUnsignedShort();
						num4 = 37;
						continue;
						IL_032B:
						num4 = 13;
						continue;
						IL_036E:
						num4 = 22;
						continue;
						IL_0411:
						num4 = 41;
						continue;
						IL_04C3:
						num4 = 12;
						continue;
						IL_051B:
						A_0.seek(num11 + num12);
						num3 = (short)A_0.readUnsignedShort();
						num4 = 15;
					}
				}
				IL_0293:
				arrayList.Add(A_0.Pos + 2);
				this.ᜊ = new int[arrayList.Count];
				arrayList.CopyTo(this.ᜊ);
				return;
			}
			}
		}

		// Token: 0x06006469 RID: 25705 RVA: 0x004FEED4 File Offset: 0x004FDED4
		private void ᜁ(BufferedRandomAccessFile A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					A_0.seek(0);
					int num = this.ᜊ[0] - 2;
					this.ᜋ = new byte[num];
					A_0.readFully(this.ᜋ, 0, num);
					int num2 = 0;
					int num3 = 0;
					int num4 = 2;
					for (;;)
					{
						int num5;
						int num6;
						switch (num4)
						{
						case 0:
							goto IL_00DE;
						case 1:
							goto IL_01C8;
						case 2:
							goto IL_01C8;
						case 3:
							goto IL_02B5;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0235;
							default:
								if (false)
								{
								}
								if (!this.ᜃ)
								{
									num4 = 6;
									continue;
								}
								goto IL_00DE;
							}
							break;
						case 5:
							num -= 6;
							A_0.skipBytes(6);
							num4 = 12;
							continue;
						case 6:
							num += 2;
							num4 = 0;
							continue;
						case 7:
							if (this.ᜃ)
							{
								num4 = 14;
								continue;
							}
							goto IL_00A1;
						case 8:
							goto IL_00A1;
						case 9:
							if (num5 >= num6)
							{
								if (true)
								{
								}
								num4 = 10;
								continue;
							}
							num = this.ᜊ[num2 + 1] - this.ᜊ[num2];
							num4 = 15;
							continue;
						case 10:
							num3++;
							num4 = 1;
							continue;
						case 11:
							goto IL_01F1;
						case 12:
							goto IL_01F1;
						case 13:
							return;
						case 14:
							A_0.skipBytes(2);
							num4 = 8;
							continue;
						case 15:
							if (this.ᜂ)
							{
								num4 = 5;
								continue;
							}
							num -= 6;
							this.ᜐ[num3][num5] = new byte[6];
							A_0.readFully(this.ᜐ[num3][num5], 0, 6);
							num4 = 11;
							continue;
						case 16:
							goto IL_02B5;
						case 17:
							if (num3 >= this.ᜄ)
							{
								num4 = 13;
								continue;
							}
							goto IL_0235;
						}
						break;
						IL_00A1:
						this.ᜏ[num3][num5] = new byte[num];
						A_0.readFully(this.ᜏ[num3][num5], 0, num);
						num2++;
						num5++;
						num4 = 16;
						continue;
						IL_00DE:
						this.ᜎ[num3][num5] = new byte[num];
						A_0.readFully(this.ᜎ[num3][num5], 0, num);
						num2++;
						num = this.ᜊ[num2 + 1] - this.ᜊ[num2];
						num -= 2;
						num4 = 7;
						continue;
						IL_01C8:
						num4 = 17;
						continue;
						IL_01F1:
						num4 = 4;
						continue;
						IL_0235:
						num6 = this.ᜉ[num3];
						this.ᜎ[num3] = new byte[num6][];
						this.ᜏ[num3] = new byte[num6][];
						this.ᜐ[num3] = new byte[num6][];
						num = this.ᜊ[num2 + 1] - this.ᜊ[num2];
						this.ᜍ[num3] = new byte[num];
						A_0.readFully(this.ᜍ[num3], 0, num);
						num2++;
						num5 = 0;
						num4 = 3;
						continue;
						IL_02B5:
						num4 = 9;
					}
				}
				return;
			}
		}

		// Token: 0x0600646A RID: 25706 RVA: 0x004FF218 File Offset: 0x004FE218
		private void ᜀ()
		{
			switch (0)
			{
			default:
			{
				MemoryStream memoryStream;
				for (;;)
				{
					memoryStream = new MemoryStream();
					this.ᜌ = new byte[this.ᜄ][][];
					this.ᜈ = 0;
					int num = 0;
					int num2 = 29;
					for (;;)
					{
						int num3;
						int num4;
						int num5;
						int num8;
						int num9;
						int num11;
						int num12;
						int num13;
						int num14;
						int num15;
						switch (num2)
						{
						case 0:
							goto IL_02C1;
						case 1:
							num3 = this.ᜅ;
							goto IL_0605;
						case 2:
							if (this.ᜅ == 0)
							{
								num2 = 8;
								continue;
							}
							goto IL_04F2;
						case 3:
							if (num4 + num5 > 65535)
							{
								num2 = 12;
								continue;
							}
							goto IL_0457;
						case 4:
						{
							memoryStream.WriteByte((byte)spr\u238D.ᜀ(-159, 8));
							memoryStream.WriteByte(97);
							memoryStream.WriteByte((byte)spr\u238D.ᜀ(num4, 8));
							memoryStream.WriteByte((byte)num4);
							int num6;
							memoryStream.WriteByte((byte)num6);
							int num7 = num8;
							num2 = 7;
							continue;
						}
						case 5:
						{
							if (num9 == 0)
							{
								num2 = 25;
								continue;
							}
							byte[] array;
							array[0] = (byte)spr\u238D.ᜀ(-112, 8);
							array[1] = 144;
							array[2] = (byte)spr\u238D.ᜀ(0L);
							array[3] = (byte)spr\u238D.ᜀ(10L);
							array[4] = (byte)spr\u238D.ᜀ(num, 8);
							array[5] = (byte)num;
							int num10;
							array[6] = (byte)spr\u238D.ᜀ(num10, 24);
							array[7] = (byte)spr\u238D.ᜀ(num10, 16);
							array[8] = (byte)spr\u238D.ᜀ(num10, 8);
							array[9] = (byte)num10;
							array[10] = (byte)num9;
							array[11] = (byte)num11;
							goto IL_05F4;
						}
						case 6:
							goto IL_022B;
						case 7:
							goto IL_0718;
						case 8:
							this.ᜅ = this.ᜉ[num];
							num2 = 50;
							continue;
						case 9:
							memoryStream.Write(this.ᜎ[num][num12], 0, this.ᜎ[num][num12].Length);
							num2 = 23;
							continue;
						case 10:
							if (!this.ᜁ)
							{
								num2 = 9;
								continue;
							}
							goto IL_06BC;
						case 11:
							num++;
							num2 = 44;
							continue;
						case 12:
						{
							memoryStream.WriteByte((byte)spr\u238D.ᜀ(-159, 8));
							memoryStream.WriteByte(97);
							memoryStream.WriteByte((byte)spr\u238D.ᜀ(num4, 8));
							memoryStream.WriteByte((byte)num4);
							int num6;
							memoryStream.WriteByte((byte)num6++);
							int num7 = num8;
							num2 = 32;
							continue;
						}
						case 13:
							goto IL_063E;
						case 14:
							goto IL_0261;
						case 15:
							goto IL_047B;
						case 16:
							if (num >= this.ᜄ)
							{
								num2 = 27;
								continue;
							}
							num2 = 2;
							continue;
						case 17:
							if (num9 == 0)
							{
								num2 = 36;
								continue;
							}
							memoryStream.Write(new byte[CodestreamManipulator.ᜇ - 2], 0, CodestreamManipulator.ᜇ - 2);
							num2 = 33;
							continue;
						case 18:
							memoryStream.Write(this.ᜐ[num][num12], 0, 6);
							num2 = 42;
							continue;
						case 19:
						{
							int num7;
							if (num7 >= num12)
							{
								num2 = 6;
								continue;
							}
							memoryStream.Write(this.ᜎ[num][num7], 0, this.ᜎ[num][num7].Length);
							num7++;
							num2 = 41;
							continue;
						}
						case 20:
							if (num12 >= num13 + num14)
							{
								num2 = 46;
								continue;
							}
							num2 = 34;
							continue;
						case 21:
							if (!this.ᜀ)
							{
								num2 = 28;
								continue;
							}
							goto IL_06BC;
						case 22:
							goto IL_047B;
						case 23:
							goto IL_06BC;
						case 24:
							if (this.ᜅ <= num15)
							{
								num2 = 51;
								continue;
							}
							num2 = 45;
							continue;
						case 25:
						{
							byte[] array;
							int num10;
							array[6] = (byte)spr\u238D.ᜀ(num10, 24);
							array[7] = (byte)spr\u238D.ᜀ(num10, 16);
							array[8] = (byte)spr\u238D.ᜀ(num10, 8);
							array[9] = (byte)num10;
							array[10] = (byte)spr\u238D.ᜀ(0L);
							array[11] = (byte)num11;
							num2 = 14;
							continue;
						}
						case 26:
							goto IL_02C1;
						case 27:
							goto IL_034C;
						case 28:
							num2 = 10;
							continue;
						case 29:
							goto IL_0328;
						case 30:
							goto IL_0457;
						case 31:
							this.ᜈ = ((num11 > this.ᜈ) ? num11 : this.ᜈ);
							this.ᜌ[num] = new byte[num11][];
							num13 = 0;
							num8 = 0;
							num12 = 0;
							num9 = 0;
							num2 = 15;
							continue;
						case 32:
							goto IL_07CF;
						case 33:
							goto IL_04A1;
						case 34:
							if (!this.ᜂ)
							{
								num2 = 18;
								continue;
							}
							goto IL_0120;
						case 35:
							goto IL_0261;
						case 36:
							memoryStream.Write(this.ᜍ[num], 0, this.ᜍ[num].Length - 2);
							num2 = 48;
							continue;
						case 37:
						{
							int num7;
							if (num7 >= num12)
							{
								num2 = 47;
								continue;
							}
							memoryStream.Write(this.ᜎ[num][num7], 0, this.ᜎ[num][num7].Length);
							num7++;
							num2 = 39;
							continue;
						}
						case 38:
							if (this.ᜁ)
							{
								num2 = 40;
								continue;
							}
							goto IL_022B;
						case 39:
							goto IL_07CF;
						case 40:
						{
							num4 = 3;
							int num6 = 0;
							num12 = num8;
							num2 = 43;
							continue;
						}
						case 41:
							goto IL_0718;
						case 42:
							goto IL_0120;
						case 43:
							goto IL_063E;
						case 44:
							goto IL_0328;
						case 45:
							num3 = num15;
							goto IL_0605;
						case 46:
						{
							num13 += num14;
							byte[] array = memoryStream.ToArray();
							this.ᜌ[num][num9] = array;
							int num10 = (int)memoryStream.Length;
							num2 = 5;
							continue;
						}
						case 47:
							num4 = 3;
							num8 = num12;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_05F4;
							}
							if (false)
							{
							}
							num2 = 30;
							continue;
						case 48:
							goto IL_04A1;
						case 49:
							if (num14 <= 0)
							{
								num2 = 4;
								continue;
							}
							num5 = this.ᜎ[num][num12].Length;
							num2 = 3;
							continue;
						case 50:
							goto IL_04F2;
						case 51:
							num2 = 1;
							continue;
						case 52:
							if (num9 >= num11)
							{
								num2 = 11;
								continue;
							}
							num2 = 24;
							continue;
						}
						break;
						IL_0120:
						num2 = 21;
						continue;
						IL_022B:
						num8 = num12;
						int num16;
						num14 = num16;
						memoryStream.WriteByte((byte)spr\u238D.ᜀ(-109, 8));
						memoryStream.WriteByte(147);
						num12 = num13;
						num2 = 26;
						continue;
						IL_0261:
						memoryStream.SetLength(0L);
						num15 -= num14;
						num9++;
						num2 = 22;
						continue;
						IL_02C1:
						num2 = 20;
						continue;
						IL_0328:
						num2 = 16;
						continue;
						IL_0457:
						num4 += num5;
						num12++;
						num14--;
						num2 = 13;
						continue;
						IL_047B:
						num2 = 52;
						continue;
						IL_04A1:
						num2 = 38;
						continue;
						IL_04F2:
						num15 = this.ᜉ[num];
						num11 = (int)Math.Ceiling((double)num15 / (double)this.ᜅ);
						byte[][] array2 = this.ᜎ[num];
						num2 = 31;
						continue;
						IL_05F4:
						num2 = 35;
						continue;
						IL_0605:
						num16 = num3;
						num14 = num16;
						if (true)
						{
						}
						num2 = 17;
						continue;
						IL_063E:
						num2 = 49;
						continue;
						IL_06BC:
						memoryStream.Write(this.ᜏ[num][num12], 0, this.ᜏ[num][num12].Length);
						num12++;
						num2 = 0;
						continue;
						IL_0718:
						num2 = 19;
						continue;
						IL_07CF:
						num2 = 37;
					}
				}
				IL_034C:
				memoryStream.Close();
				return;
			}
			}
		}

		// Token: 0x0600646B RID: 25707 RVA: 0x004FFA60 File Offset: 0x004FEA60
		private void ᜀ(BufferedRandomAccessFile A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = this.ᜌ.Length;
					int[][] array = new int[num][];
					int num2 = 0;
					int num3 = 5;
					for (;;)
					{
						int num4;
						int num5;
						int num6;
						int num7;
						int num8;
						int num9;
						MemoryStream memoryStream;
						int[] array2;
						int num11;
						int num12;
						int num13;
						int num14;
						switch (num3)
						{
						case 0:
							goto IL_044E;
						case 1:
							if (true)
							{
							}
							if (num4 >= num)
							{
								num3 = 23;
								continue;
							}
							num3 = 61;
							continue;
						case 2:
							num5 = 0;
							num3 = 63;
							continue;
						case 3:
							goto IL_076A;
						case 4:
							num6 = this.ᜅ;
							goto IL_02CD;
						case 5:
							goto IL_0625;
						case 6:
							if (num4 >= this.ᜄ)
							{
								num3 = 41;
								continue;
							}
							num3 = 55;
							continue;
						case 7:
							goto IL_054E;
						case 8:
							if (num7 >= num8)
							{
								num3 = 30;
								continue;
							}
							num9 = this.ᜎ[num4][num7].Length;
							num3 = 57;
							continue;
						case 9:
							if (num5 != this.ᜌ[num4].Length - 1)
							{
								num3 = 49;
								continue;
							}
							num3 = 25;
							continue;
						case 10:
							num5 = 0;
							num3 = 31;
							continue;
						case 11:
							goto IL_07D8;
						case 12:
							goto IL_072C;
						case 13:
							if (num5 >= this.ᜈ)
							{
								num3 = 56;
								continue;
							}
							num4 = 0;
							num3 = 66;
							continue;
						case 14:
						{
							memoryStream = new MemoryStream();
							int num10 = 0;
							array2 = new int[num];
							num4 = 0;
							num3 = 28;
							continue;
						}
						case 15:
							goto IL_078E;
						case 16:
							num11 = array2[num4];
							goto IL_081C;
						case 17:
							goto IL_0890;
						case 18:
							if (num5 >= this.ᜈ)
							{
								num3 = 54;
								continue;
							}
							num4 = 0;
							num3 = 48;
							continue;
						case 19:
							goto IL_0677;
						case 20:
							if (this.ᜌ[num4].Length > num5)
							{
								num3 = 21;
								continue;
							}
							goto IL_0524;
						case 21:
							num12 = this.ᜎ[num4].Length;
							num3 = 9;
							continue;
						case 22:
						{
							memoryStream.WriteByte((byte)spr\u238D.ᜀ(-160, 8));
							memoryStream.WriteByte(96);
							memoryStream.WriteByte(0);
							memoryStream.WriteByte(0);
							memoryStream.WriteByte(0);
							num13 = 3;
							int num10;
							num10++;
							num4 = 0;
							num3 = 19;
							continue;
						}
						case 23:
							num5++;
							num3 = 7;
							continue;
						case 24:
							goto IL_0157;
						case 25:
							num6 = array2[num4];
							goto IL_02CD;
						case 26:
							num11 = this.ᜅ;
							goto IL_081C;
						case 27:
							if (num7 >= num8)
							{
								num3 = 47;
								continue;
							}
							array[num4][num5] += this.ᜎ[num4][num7].Length;
							num7++;
							num3 = 35;
							continue;
						case 28:
							goto IL_076A;
						case 29:
							if (num4 >= num)
							{
								num3 = 59;
								continue;
							}
							num3 = 20;
							continue;
						case 30:
							array2[num4] -= num14;
							num3 = 15;
							continue;
						case 31:
							goto IL_054E;
						case 32:
							goto IL_059B;
						case 33:
							goto IL_047A;
						case 34:
						{
							byte[] array3 = memoryStream.ToArray();
							num9 = array3.Length - 2;
							array3[2] = (byte)spr\u238D.ᜀ(num9, 8);
							array3[3] = (byte)num9;
							A_0.write(array3, 0, num9 + 2);
							memoryStream.SetLength(0L);
							memoryStream.WriteByte((byte)spr\u238D.ᜀ(-160, 8));
							memoryStream.WriteByte(96);
							memoryStream.WriteByte(0);
							memoryStream.WriteByte(0);
							int num10;
							memoryStream.WriteByte((byte)num10++);
							num13 = 3;
							num3 = 69;
							continue;
						}
						case 35:
							goto IL_059B;
						case 36:
							goto IL_0890;
						case 37:
							if (num2 >= num)
							{
								num3 = 64;
								continue;
							}
							array[num2] = new int[this.ᜈ];
							num2++;
							num3 = 65;
							continue;
						case 38:
							if (num5 >= this.ᜈ)
							{
								num3 = 22;
								continue;
							}
							num4 = 0;
							num3 = 44;
							continue;
						case 39:
							goto IL_0157;
						case 40:
							goto IL_0677;
						case 41:
							num5++;
							num3 = 17;
							continue;
						case 42:
						{
							byte[] array3 = this.ᜌ[num4][num5];
							num9 = array3.Length;
							A_0.write(array3, 0, num9);
							num3 = 45;
							continue;
						}
						case 43:
							goto IL_0859;
						case 44:
							goto IL_08F3;
						case 45:
							goto IL_06C0;
						case 46:
						{
							byte[] array3 = memoryStream.ToArray();
							num9 = array3.Length - 2;
							array3[2] = (byte)spr\u238D.ᜀ(num9, 8);
							array3[3] = (byte)num9;
							A_0.write(array3, 0, num9 + 2);
							memoryStream.SetLength(0L);
							memoryStream.WriteByte((byte)spr\u238D.ᜀ(-160, 8));
							memoryStream.WriteByte(96);
							memoryStream.WriteByte(0);
							memoryStream.WriteByte(0);
							int num10;
							memoryStream.WriteByte((byte)num10++);
							num13 = 3;
							num3 = 11;
							continue;
						}
						case 47:
							array2[num4] -= num14;
							num3 = 50;
							continue;
						case 48:
							goto IL_044E;
						case 49:
							num3 = 4;
							continue;
						case 50:
							goto IL_0524;
						case 51:
							if (num5 != this.ᜌ[num4].Length - 1)
							{
								num3 = 58;
								continue;
							}
							num3 = 16;
							continue;
						case 52:
							goto IL_0534;
						case 53:
							num12 = this.ᜎ[num4].Length;
							num3 = 51;
							continue;
						case 54:
						{
							byte[] array3 = memoryStream.ToArray();
							num9 = array3.Length - 2;
							array3[2] = (byte)spr\u238D.ᜀ(num9, 8);
							array3[3] = (byte)num9;
							A_0.write(array3, 0, num9 + 2);
							num3 = 43;
							continue;
						}
						case 55:
							if (this.ᜌ[num4].Length > num5)
							{
								num3 = 42;
								continue;
							}
							goto IL_06C0;
						case 56:
							goto IL_08B4;
						case 57:
							if (num13 + num9 > 65535)
							{
								num3 = 46;
								continue;
							}
							goto IL_07D8;
						case 58:
							num3 = 26;
							continue;
						case 59:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0534;
							default:
								if (false)
								{
								}
								num5++;
								num3 = 33;
								continue;
							}
							break;
						case 60:
							if (this.ᜀ)
							{
								num3 = 14;
								continue;
							}
							goto IL_0859;
						case 61:
							if (this.ᜌ[num4].Length > num5)
							{
								num3 = 53;
								continue;
							}
							goto IL_078E;
						case 62:
							if (num13 + 4 > 65535)
							{
								num3 = 34;
								continue;
							}
							goto IL_04C6;
						case 63:
							goto IL_047A;
						case 64:
							A_0.write(this.ᜋ, 0, this.ᜋ.Length);
							num3 = 60;
							continue;
						case 65:
							goto IL_0625;
						case 66:
							goto IL_072C;
						case 67:
							if (num4 >= num)
							{
								num3 = 2;
								continue;
							}
							array2[num4] = this.ᜎ[num4].Length;
							num4++;
							num3 = 3;
							continue;
						case 68:
							if (num4 >= num)
							{
								num3 = 10;
								continue;
							}
							array2[num4] = this.ᜎ[num4].Length;
							num4++;
							num3 = 40;
							continue;
						case 69:
							goto IL_04C6;
						}
						break;
						IL_0157:
						num3 = 8;
						continue;
						IL_02CD:
						num14 = num6;
						int num15 = num12 - array2[num4];
						num8 = num15 + num14;
						num7 = num15;
						num3 = 32;
						continue;
						IL_044E:
						num3 = 1;
						continue;
						IL_047A:
						num3 = 38;
						continue;
						IL_04C6:
						num9 = array[num4][num5];
						memoryStream.WriteByte((byte)spr\u238D.ᜀ(num9, 24));
						memoryStream.WriteByte((byte)spr\u238D.ᜀ(num9, 16));
						memoryStream.WriteByte((byte)spr\u238D.ᜀ(num9, 8));
						memoryStream.WriteByte((byte)num9);
						num13 += 4;
						num7 = num15;
						num3 = 24;
						continue;
						IL_0524:
						num4++;
						num3 = 52;
						continue;
						IL_054E:
						num3 = 18;
						continue;
						IL_059B:
						num3 = 27;
						continue;
						IL_0625:
						num3 = 37;
						continue;
						IL_0677:
						num3 = 68;
						continue;
						IL_06C0:
						num4++;
						num3 = 12;
						continue;
						IL_072C:
						num3 = 6;
						continue;
						IL_076A:
						num3 = 67;
						continue;
						IL_078E:
						num4++;
						num3 = 0;
						continue;
						IL_07D8:
						memoryStream.Write(this.ᜎ[num4][num7], 0, this.ᜎ[num4][num7].Length);
						num13 += this.ᜎ[num4][num7].Length;
						num7++;
						num3 = 39;
						continue;
						IL_081C:
						num14 = num11;
						num15 = num12 - array2[num4];
						num8 = num15 + num14;
						num3 = 62;
						continue;
						IL_0859:
						num5 = 0;
						num3 = 36;
						continue;
						IL_0890:
						num3 = 13;
						continue;
						IL_08F3:
						num3 = 29;
						continue;
						IL_0534:
						goto IL_08F3;
					}
				}
				IL_08B4:
				A_0.writeShort(-39);
				return;
			}
		}

		// Token: 0x0600646C RID: 25708 RVA: 0x00500434 File Offset: 0x004FF434
		// Note: this type is marked as 'beforefieldinit'.
		static CodestreamManipulator()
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
			CodestreamManipulator.ᜇ = 14;
		}

		// Token: 0x04004AA7 RID: 19111
		private byte \u2460\u0096\u00A1\u0094;

		// Token: 0x04004AA8 RID: 19112
		private bool ᜀ;

		// Token: 0x04004AA9 RID: 19113
		private bool ᜁ;

		// Token: 0x04004AAA RID: 19114
		private bool ᜂ;

		// Token: 0x04004AAB RID: 19115
		private bool ᜃ;

		// Token: 0x04004AAC RID: 19116
		private bool \u2593\u0089\u00A8\u00A4;

		// Token: 0x04004AAD RID: 19117
		private int ᜄ;

		// Token: 0x04004AAE RID: 19118
		private int ᜅ;

		// Token: 0x04004AAF RID: 19119
		private string ᜆ;

		// Token: 0x04004AB0 RID: 19120
		private static int ᜇ;

		// Token: 0x04004AB1 RID: 19121
		private int ᜈ;

		// Token: 0x04004AB2 RID: 19122
		private int[] ᜉ;

		// Token: 0x04004AB3 RID: 19123
		private int[] ᜊ;

		// Token: 0x04004AB4 RID: 19124
		private string[] \u25D8\u0099\u008C\u0080;

		// Token: 0x04004AB5 RID: 19125
		private byte[] ᜋ;

		// Token: 0x04004AB6 RID: 19126
		private byte[][][] ᜌ;

		// Token: 0x04004AB7 RID: 19127
		private byte[][] ᜍ;

		// Token: 0x04004AB8 RID: 19128
		private bool \u2593\u00AB\u009A\u0095;

		// Token: 0x04004AB9 RID: 19129
		private int \u25D9\u0088\u0094\u0085;

		// Token: 0x04004ABA RID: 19130
		private byte[][][] ᜎ;

		// Token: 0x04004ABB RID: 19131
		private byte[][][] ᜏ;

		// Token: 0x04004ABC RID: 19132
		private byte[][][] ᜐ;
	}
}
