using System;
using System.IO;

// Token: 0x02000A6B RID: 2667
internal class spr\u2529
{
	// Token: 0x06005317 RID: 21271 RVA: 0x0042B2B4 File Offset: 0x0042A2B4
	private spr\u2529(int A_0, int A_1, int A_2, int A_3, int A_4, int A_5, int A_6)
	{
		this.ᜁ = A_0;
		this.ᜄ = A_1;
		this.ᜆ = A_2;
		this.ᜂ = A_3;
		this.ᜃ = A_4;
		this.ᜅ = A_5;
		this.ᜇ = A_6;
	}

	// Token: 0x06005318 RID: 21272 RVA: 0x0042B2FC File Offset: 0x0042A2FC
	public static void ᜀ(spr\u25CD A_0, byte A_1, sprᴒ A_2)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			A_2.ᜀ = (A_1 & 128) == 0;
			int num = (int)(A_1 & 127);
			spr\u2529 spr_u = spr\u2529.ᜀ[num];
			byte[] array = A_0.ᜁ(spr_u.ᜁ - 1);
			MemoryStream memoryStream = new MemoryStream(array);
			try
			{
				spr\u24C4 spr_u24C = new spr\u24C4(memoryStream, true);
				long num2 = spr_u24C.ᜀ(spr_u.ᜄ);
				long num3 = spr_u24C.ᜀ(spr_u.ᜆ);
				A_2.ᜁ = (short)((long)spr_u.ᜅ * (num2 + (long)spr_u.ᜂ));
				A_2.ᜂ = (short)((long)spr_u.ᜇ * (num3 + (long)spr_u.ᜃ));
			}
			finally
			{
				int num4 = 2;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						((IDisposable)memoryStream).Dispose();
						num4 = 1;
						continue;
					case 1:
						goto IL_0107;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0107;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					}
					if (memoryStream == null)
					{
						break;
					}
					num4 = 0;
				}
				IL_0107:;
			}
			return;
		}
		}
	}

	// Token: 0x06005319 RID: 21273 RVA: 0x0042B424 File Offset: 0x0042A424
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2529()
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
		spr\u2529.ᜀ = new spr\u2529[]
		{
			new spr\u2529(2, 0, 8, 0, 0, 0, -1),
			new spr\u2529(2, 0, 8, 0, 0, 0, 1),
			new spr\u2529(2, 0, 8, 0, 256, 0, -1),
			new spr\u2529(2, 0, 8, 0, 256, 0, 1),
			new spr\u2529(2, 0, 8, 0, 512, 0, -1),
			new spr\u2529(2, 0, 8, 0, 512, 0, 1),
			new spr\u2529(2, 0, 8, 0, 768, 0, -1),
			new spr\u2529(2, 0, 8, 0, 768, 0, 1),
			new spr\u2529(2, 0, 8, 0, 1024, 0, -1),
			new spr\u2529(2, 0, 8, 0, 1024, 0, 1),
			new spr\u2529(2, 8, 0, 0, 0, -1, 0),
			new spr\u2529(2, 8, 0, 0, 0, 1, 0),
			new spr\u2529(2, 8, 0, 256, 0, -1, 0),
			new spr\u2529(2, 8, 0, 256, 0, 1, 0),
			new spr\u2529(2, 8, 0, 512, 0, -1, 0),
			new spr\u2529(2, 8, 0, 512, 0, 1, 0),
			new spr\u2529(2, 8, 0, 768, 0, -1, 0),
			new spr\u2529(2, 8, 0, 768, 0, 1, 0),
			new spr\u2529(2, 8, 0, 1024, 0, -1, 0),
			new spr\u2529(2, 8, 0, 1024, 0, 1, 0),
			new spr\u2529(2, 4, 4, 1, 1, -1, -1),
			new spr\u2529(2, 4, 4, 1, 1, 1, -1),
			new spr\u2529(2, 4, 4, 1, 1, -1, 1),
			new spr\u2529(2, 4, 4, 1, 1, 1, 1),
			new spr\u2529(2, 4, 4, 1, 17, -1, -1),
			new spr\u2529(2, 4, 4, 1, 17, 1, -1),
			new spr\u2529(2, 4, 4, 1, 17, -1, 1),
			new spr\u2529(2, 4, 4, 1, 17, 1, 1),
			new spr\u2529(2, 4, 4, 1, 33, -1, -1),
			new spr\u2529(2, 4, 4, 1, 33, 1, -1),
			new spr\u2529(2, 4, 4, 1, 33, -1, 1),
			new spr\u2529(2, 4, 4, 1, 33, 1, 1),
			new spr\u2529(2, 4, 4, 1, 49, -1, -1),
			new spr\u2529(2, 4, 4, 1, 49, 1, -1),
			new spr\u2529(2, 4, 4, 1, 49, -1, 1),
			new spr\u2529(2, 4, 4, 1, 49, 1, 1),
			new spr\u2529(2, 4, 4, 17, 1, -1, -1),
			new spr\u2529(2, 4, 4, 17, 1, 1, -1),
			new spr\u2529(2, 4, 4, 17, 1, -1, 1),
			new spr\u2529(2, 4, 4, 17, 1, 1, 1),
			new spr\u2529(2, 4, 4, 17, 17, -1, -1),
			new spr\u2529(2, 4, 4, 17, 17, 1, -1),
			new spr\u2529(2, 4, 4, 17, 17, -1, 1),
			new spr\u2529(2, 4, 4, 17, 17, 1, 1),
			new spr\u2529(2, 4, 4, 17, 33, -1, -1),
			new spr\u2529(2, 4, 4, 17, 33, 1, -1),
			new spr\u2529(2, 4, 4, 17, 33, -1, 1),
			new spr\u2529(2, 4, 4, 17, 33, 1, 1),
			new spr\u2529(2, 4, 4, 17, 49, -1, -1),
			new spr\u2529(2, 4, 4, 17, 49, 1, -1),
			new spr\u2529(2, 4, 4, 17, 49, -1, 1),
			new spr\u2529(2, 4, 4, 17, 49, 1, 1),
			new spr\u2529(2, 4, 4, 33, 1, -1, -1),
			new spr\u2529(2, 4, 4, 33, 1, 1, -1),
			new spr\u2529(2, 4, 4, 33, 1, -1, 1),
			new spr\u2529(2, 4, 4, 33, 1, 1, 1),
			new spr\u2529(2, 4, 4, 33, 17, -1, -1),
			new spr\u2529(2, 4, 4, 33, 17, 1, -1),
			new spr\u2529(2, 4, 4, 33, 17, -1, 1),
			new spr\u2529(2, 4, 4, 33, 17, 1, 1),
			new spr\u2529(2, 4, 4, 33, 33, -1, -1),
			new spr\u2529(2, 4, 4, 33, 33, 1, -1),
			new spr\u2529(2, 4, 4, 33, 33, -1, 1),
			new spr\u2529(2, 4, 4, 33, 33, 1, 1),
			new spr\u2529(2, 4, 4, 33, 49, -1, -1),
			new spr\u2529(2, 4, 4, 33, 49, 1, -1),
			new spr\u2529(2, 4, 4, 33, 49, -1, 1),
			new spr\u2529(2, 4, 4, 33, 49, 1, 1),
			new spr\u2529(2, 4, 4, 49, 1, -1, -1),
			new spr\u2529(2, 4, 4, 49, 1, 1, -1),
			new spr\u2529(2, 4, 4, 49, 1, -1, 1),
			new spr\u2529(2, 4, 4, 49, 1, 1, 1),
			new spr\u2529(2, 4, 4, 49, 17, -1, -1),
			new spr\u2529(2, 4, 4, 49, 17, 1, -1),
			new spr\u2529(2, 4, 4, 49, 17, -1, 1),
			new spr\u2529(2, 4, 4, 49, 17, 1, 1),
			new spr\u2529(2, 4, 4, 49, 33, -1, -1),
			new spr\u2529(2, 4, 4, 49, 33, 1, -1),
			new spr\u2529(2, 4, 4, 49, 33, -1, 1),
			new spr\u2529(2, 4, 4, 49, 33, 1, 1),
			new spr\u2529(2, 4, 4, 49, 49, -1, -1),
			new spr\u2529(2, 4, 4, 49, 49, 1, -1),
			new spr\u2529(2, 4, 4, 49, 49, -1, 1),
			new spr\u2529(2, 4, 4, 49, 49, 1, 1),
			new spr\u2529(3, 8, 8, 1, 1, -1, -1),
			new spr\u2529(3, 8, 8, 1, 1, 1, -1),
			new spr\u2529(3, 8, 8, 1, 1, -1, 1),
			new spr\u2529(3, 8, 8, 1, 1, 1, 1),
			new spr\u2529(3, 8, 8, 1, 257, -1, -1),
			new spr\u2529(3, 8, 8, 1, 257, 1, -1),
			new spr\u2529(3, 8, 8, 1, 257, -1, 1),
			new spr\u2529(3, 8, 8, 1, 257, 1, 1),
			new spr\u2529(3, 8, 8, 1, 513, -1, -1),
			new spr\u2529(3, 8, 8, 1, 513, 1, -1),
			new spr\u2529(3, 8, 8, 1, 513, -1, 1),
			new spr\u2529(3, 8, 8, 1, 513, 1, 1),
			new spr\u2529(3, 8, 8, 257, 1, -1, -1),
			new spr\u2529(3, 8, 8, 257, 1, 1, -1),
			new spr\u2529(3, 8, 8, 257, 1, -1, 1),
			new spr\u2529(3, 8, 8, 257, 1, 1, 1),
			new spr\u2529(3, 8, 8, 257, 257, -1, -1),
			new spr\u2529(3, 8, 8, 257, 257, 1, -1),
			new spr\u2529(3, 8, 8, 257, 257, -1, 1),
			new spr\u2529(3, 8, 8, 257, 257, 1, 1),
			new spr\u2529(3, 8, 8, 257, 513, -1, -1),
			new spr\u2529(3, 8, 8, 257, 513, 1, -1),
			new spr\u2529(3, 8, 8, 257, 513, -1, 1),
			new spr\u2529(3, 8, 8, 257, 513, 1, 1),
			new spr\u2529(3, 8, 8, 513, 1, -1, -1),
			new spr\u2529(3, 8, 8, 513, 1, 1, -1),
			new spr\u2529(3, 8, 8, 513, 1, -1, 1),
			new spr\u2529(3, 8, 8, 513, 1, 1, 1),
			new spr\u2529(3, 8, 8, 513, 257, -1, -1),
			new spr\u2529(3, 8, 8, 513, 257, 1, -1),
			new spr\u2529(3, 8, 8, 513, 257, -1, 1),
			new spr\u2529(3, 8, 8, 513, 257, 1, 1),
			new spr\u2529(3, 8, 8, 513, 513, -1, -1),
			new spr\u2529(3, 8, 8, 513, 513, 1, -1),
			new spr\u2529(3, 8, 8, 513, 513, -1, 1),
			new spr\u2529(3, 8, 8, 513, 513, 1, 1),
			new spr\u2529(4, 12, 12, 0, 0, -1, -1),
			new spr\u2529(4, 12, 12, 0, 0, 1, -1),
			new spr\u2529(4, 12, 12, 0, 0, -1, 1),
			new spr\u2529(4, 12, 12, 0, 0, 1, 1),
			new spr\u2529(5, 16, 16, 0, 0, -1, -1),
			new spr\u2529(5, 16, 16, 0, 0, 1, -1),
			new spr\u2529(5, 16, 16, 0, 0, -1, 1),
			new spr\u2529(5, 16, 16, 0, 0, 1, 1)
		};
	}

	// Token: 0x04003B71 RID: 15217
	private static readonly spr\u2529[] ᜀ;

	// Token: 0x04003B72 RID: 15218
	private readonly int ᜁ;

	// Token: 0x04003B73 RID: 15219
	private readonly int ᜂ;

	// Token: 0x04003B74 RID: 15220
	private readonly int ᜃ;

	// Token: 0x04003B75 RID: 15221
	private readonly int ᜄ;

	// Token: 0x04003B76 RID: 15222
	private readonly int ᜅ;

	// Token: 0x04003B77 RID: 15223
	private readonly int ᜆ;

	// Token: 0x04003B78 RID: 15224
	private readonly int ᜇ;
}
