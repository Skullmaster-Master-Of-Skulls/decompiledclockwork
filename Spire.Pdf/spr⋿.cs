using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Font.PostScript.Objects;

// Token: 0x02000ABE RID: 2750
internal class spr\u22FF
{
	// Token: 0x06005603 RID: 22019 RVA: 0x00451C6C File Offset: 0x00450C6C
	public spr\u22FF()
	{
		this.ᜄ = new string[10];
		this.ᜀ = new double[100];
		this.ᜂ = new int[100];
		this.ᜆ = new PSObjectTypeEnum[100];
		this.ᜅ();
	}

	// Token: 0x06005604 RID: 22020 RVA: 0x00451CBC File Offset: 0x00450CBC
	public int ᜇ()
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
		return this.ᜇ + 1;
	}

	// Token: 0x06005605 RID: 22021 RVA: 0x00451D00 File Offset: 0x00450D00
	public void ᜅ()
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
		this.ᜁ = -1;
		this.ᜃ = -1;
		this.ᜅ = -1;
		this.ᜇ = -1;
	}

	// Token: 0x06005606 RID: 22022 RVA: 0x00451D58 File Offset: 0x00450D58
	public void ᜀ(double A_0)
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
		this.ᜀ();
		this.ᜇ++;
		this.ᜁ++;
		this.ᜀ[this.ᜁ] = A_0;
		this.ᜆ[this.ᜇ] = PSObjectTypeEnum.Real;
	}

	// Token: 0x06005607 RID: 22023 RVA: 0x00451DD4 File Offset: 0x00450DD4
	public PSObjectTypeEnum ᜁ()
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
		return this.ᜆ[this.ᜇ];
	}

	// Token: 0x06005608 RID: 22024 RVA: 0x00451E1C File Offset: 0x00450E1C
	public PSObjectTypeEnum ᜁ(int A_0)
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
			if (this.ᜇ - A_0 <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			break;
		}
		if (true)
		{
		}
		return this.ᜆ[this.ᜇ - A_0];
	}

	// Token: 0x06005609 RID: 22025 RVA: 0x00451E7C File Offset: 0x00450E7C
	public double ᜄ()
	{
		int num = 18;
		PSObjectTypeEnum psobjectTypeEnum;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_005A:
			switch (psobjectTypeEnum)
			{
			case PSObjectTypeEnum.Name:
				goto IL_008F;
			case PSObjectTypeEnum.Int:
				return (double)this.ᜂ();
			case PSObjectTypeEnum.Real:
				return this.ᜆ();
			default:
				num2 = 0;
				break;
			}
			break;
		default:
			if (false)
			{
			}
			goto IL_0039;
		}
		for (;;)
		{
			IL_0027:
			switch (num2)
			{
			case 0:
				num2 = 1;
				continue;
			case 1:
				goto IL_008D;
			case 2:
				goto IL_005A;
			}
			goto IL_0039;
		}
		IL_008D:
		goto IL_008F;
		IL_0039:
		if (true)
		{
		}
		psobjectTypeEnum = this.ᜁ();
		num2 = 2;
		goto IL_0027;
		IL_008F:
		throw new spr\u25C0(PdfNamedAction.b("얏ﲑﾓ秊\uef97\uf499벛\uf19d슟좡솣얥\udca7誩\ud8ab\ud7ad삯ힱ钳\udfb5횷骹첻첽꾿ꗁ뛃Ʂꗇ\ue4c9", num));
	}

	// Token: 0x0600560A RID: 22026 RVA: 0x00451F2C File Offset: 0x00450F2C
	public int ᜂ()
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
		this.ᜇ--;
		return this.ᜂ[this.ᜅ--];
	}

	// Token: 0x0600560B RID: 22027 RVA: 0x00451F90 File Offset: 0x00450F90
	public double ᜆ()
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
		this.ᜇ--;
		return this.ᜀ[this.ᜁ--];
	}

	// Token: 0x0600560C RID: 22028 RVA: 0x00451FF4 File Offset: 0x00450FF4
	public string ᜃ()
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
		this.ᜇ--;
		return this.ᜄ[this.ᜅ--];
	}

	// Token: 0x0600560D RID: 22029 RVA: 0x00452058 File Offset: 0x00451058
	private void ᜀ()
	{
		for (;;)
		{
			IL_0000:
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					int num2;
					if (num2 >= this.ᜀ.Length)
					{
						num = 2;
						continue;
					}
					double[] array;
					array[num2] = this.ᜀ[num2];
					num2++;
					num = 1;
					continue;
				}
				case 1:
					goto IL_004B;
				case 2:
				{
					double[] array;
					this.ᜀ = array;
					this.ᜀ(this.ᜀ.Length);
					num = 5;
					continue;
				}
				case 3:
					if (true)
					{
					}
					goto IL_004B;
				case 4:
				{
					double[] array = new double[this.ᜀ.Length * 2];
					int num2 = 0;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				}
				case 5:
					return;
				}
				if (this.ᜁ + 1 >= this.ᜀ.Length)
				{
					num = 4;
					continue;
				}
				return;
				IL_004B:
				num = 0;
			}
		}
	}

	// Token: 0x0600560E RID: 22030 RVA: 0x00452158 File Offset: 0x00451158
	private void ᜀ(int A_0)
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
				{
					int num2;
					if (num2 >= this.ᜆ.Length)
					{
						num = 2;
						continue;
					}
					PSObjectTypeEnum[] array;
					array[num2] = this.ᜆ[num2];
					num2++;
					num = 3;
					continue;
				}
				case 1:
					if (true)
					{
					}
					break;
				case 2:
				{
					PSObjectTypeEnum[] array;
					this.ᜆ = array;
					num = 5;
					continue;
				}
				case 3:
					goto IL_0056;
				case 4:
				{
					PSObjectTypeEnum[] array = new PSObjectTypeEnum[A_0];
					int num2 = 0;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						num = 6;
						continue;
					}
					break;
				}
				case 5:
					return;
				case 6:
					goto IL_0056;
				}
				if (A_0 > this.ᜆ.Length)
				{
					num = 4;
					continue;
				}
				return;
				IL_0056:
				num = 0;
			}
		}
	}

	// Token: 0x04003D57 RID: 15703
	private double[] ᜀ;

	// Token: 0x04003D58 RID: 15704
	private int ᜁ;

	// Token: 0x04003D59 RID: 15705
	private int[] ᜂ;

	// Token: 0x04003D5A RID: 15706
	private int ᜃ;

	// Token: 0x04003D5B RID: 15707
	private string[] ᜄ;

	// Token: 0x04003D5C RID: 15708
	private int ᜅ;

	// Token: 0x04003D5D RID: 15709
	private PSObjectTypeEnum[] ᜆ;

	// Token: 0x04003D5E RID: 15710
	private int ᜇ;
}
