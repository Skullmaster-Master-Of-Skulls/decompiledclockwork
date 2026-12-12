using System;
using System.Collections;

// Token: 0x020005B6 RID: 1462
internal class spr\u243F : sprត
{
	// Token: 0x06002A39 RID: 10809 RVA: 0x002126D0 File Offset: 0x002116D0
	internal spr\u243F(float A_0, bool A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x06002A3A RID: 10810 RVA: 0x002126F4 File Offset: 0x002116F4
	internal override void ᜀ(sprᢢ A_0)
	{
		A_0.ᜀ(this.ᜀ, base.ᜇ(), this.ᜁ);
		IEnumerator enumerator = base.ᜃ();
		try
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_006C;
				case 1:
					num = 3;
					continue;
				case 3:
					goto IL_008E;
				case 4:
				{
					if (!enumerator.MoveNext())
					{
						num = 1;
						continue;
					}
					sprត sprត = (sprត)enumerator.Current;
					sprត.ᜀ(A_0);
					num = 0;
					continue;
				}
				}
				goto IL_0045;
				IL_006C:
				num = 4;
				continue;
				IL_0045:
				if (true)
				{
				}
				goto IL_006C;
			}
			IL_008E:;
		}
		finally
		{
			for (;;)
			{
				for (;;)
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
						IDisposable disposable = enumerator as IDisposable;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00EA;
							case 1:
								if (disposable != null)
								{
									num = 2;
									continue;
								}
								goto IL_00EC;
							case 2:
								disposable.Dispose();
								num = 0;
								continue;
							}
							break;
						}
						break;
					}
					}
				}
			}
			IL_00EA:
			IL_00EC:;
		}
		A_0.ᜈ();
	}

	// Token: 0x0400218C RID: 8588
	private new readonly float ᜀ;

	// Token: 0x0400218D RID: 8589
	private readonly bool ᜁ;
}
