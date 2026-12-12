using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020007F7 RID: 2039
internal class sprᴧ
{
	// Token: 0x06003E4C RID: 15948 RVA: 0x003275F4 File Offset: 0x003265F4
	public static spr\u21B5 ᜀ(spr\u1BA2 A_0, string A_1)
	{
		MemoryStream memoryStream = new MemoryStream();
		byte[] array;
		try
		{
			if (true)
			{
			}
			A_0.ᜀ(memoryStream);
			array = spr\u1CC6.ᜀ(memoryStream);
		}
		finally
		{
			for (;;)
			{
				IL_0020:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						((IDisposable)memoryStream).Dispose();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0020;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					case 1:
						goto IL_0073;
					}
					if (memoryStream == null)
					{
						goto IL_0075;
					}
					num = 0;
				}
			}
			IL_0073:
			IL_0075:;
		}
		return sprᴧ.ᜁ(array, A_1);
	}

	// Token: 0x06003E4D RID: 15949 RVA: 0x00327698 File Offset: 0x00326698
	private static spr\u21B5 ᜁ(byte[] A_0, string A_1)
	{
		int num = 9;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		byte[] array = sprᴧ.ᜀ(A_0, A_1);
		spr\u21B5 spr_u21B = new spr\u21B5(A_1, PdfNamedAction.b("\ue686麗ﮊ\ue18c\ue68e\uf290\uf292\ue194ﺖ\uf698\uf59a늜\ue99e쾠잢认쪦\udaa8蚪\uddac캮튰\ud8b2풴킶\udcb8閺튼\uddbeꟀ뛂뛄꓆\ua8c8뿊\ua8ccꯎﳐ볒ꗔ닖럘꿚ꓜ꿞蓠", num));
		spr_u21B.ᜅ().Write(array, 0, array.Length);
		return spr_u21B;
	}

	// Token: 0x06003E4E RID: 15950 RVA: 0x0032770C File Offset: 0x0032670C
	private static byte[] ᜀ(byte[] A_0, string A_1)
	{
		for (;;)
		{
			for (;;)
			{
				byte[] array = sprᴧ.ᜀ(A_1);
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_004A;
					case 1:
						goto IL_0035;
					case 2:
						goto IL_0035;
					case 3:
					{
						if (num >= 32)
						{
							num2 = 0;
							continue;
						}
						int num3 = array.Length - num % array.Length - 1;
						int num4 = num;
						A_0[num4] ^= array[num3];
						num++;
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					}
					break;
					IL_0035:
					num2 = 3;
				}
			}
			IL_004A:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0060;
			}
		}
		IL_0060:
		if (false)
		{
		}
		return A_0;
	}

	// Token: 0x06003E4F RID: 15951 RVA: 0x003277C0 File Offset: 0x003267C0
	private static byte[] ᜀ(string A_0)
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
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(A_0);
		return spr\u1CC6.ᜀ(new Guid(fileNameWithoutExtension));
	}
}
