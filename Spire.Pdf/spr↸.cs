using System;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x0200075C RID: 1884
internal class spr\u21B8 : sprᲾ
{
	// Token: 0x06003901 RID: 14593 RVA: 0x002E6444 File Offset: 0x002E5444
	internal string[] ᜀ()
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
		return this.ᜀ;
	}

	// Token: 0x06003902 RID: 14594 RVA: 0x002E6488 File Offset: 0x002E5488
	internal void ᜀ(string[] A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06003903 RID: 14595 RVA: 0x002E64CC File Offset: 0x002E54CC
	protected override void ᜀ(BinaryReader A_0)
	{
		int num = 15;
		int num2 = 1;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				if (sprῖ.ᜁ(A_0) != 0)
				{
					num2 = 10;
					continue;
				}
				num3 = 0;
				num2 = 8;
				continue;
			case 2:
			{
				int num4;
				byte[] array = A_0.ReadBytes(num4 * 2);
				this.ᜀ[num3] = Encoding.Unicode.GetString(array);
				num2 = 5;
				continue;
			}
			case 3:
				num2 = 6;
				continue;
			case 4:
				return;
			case 5:
				goto IL_013B;
			case 6:
				if (sprῖ.ᜁ(A_0) == 18)
				{
					num2 = 11;
					continue;
				}
				goto IL_0163;
			case 7:
				goto IL_00FC;
			case 8:
				goto IL_00FC;
			case 9:
			{
				int num4;
				if (num4 != 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_013B;
			}
			case 10:
				goto IL_00FA;
			case 11:
				num2 = 0;
				continue;
			case 12:
			{
				if (num3 >= 18)
				{
					num2 = 4;
					continue;
				}
				int num4 = sprῖ.ᜁ(A_0);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0163;
				default:
					if (false)
					{
					}
					num2 = 9;
					continue;
				}
				break;
			}
			}
			if (sprῖ.ᜁ(A_0) == 65535)
			{
				num2 = 3;
				continue;
			}
			break;
			IL_00FC:
			num2 = 12;
			continue;
			IL_013B:
			num3++;
			if (true)
			{
			}
			num2 = 7;
		}
		IL_00FA:
		IL_0163:
		throw new Exception(PdfNamedAction.b("ꪌ\udc8e\ue590\ue792\uf794\uf196\ud898\ue89a\uee9c\uf09e슠蒢薤풦\udda8\ud9aa\ud8ac첮얰욲잴튶馸튺캼龾꿀곂뇄\ue7c6뿈\uaacaꇌꛎ뗐", num));
	}

	// Token: 0x06003904 RID: 14596 RVA: 0x002E6650 File Offset: 0x002E5650
	protected override void ᜀ(BinaryWriter A_0)
	{
		int num = 16;
		for (;;)
		{
			sprῖ.ᜀ(A_0, 65535);
			sprῖ.ᜀ(A_0, 18);
			sprῖ.ᜀ(A_0, 0);
			this.ᜀ[6] = PdfNamedAction.b("\udd8d\ue08fﮑ\ue693\uf395", num);
			this.ᜀ[7] = PdfNamedAction.b("\udd8d\ue08fﮑ\ue693\uf395", num);
			int num2 = 0;
			int num3 = 2;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_0083;
				case 1:
					sprῖ.ᜀ(A_0, this.ᜀ[num2].Length);
					A_0.Write(Encoding.Unicode.GetBytes(this.ᜀ[num2]));
					num3 = 0;
					continue;
				case 2:
					goto IL_00E6;
				case 3:
					goto IL_0101;
				case 4:
					goto IL_00E6;
				case 5:
					if (num2 >= 18)
					{
						num3 = 3;
						continue;
					}
					num3 = 7;
					continue;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0094;
					default:
						if (false)
						{
						}
						goto IL_0083;
					}
					break;
				case 7:
					if (this.ᜀ[num2] != null)
					{
						num3 = 1;
						continue;
					}
					goto IL_0094;
				}
				break;
				IL_0083:
				num2++;
				num3 = 4;
				continue;
				IL_0094:
				sprῖ.ᜀ(A_0, 0);
				num3 = 6;
				continue;
				IL_00E6:
				num3 = 5;
			}
		}
		IL_0101:
		if (true)
		{
		}
	}

	// Token: 0x04002A8A RID: 10890
	private new string[] ᜀ = new string[18];
}
