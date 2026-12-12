using System;
using System.Collections;

// Token: 0x02000554 RID: 1364
internal class spr\u2431
{
	// Token: 0x06002549 RID: 9545 RVA: 0x001CD7D4 File Offset: 0x001CC7D4
	public void ᜀ(sprᲶ A_0)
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
		this.ᜀ.Push(A_0);
	}

	// Token: 0x0600254A RID: 9546 RVA: 0x001CD81C File Offset: 0x001CC81C
	public sprᲶ ᜀ(int A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_004C;
				case 2:
				{
					sprᲶ sprᲶ;
					if (sprᲶ.ᜂ() == A_0)
					{
						num = 4;
						continue;
					}
					break;
				}
				case 3:
					if (true)
					{
					}
					if (this.ᜀ.Count <= 0)
					{
						num = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
					{
						if (false)
						{
						}
						sprᲶ sprᲶ = (sprᲶ)this.ᜀ.Pop();
						num = 2;
						continue;
					}
					}
					break;
				case 4:
				{
					sprᲶ sprᲶ;
					return sprᲶ;
				}
				}
				IL_0026:
				num = 3;
				continue;
				goto IL_0026;
			}
		}
		IL_004C:
		return null;
	}

	// Token: 0x04001EDF RID: 7903
	private readonly Stack ᜀ = new Stack();
}
