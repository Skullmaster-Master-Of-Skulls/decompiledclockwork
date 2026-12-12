using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	///  Represents the mapping of 3D camera co-ordinates onto the target coordinate system of the annotation.
	/// </summary>
	// Token: 0x020000BD RID: 189
	public class Pdf3DProjection : sprℓ
	{
		/// <summary>
		/// Gets or sets the type of the projection.
		/// </summary>
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x0009E0A0 File Offset: 0x0009D0A0
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x0009E0E4 File Offset: 0x0009D0E4
		public Pdf3DProjectionType ProjectionType
		{
			get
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
			set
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
				this.ᜀ = value;
			}
		}

		/// <summary>
		/// Gets or sets the projection ClipStyle.
		/// </summary>
		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x0009E128 File Offset: 0x0009D128
		// (set) Token: 0x060006BD RID: 1725 RVA: 0x0009E16C File Offset: 0x0009D16C
		public Pdf3DProjectionClipStyle ClipStyle
		{
			get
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
			set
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
				this.ᜁ = value;
			}
		}

		/// <summary>
		///  Gets or sets the scale mode for ortho graphic projections.
		/// </summary>
		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x0009E1B0 File Offset: 0x0009D1B0
		// (set) Token: 0x060006BF RID: 1727 RVA: 0x0009E1F4 File Offset: 0x0009D1F4
		public Pdf3DProjectionOrthoScaleMode OrthoScaleMode
		{
			get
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
			set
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
				this.ᜂ = value;
			}
		}

		/// <summary>
		/// Gets or sets the far clipping distance.
		/// </summary>
		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x0009E238 File Offset: 0x0009D238
		// (set) Token: 0x060006C1 RID: 1729 RVA: 0x0009E27C File Offset: 0x0009D27C
		public float FarClipDistance
		{
			get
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
			set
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
				this.ᜃ = value;
			}
		}

		/// <summary>
		/// Gets or sets the field of view.
		/// </summary>
		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x0009E2C0 File Offset: 0x0009D2C0
		// (set) Token: 0x060006C3 RID: 1731 RVA: 0x0009E304 File Offset: 0x0009D304
		public float FieldOfView
		{
			get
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
				return this.ᜄ;
			}
			set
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
				this.ᜄ = value;
			}
		}

		/// <summary>
		/// Gets or sets the near clipping distance.
		/// </summary>
		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x0009E348 File Offset: 0x0009D348
		// (set) Token: 0x060006C5 RID: 1733 RVA: 0x0009E38C File Offset: 0x0009D38C
		public float NearClipDistance
		{
			get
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
			set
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
				this.ᜅ = value;
			}
		}

		/// <summary>
		/// Gets or sets the projection scaling.
		/// </summary>
		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x0009E3D0 File Offset: 0x0009D3D0
		// (set) Token: 0x060006C7 RID: 1735 RVA: 0x0009E414 File Offset: 0x0009D414
		public float Scaling
		{
			get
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
			set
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
				this.ᜆ = value;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x0009E458 File Offset: 0x0009D458
		internal spr\u1C3E Dictionary
		{
			get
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
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x060006C9 RID: 1737 RVA: 0x0009E49C File Offset: 0x0009D49C
		public Pdf3DProjection()
		{
			this.Initialize();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="type">The Pdf3D Projection Type.</param>
		// Token: 0x060006CA RID: 1738 RVA: 0x0009E4C0 File Offset: 0x0009D4C0
		public Pdf3DProjection(Pdf3DProjectionType type)
			: this()
		{
			this.ᜀ = type;
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x0009E4DC File Offset: 0x0009D4DC
		protected virtual void Initialize()
		{
			int num = 10;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜇ.ᜁ(new sprỨ(this.ᜀ));
			this.ᜇ.ᜁ(PdfNamedAction.b("\udc87\uf389ﲋ\ueb8d", num), new spr\u2017(PdfNamedAction.b("\ud887", num)));
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0009E564 File Offset: 0x0009D564
		private void ᜀ(object A_0, spr\u2353 A_1)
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
			this.Save();
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0009E5A8 File Offset: 0x0009D5A8
		protected virtual void Save()
		{
			int num = 10;
			int num2 = 21;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_01E2;
				case 1:
					if (this.ᜂ == Pdf3DProjectionOrthoScaleMode.Height)
					{
						num2 = 31;
						continue;
					}
					num2 = 23;
					continue;
				case 2:
					goto IL_0463;
				case 3:
					goto IL_01C0;
				case 4:
					if (this.ClipStyle == Pdf3DProjectionClipStyle.ExplicitNearFar)
					{
						num2 = 32;
						continue;
					}
					goto IL_0144;
				case 5:
					this.Dictionary.ᜁ(PdfNamedAction.b("잇좉", num), new spr\u2017(PdfNamedAction.b("\udf87", num)));
					if (true)
					{
					}
					num2 = 24;
					continue;
				case 6:
					goto IL_0144;
				case 7:
					if (this.ᜂ == Pdf3DProjectionOrthoScaleMode.Absolute)
					{
						num2 = 0;
						continue;
					}
					num2 = 1;
					continue;
				case 8:
					if (this.ᜅ >= 0f)
					{
						num2 = 9;
						continue;
					}
					goto IL_0414;
				case 9:
					this.Dictionary.ᜁ(PdfNamedAction.b("욇", num), new spr\u22BC(this.ᜅ));
					num2 = 15;
					continue;
				case 10:
					if (this.ᜂ == Pdf3DProjectionOrthoScaleMode.Min)
					{
						num2 = 20;
						continue;
					}
					num2 = 35;
					continue;
				case 11:
					if (this.ᜀ == Pdf3DProjectionType.Orthographic)
					{
						num2 = 36;
						continue;
					}
					goto IL_01C0;
				case 12:
					if (this.ᜀ == Pdf3DProjectionType.Perspective)
					{
						num2 = 16;
						continue;
					}
					goto IL_0463;
				case 13:
					if (this.ᜁ == Pdf3DProjectionClipStyle.ExplicitNearFar)
					{
						num2 = 17;
						continue;
					}
					goto IL_0414;
				case 14:
					goto IL_04AF;
				case 15:
					goto IL_0414;
				case 16:
					this.Dictionary.ᜁ(PdfNamedAction.b("\ud887\ud989", num), new spr\u22BC(this.ᜆ));
					num2 = 2;
					continue;
				case 17:
					num2 = 8;
					continue;
				case 18:
					num2 = 37;
					continue;
				case 19:
					this.Dictionary.ᜁ(PdfNamedAction.b("캇얉\uda8b", num), new spr\u22BC(this.ᜄ));
					num2 = 28;
					continue;
				case 20:
					goto IL_0291;
				case 22:
					goto IL_03EB;
				case 23:
					if (this.ᜂ == Pdf3DProjectionOrthoScaleMode.Max)
					{
						num2 = 22;
						continue;
					}
					num2 = 10;
					continue;
				case 24:
					goto IL_02D5;
				case 25:
					goto IL_04AF;
				case 26:
					if (this.ᜀ == Pdf3DProjectionType.Perspective)
					{
						num2 = 19;
						continue;
					}
					goto IL_0559;
				case 27:
					goto IL_030E;
				case 28:
					goto IL_0559;
				case 29:
					num2 = 13;
					continue;
				case 30:
					num2 = 12;
					continue;
				case 31:
					goto IL_040F;
				case 32:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_030E;
					default:
						if (false)
						{
						}
						num2 = 42;
						continue;
					}
					break;
				case 33:
					if (this.ᜀ == Pdf3DProjectionType.Orthographic)
					{
						num2 = 29;
						continue;
					}
					goto IL_0414;
				case 34:
					goto IL_0414;
				case 35:
					if (this.ᜂ == Pdf3DProjectionOrthoScaleMode.Width)
					{
						num2 = 5;
						continue;
					}
					return;
				case 36:
					this.Dictionary.ᜁ(PdfNamedAction.b("잇\ud989", num), new spr\u22BC(this.ᜆ));
					num2 = 3;
					continue;
				case 37:
					if (this.ᜅ >= 0f)
					{
						num2 = 38;
						continue;
					}
					goto IL_0489;
				case 38:
					this.Dictionary.ᜁ(PdfNamedAction.b("욇", num), new spr\u22BC(this.ᜅ));
					num2 = 34;
					continue;
				case 39:
					if (this.ᜀ == Pdf3DProjectionType.Perspective)
					{
						num2 = 18;
						continue;
					}
					goto IL_0489;
				case 40:
					this.Dictionary.ᜁ(PdfNamedAction.b("캇", num), new spr\u22BC(this.ᜃ));
					num2 = 6;
					continue;
				case 41:
					if (this.ᜆ > 0f)
					{
						num2 = 30;
						continue;
					}
					goto IL_01C0;
				case 42:
					if (this.ᜃ >= 0f)
					{
						num2 = 40;
						continue;
					}
					goto IL_0144;
				}
				if (this.ClipStyle == Pdf3DProjectionClipStyle.ExplicitNearFar)
				{
					num2 = 27;
					continue;
				}
				this.Dictionary.ᜁ(PdfNamedAction.b("쮇\ud989", num), new spr\u2017(PdfNamedAction.b("즇쒉쪋", num)));
				num2 = 25;
				continue;
				IL_0144:
				num2 = 39;
				continue;
				IL_01C0:
				num2 = 7;
				continue;
				IL_030E:
				this.Dictionary.ᜁ(PdfNamedAction.b("쮇\ud989", num), new spr\u2017(PdfNamedAction.b("킇쒉쪋", num)));
				num2 = 14;
				continue;
				IL_0414:
				num2 = 26;
				continue;
				IL_0463:
				num2 = 11;
				continue;
				IL_0489:
				num2 = 33;
				continue;
				IL_04AF:
				num2 = 4;
				continue;
				IL_0559:
				num2 = 41;
			}
			IL_01E2:
			this.Dictionary.ᜁ(PdfNamedAction.b("잇좉", num), new spr\u2017(PdfNamedAction.b("즇\ue889ﾋ\ue18dﲏ\ue791\ue093\uf395", num)));
			return;
			IL_0291:
			this.Dictionary.ᜁ(PdfNamedAction.b("잇좉", num), new spr\u2017(PdfNamedAction.b("얇\ue389\ue28b", num)));
			return;
			IL_02D5:
			return;
			IL_03EB:
			this.Dictionary.ᜁ(PdfNamedAction.b("잇좉", num), new spr\u2017(PdfNamedAction.b("얇\ueb89\uf48b", num)));
			return;
			IL_040F:
			this.Dictionary.ᜁ(PdfNamedAction.b("잇좉", num), new spr\u2017(PdfNamedAction.b("삇", num)));
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x0009EBCC File Offset: 0x0009DBCC
		spr\u23E2 sprℓ.Element
		{
			get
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
				return this.ᜇ;
			}
		}

		// Token: 0x0400064B RID: 1611
		private Pdf3DProjectionType ᜀ;

		// Token: 0x0400064C RID: 1612
		private Pdf3DProjectionClipStyle ᜁ;

		// Token: 0x0400064D RID: 1613
		private Pdf3DProjectionOrthoScaleMode ᜂ;

		// Token: 0x0400064E RID: 1614
		private float ᜃ;

		// Token: 0x0400064F RID: 1615
		private string \u25D9\u009C\u00A4\u00A2;

		// Token: 0x04000650 RID: 1616
		private float ᜄ;

		// Token: 0x04000651 RID: 1617
		private bool \u2609\u0093\u00AF\u009B;

		// Token: 0x04000652 RID: 1618
		private string[] \u2460\u009C\u00A4\u0088;

		// Token: 0x04000653 RID: 1619
		private float ᜅ;

		// Token: 0x04000654 RID: 1620
		private bool \u2593\u0085\u009C\u00A5;

		// Token: 0x04000655 RID: 1621
		private float ᜆ;

		// Token: 0x04000656 RID: 1622
		private long \u2460\u00A5\u0084\u00A3;

		// Token: 0x04000657 RID: 1623
		private spr\u1C3E ᜇ = new spr\u1C3E();
	}
}
