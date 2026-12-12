using System;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x02000963 RID: 2403
internal class spr\u2601 : sprᲚ
{
	// Token: 0x060049BA RID: 18874 RVA: 0x003B47FC File Offset: 0x003B37FC
	public spr\u2601(sprᲚ A_0, byte[] A_1)
	{
		int num = 6;
		base..ctor(A_0, A_1);
		base.ᜁ(true);
		this.ᜂ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("\udf83", num)) };
		this.ᜁ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("\ud983", num)) };
		this.ᜁ = new StringBuilder();
	}

	// Token: 0x060049BB RID: 18875 RVA: 0x003B4880 File Offset: 0x003B3880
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

	// Token: 0x060049BC RID: 18876 RVA: 0x003B48C4 File Offset: 0x003B38C4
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
		this.ᜀ = A_0;
	}

	// Token: 0x060049BD RID: 18877 RVA: 0x003B4908 File Offset: 0x003B3908
	public override void ᜁ()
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
		this.ᜀ = null;
		this.ᜁ = new StringBuilder();
		this.ᜂ = 0;
		base.ᜁ();
	}

	// Token: 0x060049BE RID: 18878 RVA: 0x003B4964 File Offset: 0x003B3964
	protected override byte[] ᜀ(int A_0, out int A_1)
	{
		int num = 9;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0091:
			if (this.ᜂ != 0)
			{
				goto IL_00AB;
			}
			if (true)
			{
			}
			num2 = 2;
			break;
		case 1:
			goto IL_0029;
		default:
			goto IL_0029;
		}
		byte[] bytes;
		for (;;)
		{
			IL_0031:
			switch (num2)
			{
			case 0:
				if (sprᡛ.ᜀ(this.ᜄ, A_0, bytes))
				{
					num2 = 1;
					continue;
				}
				goto IL_00AB;
			case 1:
				num2 = 3;
				continue;
			case 2:
				goto IL_00A9;
			case 3:
				goto IL_0091;
			}
			goto IL_0047;
		}
		IL_00A9:
		A_1 = A_0;
		return bytes;
		IL_0029:
		if (false)
		{
		}
		IL_0047:
		A_1 = -1;
		bytes = Encoding.ASCII.GetBytes(PdfNamedAction.b("\uda86", num));
		num2 = 0;
		goto IL_0031;
		IL_00AB:
		return null;
	}

	// Token: 0x060049BF RID: 18879 RVA: 0x003B4A20 File Offset: 0x003B3A20
	protected override void ᜀ(int A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜂ--;
				num = 4;
				continue;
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
				break;
			case 2:
				goto IL_00BB;
			case 3:
				this.ᜂ++;
				num = 2;
				continue;
			case 4:
				goto IL_007A;
			case 5:
				if (true)
				{
				}
				if (this.ᜄ[A_0] == 93)
				{
					num = 0;
					continue;
				}
				goto IL_00BD;
			}
			if (this.ᜄ[A_0] == 91)
			{
				num = 3;
			}
			else
			{
				num = 5;
			}
		}
		IL_007A:
		IL_00BB:
		IL_00BD:
		this.ᜁ.Append(Encoding.ASCII.GetString(new byte[] { this.ᜄ[A_0] }));
		base.ᜀ(A_0);
	}

	// Token: 0x060049C0 RID: 18880 RVA: 0x003B4B1C File Offset: 0x003B3B1C
	protected override void ᜂ()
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
		this.ᜀ = this.ᜁ.ToString();
		base.ᜂ();
	}

	// Token: 0x0400353D RID: 13629
	private new string ᜀ;

	// Token: 0x0400353E RID: 13630
	private new StringBuilder ᜁ;

	// Token: 0x0400353F RID: 13631
	private new int ᜂ;
}
