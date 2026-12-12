using System;
using System.IO;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020004D6 RID: 1238
internal class spr\u24F3
{
	// Token: 0x06004BFC RID: 19452 RVA: 0x002E8D30 File Offset: 0x002E7D30
	public spr\u24F3(BinaryWriter A_0)
	{
		int num = 15;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("㉄㕆⁈㽊⡌㵎", num));
		}
		this.ᜀ = A_0;
	}

	// Token: 0x06004BFD RID: 19453 RVA: 0x002E8D6C File Offset: 0x002E7D6C
	public int ᜀ(byte[] A_0, int A_1)
	{
		int num = 12;
		if (A_0 == null)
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
				break;
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("♁╃㉅⥇", num));
		}
		return this.ᜀ(A_0, A_1, A_0.Length - A_1, 8224);
	}

	// Token: 0x06004BFE RID: 19454 RVA: 0x002E8DDC File Offset: 0x002E7DDC
	public int ᜀ(byte[] A_0, int A_1, int A_2)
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
		return this.ᜀ(A_0, A_1, A_2, 8224);
	}

	// Token: 0x06004BFF RID: 19455 RVA: 0x002E8E28 File Offset: 0x002E7E28
	public int ᜀ(byte[] A_0, int A_1, int A_2, int A_3)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			int num5;
			for (;;)
			{
				int num4;
				int num7;
				switch (num2)
				{
				case 0:
					num2 = 10;
					continue;
				case 1:
					goto IL_02DB;
				case 2:
					num2 = 3;
					continue;
				case 3:
				{
					int num3;
					if (num3 > num4)
					{
						num2 = 4;
						continue;
					}
					return num5;
				}
				case 4:
				{
					int num3;
					int num6 = num3 - num4;
					this.ᜀ.Write(60);
					this.ᜀ.Write((ushort)num6);
					this.ᜀ.Write(A_0, num4, num6);
					num5 += 4 + num6;
					num2 = 14;
					continue;
				}
				case 5:
					num2 = 18;
					continue;
				case 6:
				{
					int num3;
					if (num4 >= num3)
					{
						num2 = 2;
						continue;
					}
					num2 = 24;
					continue;
				}
				case 7:
					num2 = 20;
					continue;
				case 8:
					num2 = 11;
					continue;
				case 9:
					goto IL_00A6;
				case 10:
					if (A_1 < 0)
					{
						num2 = 13;
						continue;
					}
					num2 = 21;
					continue;
				case 11:
				{
					if (A_3 > 8224)
					{
						num2 = 22;
						continue;
					}
					num5 = 0;
					int num3 = A_1 + A_2;
					num4 = A_1;
					num2 = 16;
					continue;
				}
				case 13:
					goto IL_02B2;
				case 14:
					goto IL_0266;
				case 15:
					if (A_3 >= 0)
					{
						num2 = 8;
						continue;
					}
					goto IL_00BE;
				case 16:
					goto IL_00E6;
				case 17:
					if (A_0.Length < A_1)
					{
						goto IL_00D2;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A6;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 18:
					num7 = A_3;
					goto IL_01DF;
				case 19:
					goto IL_00E6;
				case 20:
					if (A_2 < 0)
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					num2 = 15;
					continue;
				case 21:
					if (A_0.Length >= A_1 + A_2)
					{
						num2 = 7;
						continue;
					}
					goto IL_026B;
				case 22:
					goto IL_01B2;
				case 23:
				{
					int num3;
					num7 = num3 - num4;
					goto IL_01DF;
				}
				case 24:
				{
					int num3;
					if (num3 - num4 >= A_3)
					{
						num2 = 5;
						continue;
					}
					num2 = 23;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 17;
				continue;
				IL_00E6:
				num2 = 6;
				continue;
				IL_01DF:
				int num8 = num7;
				this.ᜀ.Write(60);
				this.ᜀ.Write((ushort)num8);
				this.ᜀ.Write(A_0, num4, num8);
				num5 += num8 + 4;
				num4 += A_3;
				num2 = 19;
			}
			IL_00A6:
			throw new ArgumentNullException(RecordTableEnumerator.b("⍆⡈㽊ⱌ", num));
			IL_00BE:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⩆⡈㍊Ṍ♎⭐㙒", num));
			IL_00D2:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㑆㵈⩊㽌㭎", num));
			IL_01B2:
			goto IL_00BE;
			IL_0266:
			return num5;
			IL_026B:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭆ⱈ╊⩌㭎㥐", num));
			IL_02B2:
			goto IL_00D2;
			IL_02DB:
			goto IL_026B;
		}
		}
	}

	// Token: 0x06004C00 RID: 19456 RVA: 0x002E9168 File Offset: 0x002E8168
	public int ᜀ(byte[] A_0, int A_1, spr\u251F A_2, int A_3)
	{
		int num = 11;
		if (A_0 == null)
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
				break;
			}
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("╀≂ㅄ♆", num));
		}
		return this.ᜀ(A_0, A_1, A_0.Length - A_1, 8224, A_2, A_3);
	}

	// Token: 0x06004C01 RID: 19457 RVA: 0x002E91DC File Offset: 0x002E81DC
	public int ᜀ(byte[] A_0, int A_1, int A_2, spr\u251F A_3, int A_4)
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
		return this.ᜀ(A_0, A_1, A_2, 8224, A_3, A_4);
	}

	// Token: 0x06004C02 RID: 19458 RVA: 0x002E922C File Offset: 0x002E822C
	public int ᜀ(byte[] A_0, int A_1, int A_2, int A_3, spr\u251F A_4, int A_5)
	{
		int num = 14;
		int num6;
		bool autoGrowData;
		for (;;)
		{
			IL_0009:
			switch (0)
			{
			default:
			{
				int num2 = 12;
				for (;;)
				{
					int num4;
					int num7;
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 - num4 >= A_3)
						{
							num2 = 27;
							continue;
						}
						num2 = 17;
						continue;
					}
					case 1:
					{
						int num3;
						int num5 = num3 - num4;
						A_4.ᜀ(A_5, 60);
						A_4.ᜀ(A_5 + 2, (ushort)num5);
						A_4.ᜀ(A_5 + 4, A_0, num4, num5);
						num6 += num5 + 4;
						A_5 += num5 + 4;
						num2 = 9;
						continue;
					}
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						default:
							if (false)
							{
							}
							num2 = 10;
							continue;
						}
						break;
					case 3:
						goto IL_0134;
					case 4:
						if (A_1 < 0)
						{
							num2 = 13;
							continue;
						}
						num2 = 20;
						continue;
					case 5:
						if (A_3 >= 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_0139;
					case 6:
						num2 = 18;
						continue;
					case 7:
						num2 = 4;
						continue;
					case 8:
					{
						if (A_5 < 0)
						{
							num2 = 21;
							continue;
						}
						num6 = 0;
						int num3 = A_1 + A_2;
						num4 = A_1;
						autoGrowData = A_4.AutoGrowData;
						A_4.AutoGrowData = true;
						num2 = 11;
						continue;
					}
					case 9:
						goto IL_038F;
					case 10:
						if (A_3 > 8224)
						{
							num2 = 25;
							continue;
						}
						num2 = 14;
						continue;
					case 11:
						goto IL_0311;
					case 13:
						goto IL_00D7;
					case 14:
						if (A_4 == null)
						{
							num2 = 26;
							continue;
						}
						num2 = 8;
						continue;
					case 15:
						if (A_0.Length >= A_1)
						{
							num2 = 7;
							continue;
						}
						goto IL_028F;
					case 16:
						num7 = A_3;
						goto IL_021C;
					case 17:
					{
						int num3;
						num7 = num3 - num4;
						goto IL_021C;
					}
					case 18:
					{
						int num3;
						if (num3 > num4)
						{
							num2 = 1;
							continue;
						}
						goto IL_03C3;
					}
					case 19:
						num2 = 23;
						continue;
					case 20:
						if (A_0.Length >= A_1 + A_2)
						{
							num2 = 19;
							continue;
						}
						goto IL_0332;
					case 21:
						goto IL_0217;
					case 22:
					{
						int num3;
						if (num4 >= num3)
						{
							num2 = 6;
							continue;
						}
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					case 23:
						if (A_2 < 0)
						{
							num2 = 3;
							continue;
						}
						num2 = 5;
						continue;
					case 24:
						goto IL_0311;
					case 25:
						goto IL_01F5;
					case 26:
						goto IL_02EA;
					case 27:
						num2 = 16;
						continue;
					case 28:
						goto IL_00B9;
					}
					if (A_0 == null)
					{
						num2 = 28;
						continue;
					}
					num2 = 15;
					continue;
					IL_021C:
					int num8 = num7;
					A_4.ᜀ(A_5, 60);
					A_4.ᜀ(A_5 + 2, (ushort)num8);
					A_4.ᜀ(A_5 + 4, A_0, num4, num8);
					num6 += num8 + 4;
					A_5 += num8 + 4;
					num4 += A_3;
					num2 = 24;
					continue;
					IL_0311:
					num2 = 22;
				}
				break;
			}
			}
		}
		IL_00B9:
		throw new ArgumentNullException(RecordTableEnumerator.b("⁃❅㱇⭉", num));
		IL_00D7:
		goto IL_028F;
		IL_0134:
		goto IL_0332;
		IL_0139:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⥃❅ぇ᥉╋㑍㕏", num));
		IL_01F5:
		goto IL_0139;
		IL_0217:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭃⁅⹇㥉⥋㩍", num));
		IL_028F:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㝃㉅⥇㡉㡋", num));
		IL_02EA:
		throw new ArgumentNullException(RecordTableEnumerator.b("⁃⍅㭇㹉╋⁍ㅏ♑㵓㥕㙗", num));
		IL_0332:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⡃⍅♇ⵉ㡋♍", num));
		IL_038F:
		IL_03C3:
		A_4.AutoGrowData = autoGrowData;
		return num6;
	}

	// Token: 0x04002293 RID: 8851
	private BinaryWriter ᜀ;
}
