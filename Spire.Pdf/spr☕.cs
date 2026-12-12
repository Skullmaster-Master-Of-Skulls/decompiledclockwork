using System;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player.MfObjects;

// Token: 0x02000B9A RID: 2970
internal class spr\u2615 : spr\u1D6A
{
	// Token: 0x06005CCE RID: 23758 RVA: 0x004A14E8 File Offset: 0x004A04E8
	internal spr\u17D8[] ᜁ()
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

	// Token: 0x06005CCF RID: 23759 RVA: 0x004A152C File Offset: 0x004A052C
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
		return this.ᜀ;
	}

	// Token: 0x06005CD0 RID: 23760 RVA: 0x004A1570 File Offset: 0x004A0570
	public void ᜀ(int A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06005CD1 RID: 23761 RVA: 0x004A15B4 File Offset: 0x004A05B4
	MfGdiObjectType spr\u1D6A.ᜀ()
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
		return MfGdiObjectType.Palette;
	}

	// Token: 0x06005CD2 RID: 23762 RVA: 0x004A15F4 File Offset: 0x004A05F4
	internal void ᜀ(sprὯ A_0)
	{
		for (;;)
		{
			IL_0018:
			this.ᜀ = A_0.ReadInt32();
			A_0.ReadInt16();
			int num = (int)A_0.ReadInt16();
			this.ᜁ = new spr\u17D8[num];
			int num2 = 0;
			int num3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0064:
				goto IL_0070;
			default:
				if (false)
				{
				}
				num3 = 1;
				break;
			}
			for (;;)
			{
				IL_0002:
				switch (num3)
				{
				case 0:
					goto IL_00B3;
				case 1:
					goto IL_0064;
				case 2:
					return;
				case 3:
					if (num2 >= num)
					{
						if (true)
						{
						}
						num3 = 2;
						continue;
					}
					this.ᜁ[num2] = new spr\u17D8(A_0.ReadInt32());
					num2++;
					num3 = 0;
					continue;
				}
				goto IL_0018;
			}
			IL_00B3:
			IL_0070:
			num3 = 3;
			goto IL_0002;
		}
	}

	// Token: 0x04004004 RID: 16388
	private int ᜀ;

	// Token: 0x04004005 RID: 16389
	private spr\u17D8[] ᜁ;
}
