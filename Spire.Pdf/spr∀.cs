using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x02000B9C RID: 2972
internal class spr\u2200
{
	// Token: 0x06005CD6 RID: 23766 RVA: 0x004A1788 File Offset: 0x004A0788
	public spr\u2200(sprᰅ A_0)
	{
		this.ᜂ = A_0;
		this.ᜀ = new sprᾣ(this.ᜂ);
		this.ᜁ = new spr\u1DB0(this.ᜂ);
	}

	// Token: 0x06005CD7 RID: 23767 RVA: 0x004A17C4 File Offset: 0x004A07C4
	public bool ᜯ()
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
		return this.ᜅ;
	}

	// Token: 0x06005CD8 RID: 23768 RVA: 0x004A1808 File Offset: 0x004A0808
	public sprᣵ ᜭ()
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
		return this.ᜂ.ᜂ();
	}

	// Token: 0x06005CD9 RID: 23769 RVA: 0x004A1850 File Offset: 0x004A0850
	public sprὯ ᜰ()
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
		return this.ᜂ.ᜄ();
	}

	// Token: 0x06005CDA RID: 23770 RVA: 0x004A1898 File Offset: 0x004A0898
	protected spr\u24EB ᜮ()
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
		return this.ᜂ.ᜋ();
	}

	// Token: 0x06005CDB RID: 23771 RVA: 0x004A18E0 File Offset: 0x004A08E0
	private spr\u2242 ᜬ()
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
		return this.ᜂ.ᜈ();
	}

	// Token: 0x06005CDC RID: 23772 RVA: 0x004A1928 File Offset: 0x004A0928
	private sprᬗ ᜫ()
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
		return this.ᜂ.ᜊ();
	}

	// Token: 0x06005CDD RID: 23773 RVA: 0x004A1970 File Offset: 0x004A0970
	private sprᩃ ᜪ()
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
		return this.ᜂ.ᜃ();
	}

	// Token: 0x06005CDE RID: 23774 RVA: 0x004A19B8 File Offset: 0x004A09B8
	public void ᜀ(sprὯ A_0, bool A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜆ.Position >= (long)this.ᜄ)
				{
					num = 8;
					continue;
				}
				num = 9;
				continue;
			case 1:
				return;
			case 3:
				return;
			case 4:
				return;
			case 5:
				if (this.ᜭ().ᜄ() < 8)
				{
					num = 1;
					continue;
				}
				num = 7;
				continue;
			case 6:
				return;
			case 7:
				if (!this.ᜨ())
				{
					num = 4;
					continue;
				}
				this.ᜭ().ᜂ();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 11;
					continue;
				}
				break;
			case 8:
				goto IL_0136;
			case 9:
				if (this.ᜂ.ᜆ().ᜃ())
				{
					num = 13;
					continue;
				}
				goto IL_0143;
			case 10:
				if (A_1)
				{
					num = 6;
					continue;
				}
				goto IL_0143;
			case 11:
				goto IL_00FF;
			case 12:
				if (this.ᜆ.Position + 8L > this.ᜆ.Length)
				{
					num = 15;
					continue;
				}
				this.ᜭ().ᜆ();
				num = 5;
				continue;
			case 13:
				num = 10;
				continue;
			case 14:
				goto IL_00FF;
			case 15:
				return;
			}
			IL_0050:
			if (!this.ᜩ())
			{
				num = 3;
				continue;
			}
			this.ᜅ = false;
			num = 14;
			continue;
			goto IL_0050;
			IL_00FF:
			num = 0;
			continue;
			IL_0143:
			num = 12;
		}
		return;
		IL_0136:
		if (true)
		{
		}
	}

	// Token: 0x06005CDF RID: 23775 RVA: 0x004A1B94 File Offset: 0x004A0B94
	private bool ᜩ()
	{
		for (;;)
		{
			int num = this.ᜰ().ReadInt32();
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					int num3;
					if (726027589 != num3)
					{
						num2 = 1;
						continue;
					}
					this.ᜃ = (long)num;
					this.ᜆ = this.ᜰ().BaseStream;
					this.ᜄ = (int)(this.ᜆ.Position + this.ᜃ - 4L);
					num2 = 5;
					continue;
				}
				case 1:
					return false;
				case 2:
					this.ᜄ = (int)this.ᜆ.Length;
					num2 = 6;
					continue;
				case 3:
					goto IL_0047;
				case 4:
				{
					if (num < 4)
					{
						num2 = 3;
						continue;
					}
					int num3 = this.ᜰ().ReadInt32();
					num2 = 0;
					continue;
				}
				case 5:
					if ((long)this.ᜄ <= this.ᜆ.Length)
					{
						return true;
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
						num2 = 2;
						continue;
					}
					break;
				case 6:
					goto IL_00FF;
				}
				break;
			}
		}
		IL_0047:
		if (true)
		{
		}
		return false;
		IL_00FF:
		return true;
	}

	// Token: 0x06005CE0 RID: 23776 RVA: 0x004A1CD4 File Offset: 0x004A0CD4
	private bool ᜨ()
	{
		for (;;)
		{
			GdiEmfPlusRecordType gdiEmfPlusRecordType = this.ᜭ().ᜇ();
			int num = 20;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return true;
				case 1:
					goto IL_0468;
				case 2:
					goto IL_02AD;
				case 3:
					return true;
				case 4:
					goto IL_02D9;
				case 5:
					return true;
				case 6:
					goto IL_0315;
				case 7:
					goto IL_026B;
				case 8:
					goto IL_04C0;
				case 9:
					return true;
				case 10:
					num = 38;
					continue;
				case 11:
					goto IL_037D;
				case 12:
					return true;
				case 13:
					return true;
				case 14:
					goto IL_0398;
				case 15:
					goto IL_02FF;
				case 16:
					goto IL_03DA;
				case 17:
					goto IL_0281;
				case 18:
					goto IL_0452;
				case 19:
					goto IL_04D6;
				case 20:
					switch (gdiEmfPlusRecordType)
					{
					case GdiEmfPlusRecordType.EmfPlusHeader:
						this.ᜧ();
						num = 32;
						continue;
					case GdiEmfPlusRecordType.EmfPlusEndOfFile:
						return false;
					case GdiEmfPlusRecordType.EmfPlusComment:
					case GdiEmfPlusRecordType.EmfPlusMultiFormatStart:
					case GdiEmfPlusRecordType.EmfPlusMultiFormatSection:
					case GdiEmfPlusRecordType.EmfPlusMultiFormatEnd:
					case GdiEmfPlusRecordType.EmfPlusSetRenderingOrigin:
					case GdiEmfPlusRecordType.EmfPlusSetAntiAliasMode:
					case GdiEmfPlusRecordType.EmfPlusSetTextRenderingHint:
					case GdiEmfPlusRecordType.EmfPlusSetTextContrast:
					case GdiEmfPlusRecordType.EmfPlusSetInterpolationMode:
					case GdiEmfPlusRecordType.EmfPlusSetPixelOffsetMode:
					case GdiEmfPlusRecordType.EmfPlusSetCompositingMode:
					case GdiEmfPlusRecordType.EmfPlusSetCompositingQuality:
					case GdiEmfPlusRecordType.EmfPlusSerializableObject:
					case GdiEmfPlusRecordType.EmfPlusSetTSGraphics:
					case GdiEmfPlusRecordType.EmfPlusSetTSClip:
						return true;
					case GdiEmfPlusRecordType.EmfPlusGetDC:
						this.ᜅ = true;
						num = 40;
						continue;
					case GdiEmfPlusRecordType.EmfPlusObject:
						this.ᜁ.ᜃ();
						num = 22;
						continue;
					case GdiEmfPlusRecordType.EmfPlusClear:
						this.ᜈ();
						num = 18;
						continue;
					case GdiEmfPlusRecordType.EmfPlusFillRects:
						this.ᜊ();
						num = 28;
						continue;
					case GdiEmfPlusRecordType.EmfPlusDrawRects:
						this.ᜉ();
						num = 37;
						continue;
					case GdiEmfPlusRecordType.EmfPlusFillPolygon:
						this.ᜋ();
						num = 41;
						continue;
					case GdiEmfPlusRecordType.EmfPlusDrawLines:
						this.ᜌ();
						num = 1;
						continue;
					case GdiEmfPlusRecordType.EmfPlusFillEllipse:
						this.ᜏ();
						num = 6;
						continue;
					case GdiEmfPlusRecordType.EmfPlusDrawEllipse:
						this.ᜐ();
						num = 9;
						continue;
					case GdiEmfPlusRecordType.EmfPlusFillPie:
						this.\u1712();
						num = 8;
						continue;
					case GdiEmfPlusRecordType.EmfPlusDrawPie:
						this.ᜑ();
						num = 44;
						continue;
					case GdiEmfPlusRecordType.EmfPlusDrawArc:
						break;
					case GdiEmfPlusRecordType.EmfPlusFillRegion:
						this.\u171B();
						num = 13;
						continue;
					case GdiEmfPlusRecordType.EmfPlusFillPath:
						this.ᜍ();
						num = 42;
						continue;
					case GdiEmfPlusRecordType.EmfPlusDrawPath:
						this.ᜎ();
						num = 39;
						continue;
					case GdiEmfPlusRecordType.EmfPlusFillClosedCurve:
						this.\u1713();
						num = 2;
						continue;
					case GdiEmfPlusRecordType.EmfPlusDrawClosedCurve:
						this.\u1714();
						num = 35;
						continue;
					case GdiEmfPlusRecordType.EmfPlusDrawCurve:
						this.\u1715();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num = 24;
							continue;
						}
						break;
					case GdiEmfPlusRecordType.EmfPlusDrawBeziers:
						this.\u1718();
						num = 31;
						continue;
					case GdiEmfPlusRecordType.EmfPlusDrawImage:
						this.\u171D();
						num = 17;
						continue;
					case GdiEmfPlusRecordType.EmfPlusDrawImagePoints:
						this.\u171C();
						num = 27;
						continue;
					case GdiEmfPlusRecordType.EmfPlusDrawString:
						this.\u171A();
						num = 16;
						continue;
					case GdiEmfPlusRecordType.EmfPlusSave:
						this.ᜢ();
						num = 4;
						continue;
					case GdiEmfPlusRecordType.EmfPlusRestore:
						this.ᜣ();
						num = 11;
						continue;
					case GdiEmfPlusRecordType.EmfPlusBeginContainer:
						this.ᜤ();
						num = 36;
						continue;
					case GdiEmfPlusRecordType.EmfPlusBeginContainerNoParams:
						this.ᜥ();
						num = 34;
						continue;
					case GdiEmfPlusRecordType.EmfPlusEndContainer:
						this.ᜦ();
						num = 12;
						continue;
					case GdiEmfPlusRecordType.EmfPlusSetWorldTransform:
						this.ᜄ();
						num = 0;
						continue;
					case GdiEmfPlusRecordType.EmfPlusResetWorldTransform:
						this.ᜬ().ᜂ().ᜀ(null, GdiTransformMode.Identity);
						num = 7;
						continue;
					case GdiEmfPlusRecordType.EmfPlusMultiplyWorldTransform:
						this.ᜂ();
						num = 25;
						continue;
					case GdiEmfPlusRecordType.EmfPlusTranslateWorldTransform:
						this.ᜃ();
						num = 29;
						continue;
					case GdiEmfPlusRecordType.EmfPlusScaleWorldTransform:
						this.ᜅ();
						num = 23;
						continue;
					case GdiEmfPlusRecordType.EmfPlusRotateWorldTransform:
						this.ᜆ();
						num = 30;
						continue;
					case GdiEmfPlusRecordType.EmfPlusSetPageTransform:
						this.ᜇ();
						num = 33;
						continue;
					case GdiEmfPlusRecordType.EmfPlusResetClip:
						this.ᜬ().ᜃ();
						num = 14;
						continue;
					case GdiEmfPlusRecordType.EmfPlusSetClipRect:
						this.\u171E();
						num = 19;
						continue;
					case GdiEmfPlusRecordType.EmfPlusSetClipPath:
						this.ᜟ();
						num = 21;
						continue;
					case GdiEmfPlusRecordType.EmfPlusSetClipRegion:
						this.ᜠ();
						num = 26;
						continue;
					case GdiEmfPlusRecordType.EmfPlusOffsetClip:
						this.ᜡ();
						num = 5;
						continue;
					case GdiEmfPlusRecordType.EmfPlusDrawDriverString:
						this.\u1719();
						num = 3;
						continue;
					case GdiEmfPlusRecordType.EmfPlusStrokeFillPath:
						goto IL_02DE;
					default:
						num = 10;
						continue;
					}
					this.\u1717();
					num = 43;
					continue;
				case 21:
					goto IL_0426;
				case 22:
					return true;
				case 23:
					goto IL_033B;
				case 24:
					goto IL_021D;
				case 25:
					goto IL_0351;
				case 26:
					goto IL_0249;
				case 27:
					goto IL_01EB;
				case 28:
					goto IL_0367;
				case 29:
					goto IL_0410;
				case 30:
					goto IL_0233;
				case 31:
					goto IL_047E;
				case 32:
					goto IL_0494;
				case 33:
					goto IL_02C3;
				case 34:
					goto IL_0502;
				case 35:
					return true;
				case 36:
					goto IL_0297;
				case 37:
					goto IL_043C;
				case 38:
					goto IL_02DE;
				case 39:
					goto IL_03AE;
				case 40:
					goto IL_0519;
				case 41:
					goto IL_03F0;
				case 42:
					goto IL_03C4;
				case 43:
					goto IL_04AA;
				case 44:
					goto IL_04EC;
				}
				break;
				IL_02DE:
				this.ᜂ.ᜀ(this.ᜭ().ᜇ());
				num = 15;
			}
		}
		IL_01EB:
		IL_021D:
		IL_0233:
		IL_0249:
		IL_026B:
		IL_0281:
		IL_0297:
		IL_02AD:
		IL_02C3:
		IL_02D9:
		IL_02FF:
		IL_0315:
		IL_033B:
		IL_0351:
		IL_0367:
		IL_037D:
		IL_0398:
		IL_03AE:
		IL_03C4:
		IL_03DA:
		IL_03F0:
		IL_0410:
		IL_0426:
		IL_043C:
		IL_0452:
		IL_0468:
		IL_047E:
		IL_0494:
		IL_04AA:
		IL_04C0:
		IL_04D6:
		IL_04EC:
		IL_0502:
		return true;
		IL_0519:
		if (true)
		{
		}
		return true;
	}

	// Token: 0x06005CE1 RID: 23777 RVA: 0x004A22B8 File Offset: 0x004A12B8
	private void ᜧ()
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
		this.ᜰ().ReadInt32();
		this.ᜰ().ReadInt32();
		this.ᜂ.ᜁ().ᜀ(this.ᜰ().ReadUInt32());
		this.ᜂ.ᜁ().ᜁ(this.ᜰ().ReadUInt32());
	}

	// Token: 0x06005CE2 RID: 23778 RVA: 0x004A2348 File Offset: 0x004A1348
	private void ᜦ()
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
		int num = this.ᜰ().ReadInt32();
		this.ᜬ().ᜁ(num);
	}

	// Token: 0x06005CE3 RID: 23779 RVA: 0x004A239C File Offset: 0x004A139C
	private void ᜥ()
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
		int num = this.ᜰ().ReadInt32();
		this.ᜬ().ᜃ(num);
	}

	// Token: 0x06005CE4 RID: 23780 RVA: 0x004A23F0 File Offset: 0x004A13F0
	private void ᜤ()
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
		RectangleF rectangleF = this.ᜰ().ᜋ();
		RectangleF rectangleF2 = this.ᜰ().ᜋ();
		int num = this.ᜰ().ReadInt32();
		this.ᜬ().ᜀ(rectangleF, rectangleF2, num);
	}

	// Token: 0x06005CE5 RID: 23781 RVA: 0x004A2460 File Offset: 0x004A1460
	private void ᜣ()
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
		int num = this.ᜰ().ReadInt32();
		this.ᜬ().ᜄ(num);
	}

	// Token: 0x06005CE6 RID: 23782 RVA: 0x004A24B4 File Offset: 0x004A14B4
	private void ᜢ()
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
		int num = this.ᜰ().ReadInt32();
		this.ᜬ().ᜂ(num);
	}

	// Token: 0x06005CE7 RID: 23783 RVA: 0x004A2508 File Offset: 0x004A1508
	private void ᜡ()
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
		SizeF sizeF = new SizeF(this.ᜰ().ReadSingle(), this.ᜰ().ReadSingle());
		this.ᜬ().ᜀ(sizeF);
	}

	// Token: 0x06005CE8 RID: 23784 RVA: 0x004A256C File Offset: 0x004A156C
	private void ᜠ()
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
		int num = this.ᜭ().ᜈ().ᜀ(8, 15);
		CombineMode combineMode = (CombineMode)this.ᜭ().ᜈ().ᜀ(4, 7);
		this.ᜬ().ᜁ(num, combineMode);
	}

	// Token: 0x06005CE9 RID: 23785 RVA: 0x004A25DC File Offset: 0x004A15DC
	private void ᜟ()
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
		int num = this.ᜭ().ᜈ().ᜀ(8, 15);
		CombineMode combineMode = (CombineMode)this.ᜭ().ᜈ().ᜀ(4, 7);
		this.ᜬ().ᜀ(num, combineMode);
	}

	// Token: 0x06005CEA RID: 23786 RVA: 0x004A264C File Offset: 0x004A164C
	private void \u171E()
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
		RectangleF rectangleF = this.ᜰ().ᜋ();
		CombineMode combineMode = (CombineMode)this.ᜭ().ᜈ().ᜀ(4, 7);
		this.ᜬ().ᜀ(rectangleF, combineMode);
	}

	// Token: 0x06005CEB RID: 23787 RVA: 0x004A26B4 File Offset: 0x004A16B4
	private void \u171D()
	{
		sprᡐ sprᡐ = this.ᜁ(this.ᜭ().ᜈ().ᜀ());
		if (sprᡐ == null)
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
				if (true)
				{
				}
				return;
			}
		}
		int num = this.ᜰ().ReadInt32();
		EmfPlusUnitType emfPlusUnitType = (EmfPlusUnitType)this.ᜰ().ReadInt32();
		RectangleF rectangleF = this.ᜰ().ᜋ();
		RectangleF rectangleF2 = this.\u1716();
		spr\u24A6 spr_u24A = this.ᜫ().ᜀ(sprᡐ, num, rectangleF, emfPlusUnitType, rectangleF2);
		this.ᜬ().ᜀ(spr_u24A);
	}

	// Token: 0x06005CEC RID: 23788 RVA: 0x004A2758 File Offset: 0x004A1758
	private void \u171C()
	{
		sprᡐ sprᡐ = this.ᜁ(this.ᜭ().ᜈ().ᜀ());
		if (sprᡐ == null)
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
				if (true)
				{
				}
				return;
			}
		}
		int num = this.ᜰ().ReadInt32();
		EmfPlusUnitType emfPlusUnitType = (EmfPlusUnitType)this.ᜰ().ReadInt32();
		RectangleF rectangleF = this.ᜰ().ᜋ();
		int num2 = this.ᜰ().ReadInt32();
		PointF[] array = this.ᜮ().ᜀ(num2, this.ᜭ().ᜈ().ᜁ(), this.ᜭ().ᜈ().ᜂ());
		spr\u24A6 spr_u24A = this.ᜫ().ᜀ(sprᡐ, num, rectangleF, emfPlusUnitType, array);
		this.ᜬ().ᜀ(spr_u24A);
	}

	// Token: 0x06005CED RID: 23789 RVA: 0x004A2830 File Offset: 0x004A1830
	private void \u171B()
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
		int num = this.ᜭ().ᜈ().ᜀ(8, 15);
		this.ᜀ.ᜀ();
		this.ᜬ().ᜀ(this.ᜫ().ᜀ(num, this.ᜀ));
	}

	// Token: 0x06005CEE RID: 23790 RVA: 0x004A28A8 File Offset: 0x004A18A8
	private sprᡐ ᜁ(int A_0)
	{
		sprᡐ sprᡐ = (sprᡐ)this.ᜪ().ᜀ(A_0);
		if (sprᡐ == null)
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
				if (true)
				{
				}
				return null;
			}
		}
		return sprᡐ;
	}

	// Token: 0x06005CEF RID: 23791 RVA: 0x004A2900 File Offset: 0x004A1900
	private void \u171A()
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
		this.ᜀ.ᜀ();
		int num = this.ᜰ().ReadInt32();
		int num2 = this.ᜰ().ReadInt32();
		RectangleF rectangleF = this.ᜰ().ᜋ();
		string text = this.ᜰ().ᜀ(num2);
		int num3 = this.ᜭ().ᜈ().ᜀ();
		spr\u24A6 spr_u24A = this.ᜫ().ᜀ(text, rectangleF, num, this.ᜀ, num3);
		this.ᜀ(spr_u24A, rectangleF);
		this.ᜬ().ᜀ(spr_u24A);
	}

	// Token: 0x06005CF0 RID: 23792 RVA: 0x004A29B8 File Offset: 0x004A19B8
	private void ᜀ(spr\u24A6 A_0, RectangleF A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 1:
					goto IL_01A4;
				case 2:
					goto IL_0191;
				case 3:
					if (this.ᜂ.ᜆ().ᜁ().ContainsKey(new PointF(A_1.X, A_1.Y)))
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					goto IL_01A4;
				case 5:
					try
					{
						num = 7;
						for (;;)
						{
							switch (num)
							{
							case 0:
							{
								RectangleF value;
								if (value.X == A_1.X)
								{
									num = 10;
									continue;
								}
								break;
							}
							case 1:
								goto IL_017E;
							case 3:
							{
								string key;
								if (!key.Equals(string.Empty))
								{
									num = 4;
									continue;
								}
								break;
							}
							case 4:
								num = 0;
								continue;
							case 5:
							{
								RectangleF value;
								if (value.Y == A_1.Y)
								{
									num = 9;
									continue;
								}
								break;
							}
							case 6:
							{
								Dictionary<string, RectangleF>.Enumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num = 8;
									continue;
								}
								KeyValuePair<string, RectangleF> keyValuePair = enumerator.Current;
								RectangleF value = keyValuePair.Value;
								string key = keyValuePair.Key;
								num = 3;
								continue;
							}
							case 8:
								num = 1;
								continue;
							case 9:
							{
								RectangleF value;
								string key;
								A_0.ᜀ(new spr\u252E(value, key));
								num = 2;
								continue;
							}
							case 10:
								num = 5;
								continue;
							}
							IL_0107:
							num = 6;
							continue;
							goto IL_0107;
						}
						IL_017E:
						goto IL_0226;
					}
					finally
					{
						Dictionary<string, RectangleF>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					goto IL_0191;
					IL_0226:
					num2++;
					num = 4;
					continue;
				case 6:
					num = 3;
					continue;
				case 7:
					return;
				case 8:
					if (num2 < this.ᜂ.ᜆ().ᜄ().Count)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01CB;
						}
						if (false)
						{
						}
						if (true)
						{
						}
						Dictionary<string, RectangleF>.Enumerator enumerator = this.ᜂ.ᜆ().ᜄ()[num2].GetEnumerator();
						num = 5;
						continue;
					}
					IL_01CB:
					num = 7;
					continue;
				}
				if (this.ᜂ.ᜆ().ᜁ() != null)
				{
					num = 6;
					continue;
				}
				break;
				IL_0191:
				num2 = 0;
				num = 1;
				continue;
				IL_01A4:
				num = 8;
			}
			return;
		}
		}
	}

	// Token: 0x06005CF1 RID: 23793 RVA: 0x004A2C78 File Offset: 0x004A1C78
	private void \u1719()
	{
		switch (0)
		{
		default:
		{
			sprᝊ sprᝊ;
			EmfPlusDriverStringOptions emfPlusDriverStringOptions;
			string text;
			PointF[] array2;
			for (;;)
			{
				int num = this.ᜭ().ᜈ().ᜀ();
				sprᝊ = (sprᝊ)this.ᜪ().ᜀ(num);
				int num2 = 1;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0183;
						default:
							goto IL_015C;
						}
						break;
					case 1:
					{
						if (sprᝊ == null)
						{
							num2 = 7;
							continue;
						}
						this.ᜀ.ᜀ();
						emfPlusDriverStringOptions = (EmfPlusDriverStringOptions)this.ᜰ().ReadInt32();
						bool flag = this.ᜰ().ReadInt32() > 0;
						num3 = this.ᜰ().ReadInt32();
						num2 = 6;
						continue;
					}
					case 2:
						goto IL_007C;
					case 3:
					{
						bool flag;
						if (!flag)
						{
							num2 = 9;
							continue;
						}
						num2 = 0;
						continue;
					}
					case 4:
						goto IL_017C;
					case 5:
						goto IL_0183;
					case 6:
					{
						if ((emfPlusDriverStringOptions & EmfPlusDriverStringOptions.CmapLookup) != (EmfPlusDriverStringOptions)0)
						{
							num2 = 5;
							continue;
						}
						int[] array = this.ᜰ().ᜆ(num3);
						text = this.ᜀ(sprᝊ, array);
						num2 = 8;
						continue;
					}
					case 7:
						return;
					case 8:
						goto IL_007C;
					case 9:
						num2 = 4;
						continue;
					}
					break;
					IL_007C:
					if (true)
					{
					}
					array2 = this.ᜰ().ᜂ(num3);
					num2 = 3;
					continue;
					IL_0183:
					text = this.ᜰ().ᜀ(num3);
					num2 = 2;
				}
			}
			return;
			IL_015C:
			if (false)
			{
			}
			spr\u25FD spr_u25FD = this.ᜰ().ᜈ();
			goto IL_01A3;
			IL_017C:
			spr_u25FD = new spr\u25FD();
			IL_01A3:
			spr\u25FD spr_u25FD2 = spr_u25FD;
			spr\u24A6 spr_u24A = this.ᜫ().ᜀ(text, sprᝊ, array2, this.ᜀ, emfPlusDriverStringOptions, spr_u25FD2);
			this.ᜬ().ᜀ(spr_u24A);
			return;
		}
		}
	}

	// Token: 0x06005CF2 RID: 23794 RVA: 0x004A2E54 File Offset: 0x004A1E54
	private string ᜀ(sprᝊ A_0, int[] A_1)
	{
		switch (0)
		{
		default:
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder();
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0070;
					case 1:
						goto IL_003A;
					case 2:
						if (num < A_1.Length)
						{
							int num3 = A_1[num];
							stringBuilder.Append(sprᝅ.ᜂ(A_0.ᜊ().ᜋ().ᜁ(num3)
								.ᜁ()));
							num++;
							num2 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003A;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 3:
						goto IL_003C;
					}
					break;
					IL_003C:
					num2 = 2;
					continue;
					IL_003A:
					goto IL_003C;
				}
			}
			IL_0070:
			if (true)
			{
			}
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x06005CF3 RID: 23795 RVA: 0x004A2F24 File Offset: 0x004A1F24
	private void \u1718()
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
		int num = this.ᜭ().ᜈ().ᜀ();
		int num2 = this.ᜰ().ReadInt32();
		PointF[] array = this.ᜮ().ᜀ(num2, this.ᜭ().ᜈ().ᜁ(), this.ᜭ().ᜈ().ᜂ());
		spr\u1B70 spr_u1B = this.ᜫ().ᜀ(array, num, null);
		this.ᜬ().ᜀ(spr_u1B);
	}

	// Token: 0x06005CF4 RID: 23796 RVA: 0x004A2FC4 File Offset: 0x004A1FC4
	private void \u1717()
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
		int num = this.ᜭ().ᜈ().ᜀ();
		float num2 = this.ᜰ().ReadSingle();
		float num3 = this.ᜰ().ReadSingle();
		RectangleF rectangleF = this.\u1716();
		spr\u1B70 spr_u1B = this.ᜫ().ᜁ(rectangleF, num2, num3, num, null);
		this.ᜬ().ᜀ(spr_u1B);
	}

	// Token: 0x06005CF5 RID: 23797 RVA: 0x004A3050 File Offset: 0x004A2050
	private RectangleF \u1716()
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
		return this.ᜀ(this.ᜭ().ᜈ().ᜂ());
	}

	// Token: 0x06005CF6 RID: 23798 RVA: 0x004A30A4 File Offset: 0x004A20A4
	private void \u1715()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (false)
			{
			}
			int num = this.ᜭ().ᜈ().ᜀ();
			float num2 = this.ᜰ().ReadSingle();
			int num3 = this.ᜰ().ReadInt32();
			int num4 = this.ᜰ().ReadInt32();
			int num5 = this.ᜰ().ReadInt32();
			if (num3 + num4 + 1 <= num5)
			{
				PointF[] array = this.ᜮ().ᜀ(num5, false, this.ᜭ().ᜈ().ᜂ());
				spr\u1B70 spr_u1B = this.ᜫ().ᜀ(array, num3, num4, num2, num);
				this.ᜬ().ᜀ(spr_u1B);
				return;
			}
			break;
		}
		}
		if (true)
		{
		}
	}

	// Token: 0x06005CF7 RID: 23799 RVA: 0x004A3170 File Offset: 0x004A2170
	private void \u1714()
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
		int num = this.ᜭ().ᜈ().ᜀ();
		float num2 = this.ᜰ().ReadSingle();
		int num3 = this.ᜰ().ReadInt32();
		PointF[] array = this.ᜮ().ᜀ(num3, this.ᜭ().ᜈ().ᜁ(), this.ᜭ().ᜈ().ᜂ());
		spr\u1B70 spr_u1B = this.ᜫ().ᜀ(array, num2, num, null);
		this.ᜬ().ᜀ(spr_u1B);
	}

	// Token: 0x06005CF8 RID: 23800 RVA: 0x004A3220 File Offset: 0x004A2220
	private void \u1713()
	{
		switch (0)
		{
		default:
		{
			for (;;)
			{
				IL_000E:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0091;
					case 1:
						num = 0;
						continue;
					case 3:
						goto IL_0085;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_000E;
					}
					if (false)
					{
					}
					if (true)
					{
					}
					if (!this.ᜭ().ᜈ().ᜀ(2))
					{
						num = 1;
					}
					else
					{
						num = 3;
					}
				}
			}
			IL_0085:
			FillMode fillMode = FillMode.Winding;
			goto IL_0094;
			IL_0091:
			fillMode = FillMode.Alternate;
			IL_0094:
			FillMode fillMode2 = fillMode;
			this.ᜀ.ᜀ();
			float num2 = this.ᜰ().ReadSingle();
			int num3 = this.ᜰ().ReadInt32();
			PointF[] array = this.ᜮ().ᜀ(num3, this.ᜭ().ᜈ().ᜁ(), this.ᜭ().ᜈ().ᜂ());
			spr\u1B70 spr_u1B = this.ᜫ().ᜀ(array, num2, int.MaxValue, this.ᜀ);
			spr_u1B.ᜀ(fillMode2);
			this.ᜬ().ᜀ(spr_u1B);
			return;
		}
		}
	}

	// Token: 0x06005CF9 RID: 23801 RVA: 0x004A3344 File Offset: 0x004A2344
	private void \u1712()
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
		this.ᜀ.ᜀ();
		float num = this.ᜰ().ReadSingle();
		float num2 = this.ᜰ().ReadSingle();
		RectangleF rectangleF = this.\u1716();
		spr\u1B70 spr_u1B = this.ᜫ().ᜀ(rectangleF, num, num2, int.MaxValue, this.ᜀ);
		this.ᜬ().ᜀ(spr_u1B);
	}

	// Token: 0x06005CFA RID: 23802 RVA: 0x004A33D0 File Offset: 0x004A23D0
	private void ᜑ()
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
		int num = this.ᜭ().ᜈ().ᜀ();
		float num2 = this.ᜰ().ReadSingle();
		float num3 = this.ᜰ().ReadSingle();
		RectangleF rectangleF = this.\u1716();
		spr\u1B70 spr_u1B = this.ᜫ().ᜀ(rectangleF, num2, num3, num, null);
		this.ᜬ().ᜀ(spr_u1B);
	}

	// Token: 0x06005CFB RID: 23803 RVA: 0x004A345C File Offset: 0x004A245C
	private void ᜐ()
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
		int num = this.ᜭ().ᜈ().ᜀ();
		RectangleF rectangleF = this.\u1716();
		spr\u1B70 spr_u1B = this.ᜫ().ᜀ(rectangleF, num, null);
		this.ᜬ().ᜀ(spr_u1B);
	}

	// Token: 0x06005CFC RID: 23804 RVA: 0x004A34CC File Offset: 0x004A24CC
	private void ᜏ()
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
		this.ᜀ.ᜀ();
		RectangleF rectangleF = this.\u1716();
		spr\u1B70 spr_u1B = this.ᜫ().ᜀ(rectangleF, int.MaxValue, this.ᜀ);
		this.ᜬ().ᜀ(spr_u1B);
	}

	// Token: 0x06005CFD RID: 23805 RVA: 0x004A3540 File Offset: 0x004A2540
	private void ᜎ()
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
		int num = this.ᜰ().ReadInt32();
		int num2 = this.ᜭ().ᜈ().ᜀ();
		spr\u1B70 spr_u1B = this.ᜫ().ᜀ(num2, num, null);
		this.ᜬ().ᜀ(spr_u1B);
	}

	// Token: 0x06005CFE RID: 23806 RVA: 0x004A35B4 File Offset: 0x004A25B4
	private void ᜍ()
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
		this.ᜀ.ᜀ();
		int num = this.ᜭ().ᜈ().ᜀ();
		spr\u1B70 spr_u1B = this.ᜫ().ᜀ(num, int.MaxValue, this.ᜀ);
		this.ᜬ().ᜀ(spr_u1B);
	}

	// Token: 0x06005CFF RID: 23807 RVA: 0x004A3630 File Offset: 0x004A2630
	private void ᜌ()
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
		int num = this.ᜭ().ᜈ().ᜀ();
		int num2 = this.ᜰ().ReadInt32();
		PointF[] array = this.ᜮ().ᜀ(num2, this.ᜭ().ᜈ().ᜁ(), this.ᜭ().ᜈ().ᜂ());
		bool flag = this.ᜭ().ᜈ().ᜀ(2);
		spr\u1B70 spr_u1B = this.ᜫ().ᜀ(array, flag, num, null);
		this.ᜬ().ᜀ(spr_u1B);
	}

	// Token: 0x06005D00 RID: 23808 RVA: 0x004A36E8 File Offset: 0x004A26E8
	private void ᜋ()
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
		this.ᜀ.ᜀ();
		int num = this.ᜰ().ReadInt32();
		PointF[] array = this.ᜮ().ᜀ(num, this.ᜭ().ᜈ().ᜁ(), this.ᜭ().ᜈ().ᜂ());
		spr\u1B70 spr_u1B = this.ᜫ().ᜀ(array, true, int.MaxValue, this.ᜀ);
		this.ᜬ().ᜀ(spr_u1B);
	}

	// Token: 0x06005D01 RID: 23809 RVA: 0x004A378C File Offset: 0x004A278C
	private void ᜊ()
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
		this.ᜀ.ᜀ();
		int num = this.ᜰ().ReadInt32();
		RectangleF[] array = this.ᜀ(num);
		spr\u1B70 spr_u1B = this.ᜫ().ᜀ(array, int.MaxValue, this.ᜀ);
		this.ᜬ().ᜀ(spr_u1B);
	}

	// Token: 0x06005D02 RID: 23810 RVA: 0x004A380C File Offset: 0x004A280C
	private void ᜉ()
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
		int num = this.ᜭ().ᜈ().ᜀ();
		int num2 = this.ᜰ().ReadInt32();
		RectangleF[] array = this.ᜀ(num2);
		spr\u1B70 spr_u1B = this.ᜫ().ᜀ(array, num, null);
		this.ᜬ().ᜀ(spr_u1B);
	}

	// Token: 0x06005D03 RID: 23811 RVA: 0x004A3888 File Offset: 0x004A2888
	private RectangleF[] ᜀ(int A_0)
	{
		RectangleF[] array;
		for (;;)
		{
			array = new RectangleF[A_0];
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= A_0)
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					array[num] = this.ᜀ(this.ᜭ().ᜈ().ᜂ());
					num++;
					num2 = 3;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0081;
					default:
						goto IL_0099;
					}
					break;
				case 2:
					goto IL_002B;
				case 3:
					goto IL_0081;
				}
				break;
				IL_002B:
				num2 = 0;
				continue;
				IL_0081:
				goto IL_002B;
			}
		}
		IL_0099:
		if (false)
		{
		}
		return array;
	}

	// Token: 0x06005D04 RID: 23812 RVA: 0x004A3938 File Offset: 0x004A2938
	private RectangleF ᜀ(bool A_0)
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
			if (!A_0)
			{
				return this.ᜰ().ᜋ();
			}
			break;
		}
		short num = this.ᜰ().ReadInt16();
		short num2 = this.ᜰ().ReadInt16();
		short num3 = this.ᜰ().ReadInt16();
		short num4 = this.ᜰ().ReadInt16();
		return new RectangleF((float)num, (float)num2, (float)num3, (float)num4);
	}

	// Token: 0x06005D05 RID: 23813 RVA: 0x004A39C4 File Offset: 0x004A29C4
	private void ᜈ()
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
		spr\u2262 spr_u = this.ᜰ().ᜄ();
		this.ᜬ().ᜁ(spr_u);
	}

	// Token: 0x06005D06 RID: 23814 RVA: 0x004A3A18 File Offset: 0x004A2A18
	private void ᜇ()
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
		EmfPlusUnitType emfPlusUnitType = (EmfPlusUnitType)this.ᜭ().ᜈ().ᜄ();
		float num = this.ᜰ().ReadSingle();
		this.ᜬ().ᜂ().ᜀ(this.ᜂ.ᜁ().ᜀ((double)num, emfPlusUnitType));
	}

	// Token: 0x06005D07 RID: 23815 RVA: 0x004A3A94 File Offset: 0x004A2A94
	private void ᜆ()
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
		GdiTransformMode gdiTransformMode = this.ᜁ();
		float num = this.ᜰ().ReadSingle();
		spr\u25FD spr_u25FD = new spr\u25FD();
		spr_u25FD.ᜀ(num);
		this.ᜬ().ᜂ().ᜀ(spr_u25FD, gdiTransformMode);
	}

	// Token: 0x06005D08 RID: 23816 RVA: 0x004A3B04 File Offset: 0x004A2B04
	private void ᜅ()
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
		GdiTransformMode gdiTransformMode = this.ᜁ();
		float num = this.ᜰ().ReadSingle();
		float num2 = this.ᜰ().ReadSingle();
		spr\u25FD spr_u25FD = new spr\u25FD();
		spr_u25FD.ᜁ(num, num2);
		this.ᜬ().ᜂ().ᜀ(spr_u25FD, gdiTransformMode);
	}

	// Token: 0x06005D09 RID: 23817 RVA: 0x004A3B80 File Offset: 0x004A2B80
	private void ᜄ()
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
		spr\u25FD spr_u25FD = this.ᜀ();
		this.ᜬ().ᜂ().ᜀ(spr_u25FD, GdiTransformMode.Set);
	}

	// Token: 0x06005D0A RID: 23818 RVA: 0x004A3BD4 File Offset: 0x004A2BD4
	private void ᜃ()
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
		GdiTransformMode gdiTransformMode = this.ᜁ();
		float num = this.ᜰ().ReadSingle();
		float num2 = this.ᜰ().ReadSingle();
		spr\u25FD spr_u25FD = new spr\u25FD();
		spr_u25FD.ᜀ(num, num2);
		this.ᜬ().ᜂ().ᜀ(spr_u25FD, gdiTransformMode);
	}

	// Token: 0x06005D0B RID: 23819 RVA: 0x004A3C50 File Offset: 0x004A2C50
	private void ᜂ()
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
		spr\u25FD spr_u25FD = this.ᜀ();
		GdiTransformMode gdiTransformMode = this.ᜁ();
		this.ᜬ().ᜂ().ᜀ(spr_u25FD, gdiTransformMode);
	}

	// Token: 0x06005D0C RID: 23820 RVA: 0x004A3CAC File Offset: 0x004A2CAC
	private GdiTransformMode ᜁ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (false)
			{
			}
			bool flag = this.ᜭ().ᜈ().ᜀ(2);
			if (!flag)
			{
				if (true)
				{
				}
				return GdiTransformMode.LeftMultiply;
			}
			break;
		}
		}
		return GdiTransformMode.RightMultiply;
	}

	// Token: 0x06005D0D RID: 23821 RVA: 0x004A3D04 File Offset: 0x004A2D04
	private spr\u25FD ᜀ()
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
		return this.ᜰ().ᜈ();
	}

	// Token: 0x04004006 RID: 16390
	private readonly sprᾣ ᜀ;

	// Token: 0x04004007 RID: 16391
	private readonly spr\u1DB0 ᜁ;

	// Token: 0x04004008 RID: 16392
	private readonly sprᰅ ᜂ;

	// Token: 0x04004009 RID: 16393
	private long ᜃ;

	// Token: 0x0400400A RID: 16394
	private int ᜄ;

	// Token: 0x0400400B RID: 16395
	private bool ᜅ;

	// Token: 0x0400400C RID: 16396
	private Stream ᜆ;
}
