using System;

// Token: 0x02000C34 RID: 3124
internal class spr\u1ACA
{
	// Token: 0x060060C2 RID: 24770 RVA: 0x004CE88C File Offset: 0x004CD88C
	public spr\u1ACA()
	{
		this.ᜃ = new byte[1024];
		this.ᜄ = new int[256];
		this.ᜅ = new int[256];
		this.ᜆ = new int[256];
		this.ᜇ = new int[256];
		this.ᜈ = new int[256];
	}

	// Token: 0x060060C3 RID: 24771 RVA: 0x004CE900 File Offset: 0x004CD900
	public void ᜀ(float[] A_0, float[] A_1)
	{
		switch (0)
		{
		default:
		{
			int num4;
			int num9;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_01AB:
				int num2;
				int num = spr\u1ACA.ᜀ(num2, A_1[4] - 128f, A_1[5] - 128f, 127f);
				int num3 = spr\u1ACA.ᜀ(num2, A_1[2] - 128f, A_1[3] - 128f, 127f);
				int num5;
				this.ᜄ[num4] = num5 * num + 32768 >> 16;
				int num6;
				this.ᜅ[num4] = num6 * num3 + 32768 >> 16;
				int num7;
				this.ᜆ[num4] = num7 * num;
				int num8;
				this.ᜇ[num4] = num8 * num3 + 32768;
				this.ᜈ[num4] = spr\u1ACA.ᜀ(num2 + 128, A_1[0], A_1[1], 255f);
				num4++;
				num2++;
				num9 = 4;
				break;
			}
			default:
				if (false)
				{
				}
				goto IL_0063;
			}
			int num20;
			for (;;)
			{
				IL_002C:
				switch (num9)
				{
				case 0:
					return;
				case 1:
					goto IL_0160;
				case 2:
				{
					int num10 = 512;
					int num11 = num10 + 512;
					int num12 = num10;
					num9 = 9;
					continue;
				}
				case 3:
					goto IL_0117;
				case 4:
					goto IL_0160;
				case 5:
				{
					int num11;
					int num12;
					if (num12 >= num11)
					{
						num9 = 6;
						continue;
					}
					this.ᜃ[num12] = byte.MaxValue;
					num12++;
					num9 = 3;
					continue;
				}
				case 6:
				{
					float num13 = A_0[0];
					float num14 = A_0[1];
					float num15 = A_0[2];
					float num16 = 2f - 2f * num13;
					int num5 = spr\u1ACA.ᜀ(num16);
					float num17 = num13 * num16 / num14;
					int num7 = -spr\u1ACA.ᜀ(num17);
					float num18 = 2f - 2f * num15;
					int num6 = spr\u1ACA.ᜀ(num18);
					float num19 = num15 * num18 / num14;
					int num8 = -spr\u1ACA.ᜀ(num19);
					num4 = 0;
					int num2 = -128;
					if (true)
					{
					}
					num9 = 1;
					continue;
				}
				case 7:
					if (num4 >= 256)
					{
						num9 = 0;
						continue;
					}
					goto IL_01AB;
				case 8:
					if (num20 >= 256)
					{
						num9 = 2;
						continue;
					}
					this.ᜃ[256 + num20] = (byte)num20;
					num20++;
					num9 = 11;
					continue;
				case 9:
					goto IL_0117;
				case 10:
					goto IL_013B;
				case 11:
					goto IL_013B;
				}
				goto IL_0063;
				IL_0117:
				num9 = 5;
				continue;
				IL_013B:
				num9 = 8;
				continue;
				IL_0160:
				num9 = 7;
			}
			return;
			IL_0063:
			Array.Clear(this.ᜃ, 0, 256);
			num20 = 0;
			num9 = 10;
			goto IL_002C;
		}
		}
	}

	// Token: 0x060060C4 RID: 24772 RVA: 0x004CEBCC File Offset: 0x004CDBCC
	public void ᜀ(int A_0, int A_1, int A_2, out int A_3, out int A_4, out int A_5)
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
		A_0 = spr\u1ACA.ᜀ(A_0, 255);
		A_1 = spr\u1ACA.ᜀ(A_1, 0, 255);
		A_2 = spr\u1ACA.ᜀ(A_2, 0, 255);
		A_3 = (int)this.ᜃ[256 + this.ᜈ[A_0] + this.ᜄ[A_2]];
		A_4 = (int)this.ᜃ[256 + this.ᜈ[A_0] + (this.ᜇ[A_1] + this.ᜆ[A_2] >> 16)];
		A_5 = (int)this.ᜃ[256 + this.ᜈ[A_0] + this.ᜅ[A_1]];
	}

	// Token: 0x060060C5 RID: 24773 RVA: 0x004CECA0 File Offset: 0x004CDCA0
	private static int ᜀ(float A_0)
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
		return (int)((double)(A_0 * 65536f) + 0.5);
	}

	// Token: 0x060060C6 RID: 24774 RVA: 0x004CECF0 File Offset: 0x004CDCF0
	private static int ᜀ(int A_0, float A_1, float A_2, float A_3)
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
		return (int)((float)(A_0 - (int)A_1) * A_3 / (((int)(A_2 - A_1) != 0) ? (A_2 - A_1) : 1f));
	}

	// Token: 0x060060C7 RID: 24775 RVA: 0x004CED48 File Offset: 0x004CDD48
	private static int ᜀ(int A_0, int A_1, int A_2)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_0058;
			case 2:
				num = 3;
				continue;
			case 3:
				if (A_0 <= A_2)
				{
					if (true)
					{
					}
					num = 1;
					continue;
				}
				return A_2;
			}
			if (A_0 < A_1)
			{
				goto IL_005A;
			}
			num = 2;
		}
		return A_2;
		IL_0058:
		return A_0;
		IL_005A:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return A_0;
		default:
			if (false)
			{
			}
			return A_1;
		}
	}

	// Token: 0x060060C8 RID: 24776 RVA: 0x004CEDCC File Offset: 0x004CDDCC
	private static int ᜀ(int A_0, int A_1)
	{
		if (A_0 > A_1)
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
				return A_1;
			}
		}
		if (true)
		{
		}
		return A_0;
	}

	// Token: 0x04004331 RID: 17201
	private const int ᜀ = 256;

	// Token: 0x04004332 RID: 17202
	private const int ᜁ = 16;

	// Token: 0x04004333 RID: 17203
	private const int ᜂ = 32768;

	// Token: 0x04004334 RID: 17204
	private byte[] ᜃ;

	// Token: 0x04004335 RID: 17205
	private int[] ᜄ;

	// Token: 0x04004336 RID: 17206
	private int[] ᜅ;

	// Token: 0x04004337 RID: 17207
	private int[] ᜆ;

	// Token: 0x04004338 RID: 17208
	private int[] ᜇ;

	// Token: 0x04004339 RID: 17209
	private int[] ᜈ;
}
