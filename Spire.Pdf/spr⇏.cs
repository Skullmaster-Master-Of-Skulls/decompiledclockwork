using System;
using System.IO;

// Token: 0x02000905 RID: 2309
internal class spr\u21CF
{
	// Token: 0x06004737 RID: 18231 RVA: 0x0038A04C File Offset: 0x0038904C
	public spr\u21CF(spr\u25CD A_0)
	{
		this.ᜁ = A_0;
		this.ᜀ = A_0.ᜂ().Position;
	}

	// Token: 0x06004738 RID: 18232 RVA: 0x0038A078 File Offset: 0x00389078
	public Stream ᜀ()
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
		return this.ᜁ.ᜂ();
	}

	// Token: 0x06004739 RID: 18233 RVA: 0x0038A0C0 File Offset: 0x003890C0
	public byte[] ᜁ(int A_0)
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
		return this.ᜁ.ᜁ(A_0);
	}

	// Token: 0x0600473A RID: 18234 RVA: 0x0038A108 File Offset: 0x00389108
	public short ᜂ()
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
		return this.ᜁ.ᜃ();
	}

	// Token: 0x0600473B RID: 18235 RVA: 0x0038A150 File Offset: 0x00389150
	public ushort ᜄ()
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
		return this.ᜁ.ᜆ();
	}

	// Token: 0x0600473C RID: 18236 RVA: 0x0038A198 File Offset: 0x00389198
	public short ᜁ()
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
		return this.ᜁ.ᜃ();
	}

	// Token: 0x0600473D RID: 18237 RVA: 0x0038A1E0 File Offset: 0x003891E0
	public int[] ᜀ(short A_0, int A_1)
	{
		int[] array;
		for (;;)
		{
			IL_0034:
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00AB:
				num = 1;
				break;
			default:
				if (false)
				{
				}
				array = new int[A_1];
				num2 = 0;
				num = 2;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0106;
				case 1:
					goto IL_0106;
				case 2:
					goto IL_00B8;
				case 3:
					goto IL_0106;
				case 4:
					goto IL_0104;
				case 5:
					if (true)
					{
					}
					goto IL_0106;
				case 6:
					goto IL_0106;
				case 7:
					switch (A_0)
					{
					case 1:
						array[num2] = (int)this.ᜁ.ᜃ();
						num = 6;
						continue;
					case 2:
						array[num2] = (int)this.ᜁ.ᜆ();
						num = 0;
						continue;
					case 3:
						array[num2] = this.ᜁ.ᜇ();
						num = 3;
						continue;
					case 4:
						array[num2] = (int)this.ᜁ.ᜄ();
						num = 5;
						continue;
					default:
						num = 4;
						continue;
					}
					break;
				case 8:
					return array;
				case 9:
					goto IL_00B8;
				case 10:
					if (num2 >= A_1)
					{
						num = 8;
						continue;
					}
					num = 7;
					continue;
				}
				goto IL_0034;
				IL_00B8:
				num = 10;
				continue;
				IL_0106:
				num2++;
				num = 9;
			}
			IL_0104:
			goto IL_00AB;
		}
		return array;
	}

	// Token: 0x0600473E RID: 18238 RVA: 0x0038A33C File Offset: 0x0038933C
	public spr\u2095 ᜃ()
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
		return spr\u2095.ᜀ(this);
	}

	// Token: 0x0600473F RID: 18239 RVA: 0x0038A380 File Offset: 0x00389380
	public void ᜀ(int A_0)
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
		this.ᜁ.ᜂ().Position = this.ᜀ + (long)A_0;
	}

	// Token: 0x040032FA RID: 13050
	private readonly long ᜀ;

	// Token: 0x040032FB RID: 13051
	private readonly spr\u25CD ᜁ;
}
