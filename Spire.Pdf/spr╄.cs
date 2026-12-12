using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x02000B08 RID: 2824
internal class spr\u2544<ᜀ>
{
	// Token: 0x06005863 RID: 22627 RVA: 0x0046BC24 File Offset: 0x0046AC24
	internal spr\u2544(int A_0, int A_1, spr\u2544<ᜀ>.ᜀ A_2)
	{
		this.ᜀ = null;
		this.ᜁ = A_2(A_0, A_1);
	}

	// Token: 0x06005864 RID: 22628 RVA: 0x0046BC4C File Offset: 0x0046AC4C
	public spr\u1DA9 ᜀ()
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

	// Token: 0x06005865 RID: 22629 RVA: 0x0046BC90 File Offset: 0x0046AC90
	public void ᜀ(spr\u1DA9 A_0)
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

	// Token: 0x06005866 RID: 22630 RVA: 0x0046BCD4 File Offset: 0x0046ACD4
	public ᜀ[][] ᜀ(int A_0, int A_1)
	{
		int num = 13;
		int num2 = 8;
		for (;;)
		{
			ᜀ[][] array;
			int num3;
			switch (num2)
			{
			case 0:
				if (this.ᜀ != null)
				{
					num2 = 5;
					continue;
				}
				goto IL_009B;
			case 1:
				return array;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00EB;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			case 3:
				goto IL_00CF;
			case 4:
				goto IL_00CF;
			case 5:
				goto IL_00EB;
			case 6:
				goto IL_010D;
			case 7:
				if (num3 >= A_1)
				{
					num2 = 1;
					continue;
				}
				array[num3] = this.ᜁ[A_0 + num3];
				num3++;
				num2 = 4;
				continue;
			}
			if (A_0 + A_1 > this.ᜁ.Length)
			{
				num2 = 2;
				continue;
			}
			goto IL_010D;
			IL_00CF:
			num2 = 7;
			continue;
			IL_00EB:
			this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_BAD_VIRTUAL_ACCESS);
			if (true)
			{
			}
			num2 = 6;
			continue;
			IL_010D:
			array = new ᜀ[A_1][];
			num3 = 0;
			num2 = 3;
		}
		IL_009B:
		throw new InvalidOperationException(PdfNamedAction.b("즊\ue28c\ue88e\ue490\ue092떔\ue196\uf098\ue99a\ue99c\uea9e삠쾢薤욦\udba8\ud9aa첬횮醰튲횴풶\udcb8좺캼", num));
	}

	// Token: 0x04003E3D RID: 15933
	private spr\u1DA9 ᜀ;

	// Token: 0x04003E3E RID: 15934
	private ᜀ[][] ᜁ;

	// Token: 0x02000B09 RID: 2825
	// (Invoke) Token: 0x06005868 RID: 22632
	internal delegate ᜀ[][] ᜀ(int A_0, int A_1);
}
