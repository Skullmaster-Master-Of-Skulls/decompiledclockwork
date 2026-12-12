using System;
using System.Collections.Generic;
using System.IO;
using Spire.CompoundFile.Doc;

// Token: 0x0200019A RID: 410
internal class spr\u1CC8
{
	// Token: 0x06000FBA RID: 4026 RVA: 0x000F50C8 File Offset: 0x000F40C8
	public spr\u1CC8()
	{
		this.ᜁ = new List<int>();
	}

	// Token: 0x06000FBB RID: 4027 RVA: 0x000F50F4 File Offset: 0x000F40F4
	public spr\u1CC8(Stream A_0, spr\u250C A_1)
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
				long num5 = spr\u20BF.ᜀ(i, num3);
				this.ᜂ.Add(i);
				A_0.Position = num5;
				A_0.Read(array, 0, num2);
				Buffer.BlockCopy(array, 0, array2, 0, num2 - 4);
				this.ᜁ.AddRange(array2);
				i = BitConverter.ToInt32(array, num2 - 4);
			}
		}
	}

	// Token: 0x06000FBC RID: 4028 RVA: 0x000F51D8 File Offset: 0x000F41D8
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

	// Token: 0x06000FBD RID: 4029 RVA: 0x000F521C File Offset: 0x000F421C
	internal void ᜀ(Stream A_0, spr\u250C A_1)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			for (;;)
			{
				IL_0025:
				int num3;
				int num4;
				int num5;
				int num6;
				int num7;
				int num8;
				int count2;
				long num10;
				int num11;
				switch (num2)
				{
				case 0:
					goto IL_034D;
				case 1:
					num3 = -2;
					goto IL_0257;
				case 2:
					num2 = 4;
					continue;
				case 3:
					num2 = 15;
					continue;
				case 4:
				{
					if (num4 >= 109)
					{
						num2 = 9;
						continue;
					}
					int[] array;
					array[num4] = this.ᜁ[num4];
					num4++;
					num2 = 0;
					continue;
				}
				case 5:
				{
					int count;
					if (num4 < count)
					{
						num2 = 2;
						continue;
					}
					goto IL_0125;
				}
				case 6:
					num5 = this.ᜁ[num4];
					goto IL_03D3;
				case 8:
					if (num6 >= num7)
					{
						num2 = 26;
						continue;
					}
					num2 = 13;
					continue;
				case 9:
					num2 = 25;
					continue;
				case 10:
				{
					if (num8 >= count2)
					{
						num2 = 24;
						continue;
					}
					int num9 = this.ᜂ[num8];
					num10 = A_1.ᜅ(num9);
					num6 = 0;
					num11 = 0;
					num2 = 14;
					continue;
				}
				case 11:
					goto IL_034D;
				case 12:
					goto IL_0371;
				case 13:
				{
					int count;
					if (num4 >= count)
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					num2 = 6;
					continue;
				}
				case 14:
					goto IL_0371;
				case 15:
					num5 = -1;
					goto IL_03D3;
				case 16:
					num2 = 29;
					continue;
				case 17:
					goto IL_021A;
				case 18:
				{
					if (num4 >= 109)
					{
						num2 = 16;
						continue;
					}
					int[] array;
					array[num4] = -1;
					num4++;
					num2 = 22;
					continue;
				}
				case 19:
					goto IL_00BA;
				case 20:
					goto IL_02F9;
				case 21:
					goto IL_02F9;
				case 22:
					goto IL_0125;
				case 23:
					A_1.ᜀ(this.ᜂ[0]);
					A_1.ᜃ(this.ᜂ.Count);
					num2 = 17;
					continue;
				case 24:
					return;
				case 25:
					goto IL_0125;
				case 26:
					num2 = 30;
					continue;
				case 27:
					num2 = 28;
					continue;
				case 28:
					num3 = this.ᜂ[num8 + 1];
					goto IL_0257;
				case 29:
					if (this.ᜂ.Count > 0)
					{
						num2 = 23;
						continue;
					}
					goto IL_021A;
				case 30:
					if (num8 != count2 - 1)
					{
						num2 = 27;
						continue;
					}
					num2 = 1;
					continue;
				}
				while (A_0 != null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						if (false)
						{
						}
						int count = this.ᜁ.Count;
						int[] array = A_1.ᜂ();
						num4 = 0;
						num2 = 11;
						goto IL_0025;
					}
					}
				}
				num2 = 19;
				continue;
				IL_0125:
				num2 = 18;
				continue;
				IL_021A:
				byte[] array2 = new byte[A_1.ᜁ()];
				int num12 = A_1.ᜁ();
				num7 = num12 / 4 - 1;
				num8 = 0;
				count2 = this.ᜂ.Count;
				num2 = 21;
				continue;
				IL_0257:
				int num13 = num3;
				byte[] bytes = BitConverter.GetBytes(num13);
				Buffer.BlockCopy(bytes, 0, array2, num12 - 4, 4);
				A_0.Position = num10;
				A_0.Write(array2, 0, num12);
				num8++;
				num2 = 20;
				continue;
				IL_02F9:
				num2 = 10;
				continue;
				IL_034D:
				num2 = 5;
				continue;
				IL_0371:
				num2 = 8;
				continue;
				IL_03D3:
				int num14 = num5;
				byte[] bytes2 = BitConverter.GetBytes(num14);
				Buffer.BlockCopy(bytes2, 0, array2, num11, 4);
				num6++;
				num4++;
				num11 += 4;
				num2 = 12;
			}
			IL_00BA:
			throw new ArgumentNullException(ClipboardData.b("\u0a78\u0f7a\u0f7c\u1a7e\ue080\uee82", num));
		}
		}
	}

	// Token: 0x06000FBE RID: 4030 RVA: 0x000F5634 File Offset: 0x000F4634
	internal void ᜃ(int A_0, sprᬩ A_1)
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
					goto IL_005E;
				case 1:
				{
					int num3 = (int)Math.Ceiling((double)(num * 4) / (double)(A_1.ᜁ() - 4));
					this.ᜂ(num3, A_1);
					num2 = 0;
					continue;
				}
				case 2:
					if (num > 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_0060;
				}
				break;
			}
		}
		IL_005E:
		IL_0060:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_005E;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x06000FBF RID: 4031 RVA: 0x000F56C8 File Offset: 0x000F46C8
	private void ᜂ(int A_0, sprᬩ A_1)
	{
		int count;
		for (;;)
		{
			for (;;)
			{
				count = this.ᜂ.Count;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (count > A_0)
						{
							num = 2;
							continue;
						}
						goto IL_008A;
					case 1:
						if (count != A_0)
						{
							num = 0;
							continue;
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
							num = 3;
							continue;
						}
						break;
					case 2:
						goto IL_007F;
					case 3:
						return;
					}
					break;
				}
			}
		}
		return;
		IL_007F:
		if (true)
		{
		}
		this.ᜁ(count - A_0, A_1);
		return;
		IL_008A:
		this.ᜀ(A_0 - count, A_1);
	}

	// Token: 0x06000FC0 RID: 4032 RVA: 0x000F576C File Offset: 0x000F476C
	private void ᜁ(int A_0, sprᬩ A_1)
	{
		int num = 4;
		int num2 = 2;
		for (;;)
		{
			int num3;
			int num5;
			switch (num2)
			{
			case 0:
				goto IL_00A8;
			case 1:
				goto IL_00DE;
			case 3:
				if (A_1 == null)
				{
					num2 = 9;
					continue;
				}
				goto IL_005C;
			case 4:
				return;
			case 5:
				goto IL_00A8;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005C;
				default:
				{
					if (false)
					{
					}
					if (num3 >= A_0)
					{
						num2 = 1;
						continue;
					}
					int num4 = this.ᜂ[num5];
					A_1.ᜄ(num4);
					num3++;
					num5--;
					num2 = 0;
					continue;
				}
				}
				break;
			case 7:
				goto IL_004D;
			case 8:
				if (A_0 == 0)
				{
					num2 = 4;
					continue;
				}
				num2 = 3;
				continue;
			case 9:
				goto IL_0141;
			}
			if (A_0 < 0)
			{
				num2 = 7;
				continue;
			}
			num2 = 8;
			continue;
			IL_005C:
			num3 = 0;
			num5 = this.ᜂ.Count - 1;
			num2 = 5;
			continue;
			IL_00A8:
			num2 = 6;
		}
		IL_004D:
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(ClipboardData.b("ᥩ५൭ѯᵱٳ㕵\u1777\u0f79ቻ\u0a7d", num));
		IL_00DE:
		this.ᜂ.RemoveRange(this.ᜂ.Count - A_0, A_0);
		throw new NotImplementedException();
		IL_0141:
		throw new ArgumentNullException(ClipboardData.b("౩൫\u1a6d", num));
	}

	// Token: 0x06000FC1 RID: 4033 RVA: 0x000F58E0 File Offset: 0x000F48E0
	private void ᜀ(int A_0, sprᬩ A_1)
	{
		int num = 11;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00B9;
			case 1:
			{
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				int num3 = 0;
				num2 = 0;
				continue;
			}
			case 2:
				return;
			case 3:
				goto IL_00B9;
			case 4:
				goto IL_00F8;
			case 6:
				goto IL_006C;
			case 7:
			{
				int num3;
				if (num3 >= A_0)
				{
					num2 = 2;
					continue;
				}
				int num4 = A_1.ᜁ(-4);
				this.ᜂ.Add(num4);
				num3++;
				num2 = 3;
				continue;
			}
			}
			if (A_0 >= 0)
			{
				num2 = 1;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0091;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				num2 = 6;
				continue;
			}
			IL_00B9:
			num2 = 7;
		}
		IL_006C:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ɰᙲᙴͶᙸॺ㹼ၾ\uf480\ued82\uf184", num));
		IL_0091:
		throw new ArgumentNullException(ClipboardData.b("ᝰቲŴ", num));
		IL_00F8:
		goto IL_0091;
	}

	// Token: 0x0400178A RID: 6026
	public const int ᜀ = 109;

	// Token: 0x0400178B RID: 6027
	private List<int> ᜁ;

	// Token: 0x0400178C RID: 6028
	private List<int> ᜂ = new List<int>();
}
