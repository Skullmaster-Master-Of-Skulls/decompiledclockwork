using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000C5B RID: 3163
internal class spr\u24CA : sprᴑ
{
	// Token: 0x0600621A RID: 25114 RVA: 0x004E02F8 File Offset: 0x004DF2F8
	public spr\u227D ᜀ(string A_0)
	{
		int num = 14;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00BD;
			case 1:
				goto IL_004E;
			case 2:
			{
				string text = Path.GetExtension(A_0).ToLower().TrimStart(new char[] { '.' });
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D2;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			}
			case 3:
				if (File.Exists(A_0))
				{
					goto IL_00D2;
				}
				goto IL_00F5;
			case 5:
			{
				string text;
				if (text == spr\u25A2.ᜁ().ᜁ())
				{
					num2 = 0;
					continue;
				}
				goto IL_00F5;
			}
			}
			if (Directory.Exists(A_0))
			{
				num2 = 1;
				continue;
			}
			num2 = 3;
			continue;
			IL_00D2:
			num2 = 2;
		}
		IL_004E:
		if (true)
		{
		}
		return new spr\u2589(A_0);
		IL_00BD:
		return new spr\u1B44(new spr\u1D2D(A_0));
		IL_00F5:
		throw new sprᰆ(string.Format(PdfNamedAction.b("쪋\ue18dﺏ\ue691뒓\ue595\uf797\uef99\uee9bﶝ얟芡잣즥\udda7용좫躭\udeaf\uddb1삳隵\udab7\udfb9鲻\ud8bd꾿럁\uaac3ꋅ\uf2c7\ueac9럋ﻍ귏", num), A_0));
	}
}
