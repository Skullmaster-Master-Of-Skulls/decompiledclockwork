using System;
using System.Collections;

// Token: 0x02000B82 RID: 2946
internal class sprᜈ : sprត
{
	// Token: 0x06005C3E RID: 23614 RVA: 0x0049D440 File Offset: 0x0049C440
	internal override void ᜀ(sprᢢ A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			A_0.ᜀ();
			IEnumerator enumerator = base.ᜃ();
			try
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_00A2;
					case 2:
						num = 1;
						continue;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						sprត sprត = (sprត)enumerator.Current;
						sprត.ᜀ(A_0);
						num = 3;
						continue;
					}
					}
					IL_0080:
					num = 4;
					continue;
					goto IL_0080;
				}
				IL_00A2:;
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
							goto IL_00E2;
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
							goto IL_00E4;
						}
						break;
					}
				}
				IL_00E2:
				IL_00E4:;
			}
			break;
		}
		}
		A_0.ᜁ();
	}
}
