using System;

// Token: 0x02000C57 RID: 3159
internal class sprᣥ : spr\u20D7
{
	// Token: 0x06006203 RID: 25091 RVA: 0x004DF728 File Offset: 0x004DE728
	public new int ᜀ(sprᝂ A_0, sprᮎ A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				num = 0;
				sprᡏ sprᡏ = new sprᡏ();
				spr\u22AD spr_u22AD = new spr\u22AD();
				spr\u21FA ᜅ = A_0.ᜅ;
				int num2 = 12;
				for (;;)
				{
					spr\u1AAF spr_u1AAF;
					int num5;
					int num6;
					uint num7;
					uint num8;
					uint num9;
					switch (num2)
					{
					case 0:
						goto IL_0575;
					case 1:
						goto IL_0412;
					case 2:
						if (A_3 != 0)
						{
							num2 = 19;
							continue;
						}
						goto IL_0337;
					case 3:
						goto IL_017E;
					case 4:
						ᜅ.ᜀ(A_1.ᜁ, A_1.ᜂ);
						num2 = 0;
						continue;
					case 5:
						goto IL_0450;
					case 6:
						if (A_2 != 0)
						{
							num2 = 17;
							continue;
						}
						goto IL_0105;
					case 7:
						goto IL_01A2;
					case 8:
						A_0.ᜂ = spr_u1AAF;
						num2 = 20;
						continue;
					case 9:
					{
						int num3 = 0;
						int num4 = 0;
						num2 = 23;
						continue;
					}
					case 10:
						num2 = 29;
						continue;
					case 11:
						goto IL_0337;
					case 12:
						if (A_1 != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_0575;
					case 13:
						if (A_3 != 0)
						{
							num2 = 33;
							continue;
						}
						goto IL_01A2;
					case 14:
						goto IL_01FF;
					case 15:
						goto IL_0129;
					case 16:
						goto IL_02C9;
					case 17:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_020B;
						default:
							if (false)
							{
							}
							num5 = 0;
							num6 = 0;
							num2 = 31;
							continue;
						}
						break;
					case 18:
						ᜅ.ᜀ(-A_1.ᜁ, -A_1.ᜂ);
						num2 = 37;
						continue;
					case 19:
						num7 *= (uint)A_3;
						num2 = 11;
						continue;
					case 20:
						goto IL_0229;
					case 21:
						if ((A_0.ᜆ & 1U) != 0U)
						{
							num2 = 35;
							continue;
						}
						goto IL_01D4;
					case 22:
						if (ᜅ != null)
						{
							num2 = 10;
							continue;
						}
						return num;
					case 23:
						goto IL_024C;
					case 24:
						goto IL_0105;
					case 25:
						if (num6 >= (int)ᜅ.ᜁ)
						{
							num2 = 7;
							continue;
						}
						ᜅ.ᜂ[num5].ᜂ /= (long)A_3;
						num6++;
						num5++;
						num2 = 1;
						continue;
					case 26:
						goto IL_01D4;
					case 27:
						if (true)
						{
						}
						num8 = (uint)((ulong)num8 * (ulong)((long)A_2));
						num9 = sprᩈ.ᜀ(num8, 4U);
						num2 = 3;
						continue;
					case 28:
					{
						int num3 = 0;
						int num4 = 0;
						num2 = 16;
						continue;
					}
					case 29:
						if (A_1 != null)
						{
							num2 = 18;
							continue;
						}
						return num;
					case 30:
						if (A_2 != 0)
						{
							num2 = 27;
							continue;
						}
						goto IL_017E;
					case 31:
						goto IL_01FF;
					case 32:
						goto IL_0412;
					case 33:
						num5 = 0;
						num6 = 0;
						num2 = 32;
						continue;
					case 34:
						if (num == 0)
						{
							num2 = 8;
							continue;
						}
						goto IL_0229;
					case 35:
						A_0.ᜆ = (uint)((ulong)A_0.ᜆ & 18446744073709551614UL);
						num2 = 26;
						continue;
					case 36:
						goto IL_024C;
					case 37:
						return num;
					case 38:
						goto IL_02C9;
					case 39:
						goto IL_020B;
					case 40:
					{
						int num4;
						if (num4 >= (int)ᜅ.ᜁ)
						{
							num2 = 5;
							continue;
						}
						int num3;
						ᜅ.ᜂ[num3].ᜁ *= (long)A_2;
						num4++;
						num3++;
						num2 = 38;
						continue;
					}
					case 41:
						if (A_3 != 0)
						{
							num2 = 9;
							continue;
						}
						goto IL_0129;
					case 42:
					{
						int num4;
						if (num4 >= (int)ᜅ.ᜁ)
						{
							num2 = 15;
							continue;
						}
						int num3;
						ᜅ.ᜂ[num3].ᜂ *= (long)A_3;
						num4++;
						num3++;
						num2 = 36;
						continue;
					}
					case 43:
						if (A_2 != 0)
						{
							num2 = 28;
							continue;
						}
						goto IL_0450;
					}
					break;
					IL_0105:
					num2 = 13;
					continue;
					IL_0129:
					num = new spr\u1AC1
					{
						\u1713 = ᜅ
					}.ᜀ(spr_u22AD);
					num2 = 6;
					continue;
					IL_017E:
					num2 = 2;
					continue;
					IL_01A2:
					ᜅ.ᜀ(sprᡏ.ᜀ, sprᡏ.ᜁ);
					num2 = 34;
					continue;
					IL_01D4:
					num9 = num8;
					num2 = 30;
					continue;
					IL_01FF:
					num2 = 39;
					continue;
					IL_020B:
					if (num6 >= (int)ᜅ.ᜁ)
					{
						num2 = 24;
						continue;
					}
					ᜅ.ᜂ[num5].ᜁ /= (long)A_2;
					num6++;
					num5++;
					num2 = 14;
					continue;
					IL_0229:
					num2 = 22;
					continue;
					IL_024C:
					num2 = 42;
					continue;
					IL_02C9:
					num2 = 40;
					continue;
					IL_0337:
					spr_u1AAF = new spr\u1AAF();
					spr_u1AAF.ᜆ = '\u0002';
					spr_u1AAF.ᜅ = 256;
					spr_u1AAF.ᜃ = (int)num8;
					spr_u1AAF.ᜂ = (int)num7;
					spr_u1AAF.ᜄ = (int)num9;
					A_0.ᜆ |= 1U;
					ᜅ.ᜀ(-sprᡏ.ᜀ, -sprᡏ.ᜁ);
					spr_u22AD.ᜀ = A_0.ᜁ;
					spr_u22AD.ᜁ = spr_u1AAF;
					spr_u22AD.ᜂ = ᜅ;
					spr_u22AD.ᜃ = 1;
					spr_u22AD.ᜁ.ᜀ = (int)(sprᡏ.ᜀ >> 6);
					spr_u22AD.ᜁ.ᜁ = (int)(sprᡏ.ᜁ >> 6);
					num2 = 43;
					continue;
					IL_0412:
					num2 = 25;
					continue;
					IL_0450:
					num2 = 41;
					continue;
					IL_0575:
					ᜅ.ᜀ(sprᡏ);
					sprᡏ.ᜀ = sprᩈ.ᜂ(sprᡏ.ᜀ);
					sprᡏ.ᜁ = sprᩈ.ᜂ(sprᡏ.ᜁ);
					sprᡏ.ᜂ = sprᩈ.ᜀ(sprᡏ.ᜂ);
					sprᡏ.ᜃ = sprᩈ.ᜀ(sprᡏ.ᜃ);
					num8 = (uint)(sprᡏ.ᜂ - sprᡏ.ᜀ >> 6);
					num7 = (uint)(sprᡏ.ᜃ - sprᡏ.ᜁ >> 6);
					spr_u1AAF = A_0.ᜂ;
					num2 = 21;
				}
			}
			return num;
		}
		}
	}
}
