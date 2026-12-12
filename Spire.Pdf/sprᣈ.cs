using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020005C1 RID: 1473
internal class sprᣈ : sprᲾ
{
	// Token: 0x06002A99 RID: 10905 RVA: 0x00214AD8 File Offset: 0x00213AD8
	internal long ᜀ()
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

	// Token: 0x06002A9A RID: 10906 RVA: 0x00214B1C File Offset: 0x00213B1C
	internal void ᜀ(long A_0)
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

	// Token: 0x06002A9B RID: 10907 RVA: 0x00214B60 File Offset: 0x00213B60
	internal bool ᜁ()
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

	// Token: 0x06002A9C RID: 10908 RVA: 0x00214BA4 File Offset: 0x00213BA4
	internal void ᜀ(bool A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06002A9D RID: 10909 RVA: 0x00214BE8 File Offset: 0x00213BE8
	protected override void ᜀ(BinaryReader A_0)
	{
		int num = 6;
		long num2 = sprῖ.ᜂ(A_0);
		this.ᜀ(num2 & 1073741823L);
		this.ᜀ(((num2 >> 30) & 1L) == 1L);
		if (((num2 >> 31) & 1L) != 0L)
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
				if (true)
				{
				}
				break;
			}
			throw new Exception(PdfNamedAction.b("ꎃ삅쮇\ue589\ue18bﺍ\ue28f\uf791\ue793\ue595ﶗﺙ뮛뺝펟횡횣펥쮧\udea9\ud9ab\udcad햯銱\uddb3억颷풹펻쪽\ue0bf듁ꗃ\uaac5ꇇ껉", num));
		}
	}

	// Token: 0x06002A9E RID: 10910 RVA: 0x00214C74 File Offset: 0x00213C74
	protected override void ᜀ(BinaryWriter A_0)
	{
		long num;
		for (;;)
		{
			num = this.ᜀ();
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0074;
			default:
			{
				if (false)
				{
				}
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0074;
					case 1:
						num |= 1073741824L;
						num2 = 0;
						continue;
					case 2:
						if (this.ᜁ())
						{
							num2 = 1;
							continue;
						}
						goto IL_0076;
					}
					break;
				}
				break;
			}
			}
		}
		IL_0074:
		IL_0076:
		sprῖ.ᜀ(A_0, num);
	}

	// Token: 0x040021B1 RID: 8625
	private new long ᜀ;

	// Token: 0x040021B2 RID: 8626
	private bool ᜁ;
}
