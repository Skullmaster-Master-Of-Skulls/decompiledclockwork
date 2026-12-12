using System;
using System.Collections;
using Spire.Pdf.Actions;

// Token: 0x02000648 RID: 1608
internal class spr\u2157 : sprត
{
	// Token: 0x06002E4F RID: 11855 RVA: 0x00249AA0 File Offset: 0x00248AA0
	internal override void ᜀ(sprត A_0)
	{
		int num = 3;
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
			if (!(A_0 is spr\u230A))
			{
				throw new ArgumentException(PdfNamedAction.b("톀\ue282\ue284\ue286ꦈ力\ue88c\uec8eﺐ\uf492ﮔﺖ\ued98\uf29a\uf29c\uf19e膠얢쒤캦얨캪즬膮", num));
			}
			break;
		}
		base.ᜀ(A_0);
	}

	// Token: 0x06002E50 RID: 11856 RVA: 0x00249B0C File Offset: 0x00248B0C
	internal override void ᜀ(sprᢢ A_0)
	{
		IEnumerator enumerator = base.ᜃ();
		try
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_0076;
				case 3:
				{
					if (!enumerator.MoveNext())
					{
						num = 4;
						continue;
					}
					spr\u230A spr_u230A = (spr\u230A)enumerator.Current;
					spr_u230A.ᜀ(A_0);
					num = 2;
					continue;
				}
				case 4:
					if (true)
					{
					}
					num = 1;
					continue;
				}
				IL_004C:
				num = 3;
				continue;
				goto IL_004C;
			}
			IL_0076:;
		}
		finally
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D4;
				default:
				{
					if (false)
					{
					}
					IDisposable disposable = enumerator as IDisposable;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00D2;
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
							goto IL_00D4;
						}
						break;
					}
					break;
				}
				}
			}
			IL_00D2:
			IL_00D4:;
		}
	}
}
