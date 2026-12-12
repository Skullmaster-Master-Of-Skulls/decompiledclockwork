using System;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x020009B7 RID: 2487
internal class spr\u240A
{
	// Token: 0x06004CC0 RID: 19648 RVA: 0x003E6940 File Offset: 0x003E5940
	private static byte[] ᜀ(sprᱮ[] A_0, ushort A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			MemoryStream memoryStream = new MemoryStream();
			byte[] array;
			try
			{
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				try
				{
					for (;;)
					{
						uint num = (uint)(A_1 / 2);
						int num2 = 0;
						int num3 = 1;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								goto IL_00B0;
							case 1:
								goto IL_0085;
							case 2:
								if ((long)num2 >= (long)((ulong)num))
								{
									num3 = 3;
									continue;
								}
								binaryWriter.Write(sprᱮ.ᜀ(A_0[num2]));
								num2++;
								num3 = 4;
								continue;
							case 3:
								array = memoryStream.ToArray();
								num3 = 0;
								continue;
							case 4:
								goto IL_0085;
							}
							break;
							IL_0085:
							num3 = 2;
						}
					}
					IL_00B0:;
				}
				finally
				{
					for (;;)
					{
						int num3 = 2;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								goto IL_00F0;
							case 1:
								((IDisposable)binaryWriter).Dispose();
								num3 = 0;
								continue;
							}
							if (binaryWriter == null)
							{
								break;
							}
							num3 = 1;
						}
						IL_00F2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_0108;
						}
						IL_00F0:
						goto IL_00F2;
					}
					IL_0108:
					if (false)
					{
					}
				}
			}
			finally
			{
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_014A;
					case 1:
						((IDisposable)memoryStream).Dispose();
						num3 = 0;
						continue;
					}
					if (memoryStream == null)
					{
						break;
					}
					num3 = 1;
				}
				IL_014A:;
			}
			return array;
		}
		}
	}

	// Token: 0x06004CC1 RID: 19649 RVA: 0x003E6AB8 File Offset: 0x003E5AB8
	internal static spr\u240A.ᜃ ᜀ(Stream A_0, uint A_1)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			spr\u240A.ᜃ ᜃ;
			ushort num10;
			sprᱮ[] array2;
			ushort num11;
			sprᱮ[] array3;
			ushort num12;
			sprᱮ[] array4;
			ushort num13;
			sprᱮ[] array5;
			for (;;)
			{
				ᜃ = new spr\u240A.ᜃ();
				ᜃ.ᜁ = A_1;
				ᜃ.ᜂ = 131073U;
				ᜃ.ᜃ = 0U;
				int num2 = 38;
				for (;;)
				{
					int num4;
					int num8;
					switch (num2)
					{
					case 0:
						goto IL_0404;
					case 1:
					{
						string text;
						if (!(text == PdfNamedAction.b("\uec81\ue583\ueb85\ued87", num)))
						{
							num2 = 73;
							continue;
						}
						num2 = 71;
						continue;
					}
					case 2:
					{
						uint num3;
						if (A_1 >= num3)
						{
							num2 = 25;
							continue;
						}
						goto IL_0791;
					}
					case 3:
					{
						uint num3;
						spr\u240A.ᜁ ᜁ;
						if (A_1 < num3 + (uint)sprᱮ.ᜀ(ᜁ.ᜂ) + (uint)sprᱮ.ᜀ(ᜁ.ᜃ[num4].ᜅ) + (uint)sprᱮ.ᜀ(ᜁ.ᜃ[num4].ᜄ))
						{
							num2 = 72;
							continue;
						}
						ushort num5 = sprᱮ.ᜀ(ᜁ.ᜃ[num4].ᜄ);
						A_0.Seek((long)((ulong)(num3 + (uint)sprᱮ.ᜀ(ᜁ.ᜂ) + (uint)sprᱮ.ᜀ(ᜁ.ᜃ[num4].ᜅ))), SeekOrigin.Begin);
						BinaryReader binaryReader = new BinaryReader(A_0);
						sprᱮ[] array = new sprᱮ[(int)num5];
						int num6 = 0;
						num2 = 69;
						continue;
					}
					case 4:
					{
						spr\u240A.ᜁ ᜁ;
						if (sprᱮ.ᜀ(ᜁ.ᜃ[num4].ᜀ) == 3)
						{
							num2 = 50;
							continue;
						}
						goto IL_0315;
					}
					case 5:
					{
						spr\u240A.ᜁ ᜁ;
						if (sprᱮ.ᜀ(ᜁ.ᜃ[num4].ᜂ) == 1033)
						{
							num2 = 39;
							continue;
						}
						goto IL_0315;
					}
					case 6:
					{
						ushort num5;
						int num6;
						if (num6 >= (int)num5)
						{
							num2 = 14;
							continue;
						}
						BinaryReader binaryReader;
						sprᱮ[] array;
						array[num6] = sprᱮ.ᜀ(binaryReader.ReadUInt16());
						num6++;
						num2 = 41;
						continue;
					}
					case 7:
					{
						uint num3;
						uint num7;
						if (A_1 < num3 + num7)
						{
							num2 = 15;
							continue;
						}
						spr\u240A.ᜄ ᜄ;
						string @string = Encoding.ASCII.GetString(spr\u1D44.ᜀ(ᜄ.ᜅ[num8].ᜀ));
						num2 = 34;
						continue;
					}
					case 8:
						num2 = 1;
						continue;
					case 9:
						num2 = 55;
						continue;
					case 10:
					{
						ushort num9;
						switch (num9)
						{
						case 1:
						{
							ushort num5;
							num10 = num5;
							sprᱮ[] array;
							array2 = array;
							num2 = 57;
							continue;
						}
						case 2:
						{
							ushort num5;
							num11 = num5;
							sprᱮ[] array;
							array3 = array;
							num2 = 31;
							continue;
						}
						case 3:
							goto IL_0315;
						case 4:
						{
							ushort num5;
							num12 = num5;
							sprᱮ[] array;
							array4 = array;
							num2 = 53;
							continue;
						}
						case 5:
						{
							ushort num5;
							num13 = num5;
							sprᱮ[] array;
							array5 = array;
							num2 = 17;
							continue;
						}
						default:
							num2 = 12;
							continue;
						}
						break;
					}
					case 11:
						goto IL_0404;
					case 12:
						num2 = 16;
						continue;
					case 13:
					{
						spr\u240A.ᜄ ᜄ;
						if (num8 >= (int)sprᱮ.ᜀ(ᜄ.ᜁ))
						{
							num2 = 30;
							continue;
						}
						uint num3 = spr\u1D44.ᜁ(ᜄ.ᜅ[num8].ᜂ);
						uint num7 = spr\u1D44.ᜁ(ᜄ.ᜅ[num8].ᜃ);
						num2 = 2;
						continue;
					}
					case 14:
					{
						spr\u240A.ᜁ ᜁ;
						ushort num9 = sprᱮ.ᜀ(ᜁ.ᜃ[num4].ᜃ);
						num2 = 10;
						continue;
					}
					case 15:
						goto IL_0237;
					case 16:
						goto IL_0315;
					case 17:
						goto IL_0315;
					case 18:
						num2 = 40;
						continue;
					case 19:
					{
						spr\u240A.ᜁ ᜁ;
						if (sprᱮ.ᜀ(ᜁ.ᜃ[num4].ᜁ) == 1)
						{
							num2 = 33;
							continue;
						}
						goto IL_0315;
					}
					case 20:
					{
						uint num3;
						if (A_1 < num3 + 54U)
						{
							num2 = 60;
							continue;
						}
						bool flag = true;
						spr\u240A.ᜆ ᜆ = new spr\u240A.ᜆ();
						A_0.Seek((long)((ulong)num3), SeekOrigin.Begin);
						ᜆ.ᜀ(A_0);
						ᜃ.ᜌ = spr\u1D44.ᜁ(ᜆ.ᜂ);
						num2 = 48;
						continue;
					}
					case 21:
						goto IL_018C;
					case 22:
						goto IL_0498;
					case 23:
					{
						string text;
						if (!(text == PdfNamedAction.b("\uea81\ue183\ue785\uec87", num)))
						{
							num2 = 8;
							continue;
						}
						num2 = 20;
						continue;
					}
					case 24:
					{
						spr\u240A.ᜄ ᜄ;
						if ((ulong)A_1 < (ulong)((long)(12 + sprᱮ.ᜀ(ᜄ.ᜁ) * 16)))
						{
							num2 = 32;
							continue;
						}
						bool flag2 = false;
						bool flag = false;
						bool flag3 = false;
						array2 = null;
						num10 = 0;
						array3 = null;
						num11 = 0;
						array4 = null;
						num12 = 0;
						array5 = null;
						num13 = 0;
						num8 = 0;
						num2 = 70;
						continue;
					}
					case 25:
						num2 = 45;
						continue;
					case 26:
						goto IL_072E;
					case 27:
						num2 = 68;
						continue;
					case 28:
						goto IL_0310;
					case 29:
						goto IL_069F;
					case 30:
						goto IL_0917;
					case 31:
						goto IL_0315;
					case 32:
						goto IL_065A;
					case 33:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_072E;
						default:
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					case 34:
					{
						string text;
						string @string;
						if ((text = @string) != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0298;
					}
					case 35:
					{
						spr\u240A.ᜁ ᜁ;
						if (num4 >= (int)sprᱮ.ᜀ(ᜁ.ᜁ))
						{
							num2 = 51;
							continue;
						}
						num2 = 56;
						continue;
					}
					case 36:
						goto IL_08ED;
					case 37:
					{
						bool flag3;
						if (!flag3)
						{
							num2 = 62;
							continue;
						}
						goto IL_0A08;
					}
					case 38:
					{
						if (A_1 < 12U)
						{
							num2 = 21;
							continue;
						}
						spr\u240A.ᜄ ᜄ = new spr\u240A.ᜄ();
						ᜄ.ᜀ(A_0);
						num2 = 24;
						continue;
					}
					case 39:
						num2 = 3;
						continue;
					case 40:
					{
						bool flag;
						if (flag)
						{
							num2 = 61;
							continue;
						}
						goto IL_032C;
					}
					case 41:
						goto IL_06C1;
					case 42:
					{
						spr\u240A.ᜀ ᜀ;
						ᜃ.ᜆ = (byte)(sprᱮ.ᜀ(ᜀ.\u1713) & 1);
						ᜃ.ᜇ = (uint)sprᱮ.ᜀ(ᜀ.ᜂ);
						ᜃ.ᜈ = 0;
						int num14 = 0;
						num2 = 47;
						continue;
					}
					case 43:
						num2 = 23;
						continue;
					case 44:
						goto IL_0298;
					case 45:
					{
						uint num7;
						if (A_1 >= num7)
						{
							num2 = 26;
							continue;
						}
						goto IL_0791;
					}
					case 46:
						goto IL_050D;
					case 47:
						goto IL_0498;
					case 48:
						goto IL_0298;
					case 49:
					{
						int num15 = 0;
						num2 = 54;
						continue;
					}
					case 50:
						num2 = 19;
						continue;
					case 51:
						goto IL_0298;
					case 52:
						goto IL_02E8;
					case 53:
						goto IL_0315;
					case 54:
						goto IL_069F;
					case 55:
					{
						string text;
						if (!(text == PdfNamedAction.b("춁힃ꦅ몇", num)))
						{
							num2 = 43;
							continue;
						}
						num2 = 67;
						continue;
					}
					case 56:
					{
						uint num3;
						if ((ulong)A_1 < (ulong)(num3 + 6U) + (ulong)((long)((num4 + 1) * 12)))
						{
							num2 = 52;
							continue;
						}
						num2 = 4;
						continue;
					}
					case 57:
						goto IL_0315;
					case 58:
					{
						int num16;
						if (num16 >= 10)
						{
							num2 = 42;
							continue;
						}
						spr\u240A.ᜀ ᜀ;
						ᜃ.ᜄ[num16] = ᜀ.ᜐ[num16];
						num16++;
						num2 = 66;
						continue;
					}
					case 59:
						goto IL_0617;
					case 60:
						goto IL_0813;
					case 61:
						num2 = 37;
						continue;
					case 62:
						goto IL_032C;
					case 63:
					{
						bool flag2;
						if (flag2)
						{
							num2 = 18;
							continue;
						}
						goto IL_032C;
					}
					case 64:
					{
						int num15;
						if (num15 >= 2)
						{
							num2 = 27;
							continue;
						}
						spr\u240A.ᜀ ᜀ;
						ᜃ.ᜋ[num15] = spr\u1D44.ᜁ(ᜀ.\u171B[num15]);
						num15++;
						num2 = 29;
						continue;
					}
					case 65:
					{
						int num14;
						if (num14 >= 4)
						{
							num2 = 49;
							continue;
						}
						spr\u240A.ᜀ ᜀ;
						ᜃ.ᜊ[num14] = spr\u1D44.ᜁ(ᜀ.ᜑ[num14]);
						num14++;
						num2 = 22;
						continue;
					}
					case 66:
						goto IL_050D;
					case 67:
					{
						uint num3;
						if (A_1 < num3 + 96U)
						{
							num2 = 28;
							continue;
						}
						bool flag2 = true;
						spr\u240A.ᜀ ᜀ = new spr\u240A.ᜀ();
						A_0.Seek((long)((ulong)num3), SeekOrigin.Begin);
						ᜀ.ᜀ(A_0);
						int num16 = 0;
						num2 = 46;
						continue;
					}
					case 68:
						goto IL_0298;
					case 69:
						goto IL_06C1;
					case 70:
						goto IL_08ED;
					case 71:
					{
						uint num3;
						if (A_1 < num3 + 6U)
						{
							num2 = 59;
							continue;
						}
						bool flag3 = true;
						spr\u240A.ᜁ ᜁ = new spr\u240A.ᜁ();
						A_0.Seek((long)((ulong)num3), SeekOrigin.Begin);
						ᜁ.ᜀ(A_0);
						num4 = 0;
						num2 = 0;
						continue;
					}
					case 72:
						goto IL_0293;
					case 73:
						num2 = 44;
						continue;
					}
					break;
					IL_0298:
					num2 = 63;
					continue;
					IL_0315:
					num4++;
					num2 = 11;
					continue;
					IL_032C:
					num8++;
					num2 = 36;
					continue;
					IL_0404:
					num2 = 35;
					continue;
					IL_0498:
					num2 = 65;
					continue;
					IL_050D:
					num2 = 58;
					continue;
					IL_069F:
					num2 = 64;
					continue;
					IL_06C1:
					num2 = 6;
					continue;
					IL_072E:
					num2 = 7;
					continue;
					IL_08ED:
					num2 = 13;
				}
			}
			IL_018C:
			return null;
			IL_0237:
			goto IL_0791;
			IL_0293:
			return null;
			IL_02E8:
			return null;
			IL_0310:
			if (true)
			{
			}
			return null;
			IL_0617:
			return null;
			IL_065A:
			return null;
			IL_0791:
			return null;
			IL_0813:
			return null;
			IL_0917:
			IL_0A08:
			ᜃ.ᜅ = 1;
			ᜃ.ᜉ = 20556;
			ᜃ.ᜍ[0] = 0U;
			ᜃ.ᜍ[1] = 0U;
			ᜃ.ᜍ[2] = 0U;
			ᜃ.ᜍ[3] = 0U;
			ᜃ.ᜎ = 0;
			ᜃ.ᜏ = num10;
			ᜃ.ᜐ = spr\u240A.ᜀ(array2, num10);
			ᜃ.\u1712 = num11;
			ᜃ.\u1713 = spr\u240A.ᜀ(array3, num11);
			ᜃ.\u1715 = num13;
			ᜃ.\u1716 = spr\u240A.ᜀ(array5, num13);
			ᜃ.\u1718 = num12;
			ᜃ.\u1719 = spr\u240A.ᜀ(array4, num12);
			ᜃ.ᜀ = (uint)(100 + num10 + num11 + num13 + num12) + A_1;
			return ᜃ;
		}
		}
	}

	// Token: 0x020009B8 RID: 2488
	internal class ᜃ
	{
		// Token: 0x06004CC3 RID: 19651 RVA: 0x003E7594 File Offset: 0x003E6594
		internal void ᜀ(BinaryWriter A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					A_0.Write(this.ᜀ);
					A_0.Write(this.ᜁ);
					A_0.Write(this.ᜂ);
					A_0.Write(this.ᜃ);
					A_0.Write(this.ᜄ);
					A_0.Write(this.ᜅ);
					A_0.Write(this.ᜆ);
					A_0.Write(this.ᜇ);
					A_0.Write(this.ᜈ);
					A_0.Write(this.ᜉ);
					uint[] array = this.ᜊ;
					int num = 0;
					int num2 = 21;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							A_0.Write(this.ᜎ);
							A_0.Write(this.ᜏ);
							num2 = 20;
							continue;
						case 1:
							goto IL_02DE;
						case 2:
							goto IL_0366;
						case 3:
							goto IL_025A;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0221;
							default:
								if (false)
								{
								}
								A_0.Write(this.ᜐ);
								num2 = 10;
								continue;
							}
							break;
						case 5:
							A_0.Write(this.\u1719);
							num2 = 9;
							continue;
						case 6:
							goto IL_029E;
						case 7:
						{
							int num3;
							uint[] array2;
							if (num3 >= array2.Length)
							{
								num2 = 0;
								continue;
							}
							uint num4 = array2[num3];
							A_0.Write(num4);
							num3++;
							num2 = 3;
							continue;
						}
						case 8:
						{
							uint[] array3 = this.ᜋ;
							int num5 = 0;
							num2 = 2;
							continue;
						}
						case 9:
							goto IL_0255;
						case 10:
							goto IL_01FD;
						case 11:
							goto IL_01D6;
						case 12:
							if (true)
							{
							}
							goto IL_0366;
						case 13:
							if (this.\u1718 != 0)
							{
								num2 = 5;
								continue;
							}
							goto IL_03CC;
						case 14:
							goto IL_025A;
						case 15:
							A_0.Write(this.\u1713);
							num2 = 1;
							continue;
						case 16:
							if (this.\u1715 != 0)
							{
								num2 = 18;
								continue;
							}
							goto IL_029E;
						case 17:
						{
							if (num >= array.Length)
							{
								num2 = 8;
								continue;
							}
							uint num6 = array[num];
							A_0.Write(num6);
							num++;
							num2 = 11;
							continue;
						}
						case 18:
							A_0.Write(this.\u1716);
							num2 = 6;
							continue;
						case 19:
						{
							uint[] array3;
							int num5;
							if (num5 >= array3.Length)
							{
								num2 = 22;
								continue;
							}
							uint num7 = array3[num5];
							A_0.Write(num7);
							num5++;
							num2 = 12;
							continue;
						}
						case 20:
							if (this.ᜏ != 0)
							{
								num2 = 4;
								continue;
							}
							goto IL_01FD;
						case 21:
							goto IL_01D6;
						case 22:
						{
							A_0.Write(this.ᜌ);
							uint[] array2 = this.ᜍ;
							int num3 = 0;
							num2 = 14;
							continue;
						}
						case 23:
							goto IL_0221;
						}
						break;
						IL_01D6:
						num2 = 17;
						continue;
						IL_01FD:
						A_0.Write(this.ᜑ);
						A_0.Write(this.\u1712);
						num2 = 23;
						continue;
						IL_0221:
						if (this.\u1712 != 0)
						{
							num2 = 15;
							continue;
						}
						goto IL_02DE;
						IL_025A:
						num2 = 7;
						continue;
						IL_029E:
						A_0.Write(this.\u1717);
						A_0.Write(this.\u1718);
						num2 = 13;
						continue;
						IL_02DE:
						A_0.Write(this.\u1714);
						A_0.Write(this.\u1715);
						num2 = 16;
						continue;
						IL_0366:
						num2 = 19;
					}
				}
				IL_0255:
				IL_03CC:
				A_0.Write(this.\u171A);
				A_0.Write(this.\u171B);
				return;
			}
		}

		// Token: 0x040036B8 RID: 14008
		internal uint ᜀ;

		// Token: 0x040036B9 RID: 14009
		internal uint ᜁ;

		// Token: 0x040036BA RID: 14010
		internal uint ᜂ;

		// Token: 0x040036BB RID: 14011
		internal uint ᜃ;

		// Token: 0x040036BC RID: 14012
		internal readonly byte[] ᜄ = new byte[10];

		// Token: 0x040036BD RID: 14013
		internal byte ᜅ;

		// Token: 0x040036BE RID: 14014
		internal byte ᜆ;

		// Token: 0x040036BF RID: 14015
		internal uint ᜇ;

		// Token: 0x040036C0 RID: 14016
		internal ushort ᜈ;

		// Token: 0x040036C1 RID: 14017
		internal ushort ᜉ;

		// Token: 0x040036C2 RID: 14018
		internal readonly uint[] ᜊ = new uint[4];

		// Token: 0x040036C3 RID: 14019
		internal readonly uint[] ᜋ = new uint[2];

		// Token: 0x040036C4 RID: 14020
		internal uint ᜌ;

		// Token: 0x040036C5 RID: 14021
		internal readonly uint[] ᜍ = new uint[4];

		// Token: 0x040036C6 RID: 14022
		internal ushort ᜎ;

		// Token: 0x040036C7 RID: 14023
		internal ushort ᜏ;

		// Token: 0x040036C8 RID: 14024
		internal byte[] ᜐ;

		// Token: 0x040036C9 RID: 14025
		internal ushort ᜑ;

		// Token: 0x040036CA RID: 14026
		internal ushort \u1712;

		// Token: 0x040036CB RID: 14027
		internal byte[] \u1713;

		// Token: 0x040036CC RID: 14028
		internal ushort \u1714;

		// Token: 0x040036CD RID: 14029
		internal ushort \u1715;

		// Token: 0x040036CE RID: 14030
		internal byte[] \u1716;

		// Token: 0x040036CF RID: 14031
		internal ushort \u1717;

		// Token: 0x040036D0 RID: 14032
		internal ushort \u1718;

		// Token: 0x040036D1 RID: 14033
		internal byte[] \u1719;

		// Token: 0x040036D2 RID: 14034
		internal ushort \u171A;

		// Token: 0x040036D3 RID: 14035
		internal ushort \u171B;
	}

	// Token: 0x020009B9 RID: 2489
	private class ᜅ
	{
		// Token: 0x06004CC5 RID: 19653 RVA: 0x003E79CC File Offset: 0x003E69CC
		internal void ᜀ(Stream A_0)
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
			BinaryReader binaryReader = new BinaryReader(A_0);
			this.ᜀ = spr\u1D44.ᜀ(binaryReader.ReadUInt32());
			this.ᜁ = spr\u1D44.ᜀ(binaryReader.ReadUInt32());
			this.ᜂ = spr\u1D44.ᜀ(binaryReader.ReadUInt32());
			this.ᜃ = spr\u1D44.ᜀ(binaryReader.ReadUInt32());
		}

		// Token: 0x040036D4 RID: 14036
		internal spr\u1D44 ᜀ;

		// Token: 0x040036D5 RID: 14037
		private spr\u1D44 ᜁ;

		// Token: 0x040036D6 RID: 14038
		internal spr\u1D44 ᜂ;

		// Token: 0x040036D7 RID: 14039
		internal spr\u1D44 ᜃ;
	}

	// Token: 0x020009BA RID: 2490
	private class ᜄ
	{
		// Token: 0x06004CC7 RID: 19655 RVA: 0x003E7A68 File Offset: 0x003E6A68
		internal void ᜀ(Stream A_0)
		{
			for (;;)
			{
				IL_0018:
				BinaryReader binaryReader = new BinaryReader(A_0);
				this.ᜀ = binaryReader.ReadUInt32();
				this.ᜁ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜂ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜃ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜄ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜅ = new spr\u240A.ᜅ[(int)sprᱮ.ᜀ(this.ᜁ)];
				int num = 0;
				for (;;)
				{
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							goto IL_009C;
						case 1:
						{
							if (num >= (int)sprᱮ.ᜀ(this.ᜁ))
							{
								num2 = 3;
								continue;
							}
							spr\u240A.ᜅ ᜅ = new spr\u240A.ᜅ();
							ᜅ.ᜀ(A_0);
							this.ᜅ[num] = ᜅ;
							num++;
							num2 = 2;
							continue;
						}
						case 2:
							goto IL_009C;
						case 3:
							goto IL_00CA;
						}
						goto IL_0018;
						IL_009C:
						num2 = 1;
					}
					IL_00CA:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00E0;
					}
				}
			}
			IL_00E0:
			if (false)
			{
			}
		}

		// Token: 0x040036D8 RID: 14040
		private uint ᜀ;

		// Token: 0x040036D9 RID: 14041
		internal sprᱮ ᜁ;

		// Token: 0x040036DA RID: 14042
		private sprᱮ ᜂ;

		// Token: 0x040036DB RID: 14043
		private sprᱮ ᜃ;

		// Token: 0x040036DC RID: 14044
		private sprᱮ ᜄ;

		// Token: 0x040036DD RID: 14045
		internal spr\u240A.ᜅ[] ᜅ;
	}

	// Token: 0x020009BB RID: 2491
	private class ᜀ
	{
		// Token: 0x06004CC9 RID: 19657 RVA: 0x003E7B98 File Offset: 0x003E6B98
		internal void ᜀ(Stream A_0)
		{
			BinaryReader binaryReader;
			for (;;)
			{
				binaryReader = new BinaryReader(A_0);
				this.ᜀ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜁ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜂ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜃ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜄ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜅ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜆ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜇ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜈ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜉ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜊ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜋ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜌ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜍ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜎ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜏ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜐ = binaryReader.ReadBytes(10);
				int num = 0;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num >= 4)
						{
							num2 = 7;
							continue;
						}
						goto IL_0245;
					case 1:
						goto IL_0272;
					case 2:
						goto IL_028F;
					case 3:
						goto IL_0291;
					case 4:
						goto IL_0272;
					case 5:
						goto IL_0291;
					case 6:
					{
						int num3;
						if (num3 >= 2)
						{
							num2 = 2;
							continue;
						}
						this.\u171B[num3] = spr\u1D44.ᜀ(binaryReader.ReadUInt32());
						num3++;
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					case 7:
					{
						this.\u1712 = binaryReader.ReadChars(4);
						this.\u1713 = sprᱮ.ᜀ(binaryReader.ReadUInt16());
						this.\u1714 = sprᱮ.ᜀ(binaryReader.ReadUInt16());
						this.\u1715 = sprᱮ.ᜀ(binaryReader.ReadUInt16());
						this.\u1716 = sprᱮ.ᜀ(binaryReader.ReadUInt16());
						this.\u1717 = sprᱮ.ᜀ(binaryReader.ReadUInt16());
						this.\u1718 = sprᱮ.ᜀ(binaryReader.ReadUInt16());
						this.\u1719 = sprᱮ.ᜀ(binaryReader.ReadUInt16());
						this.\u171A = sprᱮ.ᜀ(binaryReader.ReadUInt16());
						int num3 = 0;
						num2 = 4;
						continue;
					}
					}
					break;
					IL_0245:
					this.ᜑ[num] = spr\u1D44.ᜀ(binaryReader.ReadUInt32());
					num++;
					num2 = 5;
					continue;
					IL_0291:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0245;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					IL_0272:
					num2 = 6;
				}
			}
			IL_028F:
			this.\u171C = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.\u171D = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.\u171E = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.ᜟ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.ᜠ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
		}

		// Token: 0x040036DE RID: 14046
		private sprᱮ ᜀ;

		// Token: 0x040036DF RID: 14047
		private sprᱮ ᜁ;

		// Token: 0x040036E0 RID: 14048
		internal sprᱮ ᜂ;

		// Token: 0x040036E1 RID: 14049
		private sprᱮ ᜃ;

		// Token: 0x040036E2 RID: 14050
		private sprᱮ ᜄ;

		// Token: 0x040036E3 RID: 14051
		private sprᱮ ᜅ;

		// Token: 0x040036E4 RID: 14052
		private sprᱮ ᜆ;

		// Token: 0x040036E5 RID: 14053
		private sprᱮ ᜇ;

		// Token: 0x040036E6 RID: 14054
		private sprᱮ ᜈ;

		// Token: 0x040036E7 RID: 14055
		private sprᱮ ᜉ;

		// Token: 0x040036E8 RID: 14056
		private sprᱮ ᜊ;

		// Token: 0x040036E9 RID: 14057
		private sprᱮ ᜋ;

		// Token: 0x040036EA RID: 14058
		private sprᱮ ᜌ;

		// Token: 0x040036EB RID: 14059
		private sprᱮ ᜍ;

		// Token: 0x040036EC RID: 14060
		private sprᱮ ᜎ;

		// Token: 0x040036ED RID: 14061
		private sprᱮ ᜏ;

		// Token: 0x040036EE RID: 14062
		internal byte[] ᜐ = new byte[10];

		// Token: 0x040036EF RID: 14063
		internal readonly spr\u1D44[] ᜑ = new spr\u1D44[4];

		// Token: 0x040036F0 RID: 14064
		private char[] \u1712 = new char[4];

		// Token: 0x040036F1 RID: 14065
		internal sprᱮ \u1713;

		// Token: 0x040036F2 RID: 14066
		private sprᱮ \u1714;

		// Token: 0x040036F3 RID: 14067
		private sprᱮ \u1715;

		// Token: 0x040036F4 RID: 14068
		private sprᱮ \u1716;

		// Token: 0x040036F5 RID: 14069
		private sprᱮ \u1717;

		// Token: 0x040036F6 RID: 14070
		private sprᱮ \u1718;

		// Token: 0x040036F7 RID: 14071
		private sprᱮ \u1719;

		// Token: 0x040036F8 RID: 14072
		private sprᱮ \u171A;

		// Token: 0x040036F9 RID: 14073
		internal readonly spr\u1D44[] \u171B = new spr\u1D44[2];

		// Token: 0x040036FA RID: 14074
		private sprᱮ \u171C;

		// Token: 0x040036FB RID: 14075
		private sprᱮ \u171D;

		// Token: 0x040036FC RID: 14076
		private sprᱮ \u171E;

		// Token: 0x040036FD RID: 14077
		private sprᱮ ᜟ;

		// Token: 0x040036FE RID: 14078
		private sprᱮ ᜠ;
	}

	// Token: 0x020009BC RID: 2492
	private class ᜆ
	{
		// Token: 0x06004CCB RID: 19659 RVA: 0x003E7F0C File Offset: 0x003E6F0C
		internal void ᜀ(Stream A_0)
		{
			BinaryReader binaryReader;
			for (;;)
			{
				binaryReader = new BinaryReader(A_0);
				this.ᜀ = binaryReader.ReadUInt32();
				this.ᜁ = binaryReader.ReadUInt32();
				this.ᜂ = spr\u1D44.ᜀ(binaryReader.ReadUInt32());
				this.ᜃ = spr\u1D44.ᜀ(binaryReader.ReadUInt32());
				this.ᜄ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				this.ᜅ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
				int num = 0;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0113;
					case 1:
						goto IL_0115;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
						{
							if (false)
							{
							}
							int num3 = 0;
							num2 = 5;
							continue;
						}
						}
						break;
					case 3:
						if (num >= 2)
						{
							num2 = 2;
							continue;
						}
						this.ᜆ[num] = binaryReader.ReadUInt32();
						num++;
						num2 = 1;
						continue;
					case 4:
						goto IL_0115;
					case 5:
						goto IL_00EF;
					case 6:
					{
						int num3;
						if (num3 >= 2)
						{
							num2 = 0;
							continue;
						}
						this.ᜇ[num3] = binaryReader.ReadUInt32();
						num3++;
						if (true)
						{
						}
						num2 = 7;
						continue;
					}
					case 7:
						goto IL_00EF;
					}
					break;
					IL_00EF:
					num2 = 6;
					continue;
					IL_0115:
					num2 = 3;
				}
			}
			IL_0113:
			this.ᜈ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.ᜉ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.ᜊ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.ᜋ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.ᜌ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.ᜍ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.ᜎ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.ᜏ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.ᜐ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
		}

		// Token: 0x040036FF RID: 14079
		private uint ᜀ;

		// Token: 0x04003700 RID: 14080
		private uint ᜁ;

		// Token: 0x04003701 RID: 14081
		internal spr\u1D44 ᜂ;

		// Token: 0x04003702 RID: 14082
		private spr\u1D44 ᜃ;

		// Token: 0x04003703 RID: 14083
		private sprᱮ ᜄ;

		// Token: 0x04003704 RID: 14084
		private sprᱮ ᜅ;

		// Token: 0x04003705 RID: 14085
		private readonly uint[] ᜆ = new uint[2];

		// Token: 0x04003706 RID: 14086
		private readonly uint[] ᜇ = new uint[2];

		// Token: 0x04003707 RID: 14087
		private sprᱮ ᜈ;

		// Token: 0x04003708 RID: 14088
		private sprᱮ ᜉ;

		// Token: 0x04003709 RID: 14089
		private sprᱮ ᜊ;

		// Token: 0x0400370A RID: 14090
		private sprᱮ ᜋ;

		// Token: 0x0400370B RID: 14091
		private sprᱮ ᜌ;

		// Token: 0x0400370C RID: 14092
		private sprᱮ ᜍ;

		// Token: 0x0400370D RID: 14093
		private sprᱮ ᜎ;

		// Token: 0x0400370E RID: 14094
		private sprᱮ ᜏ;

		// Token: 0x0400370F RID: 14095
		private sprᱮ ᜐ;
	}

	// Token: 0x020009BD RID: 2493
	private class ᜂ
	{
		// Token: 0x06004CCD RID: 19661 RVA: 0x003E8130 File Offset: 0x003E7130
		internal void ᜀ(Stream A_0)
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
			BinaryReader binaryReader = new BinaryReader(A_0);
			this.ᜀ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.ᜁ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.ᜂ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.ᜃ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.ᜄ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.ᜅ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
		}

		// Token: 0x04003710 RID: 14096
		internal sprᱮ ᜀ;

		// Token: 0x04003711 RID: 14097
		internal sprᱮ ᜁ;

		// Token: 0x04003712 RID: 14098
		internal sprᱮ ᜂ;

		// Token: 0x04003713 RID: 14099
		internal sprᱮ ᜃ;

		// Token: 0x04003714 RID: 14100
		internal sprᱮ ᜄ;

		// Token: 0x04003715 RID: 14101
		internal sprᱮ ᜅ;
	}

	// Token: 0x020009BE RID: 2494
	private class ᜁ
	{
		// Token: 0x06004CCF RID: 19663 RVA: 0x003E81EC File Offset: 0x003E71EC
		internal void ᜀ(Stream A_0)
		{
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00B0:
				if (num >= (int)sprᱮ.ᜀ(this.ᜁ))
				{
					num2 = 2;
				}
				else
				{
					spr\u240A.ᜂ ᜂ = new spr\u240A.ᜂ();
					ᜂ.ᜀ(A_0);
					this.ᜃ[num] = ᜂ;
					num++;
					num2 = 0;
				}
				break;
			default:
				if (false)
				{
				}
				goto IL_0034;
			}
			for (;;)
			{
				IL_001E:
				switch (num2)
				{
				case 0:
					goto IL_00A5;
				case 1:
					goto IL_00B0;
				case 2:
					return;
				case 3:
					goto IL_00A5;
				}
				goto IL_0034;
				IL_00A5:
				num2 = 1;
			}
			return;
			IL_0034:
			if (true)
			{
			}
			BinaryReader binaryReader = new BinaryReader(A_0);
			this.ᜀ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.ᜁ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.ᜂ = sprᱮ.ᜀ(binaryReader.ReadUInt16());
			this.ᜃ = new spr\u240A.ᜂ[(int)sprᱮ.ᜀ(this.ᜁ)];
			num = 0;
			num2 = 3;
			goto IL_001E;
		}

		// Token: 0x04003716 RID: 14102
		internal sprᱮ ᜀ;

		// Token: 0x04003717 RID: 14103
		internal sprᱮ ᜁ;

		// Token: 0x04003718 RID: 14104
		internal sprᱮ ᜂ;

		// Token: 0x04003719 RID: 14105
		internal spr\u240A.ᜂ[] ᜃ;
	}
}
