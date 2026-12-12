using System;
using System.Collections;
using System.Drawing;
using System.Runtime.CompilerServices;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x020006F7 RID: 1783
internal class spr\u1DE4
{
	// Token: 0x06003472 RID: 13426 RVA: 0x002AF568 File Offset: 0x002AE568
	internal spr\u1DE4()
	{
		this.ᜁ = new ArrayList();
		this.ᜀ = new ArrayList();
	}

	// Token: 0x06003473 RID: 13427 RVA: 0x002AF594 File Offset: 0x002AE594
	[CompilerGenerated]
	internal bool ᜀ()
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
		return this.ᜂ;
	}

	// Token: 0x06003474 RID: 13428 RVA: 0x002AF5D8 File Offset: 0x002AE5D8
	[CompilerGenerated]
	internal void ᜀ(bool A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x06003475 RID: 13429 RVA: 0x002AF61C File Offset: 0x002AE61C
	internal GdiPathPointType[] ᜁ()
	{
		GdiPathPointType[] array;
		for (;;)
		{
			IL_0018:
			array = new GdiPathPointType[this.ᜀ.Count];
			int num = 0;
			for (;;)
			{
				IL_002B:
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num >= this.ᜀ.Count)
						{
							num2 = 2;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002B;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							array[num] = (GdiPathPointType)this.ᜀ[num];
							num++;
							num2 = 1;
							continue;
						}
						break;
					case 1:
						goto IL_0035;
					case 2:
						return array;
					case 3:
						goto IL_0035;
					}
					goto IL_0018;
					IL_0035:
					num2 = 0;
				}
			}
		}
		return array;
	}

	// Token: 0x06003476 RID: 13430 RVA: 0x002AF6D4 File Offset: 0x002AE6D4
	internal PointF[] ᜂ()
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
		return (PointF[])this.ᜁ.ToArray(typeof(PointF));
	}

	// Token: 0x06003477 RID: 13431 RVA: 0x002AF72C File Offset: 0x002AE72C
	internal void ᜀ(PointF A_0, GdiPathPointType A_1)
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
		this.ᜁ.Add(A_0);
		this.ᜀ.Add(A_1);
	}

	// Token: 0x040028AD RID: 10413
	private readonly ArrayList ᜀ;

	// Token: 0x040028AE RID: 10414
	private readonly ArrayList ᜁ;

	// Token: 0x040028AF RID: 10415
	[CompilerGenerated]
	private bool ᜂ;
}
