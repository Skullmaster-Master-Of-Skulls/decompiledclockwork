using System;
using System.IO;

// Token: 0x020006CA RID: 1738
internal abstract class spr\u21DD : sprᲾ
{
	// Token: 0x06003357 RID: 13143 RVA: 0x002A5830 File Offset: 0x002A4830
	internal sprᲾ ᜀ()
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

	// Token: 0x06003358 RID: 13144 RVA: 0x002A5874 File Offset: 0x002A4874
	internal void ᜀ(sprᲾ A_0)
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

	// Token: 0x06003359 RID: 13145 RVA: 0x002A58B8 File Offset: 0x002A48B8
	protected override void ᜀ(BinaryReader A_0)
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
		this.ᜀ(spr\u21DD.ᜁ(A_0));
		this.ᜀ().ᜉ(A_0);
	}

	// Token: 0x0600335A RID: 13146 RVA: 0x002A590C File Offset: 0x002A490C
	protected override void ᜀ(BinaryWriter A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				this.ᜀ().ᜉ(A_0);
				num = 2;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0062;
				}
				break;
			}
			IL_0026:
			if (this.ᜀ() != null)
			{
				num = 1;
				continue;
			}
			return;
			goto IL_0026;
		}
		IL_0062:
		if (true)
		{
		}
		if (false)
		{
		}
	}

	// Token: 0x0600335B RID: 13147 RVA: 0x002A598C File Offset: 0x002A498C
	private static int ᜁ(BinaryReader A_0)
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
		spr\u221C spr_u221C = new spr\u221C();
		spr_u221C.ᜉ(A_0);
		A_0.BaseStream.Position -= 8L;
		return spr_u221C.ᜀ();
	}

	// Token: 0x0600335C RID: 13148
	protected abstract void ᜀ(int A_0);

	// Token: 0x04002845 RID: 10309
	private new sprᲾ ᜀ;
}
