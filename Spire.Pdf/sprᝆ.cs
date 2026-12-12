using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x0200075F RID: 1887
internal class sprᝆ : sprᲾ
{
	// Token: 0x0600390F RID: 14607 RVA: 0x002E6BC4 File Offset: 0x002E5BC4
	internal sprᳰ ᜀ()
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

	// Token: 0x06003910 RID: 14608 RVA: 0x002E6C08 File Offset: 0x002E5C08
	internal void ᜀ(sprᳰ A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06003911 RID: 14609 RVA: 0x002E6C4C File Offset: 0x002E5C4C
	protected override void ᜀ(BinaryReader A_0)
	{
		int num = 15;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (1 == A_0.ReadByte())
			{
				this.ᜀ().ᜉ(A_0);
				return;
			}
			break;
		}
		if (true)
		{
		}
		throw new Exception(PdfNamedAction.b("ꪌ\uec8e\ufd90\ueb92\ue194낖릘\ue89a\ue99c\ued9e풠삢톤튦\udba8캪趬욮슰鎲\udbb4\ud8b6춸鮺쮼\udebe귀ꫂꇄ", num));
	}

	// Token: 0x06003912 RID: 14610 RVA: 0x002E6CBC File Offset: 0x002E5CBC
	protected override void ᜀ(BinaryWriter A_0)
	{
		int num = 4;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (this.ᜀ() != null)
			{
				A_0.Write(1);
				this.ᜀ().ᜉ(A_0);
				return;
			}
			break;
		}
		if (true)
		{
		}
		throw new Exception(PdfNamedAction.b("ꖁ풃\uf485\ueb87캉\ued8b揄\uf18f떑뒓\ue595\uec97\ue899\ue99bﶝ풟힡횣쎥袧쎩\udfab躭\udeaf\uddb1삳隵캷\udbb9킻ힽ꒿", num));
	}

	// Token: 0x06003913 RID: 14611 RVA: 0x002E6D34 File Offset: 0x002E5D34
	public bool ᜁ(BinaryReader A_0)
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
			if (1 == A_0.ReadByte())
			{
				return true;
			}
			break;
		}
		if (true)
		{
		}
		A_0.BaseStream.Position -= 1L;
		return false;
	}

	// Token: 0x04002A90 RID: 10896
	private new const byte ᜀ = 1;

	// Token: 0x04002A91 RID: 10897
	private sprᳰ ᜁ = new sprᳰ();
}
