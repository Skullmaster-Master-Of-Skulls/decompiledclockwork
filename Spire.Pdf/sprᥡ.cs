using System;
using System.Collections;
using System.Drawing;

// Token: 0x02000557 RID: 1367
internal class sprᥡ
{
	// Token: 0x06002555 RID: 9557 RVA: 0x001CDCDC File Offset: 0x001CCCDC
	public spr\u1944 ᜀ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			if (this.ᜀ.Count != 0)
			{
				return (spr\u1944)this.ᜀ.Peek();
			}
			break;
		}
		return new spr\u1944();
	}

	// Token: 0x06002556 RID: 9558 RVA: 0x001CDD3C File Offset: 0x001CCD3C
	public void ᜀ(spr\u25CB A_0)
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
		spr\u1944 spr_u = this.ᜀ().ᜁ(A_0);
		this.ᜀ.Push(spr_u);
	}

	// Token: 0x06002557 RID: 9559 RVA: 0x001CDD90 File Offset: 0x001CCD90
	public void ᜁ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return;
			case 2:
				this.ᜀ.Pop();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
			IL_001C:
			if (this.ᜀ.Count > 0)
			{
				num = 2;
				continue;
			}
			break;
			goto IL_001C;
		}
	}

	// Token: 0x06002558 RID: 9560 RVA: 0x001CDE18 File Offset: 0x001CCE18
	public sprᡞ ᜀ(RectangleF A_0)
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
		spr\u1944 spr_u = this.ᜀ();
		spr\u25FD spr_u25FD = spr_u.ᜂ();
		spr\u25FD spr_u25FD2 = spr_u.ᜄ();
		return new sprᡞ(spr_u25FD, spr_u25FD2);
	}

	// Token: 0x04001EE9 RID: 7913
	private readonly Stack ᜀ = new Stack();
}
