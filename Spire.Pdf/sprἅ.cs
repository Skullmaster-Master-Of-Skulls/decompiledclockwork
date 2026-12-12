using System;
using System.Drawing.Drawing2D;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x02000B9B RID: 2971
internal class sprἅ
{
	// Token: 0x06005CD4 RID: 23764 RVA: 0x004A16CC File Offset: 0x004A06CC
	internal static FillMode ᜀ(GdiFillMode A_0)
	{
		int num = 0;
		for (;;)
		{
			if (true)
			{
			}
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch (A_0)
					{
					case GdiFillMode.Alternate:
						return FillMode.Alternate;
					case GdiFillMode.Winding:
						return FillMode.Winding;
					default:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return FillMode.Winding;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					}
					break;
				case 1:
					num2 = 2;
					continue;
				case 2:
					goto IL_007B;
				}
				break;
			}
		}
		return FillMode.Winding;
		IL_007B:
		throw new InvalidOperationException(string.Format(PdfNamedAction.b("⭽\uee7f\ue981\uea83\ue985ﾇ\ue489겋즍풏\udb91뒓\uf095\uf197\uf699\uf09b뺝춟춡삣쎥\uf3a7톩鲫펭\uedaf鲱", num), A_0));
	}
}
