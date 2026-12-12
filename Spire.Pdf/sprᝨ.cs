using System;
using System.Collections;
using System.Drawing;

// Token: 0x02000982 RID: 2434
internal class sprᝨ
{
	// Token: 0x06004AD9 RID: 19161 RVA: 0x003BB37C File Offset: 0x003BA37C
	internal sprᝨ(sprᶐ A_0, spr\u20FE A_1)
	{
		this.ᜀ = A_0;
		this.ᜂ = new sprả(this);
		this.ᜃ = A_1.ᜃ();
		this.ᜄ = new SizeF((float)spr\u1AD4.ᜈ((double)A_1.ᜂ().Width), (float)spr\u1AD4.ᜈ((double)A_1.ᜂ().Height));
		this.ᜁ.Push(new spr\u24A6());
	}

	// Token: 0x06004ADA RID: 19162 RVA: 0x003BB400 File Offset: 0x003BA400
	internal spr\u24A6 ᜄ()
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
		return (spr\u24A6)this.ᜁ.Peek();
	}

	// Token: 0x06004ADB RID: 19163 RVA: 0x003BB44C File Offset: 0x003BA44C
	internal sprả ᜃ()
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

	// Token: 0x06004ADC RID: 19164 RVA: 0x003BB490 File Offset: 0x003BA490
	internal sprᯂ ᜅ()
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
		return this.ᜃ;
	}

	// Token: 0x06004ADD RID: 19165 RVA: 0x003BB4D4 File Offset: 0x003BA4D4
	internal spr\u247A ᜀ()
	{
		int num = 1;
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
					goto IL_007A;
				case 2:
					goto IL_0048;
				}
				if (this.ᜅ == null)
				{
					num = 2;
					continue;
				}
				goto IL_007C;
			}
			IL_0048:
			this.ᜅ = new spr\u247A(this.ᜃ.ᜁ());
			if (true)
			{
			}
			num = 0;
		}
		IL_007A:
		IL_007C:
		return this.ᜅ;
	}

	// Token: 0x06004ADE RID: 19166 RVA: 0x003BB564 File Offset: 0x003BA564
	internal SizeF ᜂ()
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
		return this.ᜄ;
	}

	// Token: 0x06004ADF RID: 19167 RVA: 0x003BB5A8 File Offset: 0x003BA5A8
	internal sprᶐ ᜈ()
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

	// Token: 0x06004AE0 RID: 19168 RVA: 0x003BB5EC File Offset: 0x003BA5EC
	internal int ᜇ()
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
		return this.ᜀ.ᜅ();
	}

	// Token: 0x06004AE1 RID: 19169 RVA: 0x003BB634 File Offset: 0x003BA634
	internal float ᜆ()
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
		return this.ᜂ().Width / 5f + 2f * this.ᜃ().ᜀ;
	}

	// Token: 0x06004AE2 RID: 19170 RVA: 0x003BB698 File Offset: 0x003BA698
	internal void ᜀ(spr\u24A6 A_0)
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
		this.ᜄ().ᜁ(A_0);
		this.ᜁ.Push(A_0);
	}

	// Token: 0x06004AE3 RID: 19171 RVA: 0x003BB6EC File Offset: 0x003BA6EC
	internal void ᜁ()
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
		this.ᜁ.Pop();
	}

	// Token: 0x0400358F RID: 13711
	private readonly sprᶐ ᜀ;

	// Token: 0x04003590 RID: 13712
	private readonly Stack ᜁ = new Stack();

	// Token: 0x04003591 RID: 13713
	private readonly sprả ᜂ;

	// Token: 0x04003592 RID: 13714
	private readonly sprᯂ ᜃ;

	// Token: 0x04003593 RID: 13715
	private readonly SizeF ᜄ;

	// Token: 0x04003594 RID: 13716
	private spr\u247A ᜅ;
}
