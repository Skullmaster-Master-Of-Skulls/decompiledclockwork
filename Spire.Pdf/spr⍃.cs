using System;
using System.IO;

// Token: 0x020004FA RID: 1274
internal abstract class spr\u2343
{
	// Token: 0x0600220A RID: 8714
	internal abstract void ᜀ(spr\u24E2 A_0);

	// Token: 0x0600220B RID: 8715 RVA: 0x001A2638 File Offset: 0x001A1638
	internal MemoryStream ᜄ()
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
		MemoryStream memoryStream = new MemoryStream();
		spr\u24E2 spr_u24E = new spr\u24E2(memoryStream);
		this.ᜀ(spr_u24E);
		return memoryStream;
	}

	// Token: 0x0600220C RID: 8716 RVA: 0x001A2688 File Offset: 0x001A1688
	internal byte[] ᜃ()
	{
		MemoryStream memoryStream = this.ᜄ();
		byte[] array;
		try
		{
			if (true)
			{
			}
			array = memoryStream.ToArray();
		}
		finally
		{
			int num = 1;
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
						break;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 2:
					goto IL_006D;
				}
				if (memoryStream == null)
				{
					break;
				}
				num = 0;
			}
			IL_006D:;
		}
		return array;
	}
}
