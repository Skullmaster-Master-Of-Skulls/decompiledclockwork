using System;
using System.Runtime.InteropServices;
using Spire.CompoundFile.Doc;

// Token: 0x020003C2 RID: 962
[StructLayout(LayoutKind.Sequential)]
internal class spr\u2490
{
	// Token: 0x0600363B RID: 13883 RVA: 0x0032E408 File Offset: 0x0032D408
	internal int ᜀ()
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

	// Token: 0x0600363C RID: 13884 RVA: 0x0032E44C File Offset: 0x0032D44C
	internal void ᜀ(int A_0)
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

	// Token: 0x0600363D RID: 13885 RVA: 0x0032E490 File Offset: 0x0032D490
	internal int ᜁ(byte[] A_0, int A_1)
	{
		int num = 4;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				num2 = 1;
				continue;
			case 1:
				if (A_1 > A_0.Length)
				{
					num2 = 2;
					continue;
				}
				goto IL_00D3;
			case 2:
				goto IL_0057;
			case 4:
				goto IL_003C;
			case 5:
				if (A_1 < 0)
				{
					goto IL_00A7;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D3;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 4;
			}
			else
			{
				num2 = 5;
			}
		}
		IL_003C:
		throw new ArgumentNullException(ClipboardData.b("୩ṫᱭ㑯፱s\u1775", num));
		IL_0057:
		IL_00A7:
		throw new ArgumentOutOfRangeException(ClipboardData.b("\u0369⍫\u086dᙯűᅳɵ", num), ClipboardData.b("㱩൫ɭկ\u1771味ᕵ\u1977ᑹ屻ၽ\uef7f\uf681ꒃ\ue485\ued87ꪉ\ue08b\ueb8d\ue38f\ue191뒓ꚕ뢗ﮙ\uf29b瞧肟얡횣쎥즧\udea9즫\udcad邯펱욳쒵ﲷ\udbb9좻\udfbd\ueebf軁ꇃ\ua8c5꿇뻉\ua4cb", num));
		IL_00D3:
		this.ᜁ = BitConverter.ToInt32(A_0, A_1);
		return A_1 + 4;
	}

	// Token: 0x0600363E RID: 13886 RVA: 0x0032E580 File Offset: 0x0032D580
	internal void ᜀ(byte[] A_0, int A_1)
	{
		int num = 5;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 + 4 <= A_0.Length)
				{
					goto IL_010A;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0097;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				break;
			case 1:
				if (true)
				{
				}
				if (A_1 >= 0)
				{
					num2 = 5;
					continue;
				}
				goto IL_00F6;
			case 2:
				goto IL_0097;
			case 3:
				goto IL_0047;
			case 5:
				num2 = 2;
				continue;
			case 6:
				goto IL_008A;
			case 7:
				goto IL_00A8;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 1;
			continue;
			IL_0097:
			if (A_1 > A_0.Length)
			{
				num2 = 7;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_0047:
		throw new ArgumentNullException(ClipboardData.b("੪Ὤᵮ㕰ቲŴᙶ", num));
		IL_008A:
		throw new ArgumentOutOfRangeException(ClipboardData.b("੪Ὤᵮ㕰ቲŴᙶ坸㝺\u187cᅾ\ue680\uf782\ued84", num));
		IL_00A8:
		IL_00F6:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ɪ≬८ᝰr\u1074Ͷ", num));
		IL_010A:
		byte[] bytes = BitConverter.GetBytes(this.ᜁ);
		bytes.CopyTo(A_0, A_1);
	}

	// Token: 0x04002990 RID: 10640
	public const int ᜀ = 4;

	// Token: 0x04002991 RID: 10641
	private int ᜁ;
}
