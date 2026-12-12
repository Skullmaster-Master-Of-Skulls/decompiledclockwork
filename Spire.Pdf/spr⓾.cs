using System;
using System.Collections;
using System.Runtime.CompilerServices;

// Token: 0x02000712 RID: 1810
internal class spr\u24FE : sprẳ
{
	// Token: 0x06003514 RID: 13588 RVA: 0x002B426C File Offset: 0x002B326C
	public object ᜀ(object A_0)
	{
		int num = 6;
		sprẳ sprẳ;
		for (;;)
		{
			object obj;
			switch (num)
			{
			case 0:
				goto IL_0063;
			case 1:
				num = 7;
				continue;
			case 2:
				goto IL_0045;
			case 3:
				if (true)
				{
				}
				sprẳ = this.ᜁ().ᜀ();
				num = 0;
				continue;
			case 4:
				if (obj == null)
				{
					num = 1;
					continue;
				}
				return obj;
			case 5:
				goto IL_006E;
			case 7:
				if (this.ᜁ() == null)
				{
					return obj;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0063;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			}
			if (A_0 == null)
			{
				num = 2;
				continue;
			}
			obj = this.ᜀ[A_0];
			num = 4;
			continue;
			IL_0063:
			if (sprẳ == null)
			{
				return obj;
			}
			num = 5;
		}
		IL_0045:
		return null;
		IL_006E:
		return sprẳ.ᜀ(A_0);
	}

	// Token: 0x06003515 RID: 13589 RVA: 0x002B4358 File Offset: 0x002B3358
	public void ᜀ(object A_0, object A_1)
	{
		if (A_0 == null)
		{
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			if (false)
			{
			}
			return;
		}
		this.ᜀ[A_0] = A_1;
	}

	// Token: 0x06003516 RID: 13590 RVA: 0x002B43A8 File Offset: 0x002B33A8
	[CompilerGenerated]
	public spr\u206C ᜁ()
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

	// Token: 0x06003517 RID: 13591 RVA: 0x002B43EC File Offset: 0x002B33EC
	[CompilerGenerated]
	public void ᜀ(spr\u206C A_0)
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

	// Token: 0x040028DC RID: 10460
	private readonly Hashtable ᜀ = new Hashtable();

	// Token: 0x040028DD RID: 10461
	[CompilerGenerated]
	private spr\u206C ᜁ;
}
