using System;
using System.IO;

// Token: 0x02000AED RID: 2797
internal class spr\u2188
{
	// Token: 0x06005783 RID: 22403 RVA: 0x0045EDC0 File Offset: 0x0045DDC0
	public spr\u2188(MemoryStream A_0)
	{
		this.ᜀ = new spr\u24C4(A_0, false);
	}

	// Token: 0x06005784 RID: 22404 RVA: 0x0045EDE0 File Offset: 0x0045DDE0
	public short ᜀ()
	{
		short num;
		for (;;)
		{
			num = 0;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!this.ᜀ.ᜂ())
					{
						num2 = 1;
						continue;
					}
					num += 1;
					goto IL_007A;
				case 1:
					num2 = 6;
					continue;
				case 2:
					num2 = 3;
					continue;
				case 3:
					if (this.ᜀ.ᜂ())
					{
						if (true)
						{
						}
						num2 = 4;
						continue;
					}
					goto IL_00BB;
				case 4:
					num *= -1;
					num2 = 8;
					continue;
				case 5:
					goto IL_0096;
				case 6:
					if (num > 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_00BB;
				case 7:
					goto IL_0096;
				case 8:
					goto IL_00BB;
				}
				break;
				IL_007A:
				num2 = 7;
				continue;
				IL_00BB:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007A;
				default:
					goto IL_00D1;
				}
				IL_0096:
				num2 = 0;
			}
		}
		IL_00D1:
		if (false)
		{
		}
		return num;
	}

	// Token: 0x04003DEE RID: 15854
	private readonly spr\u24C4 ᜀ;
}
