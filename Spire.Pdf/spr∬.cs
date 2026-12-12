using System;
using System.IO;

// Token: 0x02000760 RID: 1888
internal class spr\u222C : sprᲾ
{
	// Token: 0x06003915 RID: 14613 RVA: 0x002E6DB4 File Offset: 0x002E5DB4
	internal short ᜀ()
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

	// Token: 0x06003916 RID: 14614 RVA: 0x002E6DF8 File Offset: 0x002E5DF8
	internal void ᜁ(short A_0)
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

	// Token: 0x06003917 RID: 14615 RVA: 0x002E6E3C File Offset: 0x002E5E3C
	internal short ᜁ()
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

	// Token: 0x06003918 RID: 14616 RVA: 0x002E6E80 File Offset: 0x002E5E80
	internal void ᜀ(short A_0)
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

	// Token: 0x06003919 RID: 14617 RVA: 0x002E6EC4 File Offset: 0x002E5EC4
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			IL_0034:
			this.ᜁ(sprῖ.ᜀ(A_0));
			int num = 3;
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
						goto IL_0058;
					case 1:
						if (true)
						{
						}
						goto IL_0082;
					case 2:
						goto IL_008D;
					case 3:
						if (this.ᜀ() == 0)
						{
							num = 0;
							continue;
						}
						goto IL_0082;
					}
					goto IL_0034;
					IL_0082:
					num = 2;
					continue;
				}
				IL_0058:
				this.ᜀ(sprῖ.ᜀ(A_0));
				num = 1;
			}
		}
		IL_008D:
		this.ᜂ.ᜀ((int)((this.ᜀ() != 0) ? (2 * this.ᜀ() - 1) : (2 * this.ᜁ())));
		this.ᜂ.ᜉ(A_0);
	}

	// Token: 0x0600391A RID: 14618 RVA: 0x002E6F98 File Offset: 0x002E5F98
	protected override void ᜀ(BinaryWriter A_0)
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
		this.ᜁ((short)(this.ᜂ.ᜃ() / 2 + 1));
		sprῖ.ᜀ(A_0, this.ᜀ());
		this.ᜂ.ᜉ(A_0);
	}

	// Token: 0x04002A92 RID: 10898
	private new short ᜀ;

	// Token: 0x04002A93 RID: 10899
	private short ᜁ;

	// Token: 0x04002A94 RID: 10900
	internal spr\u23AE ᜂ = new spr\u23AE();
}
