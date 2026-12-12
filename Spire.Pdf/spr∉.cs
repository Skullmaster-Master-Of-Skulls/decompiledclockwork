using System;
using System.Collections;
using System.IO;

// Token: 0x020009C6 RID: 2502
internal class spr\u2209
{
	// Token: 0x06004D1E RID: 19742 RVA: 0x003EAB90 File Offset: 0x003E9B90
	public void ᜀ(sprἆ A_0)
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
		this.ᜀ = new spr\u2546();
		A_0.ᜀ().ᜂ(true);
		A_0.ᜀ().ᜀ(true);
		this.ᜁ = new sprỹ(A_0, new MemoryStream());
		this.ᜁ.ᜌ();
	}

	// Token: 0x06004D1F RID: 19743 RVA: 0x003EAC0C File Offset: 0x003E9C0C
	public void ᜀ(ArrayList A_0)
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
		this.ᜀ.ᜀ(A_0, this.ᜁ, this.ᜁ.ᜆ().ᜀ().ᜀ);
	}

	// Token: 0x06004D20 RID: 19744 RVA: 0x003EAC70 File Offset: 0x003E9C70
	public Stream ᜀ()
	{
		for (;;)
		{
			this.ᜁ.ᜊ();
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0088;
				case 1:
					if (this.ᜁ.ᜂ().Length <= 0L)
					{
						goto IL_0094;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005F;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 2:
					goto IL_005F;
				}
				break;
				IL_005F:
				this.ᜁ.ᜂ().Seek(0L, SeekOrigin.Begin);
				if (true)
				{
				}
				num = 0;
			}
		}
		IL_0088:
		IL_0094:
		return this.ᜁ.ᜂ();
	}

	// Token: 0x06004D21 RID: 19745 RVA: 0x003EAD1C File Offset: 0x003E9D1C
	public static Stream ᜀ(ArrayList A_0, sprἆ A_1)
	{
		MemoryStream memoryStream;
		for (;;)
		{
			spr\u2546 spr_u = new spr\u2546();
			memoryStream = new MemoryStream();
			sprỹ sprỹ = new sprỹ(A_1, memoryStream);
			A_1.ᜀ().ᜂ(true);
			A_1.ᜀ().ᜀ(true);
			sprỹ.ᜌ();
			spr_u.ᜀ(A_0, sprỹ, A_1.ᜀ().ᜀ);
			sprỹ.ᜊ();
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0098;
				case 1:
					if (memoryStream.Length <= 0L)
					{
						return memoryStream;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0098;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 2:
					return memoryStream;
				}
				break;
				IL_0098:
				memoryStream.Seek(0L, SeekOrigin.Begin);
				if (true)
				{
				}
				num = 2;
			}
		}
		return memoryStream;
	}

	// Token: 0x04003803 RID: 14339
	private spr\u2546 ᜀ;

	// Token: 0x04003804 RID: 14340
	private sprỹ ᜁ;
}
