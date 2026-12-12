using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Token: 0x0200043C RID: 1084
internal class spr\u2106 : spr\u1C8D
{
	// Token: 0x06001BA0 RID: 7072 RVA: 0x00155D98 File Offset: 0x00154D98
	public sprᥳ ᜁ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_004A:
			if (this.ᜀ != null)
			{
				goto IL_0071;
			}
			num = 1;
			break;
		default:
			if (false)
			{
			}
			num = 2;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006F;
			case 1:
				this.ᜀ = new sprᥳ();
				num = 0;
				continue;
			case 2:
				goto IL_002E;
			}
			goto IL_004A;
		}
		IL_002E:
		if (true)
		{
		}
		goto IL_004A;
		IL_006F:
		IL_0071:
		return this.ᜀ;
	}

	// Token: 0x06001BA1 RID: 7073 RVA: 0x00155E1C File Offset: 0x00154E1C
	public void ᜀ(sprᥳ A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06001BA2 RID: 7074 RVA: 0x00155E60 File Offset: 0x00154E60
	public spr\u1C8D ᜀ()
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
		spr\u2106 spr_u = new spr\u2106();
		spr_u.ᜀ(this.ᜁ().ᜁ());
		return spr_u;
	}

	// Token: 0x06001BA3 RID: 7075 RVA: 0x00155EB4 File Offset: 0x00154EB4
	public void ᜀ(spr\u1BE7 A_0, sprᶃ A_1, spr\u2481 A_2)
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
		A_0.ᜀ(WrapMode.Clamp);
		RectangleF rectangleF = spr\u1AD4.ᜃ(A_1.ᜀ());
		RectangleF rectangleF2 = this.ᜁ().ᜀ(rectangleF);
		spr\u25FD spr_u25FD = spr\u25FD.ᜀ(A_0.ᜀ(), rectangleF2);
		A_0.ᜉ().ᜀ(spr_u25FD, MatrixOrder.Append);
	}

	// Token: 0x04001932 RID: 6450
	private sprᥳ ᜀ;
}
