using System;
using System.Drawing;
using Spire.Pdf.Actions;

// Token: 0x020008AA RID: 2218
internal class spr\u2298 : IDisposable
{
	// Token: 0x060044D7 RID: 17623 RVA: 0x00371BA0 File Offset: 0x00370BA0
	public spr\u2298(Font A_0, sprᢱ A_1)
	{
		int num = 7;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\ue384\ue886\ue788ﾊ", num));
		}
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x060044D8 RID: 17624 RVA: 0x00371BE4 File Offset: 0x00370BE4
	public Font ᜁ()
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

	// Token: 0x060044D9 RID: 17625 RVA: 0x00371C28 File Offset: 0x00370C28
	public float ᜀ()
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
		return -((float)this.ᜁ.ᜂ / 10f);
	}

	// Token: 0x060044DA RID: 17626 RVA: 0x00371C7C File Offset: 0x00370C7C
	public sprᢱ ᜂ()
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

	// Token: 0x060044DB RID: 17627 RVA: 0x00371CC0 File Offset: 0x00370CC0
	public void ᜃ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return;
			case 2:
				goto IL_0052;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0052:
				this.ᜀ.Dispose();
				this.ᜀ = null;
				if (true)
				{
				}
				num = 1;
				break;
			default:
				if (false)
				{
				}
				if (this.ᜀ == null)
				{
					return;
				}
				num = 2;
				break;
			}
		}
	}

	// Token: 0x04003184 RID: 12676
	private Font ᜀ;

	// Token: 0x04003185 RID: 12677
	private sprᢱ ᜁ;
}
