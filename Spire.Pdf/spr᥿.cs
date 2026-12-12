using System;
using System.IO;

// Token: 0x02000524 RID: 1316
internal class spr\u197F : sprᲾ
{
	// Token: 0x060023C9 RID: 9161 RVA: 0x001BB7E4 File Offset: 0x001BA7E4
	public spr\u197F.Msopathtype ᜂ()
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

	// Token: 0x060023CA RID: 9162 RVA: 0x001BB828 File Offset: 0x001BA828
	public void ᜀ(spr\u197F.Msopathtype A_0)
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

	// Token: 0x060023CB RID: 9163 RVA: 0x001BB86C File Offset: 0x001BA86C
	public spr\u197F.Msopathescape ᜁ()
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

	// Token: 0x060023CC RID: 9164 RVA: 0x001BB8B0 File Offset: 0x001BA8B0
	public void ᜀ(spr\u197F.Msopathescape A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x060023CD RID: 9165 RVA: 0x001BB8F4 File Offset: 0x001BA8F4
	public int ᜀ()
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
		return this.ᜂ;
	}

	// Token: 0x060023CE RID: 9166 RVA: 0x001BB938 File Offset: 0x001BA938
	public void ᜀ(int A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x060023CF RID: 9167 RVA: 0x001BB97C File Offset: 0x001BA97C
	internal spr\u197F()
	{
	}

	// Token: 0x060023D0 RID: 9168 RVA: 0x001BB990 File Offset: 0x001BA990
	internal spr\u197F(spr\u197F.Msopathtype A_0, int A_1)
	{
		this.ᜀ = A_0;
		this.ᜂ = A_1;
	}

	// Token: 0x060023D1 RID: 9169 RVA: 0x001BB9B4 File Offset: 0x001BA9B4
	internal spr\u197F(spr\u197F.Msopathtype A_0, spr\u197F.Msopathescape A_1, int A_2)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
		this.ᜂ = A_2;
	}

	// Token: 0x060023D2 RID: 9170 RVA: 0x001BB9DC File Offset: 0x001BA9DC
	protected override void ᜀ(BinaryReader A_0)
	{
		int num;
		for (;;)
		{
			num = (int)A_0.ReadUInt16();
			this.ᜀ((spr\u197F.Msopathtype)((num >> 13) & 7));
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᜂ() == spr\u197F.Msopathtype.msopathEscape)
					{
						num2 = 2;
						continue;
					}
					goto IL_00AF;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AF;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 2:
					goto IL_00AD;
				case 3:
					if (true)
					{
					}
					if (this.ᜂ() != spr\u197F.Msopathtype.msopathClientEscape)
					{
						num2 = 1;
						continue;
					}
					goto IL_0074;
				}
				break;
			}
		}
		IL_0074:
		this.ᜀ((spr\u197F.Msopathescape)((num >> 8) & 31));
		this.ᜀ(num & 255);
		return;
		IL_00AD:
		goto IL_0074;
		IL_00AF:
		this.ᜀ(num & 8191);
	}

	// Token: 0x060023D3 RID: 9171 RVA: 0x001BBAA8 File Offset: 0x001BAAA8
	protected override void ᜀ(BinaryWriter A_0)
	{
		int num = 5;
		ushort num2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0055;
			case 1:
				num = 3;
				continue;
			case 2:
				IL_00CF:
				goto IL_0057;
			case 3:
				if (this.ᜂ() == spr\u197F.Msopathtype.msopathEscape)
				{
					num = 2;
					continue;
				}
				num2 = (ushort)(((int)this.ᜂ() << 13) | (spr\u197F.Msopathtype)this.ᜀ());
				num = 0;
				continue;
			case 4:
				goto IL_00AB;
			}
			if (this.ᜂ() != spr\u197F.Msopathtype.msopathClientEscape)
			{
				num = 1;
				continue;
			}
			IL_0057:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00CF;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				num2 = (ushort)(((int)this.ᜂ() << 13) | (spr\u197F.Msopathtype)((int)this.ᜁ() << 8) | (spr\u197F.Msopathtype)this.ᜀ());
				num = 4;
				break;
			}
		}
		IL_0055:
		IL_00AB:
		A_0.Write(num2);
	}

	// Token: 0x04001DFC RID: 7676
	private new spr\u197F.Msopathtype ᜀ;

	// Token: 0x04001DFD RID: 7677
	private spr\u197F.Msopathescape ᜁ;

	// Token: 0x04001DFE RID: 7678
	private int ᜂ;

	// Token: 0x02000525 RID: 1317
	internal enum Msopathtype
	{
		// Token: 0x04001E00 RID: 7680
		msopathLineTo,
		// Token: 0x04001E01 RID: 7681
		msopathCurveTo,
		// Token: 0x04001E02 RID: 7682
		msopathMoveTo,
		// Token: 0x04001E03 RID: 7683
		msopathClose,
		// Token: 0x04001E04 RID: 7684
		msopathEnd,
		// Token: 0x04001E05 RID: 7685
		msopathEscape,
		// Token: 0x04001E06 RID: 7686
		msopathClientEscape
	}

	// Token: 0x02000526 RID: 1318
	internal enum Msopathescape
	{
		// Token: 0x04001E08 RID: 7688
		msopathEscapeExtension,
		// Token: 0x04001E09 RID: 7689
		msopathEscapeAngleEllipseTo,
		// Token: 0x04001E0A RID: 7690
		msopathEscapeAngleEllipse,
		// Token: 0x04001E0B RID: 7691
		msopathEscapeArcTo,
		// Token: 0x04001E0C RID: 7692
		msopathEscapeArc,
		// Token: 0x04001E0D RID: 7693
		msopathEscapeClockwiseArcTo,
		// Token: 0x04001E0E RID: 7694
		msopathEscapeClockwiseArc,
		// Token: 0x04001E0F RID: 7695
		msopathEscapeEllipticalQuadrantX,
		// Token: 0x04001E10 RID: 7696
		msopathEscapeEllipticalQuadrantY,
		// Token: 0x04001E11 RID: 7697
		msopathEscapeQuadraticBezier,
		// Token: 0x04001E12 RID: 7698
		msopathEscapeNoFill,
		// Token: 0x04001E13 RID: 7699
		msopathEscapeNoLine,
		// Token: 0x04001E14 RID: 7700
		msopathEscapeAutoLine,
		// Token: 0x04001E15 RID: 7701
		msopathEscapeAutoCurve,
		// Token: 0x04001E16 RID: 7702
		msopathEscapeCornerLine,
		// Token: 0x04001E17 RID: 7703
		msopathEscapeCornerCurve,
		// Token: 0x04001E18 RID: 7704
		msopathEscapeSmoothLine,
		// Token: 0x04001E19 RID: 7705
		msopathEscapeSmoothCurve,
		// Token: 0x04001E1A RID: 7706
		msopathEscapeSymmetricLine,
		// Token: 0x04001E1B RID: 7707
		msopathEscapeSymmetricCurve,
		// Token: 0x04001E1C RID: 7708
		msopathEscapeFreeform,
		// Token: 0x04001E1D RID: 7709
		msopathEscapeFillColor,
		// Token: 0x04001E1E RID: 7710
		msopathEscapeLineColor
	}
}
