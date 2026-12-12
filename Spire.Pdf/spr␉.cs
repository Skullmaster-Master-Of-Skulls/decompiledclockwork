using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player.MfObjects;

// Token: 0x020005E1 RID: 1505
internal class spr\u2409
{
	// Token: 0x06002B2D RID: 11053 RVA: 0x00217474 File Offset: 0x00216474
	internal spr\u2409(sprᢎ A_0, spr\u2002 A_1, bool A_2)
	{
		this.ᜂ = A_0;
		this.ᜁ = A_1;
		this.ᜀ = A_2;
		this.ᜃ();
	}

	// Token: 0x06002B2E RID: 11054 RVA: 0x002174A4 File Offset: 0x002164A4
	private bool ᜄ()
	{
		if (this.ᜌ().ᜉ().ᜏ() >= 0f)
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
				break;
			}
			return this.ᜌ().ᜉ().ᜌ() < 0f;
		}
		return true;
	}

	// Token: 0x06002B2F RID: 11055 RVA: 0x00217514 File Offset: 0x00216514
	public spr\u1A1F ᜌ()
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
		return this.ᜎ;
	}

	// Token: 0x06002B30 RID: 11056 RVA: 0x00217558 File Offset: 0x00216558
	public float ᜈ()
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
		return (float)Math.Sign(this.ᜌ().ᜉ().ᜏ());
	}

	// Token: 0x06002B31 RID: 11057 RVA: 0x002175AC File Offset: 0x002165AC
	public float \u1714()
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
		return (float)Math.Sign(this.ᜌ().ᜉ().ᜌ());
	}

	// Token: 0x06002B32 RID: 11058 RVA: 0x00217600 File Offset: 0x00216600
	internal spr\u23F1 \u1716()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.\u1714 == null)
				{
					num = 2;
					continue;
				}
				goto IL_009C;
			case 1:
				goto IL_0036;
			case 2:
				this.\u1714 = this.\u1713.ᜀ(this.ᜟ());
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0073;
				default:
					if (false)
					{
					}
					num = 4;
					continue;
				}
				break;
			case 4:
				goto IL_0073;
			}
			if (this.ᜆ == GdiBinaryRasterOperation.Nop)
			{
				num = 1;
			}
			else
			{
				if (true)
				{
				}
				num = 0;
			}
		}
		IL_0036:
		return null;
		IL_0073:
		IL_009C:
		return this.\u1714;
	}

	// Token: 0x06002B33 RID: 11059 RVA: 0x002176BC File Offset: 0x002166BC
	internal sprᤕ \u171B()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_007B;
			case 1:
				this.ᜇ = this.ᜑ.ᜀ(this.ᜀ());
				num = 0;
				continue;
			}
			if (true)
			{
			}
			if (this.ᜇ != null)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_007B;
			}
			if (false)
			{
			}
			num = 1;
		}
		IL_007B:
		return this.ᜇ;
	}

	// Token: 0x06002B34 RID: 11060 RVA: 0x0021774C File Offset: 0x0021674C
	internal sprῂ \u1713()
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
		return this.\u1712;
	}

	// Token: 0x06002B35 RID: 11061 RVA: 0x00217790 File Offset: 0x00216790
	internal sprᝊ \u171D()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜍ = this.\u1712.ᜃ();
				num = 1;
				continue;
			case 1:
				goto IL_0075;
			}
			if (this.ᜍ != null)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0075;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				num = 0;
				break;
			}
		}
		IL_0075:
		return this.ᜍ;
	}

	// Token: 0x06002B36 RID: 11062 RVA: 0x0021781C File Offset: 0x0021681C
	internal spr\u2262 ᜟ()
	{
		if (this.ᜅ == GdiBackgroundMode.Transparent)
		{
			if (true)
			{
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
				break;
			}
			return new spr\u2262(0, this.ᜄ);
		}
		return this.ᜄ;
	}

	// Token: 0x06002B37 RID: 11063 RVA: 0x00217878 File Offset: 0x00216878
	internal void ᜁ(spr\u2262 A_0)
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
		this.ᜄ = A_0;
		this.ᜁ();
	}

	// Token: 0x06002B38 RID: 11064 RVA: 0x002178C0 File Offset: 0x002168C0
	internal GdiBackgroundMode ᜍ()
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
		return this.ᜅ;
	}

	// Token: 0x06002B39 RID: 11065 RVA: 0x00217904 File Offset: 0x00216904
	internal void ᜀ(GdiBackgroundMode A_0)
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
		this.ᜅ = A_0;
		this.ᜁ();
	}

	// Token: 0x06002B3A RID: 11066 RVA: 0x0021794C File Offset: 0x0021694C
	internal spr\u2262 \u1717()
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
		return this.\u1718;
	}

	// Token: 0x06002B3B RID: 11067 RVA: 0x00217990 File Offset: 0x00216990
	internal void ᜀ(spr\u2262 A_0)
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
		this.\u1718 = A_0;
	}

	// Token: 0x06002B3C RID: 11068 RVA: 0x002179D4 File Offset: 0x002169D4
	internal GdiTextAlign \u1715()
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
		return this.\u1717;
	}

	// Token: 0x06002B3D RID: 11069 RVA: 0x00217A18 File Offset: 0x00216A18
	internal void ᜀ(GdiTextAlign A_0)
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
		this.\u1717 = A_0;
	}

	// Token: 0x06002B3E RID: 11070 RVA: 0x00217A5C File Offset: 0x00216A5C
	internal GdiFillMode ᜅ()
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
		return this.ᜌ;
	}

	// Token: 0x06002B3F RID: 11071 RVA: 0x00217AA0 File Offset: 0x00216AA0
	internal void ᜀ(GdiFillMode A_0)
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
		this.ᜌ = A_0;
	}

	// Token: 0x06002B40 RID: 11072 RVA: 0x00217AE4 File Offset: 0x00216AE4
	internal GdiIcmMode ᜑ()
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
		return this.ᜏ;
	}

	// Token: 0x06002B41 RID: 11073 RVA: 0x00217B28 File Offset: 0x00216B28
	internal void ᜀ(GdiIcmMode A_0)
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
		this.ᜏ = A_0;
	}

	// Token: 0x06002B42 RID: 11074 RVA: 0x00217B6C File Offset: 0x00216B6C
	internal GdiBinaryRasterOperation ᜉ()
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
		return this.ᜆ;
	}

	// Token: 0x06002B43 RID: 11075 RVA: 0x00217BB0 File Offset: 0x00216BB0
	internal void ᜀ(GdiBinaryRasterOperation A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 2:
				this.ᜆ = A_0;
				this.\u1714 = null;
				if (true)
				{
				}
				num = 0;
				continue;
			}
			if (A_0 == this.ᜆ)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (false)
				{
				}
				num = 2;
				break;
			}
		}
	}

	// Token: 0x06002B44 RID: 11076 RVA: 0x00217C34 File Offset: 0x00216C34
	internal GdiStretchBltMode ᜐ()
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
		return this.\u1716;
	}

	// Token: 0x06002B45 RID: 11077 RVA: 0x00217C78 File Offset: 0x00216C78
	internal void ᜀ(GdiStretchBltMode A_0)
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
		this.\u1716 = A_0;
	}

	// Token: 0x06002B46 RID: 11078 RVA: 0x00217CBC File Offset: 0x00216CBC
	internal int ᜊ()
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
		return this.ᜈ;
	}

	// Token: 0x06002B47 RID: 11079 RVA: 0x00217D00 File Offset: 0x00216D00
	internal void ᜀ(int A_0)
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
		this.ᜈ = A_0;
	}

	// Token: 0x06002B48 RID: 11080 RVA: 0x00217D44 File Offset: 0x00216D44
	internal GdiInterpolationMode \u1712()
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
		return this.ᜐ;
	}

	// Token: 0x06002B49 RID: 11081 RVA: 0x00217D88 File Offset: 0x00216D88
	internal void ᜀ(GdiInterpolationMode A_0)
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
		this.ᜐ = A_0;
	}

	// Token: 0x06002B4A RID: 11082 RVA: 0x00217DCC File Offset: 0x00216DCC
	internal GdiCompositingMode \u171C()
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
		return this.ᜊ;
	}

	// Token: 0x06002B4B RID: 11083 RVA: 0x00217E10 File Offset: 0x00216E10
	internal void ᜀ(GdiCompositingMode A_0)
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
		this.ᜊ = A_0;
	}

	// Token: 0x06002B4C RID: 11084 RVA: 0x00217E54 File Offset: 0x00216E54
	internal GdiCompositingQuality ᜇ()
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
		return this.ᜋ;
	}

	// Token: 0x06002B4D RID: 11085 RVA: 0x00217E98 File Offset: 0x00216E98
	internal void ᜀ(GdiCompositingQuality A_0)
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
		this.ᜋ = A_0;
	}

	// Token: 0x06002B4E RID: 11086 RVA: 0x00217EDC File Offset: 0x00216EDC
	internal GdiTextRenderingHint \u171E()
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
		return this.\u171A;
	}

	// Token: 0x06002B4F RID: 11087 RVA: 0x00217F20 File Offset: 0x00216F20
	internal void ᜀ(GdiTextRenderingHint A_0)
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
		this.\u171A = A_0;
	}

	// Token: 0x06002B50 RID: 11088 RVA: 0x00217F64 File Offset: 0x00216F64
	internal int \u1718()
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
		return this.\u1719;
	}

	// Token: 0x06002B51 RID: 11089 RVA: 0x00217FA8 File Offset: 0x00216FA8
	internal void ᜂ(int A_0)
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
		this.\u1719 = A_0;
	}

	// Token: 0x06002B52 RID: 11090 RVA: 0x00217FEC File Offset: 0x00216FEC
	internal GdiPixelOffsetMode \u171A()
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
		return this.\u1715;
	}

	// Token: 0x06002B53 RID: 11091 RVA: 0x00218030 File Offset: 0x00217030
	internal void ᜀ(GdiPixelOffsetMode A_0)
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
		this.\u1715 = A_0;
	}

	// Token: 0x06002B54 RID: 11092 RVA: 0x00218074 File Offset: 0x00217074
	internal int ᜋ()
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

	// Token: 0x06002B55 RID: 11093 RVA: 0x002180B8 File Offset: 0x002170B8
	internal void ᜄ(int A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x06002B56 RID: 11094 RVA: 0x002180FC File Offset: 0x002170FC
	internal spr\u1B70 ᜆ()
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
		return this.ᜉ.ᜅ();
	}

	// Token: 0x06002B57 RID: 11095 RVA: 0x00218144 File Offset: 0x00217144
	public SizeF ᜀ(string A_0)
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
		SizeF sizeF = this.\u171D().ᜃ(A_0);
		return new SizeF(sizeF.Width + (float)(spr\u2333.ᜀ(A_0) * this.ᜈ), sizeF.Height);
	}

	// Token: 0x06002B58 RID: 11096 RVA: 0x002181B0 File Offset: 0x002171B0
	internal void ᜁ(int A_0)
	{
		int num = 17;
		spr\u1D6A spr_u1D6A;
		for (;;)
		{
			IL_0025:
			spr_u1D6A = this.ᜂ.ᜀ(A_0);
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					goto IL_0126;
				case 2:
					return;
				case 3:
				{
					MfGdiObjectType mfGdiObjectType;
					switch (mfGdiObjectType)
					{
					case MfGdiObjectType.Brush:
						goto IL_0054;
					case MfGdiObjectType.Pen:
						goto IL_0083;
					case MfGdiObjectType.Path:
					case MfGdiObjectType.Image:
					case MfGdiObjectType.StringFormat:
					case MfGdiObjectType.ImageAttributes:
					case MfGdiObjectType.PatternBrush:
						goto IL_00F2;
					case MfGdiObjectType.Region:
					case MfGdiObjectType.Palette:
					case MfGdiObjectType.Current:
						return;
					case MfGdiObjectType.Font:
						goto IL_0107;
					default:
						num2 = 0;
						continue;
					}
					break;
				}
				case 4:
				{
					if (spr_u1D6A == null)
					{
						num2 = 2;
						continue;
					}
					MfGdiObjectType mfGdiObjectType = spr_u1D6A.ᜀ();
					if (true)
					{
					}
					num2 = 3;
					continue;
				}
				}
				goto IL_0025;
			}
			IL_0054:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_006A;
			}
		}
		return;
		IL_006A:
		if (false)
		{
		}
		this.ᜑ = (spr\u1BAD)spr_u1D6A;
		this.ᜁ();
		return;
		IL_0083:
		this.\u1713 = (sprᠨ)spr_u1D6A;
		this.\u1714 = null;
		return;
		IL_00F2:
		throw new InvalidOperationException(PdfNamedAction.b("\uda8eﾐ\uf892ﮔ\uf896\uee98\uf59a붜\ud89e\ue5a0\ueaa2薤좦쮨솪좬첮얰鎲솴캶즸\udeba鎼", num));
		IL_0107:
		this.\u1712 = (sprῂ)spr_u1D6A;
		this.ᜍ = null;
		return;
		IL_0126:
		goto IL_00F2;
	}

	// Token: 0x06002B59 RID: 11097 RVA: 0x002182E8 File Offset: 0x002172E8
	internal spr\u2409 ᜏ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0079:
			num = 0;
			break;
		default:
			if (false)
			{
			}
			goto IL_0030;
		}
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				goto IL_0081;
			case 1:
				goto IL_005C;
			case 2:
				if (true)
				{
				}
				if (this.ᜎ != null)
				{
					num = 1;
					continue;
				}
				goto IL_0083;
			}
			goto IL_0030;
		}
		IL_005C:
		spr\u2409 spr_u;
		spr_u.ᜎ = this.ᜎ.ᜈ();
		goto IL_0079;
		IL_0081:
		IL_0083:
		spr_u.ᜉ = this.ᜉ.ᜁ();
		return spr_u;
		IL_0030:
		spr_u = (spr\u2409)base.MemberwiseClone();
		num = 2;
		goto IL_001E;
	}

	// Token: 0x06002B5A RID: 11098 RVA: 0x0021838C File Offset: 0x0021738C
	internal sprᤕ ᜃ(int A_0)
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
		spr\u1BAD spr_u1BAD = (spr\u1BAD)this.ᜂ.ᜀ(A_0);
		return spr_u1BAD.ᜀ(this.ᜀ());
	}

	// Token: 0x06002B5B RID: 11099 RVA: 0x002183E8 File Offset: 0x002173E8
	internal spr\u25FD ᜀ(PointF A_0, SizeF A_1, GdiGraphicsMode A_2, float A_3, float A_4)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00EF:
			num = 0;
			break;
		default:
			if (false)
			{
			}
			goto IL_0030;
		}
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				goto IL_00FA;
			case 1:
				if (A_2 == GdiGraphicsMode.Compatible)
				{
					num = 2;
					continue;
				}
				goto IL_00FC;
			case 2:
				goto IL_00D8;
			}
			goto IL_0030;
		}
		IL_00D8:
		spr\u25FD spr_u25FD;
		this.ᜀ(spr_u25FD, A_3, A_4);
		goto IL_00EF;
		IL_00FA:
		IL_00FC:
		PointF pointF;
		spr_u25FD.ᜀ(pointF.X, pointF.Y, MatrixOrder.Append);
		return spr_u25FD;
		IL_0030:
		if (true)
		{
		}
		SizeF sizeF = this.ᜀ(A_1);
		spr_u25FD = new spr\u25FD();
		spr_u25FD.ᜀ(sizeF.Width, sizeF.Height, MatrixOrder.Append);
		spr_u25FD.ᜀ(A_0.X, A_0.Y, MatrixOrder.Append);
		spr_u25FD.ᜀ(this.ᜌ().ᜉ(), MatrixOrder.Append);
		pointF = this.ᜌ().ᜉ().ᜀ(A_0);
		spr_u25FD.ᜀ(-pointF.X, -pointF.Y, MatrixOrder.Append);
		spr_u25FD.ᜀ(-this.\u1712.ᜆ(), MatrixOrder.Append);
		num = 1;
		goto IL_001E;
	}

	// Token: 0x06002B5C RID: 11100 RVA: 0x00218508 File Offset: 0x00217508
	private SizeF ᜀ(SizeF A_0)
	{
		switch (0)
		{
		default:
		{
			float num2;
			float num3;
			for (;;)
			{
				GdiTextAlign gdiTextAlign = GdiTextAlign.Center & this.\u1717;
				int num = 4;
				for (;;)
				{
					GdiTextAlign gdiTextAlign2;
					switch (num)
					{
					case 0:
						goto IL_014C;
					case 1:
						if (gdiTextAlign2 != GdiTextAlign.NoUpdateCP)
						{
							num = 13;
							continue;
						}
						num2 = this.\u171D().ᜃ();
						num = 9;
						continue;
					case 2:
						goto IL_00FD;
					case 3:
						goto IL_01BC;
					case 4:
						switch (gdiTextAlign)
						{
						case GdiTextAlign.NoUpdateCP:
						case GdiTextAlign.UpdateCP:
							goto IL_0151;
						case GdiTextAlign.Right:
							num3 = -A_0.Width;
							num = 15;
							continue;
						default:
							num = 12;
							continue;
						}
						break;
					case 5:
						goto IL_0151;
					case 6:
						goto IL_013A;
					case 7:
						num = 5;
						continue;
					case 8:
						num = 16;
						continue;
					case 9:
						goto IL_01BA;
					case 10:
						if (gdiTextAlign != GdiTextAlign.Center)
						{
							num = 7;
							continue;
						}
						num3 = -A_0.Width / 2f;
						num = 3;
						continue;
					case 11:
						if (gdiTextAlign2 != GdiTextAlign.Bottom)
						{
							num = 8;
							continue;
						}
						num2 = -this.\u171D().ᜑ();
						num = 2;
						continue;
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01C6;
						default:
							if (false)
							{
							}
							num = 10;
							continue;
						}
						break;
					case 13:
						num = 11;
						continue;
					case 14:
						num = 6;
						continue;
					case 15:
						goto IL_01BC;
					case 16:
						if (gdiTextAlign2 != GdiTextAlign.Baseline)
						{
							num = 14;
							continue;
						}
						goto IL_013A;
					case 17:
						goto IL_01BC;
					}
					break;
					IL_013A:
					num2 = 0f;
					num = 0;
					continue;
					IL_0151:
					num3 = 0f;
					num = 17;
					continue;
					IL_01C6:
					num = 1;
					continue;
					IL_01BC:
					gdiTextAlign2 = GdiTextAlign.Baseline & this.\u1717;
					goto IL_01C6;
				}
			}
			IL_00FD:
			if (true)
			{
			}
			IL_014C:
			IL_01BA:
			return new SizeF(num3, num2);
		}
		}
	}

	// Token: 0x06002B5D RID: 11101 RVA: 0x00218720 File Offset: 0x00217720
	private void ᜀ(spr\u25FD A_0, float A_1, float A_2)
	{
		for (;;)
		{
			int num = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 1:
					A_0.ᜁ((float)Math.Sign(A_1), (float)Math.Sign(A_2), MatrixOrder.Append);
					num = 2;
					continue;
				case 2:
					goto IL_0053;
				}
				if (!this.ᜄ())
				{
					break;
				}
				num = 1;
			}
			IL_005F:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			default:
				goto IL_0075;
			}
			IL_0053:
			goto IL_005F;
		}
		IL_0075:
		if (false)
		{
		}
	}

	// Token: 0x06002B5E RID: 11102 RVA: 0x002187A8 File Offset: 0x002177A8
	internal spr\u25FD ᜀ(PointF A_0, GdiGraphicsMode A_1, float A_2, float A_3)
	{
		spr\u25FD spr_u25FD;
		for (;;)
		{
			for (;;)
			{
				spr_u25FD = new spr\u25FD();
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						float num2;
						spr_u25FD.ᜁ(((!this.ᜄ()) ? ((float)Math.Sign(A_2)) : 1f) * num2, (!this.ᜄ()) ? ((float)Math.Sign(A_3)) : 1f, MatrixOrder.Append);
						num = 1;
						continue;
					}
					case 1:
						goto IL_00C0;
					case 2:
					{
						float num2 = Math.Abs(A_3 / A_2);
						num = 0;
						continue;
					}
					case 3:
						if (A_1 != GdiGraphicsMode.Compatible)
						{
							goto IL_00C2;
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
							if (true)
							{
							}
							num = 2;
							continue;
						}
						break;
					}
					break;
				}
			}
		}
		IL_00C0:
		IL_00C2:
		spr_u25FD.ᜀ(A_0.X, A_0.Y, MatrixOrder.Append);
		return spr_u25FD;
	}

	// Token: 0x06002B5F RID: 11103 RVA: 0x00218890 File Offset: 0x00217890
	private void ᜃ()
	{
		int num = 18;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜅ = GdiBackgroundMode.Opaque;
		this.ᜄ = spr\u2262.ឌ;
		this.\u1718 = spr\u2262.ᜋ;
		this.\u1717 = GdiTextAlign.NoUpdateCP;
		this.ᜈ = 0;
		this.ᜌ = GdiFillMode.Alternate;
		this.ᜏ = GdiIcmMode.Off;
		this.ᜆ = GdiBinaryRasterOperation.CopyPen;
		this.\u1716 = GdiStretchBltMode.ColorOnColor;
		this.ᜐ = GdiInterpolationMode.Default;
		this.ᜊ = GdiCompositingMode.SourceCopy;
		this.ᜋ = GdiCompositingQuality.Default;
		this.\u171A = GdiTextRenderingHint.SystemDefault;
		this.\u1715 = GdiPixelOffsetMode.GdiDefault;
		this.\u1719 = 4;
		this.ᜃ = 1;
		this.ᜉ = new spr\u24D9(this.ᜁ.ᜍ());
		this.\u1713 = new sprᠨ();
		this.ᜑ = new spr\u1BAD();
		this.\u1712 = new sprῂ();
		this.\u1714 = new spr\u23F1(this.\u1718);
		this.\u1714.ᜀ(LineCap.Round);
		this.\u1714.ᜁ(LineCap.Round);
		this.\u1714.ᜀ(LineJoin.Round);
		this.ᜇ = new spr\u253E(this.ᜄ);
		this.ᜍ = spr\u1ABE.ᜁ().ᜀ(PdfNamedAction.b("\udd8fﮑ\uf793\ue495\uf797\ue999\uf39b\uf89d풟芡\uf7a3장욧\ud9a9貫ﶭ햯삱\uddb3킵", num), 12f, FontStyle.Regular);
		this.ᜎ = (this.ᜀ ? new spr᱑(this.ᜁ.ᜋ(), this.ᜁ.ᜅ(), this.ᜁ.ᜈ()) : new spr᱓(this.ᜁ.ᜋ(), this.ᜂ(), this.ᜁ.ᜌ(), this.ᜁ.ᜉ(), this.ᜁ.ᜆ()));
	}

	// Token: 0x06002B60 RID: 11104 RVA: 0x00218A60 File Offset: 0x00217A60
	private PointF ᜂ()
	{
		if (!this.ᜁ.ᜎ())
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				return default(PointF);
			}
		}
		if (true)
		{
		}
		return this.ᜁ.ᜍ().Location;
	}

	// Token: 0x06002B61 RID: 11105 RVA: 0x00218AC8 File Offset: 0x00217AC8
	private void ᜁ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				num = 2;
				continue;
			case 2:
				if (true)
				{
				}
				if (this.ᜑ.ᜅ() != GdiBrushStyle.Hatched)
				{
					goto IL_00C8;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003D;
				default:
					if (false)
					{
					}
					num = 4;
					continue;
				}
				break;
			case 3:
				this.ᜑ.ᜀ((this.ᜍ() == GdiBackgroundMode.Opaque) ? this.ᜄ : spr\u2262.ទ);
				num = 5;
				continue;
			case 4:
				goto IL_003D;
			case 5:
				goto IL_00C6;
			}
			if (this.ᜑ != null)
			{
				num = 1;
				continue;
			}
			break;
			IL_003D:
			num = 3;
		}
		IL_00C6:
		IL_00C8:
		this.ᜇ = null;
	}

	// Token: 0x06002B62 RID: 11106 RVA: 0x00218BA4 File Offset: 0x00217BA4
	private spr\u25FD ᜀ()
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
		spr\u25FD spr_u25FD = this.ᜌ().ᜉ().\u1713();
		spr_u25FD.ᜁ(this.ᜁ.ᜉ(), this.ᜁ.ᜆ());
		return spr_u25FD;
	}

	// Token: 0x06002B63 RID: 11107 RVA: 0x00218C10 File Offset: 0x00217C10
	internal void ᜀ(RectangleF A_0)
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
		Region region = new Region(A_0);
		region.Transform(spr\u20AD.ᜁ(this.ᜌ().ᜉ()));
		this.ᜉ.ᜀ(region, GdiRegionMode.And);
	}

	// Token: 0x06002B64 RID: 11108 RVA: 0x00218C78 File Offset: 0x00217C78
	internal void ᜁ(RectangleF A_0)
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
		Region region = new Region(A_0);
		region.Transform(spr\u20AD.ᜁ(this.ᜌ().ᜉ()));
		this.ᜉ.ᜀ(region, GdiRegionMode.Diff);
	}

	// Token: 0x06002B65 RID: 11109 RVA: 0x00218CE0 File Offset: 0x00217CE0
	internal void ᜀ(spr\u1B70 A_0, GdiRegionMode A_1)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_008C:
			num = 2;
			break;
		default:
			if (false)
			{
			}
			goto IL_0030;
		}
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				goto IL_006F;
			case 1:
				if (spr\u25FD.ᜀ(A_0.ᜂ(), null))
				{
					num = 0;
					continue;
				}
				goto IL_0096;
			case 2:
				goto IL_0094;
			}
			goto IL_0030;
		}
		IL_006F:
		Region region;
		region.Transform(spr\u20AD.ᜁ(A_0.ᜂ()));
		goto IL_008C;
		IL_0094:
		IL_0096:
		this.ᜉ.ᜀ(region, A_1);
		return;
		IL_0030:
		if (true)
		{
		}
		spr\u22F8 spr_u22F = new spr\u22F8();
		A_0.ᜀ(spr_u22F);
		region = new Region(spr_u22F.ᜀ());
		num = 1;
		goto IL_001E;
	}

	// Token: 0x06002B66 RID: 11110 RVA: 0x00218D90 File Offset: 0x00217D90
	internal void ᜀ(Region A_0, GdiRegionMode A_1)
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
		this.ᜉ.ᜀ(A_0, A_1);
	}

	// Token: 0x06002B67 RID: 11111 RVA: 0x00218DD8 File Offset: 0x00217DD8
	internal void ᜎ()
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
		this.ᜉ.ᜃ();
	}

	// Token: 0x06002B68 RID: 11112 RVA: 0x00218E20 File Offset: 0x00217E20
	internal void ᜁ(SizeF A_0)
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
		PointF pointF = this.ᜌ().ᜉ().ᜀ(new PointF(A_0.Width, A_0.Height));
		this.ᜉ.ᜀ(pointF);
	}

	// Token: 0x06002B69 RID: 11113 RVA: 0x00218E8C File Offset: 0x00217E8C
	internal void \u1719()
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
		this.ᜉ.ᜂ();
	}

	// Token: 0x0400229A RID: 8858
	private readonly bool ᜀ;

	// Token: 0x0400229B RID: 8859
	private readonly spr\u2002 ᜁ;

	// Token: 0x0400229C RID: 8860
	private readonly sprᢎ ᜂ;

	// Token: 0x0400229D RID: 8861
	private int ᜃ;

	// Token: 0x0400229E RID: 8862
	private spr\u2262 ᜄ;

	// Token: 0x0400229F RID: 8863
	private GdiBackgroundMode ᜅ;

	// Token: 0x040022A0 RID: 8864
	private GdiBinaryRasterOperation ᜆ;

	// Token: 0x040022A1 RID: 8865
	private sprᤕ ᜇ;

	// Token: 0x040022A2 RID: 8866
	private int ᜈ;

	// Token: 0x040022A3 RID: 8867
	private spr\u24D9 ᜉ;

	// Token: 0x040022A4 RID: 8868
	private GdiCompositingMode ᜊ;

	// Token: 0x040022A5 RID: 8869
	private GdiCompositingQuality ᜋ;

	// Token: 0x040022A6 RID: 8870
	private GdiFillMode ᜌ;

	// Token: 0x040022A7 RID: 8871
	private sprᝊ ᜍ;

	// Token: 0x040022A8 RID: 8872
	private spr\u1A1F ᜎ;

	// Token: 0x040022A9 RID: 8873
	private GdiIcmMode ᜏ;

	// Token: 0x040022AA RID: 8874
	private GdiInterpolationMode ᜐ;

	// Token: 0x040022AB RID: 8875
	private spr\u1BAD ᜑ;

	// Token: 0x040022AC RID: 8876
	private sprῂ \u1712;

	// Token: 0x040022AD RID: 8877
	private sprᠨ \u1713;

	// Token: 0x040022AE RID: 8878
	private spr\u23F1 \u1714;

	// Token: 0x040022AF RID: 8879
	private GdiPixelOffsetMode \u1715;

	// Token: 0x040022B0 RID: 8880
	private GdiStretchBltMode \u1716;

	// Token: 0x040022B1 RID: 8881
	private GdiTextAlign \u1717;

	// Token: 0x040022B2 RID: 8882
	private spr\u2262 \u1718;

	// Token: 0x040022B3 RID: 8883
	private int \u1719;

	// Token: 0x040022B4 RID: 8884
	private GdiTextRenderingHint \u171A;
}
