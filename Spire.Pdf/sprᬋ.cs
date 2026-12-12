using System;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x02000AC1 RID: 2753
internal class sprᬋ : sprᲚ
{
	// Token: 0x06005619 RID: 22041 RVA: 0x00452758 File Offset: 0x00451758
	public sprᬋ(sprᲚ A_0, byte[] A_1)
	{
		int num = 10;
		base..ctor(A_0, A_1);
		this.ᜂ = new byte[0][];
		this.ᜁ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("ꢇ", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("\uf387", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("펇", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("薇", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("芇", num))
		};
		this.ᜁ = new StringBuilder();
	}

	// Token: 0x0600561A RID: 22042 RVA: 0x00452824 File Offset: 0x00451824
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

	// Token: 0x0600561B RID: 22043 RVA: 0x00452868 File Offset: 0x00451868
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

	// Token: 0x0600561C RID: 22044 RVA: 0x004528AC File Offset: 0x004518AC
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
		base.ᜁ();
	}

	// Token: 0x0600561D RID: 22045 RVA: 0x00452900 File Offset: 0x00451900
	protected override bool ᜀ(int A_0, out byte[] A_1, out int A_2)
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
		A_2 = A_0;
		A_1 = new byte[0];
		return true;
	}

	// Token: 0x0600561E RID: 22046 RVA: 0x00452948 File Offset: 0x00451948
	protected override byte[] ᜀ(int A_0, out int A_1)
	{
		int num = 14;
		byte[] array;
		for (;;)
		{
			array = base.ᜀ(A_0, out A_1);
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 3;
					continue;
				case 1:
					return array;
				case 2:
					if (true)
					{
					}
					num2 = 5;
					continue;
				case 3:
					if (this.ᜄ[A_1] != Encoding.ASCII.GetBytes(PdfNamedAction.b("膋", num))[0])
					{
						num2 = 2;
						continue;
					}
					return array;
				case 4:
					if (this.ᜄ[A_1] != Encoding.ASCII.GetBytes(PdfNamedAction.b("겋", num))[0])
					{
						num2 = 0;
						continue;
					}
					return array;
				case 5:
					goto IL_007D;
				case 6:
					A_1 = A_0 - 1;
					num2 = 1;
					continue;
				case 7:
					num2 = 4;
					continue;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007D;
					default:
						if (false)
						{
						}
						if (array != null)
						{
							num2 = 7;
							continue;
						}
						return array;
					}
					break;
				}
				break;
				IL_007D:
				if (this.ᜄ[A_1] == Encoding.ASCII.GetBytes(PdfNamedAction.b("蚋", num))[0])
				{
					return array;
				}
				num2 = 6;
			}
		}
		return array;
	}

	// Token: 0x0600561F RID: 22047 RVA: 0x00452AB0 File Offset: 0x00451AB0
	protected override void ᜀ(int A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_004A:
			if (this.ᜄ[A_0] == 32)
			{
				goto IL_0093;
			}
			num = 1;
			break;
		default:
			if (false)
			{
			}
			num = 0;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_002E;
			case 1:
				this.ᜁ.Append(Encoding.ASCII.GetString(new byte[] { this.ᜄ[A_0] }));
				num = 2;
				continue;
			case 2:
				goto IL_0091;
			}
			goto IL_004A;
		}
		IL_002E:
		if (true)
		{
		}
		goto IL_004A;
		IL_0091:
		IL_0093:
		base.ᜀ(A_0);
	}

	// Token: 0x06005620 RID: 22048 RVA: 0x00452B58 File Offset: 0x00451B58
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
		base.ᜀ(false);
		base.ᜂ();
	}

	// Token: 0x04003D5F RID: 15711
	private new string ᜀ;

	// Token: 0x04003D60 RID: 15712
	private new StringBuilder ᜁ;
}
