using System;
using System.Collections;
using System.Drawing;

// Token: 0x02000BB7 RID: 2999
internal class spr\u1FDE : sprẞ
{
	// Token: 0x06005E08 RID: 24072 RVA: 0x004ADDAC File Offset: 0x004ACDAC
	public spr\u1FDE(sprᯘ A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06005E09 RID: 24073 RVA: 0x004ADDD4 File Offset: 0x004ACDD4
	public spr\u1B70 ᜁ()
	{
		if (this.ᜄ != null)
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
				return this.ᜄ;
			}
		}
		if (true)
		{
		}
		return new spr\u1B70();
	}

	// Token: 0x06005E0A RID: 24074 RVA: 0x004ADE28 File Offset: 0x004ACE28
	public override void ᜀ(spr\u235E A_0)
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
		this.ᜄ = new spr\u1B70();
		this.ᜀ(A_0.ᜁ());
	}

	// Token: 0x06005E0B RID: 24075 RVA: 0x004ADE7C File Offset: 0x004ACE7C
	public override void ᜁ(spr\u235E A_0)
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
		this.ᜀ();
	}

	// Token: 0x06005E0C RID: 24076 RVA: 0x004ADEC0 File Offset: 0x004ACEC0
	public override void ᜁ(sprῷ A_0)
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
		this.ᜃ = new ArrayList();
		sprᯘ sprᯘ = (sprᯘ)this.ᜁ.Peek();
		this.ᜂ = ((A_0.ᜁ() != null) ? A_0.ᜁ().ᜂ() : new sprᯘ());
		this.ᜂ.ᜀ(sprᯘ);
		this.ᜂ.ᜀ(this.ᜀ);
	}

	// Token: 0x06005E0D RID: 24077 RVA: 0x004ADF58 File Offset: 0x004ACF58
	public override void ᜀ(sprῷ A_0)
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
		this.ᜄ.ᜁ(spr\u1926.ᜀ((PointF[])this.ᜃ.ToArray(typeof(PointF)), true));
	}

	// Token: 0x06005E0E RID: 24078 RVA: 0x004ADFC0 File Offset: 0x004ACFC0
	public override void ᜀ(spr\u1F8E A_0)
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
		spr\u1F8E spr_u1F8E = this.ᜂ.ᜀ(A_0);
		this.ᜃ.Add(new PointF(spr_u1F8E.ᜁ(), spr_u1F8E.ᜀ()));
	}

	// Token: 0x06005E0F RID: 24079 RVA: 0x004AE02C File Offset: 0x004AD02C
	private void ᜀ(sprᯘ A_0)
	{
		sprᯘ sprᯘ;
		for (;;)
		{
			IL_0044:
			sprᯘ = null;
			for (;;)
			{
				IL_0046:
				int num = 0;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0046;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							if (true)
							{
							}
							if (A_0 != null)
							{
								num = 6;
								continue;
							}
							goto IL_00D4;
						case 1:
						{
							sprᯘ sprᯘ2 = (sprᯘ)this.ᜁ.Peek();
							num = 3;
							continue;
						}
						case 2:
						{
							sprᯘ sprᯘ2;
							sprᯘ = sprᯘ2.ᜂ();
							sprᯘ.ᜀ(A_0);
							num = 4;
							continue;
						}
						case 3:
						{
							sprᯘ sprᯘ2;
							if (sprᯘ2 != null)
							{
								num = 2;
								continue;
							}
							goto IL_00D4;
						}
						case 4:
							goto IL_00D4;
						case 5:
							goto IL_00DF;
						case 6:
							num = 7;
							continue;
						case 7:
							if (this.ᜁ.Count > 0)
							{
								num = 1;
								continue;
							}
							goto IL_00D4;
						}
						goto IL_0044;
						IL_00D4:
						num = 5;
						break;
					}
				}
			}
		}
		IL_00DF:
		this.ᜁ.Push((sprᯘ != null) ? sprᯘ : A_0);
	}

	// Token: 0x06005E10 RID: 24080 RVA: 0x004AE130 File Offset: 0x004AD130
	private void ᜀ()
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
		this.ᜁ.Pop();
	}

	// Token: 0x04004062 RID: 16482
	private new readonly sprᯘ ᜀ;

	// Token: 0x04004063 RID: 16483
	private new readonly Stack ᜁ = new Stack();

	// Token: 0x04004064 RID: 16484
	private sprᯘ ᜂ;

	// Token: 0x04004065 RID: 16485
	private ArrayList ᜃ;

	// Token: 0x04004066 RID: 16486
	private spr\u1B70 ᜄ;
}
