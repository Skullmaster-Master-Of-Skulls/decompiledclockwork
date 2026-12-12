using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Token: 0x02000C6D RID: 3181
internal class spr\u22F8 : sprᢿ
{
	// Token: 0x0600627C RID: 25212 RVA: 0x004E3EFC File Offset: 0x004E2EFC
	public GraphicsPath ᜀ()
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

	// Token: 0x0600627D RID: 25213 RVA: 0x004E3F40 File Offset: 0x004E2F40
	public override void ᜀ(spr\u1B70 A_0)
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
		this.ᜀ = new GraphicsPath(A_0.ᜃ());
	}

	// Token: 0x0600627E RID: 25214 RVA: 0x004E3F8C File Offset: 0x004E2F8C
	public override void ᜀ(spr\u1926 A_0)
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
		this.ᜀ.StartFigure();
	}

	// Token: 0x0600627F RID: 25215 RVA: 0x004E3FD4 File Offset: 0x004E2FD4
	public override void ᜁ(spr\u1926 A_0)
	{
		int num = 2;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					return;
				case 1:
					this.ᜀ.CloseFigure();
					if (true)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
			if (!A_0.ᜁ())
			{
				break;
			}
			num = 1;
		}
	}

	// Token: 0x06006280 RID: 25216 RVA: 0x004E4054 File Offset: 0x004E3054
	public override void ᜀ(sprᴎ A_0)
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
		PointF[] array = A_0.ᜀ().ToArray(typeof(PointF)) as PointF[];
		this.ᜀ.AddLines(array);
	}

	// Token: 0x06006281 RID: 25217 RVA: 0x004E40B8 File Offset: 0x004E30B8
	public override void ᜀ(spr\u17F0 A_0)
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
		this.ᜀ.AddBezier(A_0.ᜀ().ᜂ(), A_0.ᜀ().ᜄ(), A_0.ᜀ().ᜃ(), A_0.ᜀ().ᜀ());
	}

	// Token: 0x04004443 RID: 17475
	private new GraphicsPath ᜀ;
}
