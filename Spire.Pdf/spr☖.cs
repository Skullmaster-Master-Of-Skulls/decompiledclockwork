using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

// Token: 0x0200088F RID: 2191
internal class spr\u2616 : IDisposable
{
	// Token: 0x06004387 RID: 17287 RVA: 0x00362DF4 File Offset: 0x00361DF4
	public spr\u2616(spr\u2091 A_0)
		: this(A_0.ᜊ())
	{
	}

	// Token: 0x06004388 RID: 17288 RVA: 0x00362E10 File Offset: 0x00361E10
	public spr\u2616(Image A_0)
	{
		this.ᜅ = Graphics.FromImage(A_0);
		this.ᜂ = this.ᜅ.TextRenderingHint;
		this.ᜃ = this.ᜅ.InterpolationMode;
		this.ᜄ = this.ᜅ.Transform;
		this.ᜁ = this.ᜅ.Clip;
	}

	// Token: 0x06004389 RID: 17289 RVA: 0x00362E74 File Offset: 0x00361E74
	public void ᜄ()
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
		this.ᜁ();
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600438A RID: 17290 RVA: 0x00362EBC File Offset: 0x00361EBC
	public void ᜁ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				this.ᜅ.Clip = this.ᜁ;
				this.ᜅ.Transform = this.ᜄ;
				this.ᜅ.InterpolationMode = this.ᜃ;
				this.ᜅ.TextRenderingHint = this.ᜂ;
				this.ᜅ.Dispose();
				this.ᜅ = null;
				num = 2;
				continue;
			case 2:
				goto IL_0099;
			}
			if (true)
			{
			}
			if (this.ᜅ != null)
			{
				num = 1;
				continue;
			}
			IL_0099:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_00B9;
			}
		}
		IL_00B9:
		if (false)
		{
		}
	}

	// Token: 0x0600438B RID: 17291 RVA: 0x00362F88 File Offset: 0x00361F88
	public void ᜂ()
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
		this.ᜅ();
	}

	// Token: 0x0600438C RID: 17292 RVA: 0x00362FCC File Offset: 0x00361FCC
	public void ᜀ()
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
		this.ᜅ.SmoothingMode = SmoothingMode.HighQuality;
	}

	// Token: 0x0600438D RID: 17293 RVA: 0x00363014 File Offset: 0x00362014
	public void ᜅ()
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
		this.ᜅ.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
	}

	// Token: 0x0600438E RID: 17294 RVA: 0x0036305C File Offset: 0x0036205C
	public void ᜃ()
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
		this.ᜅ.InterpolationMode = InterpolationMode.HighQualityBicubic;
	}

	// Token: 0x0600438F RID: 17295 RVA: 0x003630A4 File Offset: 0x003620A4
	public void ᜀ(float A_0)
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
		this.ᜅ.ScaleTransform(A_0, A_0);
	}

	// Token: 0x06004390 RID: 17296 RVA: 0x003630EC File Offset: 0x003620EC
	public void ᜀ(spr\u2262 A_0, float A_1, float A_2, float A_3, float A_4)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (false)
			{
			}
			Brush brush = new SolidBrush(A_0.ᜈ());
			try
			{
				if (true)
				{
				}
				this.ᜅ.FillRectangle(brush, 0f, 0f, A_3, A_4);
			}
			finally
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0085;
					case 2:
						((IDisposable)brush).Dispose();
						num = 0;
						continue;
					}
					if (brush == null)
					{
						break;
					}
					num = 2;
				}
				IL_0085:;
			}
			break;
		}
		}
	}

	// Token: 0x06004391 RID: 17297 RVA: 0x0036319C File Offset: 0x0036219C
	public Graphics ᜆ()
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
		return this.ᜅ;
	}

	// Token: 0x040030C0 RID: 12480
	public static sprᝊ ᜀ;

	// Token: 0x040030C1 RID: 12481
	private readonly Region ᜁ;

	// Token: 0x040030C2 RID: 12482
	private readonly TextRenderingHint ᜂ;

	// Token: 0x040030C3 RID: 12483
	private readonly InterpolationMode ᜃ;

	// Token: 0x040030C4 RID: 12484
	private readonly Matrix ᜄ;

	// Token: 0x040030C5 RID: 12485
	private Graphics ᜅ;
}
