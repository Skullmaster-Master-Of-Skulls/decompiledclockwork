using System;
using Spire.DataExport.XLS.Formula;

// Token: 0x0200012C RID: 300
internal class sprᮺ : sprạ
{
	// Token: 0x0600074C RID: 1868 RVA: 0x0004A3EC File Offset: 0x000493EC
	public spr\u2487 ᜃ()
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

	// Token: 0x0600074D RID: 1869 RVA: 0x0004A430 File Offset: 0x00049430
	public byte ᜂ()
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
		return this.ᜀ.ᜀ();
	}

	// Token: 0x0600074E RID: 1870 RVA: 0x0004A478 File Offset: 0x00049478
	public sprᮺ(FormulaTokenCode A_0)
		: base(A_0, 3, FormulaTokenType.Function)
	{
	}

	// Token: 0x0600074F RID: 1871 RVA: 0x0004A490 File Offset: 0x00049490
	public override void ᜀ(object[] A_0)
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
		this.ᜀ = spr\u2006.ᜀ().ᜀ(A_0[0] as string);
	}

	// Token: 0x06000750 RID: 1872 RVA: 0x0004A4E4 File Offset: 0x000494E4
	public override void ᜀ(byte[] A_0, int A_1)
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
		ushort num = BitConverter.ToUInt16(A_0, A_1);
		this.ᜀ = spr\u2006.ᜀ().ᜀ(num);
	}

	// Token: 0x06000751 RID: 1873 RVA: 0x0004A538 File Offset: 0x00049538
	public override byte[] ᜁ()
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
		byte[] array = base.ᜁ();
		BitConverter.GetBytes(this.ᜀ.ᜁ()).CopyTo(array, 1);
		return array;
	}

	// Token: 0x06000752 RID: 1874 RVA: 0x0004A594 File Offset: 0x00049594
	public override string ᜀ()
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
		return this.ᜀ.ᜄ().ToUpper();
	}

	// Token: 0x040005E4 RID: 1508
	private new spr\u2487 ᜀ;
}
