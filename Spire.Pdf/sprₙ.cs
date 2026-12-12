using System;
using System.Drawing.Drawing2D;
using Spire.Pdf.General.Paper.Drawing;

// Token: 0x02000606 RID: 1542
internal abstract class spr\u2099 : sprᤕ
{
	// Token: 0x06002C43 RID: 11331 RVA: 0x002216C8 File Offset: 0x002206C8
	protected spr\u2099(PsBrushType A_0)
		: base(A_0)
	{
	}

	// Token: 0x06002C44 RID: 11332 RVA: 0x002216DC File Offset: 0x002206DC
	protected spr\u2099(WrapMode A_0, PsBrushType A_1)
		: this(A_1)
	{
		this.ᜀ(A_0);
	}

	// Token: 0x06002C45 RID: 11333 RVA: 0x002216F8 File Offset: 0x002206F8
	public spr\u25FD ᜉ()
	{
		for (;;)
		{
			IL_0000:
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜀ = new spr\u25FD();
					num = 2;
					continue;
				case 2:
					goto IL_0075;
				}
				if (true)
				{
				}
				if (!spr\u25FD.ᜁ(this.ᜀ, null))
				{
					goto IL_0077;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0000;
				default:
					if (false)
					{
					}
					num = 0;
					break;
				}
			}
		}
		IL_0075:
		IL_0077:
		return this.ᜀ;
	}

	// Token: 0x06002C46 RID: 11334 RVA: 0x00221784 File Offset: 0x00220784
	public void ᜀ(spr\u25FD A_0)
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

	// Token: 0x06002C47 RID: 11335 RVA: 0x002217C8 File Offset: 0x002207C8
	public WrapMode ᜊ()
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
		return this.ᜁ;
	}

	// Token: 0x06002C48 RID: 11336 RVA: 0x0022180C File Offset: 0x0022080C
	public void ᜀ(WrapMode A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x040022FC RID: 8956
	private new spr\u25FD ᜀ;

	// Token: 0x040022FD RID: 8957
	private WrapMode ᜁ;
}
