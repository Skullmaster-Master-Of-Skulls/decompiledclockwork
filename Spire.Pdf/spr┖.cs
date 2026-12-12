using System;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x020003D1 RID: 977
internal class spr\u2516
{
	// Token: 0x06001707 RID: 5895 RVA: 0x00116DBC File Offset: 0x00115DBC
	public byte[] ᜀ()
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

	// Token: 0x06001708 RID: 5896 RVA: 0x00116E00 File Offset: 0x00115E00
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
		return this.ᜆ;
	}

	// Token: 0x06001709 RID: 5897 RVA: 0x00116E44 File Offset: 0x00115E44
	public spr\u2516(int A_0)
	{
		int num = 16;
		this.ᜄ = Encoding.GetEncoding(PdfNamedAction.b("轢憐ﲑ\uf093秊\uef97\ue999놛꾝銟鞡隣", num));
		base..ctor();
		this.ᜅ = new byte[A_0];
	}

	// Token: 0x0600170A RID: 5898 RVA: 0x00116E88 File Offset: 0x00115E88
	public void ᜀ(short A_0)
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
		byte[] bytes = BitConverter.GetBytes(A_0);
		Array.Reverse(bytes);
		this.ᜀ(bytes);
	}

	// Token: 0x0600170B RID: 5899 RVA: 0x00116ED8 File Offset: 0x00115ED8
	public void ᜀ(ushort A_0)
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
		byte[] bytes = BitConverter.GetBytes(A_0);
		Array.Reverse(bytes);
		this.ᜀ(bytes);
	}

	// Token: 0x0600170C RID: 5900 RVA: 0x00116F28 File Offset: 0x00115F28
	public void ᜀ(int A_0)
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
		byte[] bytes = BitConverter.GetBytes(A_0);
		Array.Reverse(bytes);
		this.ᜀ(bytes);
	}

	// Token: 0x0600170D RID: 5901 RVA: 0x00116F78 File Offset: 0x00115F78
	public void ᜀ(uint A_0)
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
		byte[] bytes = BitConverter.GetBytes(A_0);
		Array.Reverse(bytes);
		this.ᜀ(bytes);
	}

	// Token: 0x0600170E RID: 5902 RVA: 0x00116FC8 File Offset: 0x00115FC8
	public void ᜀ(string A_0)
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
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("ﶊ\uec8c\ue38e\ue490\uf692", num));
			}
			break;
		}
		byte[] bytes = this.ᜄ.GetBytes(A_0);
		this.ᜀ(bytes);
	}

	// Token: 0x0600170F RID: 5903 RVA: 0x0011703C File Offset: 0x0011603C
	public void ᜁ(byte[] A_0)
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
		this.ᜀ(A_0);
	}

	// Token: 0x06001710 RID: 5904 RVA: 0x00117080 File Offset: 0x00116080
	private void ᜀ(byte[] A_0)
	{
		int num = 8;
		if (A_0 == null)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue485ﶇ\uec89\uea8b", num));
			}
		}
		Array.Copy(A_0, 0, this.ᜅ, this.ᜆ, A_0.Length);
		this.ᜆ += A_0.Length;
	}

	// Token: 0x04001721 RID: 5921
	internal const int ᜀ = 4;

	// Token: 0x04001722 RID: 5922
	internal const int ᜁ = 2;

	// Token: 0x04001723 RID: 5923
	internal const int ᜂ = 8;

	// Token: 0x04001724 RID: 5924
	private const float ᜃ = 16384f;

	// Token: 0x04001725 RID: 5925
	private readonly Encoding ᜄ;

	// Token: 0x04001726 RID: 5926
	private byte[] ᜅ;

	// Token: 0x04001727 RID: 5927
	private int ᜆ;
}
