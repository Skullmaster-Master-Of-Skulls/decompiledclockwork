using System;
using Spire.CompoundFile.Doc;

// Token: 0x0200017B RID: 379
internal class sprᠴ
{
	// Token: 0x06000D44 RID: 3396 RVA: 0x000DC0F4 File Offset: 0x000DB0F4
	internal void \u1717(int A_0)
	{
		int num = 5;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				this.ᜁ = new int[A_0];
				num2 = 2;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0057;
				}
				break;
			case 2:
				return;
			case 4:
				if (A_0 != this.ᜁ.Length)
				{
					num2 = 0;
					continue;
				}
				return;
			}
			if (A_0 < 0)
			{
				if (true)
				{
				}
				num2 = 1;
			}
			else
			{
				num2 = 4;
			}
		}
		IL_0057:
		if (false)
		{
		}
		throw new ArgumentOutOfRangeException(ClipboardData.b("ɪ⍬੮\u0670\u2072ᱴ൶ᱸ孺ṼṾ\uef80ꒂ\uf184Ꞇ\ueb88\uee8a권\ue38e\uf490\ue092\ue694랖\ued98\uf39aﲜ\uf19e膠\ud9a2삤햦욨薪", num));
	}

	// Token: 0x06000D45 RID: 3397 RVA: 0x000DC1B4 File Offset: 0x000DB1B4
	internal virtual void ᜀ(byte[] A_0)
	{
		int num = 0;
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
			if (A_0 != null)
			{
				this.\u1717(A_0.Length / 4);
				Buffer.BlockCopy(A_0, 0, this.ᜁ, 0, A_0.Length);
				return;
			}
			break;
		}
		throw new ArgumentNullException(ClipboardData.b("ݥ\u1a67ᡩ\u2e6b\u1b6dᙯᑱᅳѵ", num));
	}

	// Token: 0x06000D46 RID: 3398 RVA: 0x000DC230 File Offset: 0x000DB230
	internal virtual int ᜀ(byte[] A_0, int A_1)
	{
		int num = 19;
		int num2 = 1;
		int num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 >= 0)
				{
					num2 = 4;
					continue;
				}
				goto IL_0051;
			case 2:
				goto IL_00FE;
			case 3:
				if (num3 == 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_012C;
			case 4:
				num2 = 5;
				continue;
			case 5:
				if (A_1 <= A_0.Length)
				{
					num2 = 7;
					continue;
				}
				goto IL_0051;
			case 6:
				goto IL_00A6;
			case 7:
				num2 = 8;
				continue;
			case 8:
				if (A_1 + num3 <= A_0.Length)
				{
					num2 = 3;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				break;
			case 9:
				goto IL_004C;
			}
			if (A_0 == null)
			{
				num2 = 9;
			}
			else
			{
				num3 = this.ᜁ.Length * 4;
				num2 = 0;
			}
		}
		IL_004C:
		throw new ArgumentNullException(ClipboardData.b("ᡸॺ\u0f7c㭾\ue080\uf782\ue484", num));
		IL_0051:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ၸ㑺᭼\u197e\uf280\ue682\uf184", num));
		IL_00A6:
		goto IL_0051;
		IL_00FE:
		if (true)
		{
		}
		return 0;
		IL_012C:
		Buffer.BlockCopy(this.ᜁ, 0, A_0, A_1, num3);
		return num3;
	}

	// Token: 0x04001482 RID: 5250
	private const int ᜀ = 4;

	// Token: 0x04001483 RID: 5251
	protected int[] ᜁ = new int[0];
}
