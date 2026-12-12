using System;
using System.Collections;

// Token: 0x02000443 RID: 1091
internal abstract class sprἲ : sprᰝ
{
	// Token: 0x06001BBB RID: 7099 RVA: 0x00156498 File Offset: 0x00155498
	internal ArrayList ᜃ()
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

	// Token: 0x06001BBC RID: 7100 RVA: 0x001564DC File Offset: 0x001554DC
	public override spr\u25CB ᜁ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				this.ᜁ = new sprᤂ();
				goto IL_0041;
			case 2:
				goto IL_004B;
			}
			if (true)
			{
			}
			if (this.ᜁ == null)
			{
				num = 1;
				continue;
			}
			goto IL_004B;
			IL_0041:
			num = 2;
			continue;
			IL_004B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0041;
			}
			break;
		}
		if (false)
		{
		}
		return this.ᜁ;
	}

	// Token: 0x06001BBD RID: 7101 RVA: 0x00156560 File Offset: 0x00155560
	internal void ᜀ(sprᤂ A_0)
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

	// Token: 0x06001BBE RID: 7102 RVA: 0x001565A4 File Offset: 0x001555A4
	public override spr᪑ ᜀ(spr\u20FE A_0)
	{
		switch (0)
		{
		default:
		{
			A_0.ᜁ().ᜀ(this.ᜁ());
			spr᪑ spr᪑2;
			try
			{
				spr\u248A spr_u248A = this.ᜀ();
				IEnumerator enumerator = this.ᜃ().GetEnumerator();
				try
				{
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00CC;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00CC;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						case 4:
						{
							if (!enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							sprᦐ sprᦐ = (sprᦐ)enumerator.Current;
							spr᪑ spr᪑ = sprᦐ.ᜀ(A_0);
							spr_u248A.ᜁ(spr᪑);
							num = 1;
							continue;
						}
						}
						IL_0087:
						num = 4;
						continue;
						goto IL_0087;
					}
					IL_00CC:;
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
								goto IL_0116;
							case 1:
								disposable.Dispose();
								num = 2;
								continue;
							case 2:
								goto IL_0114;
							}
							break;
						}
					}
					IL_0114:
					IL_0116:;
				}
				spr᪑2 = spr_u248A;
			}
			finally
			{
				A_0.ᜁ().ᜁ();
			}
			if (true)
			{
			}
			return spr᪑2;
		}
		}
	}

	// Token: 0x06001BBF RID: 7103 RVA: 0x00156708 File Offset: 0x00155708
	internal void ᜀ(sprᦐ A_0)
	{
		if (A_0 == null)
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
				return;
			}
		}
		this.ᜀ.Add(A_0);
		A_0.ᜁ(this);
	}

	// Token: 0x06001BC0 RID: 7104
	protected abstract spr\u248A ᜀ();

	// Token: 0x04001937 RID: 6455
	private new readonly ArrayList ᜀ = new ArrayList();

	// Token: 0x04001938 RID: 6456
	private new sprᤂ ᜁ;
}
