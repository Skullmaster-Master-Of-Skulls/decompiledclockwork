using System;
using System.Collections.Generic;
using System.IO;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x02000548 RID: 1352
internal class spr\u23D5
{
	// Token: 0x06005221 RID: 21025 RVA: 0x00332534 File Offset: 0x00331534
	public spr\u23D5()
	{
		this.ᜁ = new List<int>();
	}

	// Token: 0x06005222 RID: 21026 RVA: 0x00332560 File Offset: 0x00331560
	public spr\u23D5(Stream A_0, spr\u19E8 A_1)
	{
		int num = A_1.ᜎ();
		int num2 = A_1.ᜁ();
		ushort num3 = A_1.ᜍ();
		int num4 = 109 + num * (num2 - 4) / 4;
		this.ᜁ = new List<int>(num4);
		this.ᜁ.AddRange(A_1.ᜂ());
		if (num > 0)
		{
			int i = A_1.ᜋ();
			A_1.ᜍ();
			byte[] array = new byte[num2];
			int[] array2 = new int[num2 / 4 - 1];
			while (i >= 0)
			{
				long num5 = spr\u2604.ᜀ(i, num3);
				this.ᜂ.Add(i);
				A_0.Position = num5;
				A_0.Read(array, 0, num2);
				Buffer.BlockCopy(array, 0, array2, 0, num2 - 4);
				this.ᜁ.AddRange(array2);
				i = BitConverter.ToInt32(array, num2 - 4);
			}
		}
	}

	// Token: 0x06005223 RID: 21027 RVA: 0x00332644 File Offset: 0x00331644
	public List<int> ᜀ()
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
		return this.ᜁ;
	}

	// Token: 0x06005224 RID: 21028 RVA: 0x00332688 File Offset: 0x00331688
	internal void ᜀ(Stream A_0, spr\u19E8 A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 27;
			for (;;)
			{
				int num3;
				int[] array;
				int num4;
				int num5;
				int num6;
				int count;
				long num8;
				int num9;
				int count2;
				int num10;
				int num11;
				switch (num2)
				{
				case 0:
					goto IL_0125;
				case 1:
					num2 = 21;
					continue;
				case 2:
					num2 = 0;
					continue;
				case 3:
					A_1.ᜀ(this.ᜂ[0]);
					A_1.ᜃ(this.ᜂ.Count);
					num2 = 23;
					continue;
				case 4:
					goto IL_0331;
				case 5:
					if (num3 >= 109)
					{
						num2 = 28;
						continue;
					}
					array[num3] = -1;
					num3++;
					num2 = 25;
					continue;
				case 6:
					goto IL_02D3;
				case 7:
					if (num4 >= num5)
					{
						num2 = 30;
						continue;
					}
					num2 = 11;
					continue;
				case 8:
					goto IL_0331;
				case 9:
				{
					if (num6 >= count)
					{
						num2 = 10;
						continue;
					}
					int num7 = this.ᜂ[num6];
					num8 = A_1.ᜅ(num7);
					num4 = 0;
					num9 = 0;
					num2 = 12;
					continue;
				}
				case 10:
					return;
				case 11:
					if (num3 >= count2)
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					num2 = 22;
					continue;
				case 12:
					goto IL_0355;
				case 13:
					num10 = -2;
					goto IL_024D;
				case 14:
					goto IL_00BA;
				case 15:
					num2 = 20;
					continue;
				case 16:
					num2 = 24;
					continue;
				case 17:
					goto IL_02D3;
				case 18:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0376;
					default:
						if (false)
						{
						}
						goto IL_0355;
					}
					break;
				case 19:
					if (this.ᜂ.Count > 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_0210;
				case 20:
					if (num3 >= 109)
					{
						num2 = 2;
						continue;
					}
					array[num3] = this.ᜁ[num3];
					num3++;
					num2 = 8;
					continue;
				case 21:
					num11 = -1;
					goto IL_03B7;
				case 22:
					num11 = this.ᜁ[num3];
					goto IL_03B7;
				case 23:
					goto IL_0210;
				case 24:
					num10 = this.ᜂ[num6 + 1];
					goto IL_024D;
				case 25:
					goto IL_0125;
				case 26:
					if (num3 < count2)
					{
						num2 = 15;
						continue;
					}
					goto IL_0125;
				case 28:
					num2 = 19;
					continue;
				case 29:
					if (num6 != count - 1)
					{
						num2 = 16;
						continue;
					}
					num2 = 13;
					continue;
				case 30:
					goto IL_0376;
				}
				if (A_0 == null)
				{
					num2 = 14;
					continue;
				}
				count2 = this.ᜁ.Count;
				array = A_1.ᜂ();
				num3 = 0;
				num2 = 4;
				continue;
				IL_0125:
				num2 = 5;
				continue;
				IL_0210:
				byte[] array2 = new byte[A_1.ᜁ()];
				int num12 = A_1.ᜁ();
				num5 = num12 / 4 - 1;
				num6 = 0;
				count = this.ᜂ.Count;
				num2 = 17;
				continue;
				IL_024D:
				int num13 = num10;
				byte[] bytes = BitConverter.GetBytes(num13);
				Buffer.BlockCopy(bytes, 0, array2, num12 - 4, 4);
				A_0.Position = num8;
				A_0.Write(array2, 0, num12);
				num6++;
				num2 = 6;
				continue;
				IL_02D3:
				num2 = 9;
				continue;
				IL_0331:
				num2 = 26;
				continue;
				IL_0355:
				num2 = 7;
				continue;
				IL_0376:
				num2 = 29;
				continue;
				IL_03B7:
				int num14 = num11;
				byte[] bytes2 = BitConverter.GetBytes(num14);
				Buffer.BlockCopy(bytes2, 0, array2, num9, 4);
				num4++;
				num3++;
				num9 += 4;
				num2 = 18;
			}
			IL_00BA:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨸伺似娾\u2040⹂", num));
		}
		}
	}

	// Token: 0x06005225 RID: 21029 RVA: 0x00332AA0 File Offset: 0x00331AA0
	internal void ᜃ(int A_0, sprប A_1)
	{
		for (;;)
		{
			int num = A_0 - 109;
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
						return;
					default:
					{
						if (false)
						{
						}
						int num3 = (int)Math.Ceiling((double)(num * 4) / (double)(A_1.ᜁ() - 4));
						this.ᜂ(num3, A_1);
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					}
					break;
				case 2:
					if (num > 0)
					{
						num2 = 1;
						continue;
					}
					return;
				}
				break;
			}
		}
	}

	// Token: 0x06005226 RID: 21030 RVA: 0x00332B34 File Offset: 0x00331B34
	private void ᜂ(int A_0, sprប A_1)
	{
		int count;
		for (;;)
		{
			count = this.ᜂ.Count;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0038;
				case 1:
					if (count == A_0)
					{
						num = 0;
						continue;
					}
					num = 3;
					continue;
				case 2:
					goto IL_0059;
				case 3:
					if (count > A_0)
					{
						num = 2;
						continue;
					}
					goto IL_008A;
				}
				break;
			}
		}
		IL_0038:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_008A:
			this.ᜀ(A_0 - count, A_1);
			return;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			return;
		}
		IL_0059:
		this.ᜁ(count - A_0, A_1);
	}

	// Token: 0x06005227 RID: 21031 RVA: 0x00332BD8 File Offset: 0x00331BD8
	private void ᜁ(int A_0, sprប A_1)
	{
		int num = 5;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0098;
			case 1:
			{
				int num3;
				if (num3 >= A_0)
				{
					num2 = 3;
					continue;
				}
				int num5;
				int num4 = this.ᜂ[num5];
				A_1.ᜄ(num4);
				num3++;
				num5--;
				num2 = 2;
				continue;
			}
			case 2:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0069;
				default:
					if (false)
					{
					}
					goto IL_0098;
				}
				break;
			case 3:
				goto IL_00BC;
			case 4:
				if (A_0 == 0)
				{
					num2 = 6;
					continue;
				}
				num2 = 7;
				continue;
			case 5:
				goto IL_0141;
			case 6:
				return;
			case 7:
			{
				if (A_1 == null)
				{
					num2 = 5;
					continue;
				}
				int num3 = 0;
				int num5 = this.ᜂ.Count - 1;
				num2 = 0;
				continue;
			}
			case 8:
				goto IL_004D;
			}
			if (A_0 < 0)
			{
				num2 = 8;
				continue;
			}
			num2 = 4;
			continue;
			IL_0098:
			num2 = 1;
		}
		IL_004D:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䠺堼尾㕀ⱂ㝄ц♈㹊⍌㭎", num));
		IL_0069:
		throw new ArgumentNullException(RecordTableEnumerator.b("崺尼䬾", num));
		IL_00BC:
		this.ᜂ.RemoveRange(this.ᜂ.Count - A_0, A_0);
		throw new NotImplementedException();
		IL_0141:
		goto IL_0069;
	}

	// Token: 0x06005228 RID: 21032 RVA: 0x00332D4C File Offset: 0x00331D4C
	private void ᜀ(int A_0, sprប A_1)
	{
		int num = 4;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00C3;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0091;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				goto IL_00F8;
			case 3:
				goto IL_00C3;
			case 4:
				return;
			case 5:
			{
				int num3;
				if (num3 >= A_0)
				{
					num2 = 4;
					continue;
				}
				int num4 = A_1.ᜁ(-4);
				this.ᜂ.Add(num4);
				num3++;
				num2 = 3;
				continue;
			}
			case 6:
			{
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				int num3 = 0;
				num2 = 0;
				continue;
			}
			case 7:
				goto IL_006C;
			}
			if (A_0 < 0)
			{
				if (true)
				{
				}
				num2 = 7;
				continue;
			}
			num2 = 6;
			continue;
			IL_00C3:
			num2 = 5;
		}
		IL_006C:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䤹夻崽㐿ⵁ㙃Յ❇㽉≋㩍", num));
		IL_0091:
		throw new ArgumentNullException(RecordTableEnumerator.b("尹崻䨽", num));
		IL_00F8:
		goto IL_0091;
	}

	// Token: 0x040024A0 RID: 9376
	public const int ᜀ = 109;

	// Token: 0x040024A1 RID: 9377
	private List<int> ᜁ;

	// Token: 0x040024A2 RID: 9378
	private List<int> ᜂ = new List<int>();
}
