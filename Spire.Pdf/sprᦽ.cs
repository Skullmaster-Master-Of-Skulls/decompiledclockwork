using System;
using Spire.Pdf.Actions;

// Token: 0x02000AFA RID: 2810
internal class sprᦽ
{
	// Token: 0x060057F9 RID: 22521 RVA: 0x004663D0 File Offset: 0x004653D0
	public sprᦽ(sprᦽ.KeySize A_0, byte[] A_1)
	{
		this.ᜉ = A_0;
		this.ᜀ(A_0);
		this.ᜃ = new byte[this.ᜁ * 4];
		A_1.CopyTo(this.ᜃ, 0);
		this.ᜊ();
	}

	// Token: 0x060057FA RID: 22522 RVA: 0x00466418 File Offset: 0x00465418
	private void ᜊ()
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
		this.ᜉ();
		this.ᜈ();
		this.ᜇ();
		this.ᜀ();
	}

	// Token: 0x060057FB RID: 22523 RVA: 0x0046646C File Offset: 0x0046546C
	public int ᜁ(byte[] A_0, byte[] A_1, int A_2)
	{
		for (;;)
		{
			IL_0038:
			this.ᜊ();
			this.ᜈ = new byte[4, this.ᜀ];
			int num = 0;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_019A:
				goto IL_00A7;
			default:
				if (false)
				{
				}
				num2 = 9;
				break;
			}
			for (;;)
			{
				IL_0002:
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					goto IL_00FD;
				case 1:
				{
					int num3;
					if (num3 >= 4 * this.ᜀ)
					{
						num2 = 2;
						continue;
					}
					A_1[A_2++] = this.ᜈ[num3 % 4, num3 / 4];
					num3++;
					num2 = 10;
					continue;
				}
				case 2:
					return 16;
				case 3:
				{
					this.ᜀ(0);
					int num4 = 1;
					num2 = 7;
					continue;
				}
				case 4:
					goto IL_019A;
				case 5:
					goto IL_00CD;
				case 6:
				{
					this.ᜆ();
					this.ᜄ();
					this.ᜀ(this.ᜂ);
					int num3 = 0;
					num2 = 0;
					continue;
				}
				case 7:
					goto IL_01B3;
				case 8:
					if (num >= 4 * this.ᜀ)
					{
						num2 = 3;
						continue;
					}
					this.ᜈ[num % 4, num / 4] = A_0[num];
					num++;
					num2 = 5;
					continue;
				case 9:
					goto IL_00CD;
				case 10:
					goto IL_00FD;
				case 11:
				{
					int num4;
					if (num4 > this.ᜂ - 1)
					{
						num2 = 6;
						continue;
					}
					this.ᜆ();
					this.ᜄ();
					this.ᜂ();
					this.ᜀ(num4);
					num4++;
					num2 = 4;
					continue;
				}
				}
				goto IL_0038;
				IL_00CD:
				num2 = 8;
				continue;
				IL_00FD:
				num2 = 1;
			}
			IL_01B3:
			IL_00A7:
			num2 = 11;
			goto IL_0002;
		}
		return 16;
	}

	// Token: 0x060057FC RID: 22524 RVA: 0x00466634 File Offset: 0x00465634
	public int ᜀ(byte[] A_0, byte[] A_1, int A_2)
	{
		for (;;)
		{
			this.ᜈ = new byte[4, this.ᜀ];
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0091;
				case 1:
					if (num >= 4 * this.ᜀ)
					{
						num2 = 4;
						continue;
					}
					this.ᜈ[num % 4, num / 4] = A_0[num];
					num++;
					num2 = 9;
					continue;
				case 2:
					return 16;
				case 3:
					goto IL_0149;
				case 4:
				{
					this.ᜀ(this.ᜂ);
					int num3 = this.ᜂ - 1;
					num2 = 11;
					continue;
				}
				case 5:
				{
					int num4;
					if (num4 >= 4 * this.ᜀ)
					{
						num2 = 2;
						continue;
					}
					A_1[A_2++] = this.ᜈ[num4 % 4, num4 / 4];
					num4++;
					num2 = 3;
					continue;
				}
				case 6:
					goto IL_0075;
				case 7:
				{
					int num3;
					if (num3 < 1)
					{
						num2 = 8;
						continue;
					}
					if (true)
					{
					}
					this.ᜃ();
					this.ᜅ();
					this.ᜀ(num3);
					this.ᜁ();
					num3--;
					num2 = 6;
					continue;
				}
				case 8:
				{
					this.ᜃ();
					this.ᜅ();
					this.ᜀ(0);
					int num4 = 0;
					num2 = 10;
					continue;
				}
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0149;
					default:
						if (false)
						{
						}
						goto IL_0091;
					}
					break;
				case 10:
					goto IL_00B7;
				case 11:
					goto IL_0075;
				}
				break;
				IL_0075:
				num2 = 7;
				continue;
				IL_0091:
				num2 = 1;
				continue;
				IL_00B7:
				num2 = 5;
				continue;
				IL_0149:
				goto IL_00B7;
			}
		}
		return 16;
	}

	// Token: 0x060057FD RID: 22525 RVA: 0x004667F8 File Offset: 0x004657F8
	private void ᜀ(sprᦽ.KeySize A_0)
	{
		for (;;)
		{
			this.ᜀ = 4;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0 != sprᦽ.KeySize.Bits192)
					{
						num = 6;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0092;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				case 1:
					if (A_0 == sprᦽ.KeySize.Bits128)
					{
						num = 3;
						continue;
					}
					num = 0;
					continue;
				case 2:
					this.ᜁ = 8;
					this.ᜂ = 14;
					goto IL_0092;
				case 3:
					goto IL_003E;
				case 4:
					goto IL_00DD;
				case 5:
					goto IL_009D;
				case 6:
					if (A_0 == sprᦽ.KeySize.Bits256)
					{
						num = 2;
						continue;
					}
					return;
				}
				break;
				IL_0092:
				num = 5;
			}
		}
		IL_003E:
		this.ᜁ = 4;
		this.ᜂ = 10;
		return;
		IL_009D:
		return;
		IL_00DD:
		this.ᜁ = 6;
		this.ᜂ = 12;
	}

	// Token: 0x060057FE RID: 22526 RVA: 0x004668E4 File Offset: 0x004658E4
	private void ᜉ()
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
		this.ᜄ = new byte[,]
		{
			{
				99, 124, 119, 123, 242, 107, 111, 197, 48, 1,
				103, 43, 254, 215, 171, 118
			},
			{
				202, 130, 201, 125, 250, 89, 71, 240, 173, 212,
				162, 175, 156, 164, 114, 192
			},
			{
				183, 253, 147, 38, 54, 63, 247, 204, 52, 165,
				229, 241, 113, 216, 49, 21
			},
			{
				4, 199, 35, 195, 24, 150, 5, 154, 7, 18,
				128, 226, 235, 39, 178, 117
			},
			{
				9, 131, 44, 26, 27, 110, 90, 160, 82, 59,
				214, 179, 41, 227, 47, 132
			},
			{
				83, 209, 0, 237, 32, 252, 177, 91, 106, 203,
				190, 57, 74, 76, 88, 207
			},
			{
				208, 239, 170, 251, 67, 77, 51, 133, 69, 249,
				2, 127, 80, 60, 159, 168
			},
			{
				81, 163, 64, 143, 146, 157, 56, 245, 188, 182,
				218, 33, 16, byte.MaxValue, 243, 210
			},
			{
				205, 12, 19, 236, 95, 151, 68, 23, 196, 167,
				126, 61, 100, 93, 25, 115
			},
			{
				96, 129, 79, 220, 34, 42, 144, 136, 70, 238,
				184, 20, 222, 94, 11, 219
			},
			{
				224, 50, 58, 10, 73, 6, 36, 92, 194, 211,
				172, 98, 145, 149, 228, 121
			},
			{
				231, 200, 55, 109, 141, 213, 78, 169, 108, 86,
				244, 234, 101, 122, 174, 8
			},
			{
				186, 120, 37, 46, 28, 166, 180, 198, 232, 221,
				116, 31, 75, 189, 139, 138
			},
			{
				112, 62, 181, 102, 72, 3, 246, 14, 97, 53,
				87, 185, 134, 193, 29, 158
			},
			{
				225, 248, 152, 17, 105, 217, 142, 148, 155, 30,
				135, 233, 206, 85, 40, 223
			},
			{
				140, 161, 137, 13, 191, 230, 66, 104, 65, 153,
				45, 15, 176, 84, 187, 22
			}
		};
	}

	// Token: 0x060057FF RID: 22527 RVA: 0x0046693C File Offset: 0x0046593C
	private void ᜈ()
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
		this.ᜅ = new byte[,]
		{
			{
				82, 9, 106, 213, 48, 54, 165, 56, 191, 64,
				163, 158, 129, 243, 215, 251
			},
			{
				124, 227, 57, 130, 155, 47, byte.MaxValue, 135, 52, 142,
				67, 68, 196, 222, 233, 203
			},
			{
				84, 123, 148, 50, 166, 194, 35, 61, 238, 76,
				149, 11, 66, 250, 195, 78
			},
			{
				8, 46, 161, 102, 40, 217, 36, 178, 118, 91,
				162, 73, 109, 139, 209, 37
			},
			{
				114, 248, 246, 100, 134, 104, 152, 22, 212, 164,
				92, 204, 93, 101, 182, 146
			},
			{
				108, 112, 72, 80, 253, 237, 185, 218, 94, 21,
				70, 87, 167, 141, 157, 132
			},
			{
				144, 216, 171, 0, 140, 188, 211, 10, 247, 228,
				88, 5, 184, 179, 69, 6
			},
			{
				208, 44, 30, 143, 202, 63, 15, 2, 193, 175,
				189, 3, 1, 19, 138, 107
			},
			{
				58, 145, 17, 65, 79, 103, 220, 234, 151, 242,
				207, 206, 240, 180, 230, 115
			},
			{
				150, 172, 116, 34, 231, 173, 53, 133, 226, 249,
				55, 232, 28, 117, 223, 110
			},
			{
				71, 241, 26, 113, 29, 41, 197, 137, 111, 183,
				98, 14, 170, 24, 190, 27
			},
			{
				252, 86, 62, 75, 198, 210, 121, 32, 154, 219,
				192, 254, 120, 205, 90, 244
			},
			{
				31, 221, 168, 51, 136, 7, 199, 49, 177, 18,
				16, 89, 39, 128, 236, 95
			},
			{
				96, 81, 127, 169, 25, 181, 74, 13, 45, 229,
				122, 159, 147, 201, 156, 239
			},
			{
				160, 224, 59, 77, 174, 42, 245, 176, 200, 235,
				187, 60, 131, 83, 153, 97
			},
			{
				23, 43, 4, 126, 186, 119, 214, 38, 225, 105,
				20, 99, 85, 33, 12, 125
			}
		};
	}

	// Token: 0x06005800 RID: 22528 RVA: 0x00466994 File Offset: 0x00465994
	private void ᜇ()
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
		this.ᜇ = new byte[,]
		{
			{ 0, 0, 0, 0 },
			{ 1, 0, 0, 0 },
			{ 2, 0, 0, 0 },
			{ 4, 0, 0, 0 },
			{ 8, 0, 0, 0 },
			{ 16, 0, 0, 0 },
			{ 32, 0, 0, 0 },
			{ 64, 0, 0, 0 },
			{ 128, 0, 0, 0 },
			{ 27, 0, 0, 0 },
			{ 54, 0, 0, 0 }
		};
	}

	// Token: 0x06005801 RID: 22529 RVA: 0x004669E8 File Offset: 0x004659E8
	private void ᜀ(int A_0)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_006E;
				case 1:
					return;
				case 2:
					num++;
					num2 = 5;
					continue;
				case 3:
					goto IL_004A;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004A;
					default:
						if (false)
						{
						}
						if (num >= 4)
						{
							num2 = 1;
							continue;
						}
						num3 = 0;
						num2 = 7;
						continue;
					}
					break;
				case 5:
					goto IL_006E;
				case 6:
					goto IL_0042;
				case 7:
					goto IL_0042;
				}
				break;
				IL_0042:
				num2 = 3;
				continue;
				IL_004A:
				if (num3 >= 4)
				{
					num2 = 2;
					continue;
				}
				this.ᜈ[num, num3] = this.ᜈ[num, num3] ^ this.ᜆ[A_0 * 4 + num3, num];
				num3++;
				num2 = 6;
				continue;
				IL_006E:
				if (true)
				{
				}
				num2 = 4;
			}
		}
	}

	// Token: 0x06005802 RID: 22530 RVA: 0x00466AE4 File Offset: 0x00465AE4
	private void ᜆ()
	{
		for (;;)
		{
			int num = 0;
			int num2 = 5;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					return;
				case 1:
					num++;
					if (true)
					{
					}
					num2 = 3;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0052;
					default:
						if (false)
						{
						}
						if (num >= 4)
						{
							num2 = 0;
							continue;
						}
						num3 = 0;
						num2 = 7;
						continue;
					}
					break;
				case 3:
					goto IL_0076;
				case 4:
					goto IL_0052;
				case 5:
					goto IL_0076;
				case 6:
					goto IL_004A;
				case 7:
					goto IL_004A;
				}
				break;
				IL_004A:
				num2 = 4;
				continue;
				IL_0052:
				if (num3 >= 4)
				{
					num2 = 1;
					continue;
				}
				this.ᜈ[num, num3] = this.ᜄ[this.ᜈ[num, num3] >> 4, (int)(this.ᜈ[num, num3] & 15)];
				num3++;
				num2 = 6;
				continue;
				IL_0076:
				num2 = 2;
			}
		}
	}

	// Token: 0x06005803 RID: 22531 RVA: 0x00466BE8 File Offset: 0x00465BE8
	private void ᜅ()
	{
		for (;;)
		{
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_004A;
				case 1:
					return;
				case 2:
					goto IL_006E;
				case 3:
					goto IL_006E;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004A;
					default:
						if (false)
						{
						}
						if (num >= 4)
						{
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						num3 = 0;
						num2 = 7;
						continue;
					}
					break;
				case 5:
					goto IL_0042;
				case 6:
					num++;
					num2 = 2;
					continue;
				case 7:
					goto IL_0042;
				}
				break;
				IL_0042:
				num2 = 0;
				continue;
				IL_004A:
				if (num3 >= 4)
				{
					num2 = 6;
					continue;
				}
				this.ᜈ[num, num3] = this.ᜅ[this.ᜈ[num, num3] >> 4, (int)(this.ᜈ[num, num3] & 15)];
				num3++;
				num2 = 5;
				continue;
				IL_006E:
				num2 = 4;
			}
		}
	}

	// Token: 0x06005804 RID: 22532 RVA: 0x00466CEC File Offset: 0x00465CEC
	private void ᜄ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				if (true)
				{
				}
				byte[,] array = new byte[4, 4];
				int num = 0;
				int num2 = 2;
				for (;;)
				{
					int num4;
					int num5;
					switch (num2)
					{
					case 0:
					{
						if (num >= 4)
						{
							num2 = 5;
							continue;
						}
						int num3 = 0;
						num2 = 14;
						continue;
					}
					case 1:
						num++;
						num2 = 13;
						continue;
					case 2:
						goto IL_016D;
					case 3:
						goto IL_018E;
					case 4:
						return;
					case 5:
						num4 = 1;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015B;
						default:
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						break;
					case 6:
						num4++;
						num2 = 12;
						continue;
					case 7:
						goto IL_015B;
					case 8:
						goto IL_0145;
					case 9:
					{
						int num3;
						if (num3 >= 4)
						{
							num2 = 1;
							continue;
						}
						array[num, num3] = this.ᜈ[num, num3];
						num3++;
						num2 = 3;
						continue;
					}
					case 10:
						goto IL_0123;
					case 11:
						goto IL_0123;
					case 12:
						goto IL_0145;
					case 13:
						goto IL_016D;
					case 14:
						goto IL_018E;
					case 15:
						if (num5 >= 4)
						{
							num2 = 6;
							continue;
						}
						this.ᜈ[num4, num5] = array[num4, (num5 + num4) % this.ᜀ];
						num5++;
						num2 = 11;
						continue;
					}
					break;
					IL_0123:
					num2 = 15;
					continue;
					IL_0145:
					num2 = 7;
					continue;
					IL_015B:
					if (num4 >= 4)
					{
						num2 = 4;
						continue;
					}
					num5 = 0;
					num2 = 10;
					continue;
					IL_016D:
					num2 = 0;
					continue;
					IL_018E:
					num2 = 9;
				}
			}
			return;
		}
	}

	// Token: 0x06005805 RID: 22533 RVA: 0x00466ED0 File Offset: 0x00465ED0
	private void ᜃ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				byte[,] array = new byte[4, 4];
				int num = 0;
				int num2 = 15;
				for (;;)
				{
					int num3;
					int num5;
					switch (num2)
					{
					case 0:
						goto IL_0170;
					case 1:
						goto IL_015E;
					case 2:
						num3 = 1;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015E;
						default:
							if (false)
							{
							}
							num2 = 11;
							continue;
						}
						break;
					case 3:
						num++;
						num2 = 0;
						continue;
					case 4:
						num3++;
						num2 = 6;
						continue;
					case 5:
						goto IL_0126;
					case 6:
						goto IL_0148;
					case 7:
					{
						int num4;
						if (num4 >= 4)
						{
							num2 = 3;
							continue;
						}
						if (true)
						{
						}
						array[num, num4] = this.ᜈ[num, num4];
						num4++;
						num2 = 9;
						continue;
					}
					case 8:
						if (num5 >= 4)
						{
							num2 = 4;
							continue;
						}
						this.ᜈ[num3, (num5 + num3) % this.ᜀ] = array[num3, num5];
						num5++;
						num2 = 13;
						continue;
					case 9:
						goto IL_0191;
					case 10:
						goto IL_0191;
					case 11:
						goto IL_0148;
					case 12:
					{
						if (num >= 4)
						{
							num2 = 2;
							continue;
						}
						int num4 = 0;
						num2 = 10;
						continue;
					}
					case 13:
						goto IL_0126;
					case 14:
						return;
					case 15:
						goto IL_0170;
					}
					break;
					IL_0126:
					num2 = 8;
					continue;
					IL_0148:
					num2 = 1;
					continue;
					IL_015E:
					if (num3 >= 4)
					{
						num2 = 14;
						continue;
					}
					num5 = 0;
					num2 = 5;
					continue;
					IL_0170:
					num2 = 12;
					continue;
					IL_0191:
					num2 = 7;
				}
			}
			return;
		}
	}

	// Token: 0x06005806 RID: 22534 RVA: 0x004670B8 File Offset: 0x004660B8
	private void ᜂ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				byte[,] array = new byte[4, 4];
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_006C;
					case 1:
						goto IL_006C;
					case 2:
					{
						int num3 = 0;
						num2 = 11;
						continue;
					}
					case 3:
					{
						int num4;
						if (num4 >= 4)
						{
							num2 = 8;
							continue;
						}
						array[num, num4] = this.ᜈ[num, num4];
						num4++;
						num2 = 7;
						continue;
					}
					case 4:
						goto IL_0251;
					case 5:
					{
						if (num >= 4)
						{
							num2 = 2;
							continue;
						}
						int num4 = 0;
						num2 = 4;
						continue;
					}
					case 6:
					{
						int num3;
						if (num3 >= 4)
						{
							num2 = 9;
							continue;
						}
						this.ᜈ[0, num3] = sprᦽ.ᜅ(array[0, num3]) ^ sprᦽ.ᜄ(array[1, num3]) ^ sprᦽ.ᜆ(array[2, num3]) ^ sprᦽ.ᜆ(array[3, num3]);
						this.ᜈ[1, num3] = sprᦽ.ᜆ(array[0, num3]) ^ sprᦽ.ᜅ(array[1, num3]) ^ sprᦽ.ᜄ(array[2, num3]) ^ sprᦽ.ᜆ(array[3, num3]);
						this.ᜈ[2, num3] = sprᦽ.ᜆ(array[0, num3]) ^ sprᦽ.ᜆ(array[1, num3]) ^ sprᦽ.ᜅ(array[2, num3]) ^ sprᦽ.ᜄ(array[3, num3]);
						this.ᜈ[3, num3] = sprᦽ.ᜄ(array[0, num3]) ^ sprᦽ.ᜆ(array[1, num3]) ^ sprᦽ.ᜆ(array[2, num3]) ^ sprᦽ.ᜅ(array[3, num3]);
						num3++;
						num2 = 10;
						continue;
					}
					case 7:
						goto IL_0251;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num++;
							num2 = 1;
							continue;
						}
						break;
					case 9:
						return;
					case 10:
						goto IL_00C0;
					case 11:
						goto IL_00C0;
					}
					break;
					IL_006C:
					if (true)
					{
					}
					num2 = 5;
					continue;
					IL_00C0:
					num2 = 6;
					continue;
					IL_0251:
					num2 = 3;
				}
			}
			return;
		}
	}

	// Token: 0x06005807 RID: 22535 RVA: 0x00467338 File Offset: 0x00466338
	private void ᜁ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				for (;;)
				{
					byte[,] array = new byte[4, 4];
					int num = 0;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (num >= 4)
							{
								num2 = 7;
								continue;
							}
							int num3 = 0;
							num2 = 8;
							continue;
						}
						case 1:
							goto IL_0090;
						case 2:
						{
							int num3;
							if (num3 >= 4)
							{
								num2 = 4;
								continue;
							}
							array[num, num3] = this.ᜈ[num, num3];
							num3++;
							num2 = 6;
							continue;
						}
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								goto IL_00D8;
							}
							break;
						case 4:
							num++;
							num2 = 11;
							continue;
						case 5:
							return;
						case 6:
							goto IL_0257;
						case 7:
						{
							int num4 = 0;
							num2 = 3;
							continue;
						}
						case 8:
							goto IL_0257;
						case 9:
						{
							int num4;
							if (num4 >= 4)
							{
								num2 = 5;
								continue;
							}
							this.ᜈ[0, num4] = sprᦽ.ᜀ(array[0, num4]) ^ sprᦽ.ᜂ(array[1, num4]) ^ sprᦽ.ᜁ(array[2, num4]) ^ sprᦽ.ᜃ(array[3, num4]);
							this.ᜈ[1, num4] = sprᦽ.ᜃ(array[0, num4]) ^ sprᦽ.ᜀ(array[1, num4]) ^ sprᦽ.ᜂ(array[2, num4]) ^ sprᦽ.ᜁ(array[3, num4]);
							this.ᜈ[2, num4] = sprᦽ.ᜁ(array[0, num4]) ^ sprᦽ.ᜃ(array[1, num4]) ^ sprᦽ.ᜀ(array[2, num4]) ^ sprᦽ.ᜂ(array[3, num4]);
							this.ᜈ[3, num4] = sprᦽ.ᜂ(array[0, num4]) ^ sprᦽ.ᜁ(array[1, num4]) ^ sprᦽ.ᜃ(array[2, num4]) ^ sprᦽ.ᜀ(array[3, num4]);
							num4++;
							num2 = 10;
							continue;
						}
						case 10:
							goto IL_00D8;
						case 11:
							goto IL_0090;
						}
						break;
						IL_0090:
						num2 = 0;
						continue;
						IL_00D8:
						num2 = 9;
						continue;
						IL_0257:
						num2 = 2;
					}
				}
			}
			return;
		}
	}

	// Token: 0x06005808 RID: 22536 RVA: 0x004675C0 File Offset: 0x004665C0
	private static byte ᜆ(byte A_0)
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
		return A_0;
	}

	// Token: 0x06005809 RID: 22537 RVA: 0x004675FC File Offset: 0x004665FC
	private static byte ᜅ(byte A_0)
	{
		if (true)
		{
		}
		if (A_0 >= 128)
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
				return (byte)(((int)A_0 << 1) ^ 27);
			}
		}
		return (byte)(A_0 << 1);
	}

	// Token: 0x0600580A RID: 22538 RVA: 0x00467650 File Offset: 0x00466650
	private static byte ᜄ(byte A_0)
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
		return sprᦽ.ᜅ(A_0) ^ A_0;
	}

	// Token: 0x0600580B RID: 22539 RVA: 0x00467694 File Offset: 0x00466694
	private static byte ᜃ(byte A_0)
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
		return sprᦽ.ᜅ(sprᦽ.ᜅ(sprᦽ.ᜅ(A_0))) ^ A_0;
	}

	// Token: 0x0600580C RID: 22540 RVA: 0x004676E4 File Offset: 0x004666E4
	private static byte ᜂ(byte A_0)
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
		return sprᦽ.ᜅ(sprᦽ.ᜅ(sprᦽ.ᜅ(A_0))) ^ sprᦽ.ᜅ(A_0) ^ A_0;
	}

	// Token: 0x0600580D RID: 22541 RVA: 0x0046773C File Offset: 0x0046673C
	private static byte ᜁ(byte A_0)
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
		return sprᦽ.ᜅ(sprᦽ.ᜅ(sprᦽ.ᜅ(A_0))) ^ sprᦽ.ᜅ(sprᦽ.ᜅ(A_0)) ^ A_0;
	}

	// Token: 0x0600580E RID: 22542 RVA: 0x00467798 File Offset: 0x00466798
	private static byte ᜀ(byte A_0)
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
		return sprᦽ.ᜅ(sprᦽ.ᜅ(sprᦽ.ᜅ(A_0))) ^ sprᦽ.ᜅ(sprᦽ.ᜅ(A_0)) ^ sprᦽ.ᜅ(A_0);
	}

	// Token: 0x0600580F RID: 22543 RVA: 0x004677F8 File Offset: 0x004667F8
	private void ᜀ()
	{
		for (;;)
		{
			this.ᜆ = new byte[this.ᜀ * (this.ᜂ + 1), 4];
			int num = 0;
			int num2 = 12;
			for (;;)
			{
				int num3;
				byte[] array;
				switch (num2)
				{
				case 0:
					if (this.ᜁ > 6)
					{
						num2 = 15;
						continue;
					}
					goto IL_00CC;
				case 1:
					goto IL_00CC;
				case 2:
					if (num3 % this.ᜁ == 4)
					{
						goto IL_0223;
					}
					goto IL_00CC;
				case 3:
					goto IL_00A5;
				case 4:
					goto IL_0233;
				case 5:
					if (num >= this.ᜁ)
					{
						num2 = 9;
						continue;
					}
					this.ᜆ[num, 0] = this.ᜃ[4 * num];
					this.ᜆ[num, 1] = this.ᜃ[4 * num + 1];
					this.ᜆ[num, 2] = this.ᜃ[4 * num + 2];
					this.ᜆ[num, 3] = this.ᜃ[4 * num + 3];
					num++;
					num2 = 3;
					continue;
				case 6:
					if (num3 >= this.ᜀ * (this.ᜂ + 1))
					{
						num2 = 14;
						continue;
					}
					array[0] = this.ᜆ[num3 - 1, 0];
					array[1] = this.ᜆ[num3 - 1, 1];
					array[2] = this.ᜆ[num3 - 1, 2];
					array[3] = this.ᜆ[num3 - 1, 3];
					num2 = 10;
					continue;
				case 7:
					array = this.ᜁ(array);
					num2 = 1;
					continue;
				case 8:
					if (true)
					{
					}
					array = this.ᜁ(this.ᜀ(array));
					array[0] = array[0] ^ this.ᜇ[num3 / this.ᜁ, 0];
					array[1] = array[1] ^ this.ᜇ[num3 / this.ᜁ, 1];
					array[2] = array[2] ^ this.ᜇ[num3 / this.ᜁ, 2];
					array[3] = array[3] ^ this.ᜇ[num3 / this.ᜁ, 3];
					num2 = 13;
					continue;
				case 9:
					array = new byte[4];
					num3 = this.ᜁ;
					num2 = 11;
					continue;
				case 10:
					if (num3 % this.ᜁ == 0)
					{
						num2 = 8;
						continue;
					}
					num2 = 0;
					continue;
				case 11:
					goto IL_0233;
				case 12:
					goto IL_00A5;
				case 13:
					goto IL_00CC;
				case 14:
					return;
				case 15:
					num2 = 2;
					continue;
				}
				break;
				IL_00A5:
				num2 = 5;
				continue;
				IL_00CC:
				this.ᜆ[num3, 0] = this.ᜆ[num3 - this.ᜁ, 0] ^ array[0];
				this.ᜆ[num3, 1] = this.ᜆ[num3 - this.ᜁ, 1] ^ array[1];
				this.ᜆ[num3, 2] = this.ᜆ[num3 - this.ᜁ, 2] ^ array[2];
				this.ᜆ[num3, 3] = this.ᜆ[num3 - this.ᜁ, 3] ^ array[3];
				num3++;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0223:
					num2 = 7;
					continue;
				default:
					if (false)
					{
					}
					num2 = 4;
					continue;
				}
				IL_0233:
				num2 = 6;
			}
		}
	}

	// Token: 0x06005810 RID: 22544 RVA: 0x00467B94 File Offset: 0x00466B94
	private byte[] ᜁ(byte[] A_0)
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
		return new byte[]
		{
			this.ᜄ[A_0[0] >> 4, (int)(A_0[0] & 15)],
			this.ᜄ[A_0[1] >> 4, (int)(A_0[1] & 15)],
			this.ᜄ[A_0[2] >> 4, (int)(A_0[2] & 15)],
			this.ᜄ[A_0[3] >> 4, (int)(A_0[3] & 15)]
		};
	}

	// Token: 0x06005811 RID: 22545 RVA: 0x00467C3C File Offset: 0x00466C3C
	private byte[] ᜀ(byte[] A_0)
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
		return new byte[]
		{
			A_0[1],
			A_0[2],
			A_0[3],
			A_0[0]
		};
	}

	// Token: 0x06005812 RID: 22546 RVA: 0x00467C98 File Offset: 0x00466C98
	public void ᜋ()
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
	}

	// Token: 0x06005813 RID: 22547 RVA: 0x00467CD4 File Offset: 0x00466CD4
	public string ᜌ()
	{
		int num = 6;
		string text;
		for (;;)
		{
			text = "";
			int num2 = 0;
			int num3 = 1;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0031;
					default:
						if (false)
						{
						}
						if (num2 >= this.ᜃ.Length)
						{
							num3 = 3;
							continue;
						}
						text = text + this.ᜃ[num2].ToString(PdfNamedAction.b("ﲃ뒅", num)) + PdfNamedAction.b("ꒃ", num);
						num2++;
						if (true)
						{
						}
						num3 = 2;
						continue;
					}
					break;
				case 1:
					goto IL_0031;
				case 2:
					goto IL_0033;
				case 3:
					return text;
				}
				break;
				IL_0033:
				num3 = 0;
				continue;
				IL_0031:
				goto IL_0033;
			}
		}
		return text;
	}

	// Token: 0x04003E1B RID: 15899
	private int ᜀ;

	// Token: 0x04003E1C RID: 15900
	private int ᜁ;

	// Token: 0x04003E1D RID: 15901
	private int ᜂ;

	// Token: 0x04003E1E RID: 15902
	private byte[] ᜃ;

	// Token: 0x04003E1F RID: 15903
	private byte[,] ᜄ;

	// Token: 0x04003E20 RID: 15904
	private byte[,] ᜅ;

	// Token: 0x04003E21 RID: 15905
	private byte[,] ᜆ;

	// Token: 0x04003E22 RID: 15906
	private byte[,] ᜇ;

	// Token: 0x04003E23 RID: 15907
	private byte[,] ᜈ;

	// Token: 0x04003E24 RID: 15908
	private sprᦽ.KeySize ᜉ;

	// Token: 0x02000AFB RID: 2811
	public enum KeySize
	{
		// Token: 0x04003E26 RID: 15910
		Bits128,
		// Token: 0x04003E27 RID: 15911
		Bits192,
		// Token: 0x04003E28 RID: 15912
		Bits256
	}
}
