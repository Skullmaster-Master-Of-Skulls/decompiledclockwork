using System;
using System.IO;

// Token: 0x020007D1 RID: 2001
internal class sprṕ : sprᲾ
{
	// Token: 0x06003D8D RID: 15757 RVA: 0x00323448 File Offset: 0x00322448
	internal bool ᜂ()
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

	// Token: 0x06003D8E RID: 15758 RVA: 0x0032348C File Offset: 0x0032248C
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
		this.ᜀ = A_0;
	}

	// Token: 0x06003D8F RID: 15759 RVA: 0x003234D0 File Offset: 0x003224D0
	internal sprᣈ ᜁ()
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

	// Token: 0x06003D90 RID: 15760 RVA: 0x00323514 File Offset: 0x00322514
	internal void ᜀ(sprᣈ A_0)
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

	// Token: 0x06003D91 RID: 15761 RVA: 0x00323558 File Offset: 0x00322558
	internal sprẤ ᜀ()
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

	// Token: 0x06003D92 RID: 15762 RVA: 0x0032359C File Offset: 0x0032259C
	internal void ᜀ(sprẤ A_0)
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

	// Token: 0x06003D93 RID: 15763 RVA: 0x003235E0 File Offset: 0x003225E0
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			int num = sprῖ.ᜁ(A_0);
			this.ᜀ(new sprᣈ());
			this.ᜁ().ᜉ(A_0);
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005A;
					default:
						if (false)
						{
						}
						if (!((spr\u2557)this.ᜀ()).ᜁ(A_0))
						{
							num2 = 1;
							continue;
						}
						goto IL_00C9;
					}
					break;
				case 1:
					goto IL_005A;
				case 2:
					if ((num & 1) == 1)
					{
						if (true)
						{
						}
						num2 = 4;
						continue;
					}
					this.ᜀ(true);
					this.ᜀ(new spr\u2557());
					num2 = 0;
					continue;
				case 3:
					goto IL_006D;
				case 4:
					return;
				}
				break;
				IL_005A:
				this.ᜀ(new sprẆ());
				num2 = 3;
			}
		}
		return;
		IL_006D:
		IL_00C9:
		this.ᜀ().ᜉ(A_0);
	}

	// Token: 0x06003D94 RID: 15764 RVA: 0x003236CC File Offset: 0x003226CC
	protected override void ᜀ(BinaryWriter A_0)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!this.ᜂ())
					{
						num2 = 5;
						continue;
					}
					goto IL_0078;
				case 1:
					return;
				case 2:
					this.ᜀ().ᜉ(A_0);
					num2 = 1;
					continue;
				case 3:
					if (this.ᜂ())
					{
						num2 = 2;
						continue;
					}
					return;
				case 4:
					goto IL_0078;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num = 1;
						num2 = 4;
						continue;
					}
					break;
				}
				break;
				IL_0078:
				if (true)
				{
				}
				sprῖ.ᜀ(A_0, num);
				this.ᜁ().ᜉ(A_0);
				num2 = 3;
			}
		}
	}

	// Token: 0x06003D95 RID: 15765 RVA: 0x0032379C File Offset: 0x0032279C
	public bool ᜀ(sprṕ A_0)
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
		return this.ᜁ().ᜁ() == A_0.ᜁ().ᜁ();
	}

	// Token: 0x04002C23 RID: 11299
	private new bool ᜀ;

	// Token: 0x04002C24 RID: 11300
	private sprᣈ ᜁ;

	// Token: 0x04002C25 RID: 11301
	private sprẤ ᜂ;
}
