using System;
using System.Collections;

// Token: 0x020008DD RID: 2269
internal class sprᨬ : sprឋ
{
	// Token: 0x060045F8 RID: 17912 RVA: 0x0037E900 File Offset: 0x0037D900
	public sprᨬ(spr\u2607 A_0)
		: base(A_0)
	{
	}

	// Token: 0x060045F9 RID: 17913 RVA: 0x0037E914 File Offset: 0x0037D914
	protected override void ᜀ(sprἳ A_0, sprᠩ A_1, spr\u2607 A_2)
	{
		sprᢠ sprᢠ;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			IL_0071:
			int num = 1;
			for (;;)
			{
				if (true)
				{
				}
				IEnumerator enumerator;
				switch (num)
				{
				case 0:
					try
					{
						num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
								num = 5;
								continue;
							case 1:
								sprᢠ.ᜀ();
								num = 14;
								continue;
							case 3:
							{
								spr\u2275 spr_u;
								sprᢠ.ᜀ(spr_u);
								num = 8;
								continue;
							}
							case 5:
								goto IL_020D;
							case 6:
							{
								spr\u2275 spr_u;
								sprẏ sprẏ;
								if ((spr_u = sprẏ as spr\u2275) != null)
								{
									num = 3;
									continue;
								}
								num = 10;
								continue;
							}
							case 7:
							{
								sprẏ sprẏ;
								spr\u17BD spr_u17BD;
								if ((spr_u17BD = sprẏ as spr\u17BD) != null)
								{
									num = 9;
									continue;
								}
								num = 15;
								continue;
							}
							case 9:
							{
								spr\u17BD spr_u17BD;
								sprᢠ.ᜀ(spr_u17BD);
								num = 13;
								continue;
							}
							case 10:
							{
								sprẏ sprẏ;
								if (sprẏ is spr\u2522)
								{
									num = 1;
									continue;
								}
								break;
							}
							case 11:
							{
								if (!enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								sprẏ sprẏ = (sprẏ)enumerator.Current;
								num = 7;
								continue;
							}
							case 12:
							{
								spr\u2440 spr_u2;
								sprᢠ.ᜀ(spr_u2);
								num = 2;
								continue;
							}
							case 15:
							{
								sprẏ sprẏ;
								spr\u2440 spr_u2;
								if ((spr_u2 = sprẏ as spr\u2440) != null)
								{
									num = 12;
									continue;
								}
								num = 6;
								continue;
							}
							}
							IL_0117:
							num = 11;
							continue;
							goto IL_0117;
						}
						IL_020D:
						return;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable = enumerator as IDisposable;
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									disposable.Dispose();
									num = 2;
									continue;
								case 1:
									if (disposable != null)
									{
										num = 0;
										continue;
									}
									goto IL_0257;
								case 2:
									goto IL_0255;
								}
								break;
							}
						}
						IL_0255:
						IL_0257:;
					}
					goto IL_0258;
				case 1:
					if (sprᢠ != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					goto IL_0258;
				}
				goto IL_0051;
				IL_0258:
				enumerator = A_1.ᜀ().ᜀ().GetEnumerator();
				num = 0;
			}
			return;
		}
		default:
			if (false)
			{
			}
			switch (0)
			{
			}
			break;
		}
		IL_0051:
		A_1.ᜀ(A_0);
		A_1.ᜀ(A_0.ᜀ(), A_0.ᜁ());
		sprᢠ = A_2 as sprᢠ;
		goto IL_0071;
	}
}
