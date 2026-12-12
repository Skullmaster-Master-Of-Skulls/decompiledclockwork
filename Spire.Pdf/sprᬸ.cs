using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.ComplexTypes;

// Token: 0x020009F3 RID: 2547
internal class spr\u1B38 : sprᡯ
{
	// Token: 0x06004E56 RID: 20054 RVA: 0x003F40D8 File Offset: 0x003F30D8
	public spr\u1B38(int A_0, double A_1, string A_2)
		: base(A_0, DmlChartValueType.Numeric)
	{
		this.ᜀ = A_1;
		this.ᜀ(A_2);
	}

	// Token: 0x06004E57 RID: 20055 RVA: 0x003F40FC File Offset: 0x003F30FC
	internal override string ᜁ()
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
					goto IL_0092;
				case 2:
					num = 3;
					continue;
				case 3:
					if (!this.ᜂ())
					{
						num = 1;
						continue;
					}
					goto IL_005B;
				}
				if (!spr\u1CC6.ᜋ(this.ᜁ))
				{
					goto IL_009E;
				}
				if (true)
				{
				}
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
		IL_005B:
		return this.ᜄ();
		IL_0092:
		return this.ᜀ.ToString(this.ᜁ);
		IL_009E:
		return sprᜌ.ᜀ(this.ᜀ);
	}

	// Token: 0x06004E58 RID: 20056 RVA: 0x003F41B4 File Offset: 0x003F31B4
	internal override float ᜀ()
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
		return (float)this.ᜀ;
	}

	// Token: 0x06004E59 RID: 20057 RVA: 0x003F41F8 File Offset: 0x003F31F8
	internal override bool ᜂ()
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
		return spr\u1806.ᜁ(this.ᜅ());
	}

	// Token: 0x06004E5A RID: 20058 RVA: 0x003F4240 File Offset: 0x003F3240
	public double ᜆ()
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
		return this.ᜀ;
	}

	// Token: 0x06004E5B RID: 20059 RVA: 0x003F4284 File Offset: 0x003F3284
	public string ᜅ()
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

	// Token: 0x06004E5C RID: 20060 RVA: 0x003F42C8 File Offset: 0x003F32C8
	public void ᜀ(string A_0)
	{
		int num = 19;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				break;
			case 1:
				if (!spr\u1CC6.ᜀ(A_0, PdfNamedAction.b("\ue290\ue792\uf494練ﶘ漢\uef9cﮞ", num)))
				{
					num2 = 4;
					continue;
				}
				return;
			case 2:
				return;
			case 4:
				if (true)
				{
				}
				this.ᜁ = A_0;
				num2 = 2;
				continue;
			case 5:
				num2 = 1;
				continue;
			case 6:
				if (!spr\u1CC6.ᜀ(A_0, PdfNamedAction.b("\uf690\uf692ﮔ\uf296\ueb98漢\uf19c", num)))
				{
					num2 = 5;
					continue;
				}
				return;
			}
			if (!spr\u1CC6.ᜋ(A_0))
			{
				break;
			}
			num2 = 0;
		}
	}

	// Token: 0x06004E5D RID: 20061 RVA: 0x003F43B4 File Offset: 0x003F33B4
	private string ᜄ()
	{
		DateTime dateTime;
		string text;
		for (;;)
		{
			dateTime = DateTime.FromOADate((double)this.ᜀ());
			text = this.ᜅ();
			if (true)
			{
			}
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_007E;
				case 1:
					goto IL_006E;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006E;
					default:
						if (false)
						{
						}
						if (!spr\u1CC6.ᜋ(text))
						{
							num = 1;
							continue;
						}
						goto IL_0080;
					}
					break;
				}
				break;
				IL_006E:
				text = sprᜌ.ᜈ();
				num = 0;
			}
		}
		IL_007E:
		IL_0080:
		return dateTime.ToString(spr\u1806.ᜂ(text));
	}

	// Token: 0x04003875 RID: 14453
	private new readonly double ᜀ;

	// Token: 0x04003876 RID: 14454
	private string ᜁ;
}
