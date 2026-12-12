using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x0200094E RID: 2382
internal class sprὓ : sprᲾ
{
	// Token: 0x060048F2 RID: 18674 RVA: 0x003A78E0 File Offset: 0x003A68E0
	public sprὓ()
	{
		this.ᜀ = new spr\u221C();
	}

	// Token: 0x060048F3 RID: 18675 RVA: 0x003A790C File Offset: 0x003A690C
	public static spr\u1A8A ᜀ()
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
		spr\u1A8A spr_u1A8A = new spr\u1A8A();
		spr_u1A8A.ᜃ(0);
		spr_u1A8A.ᜁ(0);
		spr_u1A8A.ᜁ(61457);
		spr_u1A8A.ᜀ(4L);
		return spr_u1A8A;
	}

	// Token: 0x060048F4 RID: 18676 RVA: 0x003A7970 File Offset: 0x003A6970
	protected override void ᜀ(BinaryReader A_0)
	{
		int num = 17;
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
			if (spr\u1A8A.ᜀ(sprὓ.ᜀ(), A_0))
			{
				this.ᜀ.ᜉ(A_0);
				this.ᜁ = A_0.ReadBytes(4);
				return;
			}
			break;
		}
		throw new Exception(PdfNamedAction.b("ꢎ\ude90\uf592\uf394ﺖ滛ﺚ\udc9c\ued9e햠\ue0a2즤캦첨얪\ud9ac\uebae킰잲풴邶馸좺즼춾듀ꃂ뇄닆믈껊\uedccꛎꋐ\uf3d2믔룖귘ﯚꯜ뻞跠諢臤", num));
	}

	// Token: 0x060048F5 RID: 18677 RVA: 0x003A79F0 File Offset: 0x003A69F0
	protected override void ᜀ(BinaryWriter A_0)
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
		this.ᜀ.ᜉ(A_0);
		A_0.Write(this.ᜁ);
	}

	// Token: 0x040034CD RID: 13517
	internal new spr\u221C ᜀ;

	// Token: 0x040034CE RID: 13518
	private byte[] ᜁ = new byte[4];
}
