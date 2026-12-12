using System;
using System.Drawing;
using Spire.Pdf.Actions;

// Token: 0x02000996 RID: 2454
internal class spr\u24AA : spr\u2343
{
	// Token: 0x06004B80 RID: 19328 RVA: 0x003C3694 File Offset: 0x003C2694
	internal bool ᜀ()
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
		return this.ᜅ == 0;
	}

	// Token: 0x06004B81 RID: 19329 RVA: 0x003C36D8 File Offset: 0x003C26D8
	internal void ᜀ(bool A_0)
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
		this.ᜅ = (A_0 ? 0 : 1);
	}

	// Token: 0x06004B82 RID: 19330 RVA: 0x003C3728 File Offset: 0x003C2728
	internal FontStyle ᜁ()
	{
		FontStyle fontStyle;
		for (;;)
		{
			IL_0014:
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0059:
				num = 0;
				break;
			case 1:
				goto IL_0034;
			default:
				goto IL_0034;
			}
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					fontStyle |= (((this.ᜇ & 2) != 0) ? FontStyle.Italic : FontStyle.Regular);
					num = 2;
					continue;
				case 1:
					goto IL_0044;
				case 2:
					goto IL_007E;
				}
				goto IL_0014;
			}
			IL_0044:
			fontStyle |= (((this.ᜇ & 1) != 0) ? FontStyle.Bold : FontStyle.Regular);
			goto IL_0059;
			IL_0034:
			if (false)
			{
			}
			fontStyle = FontStyle.Regular;
			num = 1;
			goto IL_0002;
		}
		IL_007E:
		if (true)
		{
		}
		fontStyle |= (((this.ᜇ & 4) != 0) ? FontStyle.Underline : FontStyle.Regular);
		return fontStyle;
	}

	// Token: 0x06004B83 RID: 19331 RVA: 0x003C37D4 File Offset: 0x003C27D4
	internal static spr\u24AA ᜀ(spr\u25CD A_0)
	{
		int num = 12;
		spr\u24AA spr_u24AA;
		for (;;)
		{
			spr_u24AA = new spr\u24AA();
			spr_u24AA.ᜌ = A_0.ᜄ();
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_006C;
				case 1:
					if (spr_u24AA.ᜈ != 1594834165U)
					{
						num2 = 2;
						continue;
					}
					goto IL_00E7;
				case 2:
					goto IL_00C9;
				case 3:
					if (spr_u24AA.ᜌ == 65536U)
					{
						spr_u24AA.ᜊ = A_0.ᜄ();
						spr_u24AA.ᜀ = A_0.ᜄ();
						spr_u24AA.ᜈ = A_0.ᜄ();
						num2 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E7;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_006C:
		throw new NotSupportedException(PdfNamedAction.b("\udf89\ue28bﶍ\ue58f\ue291\ue493秊\uea97\uee99鍊瞧肟쒡쮣좥\udca7誩쒫쮭톯횱钳삵\uddb7좹쾻ힽ꾿곁\ueac3", num));
		IL_00C9:
		if (true)
		{
		}
		throw new NotSupportedException(PdfNamedAction.b("\udf89\ue28bﶍ\ue58f\ue291\ue493秊\uea97\uee99鍊瞧肟쒡쮣좥\udca7誩쒫쮭톯횱钳\udbb5\ud9b7\uddb9햻\uddbd\ue0bf곁뇃ꯅ\uaac7꿉뻋\ue0cd", num));
		IL_00E7:
		spr_u24AA.ᜂ = A_0.ᜆ();
		spr_u24AA.ᜋ = A_0.ᜆ();
		spr_u24AA.ᜁ = A_0.ᜀ();
		spr_u24AA.ᜉ = A_0.ᜀ();
		spr_u24AA.ᜎ = A_0.ᜅ();
		spr_u24AA.ᜐ = A_0.ᜅ();
		spr_u24AA.ᜍ = A_0.ᜅ();
		spr_u24AA.ᜏ = A_0.ᜅ();
		spr_u24AA.ᜇ = A_0.ᜆ();
		spr_u24AA.ᜆ = A_0.ᜆ();
		spr_u24AA.ᜃ = A_0.ᜅ();
		spr_u24AA.ᜅ = A_0.ᜅ();
		spr_u24AA.ᜄ = A_0.ᜅ();
		return spr_u24AA;
	}

	// Token: 0x06004B84 RID: 19332 RVA: 0x003C3970 File Offset: 0x003C2970
	internal override void ᜀ(spr\u24E2 A_0)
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
		A_0.ᜀ(this.ᜌ);
		A_0.ᜀ(this.ᜊ);
		A_0.ᜀ(this.ᜀ);
		A_0.ᜀ(this.ᜈ);
		A_0.ᜁ((int)this.ᜂ);
		A_0.ᜁ((int)this.ᜋ);
		A_0.ᜀ(this.ᜁ);
		A_0.ᜀ(this.ᜉ);
		A_0.ᜃ((int)this.ᜎ);
		A_0.ᜃ((int)this.ᜐ);
		A_0.ᜃ((int)this.ᜍ);
		A_0.ᜃ((int)this.ᜏ);
		A_0.ᜁ((int)this.ᜇ);
		A_0.ᜁ((int)this.ᜆ);
		A_0.ᜃ((int)this.ᜃ);
		A_0.ᜃ((int)this.ᜅ);
		A_0.ᜃ((int)this.ᜄ);
	}

	// Token: 0x040035D1 RID: 13777
	internal new uint ᜀ;

	// Token: 0x040035D2 RID: 13778
	internal long ᜁ;

	// Token: 0x040035D3 RID: 13779
	internal ushort ᜂ;

	// Token: 0x040035D4 RID: 13780
	internal new short ᜃ;

	// Token: 0x040035D5 RID: 13781
	internal new short ᜄ;

	// Token: 0x040035D6 RID: 13782
	internal short ᜅ;

	// Token: 0x040035D7 RID: 13783
	internal ushort ᜆ;

	// Token: 0x040035D8 RID: 13784
	internal ushort ᜇ;

	// Token: 0x040035D9 RID: 13785
	internal uint ᜈ;

	// Token: 0x040035DA RID: 13786
	internal long ᜉ;

	// Token: 0x040035DB RID: 13787
	internal uint ᜊ;

	// Token: 0x040035DC RID: 13788
	internal ushort ᜋ;

	// Token: 0x040035DD RID: 13789
	internal uint ᜌ;

	// Token: 0x040035DE RID: 13790
	internal short ᜍ;

	// Token: 0x040035DF RID: 13791
	internal short ᜎ;

	// Token: 0x040035E0 RID: 13792
	internal short ᜏ;

	// Token: 0x040035E1 RID: 13793
	internal short ᜐ;
}
