using System;
using System.IO;
using System.Text;
using Spire.Pdf;
using Spire.Pdf.Actions;

// Token: 0x0200090D RID: 2317
internal class spr\u256B : spr\u24E7, IDisposable
{
	// Token: 0x06004786 RID: 18310 RVA: 0x0038EE74 File Offset: 0x0038DE74
	private Stream ᜀ()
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
		return this.ᜂ();
	}

	// Token: 0x06004787 RID: 18311 RVA: 0x0038EEB8 File Offset: 0x0038DEB8
	internal spr\u256B(Stream A_0)
	{
		int num = 6;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uf783\uf285慎\uef89\ued8b\ue38d", num));
		}
		if (!A_0.CanWrite)
		{
			throw new ArgumentException(PdfNamedAction.b("\ue783\ue785\ue687ꪉ\ue28b\ue18d\ue48f늑\ue393\ue495\uf197\uee99鍊뺝풟춡蒣튥삧쾩貫\uddad삯ힱힳ\udfb5\udeb7펹\ud9bb\udabd\ue0bf뇁냃듅귇ꯉꇋ", num), PdfNamedAction.b("\uf783\uf285慎\uef89\ued8b\ue38d", num));
		}
		this.ᜀ = A_0;
		if (A_0.CanRead)
		{
			if (A_0.CanSeek)
			{
				return;
			}
		}
		this.ᜂ = true;
	}

	// Token: 0x06004788 RID: 18312 RVA: 0x0038EF40 File Offset: 0x0038DF40
	public void ᜃ()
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
		this.ᜁ();
	}

	// Token: 0x06004789 RID: 18313 RVA: 0x0038EF84 File Offset: 0x0038DF84
	internal void ᜁ()
	{
		for (;;)
		{
			IL_0000:
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜀ.Flush();
					this.ᜀ = null;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 2:
					return;
				}
				if (this.ᜀ == null)
				{
					return;
				}
				num = 0;
			}
		}
	}

	// Token: 0x0600478A RID: 18314 RVA: 0x0038F00C File Offset: 0x0038E00C
	public PdfDocumentBase ᜆ()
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

	// Token: 0x0600478B RID: 18315 RVA: 0x0038F050 File Offset: 0x0038E050
	public void ᜀ(PdfDocumentBase A_0)
	{
		int num = 8;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (A_0 != null)
			{
				this.ᜁ = A_0;
				return;
			}
			if (true)
			{
			}
			break;
		}
		throw new ArgumentNullException(PdfNamedAction.b("슅\ue787\ue989曆\ue38d\uf58fﲑ\ue093", num));
	}

	// Token: 0x0600478C RID: 18316 RVA: 0x0038F0B4 File Offset: 0x0038E0B4
	public long ᜄ()
	{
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
			if (!this.ᜂ)
			{
				return this.ᜀ.Position;
			}
			break;
		}
		return this.ᜃ;
	}

	// Token: 0x0600478D RID: 18317 RVA: 0x0038F10C File Offset: 0x0038E10C
	public void ᜁ(long A_0)
	{
		int num = 13;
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
			if (A_0 >= 0L)
			{
				this.ᜀ.Position = A_0;
				return;
			}
			break;
		}
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\udb8a\ue28cﲎ\uf890\ue792ﲔ\uf896\uf798", num), PdfNamedAction.b("\udf8a\ue58c\uea8e놐\ue092\ue194\ue596ﲘ漢\uf09c뾞토첢횤캦\udda8슪슬솮醰킲풴\ud9b6馸햺튼쮾\ue1c0ꇂꃄ\ue7c6ꗈ껊뻌볎\uf1d0\ua7d2뷔닖럘ﯚꟜ뫞鏠賢쯤", num));
	}

	// Token: 0x0600478E RID: 18318 RVA: 0x0038F188 File Offset: 0x0038E188
	public long ᜅ()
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
			if (!this.ᜂ)
			{
				return this.ᜀ.Length;
			}
			if (true)
			{
			}
			break;
		}
		return this.ᜄ;
	}

	// Token: 0x0600478F RID: 18319 RVA: 0x0038F1E0 File Offset: 0x0038E1E0
	public void ᜀ(spr\u23E2 A_0)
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
		A_0.ᜀ(this);
	}

	// Token: 0x06004790 RID: 18320 RVA: 0x0038F224 File Offset: 0x0038E224
	public void ᜀ(long A_0)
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
		spr\u22BC spr_u22BC = new spr\u22BC(A_0);
		spr_u22BC.ᜀ(this);
	}

	// Token: 0x06004791 RID: 18321 RVA: 0x0038F270 File Offset: 0x0038E270
	public void ᜀ(float A_0)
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
		spr\u22BC spr_u22BC = new spr\u22BC(A_0);
		spr_u22BC.ᜀ(this);
	}

	// Token: 0x06004792 RID: 18322 RVA: 0x0038F2BC File Offset: 0x0038E2BC
	public void ᜀ(string A_0)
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
		byte[] bytes = Encoding.UTF8.GetBytes(A_0);
		this.ᜀ(bytes);
	}

	// Token: 0x06004793 RID: 18323 RVA: 0x0038F30C File Offset: 0x0038E30C
	public void ᜀ(char[] A_0)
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
		byte[] bytes = Encoding.UTF8.GetBytes(A_0);
		this.ᜀ(bytes);
	}

	// Token: 0x06004794 RID: 18324 RVA: 0x0038F35C File Offset: 0x0038E35C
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
		Stream stream = this.ᜂ();
		int num = A_0.Length;
		this.ᜄ += (long)num;
		this.ᜃ += (long)num;
		stream.Write(A_0, 0, num);
	}

	// Token: 0x06004795 RID: 18325 RVA: 0x0038F3CC File Offset: 0x0038E3CC
	internal Stream ᜂ()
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

	// Token: 0x04003311 RID: 13073
	private Stream ᜀ;

	// Token: 0x04003312 RID: 13074
	private PdfDocumentBase ᜁ;

	// Token: 0x04003313 RID: 13075
	private bool ᜂ;

	// Token: 0x04003314 RID: 13076
	private long ᜃ;

	// Token: 0x04003315 RID: 13077
	private long ᜄ;
}
