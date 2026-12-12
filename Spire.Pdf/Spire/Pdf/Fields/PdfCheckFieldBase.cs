using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents base class for field which can be in checked and unchecked states.
	/// </summary>
	// Token: 0x02000092 RID: 146
	public class PdfCheckFieldBase : PdfStyledField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="page">The page where the fields should be placed.</param>
		/// <param name="name">The name of the check box field.</param>
		// Token: 0x060004FD RID: 1277 RVA: 0x00091258 File Offset: 0x00090258
		public PdfCheckFieldBase(PdfPageBase page, string name)
			: base(page, name)
		{
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00091270 File Offset: 0x00090270
		internal PdfCheckFieldBase()
		{
		}

		/// <summary>
		/// Gets or sets the style.
		/// </summary>
		/// <value>The  object specifies the style of the check box field.</value>
		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x00091284 File Offset: 0x00090284
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x000912C8 File Offset: 0x000902C8
		public PdfCheckBoxStyle Style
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
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_005D:
					this.ᜀ = value;
					base.Widget.ᜂ().ᜀ(this.StyleToString(this.ᜀ));
					num = 0;
					break;
				default:
					if (false)
					{
					}
					num = 1;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (true)
						{
						}
						break;
					case 2:
						goto IL_005B;
					}
					if (this.ᜀ == value)
					{
						return;
					}
					num = 2;
				}
				IL_005B:
				goto IL_005D;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x00091360 File Offset: 0x00090360
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x000913A4 File Offset: 0x000903A4
		internal PdfTemplate CheckedTemplate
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

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x000913E8 File Offset: 0x000903E8
		// (set) Token: 0x06000504 RID: 1284 RVA: 0x0009142C File Offset: 0x0009042C
		internal PdfTemplate UncheckedTemplate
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

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x00091470 File Offset: 0x00090470
		// (set) Token: 0x06000506 RID: 1286 RVA: 0x000914B4 File Offset: 0x000904B4
		internal PdfTemplate PressedCheckedTemplate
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

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x000914F8 File Offset: 0x000904F8
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x0009153C File Offset: 0x0009053C
		internal PdfTemplate PressedUncheckedTemplate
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

		// Token: 0x06000509 RID: 1289 RVA: 0x00091580 File Offset: 0x00090580
		protected string StyleToString(PdfCheckBoxStyle style)
		{
			int num = 15;
			if (true)
			{
			}
			switch (style)
			{
			case PdfCheckBoxStyle.Check:
				goto IL_006D;
			case PdfCheckBoxStyle.Circle:
				return PdfNamedAction.b("\ue18c", num);
			case PdfCheckBoxStyle.Cross:
				return PdfNamedAction.b("떌", num);
			case PdfCheckBoxStyle.Diamond:
				break;
			case PdfCheckBoxStyle.Square:
				return PdfNamedAction.b("\ue38c", num);
			case PdfCheckBoxStyle.Star:
				return PdfNamedAction.b("얌", num);
			default:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					goto IL_006D;
				}
				break;
			}
			return PdfNamedAction.b("\uf88c", num);
			IL_006D:
			return PdfNamedAction.b("릌", num);
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00091640 File Offset: 0x00090640
		protected override void Initialize()
		{
			int num = 10;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.Initialize();
			base.Dictionary.ᜁ(PdfNamedAction.b("캇\ude89", num), new spr\u2017(PdfNamedAction.b("쪇ﺉ\ue28b", num)));
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x000916B8 File Offset: 0x000906B8
		internal override void Save()
		{
			for (;;)
			{
				base.Save();
				if (true)
				{
				}
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.Form.NeedAppearances)
						{
							goto IL_013A;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00F3;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 1:
						goto IL_00F3;
					case 2:
						goto IL_0135;
					case 3:
						if (this.Form != null)
						{
							num = 1;
							continue;
						}
						goto IL_013A;
					}
					break;
					IL_00F3:
					num = 0;
				}
			}
			IL_0135:
			this.ᜀ(ref this.ᜁ);
			this.ᜀ(ref this.ᜂ);
			this.ᜀ(ref this.ᜃ);
			this.ᜀ(ref this.ᜄ);
			base.Widget.ᜇ().Normal.On = this.ᜁ;
			base.Widget.ᜇ().Normal.Off = this.ᜂ;
			base.Widget.ᜇ().Pressed.On = this.ᜃ;
			base.Widget.ᜇ().Pressed.Off = this.ᜄ;
			this.DrawAppearance();
			return;
			IL_013A:
			this.ᜀ(this.ᜁ);
			this.ᜀ(this.ᜂ);
			this.ᜀ(this.ᜃ);
			this.ᜀ(this.ᜄ);
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00091830 File Offset: 0x00090830
		protected virtual void DrawAppearance()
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
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0009186C File Offset: 0x0009086C
		private void ᜀ(ref PdfTemplate A_0)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0034;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			if (A_0 != null)
			{
				A_0.Reset(base.Size);
				return;
			}
			IL_0034:
			A_0 = new PdfTemplate(base.Size);
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x000918C8 File Offset: 0x000908C8
		private void ᜀ(PdfTemplate A_0)
		{
			if (true)
			{
			}
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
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
					break;
				case 1:
					return;
				case 2:
					A_0.Reset();
					base.Widget.ᜀ(null);
					num = 1;
					continue;
				}
				if (A_0 == null)
				{
					break;
				}
				num = 2;
			}
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00091948 File Offset: 0x00090948
		internal override void Draw()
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
			base.Draw();
		}

		// Token: 0x04000555 RID: 1365
		private new PdfCheckBoxStyle ᜀ;

		// Token: 0x04000556 RID: 1366
		private new PdfTemplate ᜁ;

		// Token: 0x04000557 RID: 1367
		private int \u25D9\u009C\u0084\u0088;

		// Token: 0x04000558 RID: 1368
		private float \u25D9\u00A4\u00A2\u009D;

		// Token: 0x04000559 RID: 1369
		private PdfTemplate ᜂ;

		// Token: 0x0400055A RID: 1370
		private PdfTemplate ᜃ;

		// Token: 0x0400055B RID: 1371
		private PdfTemplate ᜄ;
	}
}
