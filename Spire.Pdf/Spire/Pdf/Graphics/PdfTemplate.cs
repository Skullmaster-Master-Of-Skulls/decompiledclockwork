using System;
using System.Drawing;
using System.IO;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents Pdf Template object.
	/// </summary>
	// Token: 0x02000EDE RID: 3806
	public class PdfTemplate : PdfShapeWidget, sprℓ
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="size">The size.</param>
		// Token: 0x06006F2E RID: 28462 RVA: 0x005A3E20 File Offset: 0x005A2E20
		public PdfTemplate(SizeF size)
			: this(size.Width, size.Height)
		{
		}

		// Token: 0x06006F2F RID: 28463 RVA: 0x005A3E44 File Offset: 0x005A2E44
		internal PdfTemplate(SizeF A_0, bool A_1)
			: this(A_0.Width, A_0.Height)
		{
			this.ᜅ = A_1;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		// Token: 0x06006F30 RID: 28464 RVA: 0x005A3E6C File Offset: 0x005A2E6C
		public PdfTemplate(float width, float height)
		{
			this.ᜅ = true;
			base..ctor();
			this.ᜁ = new sprᩏ();
			this.ᜀ(new SizeF(width, height));
			this.ᜃ();
		}

		// Token: 0x06006F31 RID: 28465 RVA: 0x005A3EA4 File Offset: 0x005A2EA4
		internal PdfTemplate(PointF A_0, SizeF A_1, MemoryStream A_2, spr\u1C3E A_3)
		{
			int num = 12;
			this.ᜅ = true;
			base..ctor();
			if (A_1 == SizeF.Empty)
			{
				throw new ArgumentException(PdfNamedAction.b("\ude89\ue48b\ueb8d낏\ue191ﶓ\uec95ﶗ몙\uf39b\uf89d肟횡첣쎥袧쒩즫\ud9ad邯\ue2b1킳킵\uecb7\udfb9톻캽겿ꏁ냃ꏅ\ue8c7꧉귋ꃍ\uf7cfꛑ\uf4d3듕뷗龎맛돝郟雡鷣죥", num));
			}
			if (A_2 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("黎\uf88bﲍ\uf58f\uf391煉", num));
			}
			this.ᜁ = new sprᩏ();
			if (A_0.X < 0f)
			{
				goto IL_007A;
			}
			if (A_0.Y < 0f)
			{
				goto IL_007A;
			}
			this.ᜀ(A_1);
			IL_0046:
			this.ᜃ();
			A_2.WriteTo(this.ᜁ.ᜆ());
			if (A_3 != null)
			{
				this.ᜁ.ᜀ(PdfNamedAction.b("\ud889\ue98bﶍﾏ\ue791\ue693\uf595ﶗ\ue999", num), new spr\u1C3E(A_3));
				this.ᜂ = new spr\u25C9(A_3);
			}
			this.ᜄ = true;
			return;
			IL_007A:
			this.ᜀ(A_0, A_1);
			goto IL_0046;
		}

		// Token: 0x06006F32 RID: 28466 RVA: 0x005A3FA0 File Offset: 0x005A2FA0
		internal PdfTemplate(SizeF A_0, MemoryStream A_1, spr\u1C3E A_2)
		{
			int num = 6;
			this.ᜅ = true;
			base..ctor();
			if (A_0 == SizeF.Empty)
			{
				throw new ArgumentException(PdfNamedAction.b("킃\uee85\ued87ꪉﾋ\ue78d\uea8f\uf791뒓\uf595聯\uf499벛\uf09d쾟횡蒣쒥춧誩즫쎭삯욱춳颵", num));
			}
			if (A_1 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf783\uf285慎\uef89\ued8b\ue38d", num));
			}
			this.ᜁ = new sprᩏ();
			this.ᜀ(A_0);
			this.ᜃ();
			A_1.WriteTo(this.ᜁ.ᜆ());
			if (A_2 != null)
			{
				this.ᜁ.ᜀ(PdfNamedAction.b("횃\ue385ﮇ\ue589曆ﲍ\uf38f\uf791\ue793", num), new spr\u1C3E(A_2));
				this.ᜂ = new spr\u25C9(A_2);
			}
			this.ᜄ = true;
		}

		// Token: 0x06006F33 RID: 28467 RVA: 0x005A4068 File Offset: 0x005A3068
		internal PdfTemplate(sprᩏ A_0)
		{
			int num = 1;
			this.ᜅ = true;
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\u0b7e\ue480\uee82\uf584\ueb86\ue888ﾊ\ue88c", num));
			}
			this.ᜁ = A_0;
			spr\u23E2 spr_u23E = spr\u202B.ᜂ(this.ᜁ.ᜈ(PdfNamedAction.b("㵾쎀\uec82ﶄ", num)));
			this.ᜃ = (spr_u23E as spr\u2077).ᜃ().Size;
			this.ᜄ = true;
		}

		/// <summary>
		/// Gets graphics context of the template.
		/// </summary>
		/// <remarks>It will return null, if the template is read-only.</remarks>
		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06006F34 RID: 28468 RVA: 0x005A40EC File Offset: 0x005A30EC
		public PdfCanvas Graphics
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00D3;
					case 1:
						if (this.ᜀ == null)
						{
							num = 0;
							continue;
						}
						goto IL_0104;
					case 3:
						goto IL_0102;
					case 4:
						this.ᜀ = null;
						num = 7;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D3;
						default:
							if (false)
							{
							}
							this.ᜀ.ᜆ();
							num = 3;
							continue;
						}
						break;
					case 6:
						if (this.ᜅ)
						{
							num = 5;
							continue;
						}
						goto IL_0104;
					case 7:
						goto IL_00EA;
					}
					if (this.ᜄ)
					{
						num = 4;
						continue;
					}
					num = 1;
					continue;
					IL_00D3:
					if (true)
					{
					}
					PdfCanvas.ᜀ ᜀ = new PdfCanvas.ᜀ(this.ᜂ);
					this.ᜀ = new PdfCanvas(this.Size, ᜀ, this.ᜁ);
					num = 6;
				}
				IL_00EA:
				IL_0102:
				IL_0104:
				return this.ᜀ;
			}
		}

		/// <summary>
		/// Gets the size of the template.
		/// </summary>
		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06006F35 RID: 28469 RVA: 0x005A4204 File Offset: 0x005A3204
		public SizeF Size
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
		}

		/// <summary>
		/// Gets the width of the template.
		/// </summary>
		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06006F36 RID: 28470 RVA: 0x005A4248 File Offset: 0x005A3248
		public float Width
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
				return this.Size.Width;
			}
		}

		/// <summary>
		/// Gets the height of the template.
		/// </summary>
		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06006F37 RID: 28471 RVA: 0x005A4294 File Offset: 0x005A3294
		public float Height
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
				return this.Size.Height;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the template is read-only.
		/// </summary>
		/// <value><c>true</c> if the template is read-only; otherwise, <c>false</c>.</value>
		/// <remarks>Read-only templates does not expose graphics. They just return null.</remarks>
		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x06006F38 RID: 28472 RVA: 0x005A42E0 File Offset: 0x005A32E0
		public bool ReadOnly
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

		/// <summary>
		/// Resets the template and sets the specified size.
		/// </summary>
		/// <param name="size">The size.</param>
		// Token: 0x06006F39 RID: 28473 RVA: 0x005A4324 File Offset: 0x005A3324
		public void Reset(SizeF size)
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
			this.ᜀ(size);
			this.Reset();
		}

		/// <summary>
		/// Resets an instance.
		/// </summary>
		// Token: 0x06006F3A RID: 28474 RVA: 0x005A436C File Offset: 0x005A336C
		public void Reset()
		{
			int num = 11;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					return;
				case 2:
					if (true)
					{
					}
					this.ᜂ = null;
					this.ᜁ.ᜇ(PdfNamedAction.b("\udb88\uee8aﺌ\ue08e\ue490\ue192\uf694\uf296\uea98", num));
					num2 = 4;
					continue;
				case 3:
					this.ᜀ.ᜀ(this.Size);
					num2 = 1;
					continue;
				case 4:
					IL_00D7:
					goto IL_0070;
				case 5:
					if (this.ᜀ != null)
					{
						num2 = 3;
						continue;
					}
					return;
				}
				if (this.ᜂ != null)
				{
					num2 = 2;
					continue;
				}
				IL_0070:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D7;
				default:
					if (false)
					{
					}
					num2 = 5;
					break;
				}
			}
		}

		/// <summary>
		/// Gets the wrapped element.
		/// </summary>
		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x06006F3B RID: 28475 RVA: 0x005A4454 File Offset: 0x005A3454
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
				return this.ᜁ;
			}
		}

		// Token: 0x06006F3C RID: 28476 RVA: 0x005A4498 File Offset: 0x005A3498
		protected override RectangleF GetBoundsInternal()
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
			return new RectangleF(PointF.Empty, this.Size);
		}

		// Token: 0x06006F3D RID: 28477 RVA: 0x005A44E4 File Offset: 0x005A34E4
		protected override void DrawInternal(PdfCanvas graphics)
		{
			int num = 5;
			if (graphics == null)
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0024;
					}
				}
				IL_0024:
				if (false)
				{
				}
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue482\uf784\ue686麗\ue38a\ue48c\uec8e\ue290", num));
			}
			graphics.DrawTemplate(this, PointF.Empty);
		}

		// Token: 0x06006F3E RID: 28478 RVA: 0x005A4550 File Offset: 0x005A3550
		private void ᜃ()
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
			this.ᜁ();
			this.ᜀ();
		}

		// Token: 0x06006F3F RID: 28479 RVA: 0x005A4598 File Offset: 0x005A3598
		private spr\u25C9 ᜂ()
		{
			int num = 3;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					this.ᜂ = new spr\u25C9();
					this.ᜁ.ᜀ(PdfNamedAction.b("펀\ue682\uf684\ue886ﲈ力\uee8c\uea8e\ue290", num), this.ᜂ);
					goto IL_0069;
				case 2:
					goto IL_007D;
				}
				if (true)
				{
				}
				if (this.ᜂ == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_007D;
				IL_0069:
				num2 = 2;
				continue;
				IL_007D:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0069;
				default:
					goto IL_0093;
				}
			}
			IL_0093:
			if (false)
			{
			}
			return this.ᜂ;
		}

		// Token: 0x06006F40 RID: 28480 RVA: 0x005A4644 File Offset: 0x005A3644
		private void ᜁ()
		{
			int num = 11;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			spr\u2017 spr_u = this.ᜁ.ᜅ(PdfNamedAction.b("톈쒊\uef8c\ue58e\uf490\uf092\ue194", num));
			this.ᜁ.ᜀ(PdfNamedAction.b("\udd88\uf28aﶌ\uea8e", num), spr_u);
		}

		// Token: 0x06006F41 RID: 28481 RVA: 0x005A46BC File Offset: 0x005A36BC
		private void ᜀ()
		{
			int num = 7;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			spr\u2017 spr_u = this.ᜁ.ᜅ(PdfNamedAction.b("쎄\ue886ﮈ\ue68a", num));
			this.ᜁ.ᜀ(PdfNamedAction.b("횄\uf286\ueb88ﾊ\uf48cﾎ\uf490", num), spr_u);
		}

		// Token: 0x06006F42 RID: 28482 RVA: 0x005A4734 File Offset: 0x005A3734
		private void ᜀ(SizeF A_0)
		{
			int num = 5;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			RectangleF rectangleF = new RectangleF(PointF.Empty, A_0);
			spr\u2077 spr_u = spr\u2077.ᜀ(rectangleF);
			this.ᜁ.ᜀ(PdfNamedAction.b("솂임\ue886\uf188", num), spr_u);
			this.ᜃ = A_0;
		}

		// Token: 0x06006F43 RID: 28483 RVA: 0x005A47B0 File Offset: 0x005A37B0
		private void ᜀ(PointF A_0, SizeF A_1)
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
			spr\u2077 spr_u = new spr\u2077(new float[] { A_0.X, A_0.Y, A_1.Width, A_1.Height });
			this.ᜁ.ᜀ(PdfNamedAction.b("튏킑ﮓ\uee95", num), spr_u);
			this.ᜃ = A_1;
		}

		// Token: 0x04005D0A RID: 23818
		private bool \u2593\u0081\u00A2\u00A9;

		// Token: 0x04005D0B RID: 23819
		private new PdfCanvas ᜀ;

		// Token: 0x04005D0C RID: 23820
		internal sprᩏ ᜁ;

		// Token: 0x04005D0D RID: 23821
		private int \u25D9\u009A\u00B0\u008C;

		// Token: 0x04005D0E RID: 23822
		private int[] \u2460\u0092\u00A5\u0082;

		// Token: 0x04005D0F RID: 23823
		private byte \u25D9\u00AB\u00AE\u007F;

		// Token: 0x04005D10 RID: 23824
		private string[] \u25D9\u007F\u0092\u0090;

		// Token: 0x04005D11 RID: 23825
		private spr\u25C9 ᜂ;

		// Token: 0x04005D12 RID: 23826
		private SizeF ᜃ;

		// Token: 0x04005D13 RID: 23827
		private bool ᜄ;

		// Token: 0x04005D14 RID: 23828
		private bool ᜅ;
	}
}
