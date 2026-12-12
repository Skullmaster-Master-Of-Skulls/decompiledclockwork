using System;
using System.Collections;

// Token: 0x02000690 RID: 1680
internal abstract class sprᱍ : spr\u230E
{
	// Token: 0x060030BA RID: 12474 RVA: 0x0028492C File Offset: 0x0028392C
	public spr\u2262 ᜀ(spr\u1735 A_0, sprᲥ A_1)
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
		spr\u2262 spr_u = this.ᜀ(A_0);
		return this.ᜀ(spr_u, A_1);
	}

	// Token: 0x060030BB RID: 12475
	public abstract spr\u230E ᜅ();

	// Token: 0x060030BC RID: 12476 RVA: 0x0028497C File Offset: 0x0028397C
	public virtual void ᜀ(spr\u230E A_0)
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
	}

	// Token: 0x060030BD RID: 12477 RVA: 0x002849B8 File Offset: 0x002839B8
	public ArrayList ᜄ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006F;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005F;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				this.ᜀ = new ArrayList();
				goto IL_005F;
			}
			if (this.ᜀ == null)
			{
				num = 2;
				continue;
			}
			break;
			IL_005F:
			if (true)
			{
			}
			num = 0;
		}
		IL_006F:
		return this.ᜀ;
	}

	// Token: 0x060030BE RID: 12478 RVA: 0x00284A3C File Offset: 0x00283A3C
	public void ᜀ(ArrayList A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x060030BF RID: 12479 RVA: 0x00284A80 File Offset: 0x00283A80
	private spr\u2262 ᜀ(spr\u2262 A_0, sprᲥ A_1)
	{
		for (;;)
		{
			IEnumerator enumerator = this.ᜄ().GetEnumerator();
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					try
					{
						num = 1;
						for (;;)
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
								switch (num)
								{
								case 0:
									num = 4;
									continue;
								case 3:
									goto IL_00BC;
								case 4:
									goto IL_00D6;
								}
								IL_00B4:
								num = 3;
								continue;
								goto IL_00B4;
							}
							IL_00BC:
							if (!enumerator.MoveNext())
							{
								num = 0;
							}
							else
							{
								sprᲥ sprᲥ = (sprᲥ)enumerator.Current;
								A_0 = sprᲥ.ᜀ(A_0);
								num = 2;
							}
						}
						IL_00D6:
						goto IL_0038;
					}
					finally
					{
						for (;;)
						{
							if (true)
							{
							}
							IDisposable disposable = enumerator as IDisposable;
							num = 0;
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
									goto IL_0123;
								case 1:
									disposable.Dispose();
									num = 2;
									continue;
								case 2:
									goto IL_0121;
								}
								break;
							}
						}
						IL_0121:
						IL_0123:;
					}
					goto IL_0124;
					IL_0038:
					num = 3;
					continue;
				case 1:
					goto IL_0124;
				case 2:
					return A_0;
				case 3:
					if (A_1 != null)
					{
						num = 1;
						continue;
					}
					return A_0;
				}
				break;
				IL_0124:
				A_0 = A_1.ᜀ(A_0);
				num = 2;
			}
		}
		return A_0;
	}

	// Token: 0x060030C0 RID: 12480
	protected abstract spr\u2262 ᜀ(spr\u1735 A_0);

	// Token: 0x060030C1 RID: 12481 RVA: 0x00284BD8 File Offset: 0x00283BD8
	protected void ᜀ(sprᱍ A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			ArrayList arrayList = new ArrayList(this.ᜄ().Count);
			IEnumerator enumerator = this.ᜄ().GetEnumerator();
			try
			{
				int num = 3;
				for (;;)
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
						switch (num)
						{
						case 0:
							num = 1;
							continue;
						case 1:
							goto IL_00CF;
						case 4:
							goto IL_00B0;
						}
						IL_00A7:
						num = 4;
						continue;
						goto IL_00A7;
					}
					IL_00B0:
					if (!enumerator.MoveNext())
					{
						num = 0;
					}
					else
					{
						sprᴝ sprᴝ = (sprᴝ)enumerator.Current;
						arrayList.Add(sprᴝ.ᜆ());
						num = 2;
					}
				}
				IL_00CF:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0113;
						case 1:
							disposable.Dispose();
							num = 0;
							continue;
						case 2:
							if (disposable != null)
							{
								num = 1;
								continue;
							}
							goto IL_0115;
						}
						break;
					}
				}
				IL_0113:
				IL_0115:;
			}
			A_0.ᜀ(arrayList);
			return;
		}
		}
	}

	// Token: 0x0400273F RID: 10047
	private ArrayList ᜀ;
}
