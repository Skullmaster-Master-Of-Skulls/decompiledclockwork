using System;
using Spire.Pdf.Actions;

// Token: 0x02000B10 RID: 2832
internal class spr\u24F8 : spr\u1A60
{
	// Token: 0x06005893 RID: 22675 RVA: 0x00472414 File Offset: 0x00471414
	internal spr\u24F8(sprᳳ A_0, bool A_1)
		: base(A_0)
	{
		this.ᜂ = A_1;
	}

	// Token: 0x06005894 RID: 22676 RVA: 0x00472448 File Offset: 0x00471448
	public override void ᜀ()
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			sprᜎ sprᜎ;
			for (;;)
			{
				base.ᜀ();
				this.ᜁ();
				short[] array = new short[4];
				this.\u171A.ᜀ(array);
				int num2 = this.ᜁ.ᜁ(array);
				array = new short[4];
				this.\u171A.ᜀ(array);
				int num3 = this.ᜁ.ᜁ(array);
				array = new short[4];
				this.\u171A.ᜀ(array);
				int num4 = this.ᜁ.ᜁ(array);
				array = new short[4];
				this.\u171A.ᜀ(array);
				int num5 = this.ᜁ.ᜁ(array);
				array = new short[2];
				this.\u171A.ᜀ(array);
				int num6 = this.ᜁ.ᜀ(array);
				array = new short[2];
				this.\u171A.ᜀ(array);
				int num7 = this.ᜁ.ᜀ(array);
				int[] array2 = this.\u1716.ᜁ();
				sprᨹ sprᨹ = this.\u171A.ᜃ(array2[0]);
				spr\u205C spr_u205C = (spr\u205C)sprᨹ;
				int num8 = 0;
				int num9 = 1;
				int num10 = 36;
				for (;;)
				{
					int[] array3;
					int num18;
					int num19;
					int num20;
					sprᜎ sprᜎ3;
					int num21;
					int num23;
					bool flag2;
					short[] array4;
					short[] array5;
					switch (num10)
					{
					case 0:
					{
						int num11;
						int num12;
						if (num11 + num12 >> 8 > 0)
						{
							num10 = 23;
							continue;
						}
						goto IL_050C;
					}
					case 1:
						goto IL_0208;
					case 2:
						goto IL_0490;
					case 3:
					{
						sprᜎ = spr_u205C.ᜂ()[0];
						int num13 = sprᜎ.ᜁ();
						int num12 = sprᜎ.ᜀ();
						bool flag = this.ᜀ.GetFlagValue(PdfNamedAction.b("춄\ud886쒈욊\udf8c", num)) != 0;
						int flagValue = this.ᜀ.GetFlagValue(PdfNamedAction.b("춄\ud886\udd88캊삌\udf8e\udd90튒솔튖", num));
						num10 = 21;
						continue;
					}
					case 4:
					{
						int num14;
						if (num14 >= num2)
						{
							num10 = 5;
							continue;
						}
						sprᜎ sprᜎ2;
						int num16;
						int num15 = sprᜎ2.ᜂ(num14, num16) ^ (array3[num9] & 1);
						array3[num9] = (array3[num9] << 1) | num15;
						num9++;
						num14++;
						num10 = 46;
						continue;
					}
					case 5:
					{
						int num16;
						num16++;
						num10 = 50;
						continue;
					}
					case 6:
					{
						int num17;
						num17++;
						num10 = 51;
						continue;
					}
					case 7:
					{
						int num17;
						if (num17 >= num3)
						{
							num10 = 20;
							continue;
						}
						num18 = num4 + num17 * num7;
						num19 = num5 + num17 * num6;
						num20 = 0;
						num10 = 26;
						continue;
					}
					case 8:
						sprᜎ3 = new sprᜎ(num2, num3, this.\u1718, this.\u1717, this.\u1719);
						sprᜎ3.ᜀ(0);
						num21 = 0;
						num10 = 34;
						continue;
					case 9:
						goto IL_0416;
					case 10:
					{
						int num22;
						if (num22 >> 8 < this.ᜀ)
						{
							num10 = 39;
							continue;
						}
						goto IL_050C;
					}
					case 11:
					{
						if (num23 >= num2)
						{
							num10 = 44;
							continue;
						}
						int num22 = num4 + num21 * num7 + num23 * num6;
						int num11 = num5 + num21 * num6 - num23 * num7;
						num10 = 24;
						continue;
					}
					case 12:
						if (flag2)
						{
							num10 = 8;
							continue;
						}
						goto IL_057B;
					case 13:
						goto IL_028A;
					case 14:
						goto IL_08C3;
					case 15:
						if (num21 >= num3)
						{
							num10 = 27;
							continue;
						}
						num23 = 0;
						num10 = 40;
						continue;
					case 16:
						goto IL_02BE;
					case 17:
						goto IL_07D0;
					case 18:
						goto IL_06D4;
					case 19:
						goto IL_06AF;
					case 20:
						num10 = 43;
						continue;
					case 21:
					{
						bool flag;
						if (!flag)
						{
							num10 = 31;
							continue;
						}
						goto IL_02BE;
					}
					case 22:
						if (num9 >= spr_u205C.ᜃ())
						{
							num10 = 3;
							continue;
						}
						num8++;
						num9 <<= 1;
						num10 = 18;
						continue;
					case 23:
						if (true)
						{
						}
						num10 = 35;
						continue;
					case 24:
					{
						int num13;
						int num22;
						if (num22 + num13 >> 8 > 0)
						{
							num10 = 48;
							continue;
						}
						goto IL_050C;
					}
					case 25:
						goto IL_0879;
					case 26:
						goto IL_0416;
					case 27:
						goto IL_057B;
					case 28:
						num10 = 52;
						continue;
					case 29:
						goto IL_0529;
					case 30:
						goto IL_089E;
					case 31:
					{
						int flagValue;
						this.\u1718.ᜀ(flagValue, null);
						this.\u1718.ᜅ();
						num10 = 16;
						continue;
					}
					case 32:
						if (num20 >= num2)
						{
							num10 = 6;
							continue;
						}
						num10 = 53;
						continue;
					case 33:
						goto IL_05DF;
					case 34:
						goto IL_0490;
					case 35:
					{
						int num11;
						if (num11 >> 8 >= this.ᜁ)
						{
							num10 = 37;
							continue;
						}
						goto IL_05DF;
					}
					case 36:
						goto IL_06D4;
					case 37:
						goto IL_050C;
					case 38:
					{
						int num24;
						if (num24 < 0)
						{
							num10 = 14;
							continue;
						}
						sprᜎ sprᜎ2 = new sprᜎ(num2, num3, this.\u1718, this.\u1717, this.\u1719);
						bool flag;
						int flagValue;
						sprᜎ2.ᜀ(flag, flagValue, false, flag2, sprᜎ3, array4, array5, -1);
						num9 = 0;
						int num16 = 0;
						num10 = 30;
						continue;
					}
					case 39:
						num10 = 0;
						continue;
					case 40:
						goto IL_0658;
					case 41:
					{
						int flagValue;
						array4[0] = ((flagValue <= 1) ? 3 : 2);
						array5[0] = -1;
						array4[1] = -3;
						array5[1] = -1;
						array4[2] = 2;
						array5[2] = -2;
						array4[3] = -2;
						array5[3] = -2;
						int num24 = num8 - 1;
						num10 = 1;
						continue;
					}
					case 42:
						goto IL_0208;
					case 43:
						if (this.ᜂ)
						{
							num10 = 17;
							continue;
						}
						goto IL_08F2;
					case 44:
						num21++;
						num10 = 2;
						continue;
					case 45:
					{
						int num24;
						num24--;
						num10 = 42;
						continue;
					}
					case 46:
						goto IL_06AF;
					case 47:
						goto IL_0658;
					case 48:
						num10 = 10;
						continue;
					case 49:
					{
						int num16;
						if (num16 >= num3)
						{
							num10 = 45;
							continue;
						}
						int num14 = 0;
						num10 = 19;
						continue;
					}
					case 50:
						goto IL_089E;
					case 51:
						goto IL_0879;
					case 52:
					{
						int num17;
						if (sprᜎ3.ᜂ(num17, num20) != 1)
						{
							num10 = 13;
							continue;
						}
						goto IL_0529;
					}
					case 53:
						if (flag2)
						{
							num10 = 28;
							continue;
						}
						goto IL_028A;
					}
					break;
					IL_0208:
					num10 = 38;
					continue;
					IL_028A:
					sprᜎ sprᜎ4 = spr_u205C.ᜂ()[array3[num9]];
					int flagValue2;
					sprᜎ.ᜀ(sprᜎ4, num18 >> 8, num19 >> 8, (long)flagValue2);
					num10 = 29;
					continue;
					IL_02BE:
					int flagValue3 = this.ᜀ.GetFlagValue(PdfNamedAction.b("춄\ud886춈캊쮌킎손\uda92추튖햘", num));
					sprᜎ = new sprᜎ(this.ᜀ, this.ᜁ, this.\u1718, this.\u1717, this.\u1719);
					sprᜎ.ᜀ(flagValue3);
					flag2 = this.ᜀ.GetFlagValue(PdfNamedAction.b("춄\ud886첈얊첌춎\udd90횒쪔쒖튘튚출", num)) != 0;
					sprᜎ3 = null;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
					{
						IL_08C3:
						flagValue2 = this.ᜀ.GetFlagValue(PdfNamedAction.b("춄\ud886쪈쒊삌춎캐\udc92얔", num));
						num9 = 0;
						int num17 = 0;
						num10 = 25;
						continue;
					}
					default:
						if (false)
						{
						}
						num10 = 12;
						continue;
					}
					IL_0416:
					num10 = 32;
					continue;
					IL_0490:
					num10 = 15;
					continue;
					IL_050C:
					sprᜎ3.ᜀ(num21, num23, 1);
					num10 = 33;
					continue;
					IL_0529:
					num18 += num6;
					num19 -= num7;
					num9++;
					num20++;
					num10 = 9;
					continue;
					IL_057B:
					array3 = new int[num2 * num3];
					array4 = new short[4];
					array5 = new short[4];
					num10 = 41;
					continue;
					IL_05DF:
					num23++;
					num10 = 47;
					continue;
					IL_0658:
					num10 = 11;
					continue;
					IL_06AF:
					num10 = 4;
					continue;
					IL_06D4:
					num10 = 22;
					continue;
					IL_0879:
					num10 = 7;
					continue;
					IL_089E:
					num10 = 49;
				}
			}
			IL_07D0:
			sprᰊ sprᰊ = this.\u171A.ᜅ(this.\u1716.ᜀ());
			sprᜎ sprᜎ5 = sprᰊ.ᜂ();
			int flagValue4 = this.ᜄ.GetFlagValue(PdfNamedAction.b("삄\udf86\udd88캊\udf8c솎킐\udf92쪔풖횘횚\udf9c횞\uefa0\ue2a2\uf1a4\ueea6\ue6a8\ue5aa\uf2ac\ue0ae\ue1b0\uf6b2\ue7b4\uf6b6\uedb8\uf4ba\uefbc", num));
			sprᜎ5.ᜀ(sprᜎ, this.ᜂ, this.ᜃ, (long)flagValue4);
			return;
			IL_08F2:
			sprᜎ.ᜈ = this.\u1716.ᜃ();
			this.\u171A.ᜀ(sprᜎ);
			return;
		}
		}
	}

	// Token: 0x06005895 RID: 22677 RVA: 0x00472D68 File Offset: 0x00471D68
	private new void ᜁ()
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
		short num = this.\u171A.ᜉ();
		this.ᜀ.setFlags((int)num);
	}

	// Token: 0x04003E68 RID: 15976
	private new spr\u24BA ᜀ = new spr\u24BA();

	// Token: 0x04003E69 RID: 15977
	private new sprῆ ᜁ = new sprῆ();

	// Token: 0x04003E6A RID: 15978
	private new bool ᜂ;
}
