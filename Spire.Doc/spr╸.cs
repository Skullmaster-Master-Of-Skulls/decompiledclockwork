using System;
using System.IO;
using Spire.CompoundFile.Doc;

// Token: 0x0200019C RID: 412
internal abstract class spr\u2578 : Stream
{
	// Token: 0x06000FEB RID: 4075 RVA: 0x000F7CAC File Offset: 0x000F6CAC
	public spr\u2578(string A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06000FEC RID: 4076 RVA: 0x000F7CC8 File Offset: 0x000F6CC8
	public virtual void ᜀ(spr\u2578 A_0)
	{
		int num = 3;
		int num2 = 1;
		for (;;)
		{
			byte[] array;
			switch (num2)
			{
			case 0:
			{
				int num3;
				if ((num3 = this.Read(array, 0, 32768)) <= 0)
				{
					num2 = 3;
					continue;
				}
				A_0.Write(array, 0, num3);
				goto IL_006B;
			}
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006B;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				goto IL_00AF;
			case 3:
				return;
			case 4:
				goto IL_00AF;
			case 5:
				goto IL_0060;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			array = new byte[32768];
			long position = this.Position;
			num2 = 2;
			continue;
			IL_006B:
			num2 = 4;
			continue;
			IL_00AF:
			num2 = 0;
		}
		IL_0060:
		throw new ArgumentNullException(ClipboardData.b("\u1a68ὪὬ੮ၰṲ", num));
	}

	// Token: 0x06000FED RID: 4077 RVA: 0x000F7DB0 File Offset: 0x000F6DB0
	public string ᜋ()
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
		return this.ᜀ;
	}

	// Token: 0x06000FEE RID: 4078 RVA: 0x000F7DF4 File Offset: 0x000F6DF4
	protected void ᜀ(string A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x04001798 RID: 6040
	private string ᜀ;
}
