using System;
using System.Collections;

// Token: 0x02000902 RID: 2306
internal class sprↄ : spr\u230F
{
	// Token: 0x0600472D RID: 18221 RVA: 0x00389BF0 File Offset: 0x00388BF0
	static sprↄ()
	{
		for (;;)
		{
			sprↄ.ᜀ = new Hashtable();
			int num = 32;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num > 255)
						{
							num2 = 1;
							continue;
						}
						sprↄ.ᜀ.Add(num, num + 61440);
						sprↄ.ᜀ.Add(num + 61440, num);
						num++;
						num2 = 2;
						continue;
					case 1:
						return;
					case 2:
						goto IL_005D;
					case 3:
						goto IL_005D;
					}
					break;
					IL_005D:
					num2 = 0;
				}
				break;
			}
			}
		}
	}

	// Token: 0x0600472E RID: 18222 RVA: 0x00389CC0 File Offset: 0x00388CC0
	public sprↄ()
		: base(sprↄ.ᜀ)
	{
	}

	// Token: 0x040032F5 RID: 13045
	private new static readonly Hashtable ᜀ;
}
