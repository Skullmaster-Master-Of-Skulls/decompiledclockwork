using System;
using System.Collections;
using Spire.Pdf.Actions;

// Token: 0x02000907 RID: 2311
internal class sprឬ
{
	// Token: 0x06004744 RID: 18244 RVA: 0x0038A4F4 File Offset: 0x003894F4
	public sprឬ(byte[] A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06004745 RID: 18245 RVA: 0x0038A524 File Offset: 0x00389524
	public Hashtable ᜀ()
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

	// Token: 0x06004746 RID: 18246 RVA: 0x0038A568 File Offset: 0x00389568
	public bool ᜂ()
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
		return this.ᜃ >= this.ᜀ.Length;
	}

	// Token: 0x06004747 RID: 18247 RVA: 0x0038A5B8 File Offset: 0x003895B8
	public byte ᜁ()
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
			if (this.ᜃ < this.ᜀ.Length)
			{
				return this.ᜀ[this.ᜃ++];
			}
			break;
		}
		if (true)
		{
		}
		throw new InvalidOperationException(PdfNamedAction.b("쾅\ue687ﲉ\ued8b\ue28d憐\uf691뒓햕\ude97\udc99벛\uda9d\ue99f\ue1a1\uf0a3蚥첧쮩\ud8ab쾭麯", num));
	}

	// Token: 0x06004748 RID: 18248 RVA: 0x0038A63C File Offset: 0x0038963C
	public void ᜀ(int A_0)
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
		this.ᜂ.Add(A_0);
	}

	// Token: 0x06004749 RID: 18249 RVA: 0x0038A68C File Offset: 0x0038968C
	public void ᜀ(double A_0)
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
		this.ᜂ.Add(A_0);
	}

	// Token: 0x0600474A RID: 18250 RVA: 0x0038A6DC File Offset: 0x003896DC
	public void ᜁ(int A_0)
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
		this.ᜁ.Add(A_0, this.ᜂ);
		this.ᜂ = new ArrayList();
	}

	// Token: 0x040032FD RID: 13053
	private readonly byte[] ᜀ;

	// Token: 0x040032FE RID: 13054
	private readonly Hashtable ᜁ = new Hashtable();

	// Token: 0x040032FF RID: 13055
	private ArrayList ᜂ = new ArrayList();

	// Token: 0x04003300 RID: 13056
	private int ᜃ;
}
