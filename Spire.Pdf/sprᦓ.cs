using System;
using System.Collections;
using System.IO;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Security;

// Token: 0x02000737 RID: 1847
internal class sprᦓ : sprᩏ
{
	// Token: 0x060036F3 RID: 14067 RVA: 0x002C5F14 File Offset: 0x002C4F14
	internal int ᜂ()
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
		return this.ᜀ.get_Count();
	}

	// Token: 0x060036F4 RID: 14068 RVA: 0x002C5F5C File Offset: 0x002C4F5C
	internal sprᦓ(PdfDocumentBase A_0)
	{
		int num = 14;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\ue88b\ue18d\uf38f\ue791煉\uf395\uf697\uee99", num));
		}
		this.ᜄ = A_0;
		this.ᜁ = new MemoryStream(1000);
		this.ᜃ = new spr\u256B(this.ᜁ);
		this.ᜃ.ᜀ(this.ᜄ);
		this.ᜀ = new sprᯝ(16);
	}

	// Token: 0x060036F5 RID: 14069 RVA: 0x002C5FD8 File Offset: 0x002C4FD8
	public void ᜀ(spr\u23E2 A_0, spr\u1A7C A_1)
	{
		int num = 15;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		long num2 = this.ᜃ.ᜀ();
		this.ᜀ.ᜀ(num2, A_1.ᜀ);
		PdfSecurity security = this.ᜄ.Security;
		bool flag = security.Enabled;
		security.Enabled = false;
		A_0.ᜀ(this.ᜃ);
		security.Enabled = flag;
		this.ᜃ.ᜀ(PdfNamedAction.b("肌薎", num));
	}

	// Token: 0x060036F6 RID: 14070 RVA: 0x002C608C File Offset: 0x002C508C
	public int ᜀ(long A_0)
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
		return this.ᜀ.ᜂ(A_0);
	}

	// Token: 0x060036F7 RID: 14071 RVA: 0x002C60D8 File Offset: 0x002C50D8
	public override void ᜀ(spr\u24E7 A_0)
	{
		int num = 5;
		MemoryStream memoryStream = new MemoryStream((int)this.ᜁ.Length + 100);
		try
		{
			StreamWriter streamWriter = (this.ᜂ = new StreamWriter(memoryStream));
			try
			{
				this.ᜀ();
				this.ᜂ.Flush();
				base.ᜀ(PdfNamedAction.b("얂\uec84\uf586愈ﾊ", num), new spr\u22BC(this.ᜂ.BaseStream.Position));
				this.ᜁ();
				this.ᜂ.Flush();
				base.ᜁ(memoryStream.ToArray());
			}
			finally
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						((IDisposable)streamWriter).Dispose();
						num2 = 2;
						continue;
					case 2:
						goto IL_00C2;
					}
					if (streamWriter == null)
					{
						break;
					}
					num2 = 0;
				}
				IL_00C2:;
			}
		}
		finally
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						((IDisposable)memoryStream).Dispose();
						num2 = 2;
						continue;
					}
					break;
				case 2:
					goto IL_011A;
				}
				if (memoryStream == null)
				{
					break;
				}
				num2 = 0;
			}
			IL_011A:;
		}
		if (true)
		{
		}
		base.ᜀ(PdfNamedAction.b("춂", num), new spr\u22BC(this.ᜀ.get_Count()));
		base.ᜀ(PdfNamedAction.b("힂ﲄ\uf786\uec88", num), new spr\u2017(PdfNamedAction.b("첂\ue784\ued86\uda88ﾊ\ue08c", num)));
		base.ᜀ(A_0);
	}

	// Token: 0x060036F8 RID: 14072 RVA: 0x002C6284 File Offset: 0x002C5284
	private void ᜁ()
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
		byte[] array = this.ᜁ.ToArray();
		this.ᜂ.BaseStream.Write(array, 0, array.Length);
	}

	// Token: 0x060036F9 RID: 14073 RVA: 0x002C62E0 File Offset: 0x002C52E0
	private void ᜀ()
	{
		int num = 4;
		IEnumerator enumerator = this.ᜀ.ᜋ().GetEnumerator();
		try
		{
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00BD;
				case 1:
					goto IL_00EB;
				case 2:
					num2 = 1;
					continue;
				case 4:
				{
					if (!enumerator.MoveNext())
					{
						num2 = 2;
						continue;
					}
					long num3 = (long)enumerator.Current;
					this.ᜂ.Write(this.ᜀ.ᜅ(num3));
					this.ᜂ.Write(PdfNamedAction.b("ꊁ", num));
					this.ᜂ.Write(num3);
					this.ᜂ.Write(PdfNamedAction.b("辁躃", num));
					num2 = 0;
					continue;
				}
				}
				goto IL_0040;
				IL_00BD:
				num2 = 4;
				continue;
				IL_0040:
				if (true)
				{
				}
				goto IL_00BD;
			}
			IL_00EB:;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable = enumerator as IDisposable;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0147;
					case 1:
						if (disposable != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_0149;
					case 2:
						disposable.Dispose();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0147;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_0147:
			IL_0149:;
		}
	}

	// Token: 0x040029AD RID: 10669
	private new sprᯝ ᜀ;

	// Token: 0x040029AE RID: 10670
	private new MemoryStream ᜁ;

	// Token: 0x040029AF RID: 10671
	private new StreamWriter ᜂ;

	// Token: 0x040029B0 RID: 10672
	private spr\u24E7 ᜃ;

	// Token: 0x040029B1 RID: 10673
	private new PdfDocumentBase ᜄ;

	// Token: 0x02000738 RID: 1848
	private new class ᜀ
	{
		// Token: 0x060036FA RID: 14074 RVA: 0x002C6454 File Offset: 0x002C5454
		internal ᜀ(spr\u23E2 A_0)
		{
			this.ᜀ = A_0;
			this.ᜁ = 0;
		}

		// Token: 0x040029B2 RID: 10674
		internal spr\u23E2 ᜀ;

		// Token: 0x040029B3 RID: 10675
		internal int ᜁ;
	}
}
