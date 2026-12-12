using System;
using System.Collections;
using System.Drawing;

// Token: 0x0200078E RID: 1934
internal class spr\u175D : spr\u2289
{
	// Token: 0x06003A6E RID: 14958 RVA: 0x002F3328 File Offset: 0x002F2328
	public spr\u175D(spr\u1D9D A_0)
		: base(A_0)
	{
		this.ᜀ = (sprὭ)A_0;
	}

	// Token: 0x06003A6F RID: 14959 RVA: 0x002F3348 File Offset: 0x002F2348
	internal override void ᜀ(sprṆ A_0, sprᝨ A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			IEnumerator enumerator = this.ᜀ.ᜎ().GetEnumerator();
			try
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 1:
						num = 3;
						continue;
					case 3:
						goto IL_00A9;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = 1;
							continue;
						}
						spr\u1F8A spr_u1F8A = (spr\u1F8A)enumerator.Current;
						PointF[] array = A_0.ᜀ(spr_u1F8A);
						sprί.ᜁ(array, A_1, spr_u1F8A, false, false);
						num = 0;
						continue;
					}
					}
					IL_0084:
					num = 4;
					continue;
					goto IL_0084;
				}
				IL_00A9:;
			}
			finally
			{
				for (;;)
				{
					IL_00C0:
					IDisposable disposable = enumerator as IDisposable;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_00EF:
						num = 0;
						break;
					default:
						if (false)
						{
						}
						num = 1;
						break;
					}
					for (;;)
					{
						switch (num)
						{
						case 0:
							disposable.Dispose();
							num = 2;
							continue;
						case 1:
							goto IL_00EC;
						case 2:
							goto IL_0109;
						}
						goto IL_00C0;
					}
					IL_00EC:
					if (disposable != null)
					{
						goto IL_00EF;
					}
					break;
				}
				IL_0109:;
			}
			return;
		}
		}
	}

	// Token: 0x04002B0C RID: 11020
	private new readonly sprὭ ᜀ;
}
