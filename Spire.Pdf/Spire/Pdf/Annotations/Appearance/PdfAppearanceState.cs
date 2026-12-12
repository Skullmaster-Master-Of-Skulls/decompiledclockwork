using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Annotations.Appearance
{
	/// <summary>
	/// Represents the states of an annotation's appearance.
	/// </summary>
	// Token: 0x02000D33 RID: 3379
	public class PdfAppearanceState : sprℓ
	{
		/// <summary>
		/// Gets or sets the active state template.
		/// </summary>
		/// <value>The  object specifies an active state template.</value>
		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06006657 RID: 26199 RVA: 0x0052B350 File Offset: 0x0052A350
		// (set) Token: 0x06006658 RID: 26200 RVA: 0x0052B394 File Offset: 0x0052A394
		public PdfTemplate On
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
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						goto IL_0051;
					}
					if (true)
					{
					}
					if (this.ᜀ == value)
					{
						break;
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
						num = 1;
						continue;
					}
					IL_0051:
					this.ᜀ = value;
					num = 0;
				}
			}
		}

		/// <summary>
		/// Gets or sets the inactive state.
		/// </summary>
		/// <value>The  object specifies an inactive state template.</value>
		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06006659 RID: 26201 RVA: 0x0052B410 File Offset: 0x0052A410
		// (set) Token: 0x0600665A RID: 26202 RVA: 0x0052B454 File Offset: 0x0052A454
		public PdfTemplate Off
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
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						return;
					case 2:
						goto IL_0049;
					}
					if (this.ᜁ == value)
					{
						break;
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
						num = 2;
						continue;
					}
					IL_0049:
					this.ᜁ = value;
					if (true)
					{
					}
					num = 1;
				}
			}
		}

		/// <summary>
		/// Gets or sets the mapping name of the active state.
		/// </summary>
		/// <value>String specifies the mapping name of the active state.</value>
		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x0600665B RID: 26203 RVA: 0x0052B4D0 File Offset: 0x0052A4D0
		// (set) Token: 0x0600665C RID: 26204 RVA: 0x0052B514 File Offset: 0x0052A514
		public string OnMappingName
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
				int num = 11;
				if (value == null)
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
						throw new ArgumentNullException(PdfNamedAction.b("욈\ue58a삌\uee8e\ue190\ue392ﲔ練ﺘ햚ﲜ\uf29e쒠", num));
					}
				}
				this.ᜃ = value;
			}
		}

		/// <summary>
		/// Gets or sets the mapping name of the inactive state.
		/// </summary>
		/// <value>String specifies the mapping name of the inactive state.</value>
		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x0600665D RID: 26205 RVA: 0x0052B578 File Offset: 0x0052A578
		// (set) Token: 0x0600665E RID: 26206 RVA: 0x0052B5BC File Offset: 0x0052A5BC
		public string OffMappingName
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
				int num = 12;
				if (value == null)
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
						throw new ArgumentNullException(PdfNamedAction.b("얉\uea8b\ue88d\udd8f\uf391\ue493\ue695\uf197\uf499ﮛ킝솟쾡솣", num));
					}
				}
				this.ᜄ = value;
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x0600665F RID: 26207 RVA: 0x0052B620 File Offset: 0x0052A620
		public PdfAppearanceState()
		{
			int num = 9;
			this.ᜂ = new spr\u1C3E();
			this.ᜃ = PdfNamedAction.b("\ude86\uec88\uf88a", num);
			this.ᜄ = PdfNamedAction.b("좆\uef88\ued8a", num);
			base..ctor();
			this.ᜂ.ᜁ(new sprỨ(this.ᜀ));
		}

		// Token: 0x06006660 RID: 26208 RVA: 0x0052B688 File Offset: 0x0052A688
		private void ᜀ(object A_0, spr\u2353 A_1)
		{
			for (;;)
			{
				IL_0000:
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜁ == null)
						{
							return;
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
							num = 4;
							continue;
						}
						break;
					case 1:
						goto IL_0068;
					case 2:
						return;
					case 3:
						this.ᜂ.ᜁ(this.ᜃ, new spr\u1736(this.ᜀ));
						num = 1;
						continue;
					case 4:
						this.ᜂ.ᜁ(this.ᜄ, new spr\u1736(this.ᜁ));
						num = 2;
						continue;
					}
					if (this.ᜀ != null)
					{
						if (true)
						{
						}
						num = 3;
						continue;
					}
					IL_0068:
					num = 0;
				}
			}
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06006661 RID: 26209 RVA: 0x0052B76C File Offset: 0x0052A76C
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
				return this.ᜂ;
			}
		}

		// Token: 0x04004D08 RID: 19720
		private int \u2460\u009D\u0088\u00A1;

		// Token: 0x04004D09 RID: 19721
		private PdfTemplate ᜀ;

		// Token: 0x04004D0A RID: 19722
		private byte \u25D9\u009E\u00B0\u0086;

		// Token: 0x04004D0B RID: 19723
		private PdfTemplate ᜁ;

		// Token: 0x04004D0C RID: 19724
		private bool \u25D9\u0082\u008C\u0080;

		// Token: 0x04004D0D RID: 19725
		private spr\u1C3E ᜂ;

		// Token: 0x04004D0E RID: 19726
		private string ᜃ;

		// Token: 0x04004D0F RID: 19727
		private long \u2460\u00A3\u0090\u00AC;

		// Token: 0x04004D10 RID: 19728
		private bool \u2593\u008B\u00A0\u00A4;

		// Token: 0x04004D11 RID: 19729
		private string ᜄ;
	}
}
