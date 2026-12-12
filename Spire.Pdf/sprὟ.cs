using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020007A3 RID: 1955
internal class sprὟ
{
	// Token: 0x06003B89 RID: 15241 RVA: 0x003051E8 File Offset: 0x003041E8
	static sprὟ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				uint num = 3988292384U;
				sprὟ.ᜁ = new uint[256];
				uint num2 = 0U;
				int num3 = 7;
				for (;;)
				{
					uint num4;
					uint num5;
					switch (num3)
					{
					case 0:
						goto IL_0073;
					case 1:
						goto IL_0089;
					case 2:
						return;
					case 3:
						if (num2 >= 256U)
						{
							num3 = 2;
							continue;
						}
						num4 = num2;
						num5 = 8U;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0089;
						default:
							if (false)
							{
							}
							num3 = 0;
							continue;
						}
						break;
					case 4:
						goto IL_0073;
					case 5:
						goto IL_008E;
					case 6:
						if ((num4 & 1U) == 1U)
						{
							num3 = 9;
							continue;
						}
						num4 >>= 1;
						num3 = 8;
						continue;
					case 7:
						goto IL_00CE;
					case 8:
						goto IL_008E;
					case 9:
						num4 = (num4 >> 1) ^ num;
						num3 = 5;
						continue;
					case 10:
						goto IL_00CE;
					case 11:
						if (num5 <= 0U)
						{
							num3 = 1;
							continue;
						}
						num3 = 6;
						continue;
					}
					break;
					IL_0073:
					num3 = 11;
					continue;
					IL_0089:
					sprὟ.ᜁ[(int)((UIntPtr)num2)] = num4;
					num2 += 1U;
					num3 = 10;
					continue;
					IL_008E:
					if (true)
					{
					}
					num5 -= 1U;
					num3 = 4;
					continue;
					IL_00CE:
					num3 = 3;
				}
			}
			return;
		}
	}

	// Token: 0x06003B8A RID: 15242 RVA: 0x00305360 File Offset: 0x00304360
	public long ᜀ()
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
		return this.ᜃ;
	}

	// Token: 0x06003B8B RID: 15243 RVA: 0x003053A4 File Offset: 0x003043A4
	public int ᜁ()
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
		return (int)(~(int)this.ᜂ);
	}

	// Token: 0x06003B8C RID: 15244 RVA: 0x003053E8 File Offset: 0x003043E8
	public int ᜀ(Stream A_0)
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
		return this.ᜀ(A_0, null);
	}

	// Token: 0x06003B8D RID: 15245 RVA: 0x0030542C File Offset: 0x0030442C
	public int ᜀ(Stream A_0, Stream A_1)
	{
		int num = 5;
		int num2 = 2;
		for (;;)
		{
			int num3;
			byte[] array;
			switch (num2)
			{
			case 0:
				if (num3 <= 0)
				{
					num2 = 6;
					continue;
				}
				goto IL_0079;
			case 1:
				goto IL_00EE;
			case 3:
				goto IL_0161;
			case 4:
				if (A_1 != null)
				{
					num2 = 8;
					continue;
				}
				goto IL_0161;
			case 5:
				goto IL_0145;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0079;
				default:
					goto IL_0121;
				}
				break;
			case 7:
				goto IL_00EE;
			case 8:
				A_1.Write(array, 0, num3);
				num2 = 3;
				continue;
			case 9:
				if (A_1 != null)
				{
					num2 = 11;
					continue;
				}
				goto IL_0145;
			case 10:
				goto IL_005E;
			case 11:
				A_1.Write(array, 0, num3);
				num2 = 5;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 10;
				continue;
			}
			array = new byte[8192];
			int num4 = 8192;
			this.ᜃ = 0L;
			num3 = A_0.Read(array, 0, num4);
			num2 = 4;
			continue;
			IL_0079:
			this.ᜀ(array, 0, num3);
			num3 = A_0.Read(array, 0, num4);
			num2 = 9;
			continue;
			IL_00EE:
			num2 = 0;
			continue;
			IL_0145:
			this.ᜃ += (long)num3;
			num2 = 7;
			continue;
			IL_0161:
			this.ᜃ += (long)num3;
			num2 = 1;
		}
		IL_005E:
		throw new spr\u2448(PdfNamedAction.b("힂\ued84\ue286ꦈ\ue28a\ue38cﾎ\ue490\ue792떔\ue496\ued98\ue99a\uf89cﺞ철莢좤튦\udaa8\udfaa趬솮\udeb0잲閴햶\udcb8鮺펼쪾귀꿂\uebc4", num));
		IL_0121:
		if (false)
		{
		}
		if (true)
		{
		}
		return (int)(~(int)this.ᜂ);
	}

	// Token: 0x06003B8E RID: 15246 RVA: 0x003055D8 File Offset: 0x003045D8
	public int ᜀ(int A_0, byte A_1)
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
		return this.ᜀ((uint)A_0, A_1);
	}

	// Token: 0x06003B8F RID: 15247 RVA: 0x0030561C File Offset: 0x0030461C
	internal int ᜀ(uint A_0, byte A_1)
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
		return (int)(sprὟ.ᜁ[(int)((UIntPtr)((A_0 ^ (uint)A_1) & 255U))] ^ (A_0 >> 8));
	}

	// Token: 0x06003B90 RID: 15248 RVA: 0x0030566C File Offset: 0x0030466C
	public void ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 8;
		int num2 = 1;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0078;
				default:
					goto IL_00A0;
				}
				break;
			case 2:
				goto IL_00BA;
			case 3:
			{
				if (num3 >= A_2)
				{
					num2 = 4;
					continue;
				}
				int num4 = A_1 + num3;
				this.ᜂ = (this.ᜂ >> 8) ^ sprὟ.ᜁ[(int)((UIntPtr)((uint)A_0[num4] ^ (this.ᜂ & 255U)))];
				num3++;
				num2 = 2;
				continue;
			}
			case 4:
				goto IL_00D7;
			case 5:
				goto IL_00BA;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num3 = 0;
			IL_0078:
			num2 = 5;
			continue;
			IL_00BA:
			num2 = 3;
		}
		IL_00A0:
		if (false)
		{
		}
		throw new spr\u2448(PdfNamedAction.b("튅\ue087\uef89겋\uea8d\uf18f\ue691\uf593뚕流\uef99瀞\uf89d얟킡蒣쮥\udda7\ud9a9\ud8ab躭\udeaf\uddb1삳隵\udab7\udfb9鲻킽떿껁\ua8c3\ue8c5", num));
		IL_00D7:
		this.ᜃ += (long)A_2;
	}

	// Token: 0x04002B60 RID: 11104
	private const int ᜀ = 8192;

	// Token: 0x04002B61 RID: 11105
	private static readonly uint[] ᜁ;

	// Token: 0x04002B62 RID: 11106
	private uint ᜂ = uint.MaxValue;

	// Token: 0x04002B63 RID: 11107
	private long ᜃ;
}
