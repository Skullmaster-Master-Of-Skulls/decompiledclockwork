using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Fills;

// Token: 0x020009E6 RID: 2534
internal class spr\u22E5 : spr\u1CE5
{
	// Token: 0x06004DFA RID: 19962 RVA: 0x003F1570 File Offset: 0x003F0570
	public sprᥳ ᜁ()
	{
		for (;;)
		{
			IL_0000:
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_006F;
				case 2:
					this.ᜀ = new sprᥳ();
					num = 0;
					continue;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0000;
				default:
					if (false)
					{
					}
					if (this.ᜀ != null)
					{
						goto IL_0071;
					}
					num = 2;
					break;
				}
			}
		}
		IL_006F:
		IL_0071:
		return this.ᜀ;
	}

	// Token: 0x06004DFB RID: 19963 RVA: 0x003F15F4 File Offset: 0x003F05F4
	public void ᜀ(sprᥳ A_0)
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

	// Token: 0x06004DFC RID: 19964 RVA: 0x003F1638 File Offset: 0x003F0638
	[CompilerGenerated]
	public DmlPathShadeType ᜀ()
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

	// Token: 0x06004DFD RID: 19965 RVA: 0x003F167C File Offset: 0x003F067C
	[CompilerGenerated]
	public void ᜀ(DmlPathShadeType A_0)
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

	// Token: 0x06004DFE RID: 19966 RVA: 0x003F16C0 File Offset: 0x003F06C0
	public spr\u1CE5 ᜂ()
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
		spr\u22E5 spr_u22E = new spr\u22E5();
		spr_u22E.ᜀ(this.ᜀ());
		spr_u22E.ᜀ(this.ᜁ().ᜁ());
		return spr_u22E;
	}

	// Token: 0x06004DFF RID: 19967 RVA: 0x003F1720 File Offset: 0x003F0720
	public spr\u1F58 ᜀ(RectangleF A_0, sprᶃ A_1, bool A_2)
	{
		spr\u1D5C spr_u1D5C;
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0068:
			if (!A_2)
			{
				return spr_u1D5C;
			}
			num = 2;
			break;
		default:
			if (false)
			{
			}
			goto IL_0042;
		}
		PointF pointF;
		for (;;)
		{
			IL_001E:
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				goto IL_0068;
			case 1:
				goto IL_008A;
			case 2:
				spr_u1D5C.ᜀ(spr\u25B3.ᜀ(A_1, pointF));
				num = 1;
				continue;
			}
			goto IL_0042;
		}
		IL_008A:
		return spr_u1D5C;
		IL_0042:
		pointF = this.ᜀ(A_1.ᜀ());
		spr\u1B70 spr_u1B = this.ᜀ(A_1, A_0);
		spr_u1D5C = new spr\u1D5C(spr_u1B, pointF);
		num = 0;
		goto IL_001E;
	}

	// Token: 0x06004E00 RID: 19968 RVA: 0x003F17BC File Offset: 0x003F07BC
	public bool ᜃ()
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
		return true;
	}

	// Token: 0x06004E01 RID: 19969 RVA: 0x003F17F8 File Offset: 0x003F07F8
	private spr\u25FD ᜀ(RectangleF A_0, RectangleF A_1)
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
		spr\u25FD spr_u25FD = new spr\u25FD();
		spr_u25FD.ᜀ(-A_0.X, -A_0.Y, MatrixOrder.Append);
		spr_u25FD.ᜁ(A_1.Width / A_0.Width, A_1.Height / A_0.Height, MatrixOrder.Append);
		spr_u25FD.ᜀ(A_1.X, A_1.Y, MatrixOrder.Append);
		return spr_u25FD;
	}

	// Token: 0x06004E02 RID: 19970 RVA: 0x003F188C File Offset: 0x003F088C
	private PointF ᜀ(RectangleF A_0)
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
		RectangleF rectangleF = this.ᜁ().ᜀ(A_0);
		return new PointF(rectangleF.Left + rectangleF.Width / 2f, rectangleF.Top + rectangleF.Height / 2f);
	}

	// Token: 0x06004E03 RID: 19971 RVA: 0x003F1904 File Offset: 0x003F0904
	private spr\u1B70 ᜀ(sprᶃ A_0, RectangleF A_1)
	{
		spr\u1B70 spr_u1B;
		for (;;)
		{
			DmlPathShadeType dmlPathShadeType = this.ᜀ();
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0065;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004B;
					default:
						goto IL_008D;
					}
					break;
				case 2:
					goto IL_00A0;
				case 3:
					goto IL_00C3;
				case 4:
					num = 2;
					continue;
				case 5:
					switch (dmlPathShadeType)
					{
					case DmlPathShadeType.Shape:
						spr_u1B = this.ᜁ(A_0);
						num = 3;
						continue;
					case DmlPathShadeType.Circle:
						spr_u1B = this.ᜀ(A_0);
						num = 1;
						continue;
					case DmlPathShadeType.Rectangle:
						spr_u1B = this.ᜂ(A_0);
						num = 0;
						continue;
					}
					goto IL_004B;
				}
				break;
				IL_004B:
				num = 4;
			}
		}
		IL_0065:
		goto IL_00C5;
		IL_008D:
		if (false)
		{
		}
		goto IL_00C5;
		IL_00A0:
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException();
		IL_00C3:
		IL_00C5:
		this.ᜀ(A_0, spr_u1B, A_1);
		return spr_u1B;
	}

	// Token: 0x06004E04 RID: 19972 RVA: 0x003F19E0 File Offset: 0x003F09E0
	private spr\u1B70 ᜂ(sprᶃ A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		spr\u1B70 spr_u1B = new spr\u1B70();
		spr_u1B.ᜁ(spr\u1926.ᜀ(A_0.ᜀ()));
		return spr_u1B;
	}

	// Token: 0x06004E05 RID: 19973 RVA: 0x003F1A34 File Offset: 0x003F0A34
	private spr\u1B70 ᜁ(sprᶃ A_0)
	{
		int num = 3;
		spr\u1B70 spr_u1B;
		for (;;)
		{
			switch (num)
			{
			case 0:
				spr_u1B = new spr\u1B70();
				num = 1;
				continue;
			case 1:
				goto IL_0068;
			case 2:
				goto IL_0058;
			}
			if (A_0.ᜆ() == null)
			{
				if (true)
				{
				}
				num = 0;
			}
			else
			{
				spr_u1B = A_0.ᜆ().ᜀ();
				num = 2;
			}
		}
		IL_0058:
		return spr_u1B;
		IL_0068:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			break;
		}
		return spr_u1B;
	}

	// Token: 0x06004E06 RID: 19974 RVA: 0x003F1AC8 File Offset: 0x003F0AC8
	private spr\u1B70 ᜀ(sprᶃ A_0)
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
		spr\u1926 spr_u = new spr\u1926();
		RectangleF rectangleF = A_0.ᜀ();
		PointF pointF = new PointF(rectangleF.Left + rectangleF.Width / 2f, rectangleF.Top + rectangleF.Height / 2f);
		float num = (float)Math.Sqrt((double)((rectangleF.Left - pointF.X) * (rectangleF.Left - pointF.X) + (rectangleF.Top - pointF.Y) * (rectangleF.Top - pointF.Y)));
		RectangleF rectangleF2 = new RectangleF(pointF.X - num, pointF.Y - num, num * 2f, num * 2f);
		spr_u.ᜀ(new spr\u220E(rectangleF2));
		spr\u1B70 spr_u1B = new spr\u1B70();
		spr_u1B.ᜁ(spr_u);
		return spr_u1B;
	}

	// Token: 0x06004E07 RID: 19975 RVA: 0x003F1BD0 File Offset: 0x003F0BD0
	private void ᜀ(sprᶃ A_0, spr\u1B70 A_1, RectangleF A_2)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				for (;;)
				{
					spr\u25FD spr_u25FD = this.ᜀ(A_0.ᜀ(), A_2);
					A_1.ᜁ(spr_u25FD);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_006B;
					}
				}
				IL_006B:
				if (false)
				{
				}
				num = 1;
				continue;
			case 1:
				return;
			}
			if (true)
			{
			}
			if (this.ᜀ() == DmlPathShadeType.Shape)
			{
				break;
			}
			num = 0;
		}
	}

	// Token: 0x04003864 RID: 14436
	private sprᥳ ᜀ;

	// Token: 0x04003865 RID: 14437
	[CompilerGenerated]
	private DmlPathShadeType ᜁ;
}
