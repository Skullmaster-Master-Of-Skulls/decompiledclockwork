using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000897 RID: 2199
internal class spr\u2095
{
	// Token: 0x060043C9 RID: 17353 RVA: 0x00364F78 File Offset: 0x00363F78
	private spr\u2095()
	{
	}

	// Token: 0x060043CA RID: 17354 RVA: 0x00364F8C File Offset: 0x00363F8C
	public spr\u2095(ArrayList A_0)
	{
		if (A_0.Count == 0)
		{
			this.ᜁ = new byte[0];
			this.ᜂ = new int[0];
			this.ᜀ = 0;
			return;
		}
		for (;;)
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				this.ᜀ = A_0.Count;
				this.ᜂ = new int[this.ᜀ + 1];
				this.ᜂ[0] = 1;
				for (int i = 0; i < this.ᜀ; i++)
				{
					byte[] array = (byte[])A_0[i];
					memoryStream.Write(array, 0, array.Length);
					this.ᜂ[i + 1] = (int)memoryStream.Position + 1;
				}
				this.ᜁ = memoryStream.ToArray();
				break;
			}
		}
	}

	// Token: 0x060043CB RID: 17355 RVA: 0x00365070 File Offset: 0x00364070
	public int ᜂ()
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
		return spr\u2095.ᜀ(this.ᜀ, this.ᜁ.Length);
	}

	// Token: 0x060043CC RID: 17356 RVA: 0x003650C0 File Offset: 0x003640C0
	public int ᜁ()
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
		return this.ᜁ.Length;
	}

	// Token: 0x060043CD RID: 17357 RVA: 0x00365104 File Offset: 0x00364104
	public int ᜀ()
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
		return this.ᜀ;
	}

	// Token: 0x060043CE RID: 17358 RVA: 0x00365148 File Offset: 0x00364148
	internal int[] ᜃ()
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
		return this.ᜂ;
	}

	// Token: 0x060043CF RID: 17359 RVA: 0x0036518C File Offset: 0x0036418C
	public static spr\u2095 ᜀ(spr\u21CF A_0)
	{
		spr\u2095 spr_u;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			spr_u = new spr\u2095();
			spr_u.ᜀ = (int)A_0.ᜄ();
			if (spr_u.ᜀ != 0)
			{
				short num = A_0.ᜁ();
				spr_u.ᜂ = A_0.ᜀ(num, spr_u.ᜀ + 1);
				spr_u.ᜁ = A_0.ᜁ(spr_u.ᜂ[spr_u.ᜀ] - 1);
				return spr_u;
			}
			break;
		}
		if (true)
		{
		}
		spr_u.ᜁ = new byte[0];
		spr_u.ᜂ = new int[0];
		return spr_u;
	}

	// Token: 0x060043D0 RID: 17360 RVA: 0x00365238 File Offset: 0x00364238
	public void ᜀ(sprᮃ A_0)
	{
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
			A_0.ᜀ((ushort)this.ᜀ);
			if (this.ᜀ != 0)
			{
				short num = spr\u2095.ᜀ(this.ᜁ.Length);
				A_0.ᜀ(num);
				A_0.ᜀ(this.ᜂ, num);
				A_0.ᜀ(this.ᜁ);
				return;
			}
			break;
		}
	}

	// Token: 0x060043D1 RID: 17361 RVA: 0x003652BC File Offset: 0x003642BC
	public static int ᜀ(int A_0, int A_1)
	{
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
			if (A_0 != 0)
			{
				int num = (int)spr\u2095.ᜀ(A_1);
				return 3 + num * (A_0 + 1) + A_1;
			}
			break;
		}
		return 2;
	}

	// Token: 0x060043D2 RID: 17362 RVA: 0x00365310 File Offset: 0x00364310
	private static short ᜀ(int A_0)
	{
		for (;;)
		{
			int num = A_0 + 1;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return 2;
				case 1:
					if (num < 256)
					{
						num2 = 5;
						continue;
					}
					goto IL_008C;
				case 2:
					goto IL_0072;
				case 3:
					if (num < 65536)
					{
						num2 = 0;
						continue;
					}
					num2 = 4;
					continue;
				case 4:
					if (num < 16777216)
					{
						num2 = 2;
						continue;
					}
					return 4;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008C;
					default:
						goto IL_0052;
					}
					break;
				}
				break;
				IL_008C:
				num2 = 3;
			}
		}
		IL_0052:
		if (false)
		{
		}
		return 1;
		IL_0072:
		if (true)
		{
		}
		return 3;
	}

	// Token: 0x060043D3 RID: 17363 RVA: 0x003653CC File Offset: 0x003643CC
	public byte[] ᜁ(int A_0)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00E2;
				case 1:
					if (true)
					{
					}
					num2 = 4;
					continue;
				case 2:
				{
					int num3;
					int num4;
					if (num3 >= num4)
					{
						num2 = 5;
						continue;
					}
					byte[] array;
					int num5;
					array[num3] = this.ᜁ[num5 + num3];
					num3++;
					num2 = 0;
					continue;
				}
				case 3:
					goto IL_00E2;
				case 4:
				{
					if (A_0 > this.ᜀ)
					{
						num2 = 6;
						continue;
					}
					int num5 = this.ᜂ[A_0] - 1;
					int num4 = this.ᜂ[A_0 + 1] - this.ᜂ[A_0];
					byte[] array = new byte[num4];
					int num3 = 0;
					num2 = 3;
					continue;
				}
				case 5:
				{
					byte[] array;
					return array;
				}
				case 6:
					goto IL_00E0;
				}
				if (A_0 >= 0)
				{
					num2 = 1;
					continue;
				}
				break;
				IL_00E2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 2;
					break;
				}
			}
			IL_00E0:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue088\ue58a\ue98c\uea8e\ue990", num));
		}
		}
	}

	// Token: 0x040030D8 RID: 12504
	private int ᜀ;

	// Token: 0x040030D9 RID: 12505
	private byte[] ᜁ;

	// Token: 0x040030DA RID: 12506
	private int[] ᜂ;
}
