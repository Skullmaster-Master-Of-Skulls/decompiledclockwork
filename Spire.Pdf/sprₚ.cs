using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;

// Token: 0x0200069D RID: 1693
[DefaultMember("Item")]
internal abstract class spr\u209A : sprᬉ
{
	// Token: 0x0600317C RID: 12668 RVA: 0x0028D130 File Offset: 0x0028C130
	public sprᬉ ᜀ(int A_0)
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
		return (sprᬉ)this.ᜀ[A_0];
	}

	// Token: 0x0600317D RID: 12669 RVA: 0x0028D17C File Offset: 0x0028C17C
	public int ᜀ()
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
		return this.ᜀ.Count;
	}

	// Token: 0x0600317E RID: 12670 RVA: 0x0028D1C4 File Offset: 0x0028C1C4
	[CompilerGenerated]
	public sprᯘ ᜁ()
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

	// Token: 0x0600317F RID: 12671 RVA: 0x0028D208 File Offset: 0x0028C208
	[CompilerGenerated]
	public void ᜀ(sprᯘ A_0)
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

	// Token: 0x06003180 RID: 12672 RVA: 0x0028D24C File Offset: 0x0028C24C
	public override void ᜀ(sprẞ A_0)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_002E;
				case 1:
					goto IL_002C;
				case 2:
					if (num >= this.ᜀ())
					{
						num2 = 3;
						continue;
					}
					this.ᜀ(num).ᜀ(A_0);
					num++;
					if (true)
					{
					}
					num2 = 0;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002C;
					default:
						goto IL_0082;
					}
					break;
				}
				break;
				IL_002E:
				num2 = 2;
				continue;
				IL_002C:
				goto IL_002E;
			}
		}
		IL_0082:
		if (false)
		{
		}
	}

	// Token: 0x06003181 RID: 12673 RVA: 0x0028D2E4 File Offset: 0x0028C2E4
	public override sprᬉ ᜂ()
	{
		switch (0)
		{
		default:
		{
			spr\u209A spr_u209A;
			ArrayList arrayList;
			for (;;)
			{
				spr_u209A = (spr\u209A)base.MemberwiseClone();
				arrayList = new ArrayList();
				int num = 0;
				if (true)
				{
				}
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0058;
					case 1:
						goto IL_0058;
					case 2:
					{
						if (num >= this.ᜀ.Count)
						{
							num2 = 3;
							continue;
						}
						sprᬉ sprᬉ = (sprᬉ)this.ᜀ[num];
						arrayList.Insert(num, sprᬉ.ᜂ());
						num++;
						num2 = 0;
						continue;
					}
					case 3:
						goto IL_0078;
					}
					break;
					IL_0058:
					num2 = 2;
				}
			}
			IL_0078:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				break;
			}
			spr_u209A.ᜀ = arrayList;
			return spr_u209A;
		}
		}
	}

	// Token: 0x06003182 RID: 12674 RVA: 0x0028D3C0 File Offset: 0x0028C3C0
	public int ᜀ(sprᬉ A_0)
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
		return this.ᜀ.Add(A_0);
	}

	// Token: 0x04002752 RID: 10066
	private new ArrayList ᜀ = new ArrayList();

	// Token: 0x04002753 RID: 10067
	[CompilerGenerated]
	private sprᯘ ᜁ;
}
