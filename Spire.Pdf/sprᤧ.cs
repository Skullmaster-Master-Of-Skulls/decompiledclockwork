using System;
using System.Collections;

// Token: 0x020008EC RID: 2284
internal class spr\u1927 : sprṋ
{
	// Token: 0x06004693 RID: 18067 RVA: 0x003841C0 File Offset: 0x003831C0
	public void ᜀ(sprᣉ A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜀ.Contains(A_0))
				{
					num = 1;
					continue;
				}
				goto IL_007D;
			case 1:
				return;
			case 3:
				return;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num = 3;
			}
			else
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
					num = 0;
					break;
				}
			}
		}
		return;
		IL_007D:
		this.ᜀ.Add(A_0);
	}

	// Token: 0x06004694 RID: 18068 RVA: 0x00384258 File Offset: 0x00383258
	public void ᜁ(sprᣉ A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			if (A_0 != null)
			{
				this.ᜀ.Remove(A_0);
				return;
			}
			break;
		}
	}

	// Token: 0x06004695 RID: 18069 RVA: 0x003842A8 File Offset: 0x003832A8
	public void ᜀ(object A_0, string A_1)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (false)
			{
			}
			IEnumerator enumerator = this.ᜀ.GetEnumerator();
			try
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_009F;
					case 2:
						try
						{
							sprᣉ sprᣉ;
							sprᣉ.ᜀ(A_0, A_1);
							break;
						}
						catch
						{
							break;
						}
						goto IL_0097;
					case 3:
						goto IL_0097;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						sprᣉ sprᣉ = (sprᣉ)enumerator.Current;
						num = 2;
						continue;
					}
					}
					IL_0070:
					num = 4;
					continue;
					goto IL_0070;
					IL_0097:
					num = 1;
				}
				IL_009F:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							goto IL_00E9;
						case 1:
							goto IL_00DF;
						case 2:
							disposable.Dispose();
							num = 1;
							continue;
						}
						break;
					}
				}
				IL_00DF:
				if (true)
				{
				}
				IL_00E9:;
			}
			break;
		}
		}
	}

	// Token: 0x040032B3 RID: 12979
	private readonly ArrayList ᜀ = new ArrayList();
}
