using System;
using System.IO;
using System.Runtime.CompilerServices;

// Token: 0x020006B7 RID: 1719
internal class spr\u21A6 : Stream
{
	// Token: 0x060032A8 RID: 12968 RVA: 0x0029ED08 File Offset: 0x0029DD08
	public spr\u21A6(byte[] A_0, byte[] A_1, int A_2, int A_3, byte A_4)
	{
		this.ᜁ = A_0;
		this.ᜇ = A_1;
		this.ᜆ = BitConverter.GetBytes(A_2);
		this.ᜅ = BitConverter.GetBytes(A_3);
		this.ᜀ = A_4;
		this.ᜃ = BitConverter.GetBytes(this.ᜁ.Length + 2);
		byte[] array = new byte[4];
		this.ᜄ = (this.ᜂ = array);
	}

	// Token: 0x060032A9 RID: 12969 RVA: 0x0029ED78 File Offset: 0x0029DD78
	private void ᜀ(byte[] A_0, int A_1, byte[] A_2, int A_3, int A_4, int A_5)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				if (A_1 >= A_3 + A_5)
				{
					return;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004C;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			case 2:
				num = 1;
				continue;
			case 3:
				goto IL_004C;
			}
			if (A_1 + A_0.Length > A_3)
			{
				if (true)
				{
				}
				num = 2;
				continue;
			}
			break;
			IL_004C:
			int num2 = Math.Max(0, A_3 - A_1);
			int num3 = Math.Max(0, A_1 - A_3) + A_4;
			int num4 = Math.Min(Math.Min(A_5, A_0.Length - num2), A_2.Length - num3);
			Buffer.BlockCopy(A_0, num2, A_2, num3, num4);
			num = 0;
		}
	}

	// Token: 0x060032AA RID: 12970 RVA: 0x0029EE58 File Offset: 0x0029DE58
	private static void ᜀ(byte A_0, byte[] A_1, int A_2)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				if (A_2 >= A_1.Length)
				{
					return;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0044;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			case 3:
				goto IL_0044;
			case 4:
				num = 1;
				continue;
			}
			if (A_2 >= 0)
			{
				if (true)
				{
				}
				num = 4;
				continue;
			}
			break;
			IL_0044:
			A_1[A_2] = A_0;
			num = 0;
		}
	}

	// Token: 0x060032AB RID: 12971 RVA: 0x0029EEEC File Offset: 0x0029DEEC
	private static void ᜀ(byte A_0, byte[] A_1, int A_2, int A_3)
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
		spr\u21A6.ᜀ(A_0, A_1, A_2 - A_3);
	}

	// Token: 0x060032AC RID: 12972 RVA: 0x0029EF34 File Offset: 0x0029DF34
	private static void ᜀ(byte[] A_0, byte[] A_1, int A_2, int A_3)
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
		int num = A_2 - A_3;
		spr\u21A6.ᜀ(A_0[3], A_1, num);
		spr\u21A6.ᜀ(A_0[2], A_1, num + 1);
		spr\u21A6.ᜀ(A_0[1], A_1, num + 2);
		spr\u21A6.ᜀ(A_0[0], A_1, num + 3);
	}

	// Token: 0x060032AD RID: 12973 RVA: 0x0029EFA4 File Offset: 0x0029DFA4
	public virtual void ᜄ()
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
	}

	// Token: 0x060032AE RID: 12974 RVA: 0x0029EFE0 File Offset: 0x0029DFE0
	public virtual int ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num;
		for (;;)
		{
			num = (int)this.Position;
			this.ᜀ(spr\u21A6.ᜐ, 0, A_0, num, A_1, A_2);
			this.ᜀ(this.ᜁ, spr\u21A6.ᜐ.Length, A_0, num, A_1, A_2);
			this.ᜀ(spr\u21A6.ᜏ, spr\u21A6.ᜐ.Length + this.ᜁ.Length, A_0, num, A_1, A_2);
			spr\u21A6.ᜀ(this.ᜆ, A_0, spr\u21A6.ᜑ, num);
			spr\u21A6.ᜀ(this.ᜅ, A_0, spr\u21A6.ᜎ, num);
			spr\u21A6.ᜀ(this.ᜀ, A_0, spr\u21A6.ᜈ, num);
			spr\u21A6.ᜀ(this.ᜄ, A_0, spr\u21A6.ᜌ, num);
			spr\u21A6.ᜀ(this.ᜃ, A_0, spr\u21A6.ᜊ, num);
			if (true)
			{
			}
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0135;
				case 1:
					spr\u21A6.ᜀ(this.ᜇ[0], A_0, spr\u21A6.\u1712, num);
					spr\u21A6.ᜀ(this.ᜇ[1], A_0, spr\u21A6.\u1712 + 1, num);
					num2 = 0;
					continue;
				case 2:
					if (this.ᜇ == null)
					{
						goto IL_0137;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0137;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_0135:
		IL_0137:
		spr\u21A6.ᜀ(this.ᜂ, A_0, spr\u21A6.ᜉ + spr\u21A6.ᜐ.Length + this.ᜁ.Length, num);
		this.Position += (long)A_2;
		return A_2;
	}

	// Token: 0x060032AF RID: 12975 RVA: 0x0029F164 File Offset: 0x0029E164
	public virtual long ᜀ(long A_0, SeekOrigin A_1)
	{
		long num;
		for (;;)
		{
			num = 0L;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch (A_1)
					{
					case SeekOrigin.Begin:
						num = A_0;
						num2 = 3;
						continue;
					case SeekOrigin.Current:
						num += A_0;
						num2 = 1;
						continue;
					case SeekOrigin.End:
						goto IL_007F;
					default:
						if (true)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				case 1:
					goto IL_0095;
				case 2:
					goto IL_0095;
				case 3:
					goto IL_0095;
				case 4:
					goto IL_0095;
				case 5:
					num2 = 2;
					continue;
				}
				break;
				IL_007F:
				num = this.Length + A_0;
				num2 = 4;
				continue;
				IL_0095:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007F;
				default:
					goto IL_00AB;
				}
			}
		}
		IL_00AB:
		if (false)
		{
		}
		long position = this.Position;
		this.Position = Math.Max(0L, Math.Min(num, this.Length));
		return num - position;
	}

	// Token: 0x060032B0 RID: 12976 RVA: 0x0029F248 File Offset: 0x0029E248
	public virtual void ᜁ(long A_0)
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
		throw new NotImplementedException();
	}

	// Token: 0x060032B1 RID: 12977 RVA: 0x0029F288 File Offset: 0x0029E288
	public virtual void ᜁ(byte[] A_0, int A_1, int A_2)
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
		throw new NotImplementedException();
	}

	// Token: 0x060032B2 RID: 12978 RVA: 0x0029F2C8 File Offset: 0x0029E2C8
	public virtual bool ᜂ()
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
		return true;
	}

	// Token: 0x060032B3 RID: 12979 RVA: 0x0029F304 File Offset: 0x0029E304
	public virtual bool ᜁ()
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
		return true;
	}

	// Token: 0x060032B4 RID: 12980 RVA: 0x0029F340 File Offset: 0x0029E340
	public virtual bool ᜀ()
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
		return false;
	}

	// Token: 0x060032B5 RID: 12981 RVA: 0x0029F37C File Offset: 0x0029E37C
	public virtual long ᜅ()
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
		return (long)(spr\u21A6.ᜐ.Length + this.ᜁ.Length + spr\u21A6.ᜏ.Length);
	}

	// Token: 0x060032B6 RID: 12982 RVA: 0x0029F3D0 File Offset: 0x0029E3D0
	[CompilerGenerated]
	public virtual long ᜃ()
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
		return this.\u1713;
	}

	// Token: 0x060032B7 RID: 12983 RVA: 0x0029F414 File Offset: 0x0029E414
	[CompilerGenerated]
	public virtual void ᜀ(long A_0)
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
		this.\u1713 = A_0;
	}

	// Token: 0x060032B8 RID: 12984 RVA: 0x0029F458 File Offset: 0x0029E458
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u21A6()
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
		spr\u21A6.ᜈ = 25;
		spr\u21A6.ᜉ = 0;
		spr\u21A6.ᜊ = 33;
		spr\u21A6.ᜋ = 37;
		spr\u21A6.ᜌ = 29;
		spr\u21A6.ᜍ = 12;
		spr\u21A6.ᜎ = 20;
		spr\u21A6.ᜏ = new byte[]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 73, 69,
			78, 68, 174, 66, 96, 130
		};
		spr\u21A6.ᜐ = new byte[]
		{
			137, 80, 78, 71, 13, 10, 26, 10, 0, 0,
			0, 13, 73, 72, 68, 82, 0, 0, 0, 0,
			0, 0, 0, 0, 8, 6, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 73, 68, 65,
			84, 120, 218
		};
		spr\u21A6.ᜑ = 16;
		spr\u21A6.\u1712 = 41;
	}

	// Token: 0x040027E3 RID: 10211
	private byte ᜀ;

	// Token: 0x040027E4 RID: 10212
	private byte[] ᜁ;

	// Token: 0x040027E5 RID: 10213
	private byte[] ᜂ;

	// Token: 0x040027E6 RID: 10214
	private byte[] ᜃ;

	// Token: 0x040027E7 RID: 10215
	private byte[] ᜄ;

	// Token: 0x040027E8 RID: 10216
	private byte[] ᜅ;

	// Token: 0x040027E9 RID: 10217
	private byte[] ᜆ;

	// Token: 0x040027EA RID: 10218
	private byte[] ᜇ;

	// Token: 0x040027EB RID: 10219
	private static readonly int ᜈ;

	// Token: 0x040027EC RID: 10220
	private static readonly int ᜉ;

	// Token: 0x040027ED RID: 10221
	private static readonly int ᜊ;

	// Token: 0x040027EE RID: 10222
	private static readonly int ᜋ;

	// Token: 0x040027EF RID: 10223
	private static readonly int ᜌ;

	// Token: 0x040027F0 RID: 10224
	private static readonly int ᜍ;

	// Token: 0x040027F1 RID: 10225
	private static readonly int ᜎ;

	// Token: 0x040027F2 RID: 10226
	private static readonly byte[] ᜏ;

	// Token: 0x040027F3 RID: 10227
	private static readonly byte[] ᜐ;

	// Token: 0x040027F4 RID: 10228
	private static readonly int ᜑ;

	// Token: 0x040027F5 RID: 10229
	private static readonly int \u1712;

	// Token: 0x040027F6 RID: 10230
	[CompilerGenerated]
	private long \u1713;
}
