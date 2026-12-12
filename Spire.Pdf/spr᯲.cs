using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020003CE RID: 974
internal class spr\u1BF2 : sprℓ
{
	// Token: 0x06001697 RID: 5783 RVA: 0x00115140 File Offset: 0x00114140
	public spr\u1BF2(string A_0)
	{
		int num = 6;
		this.ᜀ = string.Empty;
		this.ᜁ = string.Empty;
		this.ᜂ = string.Empty;
		this.ᜄ = new sprῧ();
		this.ᜅ = new sprᩏ();
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\ue283\uef85\ue487\uef89슋\uef8dﶏ\uf791", num));
		}
		this.ᜅ();
		this.ᜂ(A_0);
		this.ᜃ(A_0);
	}

	// Token: 0x06001698 RID: 5784 RVA: 0x001151C0 File Offset: 0x001141C0
	public spr\u1BF2(string A_0, byte[] A_1)
	{
		int num = 7;
		this..ctor(A_0);
		if (A_1 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\ue184\ue686ﶈ\uea8a", num));
		}
		this.ᜀ(A_1);
	}

	// Token: 0x06001699 RID: 5785 RVA: 0x00115200 File Offset: 0x00114200
	public spr\u1BF2(string A_0, Stream A_1)
	{
		int num = 17;
		this..ctor(A_0);
		if (A_1 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("ﲎ\ue590\ue192\uf094\uf696\uf498", num));
		}
		int i = (int)A_1.Length;
		int num2 = 0;
		this.ᜃ = new byte[A_1.Length];
		while (i > 0)
		{
			int num3 = A_1.Read(this.ᜃ, num2, i);
			num2 += num3;
			i -= num3;
		}
	}

	// Token: 0x0600169A RID: 5786 RVA: 0x00115278 File Offset: 0x00114278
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
		return this.ᜀ;
	}

	// Token: 0x0600169B RID: 5787 RVA: 0x001152BC File Offset: 0x001142BC
	public void ᜂ(string A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					break;
				}
				this.ᜀ = this.ᜀ(A_0);
				num = 0;
				continue;
			}
			if (true)
			{
			}
			if (!(this.ᜀ != A_0))
			{
				break;
			}
			num = 1;
		}
	}

	// Token: 0x0600169C RID: 5788 RVA: 0x00115344 File Offset: 0x00114344
	internal string ᜁ()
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
		return this.ᜁ;
	}

	// Token: 0x0600169D RID: 5789 RVA: 0x00115388 File Offset: 0x00114388
	internal void ᜃ(string A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					break;
				}
				this.ᜁ = A_0;
				if (true)
				{
				}
				num = 0;
				continue;
			}
			if (!(this.ᜁ != A_0))
			{
				break;
			}
			num = 2;
		}
	}

	// Token: 0x0600169E RID: 5790 RVA: 0x00115408 File Offset: 0x00114408
	public byte[] ᜃ()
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
		return this.ᜃ;
	}

	// Token: 0x0600169F RID: 5791 RVA: 0x0011544C File Offset: 0x0011444C
	public void ᜀ(byte[] A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x060016A0 RID: 5792 RVA: 0x00115490 File Offset: 0x00114490
	public string ᜇ()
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

	// Token: 0x060016A1 RID: 5793 RVA: 0x001154D4 File Offset: 0x001144D4
	public void ᜁ(string A_0)
	{
		int num = 6;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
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
					break;
				}
				this.ᜂ = A_0;
				this.ᜅ.ᜀ(PdfNamedAction.b("힃\uf385\uea87ﺉ\uf58bﺍ\uf58f", num), this.ᜂ, true);
				num2 = 1;
				continue;
			case 1:
				return;
			}
			if (!(this.ᜂ != A_0))
			{
				break;
			}
			num2 = 0;
		}
	}

	// Token: 0x060016A2 RID: 5794 RVA: 0x00115580 File Offset: 0x00114580
	internal sprῧ ᜂ()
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

	// Token: 0x060016A3 RID: 5795 RVA: 0x001155C4 File Offset: 0x001145C4
	protected void ᜅ()
	{
		int num = 12;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		this.ᜅ.ᜁ(PdfNamedAction.b("\ude89\uf58bﺍ\uf58f", num), new spr\u2017(PdfNamedAction.b("쾉\ue18b\uec8d\uf58f\uf691\uf093\uf395ﲗ\udc99\uf59b\uf29d얟", num)));
		this.ᜅ.ᜀ(PdfNamedAction.b("\uda89\ued8bﲍ\uf18fﾑ\ue793", num), this.ᜄ);
		this.ᜅ.ᜁ(new sprỨ(this.ᜀ));
	}

	// Token: 0x060016A4 RID: 5796 RVA: 0x0011566C File Offset: 0x0011466C
	protected void ᜄ()
	{
		int num = 1;
		for (;;)
		{
			FileStream fileStream;
			switch (num)
			{
			case 0:
				try
				{
					this.ᜃ = sprᩏ.ᜁ(fileStream);
					goto IL_00C2;
				}
				finally
				{
					num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							((IDisposable)fileStream).Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_009A;
						}
						if (fileStream == null)
						{
							break;
						}
						num = 0;
					}
					IL_009A:;
				}
				goto IL_009D;
			case 1:
				if (true)
				{
				}
				break;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009D;
				default:
					if (false)
					{
					}
					goto IL_009D;
				}
				break;
			}
			if (this.ᜃ == null)
			{
				num = 2;
				continue;
			}
			break;
			IL_009D:
			fileStream = new FileStream(this.ᜁ, FileMode.Open, FileAccess.Read);
			num = 0;
		}
		IL_00C2:
		this.ᜅ.ᜋ();
		this.ᜅ.ᜆ().Write(this.ᜃ, 0, this.ᜃ.Length);
		this.ᜄ.ᜀ(this.ᜃ.Length);
	}

	// Token: 0x060016A5 RID: 5797 RVA: 0x00115788 File Offset: 0x00114788
	private void ᜀ(object A_0, spr\u2353 A_1)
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
		this.ᜄ();
	}

	// Token: 0x060016A6 RID: 5798 RVA: 0x001157CC File Offset: 0x001147CC
	private string ᜀ(string A_0)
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
		char[] array = new char[] { '\\', '/' };
		string[] array2 = A_0.Split(array);
		return array2[array2.Length - 1];
	}

	// Token: 0x060016A7 RID: 5799 RVA: 0x0011582C File Offset: 0x0011482C
	spr\u23E2 sprℓ.ᜆ()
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

	// Token: 0x0400170C RID: 5900
	private string ᜀ;

	// Token: 0x0400170D RID: 5901
	private string ᜁ;

	// Token: 0x0400170E RID: 5902
	private string ᜂ;

	// Token: 0x0400170F RID: 5903
	private byte[] ᜃ;

	// Token: 0x04001710 RID: 5904
	private sprῧ ᜄ;

	// Token: 0x04001711 RID: 5905
	private sprᩏ ᜅ;
}
