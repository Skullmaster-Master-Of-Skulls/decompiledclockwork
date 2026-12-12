using System;
using Spire.Pdf.Actions;

// Token: 0x02000BCE RID: 3022
internal class sprᾶ
{
	// Token: 0x06005F27 RID: 24359 RVA: 0x004BB8A4 File Offset: 0x004BA8A4
	internal sprᾶ(byte[] A_0, byte[] A_1, bool A_2)
	{
		if (A_0.Length == this.ᜀ)
		{
			this.ᜁ = new sprᦽ(sprᦽ.KeySize.Bits128, A_0);
		}
		else
		{
			this.ᜁ = new sprᦽ(sprᦽ.KeySize.Bits256, A_0);
		}
		Array.Copy(A_1, 0, this.ᜅ, 0, A_1.Length);
		Array.Copy(A_1, 0, this.ᜂ, 0, A_1.Length);
		if (A_2)
		{
			this.ᜄ = this.ᜅ.Length;
		}
		this.ᜆ = A_2;
	}

	// Token: 0x06005F28 RID: 24360 RVA: 0x004BB950 File Offset: 0x004BA950
	internal void ᜀ(byte[] A_0, int A_1, int A_2, byte[] A_3, int A_4)
	{
		int num = 16;
		int num2 = 6;
		for (;;)
		{
			int num3;
			int num4;
			switch (num2)
			{
			case 0:
				goto IL_00DB;
			case 1:
				goto IL_00DB;
			case 2:
				if (A_2 > this.ᜅ.Length)
				{
					if (true)
					{
					}
					num3 += this.ᜀ(A_0, A_1, A_3, A_4 + num3);
					A_2 -= this.ᜀ;
					A_1 += this.ᜀ;
					num2 = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0048;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			case 3:
				goto IL_011B;
			case 4:
				Array.Copy(A_0, A_1, this.ᜅ, this.ᜄ, num4);
				num3 += this.ᜀ(this.ᜅ, 0, A_3, A_4);
				this.ᜄ = 0;
				A_2 -= num4;
				A_1 += num4;
				num2 = 0;
				continue;
			case 5:
				if (A_2 > num4)
				{
					num2 = 4;
					continue;
				}
				goto IL_0158;
			case 7:
				goto IL_0048;
			}
			if (A_2 < 0)
			{
				num2 = 7;
				continue;
			}
			num3 = 0;
			num4 = this.ᜅ.Length - this.ᜄ;
			num2 = 5;
			continue;
			IL_00DB:
			num2 = 2;
		}
		IL_0048:
		throw new ArgumentException(PdfNamedAction.b("\ue78dﺏ\ue291\ue193\ue295뢗ﺙﶛ\uea9d솟芡좣쎥욧충\ud8ab욭邯톱햳\ud8b5횷햹좻麽ꊿꟁ\ue4c3\ua8c5귇귉귋뫍맏ꓑ뇓", num));
		IL_011B:
		IL_0158:
		Array.Copy(A_0, A_1, this.ᜅ, this.ᜄ, A_2);
		this.ᜄ += A_2;
	}

	// Token: 0x06005F29 RID: 24361 RVA: 0x004BBAD8 File Offset: 0x004BAAD8
	internal int ᜁ(byte[] A_0)
	{
		int num;
		for (;;)
		{
			num = 0;
			int num2 = 0;
			int num3 = 6;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return num;
				case 1:
					goto IL_0102;
				case 2:
					num3 = 5;
					continue;
				case 3:
					goto IL_00A6;
				case 4:
					return num;
				case 5:
					if (this.ᜄ == this.ᜀ)
					{
						goto IL_00F5;
					}
					goto IL_00A6;
				case 6:
					if (this.ᜆ)
					{
						num3 = 2;
						continue;
					}
					num3 = 8;
					continue;
				case 7:
					num = this.ᜀ(this.ᜅ, 0, A_0, num2);
					this.ᜄ = 0;
					num3 = 3;
					continue;
				case 8:
					if (this.ᜄ == this.ᜀ)
					{
						num3 = 9;
						continue;
					}
					goto IL_0102;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F5;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num = this.ᜀ(this.ᜅ, 0, A_0, 0);
						this.ᜄ = 0;
						num3 = 1;
						continue;
					}
					break;
				}
				break;
				IL_00A6:
				sprᾶ.ᜀ(this.ᜅ, this.ᜄ);
				num += this.ᜀ(this.ᜅ, 0, A_0, num2 + num);
				num3 = 0;
				continue;
				IL_00F5:
				num3 = 7;
				continue;
				IL_0102:
				num -= sprᾶ.ᜀ(A_0);
				num3 = 4;
			}
		}
		return num;
	}

	// Token: 0x06005F2A RID: 24362 RVA: 0x004BBC50 File Offset: 0x004BAC50
	internal int ᜀ(int A_0)
	{
		int num = A_0 + this.ᜄ;
		int num2 = num % this.ᜅ.Length;
		if (num2 != 0)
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
				return num - num2;
			}
		}
		return num - this.ᜅ.Length;
	}

	// Token: 0x06005F2B RID: 24363 RVA: 0x004BBCB4 File Offset: 0x004BACB4
	internal int ᜀ()
	{
		int num;
		int num3;
		for (;;)
		{
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_007A:
				if (!this.ᜆ)
				{
					return num;
				}
				if (true)
				{
				}
				num2 = 2;
				break;
			default:
				if (false)
				{
				}
				num = this.ᜄ;
				num3 = num % this.ᜅ.Length;
				num2 = 1;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_007A;
				case 1:
					if (num3 == 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_0097;
				case 2:
					goto IL_0095;
				case 3:
					num2 = 0;
					continue;
				}
				break;
			}
		}
		return num;
		IL_0095:
		return num + this.ᜅ.Length;
		IL_0097:
		return num - num3 + this.ᜅ.Length;
	}

	// Token: 0x06005F2C RID: 24364 RVA: 0x004BBD64 File Offset: 0x004BAD64
	private int ᜀ(byte[] A_0, int A_1, byte[] A_2, int A_3)
	{
		int num = 6;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = 0;
				int num3 = 12;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_021D;
					case 1:
						num2 = this.ᜁ.ᜁ(this.ᜂ, A_2, A_3);
						Array.Copy(A_2, A_3, this.ᜂ, 0, this.ᜂ.Length);
						num3 = 2;
						continue;
					case 2:
						return num2;
					case 3:
					{
						if (this.ᜆ)
						{
							num3 = 4;
							continue;
						}
						Array.Copy(A_0, A_1, this.ᜃ, 0, this.ᜀ);
						num2 = this.ᜁ.ᜀ(this.ᜃ, A_2, A_3);
						int num4 = 0;
						num3 = 10;
						continue;
					}
					case 4:
					{
						int num5 = 0;
						num3 = 0;
						continue;
					}
					case 5:
						goto IL_0111;
					case 6:
					{
						int num5;
						if (num5 >= this.ᜀ)
						{
							num3 = 1;
							continue;
						}
						byte[] array = this.ᜂ;
						int num6 = num5;
						array[num6] ^= A_0[A_1 + num5];
						num5++;
						num3 = 9;
						continue;
					}
					case 7:
						goto IL_015B;
					case 8:
						return num2;
					case 9:
						goto IL_021D;
					case 10:
						goto IL_0111;
					case 11:
						goto IL_0079;
					case 12:
						if (A_1 + this.ᜀ > A_0.Length)
						{
							num3 = 11;
							continue;
						}
						num3 = 3;
						continue;
					case 13:
					{
						int num4;
						if (num4 >= this.ᜀ)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_015B;
							}
							if (false)
							{
							}
							num3 = 7;
							continue;
						}
						int num7 = A_3 + num4;
						A_2[num7] ^= this.ᜂ[num4];
						num4++;
						num3 = 5;
						continue;
					}
					}
					break;
					IL_0111:
					num3 = 13;
					continue;
					IL_015B:
					if (true)
					{
					}
					byte[] array2 = this.ᜂ;
					this.ᜂ = this.ᜃ;
					this.ᜃ = array2;
					num3 = 8;
					continue;
					IL_021D:
					num3 = 6;
				}
			}
			IL_0079:
			throw new ArgumentException(PdfNamedAction.b("\ued83\ue885\uf887ﾉ\uf88b꺍\uf28f\ue791\uf293\uf095ﶗ\ue899벛\uf29d얟첡쎣튥삧誩얫\uddad邯욱\udbb3\ud9b5颷즹풻톽늿뛁", num));
		}
	}

	// Token: 0x06005F2D RID: 24365 RVA: 0x004BBFB8 File Offset: 0x004BAFB8
	private static int ᜀ(byte[] A_0, int A_1)
	{
		byte b;
		for (;;)
		{
			for (;;)
			{
				b = (byte)(A_0.Length - A_1);
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return (int)b;
					case 1:
						if (A_1 >= A_0.Length)
						{
							num = 0;
							continue;
						}
						A_0[A_1] = b;
						A_1++;
						num = 2;
						continue;
					case 2:
						goto IL_004D;
					case 3:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							goto IL_004D;
						}
						break;
					}
					break;
					IL_004D:
					num = 1;
				}
			}
		}
		return (int)b;
	}

	// Token: 0x06005F2E RID: 24366 RVA: 0x004BC048 File Offset: 0x004BB048
	private static int ᜀ(byte[] A_0)
	{
		int num = 9;
		for (;;)
		{
			int num2 = (int)(A_0[A_0.Length - 1] & byte.MaxValue);
			int num3 = 1;
			int num4 = 0;
			for (;;)
			{
				switch (num4)
				{
				case 0:
					goto IL_00B5;
				case 1:
					goto IL_00B5;
				case 2:
					goto IL_009E;
				case 3:
					goto IL_00B3;
				case 4:
					if (num3 > num2)
					{
						num4 = 5;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009E;
					default:
						if (false)
						{
						}
						num4 = 2;
						continue;
					}
					break;
				case 5:
					return num2;
				}
				break;
				IL_009E:
				if ((int)A_0[A_0.Length - num3] != num2)
				{
					num4 = 3;
					continue;
				}
				if (true)
				{
				}
				num3++;
				num4 = 1;
				continue;
				IL_00B5:
				num4 = 4;
			}
		}
		IL_00B3:
		throw new ArgumentException(PdfNamedAction.b("슆ﮈ力\ue28cﶎ놐\ue492ﶔﺖ\uf598ﺚ붜ﮞ쒠삢\ud7a4\udea6\ud9a8\udfaa쒬솮횰鎲어횶\uddb8\udfba풼톾ꛀ\ue3c2Ꞔꯆꛈ\ua8caꛌ", num));
	}

	// Token: 0x0400411A RID: 16666
	private int ᜀ = 16;

	// Token: 0x0400411B RID: 16667
	private sprᦽ ᜁ;

	// Token: 0x0400411C RID: 16668
	private byte[] ᜂ = new byte[16];

	// Token: 0x0400411D RID: 16669
	private byte[] ᜃ = new byte[16];

	// Token: 0x0400411E RID: 16670
	private int ᜄ;

	// Token: 0x0400411F RID: 16671
	private byte[] ᜅ = new byte[16];

	// Token: 0x04004120 RID: 16672
	private bool ᜆ;
}
