using System;
using System.Drawing;
using System.Windows.Forms;
using Spire.Pdf.General.Paper.Base;

// Token: 0x020008D0 RID: 2256
internal class sprᠽ : IDisposable
{
	// Token: 0x060045B8 RID: 17848 RVA: 0x0037C860 File Offset: 0x0037B860
	public sprᠽ()
	{
		this.ᜁ = new spr\u2091(1, 1);
		this.ᜀ = ((spr\u1DA1.ᜊ() == Platform.Unix) ? sprᠽ.ᜃ.CreateGraphics() : spr\u2075.ᜀ(this.ᜁ.ᜊ()));
		this.ᜀ.PageUnit = GraphicsUnit.Point;
	}

	// Token: 0x060045B9 RID: 17849 RVA: 0x0037C8BC File Offset: 0x0037B8BC
	public void ᜁ()
	{
		for (;;)
		{
			IL_0000:
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						this.ᜀ.Dispose();
						this.ᜀ = null;
						num = 3;
						continue;
					}
					break;
				case 1:
					if (this.ᜀ != null)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					return;
				case 4:
					goto IL_005E;
				case 5:
					if (true)
					{
					}
					this.ᜁ.ᜇ();
					this.ᜁ = null;
					num = 4;
					continue;
				}
				if (this.ᜁ != null)
				{
					num = 5;
					continue;
				}
				IL_005E:
				num = 1;
			}
		}
	}

	// Token: 0x060045BA RID: 17850 RVA: 0x0037C988 File Offset: 0x0037B988
	public SizeF ᜀ(string A_0, Font A_1)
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
		return this.ᜀ.MeasureString(A_0, A_1, PointF.Empty, sprᠽ.ᜂ);
	}

	// Token: 0x060045BB RID: 17851 RVA: 0x0037C9DC File Offset: 0x0037B9DC
	internal SizeF ᜀ(string A_0, sprᝊ A_1)
	{
		SizeF sizeF;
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
			spr\u2058 spr_u = new spr\u2058();
			try
			{
				sizeF = this.ᜀ(A_0, spr\u1CC9.ᜀ(A_1, spr_u));
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						((IDisposable)spr_u).Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_0076;
					}
					if (spr_u == null)
					{
						goto IL_0080;
					}
					num = 1;
				}
				IL_0076:
				if (true)
				{
				}
				IL_0080:;
			}
			break;
		}
		}
		return sizeF;
	}

	// Token: 0x060045BC RID: 17852 RVA: 0x0037CA7C File Offset: 0x0037BA7C
	public SizeF ᜀ(string A_0, Font A_1, SizeF A_2, StringFormat A_3, out int A_4, out int A_5)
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
		return this.ᜀ.MeasureString(A_0, A_1, A_2, A_3, out A_4, out A_5);
	}

	// Token: 0x060045BD RID: 17853 RVA: 0x0037CACC File Offset: 0x0037BACC
	public float ᜀ(char A_0, Font A_1)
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
		return this.ᜀ(A_0.ToString(), A_1).Width;
	}

	// Token: 0x060045BE RID: 17854 RVA: 0x0037CB20 File Offset: 0x0037BB20
	public static StringFormat ᜀ()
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
		return sprᠽ.ᜂ;
	}

	// Token: 0x060045BF RID: 17855 RVA: 0x0037CB60 File Offset: 0x0037BB60
	static sprᠽ()
	{
		for (;;)
		{
			IL_0000:
			int num = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0000;
				default:
					if (false)
					{
					}
					switch (num)
					{
					case 1:
						goto IL_0068;
					case 2:
						goto IL_0077;
					case 3:
						if (true)
						{
						}
						num = 2;
						continue;
					}
					if (spr\u1DA1.ᜊ() != Platform.Unix)
					{
						num = 3;
					}
					else
					{
						num = 1;
					}
					break;
				}
			}
		}
		IL_0068:
		Form form = new Form();
		goto IL_007A;
		IL_0077:
		form = null;
		IL_007A:
		sprᠽ.ᜃ = form;
		sprᠽ.ᜂ = new StringFormat(StringFormat.GenericTypographic);
		sprᠽ.ᜂ.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
	}

	// Token: 0x0400326C RID: 12908
	protected Graphics ᜀ;

	// Token: 0x0400326D RID: 12909
	internal spr\u2091 ᜁ;

	// Token: 0x0400326E RID: 12910
	protected static readonly StringFormat ᜂ;

	// Token: 0x0400326F RID: 12911
	protected static readonly Form ᜃ;
}
