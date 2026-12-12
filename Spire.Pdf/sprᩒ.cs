using System;

// Token: 0x02000930 RID: 2352
internal class sprᩒ : spr\u236D
{
	// Token: 0x06004825 RID: 18469 RVA: 0x0039CB74 File Offset: 0x0039BB74
	public sprᩒ(spr\u1A55 A_0)
	{
		this.ᜂ = A_0;
		this.ᜀ = false;
		this.ᜊ = A_0.\u1714 * A_0.\u1716;
		if (A_0.\u1733 == 2)
		{
			this.ᜃ = true;
			this.ᜈ = new byte[this.ᜊ];
		}
		else
		{
			this.ᜃ = false;
		}
		this.ᜁ();
	}

	// Token: 0x06004826 RID: 18470 RVA: 0x0039CBDC File Offset: 0x0039BBDC
	public override void ᜀ()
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
		this.ᜉ = false;
		this.ᜋ = this.ᜂ.\u1715;
	}

	// Token: 0x06004827 RID: 18471 RVA: 0x0039CC30 File Offset: 0x0039BC30
	public override void ᜀ(sprừ[] A_0, ref int A_1, int A_2, byte[][] A_3, ref int A_4, int A_5)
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
			if (!this.ᜃ)
			{
				this.ᜀ(A_0, ref A_1, A_3, ref A_4);
				return;
			}
			break;
		}
		this.ᜀ(A_0, ref A_1, A_3, ref A_4, A_5);
	}

	// Token: 0x06004828 RID: 18472 RVA: 0x0039CC90 File Offset: 0x0039BC90
	private new void ᜀ(sprừ[] A_0, ref int A_1, byte[][] A_2, ref int A_3)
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
		this.ᜀ(A_0, A_1, A_2, A_3);
		A_3++;
		A_1++;
	}

	// Token: 0x06004829 RID: 18473 RVA: 0x0039CCE8 File Offset: 0x0039BCE8
	private new void ᜀ(sprừ[] A_0, ref int A_1, byte[][] A_2, ref int A_3, int A_4)
	{
		int num = 16;
		for (;;)
		{
			int num2;
			byte[][] array;
			switch (num)
			{
			case 0:
				goto IL_01F2;
			case 1:
				num2 = this.ᜋ;
				num = 10;
				continue;
			case 2:
				if (num2 > this.ᜋ)
				{
					num = 1;
					continue;
				}
				goto IL_01C2;
			case 3:
				if (num2 > A_4)
				{
					num = 5;
					continue;
				}
				goto IL_0086;
			case 4:
				if (num2 > 1)
				{
					num = 12;
					continue;
				}
				array[1] = this.ᜈ;
				this.ᜉ = true;
				num = 9;
				continue;
			case 5:
				num2 = A_4;
				num = 15;
				continue;
			case 6:
				if (!this.ᜉ)
				{
					num = 13;
					continue;
				}
				goto IL_01F2;
			case 7:
				goto IL_00DD;
			case 8:
				spr\u1BA7.ᜀ(new byte[][] { this.ᜈ }, 0, A_2, A_3, 1, this.ᜊ);
				num2 = 1;
				this.ᜉ = false;
				num = 7;
				continue;
			case 9:
				goto IL_0157;
			case 10:
				goto IL_01C2;
			case 11:
				goto IL_00DD;
			case 12:
				array[1] = A_2[A_3 + 1];
				num = 14;
				continue;
			case 13:
				IL_011D:
				A_1++;
				num = 0;
				continue;
			case 14:
				goto IL_0157;
			case 15:
				goto IL_0086;
			}
			if (this.ᜉ)
			{
				num = 8;
				continue;
			}
			num2 = 2;
			num = 2;
			continue;
			IL_0086:
			array = new byte[2][];
			array[0] = A_2[A_3];
			num = 4;
			continue;
			IL_00DD:
			A_3 += num2;
			this.ᜋ -= num2;
			num = 6;
			continue;
			IL_01F2:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_011D;
			default:
				goto IL_0208;
			}
			IL_0157:
			this.ᜀ(A_0, A_1, array);
			num = 11;
			continue;
			IL_01C2:
			if (true)
			{
			}
			A_4 -= A_3;
			num = 3;
		}
		IL_0208:
		if (false)
		{
		}
	}

	// Token: 0x0600482A RID: 18474 RVA: 0x0039CF04 File Offset: 0x0039BF04
	private new void ᜀ(sprừ[] A_0, int A_1, byte[][] A_2, int A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				byte[] u = this.ᜂ.\u1736;
				int u2 = this.ᜂ.\u1737;
				int num5 = this.ᜂ.\u1714 >> 1;
				int num6 = 4;
				for (;;)
				{
					switch (num6)
					{
					case 0:
						return;
					case 1:
						goto IL_009E;
					case 2:
					{
						int num7 = (int)A_0[1].ᜀ(A_1)[num2];
						int num8 = (int)A_0[2].ᜀ(A_1)[num3];
						int num9 = this.ᜄ[num8];
						int num10 = spr\u1BA7.ᜃ(this.ᜇ[num7] + this.ᜆ[num8], 16);
						int num11 = this.ᜅ[num7];
						int num12 = (int)A_0[0].ᜀ(A_1)[num];
						A_2[A_3][num4] = u[u2 + num12 + num9];
						A_2[A_3][num4 + 1] = u[u2 + num12 + num10];
						A_2[A_3][num4 + 2] = u[u2 + num12 + num11];
						num6 = 0;
						continue;
					}
					case 3:
						num6 = 6;
						continue;
					case 4:
						goto IL_009E;
					case 5:
					{
						if (num5 <= 0)
						{
							num6 = 3;
							continue;
						}
						int num13 = (int)A_0[1].ᜀ(A_1)[num2];
						num2++;
						int num14 = (int)A_0[2].ᜀ(A_1)[num3];
						num3++;
						int num15 = this.ᜄ[num14];
						int num16 = spr\u1BA7.ᜃ(this.ᜇ[num13] + this.ᜆ[num14], 16);
						int num17 = this.ᜅ[num13];
						int num18 = (int)A_0[0].ᜀ(A_1)[num];
						num++;
						A_2[A_3][num4] = u[u2 + num18 + num15];
						A_2[A_3][num4 + 1] = u[u2 + num18 + num16];
						A_2[A_3][num4 + 2] = u[u2 + num18 + num17];
						num4 += 3;
						num18 = (int)A_0[0].ᜀ(A_1)[num];
						num++;
						A_2[A_3][num4] = u[u2 + num18 + num15];
						A_2[A_3][num4 + 1] = u[u2 + num18 + num16];
						A_2[A_3][num4 + 2] = u[u2 + num18 + num17];
						num4 += 3;
						num5--;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num6 = 1;
							continue;
						}
						break;
					}
					case 6:
						if ((this.ᜂ.\u1714 & 1) != 0)
						{
							num6 = 2;
							continue;
						}
						return;
					}
					break;
					IL_009E:
					num6 = 5;
				}
			}
			return;
		}
	}

	// Token: 0x0600482B RID: 18475 RVA: 0x0039D1A0 File Offset: 0x0039C1A0
	private new void ᜀ(sprừ[] A_0, int A_1, byte[][] A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = A_1 * 2;
				int num2 = 0;
				int num3 = A_1 * 2 + 1;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				int num8 = 0;
				byte[] u = this.ᜂ.\u1736;
				int u2 = this.ᜂ.\u1737;
				int num9 = this.ᜂ.\u1714 >> 1;
				int num10 = 3;
				for (;;)
				{
					switch (num10)
					{
					case 0:
						num10 = 4;
						continue;
					case 1:
						goto IL_00C2;
					case 2:
					{
						int num11 = (int)A_0[1].ᜀ(A_1)[num5];
						int num12 = (int)A_0[2].ᜀ(A_1)[num6];
						int num13 = this.ᜄ[num12];
						int num14 = spr\u1BA7.ᜃ(this.ᜇ[num11] + this.ᜆ[num12], 16);
						int num15 = this.ᜅ[num11];
						int num16 = (int)A_0[0].ᜀ(num)[num2];
						A_2[0][num7] = u[u2 + num16 + num13];
						A_2[0][num7 + 1] = u[u2 + num16 + num14];
						A_2[0][num7 + 2] = u[u2 + num16 + num15];
						num16 = (int)A_0[0].ᜀ(num3)[num4];
						A_2[1][num8] = u[u2 + num16 + num13];
						A_2[1][num8 + 1] = u[u2 + num16 + num14];
						A_2[1][num8 + 2] = u[u2 + num16 + num15];
						num10 = 6;
						continue;
					}
					case 3:
						goto IL_00C2;
					case 4:
						if (true)
						{
						}
						if ((this.ᜂ.\u1714 & 1) != 0)
						{
							num10 = 2;
							continue;
						}
						return;
					case 5:
					{
						if (num9 <= 0)
						{
							num10 = 0;
							continue;
						}
						int num17 = (int)A_0[1].ᜀ(A_1)[num5];
						num5++;
						int num18 = (int)A_0[2].ᜀ(A_1)[num6];
						num6++;
						int num19 = this.ᜄ[num18];
						int num20 = spr\u1BA7.ᜃ(this.ᜇ[num17] + this.ᜆ[num18], 16);
						int num21 = this.ᜅ[num17];
						int num22 = (int)A_0[0].ᜀ(num)[num2];
						num2++;
						A_2[0][num7] = u[u2 + num22 + num19];
						A_2[0][num7 + 1] = u[u2 + num22 + num20];
						A_2[0][num7 + 2] = u[u2 + num22 + num21];
						num7 += 3;
						num22 = (int)A_0[0].ᜀ(num)[num2];
						num2++;
						A_2[0][num7] = u[u2 + num22 + num19];
						A_2[0][num7 + 1] = u[u2 + num22 + num20];
						A_2[0][num7 + 2] = u[u2 + num22 + num21];
						num7 += 3;
						num22 = (int)A_0[0].ᜀ(num3)[num4];
						num4++;
						A_2[1][num8] = u[u2 + num22 + num19];
						A_2[1][num8 + 1] = u[u2 + num22 + num20];
						A_2[1][num8 + 2] = u[u2 + num22 + num21];
						num8 += 3;
						num22 = (int)A_0[0].ᜀ(num3)[num4];
						num4++;
						A_2[1][num8] = u[u2 + num22 + num19];
						A_2[1][num8 + 1] = u[u2 + num22 + num20];
						A_2[1][num8 + 2] = u[u2 + num22 + num21];
						num8 += 3;
						num9--;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num10 = 1;
							continue;
						}
						break;
					}
					case 6:
						return;
					}
					break;
					IL_00C2:
					num10 = 5;
				}
			}
			return;
		}
	}

	// Token: 0x0600482C RID: 18476 RVA: 0x0039D53C File Offset: 0x0039C53C
	private void ᜁ()
	{
		for (;;)
		{
			this.ᜄ = new int[256];
			this.ᜅ = new int[256];
			this.ᜆ = new int[256];
			this.ᜇ = new int[256];
			int num = 0;
			int num2 = -128;
			int num3 = 3;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (num > 255)
					{
						num3 = 1;
						continue;
					}
					goto IL_00B1;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B1;
					default:
						goto IL_00A6;
					}
					break;
				case 2:
					goto IL_0072;
				case 3:
					if (true)
					{
					}
					goto IL_0072;
				}
				break;
				IL_0072:
				num3 = 0;
				continue;
				IL_00B1:
				this.ᜄ[num] = spr\u1BA7.ᜃ(sprᩒ.ᜀ(1.402) * num2 + 32768, 16);
				this.ᜅ[num] = spr\u1BA7.ᜃ(sprᩒ.ᜀ(1.772) * num2 + 32768, 16);
				this.ᜆ[num] = -sprᩒ.ᜀ(0.71414) * num2;
				this.ᜇ[num] = -sprᩒ.ᜀ(0.34414) * num2 + 32768;
				num++;
				num2++;
				num3 = 2;
			}
		}
		IL_00A6:
		if (false)
		{
		}
	}

	// Token: 0x0600482D RID: 18477 RVA: 0x0039D6A0 File Offset: 0x0039C6A0
	private new static int ᜀ(double A_0)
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
		return (int)(A_0 * 65536.0 + 0.5);
	}

	// Token: 0x04003473 RID: 13427
	private new const int ᜀ = 16;

	// Token: 0x04003474 RID: 13428
	private const int ᜁ = 32768;

	// Token: 0x04003475 RID: 13429
	private new spr\u1A55 ᜂ;

	// Token: 0x04003476 RID: 13430
	private bool ᜃ;

	// Token: 0x04003477 RID: 13431
	private int[] ᜄ;

	// Token: 0x04003478 RID: 13432
	private int[] ᜅ;

	// Token: 0x04003479 RID: 13433
	private int[] ᜆ;

	// Token: 0x0400347A RID: 13434
	private int[] ᜇ;

	// Token: 0x0400347B RID: 13435
	private byte[] ᜈ;

	// Token: 0x0400347C RID: 13436
	private bool ᜉ;

	// Token: 0x0400347D RID: 13437
	private int ᜊ;

	// Token: 0x0400347E RID: 13438
	private int ᜋ;
}
