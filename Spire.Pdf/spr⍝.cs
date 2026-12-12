using System;
using System.Collections.Generic;
using Spire.Pdf.General.Render.Decode.Jpeg;

// Token: 0x02000B5F RID: 2911
internal class spr\u235D : spr\u23CE
{
	// Token: 0x06005B79 RID: 23417 RVA: 0x00491C3C File Offset: 0x00490C3C
	internal spr\u235D(List<spr\u175C> A_0, Colorspace A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x06005B7A RID: 23418 RVA: 0x00491C64 File Offset: 0x00490C64
	public int ᜄ()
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
		return this.ᜀ[0].ᜁ();
	}

	// Token: 0x06005B7B RID: 23419 RVA: 0x00491CB0 File Offset: 0x00490CB0
	public int ᜃ()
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
		return this.ᜀ.Count;
	}

	// Token: 0x06005B7C RID: 23420 RVA: 0x00491CF8 File Offset: 0x00490CF8
	public Colorspace ᜂ()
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
		return this.ᜁ;
	}

	// Token: 0x06005B7D RID: 23421 RVA: 0x00491D3C File Offset: 0x00490D3C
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
		return (int)this.ᜀ[0].ᜀ(0).ᜁ();
	}

	// Token: 0x06005B7E RID: 23422 RVA: 0x00491D90 File Offset: 0x00490D90
	public void ᜀ()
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
		this.ᜂ = 0;
	}

	// Token: 0x06005B7F RID: 23423 RVA: 0x00491DD4 File Offset: 0x00490DD4
	public byte[] ᜅ()
	{
		switch (0)
		{
		default:
		{
			List<byte> list;
			for (;;)
			{
				spr\u175C spr_u175C = this.ᜀ[this.ᜂ];
				list = new List<byte>();
				int num = 0;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (num >= spr_u175C.ᜁ())
						{
							num2 = 4;
							continue;
						}
						spr\u19F7 spr_u19F = spr_u175C.ᜀ(num);
						int num3 = 0;
						num2 = 3;
						continue;
					}
					case 1:
						goto IL_0073;
					case 2:
						goto IL_00AA;
					case 3:
						goto IL_0073;
					case 4:
						goto IL_00CB;
					case 5:
						if (true)
						{
						}
						goto IL_00AA;
					case 6:
					{
						spr\u19F7 spr_u19F;
						int num3;
						if (num3 >= (int)spr_u19F.ᜁ())
						{
							num2 = 7;
							continue;
						}
						list.Add((byte)spr_u19F.ᜀ(num3));
						num3++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					}
					case 7:
						num++;
						num2 = 5;
						continue;
					}
					break;
					IL_0073:
					num2 = 6;
					continue;
					IL_00AA:
					num2 = 0;
				}
			}
			IL_00CB:
			this.ᜂ++;
			return list.ToArray();
		}
		}
	}

	// Token: 0x06005B80 RID: 23424 RVA: 0x00491F10 File Offset: 0x00490F10
	public void ᜆ()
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
	}

	// Token: 0x04003FA4 RID: 16292
	private List<spr\u175C> ᜀ;

	// Token: 0x04003FA5 RID: 16293
	private Colorspace ᜁ;

	// Token: 0x04003FA6 RID: 16294
	private int ᜂ = -1;
}
