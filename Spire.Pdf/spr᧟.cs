using System;
using System.Collections;
using System.Reflection;

// Token: 0x020009CD RID: 2509
[DefaultMember("Item")]
internal class spr\u19DF
{
	// Token: 0x06004D3F RID: 19775 RVA: 0x003EBBC0 File Offset: 0x003EABC0
	public spr\u19DF()
	{
	}

	// Token: 0x06004D40 RID: 19776 RVA: 0x003EBBEC File Offset: 0x003EABEC
	public spr\u19DF(byte[] A_0)
	{
		this.ᜀ(A_0);
	}

	// Token: 0x06004D41 RID: 19777 RVA: 0x003EBC20 File Offset: 0x003EAC20
	public spr\u19DF(byte[] A_0, int A_1, int A_2)
	{
		this.ᜀ(A_0, A_1, A_2);
	}

	// Token: 0x06004D42 RID: 19778 RVA: 0x003EBC58 File Offset: 0x003EAC58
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
		this.ᜀ(A_0, 0, A_0.Length);
	}

	// Token: 0x06004D43 RID: 19779 RVA: 0x003EBCA0 File Offset: 0x003EACA0
	public void ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_007F;
			case 2:
				for (;;)
				{
					this.ᜁ++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00A5;
					}
				}
				IL_00A5:
				if (false)
				{
				}
				num = 3;
				continue;
			case 3:
				goto IL_00B6;
			}
			if (this.ᜁ < this.ᜂ)
			{
				if (true)
				{
				}
				num = 2;
			}
			else
			{
				this.ᜁ++;
				this.ᜂ++;
				this.ᜀ.Add(new spr\u19DF.ᜀ());
				num = 0;
			}
		}
		IL_007F:
		IL_00B6:
		this.ᜀ().ᜀ = A_0;
		this.ᜀ().ᜁ = A_1;
		this.ᜀ().ᜂ = A_2;
	}

	// Token: 0x06004D44 RID: 19780 RVA: 0x003EBD8C File Offset: 0x003EAD8C
	public void ᜁ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return;
			case 2:
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0045;
					}
				}
				IL_0045:
				if (false)
				{
				}
				this.ᜁ--;
				if (true)
				{
				}
				num = 1;
				continue;
			}
			if (this.ᜁ <= 0)
			{
				break;
			}
			num = 2;
		}
	}

	// Token: 0x06004D45 RID: 19781 RVA: 0x003EBE10 File Offset: 0x003EAE10
	private spr\u19DF.ᜀ ᜀ()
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
		return (spr\u19DF.ᜀ)this.ᜀ[this.ᜁ];
	}

	// Token: 0x06004D46 RID: 19782 RVA: 0x003EBE64 File Offset: 0x003EAE64
	public long ᜂ()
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
		spr\u19DF.ᜀ ᜀ = (spr\u19DF.ᜀ)this.ᜀ[this.ᜁ];
		return (long)ᜀ.ᜂ;
	}

	// Token: 0x06004D47 RID: 19783 RVA: 0x003EBEC0 File Offset: 0x003EAEC0
	public byte ᜀ(int A_0)
	{
		if (A_0 < this.ᜀ().ᜂ)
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
				return this.ᜀ().ᜀ[this.ᜀ().ᜁ + A_0];
			}
		}
		if (true)
		{
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06004D48 RID: 19784 RVA: 0x003EBF2C File Offset: 0x003EAF2C
	public void ᜀ(int A_0, byte A_1)
	{
		if (A_0 < this.ᜀ().ᜂ)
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
				this.ᜀ().ᜀ[this.ᜀ().ᜁ + A_0] = A_1;
				return;
			}
		}
		if (true)
		{
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x04003812 RID: 14354
	private ArrayList ᜀ = new ArrayList();

	// Token: 0x04003813 RID: 14355
	private int ᜁ = -1;

	// Token: 0x04003814 RID: 14356
	private int ᜂ = -1;

	// Token: 0x020009CE RID: 2510
	private class ᜀ
	{
		// Token: 0x04003815 RID: 14357
		public byte[] ᜀ;

		// Token: 0x04003816 RID: 14358
		public int ᜁ;

		// Token: 0x04003817 RID: 14359
		public int ᜂ;
	}
}
