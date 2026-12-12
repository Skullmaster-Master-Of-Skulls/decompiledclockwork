using System;
using System.Collections;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment;

// Token: 0x02000954 RID: 2388
internal class spr\u18AF : spr᱉
{
	// Token: 0x06004932 RID: 18738 RVA: 0x003B05B8 File Offset: 0x003AF5B8
	public spr\u18AF(spr\u2206 A_0, spr\u220D A_1, sprἆ A_2)
	{
		int num = 2;
		this.ᜃ = new sprἀ();
		this.ᜄ = new sprᾡ();
		this.ᜅ = new sprᾰ();
		this.ᜆ = new sprẁ();
		this.ᜇ = new spr\u2344();
		this.ᜈ = new spr\u204D();
		this.ᜉ = PdfNamedAction.b("赿", num);
		base..ctor();
		this.ᜀ = A_0;
		this.ᜁ = A_1;
		this.ᜂ = A_2;
	}

	// Token: 0x06004933 RID: 18739 RVA: 0x003B0640 File Offset: 0x003AF640
	public spr\u2206 ᜁ()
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

	// Token: 0x06004934 RID: 18740 RVA: 0x003B0684 File Offset: 0x003AF684
	public spr\u220D ᜂ()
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

	// Token: 0x06004935 RID: 18741 RVA: 0x003B06C8 File Offset: 0x003AF6C8
	public string ᜀ()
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
		return this.ᜉ;
	}

	// Token: 0x06004936 RID: 18742 RVA: 0x003B070C File Offset: 0x003AF70C
	public void ᜀ(string A_0)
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
		this.ᜉ = A_0;
	}

	// Token: 0x06004937 RID: 18743 RVA: 0x003B0750 File Offset: 0x003AF750
	public void ᜀ(spr\u23BF A_0)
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
		this.ᜄ.ᜀ(A_0, this);
	}

	// Token: 0x06004938 RID: 18744 RVA: 0x003B0798 File Offset: 0x003AF798
	public void ᜀ(spr\u261C A_0)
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
		this.ᜃ.ᜀ(A_0, this);
	}

	// Token: 0x06004939 RID: 18745 RVA: 0x003B07E0 File Offset: 0x003AF7E0
	public void ᜀ(sprᝃ A_0)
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
		this.ᜅ.ᜀ(A_0, (RecognitionMode)this.ᜂ.ᜀ().ᜀ(), this);
	}

	// Token: 0x0600493A RID: 18746 RVA: 0x003B0838 File Offset: 0x003AF838
	public void ᜀ(sprᢂ A_0)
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
		this.ᜆ.ᜀ(A_0, (RecognitionMode)this.ᜂ.ᜀ().ᜀ(), this);
	}

	// Token: 0x0600493B RID: 18747 RVA: 0x003B0890 File Offset: 0x003AF890
	public void ᜀ(spr\u249C A_0)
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
		this.ᜇ.ᜀ(A_0, this);
	}

	// Token: 0x0600493C RID: 18748 RVA: 0x003B08D8 File Offset: 0x003AF8D8
	public void ᜀ(sprẟ A_0)
	{
		for (;;)
		{
			IEnumerator enumerator = A_0.ᜀ().GetEnumerator();
			try
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0073;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						sprᢂ sprᢂ = (sprᢂ)enumerator.Current;
						sprᢂ.ᜀ(this);
						num = 3;
						continue;
					}
					case 4:
						num = 0;
						continue;
					}
					IL_0051:
					num = 2;
					continue;
					goto IL_0051;
				}
				IL_0073:;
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
							goto IL_00B5;
						case 2:
							goto IL_00B3;
						}
						break;
					}
				}
				IL_00B3:
				IL_00B5:;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_00CC;
			}
		}
		IL_00CC:
		if (true)
		{
		}
		if (false)
		{
		}
	}

	// Token: 0x0600493D RID: 18749 RVA: 0x003B09DC File Offset: 0x003AF9DC
	public void ᜀ(sprម A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜈ.ᜀ(A_0, this);
	}

	// Token: 0x040034EA RID: 13546
	private spr\u2206 ᜀ;

	// Token: 0x040034EB RID: 13547
	private spr\u220D ᜁ;

	// Token: 0x040034EC RID: 13548
	private sprἆ ᜂ;

	// Token: 0x040034ED RID: 13549
	private readonly sprἀ ᜃ;

	// Token: 0x040034EE RID: 13550
	private readonly sprᾡ ᜄ;

	// Token: 0x040034EF RID: 13551
	internal readonly sprᾰ ᜅ;

	// Token: 0x040034F0 RID: 13552
	private readonly sprẁ ᜆ;

	// Token: 0x040034F1 RID: 13553
	private readonly spr\u2344 ᜇ;

	// Token: 0x040034F2 RID: 13554
	private readonly spr\u204D ᜈ;

	// Token: 0x040034F3 RID: 13555
	private string ᜉ;
}
