using System;
using System.Collections;
using System.Reflection;

// Token: 0x02000772 RID: 1906
[DefaultMember("Item")]
internal class spr\u2475 : CollectionBase
{
	// Token: 0x060039AA RID: 14762 RVA: 0x002EE038 File Offset: 0x002ED038
	public void ᜀ(spr\u25B5 A_0)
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
		base.List.Add(A_0);
	}

	// Token: 0x060039AB RID: 14763 RVA: 0x002EE080 File Offset: 0x002ED080
	public spr\u25B5 ᜀ(int A_0)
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
		return (spr\u25B5)base.List[A_0];
	}

	// Token: 0x060039AC RID: 14764 RVA: 0x002EE0CC File Offset: 0x002ED0CC
	public bool ᜀ(Type A_0)
	{
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = base.List.GetEnumerator();
			bool flag;
			try
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00A8;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0080;
						default:
							goto IL_00C9;
						}
						break;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						spr\u25B5 spr_u25B = (spr\u25B5)enumerator.Current;
						goto IL_0080;
					}
					case 4:
						num = 1;
						continue;
					case 5:
					{
						spr\u25B5 spr_u25B;
						if (spr_u25B.GetType() == A_0)
						{
							num = 6;
							continue;
						}
						break;
					}
					case 6:
						flag = true;
						num = 0;
						continue;
					}
					IL_0058:
					num = 2;
					continue;
					goto IL_0058;
					IL_0080:
					num = 5;
				}
				IL_00A8:
				return flag;
				IL_00C9:
				if (false)
				{
				}
				return false;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0116;
						case 1:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							goto IL_0120;
						case 2:
							disposable.Dispose();
							num = 0;
							continue;
						}
						break;
					}
				}
				IL_0116:
				if (true)
				{
				}
				IL_0120:;
			}
			return flag;
		}
		}
	}
}
