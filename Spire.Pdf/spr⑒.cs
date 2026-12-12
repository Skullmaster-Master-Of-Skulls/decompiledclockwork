using System;
using System.Collections;
using Spire.Pdf.Actions;

// Token: 0x02000BA4 RID: 2980
internal class spr\u2452 : sprᝯ
{
	// Token: 0x06005D29 RID: 23849 RVA: 0x004A496C File Offset: 0x004A396C
	internal ArrayList ᜀ()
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

	// Token: 0x06005D2A RID: 23850 RVA: 0x004A49B0 File Offset: 0x004A39B0
	internal ArrayList ᜂ()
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
		return this.ᜂ;
	}

	// Token: 0x06005D2B RID: 23851 RVA: 0x004A49F4 File Offset: 0x004A39F4
	public spr\u25C4 ᜁ()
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
		return this.ᜄ;
	}

	// Token: 0x06005D2C RID: 23852 RVA: 0x004A4A38 File Offset: 0x004A3A38
	public void ᜀ(spr\u25C4 A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x06005D2D RID: 23853 RVA: 0x004A4A7C File Offset: 0x004A3A7C
	public double ᜀ(string A_0)
	{
		int num = 8;
		object obj = this.ᜁ[A_0];
		if (obj == null)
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
				if (true)
				{
				}
				throw new ArgumentOutOfRangeException(A_0, string.Format(PdfNamedAction.b("솅ﶇ\ue389\ue88b\ueb8d낏\ue591ﶓ\ue295\uf097몙\uf29bﾝ춟잡蒣膥펧骩톫覭邯\udcb1\udbb3습颷\udcb9펻쮽꺿ꛁ\ueac3", num), A_0));
			}
		}
		return (double)obj;
	}

	// Token: 0x06005D2E RID: 23854 RVA: 0x004A4AF4 File Offset: 0x004A3AF4
	internal void ᜁ(string A_0, string A_1)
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
		spr\u19F8 spr_u19F = this.ᜁ().ᜀ(A_1, A_0);
		this.ᜀ.Add(spr_u19F);
	}

	// Token: 0x06005D2F RID: 23855 RVA: 0x004A4B4C File Offset: 0x004A3B4C
	internal void ᜀ(string A_0, string A_1)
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
		spr\u19F8 spr_u19F = this.ᜁ().ᜀ(A_1, A_0);
		this.ᜂ.Add(spr_u19F);
	}

	// Token: 0x06005D30 RID: 23856 RVA: 0x004A4BA4 File Offset: 0x004A3BA4
	internal void ᜀ(double A_0, double A_1)
	{
		int num = 2;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜁ.Clear();
		this.ᜁ[PdfNamedAction.b("\uf77f", num)] = A_0;
		this.ᜁ[PdfNamedAction.b("\ue87f", num)] = A_1;
		this.ᜃ = this.ᜁ().ᜀ();
		this.ᜀ(this.ᜃ);
		this.ᜀ(this.ᜀ);
		this.ᜀ(this.ᜂ);
	}

	// Token: 0x06005D31 RID: 23857 RVA: 0x004A4C68 File Offset: 0x004A3C68
	private void ᜀ(ArrayList A_0)
	{
		IEnumerator enumerator = A_0.GetEnumerator();
		try
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 2:
				{
					if (!enumerator.MoveNext())
					{
						num = 4;
						continue;
					}
					spr\u19F8 spr_u19F = (spr\u19F8)enumerator.Current;
					this.ᜁ[spr_u19F.ᜀ()] = spr_u19F.ᜁ().ᜀ(this);
					num = 1;
					continue;
				}
				case 3:
					goto IL_009B;
				case 4:
					if (true)
					{
					}
					num = 3;
					continue;
				}
				IL_0071:
				num = 2;
				continue;
				goto IL_0071;
			}
			IL_009B:;
		}
		finally
		{
			for (;;)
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
							goto IL_00F9;
						case 2:
							goto IL_00DB;
						}
						break;
					}
				}
				IL_00DB:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00F1;
				}
			}
			IL_00F1:
			if (false)
			{
			}
			IL_00F9:;
		}
	}

	// Token: 0x0400401A RID: 16410
	private readonly ArrayList ᜀ = new ArrayList();

	// Token: 0x0400401B RID: 16411
	private readonly Hashtable ᜁ = new Hashtable();

	// Token: 0x0400401C RID: 16412
	private readonly ArrayList ᜂ = new ArrayList();

	// Token: 0x0400401D RID: 16413
	private ArrayList ᜃ;

	// Token: 0x0400401E RID: 16414
	private spr\u25C4 ᜄ = new sprᣎ();
}
