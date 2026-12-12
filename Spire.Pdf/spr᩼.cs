using System;
using System.Globalization;
using Spire.Pdf.Actions;
using Spire.Pdf.IO;

// Token: 0x02000A7C RID: 2684
internal class spr\u1A7C : spr\u23E2
{
	// Token: 0x06005429 RID: 21545 RVA: 0x00439EF4 File Offset: 0x00438EF4
	public spr\u1A7C(long A_0, int A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x0600542A RID: 21546 RVA: 0x00439F18 File Offset: 0x00438F18
	public spr\u1A7C(string A_0, string A_1)
	{
		int num = 9;
		base..ctor();
		double num2;
		if (!double.TryParse(A_0, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2))
		{
			throw new ArgumentException(PdfNamedAction.b("캆\ue788ﶊ\uec8c\ue38e\uf890\uf792떔\uf196\uf698\ue99a\uf09cﺞ햠莢趤쪦\udca8\ud8aa\ud9ac辮펰횲閴횶ힸ鮺풼톾뗀ꛂꋄꋆ믈\ue2ca", num), PdfNamedAction.b("\ue886\ueb88\ue18a쎌搜ﲐ", num));
		}
		double num3;
		if (!double.TryParse(A_1, NumberStyles.Integer, CultureInfo.InvariantCulture, out num3))
		{
			throw new ArgumentException(PdfNamedAction.b("캆\ue788ﶊ\uec8c\ue38e\uf890\uf792떔\uf196\uf698\ue99a\uf09cﺞ햠莢趤쪦\udca8\ud8aa\ud9ac辮펰횲閴횶ힸ鮺풼톾뗀ꛂꋄꋆ믈\ue2ca", num), PdfNamedAction.b("\ue086\uec88\ue58a쎌搜ﲐ", num));
		}
		this.ᜀ = (long)((int)num2);
		this.ᜁ = (int)num3;
	}

	// Token: 0x0600542B RID: 21547 RVA: 0x00439FB0 File Offset: 0x00438FB0
	public PrimitiveStatus ᜄ()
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
		return this.ᜂ;
	}

	// Token: 0x0600542C RID: 21548 RVA: 0x00439FF4 File Offset: 0x00438FF4
	public void ᜀ(PrimitiveStatus A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x0600542D RID: 21549 RVA: 0x0043A038 File Offset: 0x00439038
	public bool ᜃ()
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
		return this.ᜃ;
	}

	// Token: 0x0600542E RID: 21550 RVA: 0x0043A07C File Offset: 0x0043907C
	public void ᜀ(bool A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x0600542F RID: 21551 RVA: 0x0043A0C0 File Offset: 0x004390C0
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
		return this.ᜄ;
	}

	// Token: 0x06005430 RID: 21552 RVA: 0x0043A104 File Offset: 0x00439104
	public void ᜀ(int A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x06005431 RID: 21553 RVA: 0x0043A148 File Offset: 0x00439148
	public virtual string ᜁ()
	{
		int num = 0;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return string.Format(PdfNamedAction.b("ս끿ﾁꒃﶅ릇\uf789겋\udc8d", num), this.ᜀ, this.ᜁ);
	}

	// Token: 0x06005432 RID: 21554 RVA: 0x0043A1B8 File Offset: 0x004391B8
	public virtual bool ᜀ(object A_0)
	{
		spr\u1A7C spr_u1A7C;
		for (;;)
		{
			spr_u1A7C = A_0 as spr\u1A7C;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0098;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						if (spr\u1A7C.ᜁ(spr_u1A7C, null))
						{
							num = 3;
							continue;
						}
						num = 2;
						continue;
					}
					break;
				case 2:
					if (spr_u1A7C.ᜀ == this.ᜀ)
					{
						num = 0;
						continue;
					}
					return false;
				case 3:
					return false;
				}
				break;
			}
		}
		return false;
		IL_0098:
		if (true)
		{
		}
		return spr_u1A7C.ᜁ == this.ᜁ;
	}

	// Token: 0x06005433 RID: 21555 RVA: 0x0043A264 File Offset: 0x00439264
	public virtual int ᜀ()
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
		return (int)((int)(this.ᜀ + (long)this.ᜁ) << 24);
	}

	// Token: 0x06005434 RID: 21556 RVA: 0x0043A2B4 File Offset: 0x004392B4
	public static bool ᜁ(spr\u1A7C A_0, spr\u1A7C A_1)
	{
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			if (false)
			{
			}
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0.ᜀ == A_1.ᜀ)
					{
						num = 2;
						continue;
					}
					return false;
				case 1:
					if (true)
					{
					}
					if (A_1 == null)
					{
						num = 4;
						continue;
					}
					num = 0;
					continue;
				case 2:
					goto IL_007D;
				case 3:
					num = 1;
					continue;
				case 4:
					goto IL_00A5;
				case 5:
					if (A_0 != null)
					{
						num = 3;
						continue;
					}
					goto IL_007F;
				}
				break;
			}
		}
		IL_007D:
		return A_0.ᜁ == A_1.ᜁ;
		IL_007F:
		return A_0 == A_1;
		IL_00A5:
		goto IL_007F;
	}

	// Token: 0x06005435 RID: 21557 RVA: 0x0043A378 File Offset: 0x00439378
	public static bool ᜀ(spr\u1A7C A_0, spr\u1A7C A_1)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return !spr\u1A7C.ᜁ(A_0, A_1);
	}

	// Token: 0x06005436 RID: 21558 RVA: 0x0043A3C0 File Offset: 0x004393C0
	public void ᜀ(spr\u24E7 A_0)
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
		A_0.ᜀ(this.ToString());
	}

	// Token: 0x04003C2F RID: 15407
	public readonly long ᜀ;

	// Token: 0x04003C30 RID: 15408
	public readonly int ᜁ;

	// Token: 0x04003C31 RID: 15409
	private PrimitiveStatus ᜂ;

	// Token: 0x04003C32 RID: 15410
	private bool ᜃ;

	// Token: 0x04003C33 RID: 15411
	private int ᜄ;
}
