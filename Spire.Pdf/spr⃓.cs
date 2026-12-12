using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic.Internal;

// Token: 0x020005A7 RID: 1447
internal class spr\u20D3
{
	// Token: 0x060029EA RID: 10730 RVA: 0x0020E990 File Offset: 0x0020D990
	public spr\u20D3(spr\u207A A_0)
	{
		this.ᜀ = A_0;
		for (int i = 0; i < A_0.ᜐ; i++)
		{
			this.ᜄ[i] = spr\u1DA9.ᜁ(A_0.ᜉ()[i].ᜀ() * 8, A_0.ᜉ()[i].ᜅ() * 8);
		}
	}

	// Token: 0x060029EB RID: 10731 RVA: 0x0020E9F8 File Offset: 0x0020D9F8
	public void ᜀ(J_BUF_MODE A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return;
			case 2:
				goto IL_0043;
			case 3:
				return;
			case 4:
				if (A_0 == J_BUF_MODE.JBUF_PASS_THRU)
				{
					return;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0043;
				default:
					if (false)
					{
					}
					num = 2;
					continue;
				}
				break;
			}
			if (this.ᜀ.\u1718)
			{
				if (true)
				{
				}
				num = 1;
				continue;
			}
			this.ᜁ = 0;
			this.ᜂ = 0;
			this.ᜃ = false;
			num = 4;
			continue;
			IL_0043:
			this.ᜀ.ᜀ(J_MESSAGE_CODE.JERR_BAD_BUFFER_MODE);
			num = 3;
		}
	}

	// Token: 0x060029EC RID: 10732 RVA: 0x0020EAB4 File Offset: 0x0020DAB4
	public void ᜀ(byte[][] A_0, ref int A_1, int A_2)
	{
		int num = 13;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (!this.ᜃ)
				{
					num = 9;
					continue;
				}
				return;
			case 1:
				if (this.ᜁ >= this.ᜀ.ᜪ)
				{
					num = 10;
					continue;
				}
				num = 7;
				continue;
			case 2:
				if (this.ᜃ)
				{
					num = 6;
					continue;
				}
				goto IL_00CC;
			case 3:
				num = 0;
				continue;
			case 5:
				goto IL_008E;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					A_1++;
					this.ᜃ = false;
					num = 16;
					continue;
				}
				break;
			case 7:
				if (this.ᜂ < 8)
				{
					num = 11;
					continue;
				}
				goto IL_0093;
			case 8:
				if (this.ᜂ != 8)
				{
					num = 12;
					continue;
				}
				num = 15;
				continue;
			case 9:
				A_1--;
				this.ᜃ = true;
				num = 5;
				continue;
			case 10:
				return;
			case 11:
				this.ᜀ.\u1737.ᜂ(A_0, ref A_1, A_2, this.ᜄ, ref this.ᜂ, 8);
				num = 14;
				continue;
			case 12:
				goto IL_00BF;
			case 14:
				goto IL_0093;
			case 15:
				if (!this.ᜀ.\u1738.ᜀ(this.ᜄ))
				{
					num = 3;
					continue;
				}
				num = 2;
				continue;
			case 16:
				goto IL_00CC;
			}
			goto IL_0054;
			IL_0093:
			num = 8;
			continue;
			IL_00CC:
			this.ᜂ = 0;
			this.ᜁ++;
			num = 4;
			continue;
			IL_011F:
			num = 1;
			continue;
			IL_0054:
			goto IL_011F;
		}
		IL_008E:
		return;
		IL_00BF:
		if (true)
		{
		}
	}

	// Token: 0x04002147 RID: 8519
	private spr\u207A ᜀ;

	// Token: 0x04002148 RID: 8520
	private int ᜁ;

	// Token: 0x04002149 RID: 8521
	private int ᜂ;

	// Token: 0x0400214A RID: 8522
	private bool ᜃ;

	// Token: 0x0400214B RID: 8523
	private byte[][][] ᜄ = new byte[10][][];
}
