using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using Spire.Pdf.Actions;
using Spire.Pdf.Native;

// Token: 0x020008A9 RID: 2217
internal class sprᱞ : IDisposable
{
	// Token: 0x060044AE RID: 17582 RVA: 0x003701C0 File Offset: 0x0036F1C0
	public sprᱞ(SizeF A_0)
	{
		this.ᜍ = new Bitmap(1, 1);
		this.ᜎ = A_0.ToPointF();
	}

	// Token: 0x060044AF RID: 17583 RVA: 0x003701F0 File Offset: 0x0036F1F0
	public sprẽ ᜇ()
	{
		int num = 0;
		for (;;)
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
				switch (num)
				{
				case 1:
					goto IL_0065;
				case 2:
					this.ᜁ = new sprẽ();
					goto IL_005D;
				}
				if (this.ᜁ == null)
				{
					num = 2;
					continue;
				}
				goto IL_0071;
			}
			IL_005D:
			num = 1;
		}
		IL_0065:
		IL_0071:
		return this.ᜁ;
	}

	// Token: 0x060044B0 RID: 17584 RVA: 0x00370274 File Offset: 0x0036F274
	public IntPtr ᜏ()
	{
		int num = 2;
		for (;;)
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
				switch (num)
				{
				case 0:
					this.ᜂ = this.\u1714().GetHdc();
					goto IL_006D;
				case 1:
					goto IL_0075;
				}
				if (this.ᜂ == IntPtr.Zero)
				{
					num = 0;
					continue;
				}
				goto IL_0081;
			}
			IL_006D:
			num = 1;
		}
		IL_0075:
		IL_0081:
		return this.ᜂ;
	}

	// Token: 0x060044B1 RID: 17585 RVA: 0x00370308 File Offset: 0x0036F308
	public GraphicsState ᜆ()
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

	// Token: 0x060044B2 RID: 17586 RVA: 0x0037034C File Offset: 0x0036F34C
	public void ᜀ(GraphicsState A_0)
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

	// Token: 0x060044B3 RID: 17587 RVA: 0x00370390 File Offset: 0x0036F390
	public Font ᜐ()
	{
		int num = 0;
		for (;;)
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
				switch (num)
				{
				case 1:
					goto IL_0072;
				case 2:
					if (true)
					{
					}
					this.ᜃ = this.ᜇ().ᜀ(STOCK.DEFAULT_GUI_FONT) as Font;
					goto IL_006A;
				}
				if (this.ᜃ == null)
				{
					num = 2;
					continue;
				}
				goto IL_007E;
			}
			IL_006A:
			num = 1;
		}
		IL_0072:
		IL_007E:
		return this.ᜃ;
	}

	// Token: 0x060044B4 RID: 17588 RVA: 0x00370424 File Offset: 0x0036F424
	public void ᜀ(Font A_0)
	{
		int num = 2;
		for (;;)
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
				switch (num)
				{
				case 0:
					this.ᜃ = A_0;
					goto IL_005A;
				case 1:
					return;
				}
				if (this.ᜃ != A_0)
				{
					num = 0;
					continue;
				}
				return;
			}
			IL_005A:
			num = 1;
		}
	}

	// Token: 0x060044B5 RID: 17589 RVA: 0x003704A0 File Offset: 0x0036F4A0
	public Brush ᜅ()
	{
		int num = 2;
		for (;;)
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
				switch (num)
				{
				case 0:
					goto IL_0072;
				case 1:
					this.ᜄ = this.ᜇ().ᜀ(STOCK.DC_BRUSH) as Brush;
					goto IL_006A;
				}
				if (this.ᜄ == null)
				{
					num = 1;
					continue;
				}
				goto IL_007E;
			}
			IL_006A:
			num = 0;
		}
		IL_0072:
		IL_007E:
		return this.ᜄ;
	}

	// Token: 0x060044B6 RID: 17590 RVA: 0x00370534 File Offset: 0x0036F534
	public void ᜀ(Brush A_0)
	{
		int num = 0;
		for (;;)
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
				switch (num)
				{
				case 1:
					return;
				case 2:
					this.ᜄ = A_0;
					goto IL_005A;
				}
				if (this.ᜄ != A_0)
				{
					if (true)
					{
					}
					num = 2;
					continue;
				}
				return;
			}
			IL_005A:
			num = 1;
		}
	}

	// Token: 0x060044B7 RID: 17591 RVA: 0x003705B0 File Offset: 0x0036F5B0
	public Pen ᜂ()
	{
		int num = 1;
		for (;;)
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
				switch (num)
				{
				case 0:
					this.ᜅ = this.ᜇ().ᜀ(STOCK.DC_PEN) as Pen;
					goto IL_006A;
				case 2:
					goto IL_0072;
				}
				if (this.ᜅ == null)
				{
					num = 0;
					continue;
				}
				goto IL_007E;
			}
			IL_006A:
			num = 2;
		}
		IL_0072:
		IL_007E:
		return this.ᜅ;
	}

	// Token: 0x060044B8 RID: 17592 RVA: 0x00370644 File Offset: 0x0036F644
	public void ᜀ(Pen A_0)
	{
		int num = 0;
		for (;;)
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
				switch (num)
				{
				case 1:
					this.ᜅ = A_0;
					goto IL_0052;
				case 2:
					return;
				}
				if (this.ᜅ != A_0)
				{
					num = 1;
					continue;
				}
				return;
			}
			IL_0052:
			if (true)
			{
			}
			num = 2;
		}
	}

	// Token: 0x060044B9 RID: 17593 RVA: 0x003706C0 File Offset: 0x0036F6C0
	public GraphicsPath ᜎ()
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
		return this.ᜆ;
	}

	// Token: 0x060044BA RID: 17594 RVA: 0x00370704 File Offset: 0x0036F704
	public void ᜀ(GraphicsPath A_0)
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 4;
				continue;
			case 1:
				if (!this.ᜇ().ᜁ(this.ᜆ))
				{
					goto IL_009A;
				}
				goto IL_00D1;
			case 2:
				this.ᜆ.Dispose();
				if (true)
				{
				}
				num = 3;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009A;
				default:
					if (false)
					{
					}
					goto IL_00D1;
				}
				break;
			case 4:
				if (this.ᜆ != null)
				{
					num = 7;
					continue;
				}
				goto IL_00D1;
			case 6:
				return;
			case 7:
				num = 1;
				continue;
			}
			if (this.ᜆ != A_0)
			{
				num = 0;
				continue;
			}
			break;
			IL_009A:
			num = 2;
			continue;
			IL_00D1:
			this.ᜆ = A_0;
			num = 6;
		}
	}

	// Token: 0x060044BB RID: 17595 RVA: 0x003707F8 File Offset: 0x0036F7F8
	public Bitmap ᜊ()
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
		return this.ᜇ;
	}

	// Token: 0x060044BC RID: 17596 RVA: 0x0037083C File Offset: 0x0036F83C
	public void ᜀ(Bitmap A_0)
	{
		int num = 2;
		for (;;)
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
				switch (num)
				{
				case 0:
					this.ᜇ = A_0;
					goto IL_005A;
				case 1:
					return;
				}
				if (this.ᜇ != A_0)
				{
					num = 0;
					continue;
				}
				return;
			}
			IL_005A:
			num = 1;
		}
	}

	// Token: 0x060044BD RID: 17597 RVA: 0x003708B8 File Offset: 0x0036F8B8
	public Graphics \u1714()
	{
		int num = 1;
		for (;;)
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
				switch (num)
				{
				case 0:
					goto IL_006B;
				case 2:
					this.ᜉ = Graphics.FromImage(this.ᜍ);
					goto IL_0063;
				}
				if (true)
				{
				}
				if (this.ᜉ == null)
				{
					num = 2;
					continue;
				}
				goto IL_0077;
			}
			IL_0063:
			num = 0;
		}
		IL_006B:
		IL_0077:
		return this.ᜉ;
	}

	// Token: 0x060044BE RID: 17598 RVA: 0x00370944 File Offset: 0x0036F944
	public PointF ᜃ()
	{
		if (true)
		{
		}
		sprᣪ sprᣪ;
		for (;;)
		{
			IL_001C:
			sprᣪ = default(sprᣪ);
			bool flag = sprᱚ.MoveToEx(this.ᜏ(), 0, 0, ref sprᣪ);
			sprἈ.ᜀ(flag);
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0095:
				num = 0;
				break;
			default:
				if (false)
				{
				}
				num = 2;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00A0;
				case 1:
					goto IL_0069;
				case 2:
					if (flag)
					{
						num = 1;
						continue;
					}
					goto IL_00AC;
				}
				goto IL_001C;
			}
			IL_0069:
			sprᣪ sprᣪ2 = default(sprᣪ);
			flag = sprᱚ.MoveToEx(this.ᜏ(), sprᣪ.ᜀ, sprᣪ.ᜁ, ref sprᣪ2);
			sprἈ.ᜀ(flag);
			goto IL_0095;
		}
		IL_00A0:
		IL_00AC:
		return sprᣪ.ᜀ(sprᣪ);
	}

	// Token: 0x060044BF RID: 17599 RVA: 0x00370A04 File Offset: 0x0036FA04
	public void ᜀ(PointF A_0)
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
		sprᣪ sprᣪ = default(sprᣪ);
		int num = (int)A_0.X;
		int num2 = (int)A_0.Y;
		bool flag = sprᱚ.MoveToEx(this.ᜏ(), num, num2, ref sprᣪ);
		sprἈ.ᜀ(flag);
	}

	// Token: 0x060044C0 RID: 17600 RVA: 0x00370A70 File Offset: 0x0036FA70
	public bool ᜑ()
	{
		if (!this.ᜊ)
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
				return false;
			}
		}
		if (true)
		{
		}
		return this.ᜎ() != null;
	}

	// Token: 0x060044C1 RID: 17601 RVA: 0x00370AC4 File Offset: 0x0036FAC4
	public void ᜀ(bool A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0064;
				default:
					if (false)
					{
					}
					this.ᜊ = A_0;
					num = 1;
					continue;
				}
				break;
			case 1:
				goto IL_0064;
			}
			if (this.ᜊ == A_0)
			{
				break;
			}
			num = 0;
		}
		IL_0064:
		if (true)
		{
		}
	}

	// Token: 0x060044C2 RID: 17602 RVA: 0x00370B40 File Offset: 0x0036FB40
	public AD_ANGLEDIRECTION \u1713()
	{
		int arcDirection;
		for (;;)
		{
			IL_0042:
			arcDirection = sprᱚ.GetArcDirection(this.ᜏ());
			int num = 0;
			for (;;)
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
					switch (num)
					{
					case 0:
						if (arcDirection == 0)
						{
							num = 2;
							continue;
						}
						return (AD_ANGLEDIRECTION)arcDirection;
					case 1:
						return (AD_ANGLEDIRECTION)arcDirection;
					case 2:
						goto IL_0063;
					}
					goto IL_0042;
				}
				IL_0063:
				sprἈ.ᜀ(false);
				num = 1;
			}
		}
		return (AD_ANGLEDIRECTION)arcDirection;
	}

	// Token: 0x060044C3 RID: 17603 RVA: 0x00370BC4 File Offset: 0x0036FBC4
	public void ᜀ(AD_ANGLEDIRECTION A_0)
	{
		for (;;)
		{
			IL_0030:
			int num = sprᱚ.SetArcDirection(this.ᜏ(), (int)A_0);
			int num2 = 2;
			for (;;)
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
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_0062;
					case 2:
						if (num == 0)
						{
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						return;
					}
					goto IL_0030;
				}
				IL_0062:
				sprἈ.ᜀ(false);
				num2 = 0;
			}
		}
	}

	// Token: 0x060044C4 RID: 17604 RVA: 0x00370C48 File Offset: 0x0036FC48
	public TA_TEXT_ALIGN ᜌ()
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
		return (TA_TEXT_ALIGN)sprᱚ.GetTextAlign(this.ᜏ());
	}

	// Token: 0x060044C5 RID: 17605 RVA: 0x00370C90 File Offset: 0x0036FC90
	public void ᜀ(TA_TEXT_ALIGN A_0)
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
		sprᱚ.SetTextAlign(this.ᜏ(), (int)A_0);
	}

	// Token: 0x060044C6 RID: 17606 RVA: 0x00370CD8 File Offset: 0x0036FCD8
	public Color ᜍ()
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
		int textColor = sprᱚ.GetTextColor(this.ᜏ());
		return ColorTranslator.FromWin32(textColor);
	}

	// Token: 0x060044C7 RID: 17607 RVA: 0x00370D28 File Offset: 0x0036FD28
	public void ᜁ(Color A_0)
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
		int num = ColorTranslator.ToWin32(A_0);
		sprᱚ.SetTextColor(this.ᜏ(), num);
	}

	// Token: 0x060044C8 RID: 17608 RVA: 0x00370D78 File Offset: 0x0036FD78
	public Color \u1712()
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
		int bkColor = sprᱚ.GetBkColor(this.ᜏ());
		return ColorTranslator.FromWin32(bkColor);
	}

	// Token: 0x060044C9 RID: 17609 RVA: 0x00370DC8 File Offset: 0x0036FDC8
	public void ᜀ(Color A_0)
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
		int num = ColorTranslator.ToWin32(A_0);
		sprᱚ.SetBkColor(this.ᜏ(), num);
	}

	// Token: 0x060044CA RID: 17610 RVA: 0x00370E18 File Offset: 0x0036FE18
	public FillMode ᜄ()
	{
		FillMode fillMode;
		for (;;)
		{
			IL_0034:
			fillMode = FillMode.Winding;
			int num = sprᱚ.GetPolyFillMode(this.ᜏ());
			int num2 = 1;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return fillMode;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_0066;
					case 1:
						if (num > 0)
						{
							num2 = 3;
							continue;
						}
						sprἈ.ᜀ(false);
						num2 = 0;
						continue;
					case 2:
						return fillMode;
					case 3:
						num = (int)(fillMode = (FillMode)(num - 1));
						num2 = 2;
						continue;
					}
					goto IL_0034;
				}
			}
		}
		IL_0066:
		if (true)
		{
		}
		return fillMode;
	}

	// Token: 0x060044CB RID: 17611 RVA: 0x00370EB0 File Offset: 0x0036FEB0
	public void ᜀ(FillMode A_0)
	{
		for (;;)
		{
			IL_0030:
			int num = (int)(A_0 + 1);
			int num2 = sprᱚ.SetPolyFillMode(this.ᜏ(), num);
			int num3 = 2;
			for (;;)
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
					switch (num3)
					{
					case 0:
						return;
					case 1:
						goto IL_005E;
					case 2:
						if (num2 == 0)
						{
							num3 = 1;
							continue;
						}
						return;
					}
					goto IL_0030;
				}
				IL_005E:
				sprἈ.ᜀ(false);
				if (true)
				{
				}
				num3 = 0;
			}
		}
	}

	// Token: 0x060044CC RID: 17612 RVA: 0x00370F38 File Offset: 0x0036FF38
	public PointF ᜈ()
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
		return this.ᜎ;
	}

	// Token: 0x060044CD RID: 17613 RVA: 0x00370F7C File Offset: 0x0036FF7C
	public float ᜋ()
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

	// Token: 0x060044CE RID: 17614 RVA: 0x00370FC0 File Offset: 0x0036FFC0
	public void ᜀ(float A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					this.ᜋ = A_0;
					num = 0;
					continue;
				}
				break;
			}
			if (this.ᜋ == A_0)
			{
				break;
			}
			num = 2;
		}
	}

	// Token: 0x060044CF RID: 17615 RVA: 0x0037103C File Offset: 0x0037003C
	private Stack ᜁ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006F;
				default:
					if (false)
					{
					}
					this.ᜌ = new Stack();
					num = 1;
					continue;
				}
				break;
			case 1:
				goto IL_006F;
			}
			if (true)
			{
			}
			if (this.ᜌ != null)
			{
				break;
			}
			num = 0;
		}
		IL_006F:
		return this.ᜌ;
	}

	// Token: 0x060044D0 RID: 17616 RVA: 0x003710C0 File Offset: 0x003700C0
	public void ᜉ()
	{
		int num = 8;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_02F5;
			case 1:
				goto IL_0271;
			case 2:
				if (!this.ᜇ().ᜁ(this.ᜅ()))
				{
					num = 25;
					continue;
				}
				goto IL_01C9;
			case 3:
				goto IL_01C9;
			case 4:
				goto IL_01A3;
			case 5:
				this.ᜍ.Dispose();
				this.ᜍ = null;
				num = 4;
				continue;
			case 6:
				num = 2;
				continue;
			case 7:
				if (this.ᜅ() != null)
				{
					num = 6;
					continue;
				}
				goto IL_01C9;
			case 9:
				goto IL_022E;
			case 10:
				if (!this.ᜇ().ᜁ(this.ᜐ()))
				{
					num = 21;
					continue;
				}
				goto IL_02D2;
			case 11:
				if (this.ᜂ() != null)
				{
					num = 12;
					continue;
				}
				goto IL_02F5;
			case 12:
				num = 30;
				continue;
			case 13:
				if (this.ᜉ != null)
				{
					num = 16;
					continue;
				}
				goto IL_022E;
			case 14:
				num = 10;
				continue;
			case 15:
				if (!this.ᜇ().ᜁ(this.ᜎ()))
				{
					num = 20;
					continue;
				}
				goto IL_0173;
			case 16:
				this.ᜉ.ReleaseHdc(this.ᜂ);
				this.ᜉ.Dispose();
				this.ᜉ = null;
				this.ᜍ.Dispose();
				num = 9;
				continue;
			case 17:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_02CD;
				default:
					if (false)
					{
					}
					if (this.ᜎ() != null)
					{
						if (true)
						{
						}
						num = 26;
						continue;
					}
					goto IL_0173;
				}
				break;
			case 18:
				if (this.ᜌ != null)
				{
					num = 29;
					continue;
				}
				goto IL_038F;
			case 19:
				this.ᜂ().Dispose();
				num = 0;
				continue;
			case 20:
				this.ᜎ().Dispose();
				num = 22;
				continue;
			case 21:
				goto IL_02CD;
			case 22:
				goto IL_0173;
			case 23:
				num = 13;
				continue;
			case 24:
				if (this.ᜍ != null)
				{
					num = 5;
					continue;
				}
				goto IL_01A3;
			case 25:
				this.ᜅ().Dispose();
				num = 3;
				continue;
			case 26:
				num = 15;
				continue;
			case 27:
				goto IL_02D2;
			case 28:
				if (this.ᜂ != IntPtr.Zero)
				{
					num = 23;
					continue;
				}
				goto IL_022E;
			case 29:
				this.ᜌ.Clear();
				this.ᜌ = null;
				num = 1;
				continue;
			case 30:
				if (!this.ᜇ().ᜁ(this.ᜂ()))
				{
					num = 19;
					continue;
				}
				goto IL_02F5;
			}
			if (this.ᜐ() != null)
			{
				num = 14;
				continue;
			}
			goto IL_02D2;
			IL_0173:
			num = 28;
			continue;
			IL_01A3:
			num = 18;
			continue;
			IL_01C9:
			num = 17;
			continue;
			IL_022E:
			num = 24;
			continue;
			IL_02CD:
			this.ᜐ().Dispose();
			num = 27;
			continue;
			IL_02D2:
			num = 11;
			continue;
			IL_02F5:
			num = 7;
		}
		IL_0271:
		IL_038F:
		this.ᜀ();
		this.ᜃ = null;
		this.ᜅ = null;
		this.ᜄ = null;
		this.ᜆ = null;
	}

	// Token: 0x060044D1 RID: 17617 RVA: 0x00371480 File Offset: 0x00370480
	public void ᜀ(object A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 6;
			Pen pen;
			Brush brush;
			spr\u2298 spr_u;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0165;
				case 1:
					goto IL_0092;
				case 2:
					if (pen != null)
					{
						if (true)
						{
						}
						num = 5;
						continue;
					}
					brush = A_0 as Brush;
					num = 3;
					continue;
				case 3:
					if (brush != null)
					{
						num = 0;
						continue;
					}
					goto IL_0076;
				case 4:
				{
					if (spr_u != null)
					{
						num = 1;
						continue;
					}
					Font font = A_0 as Font;
					num = 9;
					continue;
				}
				case 5:
					goto IL_00F3;
				case 7:
					goto IL_00BA;
				case 8:
					pen = A_0 as Pen;
					num = 2;
					continue;
				case 9:
				{
					Font font;
					if (font != null)
					{
						num = 10;
						continue;
					}
					return;
				}
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0076;
					default:
					{
						if (false)
						{
						}
						Font font;
						this.ᜀ(font);
						this.ᜀ(0f);
						num = 7;
						continue;
					}
					}
					break;
				}
				if (A_0 != null)
				{
					num = 8;
					continue;
				}
				return;
				IL_0076:
				spr_u = A_0 as spr\u2298;
				num = 4;
			}
			IL_0092:
			this.ᜀ(spr_u.ᜁ());
			this.ᜀ(spr_u.ᜀ());
			return;
			IL_00BA:
			return;
			IL_00F3:
			this.ᜀ(pen);
			return;
			IL_0165:
			this.ᜀ(brush);
			return;
		}
		}
	}

	// Token: 0x060044D2 RID: 17618 RVA: 0x003715F4 File Offset: 0x003705F4
	public void ᜁ(object A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			Pen pen;
			Brush brush;
			spr\u2298 spr_u;
			for (;;)
			{
				switch (num)
				{
				case 1:
					if (pen != null)
					{
						num = 4;
						continue;
					}
					brush = A_0 as Brush;
					num = 6;
					continue;
				case 2:
					goto IL_0088;
				case 3:
				{
					Font font;
					if (font != null)
					{
						num = 5;
						continue;
					}
					return;
				}
				case 4:
					goto IL_00D4;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006C;
					default:
					{
						if (false)
						{
						}
						Font font;
						font.Dispose();
						num = 7;
						continue;
					}
					}
					break;
				case 6:
					if (brush != null)
					{
						num = 10;
						continue;
					}
					goto IL_006C;
				case 7:
					goto IL_00A3;
				case 8:
					if (true)
					{
					}
					pen = A_0 as Pen;
					num = 1;
					continue;
				case 9:
				{
					if (spr_u != null)
					{
						num = 2;
						continue;
					}
					Font font = A_0 as Font;
					num = 3;
					continue;
				}
				case 10:
					goto IL_0145;
				}
				if (A_0 != null)
				{
					num = 8;
					continue;
				}
				return;
				IL_006C:
				spr_u = A_0 as spr\u2298;
				num = 9;
			}
			IL_0088:
			spr_u.ᜃ();
			return;
			IL_00A3:
			return;
			IL_00D4:
			pen.Dispose();
			return;
			IL_0145:
			brush.Dispose();
			return;
		}
		}
	}

	// Token: 0x060044D3 RID: 17619 RVA: 0x00371748 File Offset: 0x00370748
	public void \u1715()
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
		sprᱞ sprᱞ = new sprᱞ(new SizeF(this.ᜎ.X, this.ᜎ.Y));
		this.ᜀ(sprᱞ);
		this.ᜁ().Push(sprᱞ);
	}

	// Token: 0x060044D4 RID: 17620 RVA: 0x003717B8 File Offset: 0x003707B8
	public void ᜀ(int A_0)
	{
		if (true)
		{
		}
		int num = 6;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				goto IL_0116;
			case 1:
			{
				if (num2-- == 0)
				{
					num = 10;
					continue;
				}
				sprᱞ sprᱞ = (sprᱞ)this.ᜁ().Pop();
				num = 2;
				continue;
			}
			case 2:
				goto IL_00EA;
			case 3:
				goto IL_00EA;
			case 4:
				goto IL_0116;
			case 5:
			{
				sprᱞ sprᱞ = null;
				num = 3;
				continue;
			}
			case 7:
				return;
			case 8:
				if (num2 > 0)
				{
					num = 5;
					continue;
				}
				return;
			case 9:
				num2 = Math.Min(-A_0, this.ᜁ().Count);
				num = 4;
				continue;
			case 10:
				for (;;)
				{
					sprᱞ sprᱞ;
					sprᱞ.ᜀ(this);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00B7;
					}
				}
				IL_00B7:
				if (false)
				{
				}
				num = 7;
				continue;
			}
			if (A_0 < 0)
			{
				num = 9;
				continue;
			}
			num2 = Math.Max(this.ᜁ().Count - A_0, 0);
			num = 0;
			continue;
			IL_00EA:
			num = 1;
			continue;
			IL_0116:
			num = 8;
		}
	}

	// Token: 0x060044D5 RID: 17621 RVA: 0x003718FC File Offset: 0x003708FC
	private void ᜀ(sprᱞ A_0)
	{
		int num = 9;
		if (A_0 != null)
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
				A_0.ᜁ = this.ᜁ;
				A_0.ᜂ = this.ᜂ;
				A_0.ᜃ = this.ᜃ;
				A_0.ᜄ = this.ᜄ;
				A_0.ᜅ = this.ᜅ;
				A_0.ᜆ = this.ᜆ;
				A_0.ᜇ = this.ᜇ;
				A_0.ᜈ = this.ᜈ;
				A_0.ᜉ = this.ᜉ;
				A_0.ᜊ = this.ᜊ;
				A_0.ᜋ = this.ᜋ;
				A_0.ᜌ = this.ᜌ;
				return;
			}
		}
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue386\ue888ﾊ\uec8c", num));
	}

	// Token: 0x060044D6 RID: 17622 RVA: 0x003719EC File Offset: 0x003709EC
	private void ᜀ()
	{
		switch (0)
		{
		default:
		{
			int num = 1;
			for (;;)
			{
				IEnumerator enumerator;
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					try
					{
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 2:
							{
								object obj;
								this.ᜁ(obj);
								num = 1;
								continue;
							}
							case 3:
								goto IL_00ED;
							case 4:
								num = 3;
								continue;
							case 5:
							{
								if (!enumerator.MoveNext())
								{
									num = 4;
									continue;
								}
								object obj2 = enumerator.Current;
								object obj = this.ᜇ().ᜂ()[obj2];
								num = 6;
								continue;
							}
							case 6:
							{
								object obj;
								if (obj != null)
								{
									num = 2;
									continue;
								}
								break;
							}
							}
							IL_0080:
							num = 5;
							continue;
							goto IL_0080;
						}
						IL_00ED:
						goto IL_018C;
					}
					finally
					{
						for (;;)
						{
							IL_0123:
							IDisposable disposable = enumerator as IDisposable;
							num = 2;
							for (;;)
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
									switch (num)
									{
									case 0:
										goto IL_0150;
									case 1:
										goto IL_013F;
									case 2:
										if (disposable != null)
										{
											num = 1;
											continue;
										}
										goto IL_0152;
									}
									goto IL_0123;
								}
								IL_013F:
								disposable.Dispose();
								num = 0;
							}
						}
						IL_0150:
						IL_0152:;
					}
					goto IL_0153;
				case 2:
					goto IL_0153;
				}
				if (this.ᜇ().ᜂ().Count > 0)
				{
					num = 2;
					continue;
				}
				break;
				IL_0153:
				enumerator = this.ᜇ().ᜂ().Keys.GetEnumerator();
				num = 0;
			}
			IL_018C:
			this.ᜇ().ᜁ();
			return;
		}
		}
	}

	// Token: 0x04003175 RID: 12661
	private const float ᜀ = 2540f;

	// Token: 0x04003176 RID: 12662
	private sprẽ ᜁ;

	// Token: 0x04003177 RID: 12663
	private IntPtr ᜂ;

	// Token: 0x04003178 RID: 12664
	private Font ᜃ;

	// Token: 0x04003179 RID: 12665
	private Brush ᜄ;

	// Token: 0x0400317A RID: 12666
	private Pen ᜅ;

	// Token: 0x0400317B RID: 12667
	private GraphicsPath ᜆ;

	// Token: 0x0400317C RID: 12668
	private Bitmap ᜇ;

	// Token: 0x0400317D RID: 12669
	private GraphicsState ᜈ;

	// Token: 0x0400317E RID: 12670
	private Graphics ᜉ;

	// Token: 0x0400317F RID: 12671
	private bool ᜊ;

	// Token: 0x04003180 RID: 12672
	private float ᜋ;

	// Token: 0x04003181 RID: 12673
	private Stack ᜌ;

	// Token: 0x04003182 RID: 12674
	private Bitmap ᜍ;

	// Token: 0x04003183 RID: 12675
	private PointF ᜎ;
}
