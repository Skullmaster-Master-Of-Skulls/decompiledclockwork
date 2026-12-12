using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Annotations.Appearance
{
	/// <summary>
	/// Represents the appearance of an annotation.
	/// </summary>
	// Token: 0x02000D35 RID: 3381
	public class PdfAppearance : sprℓ
	{
		/// <summary>
		/// Gets or sets  object which applied to annotation in normal state.
		/// </summary>
		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06006667 RID: 26215 RVA: 0x0052BA30 File Offset: 0x0052AA30
		// (set) Token: 0x06006668 RID: 26216 RVA: 0x0052BAEC File Offset: 0x0052AAEC
		public PdfTemplate Normal
		{
			get
			{
				int num = 17;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						this.ᜀ = new PdfTemplate(this.ᜃ.Size);
						this.ᜄ.ᜁ(PdfNamedAction.b("솎", num), new spr\u1736(this.ᜀ));
						num2 = 2;
						continue;
					case 2:
						goto IL_0083;
					}
					if (true)
					{
					}
					if (this.ᜀ == null)
					{
						num2 = 1;
						continue;
					}
					IL_0083:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0099;
					}
				}
				IL_0099:
				if (false)
				{
				}
				return this.ᜀ;
			}
			set
			{
				int num = 18;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0038;
					case 1:
						if (this.ᜀ != value)
						{
							num2 = 2;
							continue;
						}
						return;
					case 2:
						goto IL_004C;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_004C;
						default:
							goto IL_0095;
						}
						break;
					}
					if (value == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 1;
					continue;
					IL_004C:
					this.ᜀ = value;
					this.ᜄ.ᜁ(PdfNamedAction.b("\ude8f", num), new spr\u1736(this.ᜀ));
					num2 = 4;
				}
				IL_0038:
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ude8f\ufd91\ue693ﮕ聯\uf699", num));
				IL_0095:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Gets or sets  object which applied to the annotation on hovering the mouse.
		/// </summary>
		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06006669 RID: 26217 RVA: 0x0052BBCC File Offset: 0x0052ABCC
		// (set) Token: 0x0600666A RID: 26218 RVA: 0x0052BC88 File Offset: 0x0052AC88
		public PdfTemplate MouseHover
		{
			get
			{
				int num = 8;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						this.ᜁ = new PdfTemplate(this.ᜃ.Size);
						this.ᜄ.ᜁ(PdfNamedAction.b("풅", num), new spr\u1736(this.ᜁ));
						num2 = 2;
						continue;
					case 2:
						goto IL_007B;
					}
					if (this.ᜁ == null)
					{
						num2 = 1;
						continue;
					}
					IL_007B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0091;
					}
				}
				IL_0091:
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜁ;
			}
			set
			{
				int num = 11;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_006D;
					case 1:
						this.ᜁ = value;
						this.ᜄ.ᜁ(PdfNamedAction.b("\udb88", num), new spr\u1736(this.ᜁ));
						num2 = 0;
						continue;
					}
					if (this.ᜁ != value)
					{
						num2 = 1;
						continue;
					}
					IL_006D:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0083;
					}
				}
				IL_0083:
				if (true)
				{
				}
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Gets or sets  object which applied to an annotation when mouse button is pressed.
		/// </summary>
		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x0600666B RID: 26219 RVA: 0x0052BD30 File Offset: 0x0052AD30
		// (set) Token: 0x0600666C RID: 26220 RVA: 0x0052BDEC File Offset: 0x0052ADEC
		public PdfTemplate Pressed
		{
			get
			{
				int num = 15;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						if (true)
						{
						}
						goto IL_0083;
					case 2:
						this.ᜂ = new PdfTemplate(this.ᜃ.Size);
						this.ᜄ.ᜁ(PdfNamedAction.b("즌", num), new spr\u1736(this.ᜂ));
						num2 = 1;
						continue;
					}
					if (this.ᜂ == null)
					{
						num2 = 2;
						continue;
					}
					IL_0083:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0099;
					}
				}
				IL_0099:
				if (false)
				{
				}
				return this.ᜂ;
			}
			set
			{
				int num = 4;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜂ = value;
						this.ᜄ.ᜁ(PdfNamedAction.b("욁", num), new spr\u1736(this.ᜂ));
						num2 = 1;
						continue;
					case 1:
						return;
					}
					if (true)
					{
					}
					if (value == this.ᜂ)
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
						num2 = 0;
						break;
					}
				}
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="annotation">The  object specifies the annotation.</param>
		// Token: 0x0600666D RID: 26221 RVA: 0x0052BE98 File Offset: 0x0052AE98
		public PdfAppearance(PdfAnnotation annotation)
		{
			this.ᜃ = annotation;
			PdfTemplate normal = this.Normal;
			PdfCanvas graphics = normal.Graphics;
		}

		// Token: 0x0600666E RID: 26222 RVA: 0x0052BECC File Offset: 0x0052AECC
		internal PdfTemplate ᜀ()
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

		// Token: 0x0600666F RID: 26223 RVA: 0x0052BF10 File Offset: 0x0052AF10
		internal PdfTemplate ᜁ()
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

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06006670 RID: 26224 RVA: 0x0052BF54 File Offset: 0x0052AF54
		spr\u23E2 sprℓ.Element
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
		}

		// Token: 0x04004D18 RID: 19736
		private byte \u25D8\u0088\u00B0\u008C;

		// Token: 0x04004D19 RID: 19737
		private PdfTemplate ᜀ;

		// Token: 0x04004D1A RID: 19738
		private PdfTemplate ᜁ;

		// Token: 0x04004D1B RID: 19739
		private byte[] \u25D8\u00A2\u0092\u0085;

		// Token: 0x04004D1C RID: 19740
		private string \u2609\u0084\u00B0\u008B;

		// Token: 0x04004D1D RID: 19741
		private float[] \u2460\u0080\u00A2\u0080;

		// Token: 0x04004D1E RID: 19742
		private PdfTemplate ᜂ;

		// Token: 0x04004D1F RID: 19743
		private PdfAnnotation ᜃ;

		// Token: 0x04004D20 RID: 19744
		private spr\u1C3E ᜄ = new spr\u1C3E();
	}
}
