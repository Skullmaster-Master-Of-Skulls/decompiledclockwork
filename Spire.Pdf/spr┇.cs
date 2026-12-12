using System;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x0200096E RID: 2414
internal class spr\u2507 : spr\u2548
{
	// Token: 0x06004A17 RID: 18967 RVA: 0x003B73FC File Offset: 0x003B63FC
	public spr\u2507(spr\u2002 A_0, sprᤔ A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06004A18 RID: 18968 RVA: 0x003B7414 File Offset: 0x003B6414
	protected override void ᜀ()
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
		this.ᜁ = new sprᰅ(base.ᜨ(), base.ᜥ(), base.ᜤ());
		this.ᜀ = new spr\u1D50(base.ᜨ(), base.ᜥ(), this.ᜁ.ᜄ(), base.ᜧ());
	}

	// Token: 0x06004A19 RID: 18969 RVA: 0x003B7494 File Offset: 0x003B6494
	protected override spr\u24A6 ᜂ()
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
		return this.ᜁ.ᜈ().ᜀ();
	}

	// Token: 0x06004A1A RID: 18970 RVA: 0x003B74E0 File Offset: 0x003B64E0
	protected override void ᜁ()
	{
		for (;;)
		{
			GdiEmfRecordType gdiEmfRecordType = this.ᜁ.ᜃ();
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					this.ᜀ.ᜂ(this.ᜁ.ᜃ());
					sprᤔ sprᤔ = base.ᜤ();
					sprᤔ.ᜀ(sprᤔ.ᜃ() | this.ᜀ.ᜬ());
					num = 2;
					continue;
				}
				case 1:
					goto IL_013B;
				case 2:
					goto IL_0120;
				case 3:
					if (this.ᜁ.ᜅ().ᜯ())
					{
						num = 7;
						continue;
					}
					goto IL_009B;
				case 4:
					num = 3;
					continue;
				case 5:
					if (gdiEmfRecordType == GdiEmfRecordType.EmfGdiComment)
					{
						num = 4;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009B;
					default:
						if (false)
						{
						}
						num = 6;
						continue;
					}
					break;
				case 6:
					if (this.ᜁ.ᜅ().ᜯ())
					{
						num = 0;
						continue;
					}
					return;
				case 7:
					this.ᜄ();
					num = 1;
					continue;
				}
				break;
			}
		}
		IL_009B:
		this.ᜁ.ᜅ().ᜀ(this.ᜀ, base.ᜦ());
		return;
		IL_0120:
		if (true)
		{
		}
		return;
		IL_013B:
		goto IL_009B;
	}

	// Token: 0x06004A1B RID: 18971 RVA: 0x003B7630 File Offset: 0x003B6630
	private void ᜄ()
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
		this.ᜁ.ᜈ().ᜀ(this.ᜀ.ᜪ());
		this.ᜀ.ᜭ();
	}

	// Token: 0x0400355F RID: 13663
	private new spr\u1D50 ᜀ;

	// Token: 0x04003560 RID: 13664
	private new sprᰅ ᜁ;
}
