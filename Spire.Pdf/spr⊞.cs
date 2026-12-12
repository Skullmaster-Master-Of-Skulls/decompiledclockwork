using System;
using System.Collections;
using System.Reflection;

// Token: 0x020009CA RID: 2506
[DefaultMember("Item")]
internal class spr\u229E : Hashtable
{
	// Token: 0x06004D37 RID: 19767 RVA: 0x003EB8DC File Offset: 0x003EA8DC
	public void ᜀ(int A_0, spr\u1C2F A_1)
	{
		int num = 3;
		for (;;)
		{
			Hashtable hashtable;
			switch (num)
			{
			case 0:
				hashtable.Add(A_1.ᜀ, A_1);
				num = 4;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0094;
				default:
					if (false)
					{
					}
					goto IL_0067;
				}
				break;
			case 2:
				if (true)
				{
				}
				base[A_0] = new Hashtable();
				num = 1;
				continue;
			case 4:
				return;
			case 5:
				if (!hashtable.ContainsKey(A_1.ᜀ))
				{
					goto IL_0094;
				}
				return;
			}
			if (!base.ContainsKey(A_0))
			{
				num = 2;
				continue;
			}
			IL_0067:
			hashtable = (Hashtable)base[A_0];
			num = 5;
			continue;
			IL_0094:
			num = 0;
		}
	}

	// Token: 0x06004D38 RID: 19768 RVA: 0x003EB9D0 File Offset: 0x003EA9D0
	public Hashtable ᜀ(int A_0)
	{
		if (base.ContainsKey(A_0))
		{
			if (true)
			{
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
				return (Hashtable)base[A_0];
			}
		}
		return null;
	}
}
