using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x02000A1B RID: 2587
internal class sprᵯ
{
	// Token: 0x06004FE5 RID: 20453 RVA: 0x00407590 File Offset: 0x00406590
	public sprᵯ(spr\u207A A_0)
	{
		this.ᜁ = A_0;
		this.ᜂ = false;
		if (A_0.\u171A)
		{
			A_0.ᜀ(J_MESSAGE_CODE.JERR_CCIR601_NOTIMPL);
		}
		bool flag = true;
		for (int i = 0; i < A_0.ᜐ; i++)
		{
			spr\u2387 spr_u = A_0.ᜉ()[i];
			if (spr_u.ᜇ() == A_0.ᜨ && spr_u.ᜅ() == A_0.ᜩ)
			{
				if (A_0.\u171B != 0)
				{
					this.ᜀ[i] = sprᵯ.downSampleMethod.fullsize_smooth_downsampler;
					this.ᜂ = true;
				}
				else
				{
					this.ᜀ[i] = sprᵯ.downSampleMethod.fullsize_downsampler;
				}
			}
			else if (spr_u.ᜇ() * 2 == A_0.ᜨ && spr_u.ᜅ() == A_0.ᜩ)
			{
				flag = false;
				this.ᜀ[i] = sprᵯ.downSampleMethod.h2v1_downsampler;
			}
			else if (spr_u.ᜇ() * 2 == A_0.ᜨ && spr_u.ᜅ() * 2 == A_0.ᜩ)
			{
				if (A_0.\u171B != 0)
				{
					this.ᜀ[i] = sprᵯ.downSampleMethod.h2v2_smooth_downsampler;
					this.ᜂ = true;
				}
				else
				{
					this.ᜀ[i] = sprᵯ.downSampleMethod.h2v2_downsampler;
				}
			}
			else if (A_0.ᜨ % spr_u.ᜇ() == 0 && A_0.ᜩ % spr_u.ᜅ() == 0)
			{
				flag = false;
				this.ᜀ[i] = sprᵯ.downSampleMethod.int_downsampler;
			}
			else
			{
				A_0.ᜀ(J_MESSAGE_CODE.JERR_FRACT_SAMPLE_NOTIMPL);
			}
		}
		if (A_0.\u171B != 0 && !flag)
		{
			A_0.ᜀ(0, J_MESSAGE_CODE.JTRC_SMOOTH_NOTIMPL);
		}
	}

	// Token: 0x06004FE6 RID: 20454 RVA: 0x00407740 File Offset: 0x00406740
	public void ᜀ(byte[][][] A_0, int A_1, byte[][][] A_2, int A_3)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 11;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0092;
				case 1:
					goto IL_0092;
				case 2:
					return;
				case 3:
					goto IL_0124;
				case 4:
					goto IL_0092;
				case 5:
				{
					if (num >= this.ᜁ.ᜐ)
					{
						num2 = 2;
						continue;
					}
					int num3 = A_3 * this.ᜁ.ᜉ()[num].ᜅ();
					sprᵯ.downSampleMethod downSampleMethod = this.ᜀ[num];
					num2 = 8;
					continue;
				}
				case 6:
					if (true)
					{
					}
					num2 = 1;
					continue;
				case 7:
					goto IL_0092;
				case 8:
				{
					sprᵯ.downSampleMethod downSampleMethod;
					switch (downSampleMethod)
					{
					case sprᵯ.downSampleMethod.fullsize_smooth_downsampler:
					{
						int num3;
						this.ᜀ(num, A_0[num], A_1, A_2[num], num3);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num2 = 10;
							continue;
						}
						break;
					}
					case sprᵯ.downSampleMethod.fullsize_downsampler:
					{
						int num3;
						this.ᜄ(num, A_0[num], A_1, A_2[num], num3);
						num2 = 9;
						continue;
					}
					case sprᵯ.downSampleMethod.h2v1_downsampler:
					{
						int num3;
						this.ᜃ(num, A_0[num], A_1, A_2[num], num3);
						num2 = 4;
						continue;
					}
					case sprᵯ.downSampleMethod.h2v2_smooth_downsampler:
					{
						int num3;
						this.ᜁ(num, A_0[num], A_1, A_2[num], num3);
						num2 = 7;
						continue;
					}
					case sprᵯ.downSampleMethod.h2v2_downsampler:
					{
						int num3;
						this.ᜂ(num, A_0[num], A_1, A_2[num], num3);
						num2 = 12;
						continue;
					}
					case sprᵯ.downSampleMethod.int_downsampler:
					{
						int num3;
						this.ᜅ(num, A_0[num], A_1, A_2[num], num3);
						num2 = 0;
						continue;
					}
					default:
						num2 = 6;
						continue;
					}
					break;
				}
				case 9:
					goto IL_0092;
				case 10:
					goto IL_0092;
				case 11:
					goto IL_0124;
				case 12:
					goto IL_0092;
				}
				break;
				IL_0092:
				num++;
				num2 = 3;
				continue;
				IL_0124:
				num2 = 5;
			}
		}
	}

	// Token: 0x06004FE7 RID: 20455 RVA: 0x00407914 File Offset: 0x00406914
	public bool ᜀ()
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

	// Token: 0x06004FE8 RID: 20456 RVA: 0x00407958 File Offset: 0x00406958
	private void ᜅ(int A_0, byte[][] A_1, int A_2, byte[][] A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = this.ᜁ.ᜉ()[A_0].ᜀ() * 8;
				int num2 = this.ᜁ.ᜨ / this.ᜁ.ᜉ()[A_0].ᜇ();
				sprᵯ.ᜀ(A_1, A_2, this.ᜁ.ᜩ, this.ᜁ.ᜋ, num * num2);
				int num3 = this.ᜁ.ᜩ / this.ᜁ.ᜉ()[A_0].ᜅ();
				int num4 = num2 * num3;
				int num5 = num4 / 2;
				int num6 = 0;
				int num7 = 0;
				int num8 = 7;
				for (;;)
				{
					switch (num8)
					{
					case 0:
						goto IL_0199;
					case 1:
					{
						int num9;
						if (num9 >= num2)
						{
							num8 = 3;
							continue;
						}
						int num10;
						int num11;
						int num12;
						num10 += (int)A_1[A_2 + num6 + num11][num12 + num9];
						num9++;
						num8 = 13;
						continue;
					}
					case 2:
						if (num7 >= this.ᜁ.ᜉ()[A_0].ᜅ())
						{
							num8 = 14;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_013E;
						default:
						{
							if (false)
							{
							}
							int num13 = 0;
							int num12 = 0;
							num8 = 4;
							continue;
						}
						}
						break;
					case 3:
					{
						int num11;
						num11++;
						num8 = 12;
						continue;
					}
					case 4:
						goto IL_0199;
					case 5:
					{
						int num10;
						int num13;
						A_3[A_4 + num7][num13] = (byte)((num10 + num5) / num4);
						num13++;
						int num12;
						num12 += num2;
						num8 = 0;
						continue;
					}
					case 6:
					{
						int num13;
						if (num13 >= num)
						{
							num8 = 8;
							continue;
						}
						int num10 = 0;
						int num11 = 0;
						goto IL_013E;
					}
					case 7:
						goto IL_01B8;
					case 8:
						num6 += num3;
						num7++;
						num8 = 11;
						continue;
					case 9:
						if (true)
						{
						}
						goto IL_01EE;
					case 10:
						goto IL_0229;
					case 11:
						goto IL_01B8;
					case 12:
						goto IL_0229;
					case 13:
						goto IL_01EE;
					case 14:
						return;
					case 15:
					{
						int num11;
						if (num11 >= num3)
						{
							num8 = 5;
							continue;
						}
						int num9 = 0;
						num8 = 9;
						continue;
					}
					}
					break;
					IL_013E:
					num8 = 10;
					continue;
					IL_0199:
					num8 = 6;
					continue;
					IL_01B8:
					num8 = 2;
					continue;
					IL_01EE:
					num8 = 1;
					continue;
					IL_0229:
					num8 = 15;
				}
			}
			return;
		}
	}

	// Token: 0x06004FE9 RID: 20457 RVA: 0x00407BDC File Offset: 0x00406BDC
	private void ᜄ(int A_0, byte[][] A_1, int A_2, byte[][] A_3, int A_4)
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
		spr\u1BA7.ᜀ(A_1, A_2, A_3, A_4, this.ᜁ.ᜩ, this.ᜁ.ᜋ);
		sprᵯ.ᜀ(A_3, A_4, this.ᜁ.ᜩ, this.ᜁ.ᜋ, this.ᜁ.ᜉ()[A_0].ᜀ() * 8);
	}

	// Token: 0x06004FEA RID: 20458 RVA: 0x00407C6C File Offset: 0x00406C6C
	private void ᜃ(int A_0, byte[][] A_1, int A_2, byte[][] A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = this.ᜁ.ᜉ()[A_0].ᜀ() * 8;
				sprᵯ.ᜀ(A_1, A_2, this.ᜁ.ᜩ, this.ᜁ.ᜋ, num * 2);
				int num2 = 0;
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						if (num2 >= this.ᜁ.ᜉ()[A_0].ᜅ())
						{
							num3 = 3;
							continue;
						}
						int num4 = 0;
						int num5 = 0;
						int num6 = 0;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0090;
						default:
							if (false)
							{
							}
							num3 = 6;
							continue;
						}
						break;
					}
					case 1:
						goto IL_0090;
					case 2:
						goto IL_00EA;
					case 3:
						return;
					case 4:
						goto IL_0092;
					case 5:
						num2++;
						num3 = 1;
						continue;
					case 6:
						if (true)
						{
						}
						goto IL_0092;
					case 7:
					{
						int num6;
						if (num6 >= num)
						{
							num3 = 5;
							continue;
						}
						int num4;
						int num5;
						A_3[A_4 + num2][num6] = (byte)((int)(A_1[A_2 + num2][num5] + A_1[A_2 + num2][num5 + 1]) + num4 >> 1);
						num4 ^= 1;
						num5 += 2;
						num6++;
						num3 = 4;
						continue;
					}
					}
					break;
					IL_0092:
					num3 = 7;
					continue;
					IL_00EA:
					num3 = 0;
					continue;
					IL_0090:
					goto IL_00EA;
				}
			}
			return;
		}
	}

	// Token: 0x06004FEB RID: 20459 RVA: 0x00407DD4 File Offset: 0x00406DD4
	private void ᜂ(int A_0, byte[][] A_1, int A_2, byte[][] A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0037:
				int num = this.ᜁ.ᜉ()[A_0].ᜀ() * 8;
				sprᵯ.ᜀ(A_1, A_2, this.ᜁ.ᜩ, this.ᜁ.ᜋ, num * 2);
				int num2 = 0;
				int num3 = 0;
				int num4;
				int num7;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_0126:
					int num5;
					int num6;
					A_3[A_4 + num3][num4] = (byte)((int)(A_1[A_2 + num2][num5] + A_1[A_2 + num2][num5 + 1] + A_1[A_2 + num2 + 1][num5] + A_1[A_2 + num2 + 1][num5 + 1]) + num6 >> 2);
					num6 ^= 3;
					num5 += 2;
					num4++;
					num7 = 4;
					break;
				}
				case 1:
					goto IL_0090;
				default:
					goto IL_0090;
				}
				for (;;)
				{
					IL_0010:
					switch (num7)
					{
					case 0:
						goto IL_00F7;
					case 1:
						if (true)
						{
						}
						goto IL_00F7;
					case 2:
						num2 += 2;
						num3++;
						num7 = 0;
						continue;
					case 3:
					{
						if (num3 >= this.ᜁ.ᜉ()[A_0].ᜅ())
						{
							num7 = 6;
							continue;
						}
						int num6 = 1;
						int num5 = 0;
						num4 = 0;
						num7 = 7;
						continue;
					}
					case 4:
						goto IL_00C2;
					case 5:
						if (num4 >= num)
						{
							num7 = 2;
							continue;
						}
						goto IL_0126;
					case 6:
						return;
					case 7:
						goto IL_00C2;
					}
					goto IL_0037;
					IL_00C2:
					num7 = 5;
					continue;
					IL_00F7:
					num7 = 3;
				}
				IL_0090:
				if (false)
				{
				}
				num7 = 1;
				goto IL_0010;
			}
			return;
		}
	}

	// Token: 0x06004FEC RID: 20460 RVA: 0x00407F64 File Offset: 0x00406F64
	private void ᜁ(int A_0, byte[][] A_1, int A_2, byte[][] A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0037:
				int num = this.ᜁ.ᜉ()[A_0].ᜀ() * 8;
				sprᵯ.ᜀ(A_1, A_2 - 1, this.ᜁ.ᜩ + 2, this.ᜁ.ᜋ, num * 2);
				int num2 = 16384 - this.ᜁ.\u171B * 80;
				int num3 = this.ᜁ.\u171B * 16;
				int num4 = 0;
				int num5 = 0;
				int num7;
				int num8;
				int num10;
				int num11;
				int num12;
				int num13;
				int num14;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_0367:
					int num6 = (int)(A_1[A_2 + num4][num7] + A_1[A_2 + num4][num7 + 1] + A_1[A_2 + num4 + 1][num8] + A_1[A_2 + num4 + 1][num8 + 1]);
					int num9 = (int)(A_1[A_2 + num4 - 1][num10] + A_1[A_2 + num4 - 1][num10 + 1] + A_1[A_2 + num4 + 2][num11] + A_1[A_2 + num4 + 2][num11 + 1] + A_1[A_2 + num4][num7 - 1] + A_1[A_2 + num4][num7 + 2] + A_1[A_2 + num4 + 1][num8 - 1] + A_1[A_2 + num4 + 1][num8 + 2]);
					num9 += num9;
					num9 += (int)(A_1[A_2 + num4 - 1][num10 - 1] + A_1[A_2 + num4 - 1][num10 + 2] + A_1[A_2 + num4 + 2][num11 - 1] + A_1[A_2 + num4 + 2][num11 + 2]);
					num6 = num6 * num2 + num9 * num3;
					A_3[A_4 + num5][num12] = (byte)(num6 + 32768 >> 16);
					num12++;
					num7 += 2;
					num8 += 2;
					num10 += 2;
					num11 += 2;
					num13--;
					num14 = 0;
					break;
				}
				case 1:
					goto IL_00B9;
				default:
					goto IL_00B9;
				}
				for (;;)
				{
					IL_0010:
					switch (num14)
					{
					case 0:
						goto IL_01E2;
					case 1:
						goto IL_0331;
					case 2:
						goto IL_0331;
					case 3:
						goto IL_01E2;
					case 4:
					{
						if (num5 >= this.ᜁ.ᜉ()[A_0].ᜅ())
						{
							num14 = 7;
							continue;
						}
						num12 = 0;
						num7 = 0;
						num8 = 0;
						num10 = 0;
						num11 = 0;
						int num6 = (int)(A_1[A_2 + num4][num7] + A_1[A_2 + num4][num7 + 1] + A_1[A_2 + num4 + 1][num8] + A_1[A_2 + num4 + 1][num8 + 1]);
						int num9 = (int)(A_1[A_2 + num4 - 1][num10] + A_1[A_2 + num4 - 1][num10 + 1] + A_1[A_2 + num4 + 2][num11] + A_1[A_2 + num4 + 2][num11 + 1] + A_1[A_2 + num4][num7] + A_1[A_2 + num4][num7 + 2] + A_1[A_2 + num4 + 1][num8] + A_1[A_2 + num4 + 1][num8 + 2]);
						num9 += num9;
						num9 += (int)(A_1[A_2 + num4 - 1][num10] + A_1[A_2 + num4 - 1][num10 + 2] + A_1[A_2 + num4 + 2][num11] + A_1[A_2 + num4 + 2][num11 + 2]);
						num6 = num6 * num2 + num9 * num3;
						A_3[A_4 + num5][num12] = (byte)(num6 + 32768 >> 16);
						num12++;
						num7 += 2;
						num8 += 2;
						num10 += 2;
						num11 += 2;
						num13 = num - 2;
						num14 = 3;
						continue;
					}
					case 5:
						if (num13 <= 0)
						{
							num14 = 6;
							continue;
						}
						goto IL_0367;
					case 6:
					{
						int num6 = (int)(A_1[A_2 + num4][num7] + A_1[A_2 + num4][num7 + 1] + A_1[A_2 + num4 + 1][num8] + A_1[A_2 + num4 + 1][num8 + 1]);
						int num9 = (int)(A_1[A_2 + num4 - 1][num10] + A_1[A_2 + num4 - 1][num10 + 1] + A_1[A_2 + num4 + 2][num11] + A_1[A_2 + num4 + 2][num11 + 1] + A_1[A_2 + num4][num7 - 1] + A_1[A_2 + num4][num7 + 1] + A_1[A_2 + num4 + 1][num8 - 1] + A_1[A_2 + num4 + 1][num8 + 1]);
						num9 += num9;
						num9 += (int)(A_1[A_2 + num4 - 1][num10 - 1] + A_1[A_2 + num4 - 1][num10 + 1] + A_1[A_2 + num4 + 2][num11 - 1] + A_1[A_2 + num4 + 2][num11 + 1]);
						num6 = num6 * num2 + num9 * num3;
						A_3[A_4 + num5][num12] = (byte)(num6 + 32768 >> 16);
						num4 += 2;
						num5++;
						num14 = 2;
						continue;
					}
					case 7:
						return;
					}
					goto IL_0037;
					IL_01E2:
					num14 = 5;
					continue;
					IL_0331:
					num14 = 4;
				}
				IL_00B9:
				if (false)
				{
				}
				if (true)
				{
				}
				num14 = 1;
				goto IL_0010;
			}
			return;
		}
	}

	// Token: 0x06004FED RID: 20461 RVA: 0x004083FC File Offset: 0x004073FC
	private void ᜀ(int A_0, byte[][] A_1, int A_2, byte[][] A_3, int A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0037:
				int num = this.ᜁ.ᜉ()[A_0].ᜀ() * 8;
				sprᵯ.ᜀ(A_1, A_2 - 1, this.ᜁ.ᜩ + 2, this.ᜁ.ᜋ, num);
				int num2 = 65536 - this.ᜁ.\u171B * 512;
				int num3 = this.ᜁ.\u171B * 64;
				int num4 = 0;
				int num6;
				int num11;
				int num12;
				int num13;
				int num14;
				int num15;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_0234:
					int num5 = (int)A_1[A_2 + num4][num6];
					num6++;
					int num7;
					num7++;
					int num8;
					num8++;
					int num9 = (int)(A_1[A_2 + num4 - 1][num7] + A_1[A_2 + num4 + 1][num8] + A_1[A_2 + num4][num6]);
					int num10 = num11 + (num12 - num5) + num9;
					num5 = num5 * num2 + num10 * num3;
					A_3[A_4 + num4][num13] = (byte)(num5 + 32768 >> 16);
					num13++;
					num11 = num12;
					num12 = num9;
					num14--;
					num15 = 7;
					break;
				}
				case 1:
					goto IL_00B7;
				default:
					goto IL_00B7;
				}
				for (;;)
				{
					IL_0010:
					switch (num15)
					{
					case 0:
						goto IL_01FF;
					case 1:
						goto IL_011B;
					case 2:
						if (num14 <= 0)
						{
							num15 = 4;
							continue;
						}
						goto IL_0234;
					case 3:
						return;
					case 4:
					{
						int num5 = (int)A_1[A_2 + num4][num6];
						int num10 = num11 + (num12 - num5) + num12;
						num5 = num5 * num2 + num10 * num3;
						A_3[A_4 + num4][num13] = (byte)(num5 + 32768 >> 16);
						num4++;
						num15 = 0;
						continue;
					}
					case 5:
					{
						if (num4 >= this.ᜁ.ᜉ()[A_0].ᜅ())
						{
							num15 = 3;
							continue;
						}
						if (true)
						{
						}
						num13 = 0;
						num6 = 0;
						int num7 = 0;
						int num8 = 0;
						num12 = (int)(A_1[A_2 + num4 - 1][num7] + A_1[A_2 + num4 + 1][num8] + A_1[A_2 + num4][num6]);
						num7++;
						num8++;
						int num5 = (int)A_1[A_2 + num4][num6];
						num6++;
						int num9 = (int)(A_1[A_2 + num4 - 1][num7] + A_1[A_2 + num4 + 1][num8] + A_1[A_2 + num4][num6]);
						int num10 = num12 + (num12 - num5) + num9;
						num5 = num5 * num2 + num10 * num3;
						A_3[A_4 + num4][num13] = (byte)(num5 + 32768 >> 16);
						num13++;
						num11 = num12;
						num12 = num9;
						num14 = num - 2;
						num15 = 1;
						continue;
					}
					case 6:
						goto IL_01FF;
					case 7:
						goto IL_011B;
					}
					goto IL_0037;
					IL_011B:
					num15 = 2;
					continue;
					IL_01FF:
					num15 = 5;
				}
				IL_00B7:
				if (false)
				{
				}
				num15 = 6;
				goto IL_0010;
			}
			return;
		}
	}

	// Token: 0x06004FEE RID: 20462 RVA: 0x004086CC File Offset: 0x004076CC
	private static void ᜀ(byte[][] A_0, int A_1, int A_2, int A_3, int A_4)
	{
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
				for (;;)
				{
					int num = A_4 - A_3;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00C6;
						case 1:
							goto IL_00C6;
						case 2:
							if (num > 0)
							{
								num2 = 9;
								continue;
							}
							return;
						case 3:
							return;
						case 4:
						{
							int num3;
							num3++;
							num2 = 0;
							continue;
						}
						case 5:
						{
							int num3;
							if (num3 >= A_1 + A_2)
							{
								num2 = 3;
								continue;
							}
							byte b = A_0[num3][A_3 - 1];
							int num4 = 0;
							num2 = 6;
							continue;
						}
						case 6:
							goto IL_00FE;
						case 7:
						{
							int num4;
							if (num4 >= num)
							{
								num2 = 4;
								continue;
							}
							int num3;
							byte b;
							A_0[num3][A_3 + num4] = b;
							num4++;
							num2 = 8;
							continue;
						}
						case 8:
							goto IL_00FE;
						case 9:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
							{
								if (false)
								{
								}
								int num3 = A_1;
								num2 = 1;
								continue;
							}
							}
							break;
						}
						break;
						IL_00C6:
						num2 = 5;
						continue;
						IL_00FE:
						num2 = 7;
					}
				}
				break;
			}
		}
	}

	// Token: 0x040039AF RID: 14767
	private sprᵯ.downSampleMethod[] ᜀ = new sprᵯ.downSampleMethod[10];

	// Token: 0x040039B0 RID: 14768
	private spr\u207A ᜁ;

	// Token: 0x040039B1 RID: 14769
	private bool ᜂ;

	// Token: 0x02000A1C RID: 2588
	private enum downSampleMethod
	{
		// Token: 0x040039B3 RID: 14771
		fullsize_smooth_downsampler,
		// Token: 0x040039B4 RID: 14772
		fullsize_downsampler,
		// Token: 0x040039B5 RID: 14773
		h2v1_downsampler,
		// Token: 0x040039B6 RID: 14774
		h2v2_smooth_downsampler,
		// Token: 0x040039B7 RID: 14775
		h2v2_downsampler,
		// Token: 0x040039B8 RID: 14776
		int_downsampler
	}
}
