using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000948 RID: 2376
internal class spr\u1D5B : spr\u21DD
{
	// Token: 0x060048D4 RID: 18644 RVA: 0x003A68BC File Offset: 0x003A58BC
	public static spr\u1A8A ᜁ(BinaryReader A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0066;
			case 2:
			{
				int num2;
				switch (num2)
				{
				case 61443:
					goto IL_008A;
				case 61444:
					goto IL_0058;
				default:
					num = 3;
					continue;
				}
				break;
			}
			case 3:
				num = 0;
				continue;
			case 4:
				goto IL_004E;
			}
			if (A_0.BaseStream.Position == A_0.BaseStream.Length)
			{
				num = 4;
			}
			else
			{
				spr\u221C spr_u221C = new spr\u221C();
				spr_u221C.ᜉ(A_0);
				A_0.BaseStream.Position -= 8L;
				int num2 = spr_u221C.ᜀ();
				num = 2;
			}
		}
		IL_004E:
		if (true)
		{
		}
		return spr\u1A8A.ᜀ();
		IL_0058:
		return sprὐ.ᜀ();
		IL_0066:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			break;
		}
		return spr\u1A8A.ᜀ();
		IL_008A:
		return spr\u20CA.ᜂ();
	}

	// Token: 0x060048D5 RID: 18645 RVA: 0x003A69B8 File Offset: 0x003A59B8
	protected override void ᜀ(int A_0)
	{
		int num = 4;
		for (;;)
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0096;
				case 1:
					if (true)
					{
					}
					switch (A_0)
					{
					case 61443:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_006D;
						}
						break;
					case 61444:
						goto IL_007F;
					}
					num2 = 2;
					continue;
				case 2:
					num2 = 0;
					continue;
				}
				break;
			}
		}
		IL_006D:
		if (false)
		{
		}
		base.ᜀ(new spr\u20CA());
		return;
		IL_007F:
		base.ᜀ(new sprὐ());
		return;
		IL_0096:
		throw new Exception(PdfNamedAction.b("ꖁ쮃\ue085\uee87\ue389\uef8b\ueb8d톏\ue091\ue093얕\ue897ﶙ\uee9b\udd9d쾟첡킣장솧쒩즫\udcad\uf6af\udbb1\ud8b3펵覆횹펻\uddbdꮿ\ue5c1\ue4c3뗅볇룉맋귍\ua4cfꟑꛓ돕\uf8d7동꿛ﻝ軟跡郣웥黧诩胫蟭铯", num));
	}
}
