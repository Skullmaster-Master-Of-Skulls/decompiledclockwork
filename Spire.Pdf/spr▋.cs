using System;
using System.Collections;
using System.Threading;
using Spire.Pdf.Actions;

// Token: 0x02000873 RID: 2163
internal abstract class spr\u258B : spr\u248B
{
	// Token: 0x06004277 RID: 17015 RVA: 0x003587BC File Offset: 0x003577BC
	public spr\u258B()
		: this(new sprḑ())
	{
	}

	// Token: 0x06004278 RID: 17016 RVA: 0x003587D4 File Offset: 0x003577D4
	public spr\u258B(sprḑ A_0)
	{
		this.ᜃ = new spr\u22FF();
		this.ᜀ = new spr\u1D38();
		this.ᜁ = new spr\u1943();
		this.ᜂ = new sprᴪ();
		this.ᜄ = new spr\u2201();
		this.ᜅ = A_0;
		this.ᜆ = spr\u2197.ᜀ().ᜂ().ᜀ();
	}

	// Token: 0x06004279 RID: 17017 RVA: 0x00358848 File Offset: 0x00357848
	public spr\u1D38 ᜆ()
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

	// Token: 0x0600427A RID: 17018 RVA: 0x0035888C File Offset: 0x0035788C
	public spr\u1943 ᜀ()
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

	// Token: 0x0600427B RID: 17019 RVA: 0x003588D0 File Offset: 0x003578D0
	public sprᴪ ᜇ()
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
		return this.ᜂ;
	}

	// Token: 0x0600427C RID: 17020 RVA: 0x00358914 File Offset: 0x00357914
	public spr\u22FF ᜁ()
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
		return this.ᜃ;
	}

	// Token: 0x0600427D RID: 17021 RVA: 0x00358958 File Offset: 0x00357958
	public spr\u2201 ᜃ()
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
		return this.ᜄ;
	}

	// Token: 0x0600427E RID: 17022 RVA: 0x0035899C File Offset: 0x0035799C
	public spr\u1D4C ᜂ()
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
		return this.ᜆ;
	}

	// Token: 0x0600427F RID: 17023 RVA: 0x003589E0 File Offset: 0x003579E0
	public sprḑ ᜅ()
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
		return this.ᜅ;
	}

	// Token: 0x06004280 RID: 17024 RVA: 0x00358A24 File Offset: 0x00357A24
	public sprẅ ᜄ()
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
		return this.ᜇ;
	}

	// Token: 0x06004281 RID: 17025 RVA: 0x00358A68 File Offset: 0x00357A68
	public void ᜀ(sprẅ A_0)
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
		this.ᜇ = A_0;
	}

	// Token: 0x06004282 RID: 17026 RVA: 0x00358AAC File Offset: 0x00357AAC
	public void ᜁ(spr\u19DF A_0)
	{
		int num = 4;
		try
		{
			for (;;)
			{
				spr\u22BE spr_u22BE = this.ᜀ(A_0);
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0086;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0086;
						default:
							if (false)
							{
							}
							goto IL_0053;
						}
						break;
					case 2:
						num2 = 0;
						continue;
					case 3:
						if (!spr_u22BE.ᜇ())
						{
							num2 = 2;
							continue;
						}
						this.ᜀ(spr_u22BE);
						num2 = 4;
						continue;
					case 4:
						goto IL_0053;
					}
					break;
					IL_0053:
					num2 = 3;
				}
			}
			IL_0086:;
		}
		catch (Exception ex)
		{
			throw new spr\u208D(PdfNamedAction.b("쒁\ue583\uef85\ue487ꪉ\uf88b\ue18d낏\ue091\ue193\uf895뢗\uea99\uee9b\uf19d잟킡얣쮥", num), ex);
		}
		if (true)
		{
		}
	}

	// Token: 0x06004283 RID: 17027
	protected abstract spr\u22BE ᜀ(spr\u19DF A_0);

	// Token: 0x06004284 RID: 17028
	protected abstract void ᜀ(spr\u22BE A_0);

	// Token: 0x06004285 RID: 17029 RVA: 0x00358B7C File Offset: 0x00357B7C
	protected void ᜀ(string A_0)
	{
		int num = 18;
		for (;;)
		{
			IL_0025:
			string text = base.GetType().FullName + A_0;
			int num2 = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_00D6;
				case 1:
					try
					{
						num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								spr\u258B.ᜈ.Add(text, A_0);
								this.ᜆ.ᜀ(string.Format(PdfNamedAction.b("\udf8f\ue291\uf193\ue495聯\uee99\uf39b\uec9d肟股\udfa3隥햧袩貫잭쎯銱\udab3\ud9b5첷骹쾻쮽낿닁ꯃ듅볇꿉\ua8cb\ue0cd", num), A_0));
								num2 = 3;
								continue;
							case 2:
								goto IL_00CD;
							case 3:
								goto IL_00C5;
							}
							if (!spr\u258B.ᜈ.ContainsKey(text))
							{
								num2 = 1;
								continue;
							}
							IL_00C5:
							num2 = 2;
						}
						IL_00CD:
						return;
					}
					finally
					{
						object obj;
						Monitor.Exit(obj);
					}
					goto IL_00D6;
				case 2:
					if (!spr\u258B.ᜈ.ContainsKey(text))
					{
						num2 = 0;
						continue;
					}
					return;
				}
				break;
				IL_00D6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0025;
				default:
				{
					if (false)
					{
					}
					object obj;
					Monitor.Enter(obj = this.ᜉ);
					num2 = 1;
					break;
				}
				}
			}
		}
	}

	// Token: 0x06004286 RID: 17030 RVA: 0x00358CB4 File Offset: 0x00357CB4
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u258B()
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
		spr\u258B.ᜈ = new Hashtable();
	}

	// Token: 0x0400306A RID: 12394
	protected spr\u1D38 ᜀ;

	// Token: 0x0400306B RID: 12395
	protected spr\u1943 ᜁ;

	// Token: 0x0400306C RID: 12396
	protected sprᴪ ᜂ;

	// Token: 0x0400306D RID: 12397
	protected spr\u22FF ᜃ;

	// Token: 0x0400306E RID: 12398
	protected spr\u2201 ᜄ;

	// Token: 0x0400306F RID: 12399
	protected sprḑ ᜅ;

	// Token: 0x04003070 RID: 12400
	protected spr\u1D4C ᜆ;

	// Token: 0x04003071 RID: 12401
	private sprẅ ᜇ;

	// Token: 0x04003072 RID: 12402
	private static Hashtable ᜈ;

	// Token: 0x04003073 RID: 12403
	private object ᜉ = new object();

	// Token: 0x02000874 RID: 2164
	// (Invoke) Token: 0x06004288 RID: 17032
	public delegate void ᜀ();
}
