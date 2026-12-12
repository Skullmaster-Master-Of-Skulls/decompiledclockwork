using System;
using System.Collections;

// Token: 0x020004ED RID: 1261
internal class sprᣣ : sprᦐ
{
	// Token: 0x060021AA RID: 8618 RVA: 0x0019F1C4 File Offset: 0x0019E1C4
	public override spr᪑ ᜀ(spr\u20FE A_0)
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
			switch (0)
			{
			}
			break;
		}
		spr\u24A6 spr_u24A = new spr\u24A6();
		IEnumerator enumerator = this.ᜀ.GetEnumerator();
		try
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 3;
					continue;
				case 1:
				{
					if (!enumerator.MoveNext())
					{
						num = 0;
						continue;
					}
					sprᦐ sprᦐ = (sprᦐ)enumerator.Current;
					spr_u24A.ᜁ(sprᦐ.ᜀ(A_0));
					num = 4;
					continue;
				}
				case 3:
					goto IL_00C2;
				}
				IL_009D:
				num = 1;
				continue;
				goto IL_009D;
			}
			IL_00C2:;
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
							num = 1;
							continue;
						}
						goto IL_0108;
					case 1:
						disposable.Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_0106;
					}
					break;
				}
			}
			IL_0106:
			IL_0108:;
		}
		A_0.ᜃ().ᜁ().ᜀ();
		A_0.ᜃ().ᜁ().ᜀ();
		return spr_u24A;
	}

	// Token: 0x060021AB RID: 8619 RVA: 0x0019F30C File Offset: 0x0019E30C
	public override spr\u25CB ᜁ()
	{
		int num = 1;
		for (;;)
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
				switch (num)
				{
				case 0:
					goto IL_006F;
				case 2:
					this.ᜁ = new spr\u25CB();
					goto IL_0067;
				}
				if (this.ᜁ == null)
				{
					num = 2;
					continue;
				}
				goto IL_0071;
			}
			IL_0067:
			num = 0;
		}
		IL_006F:
		IL_0071:
		return this.ᜁ;
	}

	// Token: 0x060021AC RID: 8620 RVA: 0x0019F390 File Offset: 0x0019E390
	internal void ᜀ(sprᦐ A_0)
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
		this.ᜀ.Add(A_0);
	}

	// Token: 0x04001CEE RID: 7406
	private new readonly ArrayList ᜀ = new ArrayList();

	// Token: 0x04001CEF RID: 7407
	private new spr\u25CB ᜁ;
}
