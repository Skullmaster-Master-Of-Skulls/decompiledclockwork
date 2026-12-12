using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000A10 RID: 2576
internal class spr\u24C4
{
	// Token: 0x06004F8D RID: 20365 RVA: 0x00401C80 File Offset: 0x00400C80
	public spr\u24C4(Stream A_0, bool A_1)
	{
		this.ᜁ = new BinaryReader(A_0);
		this.ᜃ = 0;
		this.ᜄ = 0;
		this.ᜂ = A_1;
	}

	// Token: 0x06004F8E RID: 20366 RVA: 0x00401CB4 File Offset: 0x00400CB4
	public bool ᜂ()
	{
		int num = 5;
		bool flag;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return flag;
			case 1:
				if (this.ᜄ == 8)
				{
					num = 2;
					continue;
				}
				return flag;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C8;
				default:
					if (false)
					{
					}
					this.ᜄ = 0;
					num = 0;
					continue;
				}
				break;
			case 3:
				goto IL_00C8;
			case 4:
				if (true)
				{
				}
				this.ᜃ = this.ᜁ.ReadByte();
				num = 3;
				continue;
			}
			if (this.ᜄ == 0)
			{
				num = 4;
				continue;
			}
			IL_005D:
			flag = this.ᜁ();
			this.ᜄ++;
			num = 1;
			continue;
			IL_00C8:
			goto IL_005D;
		}
		return flag;
	}

	// Token: 0x06004F8F RID: 20367 RVA: 0x00401D8C File Offset: 0x00400D8C
	public long ᜀ(int A_0)
	{
		int num = 19;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 13;
				continue;
			case 1:
			{
				if (true)
				{
				}
				if (A_0 == 0)
				{
					goto IL_00A7;
				}
				long num3 = 0L;
				long num4 = 1L << ((A_0 - 1) & 31);
				int num5 = 0;
				num2 = 9;
				continue;
			}
			case 2:
				goto IL_0126;
			case 3:
			{
				int num5;
				if (num5 >= A_0)
				{
					num2 = 5;
					continue;
				}
				num2 = 10;
				continue;
			}
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A7;
				}
				if (false)
				{
				}
				if (A_0 >= 0)
				{
					num2 = 0;
					continue;
				}
				goto IL_0066;
			case 5:
			{
				long num3;
				return num3;
			}
			case 6:
				goto IL_00B2;
			case 8:
				num2 = 11;
				continue;
			case 9:
				goto IL_0126;
			case 10:
			{
				long num3;
				long num4;
				num3 += (this.ᜂ() ? num4 : 0L);
				num4 >>= 1;
				int num5;
				num5++;
				num2 = 2;
				continue;
			}
			case 11:
				goto IL_00D8;
			case 12:
				goto IL_008F;
			case 13:
				if (A_0 > 63)
				{
					num2 = 12;
					continue;
				}
				num2 = 1;
				continue;
			}
			if (!this.ᜂ)
			{
				num2 = 8;
				continue;
			}
			num2 = 4;
			continue;
			IL_00A7:
			num2 = 6;
			continue;
			IL_0126:
			num2 = 3;
		}
		IL_0066:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ufd90\uf692ﮔ\uf096\ued98\uf39a", num));
		IL_008F:
		goto IL_0066;
		IL_00B2:
		return 0L;
		IL_00D8:
		throw new NotSupportedException(PdfNamedAction.b("쎐\uf692\uf494\uf396\uf098\uf59a煮뾞\ueda0\uf0a2\ue7a4螦욨\ud9aa즬쪮쎰횲톴鞶쾸\udaba톼쪾꓀냂\ue5c4껆뫈\uebcaꏌꃎꗐ\uf3d2ꛔꋖ꧘ꯚ닜귞闠蛢臤짦", num));
	}

	// Token: 0x06004F90 RID: 20368 RVA: 0x00401F30 File Offset: 0x00400F30
	private bool ᜁ()
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return sprṝ.ᜀ(this.ᜃ, this.ᜀ());
	}

	// Token: 0x06004F91 RID: 20369 RVA: 0x00401F7C File Offset: 0x00400F7C
	private static long ᜀ(int A_0, int A_1, bool A_2)
	{
		int num = 10;
		long num5;
		for (;;)
		{
			int num2;
			long num3;
			long num4;
			switch (num)
			{
			case 0:
				goto IL_007C;
			case 1:
				if (num2 >= A_0)
				{
					num = 7;
					continue;
				}
				goto IL_00B8;
			case 2:
				num = 5;
				continue;
			case 3:
				num = 4;
				continue;
			case 4:
				num3 = 1L;
				goto IL_0104;
			case 5:
				num4 = num5 << 1;
				goto IL_00A6;
			case 6:
				num4 = num5 >> 1;
				goto IL_00A6;
			case 7:
				return num5;
			case 8:
				num3 = 1L << ((A_1 - 1) & 31);
				goto IL_0104;
			case 9:
				if (!A_2)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B8;
					}
					if (false)
					{
					}
					if (true)
					{
					}
					num = 2;
					continue;
				}
				num = 6;
				continue;
			case 11:
				goto IL_007C;
			}
			if (!A_2)
			{
				num = 3;
				continue;
			}
			num = 8;
			continue;
			IL_007C:
			num = 1;
			continue;
			IL_00A6:
			num5 = num4;
			num2++;
			num = 11;
			continue;
			IL_00B8:
			num = 9;
			continue;
			IL_0104:
			num5 = num3;
			num2 = 0;
			num = 0;
		}
		return num5;
	}

	// Token: 0x06004F92 RID: 20370 RVA: 0x004020A4 File Offset: 0x004010A4
	private byte ᜀ()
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
		return (byte)spr\u24C4.ᜀ(this.ᜄ, 8, this.ᜂ);
	}

	// Token: 0x04003976 RID: 14710
	private const int ᜀ = 8;

	// Token: 0x04003977 RID: 14711
	private readonly BinaryReader ᜁ;

	// Token: 0x04003978 RID: 14712
	private readonly bool ᜂ;

	// Token: 0x04003979 RID: 14713
	private byte ᜃ;

	// Token: 0x0400397A RID: 14714
	private int ᜄ;
}
