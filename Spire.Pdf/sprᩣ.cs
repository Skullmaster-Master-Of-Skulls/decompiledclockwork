using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000595 RID: 1429
internal class spr\u1A63
{
	// Token: 0x060028F5 RID: 10485 RVA: 0x001FA9A0 File Offset: 0x001F99A0
	private spr\u1A63()
	{
	}

	// Token: 0x060028F6 RID: 10486 RVA: 0x001FA9B4 File Offset: 0x001F99B4
	public static string ᜀ(string A_0)
	{
		int num = 13;
		int num2 = 3;
		for (;;)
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
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
				{
					string fullPath;
					if (!File.Exists(fullPath))
					{
						num2 = 2;
						continue;
					}
					return fullPath;
				}
				case 1:
					goto IL_0058;
				case 2:
					goto IL_009A;
				}
				if (A_0 != null)
				{
					string fullPath = Path.GetFullPath(A_0);
					num2 = 0;
					continue;
				}
				break;
			}
			num2 = 1;
		}
		IL_0058:
		throw new ArgumentNullException(PdfNamedAction.b("ﮊ\uec8cﮎ戀", num));
		IL_009A:
		throw new FileNotFoundException(PdfNamedAction.b("춊\ue48c\ue38e\uf490뎒\uf694\uf696\uf798뮚\uf39c\uf09e햠莢잤슦覨춪슬\udaae\udfb0ힲ", num));
	}

	// Token: 0x0400206D RID: 8301
	private const int ᜀ = 4;
}
