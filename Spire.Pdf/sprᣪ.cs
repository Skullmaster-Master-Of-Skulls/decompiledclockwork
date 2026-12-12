using System;
using System.Drawing;

// Token: 0x02000BD4 RID: 3028
internal struct sprᣪ
{
	// Token: 0x06005F30 RID: 24368 RVA: 0x004BC228 File Offset: 0x004BB228
	public sprᣪ(int A_0, int A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x06005F31 RID: 24369 RVA: 0x004BC244 File Offset: 0x004BB244
	public sprᣪ(int A_0)
	{
		this.ᜀ = A_0 & 65535;
		this.ᜁ = A_0 >> 16;
	}

	// Token: 0x06005F32 RID: 24370 RVA: 0x004BC268 File Offset: 0x004BB268
	public static Point ᜁ(sprᣪ A_0)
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
		return new Point(A_0.ᜀ, A_0.ᜁ);
	}

	// Token: 0x06005F33 RID: 24371 RVA: 0x004BC2B8 File Offset: 0x004BB2B8
	public static PointF ᜀ(sprᣪ A_0)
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
		return new PointF((float)A_0.ᜀ, (float)A_0.ᜁ);
	}

	// Token: 0x06005F34 RID: 24372 RVA: 0x004BC308 File Offset: 0x004BB308
	public static sprᣪ ᜀ(Point A_0)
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
		return new sprᣪ(A_0.X, A_0.Y);
	}

	// Token: 0x0400413D RID: 16701
	public int ᜀ;

	// Token: 0x0400413E RID: 16702
	public int ᜁ;
}
