using System;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x02000665 RID: 1637
internal class spr\u24E9 : sprᲚ
{
	// Token: 0x06002F44 RID: 12100 RVA: 0x00250208 File Offset: 0x0024F208
	public spr\u24E9(sprᲚ A_0, byte[] A_1)
	{
		int num = 12;
		base..ctor(A_0, A_1);
		base.ᜁ(true);
		this.ᜂ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("ꊉ", num)) };
		this.ᜁ = new byte[0][];
		this.ᜁ = new StringBuilder();
	}

	// Token: 0x06002F45 RID: 12101 RVA: 0x00250270 File Offset: 0x0024F270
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

	// Token: 0x06002F46 RID: 12102 RVA: 0x002502B4 File Offset: 0x0024F2B4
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

	// Token: 0x06002F47 RID: 12103 RVA: 0x002502F8 File Offset: 0x0024F2F8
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
		this.ᜂ = 0;
		this.ᜁ = new StringBuilder();
		base.ᜁ();
	}

	// Token: 0x06002F48 RID: 12104 RVA: 0x00250354 File Offset: 0x0024F354
	protected override byte[] ᜀ(int A_0, out int A_1)
	{
		int num = 4;
		byte[] bytes;
		for (;;)
		{
			A_1 = -1;
			bytes = Encoding.ASCII.GetBytes(PdfNamedAction.b("ꮁ", num));
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 3;
					continue;
				case 1:
					if (sprᡛ.ᜀ(this.ᜄ, A_0, bytes))
					{
						num2 = 0;
						continue;
					}
					goto IL_00B1;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_0074;
					}
					break;
				case 3:
					if (this.ᜂ == 0)
					{
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					goto IL_00B1;
				}
				break;
			}
		}
		IL_0074:
		if (false)
		{
		}
		A_1 = A_0;
		return bytes;
		IL_00B1:
		return null;
	}

	// Token: 0x06002F49 RID: 12105 RVA: 0x00250414 File Offset: 0x0024F414
	protected override void ᜀ(int A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_00BE;
				case 2:
					if (true)
					{
					}
					if (this.ᜄ[A_0] == 41)
					{
						num = 3;
						continue;
					}
					goto IL_00C0;
				case 3:
					this.ᜂ--;
					num = 5;
					continue;
				case 4:
					this.ᜂ++;
					num = 1;
					continue;
				case 5:
					goto IL_005E;
				}
				if (this.ᜄ[A_0] == 40)
				{
					num = 4;
				}
				else
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						num = 2;
						break;
					}
				}
			}
		}
		IL_005E:
		IL_00BE:
		IL_00C0:
		this.ᜁ.Append(Encoding.ASCII.GetString(new byte[] { this.ᜄ[A_0] }));
		base.ᜀ(A_0);
	}

	// Token: 0x06002F4A RID: 12106 RVA: 0x00250514 File Offset: 0x0024F514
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

	// Token: 0x040026E8 RID: 9960
	private new string ᜀ;

	// Token: 0x040026E9 RID: 9961
	private new StringBuilder ᜁ;

	// Token: 0x040026EA RID: 9962
	private new int ᜂ;
}
