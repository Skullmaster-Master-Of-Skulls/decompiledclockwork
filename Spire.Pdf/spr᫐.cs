using System;
using System.Collections;

// Token: 0x020005B5 RID: 1461
internal class spr\u1AD0 : sprត
{
	// Token: 0x06002A37 RID: 10807 RVA: 0x002125AC File Offset: 0x002115AC
	internal spr\u1AD0(spr\u244F A_0)
		: base(A_0)
	{
	}

	// Token: 0x06002A38 RID: 10808 RVA: 0x002125C0 File Offset: 0x002115C0
	internal override void ᜀ(sprᢢ A_0)
	{
		A_0.ᜀ(base.ᜇ());
		IEnumerator enumerator = base.ᜃ();
		try
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_0082;
				case 2:
				{
					if (!enumerator.MoveNext())
					{
						num = 3;
						continue;
					}
					sprត sprត = (sprត)enumerator.Current;
					sprត.ᜀ(A_0);
					num = 4;
					continue;
				}
				case 3:
					num = 1;
					continue;
				case 4:
					goto IL_0060;
				}
				goto IL_0039;
				IL_0060:
				num = 2;
				continue;
				IL_0039:
				if (true)
				{
				}
				goto IL_0060;
			}
			IL_0082:;
		}
		finally
		{
			for (;;)
			{
				IL_0098:
				IDisposable disposable = enumerator as IDisposable;
				for (;;)
				{
					IL_009F:
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00DE;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_009F;
							default:
								if (false)
								{
								}
								disposable.Dispose();
								num = 0;
								continue;
							}
							break;
						case 2:
							if (disposable != null)
							{
								num = 1;
								continue;
							}
							goto IL_00E0;
						}
						goto IL_0098;
					}
				}
			}
			IL_00DE:
			IL_00E0:;
		}
		A_0.ᜃ();
	}
}
