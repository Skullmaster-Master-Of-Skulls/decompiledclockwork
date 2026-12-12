using System;
using System.Collections;
using System.IO;

// Token: 0x020006D2 RID: 1746
internal class spr\u20EA : sprᲾ
{
	// Token: 0x06003397 RID: 13207 RVA: 0x002A774C File Offset: 0x002A674C
	public spr\u1C8C ᜁ()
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

	// Token: 0x06003398 RID: 13208 RVA: 0x002A7790 File Offset: 0x002A6790
	public void ᜀ(spr\u1C8C A_0)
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

	// Token: 0x06003399 RID: 13209 RVA: 0x002A77D4 File Offset: 0x002A67D4
	public ArrayList ᜃ()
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

	// Token: 0x0600339A RID: 13210 RVA: 0x002A7818 File Offset: 0x002A6818
	public void ᜁ(ArrayList A_0)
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

	// Token: 0x0600339B RID: 13211 RVA: 0x002A785C File Offset: 0x002A685C
	public ArrayList ᜂ()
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

	// Token: 0x0600339C RID: 13212 RVA: 0x002A78A0 File Offset: 0x002A68A0
	public void ᜀ(ArrayList A_0)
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

	// Token: 0x0600339D RID: 13213 RVA: 0x002A78E4 File Offset: 0x002A68E4
	public sprᲞ ᜀ()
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
		return this.ᜃ;
	}

	// Token: 0x0600339E RID: 13214 RVA: 0x002A7928 File Offset: 0x002A6928
	public void ᜀ(sprᲞ A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x0600339F RID: 13215 RVA: 0x002A796C File Offset: 0x002A696C
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			this.ᜀ.ᜉ(A_0);
			long num = A_0.BaseStream.Position + (long)((ulong)this.ᜀ.ᜄ());
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00DE;
				case 1:
					num = A_0.BaseStream.Position + (long)((ulong)this.ᜀ.ᜂ());
					num2 = 4;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DE;
					default:
					{
						if (false)
						{
						}
						if (A_0.BaseStream.Position >= num)
						{
							num2 = 1;
							continue;
						}
						spr\u2279 spr_u = new spr\u2279();
						spr_u.ᜉ(A_0);
						this.ᜁ.Add(spr_u);
						num2 = 0;
						continue;
					}
					}
					break;
				case 3:
					goto IL_0109;
				case 4:
					goto IL_00E0;
				case 5:
				{
					if (A_0.BaseStream.Position >= num)
					{
						num2 = 6;
						continue;
					}
					spr\u2279 spr_u2 = new spr\u2279();
					spr_u2.ᜉ(A_0);
					this.ᜂ.Add(spr_u2);
					if (true)
					{
					}
					num2 = 7;
					continue;
				}
				case 6:
					goto IL_0107;
				case 7:
					goto IL_00E0;
				}
				break;
				IL_00E0:
				num2 = 5;
				continue;
				IL_0109:
				num2 = 2;
				continue;
				IL_00DE:
				goto IL_0109;
			}
		}
		IL_0107:
		this.ᜃ.ᜉ(A_0);
	}

	// Token: 0x060033A0 RID: 13216 RVA: 0x002A7AD8 File Offset: 0x002A6AD8
	protected override void ᜀ(BinaryWriter A_0)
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
		throw new NotImplementedException();
	}

	// Token: 0x04002853 RID: 10323
	private new spr\u1C8C ᜀ = new spr\u1C8C();

	// Token: 0x04002854 RID: 10324
	private ArrayList ᜁ = new ArrayList();

	// Token: 0x04002855 RID: 10325
	private ArrayList ᜂ = new ArrayList();

	// Token: 0x04002856 RID: 10326
	private sprᲞ ᜃ = new sprᲞ();
}
