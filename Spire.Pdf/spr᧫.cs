using System;
using System.Collections;
using Spire.Pdf.Actions;

// Token: 0x020009A2 RID: 2466
internal class spr\u19EB
{
	// Token: 0x06004BD6 RID: 19414 RVA: 0x003C6154 File Offset: 0x003C5154
	public spr\u19EB(ArrayList A_0)
	{
		int num = 19;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uf090\ue192\ue794\uf696\ue098", num));
		}
		this.ᜀ = A_0;
		this.ᜀ(0);
		this.ᜂ(A_0.Count);
	}

	// Token: 0x06004BD7 RID: 19415 RVA: 0x003C61A4 File Offset: 0x003C51A4
	public object ᜀ()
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
		return this.ᜄ(0);
	}

	// Token: 0x06004BD8 RID: 19416 RVA: 0x003C61E8 File Offset: 0x003C51E8
	public bool ᜂ()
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
		return this.ᜇ() > 0;
	}

	// Token: 0x06004BD9 RID: 19417 RVA: 0x003C622C File Offset: 0x003C522C
	public object ᜅ()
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
		return this.ᜄ(this.ᜇ() - 1);
	}

	// Token: 0x06004BDA RID: 19418 RVA: 0x003C6278 File Offset: 0x003C5278
	public int ᜄ()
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
		return this.ᜂ;
	}

	// Token: 0x06004BDB RID: 19419 RVA: 0x003C62BC File Offset: 0x003C52BC
	public void ᜀ(int A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		int num = this.ᜃ();
		this.ᜂ = ((A_0 <= this.ᜃ()) ? A_0 : this.ᜃ());
		this.ᜂ(num - this.ᜂ);
	}

	// Token: 0x06004BDC RID: 19420 RVA: 0x003C6328 File Offset: 0x003C5328
	public int ᜃ()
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
		return this.ᜂ + this.ᜇ();
	}

	// Token: 0x06004BDD RID: 19421 RVA: 0x003C6370 File Offset: 0x003C5370
	public void ᜃ(int A_0)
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
		this.ᜂ((A_0 < this.ᜄ()) ? 0 : (A_0 - this.ᜂ));
	}

	// Token: 0x06004BDE RID: 19422 RVA: 0x003C63CC File Offset: 0x003C53CC
	public int ᜇ()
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
		return this.ᜁ;
	}

	// Token: 0x06004BDF RID: 19423 RVA: 0x003C6410 File Offset: 0x003C5410
	public void ᜂ(int A_0)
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
		this.ᜁ = ((this.ᜄ() + A_0 > this.ᜁ().Count) ? (this.ᜁ().Count - this.ᜄ()) : A_0);
	}

	// Token: 0x06004BE0 RID: 19424 RVA: 0x003C6480 File Offset: 0x003C5480
	public ArrayList ᜁ()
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
		return this.ᜀ;
	}

	// Token: 0x06004BE1 RID: 19425 RVA: 0x003C64C4 File Offset: 0x003C54C4
	public void ᜀ(ArrayList A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜀ = A_0;
	}

	// Token: 0x06004BE2 RID: 19426 RVA: 0x003C6508 File Offset: 0x003C5508
	public object ᜄ(int A_0)
	{
		int num = 11;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0092;
			case 2:
				if (A_0 < this.ᜇ())
				{
					goto IL_0094;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 3:
				num2 = 2;
				continue;
			}
			IL_0029:
			if (A_0 >= 0)
			{
				if (true)
				{
				}
				num2 = 3;
				continue;
			}
			break;
			goto IL_0029;
		}
		IL_0049:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue088\ue58a\ue98c\uea8e\ue990", num));
		IL_0092:
		goto IL_0049;
		IL_0094:
		return this.ᜀ[this.ᜄ() + A_0];
	}

	// Token: 0x06004BE3 RID: 19427 RVA: 0x003C65BC File Offset: 0x003C55BC
	public void ᜁ(int A_0)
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
		this.ᜀ(this.ᜄ() + A_0);
	}

	// Token: 0x06004BE4 RID: 19428 RVA: 0x003C6608 File Offset: 0x003C5608
	public void ᜅ(int A_0)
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
		this.ᜃ(this.ᜃ() - A_0);
	}

	// Token: 0x06004BE5 RID: 19429 RVA: 0x003C6654 File Offset: 0x003C5654
	public spr\u19EB ᜆ()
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
		return (spr\u19EB)base.MemberwiseClone();
	}

	// Token: 0x0400361B RID: 13851
	private ArrayList ᜀ;

	// Token: 0x0400361C RID: 13852
	private int ᜁ;

	// Token: 0x0400361D RID: 13853
	private int ᜂ;
}
