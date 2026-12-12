using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Tiff.Enums;

// Token: 0x0200063F RID: 1599
internal class spr\u21D4 : spr\u22FB
{
	// Token: 0x06002E0A RID: 11786 RVA: 0x00245C24 File Offset: 0x00244C24
	public spr\u21D4(sprὋ A_0, Compression A_1, string A_2)
		: base(A_0, A_1, A_2)
	{
	}

	// Token: 0x06002E0B RID: 11787 RVA: 0x00245C3C File Offset: 0x00244C3C
	public override bool ᜀ()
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
		return true;
	}

	// Token: 0x06002E0C RID: 11788 RVA: 0x00245C78 File Offset: 0x00244C78
	public override bool ᜂ()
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
		return true;
	}

	// Token: 0x06002E0D RID: 11789 RVA: 0x00245CB4 File Offset: 0x00244CB4
	public override bool ᜁ()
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
		return true;
	}

	// Token: 0x06002E0E RID: 11790 RVA: 0x00245CF0 File Offset: 0x00244CF0
	public override bool ᜄ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return this.ᜀ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06002E0F RID: 11791 RVA: 0x00245D38 File Offset: 0x00244D38
	public override bool ᜂ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return this.ᜀ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06002E10 RID: 11792 RVA: 0x00245D80 File Offset: 0x00244D80
	public override bool ᜃ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return this.ᜀ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06002E11 RID: 11793 RVA: 0x00245DC8 File Offset: 0x00244DC8
	public override bool ᜁ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return this.ᜇ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06002E12 RID: 11794 RVA: 0x00245E10 File Offset: 0x00244E10
	public override bool ᜆ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return this.ᜇ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06002E13 RID: 11795 RVA: 0x00245E58 File Offset: 0x00244E58
	public override bool ᜅ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return this.ᜇ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06002E14 RID: 11796 RVA: 0x00245EA0 File Offset: 0x00244EA0
	public override bool ᜄ(int A_0)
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
		this.ᜀ.ᜬ += A_0 * this.ᜀ.ᜩ;
		this.ᜀ.ᜭ -= A_0 * this.ᜀ.ᜩ;
		return true;
	}

	// Token: 0x06002E15 RID: 11797 RVA: 0x00245F1C File Offset: 0x00244F1C
	private bool ᜇ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00E9:
			num = 9;
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			num = 8;
			break;
		}
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				return false;
			case 1:
				if (A_2 <= 0)
				{
					num = 5;
					continue;
				}
				num2 = A_2;
				num = 4;
				continue;
			case 2:
				if (this.ᜀ.ᜭ >= this.ᜀ.ᜫ)
				{
					num = 7;
					continue;
				}
				break;
			case 3:
				num2 = this.ᜀ.ᜫ - this.ᜀ.ᜭ;
				num = 6;
				continue;
			case 4:
				if (this.ᜀ.ᜭ + num2 > this.ᜀ.ᜫ)
				{
					num = 3;
					continue;
				}
				goto IL_006D;
			case 5:
				return true;
			case 6:
				goto IL_006D;
			case 7:
				goto IL_00E9;
			case 9:
				if (!this.ᜀ.ᜥ())
				{
					num = 0;
					continue;
				}
				break;
			}
			goto IL_0066;
			IL_006D:
			Buffer.BlockCopy(A_0, A_1, this.ᜀ.ᜪ, this.ᜀ.ᜬ, num2);
			this.ᜀ.ᜬ += num2;
			this.ᜀ.ᜭ += num2;
			A_1 += num2;
			A_2 -= num2;
			num = 2;
			continue;
			IL_0125:
			num = 1;
			continue;
			IL_0066:
			goto IL_0125;
		}
		return true;
	}

	// Token: 0x06002E16 RID: 11798 RVA: 0x002460C0 File Offset: 0x002450C0
	private new bool ᜀ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		int num = 1;
		if (this.ᜀ.ᜭ < A_2)
		{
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
				break;
			}
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, this.ᜀ.ᜟ, PdfNamedAction.b("㭾\uf480\uee82\uf584쪆\ue688\uef8a\ue88c쮎\uf490\uf092杖\uf396ﲘꆚ붜톞캠힢薤슦잨쒪\ud8ac좮\ud9b0鎲톴횶춸\udaba鶼\ud9be껀뇂\ue5c4듆\uaac8\uaacaꏌꏎ룐뷒냔\uf7d6ꋘ\uebdaꃜ", num), new object[] { this.ᜀ.ᜤ });
			return false;
		}
		Buffer.BlockCopy(this.ᜀ.ᜪ, this.ᜀ.ᜬ, A_0, A_1, A_2);
		this.ᜀ.ᜬ += A_2;
		this.ᜀ.ᜭ -= A_2;
		return true;
	}
}
