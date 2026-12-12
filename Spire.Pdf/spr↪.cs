using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic.Internal;

// Token: 0x02000B0C RID: 2828
internal class spr\u21AA
{
	// Token: 0x0600587A RID: 22650 RVA: 0x0046D880 File Offset: 0x0046C880
	public spr\u21AA(spr\u1A55 A_0)
	{
		this.ᜄ = A_0;
		int num = A_0.\u1734;
		if (A_0.ᝋ.ᜂ())
		{
			if (A_0.\u1734 < 2)
			{
				A_0.ᜀ(J_MESSAGE_CODE.JERR_NOTIMPL);
			}
			this.ᜃ();
			num = A_0.\u1734 + 2;
		}
		for (int i = 0; i < A_0.ᜃ; i++)
		{
			int num2 = A_0.\u1719()[i].ᜅ() * A_0.\u1719()[i].ᜉ / A_0.\u1734;
			this.ᜅ[i] = spr\u1DA9.ᜁ(A_0.\u1719()[i].ᜀ() * A_0.\u1719()[i].ᜉ, num2 * num);
		}
	}

	// Token: 0x0600587B RID: 22651 RVA: 0x0046D978 File Offset: 0x0046C978
	public void ᜀ(J_BUF_MODE A_0)
	{
		for (;;)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜄ.ᝋ.ᜂ())
					{
						num = 2;
						continue;
					}
					this.ᜃ = spr\u21AA.DataProcessor.simple_main;
					num = 1;
					continue;
				case 1:
					goto IL_010A;
				case 2:
					goto IL_00F3;
				case 3:
					switch (A_0)
					{
					case J_BUF_MODE.JBUF_PASS_THRU:
						num = 0;
						continue;
					case J_BUF_MODE.JBUF_SAVE_SOURCE:
						goto IL_010F;
					case J_BUF_MODE.JBUF_CRANK_DEST:
						goto IL_00C3;
					default:
						num = 5;
						continue;
					}
					break;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F3;
					default:
						goto IL_00AE;
					}
					break;
				case 5:
					if (true)
					{
					}
					num = 6;
					continue;
				case 6:
					goto IL_00C1;
				}
				break;
				IL_00F3:
				this.ᜃ = spr\u21AA.DataProcessor.context_main;
				this.ᜂ();
				this.ᜊ = 0;
				this.ᜋ = 0;
				this.ᜍ = 0;
				num = 4;
			}
		}
		IL_005C:
		this.ᜆ = false;
		this.ᜇ = 0;
		return;
		IL_00AE:
		if (false)
		{
		}
		goto IL_005C;
		IL_00C1:
		goto IL_010F;
		IL_00C3:
		this.ᜃ = spr\u21AA.DataProcessor.crank_post;
		return;
		IL_010A:
		goto IL_005C;
		IL_010F:
		this.ᜄ.ᜀ(J_MESSAGE_CODE.JERR_BAD_BUFFER_MODE);
	}

	// Token: 0x0600587C RID: 22652 RVA: 0x0046DAA0 File Offset: 0x0046CAA0
	public void ᜃ(byte[][] A_0, ref int A_1, int A_2)
	{
		for (;;)
		{
			spr\u21AA.DataProcessor dataProcessor = this.ᜃ;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_008C;
				case 1:
					if (true)
					{
					}
					switch (dataProcessor)
					{
					case spr\u21AA.DataProcessor.context_main:
						goto IL_006D;
					case spr\u21AA.DataProcessor.simple_main:
						goto IL_0077;
					case spr\u21AA.DataProcessor.crank_post:
						goto IL_008E;
					}
					goto IL_003D;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003D;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				}
				break;
				IL_003D:
				num = 2;
			}
		}
		IL_006D:
		this.ᜁ(A_0, ref A_1, A_2);
		return;
		IL_0077:
		this.ᜂ(A_0, ref A_1, A_2);
		return;
		IL_008C:
		this.ᜄ.ᜀ(J_MESSAGE_CODE.JERR_NOTIMPL);
		return;
		IL_008E:
		this.ᜀ(A_0, ref A_1, A_2);
	}

	// Token: 0x0600587D RID: 22653 RVA: 0x0046DB54 File Offset: 0x0046CB54
	private void ᜂ(byte[][] A_0, ref int A_1, int A_2)
	{
		for (;;)
		{
			sprừ[] array = new sprừ[10];
			int num = 0;
			int num2 = 7;
			for (;;)
			{
				int u;
				switch (num2)
				{
				case 0:
					if (num >= 10)
					{
						num2 = 2;
						continue;
					}
					array[num] = new sprừ();
					array[num].ᜀ(this.ᜅ[num], null, 0);
					num++;
					num2 = 3;
					continue;
				case 1:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004A;
					default:
						if (false)
						{
						}
						if (!this.ᜆ)
						{
							num2 = 10;
							continue;
						}
						goto IL_00CB;
					}
					break;
				case 2:
					num2 = 1;
					continue;
				case 3:
					goto IL_0068;
				case 4:
					if (this.ᜄ.ᝅ.ᜃ(array) == ReadResult.JPEG_SUSPENDED)
					{
						num2 = 8;
						continue;
					}
					this.ᜆ = true;
					num2 = 5;
					continue;
				case 5:
					goto IL_00CB;
				case 6:
					this.ᜆ = false;
					this.ᜇ = 0;
					num2 = 11;
					continue;
				case 7:
					goto IL_004A;
				case 8:
					return;
				case 9:
					if (this.ᜇ >= u)
					{
						num2 = 6;
						continue;
					}
					return;
				case 10:
					num2 = 4;
					continue;
				case 11:
					goto IL_009B;
				}
				break;
				IL_0068:
				num2 = 0;
				continue;
				IL_004A:
				goto IL_0068;
				IL_00CB:
				u = this.ᜄ.\u1734;
				this.ᜄ.ᝆ.ᜁ(array, ref this.ᜇ, u, A_0, ref A_1, A_2);
				num2 = 9;
			}
		}
		IL_009B:;
	}

	// Token: 0x0600587E RID: 22654 RVA: 0x0046DCF4 File Offset: 0x0046CCF4
	private void ᜁ(byte[][] A_0, ref int A_1, int A_2)
	{
		for (;;)
		{
			sprừ[] array = new sprừ[this.ᜄ.ᜃ];
			int num = 0;
			int num2 = 26;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					if (A_1 >= A_2)
					{
						num2 = 14;
						continue;
					}
					goto IL_00B3;
				case 1:
					if (this.ᜋ == 2)
					{
						num2 = 27;
						continue;
					}
					goto IL_00B3;
				case 2:
					goto IL_029B;
				case 3:
					return;
				case 4:
					return;
				case 5:
					goto IL_0189;
				case 6:
					this.ᜇ = 0;
					this.ᜌ = this.ᜄ.\u1734 - 1;
					num2 = 21;
					continue;
				case 7:
					num2 = 12;
					continue;
				case 8:
					if (this.ᜍ == 1)
					{
						num2 = 24;
						continue;
					}
					goto IL_0189;
				case 9:
					this.ᜄ.ᝆ.ᜁ(array, ref this.ᜇ, this.ᜌ, A_0, ref A_1, A_2);
					num2 = 10;
					continue;
				case 10:
					if (this.ᜇ < this.ᜌ)
					{
						num2 = 23;
						continue;
					}
					num2 = 8;
					continue;
				case 11:
					goto IL_00FE;
				case 12:
					if (!this.ᜆ)
					{
						num2 = 20;
						continue;
					}
					goto IL_029B;
				case 13:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03C4;
					default:
						if (false)
						{
						}
						this.ᜀ();
						num2 = 15;
						continue;
					}
					break;
				case 14:
					return;
				case 15:
					goto IL_009F;
				case 16:
					if (this.ᜇ < this.ᜌ)
					{
						num2 = 3;
						continue;
					}
					this.ᜋ = 0;
					num2 = 0;
					continue;
				case 17:
					if (this.ᜋ == 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_00FE;
				case 18:
					goto IL_0373;
				case 19:
					goto IL_01D6;
				case 20:
					num2 = 25;
					continue;
				case 21:
					goto IL_03C4;
				case 22:
					if (this.ᜋ == 1)
					{
						num2 = 9;
						continue;
					}
					return;
				case 23:
					return;
				case 24:
					this.ᜁ();
					num2 = 5;
					continue;
				case 25:
					if (this.ᜄ.ᝅ.ᜃ(array) == ReadResult.JPEG_SUSPENDED)
					{
						num2 = 4;
						continue;
					}
					this.ᜆ = true;
					this.ᜍ++;
					num2 = 2;
					continue;
				case 26:
					goto IL_0373;
				case 27:
					this.ᜄ.ᝆ.ᜁ(array, ref this.ᜇ, this.ᜌ, A_0, ref A_1, A_2);
					num2 = 16;
					continue;
				case 28:
					if (num >= this.ᜄ.ᜃ)
					{
						num2 = 7;
						continue;
					}
					array[num] = new sprừ();
					array[num].ᜀ(this.ᜅ[num], this.ᜈ[this.ᜊ][num], this.ᜉ[num]);
					num++;
					num2 = 18;
					continue;
				}
				break;
				IL_009F:
				this.ᜋ = 1;
				num2 = 11;
				continue;
				IL_00B3:
				num2 = 17;
				continue;
				IL_00FE:
				num2 = 22;
				continue;
				IL_0189:
				this.ᜊ ^= 1;
				this.ᜆ = false;
				this.ᜇ = this.ᜄ.\u1734 + 1;
				this.ᜌ = this.ᜄ.\u1734 + 2;
				this.ᜋ = 2;
				num2 = 19;
				continue;
				IL_029B:
				num2 = 1;
				continue;
				IL_0373:
				num2 = 28;
				continue;
				IL_03C4:
				if (this.ᜍ != this.ᜄ.\u1735)
				{
					goto IL_009F;
				}
				num2 = 13;
			}
		}
		IL_01D6:;
	}

	// Token: 0x0600587F RID: 22655 RVA: 0x0046E0EC File Offset: 0x0046D0EC
	private void ᜀ(byte[][] A_0, ref int A_1, int A_2)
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
		int num = 0;
		this.ᜄ.ᝆ.ᜁ(null, ref num, 0, A_0, ref A_1, A_2);
	}

	// Token: 0x06005880 RID: 22656 RVA: 0x0046E140 File Offset: 0x0046D140
	private void ᜃ()
	{
		for (;;)
		{
			int u = this.ᜄ.\u1734;
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0038;
					default:
					{
						if (false)
						{
						}
						if (num >= this.ᜄ.ᜃ)
						{
							num2 = 0;
							continue;
						}
						int num3 = this.ᜄ.\u1719()[num].ᜅ() * this.ᜄ.\u1719()[num].ᜉ / this.ᜄ.\u1734;
						this.ᜈ[0][num] = new int[num3 * (u + 4)];
						this.ᜈ[1][num] = new int[num3 * (u + 4)];
						this.ᜉ[num] = num3;
						num++;
						num2 = 3;
						continue;
					}
					}
					break;
				case 2:
					if (true)
					{
					}
					goto IL_0038;
				case 3:
					goto IL_0038;
				}
				break;
				IL_0038:
				num2 = 1;
			}
		}
	}

	// Token: 0x06005881 RID: 22657 RVA: 0x0046E244 File Offset: 0x0046D244
	private void ᜂ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int u = this.ᜄ.\u1734;
				int num = 0;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_017C;
					case 1:
						num++;
						num2 = 0;
						continue;
					case 2:
					{
						int num3;
						int num4;
						if (num3 >= num4)
						{
							num2 = 1;
							continue;
						}
						int[] array;
						array[num3] = array[num4];
						num3++;
						num2 = 11;
						continue;
					}
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0254;
						default:
						{
							if (false)
							{
							}
							if (num >= this.ᜄ.ᜃ)
							{
								num2 = 10;
								continue;
							}
							int num4 = this.ᜄ.\u1719()[num].ᜅ() * this.ᜄ.\u1719()[num].ᜉ / this.ᜄ.\u1734;
							int[] array = this.ᜈ[0][num];
							int[] array2 = this.ᜈ[1][num];
							int num5 = 0;
							num2 = 6;
							continue;
						}
						}
						break;
					case 4:
						goto IL_008E;
					case 5:
						goto IL_017C;
					case 6:
						goto IL_0201;
					case 7:
					{
						int num6 = 0;
						num2 = 9;
						continue;
					}
					case 8:
						goto IL_0201;
					case 9:
						goto IL_0254;
					case 10:
						return;
					case 11:
						goto IL_0157;
					case 12:
					{
						int num3 = 0;
						num2 = 15;
						continue;
					}
					case 13:
					{
						int num4;
						int num6;
						if (num6 >= num4 * 2)
						{
							num2 = 12;
							continue;
						}
						int[] array2;
						array2[num4 * (u - 1) + num6] = num4 * u + num6;
						array2[num4 * (u + 1) + num6] = num4 * (u - 2) + num6;
						num6++;
						num2 = 4;
						continue;
					}
					case 14:
					{
						int num4;
						int num5;
						if (num5 >= num4 * (u + 2))
						{
							num2 = 7;
							continue;
						}
						if (true)
						{
						}
						int[] array;
						array[num5 + num4] = num5;
						int[] array2;
						array2[num5 + num4] = num5;
						num5++;
						num2 = 8;
						continue;
					}
					case 15:
						goto IL_0157;
					}
					break;
					IL_008E:
					num2 = 13;
					continue;
					IL_0254:
					goto IL_008E;
					IL_0157:
					num2 = 2;
					continue;
					IL_017C:
					num2 = 3;
					continue;
					IL_0201:
					num2 = 14;
				}
			}
			return;
		}
	}

	// Token: 0x06005882 RID: 22658 RVA: 0x0046E4AC File Offset: 0x0046D4AC
	private void ᜁ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int u = this.ᜄ.\u1734;
				int num = 0;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num++;
						num2 = 7;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0073;
						default:
							goto IL_0182;
						}
						break;
					case 2:
					{
						int num3;
						int num4;
						if (num3 >= num4)
						{
							goto IL_0073;
						}
						int[] array;
						array[num3] = array[num4 * (u + 2) + num3];
						int[] array2;
						array2[num3] = array2[num4 * (u + 2) + num3];
						array[num4 * (u + 3) + num3] = array[num3 + num4];
						array2[num4 * (u + 3) + num3] = array2[num3 + num4];
						num3++;
						num2 = 3;
						continue;
					}
					case 3:
						goto IL_0062;
					case 4:
						goto IL_00D8;
					case 5:
					{
						if (num >= this.ᜄ.ᜃ)
						{
							num2 = 1;
							continue;
						}
						int num4 = this.ᜄ.\u1719()[num].ᜅ() * this.ᜄ.\u1719()[num].ᜉ / this.ᜄ.\u1734;
						int[] array = this.ᜈ[0][num];
						int[] array2 = this.ᜈ[1][num];
						int num3 = 0;
						num2 = 6;
						continue;
					}
					case 6:
						goto IL_0062;
					case 7:
						goto IL_00D8;
					}
					break;
					IL_0062:
					num2 = 2;
					continue;
					IL_0073:
					num2 = 0;
					continue;
					IL_00D8:
					if (true)
					{
					}
					num2 = 5;
				}
			}
			IL_0182:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x06005883 RID: 22659 RVA: 0x0046E644 File Offset: 0x0046D644
	private void ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 13;
				for (;;)
				{
					int num3;
					int num4;
					int num5;
					int num6;
					switch (num2)
					{
					case 0:
						goto IL_0087;
					case 1:
						this.ᜌ = (num3 - 1) / num4 + 1;
						num2 = 0;
						continue;
					case 2:
						goto IL_01DB;
					case 3:
						return;
					case 4:
						num++;
						num2 = 10;
						continue;
					case 5:
						if (num >= this.ᜄ.ᜃ)
						{
							num2 = 3;
							continue;
						}
						goto IL_00C8;
					case 6:
						goto IL_005F;
					case 7:
						if (num3 == 0)
						{
							num2 = 12;
							continue;
						}
						goto IL_01DB;
					case 8:
						if (num5 >= num4 * 2)
						{
							num2 = 4;
							continue;
						}
						this.ᜈ[this.ᜊ][num][num3 + num5 + num4] = this.ᜈ[this.ᜊ][num][num3 - 1 + num4];
						num5++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C8;
						default:
							if (false)
							{
							}
							num2 = 9;
							continue;
						}
						break;
					case 9:
						goto IL_005F;
					case 10:
						goto IL_0192;
					case 11:
						if (num == 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_0087;
					case 12:
						num3 = num6;
						num2 = 2;
						continue;
					case 13:
						goto IL_0192;
					}
					break;
					IL_005F:
					num2 = 8;
					continue;
					IL_0087:
					if (true)
					{
					}
					num5 = 0;
					num2 = 6;
					continue;
					IL_00C8:
					num6 = this.ᜄ.\u1719()[num].ᜅ() * this.ᜄ.\u1719()[num].ᜉ;
					num4 = num6 / this.ᜄ.\u1734;
					num3 = this.ᜄ.\u1719()[num].ᜋ % num6;
					num2 = 7;
					continue;
					IL_0192:
					num2 = 5;
					continue;
					IL_01DB:
					num2 = 11;
				}
			}
			return;
		}
	}

	// Token: 0x04003E4B RID: 15947
	private const int ᜀ = 0;

	// Token: 0x04003E4C RID: 15948
	private const int ᜁ = 1;

	// Token: 0x04003E4D RID: 15949
	private const int ᜂ = 2;

	// Token: 0x04003E4E RID: 15950
	private spr\u21AA.DataProcessor ᜃ;

	// Token: 0x04003E4F RID: 15951
	private spr\u1A55 ᜄ;

	// Token: 0x04003E50 RID: 15952
	private byte[][][] ᜅ = new byte[10][][];

	// Token: 0x04003E51 RID: 15953
	private bool ᜆ;

	// Token: 0x04003E52 RID: 15954
	private int ᜇ;

	// Token: 0x04003E53 RID: 15955
	private int[][][] ᜈ = new int[][][]
	{
		new int[10][],
		new int[10][]
	};

	// Token: 0x04003E54 RID: 15956
	private int[] ᜉ = new int[10];

	// Token: 0x04003E55 RID: 15957
	private int ᜊ;

	// Token: 0x04003E56 RID: 15958
	private int ᜋ;

	// Token: 0x04003E57 RID: 15959
	private int ᜌ;

	// Token: 0x04003E58 RID: 15960
	private int ᜍ;

	// Token: 0x02000B0D RID: 2829
	private enum DataProcessor
	{
		// Token: 0x04003E5A RID: 15962
		context_main,
		// Token: 0x04003E5B RID: 15963
		simple_main,
		// Token: 0x04003E5C RID: 15964
		crank_post
	}
}
