using System;
using System.Collections;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Font.Type1.Internals.Parsing.Objects;

// Token: 0x020008D2 RID: 2258
internal class spr᱔ : spr\u192B, spr\u2108
{
	// Token: 0x060045C6 RID: 17862 RVA: 0x0037CE94 File Offset: 0x0037BE94
	public spr᱔(spr\u1DAA A_0, spr\u192B A_1)
	{
		int num = 3;
		base..ctor(A_0, A_1);
		this.ᜂ = new byte[0][];
		this.ᜁ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("貀覂", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("貀", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("讀", num))
		};
		base.ᜀ((sprᲚ[])new ArrayList(new sprᲚ[]
		{
			new sprᬋ(this, A_0.ᜀ()),
			new sprᝬ(A_0, this)
		})
		{
			new sprᝬ(A_0, this)
		}.ToArray(typeof(sprᲚ)));
	}

	// Token: 0x060045C7 RID: 17863 RVA: 0x0037CF70 File Offset: 0x0037BF70
	public sprṎ ᜀ()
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

	// Token: 0x060045C8 RID: 17864 RVA: 0x0037CFB4 File Offset: 0x0037BFB4
	public void ᜀ(sprṎ A_0)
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

	// Token: 0x060045C9 RID: 17865 RVA: 0x0037CFF8 File Offset: 0x0037BFF8
	public new Stack ᜃ()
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

	// Token: 0x060045CA RID: 17866 RVA: 0x0037D03C File Offset: 0x0037C03C
	public void ᜀ(Stack A_0)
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

	// Token: 0x060045CB RID: 17867 RVA: 0x0037D080 File Offset: 0x0037C080
	public override void ᜁ()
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
		this.ᜀ = new sprṎ();
		this.ᜁ = new Stack();
		((sprᬋ)base.ᜈ()[0]).ᜀ(true);
		base.ᜁ();
	}

	// Token: 0x060045CC RID: 17868 RVA: 0x0037D0EC File Offset: 0x0037C0EC
	protected override bool ᜀ(int A_0, out byte[] A_1, out int A_2)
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
		A_2 = A_0;
		A_1 = new byte[0];
		return true;
	}

	// Token: 0x060045CD RID: 17869 RVA: 0x0037D134 File Offset: 0x0037C134
	protected override void ᜀ(int A_0)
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
		base.ᜀ(A_0);
	}

	// Token: 0x060045CE RID: 17870 RVA: 0x0037D178 File Offset: 0x0037C178
	public override void ᜀ(object A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00CF;
			case 2:
			{
				sprᝬ sprᝬ;
				if ((sprᝬ = A_0 as sprᝬ) != null)
				{
					num = 5;
					continue;
				}
				goto IL_00D1;
			}
			case 3:
			{
				sprᬋ sprᬋ;
				this.ᜀ.ᜀ(sprᬋ.ᜀ());
				num = 0;
				continue;
			}
			case 4:
				goto IL_0087;
			case 5:
			{
				sprᝬ sprᝬ;
				this.ᜀ.ᜀ(sprᝬ.ᜀ());
				this.ᜀ.ᜀ(ObjectTypeEnum.String);
				num = 4;
				continue;
			}
			}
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
				sprᬋ sprᬋ;
				if ((sprᬋ = A_0 as sprᬋ) != null)
				{
					num = 3;
					continue;
				}
				break;
			}
			}
			if (true)
			{
			}
			num = 2;
		}
		IL_0087:
		IL_00CF:
		IL_00D1:
		base.ᜀ(A_0);
	}

	// Token: 0x04003271 RID: 12913
	private new sprṎ ᜀ;

	// Token: 0x04003272 RID: 12914
	private new Stack ᜁ;
}
