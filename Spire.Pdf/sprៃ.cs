using System;
using System.Collections;
using Spire.Pdf.Actions;

// Token: 0x02000909 RID: 2313
internal class spr\u17C3 : IEnumerable
{
	// Token: 0x06004758 RID: 18264 RVA: 0x0038B208 File Offset: 0x0038A208
	public spr\u17C3(string A_0)
	{
		this.ᜁ = A_0;
		this.ᜀ = new spr\u177C(true);
		this.ᜂ = new spr\u177C(false);
	}

	// Token: 0x06004759 RID: 18265 RVA: 0x0038B244 File Offset: 0x0038A244
	public int ᜁ()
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
		return this.ᜀ.Count;
	}

	// Token: 0x0600475A RID: 18266 RVA: 0x0038B28C File Offset: 0x0038A28C
	public string ᜀ()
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
		return this.ᜁ;
	}

	// Token: 0x0600475B RID: 18267 RVA: 0x0038B2D0 File Offset: 0x0038A2D0
	IEnumerator IEnumerable.ᜂ()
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
		return this.ᜀ.GetValueList().GetEnumerator();
	}

	// Token: 0x0600475C RID: 18268 RVA: 0x0038B31C File Offset: 0x0038A31C
	public string ᜀ(string A_0, string A_1, bool A_2)
	{
		int num = 9;
		int num2 = 3;
		sprἌ sprἌ;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				A_1 = PdfNamedAction.b("\ue186\ue088\ue78a\ue88c떎뺐벒", num) + A_1;
				A_1 = spr\u1A74.ᜆ(A_1);
				num2 = 1;
				continue;
			case 1:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					goto IL_0050;
				}
				break;
			case 2:
				goto IL_0050;
			case 4:
				num2 = 5;
				continue;
			case 5:
				if (spr\u1A74.ᜍ(A_1))
				{
					num2 = 0;
					continue;
				}
				goto IL_0050;
			case 6:
				goto IL_0078;
			case 7:
				if (sprἌ != null)
				{
					num2 = 6;
					continue;
				}
				goto IL_010B;
			}
			if (A_2)
			{
				num2 = 4;
				continue;
			}
			A_1 = spr\u2303.ᜁ(this.ᜁ, A_1);
			num2 = 2;
			continue;
			IL_0050:
			sprἌ = (sprἌ)this.ᜂ[A_1];
			num2 = 7;
		}
		IL_0078:
		return sprἌ.ᜁ();
		IL_010B:
		string text = string.Format(PdfNamedAction.b("\uf586삈\uef8a\uf68c뾎\uec90", num), this.ᜃ);
		this.ᜃ++;
		this.ᜀ(text, A_0, A_1, A_2);
		return text;
	}

	// Token: 0x0600475D RID: 18269 RVA: 0x0038B46C File Offset: 0x0038A46C
	public void ᜀ(string A_0, string A_1, string A_2, bool A_3)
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
		sprἌ sprἌ = new sprἌ(A_0, A_1, A_2, A_3);
		this.ᜀ[A_0] = sprἌ;
		this.ᜂ[A_2] = sprἌ;
	}

	// Token: 0x0600475E RID: 18270 RVA: 0x0038B4CC File Offset: 0x0038A4CC
	public sprἌ ᜀ(string A_0)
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
		return (sprἌ)this.ᜀ[A_0];
	}

	// Token: 0x0600475F RID: 18271 RVA: 0x0038B518 File Offset: 0x0038A518
	public sprἌ ᜁ(string A_0)
	{
		for (;;)
		{
			switch (0)
			{
			default:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0024;
				}
				break;
			}
		}
		IL_0024:
		if (true)
		{
		}
		if (false)
		{
		}
		IEnumerator enumerator = this.ᜀ.GetValueList().GetEnumerator();
		sprἌ sprἌ2;
		try
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00D6;
				case 1:
				{
					sprἌ sprἌ;
					if (sprἌ.ᜃ() == A_0)
					{
						num = 2;
						continue;
					}
					break;
				}
				case 2:
				{
					sprἌ sprἌ;
					sprἌ2 = sprἌ;
					num = 0;
					continue;
				}
				case 3:
					num = 4;
					continue;
				case 4:
					goto IL_00E4;
				case 6:
				{
					if (!enumerator.MoveNext())
					{
						num = 3;
						continue;
					}
					sprἌ sprἌ = (sprἌ)enumerator.Current;
					num = 1;
					continue;
				}
				}
				IL_0081:
				num = 6;
				continue;
				goto IL_0081;
			}
			IL_00D6:
			return sprἌ2;
			IL_00E4:
			goto IL_004F;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable = enumerator as IDisposable;
				int num = 1;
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
						goto IL_012D;
					case 2:
						goto IL_012B;
					}
					break;
				}
			}
			IL_012B:
			IL_012D:;
		}
		return sprἌ2;
		IL_004F:
		return null;
	}

	// Token: 0x04003307 RID: 13063
	private readonly spr\u177C ᜀ;

	// Token: 0x04003308 RID: 13064
	private readonly string ᜁ;

	// Token: 0x04003309 RID: 13065
	private readonly spr\u177C ᜂ;

	// Token: 0x0400330A RID: 13066
	private int ᜃ = 1;
}
