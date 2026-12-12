using System;

// Token: 0x02000754 RID: 1876
internal struct spr\u1D44
{
	// Token: 0x060038A7 RID: 14503 RVA: 0x002DEFEC File Offset: 0x002DDFEC
	public static spr\u1D44 ᜀ(uint A_0)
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
		return new spr\u1D44
		{
			ᜀ = (((A_0 & 255U) << 24) | ((A_0 & 65280U) << 8) | ((A_0 & 16711680U) >> 8) | (A_0 >> 24))
		};
	}

	// Token: 0x060038A8 RID: 14504 RVA: 0x002DF05C File Offset: 0x002DE05C
	public static uint ᜁ(spr\u1D44 A_0)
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
		return A_0.ᜀ;
	}

	// Token: 0x060038A9 RID: 14505 RVA: 0x002DF0A0 File Offset: 0x002DE0A0
	public static byte[] ᜀ(spr\u1D44 A_0)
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
		byte[] array = new byte[4];
		long num = (long)((ulong)A_0.ᜀ);
		array[3] = (byte)(num & 255L);
		array[2] = (byte)((num >> 8) & 255L);
		array[1] = (byte)((num >> 16) & 255L);
		array[0] = (byte)((num >> 24) & 255L);
		return array;
	}

	// Token: 0x04002A77 RID: 10871
	private uint ᜀ;
}
