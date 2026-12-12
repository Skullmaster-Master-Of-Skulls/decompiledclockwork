using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the clipping portion of the 3D artwork for the purpose of showing artwork cross sections.
	/// </summary>
	// Token: 0x020000DC RID: 220
	public class Pdf3DCrossSection : sprℓ
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x060007AF RID: 1967 RVA: 0x000A5D9C File Offset: 0x000A4D9C
		public Pdf3DCrossSection()
		{
			this.Initialize();
		}

		/// <summary>
		/// Gets or sets the center of the cutting plane. 
		/// <remarks>A three element array specifying the center of rotation on the cutting plane in world space coordinates.</remarks>
		/// </summary>
		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x000A5DC0 File Offset: 0x000A4DC0
		// (set) Token: 0x060007B1 RID: 1969 RVA: 0x000A5E04 File Offset: 0x000A4E04
		public float[] Center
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
				int num = 6;
				for (;;)
				{
					this.ᜀ = value;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00B3;
						case 1:
							num2 = 3;
							continue;
						case 2:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00B3;
							default:
								if (false)
								{
								}
								if (this.ᜀ != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_0070;
							}
							break;
						case 3:
							if (this.ᜀ.Length < 3)
							{
								num2 = 0;
								continue;
							}
							return;
						}
						break;
					}
				}
				IL_0070:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("잃\ue385\ue687ﺉ\ue98bﲍ뺏\ude91\uf193\uf895ﾗ\uee99\uf49b", num), PdfNamedAction.b("잃\ue385\ue687ﺉ\ue98bﲍ낏펑\ue693\ue495聯\ue399벛\uf09d얟잡삣蚥얧얩\udeab쮭邯욱\udcb3ힵ횷骹辻麽ꖿ껁ꇃꯅ귇\ua4c9룋뷍ﻏ", num));
				IL_00B3:
				goto IL_0070;
			}
		}

		/// <summary>
		/// Gets or sets the cutting plane color. 
		/// </summary>
		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x000A5EC8 File Offset: 0x000A4EC8
		// (set) Token: 0x060007B3 RID: 1971 RVA: 0x000A5F0C File Offset: 0x000A4F0C
		public PdfRGBColor Color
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
		/// Gets or sets the intersection color.
		/// </summary>
		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x000A5F50 File Offset: 0x000A4F50
		// (set) Token: 0x060007B5 RID: 1973 RVA: 0x000A5F94 File Offset: 0x000A4F94
		public PdfRGBColor IntersectionColor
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
		/// Gets or sets a value indicating whether the intersection of cutting plane with 3D artwork is visible.
		/// </summary>
		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x000A5FD8 File Offset: 0x000A4FD8
		// (set) Token: 0x060007B7 RID: 1975 RVA: 0x000A601C File Offset: 0x000A501C
		public bool IntersectionIsVisible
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
		/// Gets or sets the cutting plane opacity. 
		/// <remarks>The opacity is given in percents, 100 is full opacity, 0 is no opacity.</remarks>
		/// </summary>
		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x000A6060 File Offset: 0x000A5060
		// (set) Token: 0x060007B9 RID: 1977 RVA: 0x000A60A4 File Offset: 0x000A50A4
		public float Opacity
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
				return this.ᜅ;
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
				this.ᜅ = value;
			}
		}

		/// <summary>
		/// Gets or sets the orientation of the cutting plane. 
		/// <value>A three-element array specifying the orientation of the cutting plane in world space, where each value represents the orientation in relation to the X, Y, and Z axes, respectively. </value>
		/// <remarks>If the array has more than 3 elements, only the first 3 will be considered. Exactly one of the values must be null, indicating an initial state of the cutting plane that is perpendicular to the corresponding axis and clipping all geometry on the positive side of that axis. The other two values must be numbers indicating the rotation of the plane, in degrees, around their corresponding axes. The order in which these rotations are applied should match the order in which the values appear in the array. </remarks>
		/// </summary>
		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060007BA RID: 1978 RVA: 0x000A60E8 File Offset: 0x000A50E8
		// (set) Token: 0x060007BB RID: 1979 RVA: 0x000A612C File Offset: 0x000A512C
		public object[] Orientation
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
				return this.ᜄ;
			}
			set
			{
				int num = 13;
				for (;;)
				{
					this.ᜄ = value;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.ᜄ.Length < 3)
							{
								num2 = 1;
								continue;
							}
							return;
						case 1:
							goto IL_00B3;
						case 2:
							num2 = 0;
							continue;
						case 3:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00B3;
							default:
								if (false)
								{
								}
								if (this.ᜄ != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_0070;
							}
							break;
						}
						break;
					}
				}
				IL_0070:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("쒊ﾌ\ue68e\uf490ﶒ\ue194\uf696\ued98\uf29a\uf29c\uf19e辠\uefa2삤즦캨\udfaa얬", num), PdfNamedAction.b("쒊ﾌ\ue68e\uf490ﶒ\ue194\uf696\ued98\uf29a\uf29c\uf19e膠\ue2a2\ud7a4햦좨튪趬솮풰횲톴鞶풸풺쾼\udabe\ue1c0럂귄ꛆꟈ\uebcaﻌ\uefce듐뿒냔뫖볘뗚\ua9dc곞쿠", num));
				IL_00B3:
				goto IL_0070;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060007BC RID: 1980 RVA: 0x000A61F0 File Offset: 0x000A51F0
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
				return this.ᜆ;
			}
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x000A6234 File Offset: 0x000A5234
		protected virtual void Initialize()
		{
			int num = 8;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜆ.ᜁ(new sprỨ(this.ᜀ));
			this.ᜆ.ᜁ(PdfNamedAction.b("튅\uf187憎\ue98b", num), new spr\u2017(PdfNamedAction.b("떅첇즉ﺋ\ue18d\ue38f\ue191잓\uf395ﮗ\uee99\uf59b\uf19d캟", num)));
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x000A62BC File Offset: 0x000A52BC
		private void ᜀ(object A_0, spr\u2353 A_1)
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
			this.Save();
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x000A6300 File Offset: 0x000A5300
		protected virtual void Save()
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 10;
				for (;;)
				{
					if (true)
					{
					}
					spr\u2077 spr_u;
					switch (num2)
					{
					case 0:
						goto IL_013F;
					case 1:
						if (this.ᜄ != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_02B3;
					case 2:
						spr_u = new spr\u2077();
						num2 = 8;
						continue;
					case 3:
						goto IL_0092;
					case 4:
						spr_u.ᜀ(1, new spr\u2017(PdfNamedAction.b("\ue885ﶇ\ue689\ue08b", num)));
						num2 = 3;
						continue;
					case 5:
						spr_u.ᜀ(0, new spr\u2017(PdfNamedAction.b("\ue885ﶇ\ue689\ue08b", num)));
						num2 = 16;
						continue;
					case 6:
						goto IL_0245;
					case 7:
						goto IL_018E;
					case 8:
						if (this.ᜄ[0] == null)
						{
							num2 = 5;
							continue;
						}
						spr_u.ᜀ(0, new spr\u2017((string)this.ᜄ[0]));
						num2 = 6;
						continue;
					case 9:
						if (this.ᜄ[2] == null)
						{
							num2 = 11;
							continue;
						}
						spr_u.ᜀ(2, new spr\u2017((string)this.ᜄ[2]));
						num2 = 13;
						continue;
					case 11:
						IL_00B1:
						spr_u.ᜀ(2, new spr\u2017(PdfNamedAction.b("\ue885ﶇ\ue689\ue08b", num)));
						num2 = 7;
						continue;
					case 12:
						this.Dictionary.ᜁ(PdfNamedAction.b("얅", num), new spr\u2077(this.ᜀ));
						num2 = 0;
						continue;
					case 13:
						goto IL_018E;
					case 14:
						if (this.ᜄ[1] == null)
						{
							num2 = 4;
							continue;
						}
						spr_u.ᜀ(1, new spr\u2017((string)this.ᜄ[1]));
						num2 = 17;
						continue;
					case 15:
						goto IL_01B9;
					case 16:
						goto IL_0245;
					case 17:
						goto IL_0092;
					}
					if (this.ᜀ != null)
					{
						num2 = 12;
						continue;
					}
					goto IL_013F;
					IL_0092:
					num2 = 9;
					continue;
					IL_0245:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B1;
					default:
						if (false)
						{
						}
						num2 = 14;
						continue;
					}
					IL_013F:
					num2 = 1;
					continue;
					IL_018E:
					this.Dictionary.ᜀ(PdfNamedAction.b("즅", num), new spr\u2077(spr_u));
					num2 = 15;
				}
				IL_01B9:
				IL_02B3:
				this.Dictionary.ᜁ(PdfNamedAction.b("횅잇", num), new spr\u22BC(this.ᜅ));
				float num3 = (float)this.ᜁ.R / 255f;
				float num4 = (float)this.ᜁ.G / 255f;
				float num5 = (float)this.ᜁ.B / 255f;
				spr\u2077 spr_u2 = new spr\u2077();
				spr_u2.ᜀ(0, new spr\u2017(PdfNamedAction.b("슅\ued87ﲉ\ue58b\ued8d\uf58f삑펓풕", num)));
				spr_u2.ᜀ(1, new spr\u22BC(num3));
				spr_u2.ᜀ(2, new spr\u22BC(num4));
				spr_u2.ᜀ(3, new spr\u22BC(num5));
				this.Dictionary.ᜀ(PdfNamedAction.b("횅쮇", num), new spr\u2077(spr_u2));
				float num6 = (float)this.ᜂ.R / 255f;
				float num7 = (float)this.ᜂ.G / 255f;
				float num8 = (float)this.ᜂ.B / 255f;
				spr\u2077 spr_u3 = new spr\u2077();
				spr_u3.ᜀ(0, new spr\u2017(PdfNamedAction.b("슅\ued87ﲉ\ue58b\ued8d\uf58f삑펓풕", num)));
				spr_u3.ᜀ(1, new spr\u22BC(num6));
				spr_u3.ᜀ(2, new spr\u22BC(num7));
				spr_u3.ᜀ(3, new spr\u22BC(num8));
				this.Dictionary.ᜀ(PdfNamedAction.b("쾅쮇", num), new spr\u2077(spr_u3));
				this.Dictionary.ᜁ(PdfNamedAction.b("쾅\ude87", num), new spr\u1DD5(this.ᜃ));
				return;
			}
			}
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060007C0 RID: 1984 RVA: 0x000A6758 File Offset: 0x000A5758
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
				return this.ᜆ;
			}
		}

		// Token: 0x04000722 RID: 1826
		private byte \u2460\u0085\u0095\u0091;

		// Token: 0x04000723 RID: 1827
		private float[] ᜀ;

		// Token: 0x04000724 RID: 1828
		private PdfRGBColor ᜁ;

		// Token: 0x04000725 RID: 1829
		private bool[] \u25D8\u0097\u0082\u009E;

		// Token: 0x04000726 RID: 1830
		private int \u2460\u0085\u00A8\u0082;

		// Token: 0x04000727 RID: 1831
		private PdfRGBColor ᜂ;

		// Token: 0x04000728 RID: 1832
		private byte \u2593\u008D\u0083\u00AE;

		// Token: 0x04000729 RID: 1833
		private bool ᜃ;

		// Token: 0x0400072A RID: 1834
		private object[] ᜄ;

		// Token: 0x0400072B RID: 1835
		private float ᜅ;

		// Token: 0x0400072C RID: 1836
		private spr\u1C3E ᜆ = new spr\u1C3E();
	}
}
