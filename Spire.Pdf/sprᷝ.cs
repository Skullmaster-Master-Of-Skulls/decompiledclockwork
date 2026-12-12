using System;
using System.Collections;
using Spire.Pdf.General.Render.Decode.Tiff.Enums;

// Token: 0x02000B5D RID: 2909
internal class spr\u1DDD : IComparer
{
	// Token: 0x06005B70 RID: 23408 RVA: 0x00491B6C File Offset: 0x00490B6C
	int IComparer.ᜀ(object A_0, object A_1)
	{
		sprᜃ sprᜃ;
		sprᜃ sprᜃ2;
		for (;;)
		{
			sprᜃ = A_0 as sprᜃ;
			sprᜃ2 = A_1 as sprᜃ;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (sprᜃ.ᜆ() != TiffType.NOTYPE)
					{
						num = 1;
						continue;
					}
					return 0;
				case 1:
					goto IL_009D;
				case 2:
					if (true)
					{
					}
					if (sprᜃ.ᜇ() != sprᜃ2.ᜇ())
					{
						num = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return 0;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 3:
					goto IL_004C;
				}
				break;
			}
		}
		IL_004C:
		return sprᜃ.ᜇ() - sprᜃ2.ᜇ();
		IL_009D:
		return (int)(sprᜃ2.ᜆ() - sprᜃ.ᜆ());
	}
}
