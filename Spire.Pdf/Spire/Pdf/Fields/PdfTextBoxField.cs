using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;
using Spire.Pdf.Widget;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents text box field in the PDF form.
	/// </summary>
	// Token: 0x02000097 RID: 151
	public class PdfTextBoxField : PdfAppearanceField, IPdfTextBoxField
	{
		/// <summary>
		/// Gets or sets the text.
		/// </summary>
		/// <value>The text of the text box field.</value>
		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x000929FC File Offset: 0x000919FC
		// (set) Token: 0x06000533 RID: 1331 RVA: 0x00092A40 File Offset: 0x00091A40
		public string Text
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
			set
			{
				int num = 13;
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
							if (this.ᜁ != value)
							{
								num2 = 1;
								continue;
							}
							return;
						case 1:
							this.ᜁ = value;
							base.Dictionary.ᜂ(PdfNamedAction.b("\udd8a", num), this.ᜁ);
							goto IL_0084;
						case 3:
							return;
						case 4:
							goto IL_005C;
						}
						if (true)
						{
						}
						if (value == null)
						{
							num2 = 4;
							continue;
						}
						num2 = 0;
						continue;
					}
					IL_0084:
					num2 = 3;
				}
				IL_005C:
				throw new ArgumentNullException(PdfNamedAction.b("\udf8a\ue88c\uf78e\ue590", num));
			}
		}

		/// <summary>
		/// Gets or sets the default value.
		/// </summary>
		/// <value>The default value of the text box field.</value>
		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x00092B20 File Offset: 0x00091B20
		// (set) Token: 0x06000535 RID: 1333 RVA: 0x00092B64 File Offset: 0x00091B64
		public string DefaultValue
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
			set
			{
				int num = 18;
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
							if (this.ᜂ != value)
							{
								num2 = 3;
								continue;
							}
							return;
						case 1:
							return;
						case 3:
							if (true)
							{
							}
							this.ᜂ = value;
							base.Dictionary.ᜂ(PdfNamedAction.b("풏쒑", num), this.ᜂ);
							goto IL_007C;
						case 4:
							goto IL_0054;
						}
						if (value == null)
						{
							num2 = 4;
							continue;
						}
						num2 = 0;
						continue;
					}
					IL_007C:
					num2 = 1;
				}
				IL_0054:
				throw new ArgumentNullException(PdfNamedAction.b("풏\uf791\uf293\uf795\ued97\uf699\ue89b좝솟캡톣쎥", num));
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to check spelling.
		/// </summary>
		/// <value><c>true</c> if check spelling; otherwise, <c>false</c>.</value>
		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x00092C40 File Offset: 0x00091C40
		// (set) Token: 0x06000537 RID: 1335 RVA: 0x00092C84 File Offset: 0x00091C84
		public bool SpellCheck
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
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						this.ᜃ = value;
						num = 2;
						continue;
					case 1:
						goto IL_00B9;
					case 2:
						if (this.ᜃ)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return;
							}
							if (false)
							{
							}
							num = 1;
							continue;
						}
						this.Flags |= FieldFlags.DoNotSpellCheck;
						num = 4;
						continue;
					case 4:
						goto IL_005C;
					}
					if (this.ᜃ == value)
					{
						break;
					}
					num = 0;
				}
				IL_005C:
				return;
				IL_00B9:
				this.Flags &= ~FieldFlags.DoNotSpellCheck;
			}
		}

		/// <summary>
		/// Meaningful only if the MaxLength property is set and the Multiline, Password properties are false.
		/// If set, the field is automatically divided into as many equally spaced positions, or combs, 
		/// as the value of MaxLength, and the text is laid out into those combs.
		/// </summary>
		/// <value><c>true</c> if need to insert spaces; otherwise, <c>false</c>.</value>
		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x00092D4C File Offset: 0x00091D4C
		// (set) Token: 0x06000539 RID: 1337 RVA: 0x00092D90 File Offset: 0x00091D90
		public bool InsertSpaces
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
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0054;
					case 1:
						goto IL_00B9;
					case 2:
						if (this.ᜄ)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return;
							}
							if (false)
							{
							}
							num = 1;
							continue;
						}
						this.Flags &= ~FieldFlags.Comb;
						num = 0;
						continue;
					case 3:
						this.ᜄ = value;
						if (true)
						{
						}
						num = 2;
						continue;
					}
					if (this.ᜄ == value)
					{
						break;
					}
					num = 3;
				}
				IL_0054:
				return;
				IL_00B9:
				this.Flags |= FieldFlags.Comb;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this  is multiline.
		/// </summary>
		/// <value><c>true</c> if multiline; otherwise, <c>false</c>.</value>
		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x00092E58 File Offset: 0x00091E58
		// (set) Token: 0x0600053B RID: 1339 RVA: 0x00092E9C File Offset: 0x00091E9C
		public bool Multiline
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
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0060;
					case 2:
						this.ᜅ = value;
						num = 3;
						continue;
					case 3:
						if (!this.ᜅ)
						{
							this.Flags &= ~FieldFlags.Multiline;
							base.StringFormat.LineAlignment = PdfVerticalAlignment.Middle;
							num = 0;
							continue;
						}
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
							num = 4;
							continue;
						}
						break;
					case 4:
						goto IL_00D4;
					}
					if (this.ᜅ == value)
					{
						break;
					}
					num = 2;
				}
				IL_0060:
				return;
				IL_00D4:
				this.Flags |= FieldFlags.Multiline;
				base.StringFormat.LineAlignment = PdfVerticalAlignment.Top;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this  is password field.
		/// </summary>
		/// <value><c>true</c> if password field; otherwise, <c>false</c>.</value>
		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x00092F80 File Offset: 0x00091F80
		// (set) Token: 0x0600053D RID: 1341 RVA: 0x00092FC4 File Offset: 0x00091FC4
		public bool Password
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
				return this.ᜆ;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜆ)
						{
							num = 1;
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
							this.Flags &= ~FieldFlags.Password;
							num = 4;
							continue;
						}
						break;
					case 1:
						goto IL_00BC;
					case 3:
						if (true)
						{
						}
						this.ᜆ = value;
						num = 0;
						continue;
					case 4:
						goto IL_0082;
					}
					goto IL_002E;
					IL_003A:
					num = 3;
					continue;
					IL_002E:
					if (this.ᜆ != value)
					{
						goto IL_003A;
					}
					break;
				}
				IL_0082:
				return;
				IL_00BC:
				this.Flags |= FieldFlags.Password;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this  is scrollable.
		/// </summary>
		/// <value><c>true</c> if scrollable; otherwise, <c>false</c>.</value>
		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x00093090 File Offset: 0x00092090
		// (set) Token: 0x0600053F RID: 1343 RVA: 0x000930D4 File Offset: 0x000920D4
		public bool Scrollable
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
			set
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜇ)
						{
							num = 3;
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
							this.Flags |= FieldFlags.DoNotScroll;
							num = 1;
							continue;
						}
						break;
					case 1:
						goto IL_0082;
					case 2:
						if (true)
						{
						}
						this.ᜇ = value;
						num = 0;
						continue;
					case 3:
						goto IL_00BC;
					}
					goto IL_002E;
					IL_003A:
					num = 2;
					continue;
					IL_002E:
					if (this.ᜇ != value)
					{
						goto IL_003A;
					}
					break;
				}
				IL_0082:
				return;
				IL_00BC:
				this.Flags &= ~FieldFlags.DoNotScroll;
			}
		}

		/// <summary>
		/// Gets or sets the maximum number of characters that can be entered in the text box.
		/// </summary>
		/// <value>An integer value specifying the maximum number of characters that can be entered in the text box.</value>
		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x000931A0 File Offset: 0x000921A0
		// (set) Token: 0x06000541 RID: 1345 RVA: 0x000931E4 File Offset: 0x000921E4
		public int MaxLength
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
				return this.ᜈ;
			}
			set
			{
				int num = 3;
				if (true)
				{
				}
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						return;
					case 2:
						this.ᜈ = value;
						base.Dictionary.ᜀ(PdfNamedAction.b("첀\ue282ﶄ쮆\uec88\ue58a", num), this.ᜈ);
						num2 = 1;
						continue;
					}
					if (this.ᜈ == value)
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
						num2 = 2;
						break;
					}
				}
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="page">Page which the field to be placed on.</param>
		/// <param name="name">The name of the text box field.</param>
		// Token: 0x06000542 RID: 1346 RVA: 0x00093288 File Offset: 0x00092288
		public PdfTextBoxField(PdfPageBase page, string name)
			: base(page, name)
		{
			base.Font = PdfNewDocument.DefaultFont;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x000932C8 File Offset: 0x000922C8
		internal PdfTextBoxField()
		{
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x000932F8 File Offset: 0x000922F8
		internal override void Draw()
		{
			for (;;)
			{
				base.Draw();
				if (base.Widget.ᜈ() != null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
				}
				goto IL_0065;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.Page.Canvas.DrawTemplate(base.Appearance.Normal, base.Location);
			return;
			IL_0065:
			sprἥ sprἥ = new sprἥ(this.Bounds, base.BackBrush, base.ForeBrush, base.BorderPen, base.BorderStyle, base.BorderWidth, base.ShadowBrush, base.RotationAngle);
			spr\u19CF.ᜀ(this.Page.Canvas, sprἥ, this.Text, base.Font, base.StringFormat, this.Multiline, this.Scrollable);
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x000933D0 File Offset: 0x000923D0
		protected override void Initialize()
		{
			int num = 13;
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
			this.Flags |= FieldFlags.DoNotSpellCheck;
			base.Dictionary.ᜁ(PdfNamedAction.b("춊\ud98c", num), new spr\u2017(PdfNamedAction.b("\udf8a\uf58c", num)));
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00093458 File Offset: 0x00092458
		protected override void DrawAppearance(PdfTemplate template)
		{
			int num = 12;
			sprἥ sprἥ;
			string text;
			for (;;)
			{
				base.DrawAppearance(template);
				sprἥ = new sprἥ(new RectangleF(PointF.Empty, base.Size), base.BackBrush, base.ForeBrush, base.BorderPen, base.BorderStyle, base.BorderWidth, base.ShadowBrush, base.RotationAngle);
				text = this.Text;
				int num2 = 3;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_00E1;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009F;
						default:
							if (false)
							{
							}
							if (num3 >= this.Text.Length)
							{
								num2 = 0;
								continue;
							}
							text += PdfNamedAction.b("ꂉ", num);
							num3++;
							num2 = 2;
							continue;
						}
						break;
					case 2:
						goto IL_00A1;
					case 3:
						if (this.Password)
						{
							num2 = 4;
							continue;
						}
						goto IL_011E;
					case 4:
						goto IL_009F;
					case 5:
						goto IL_00A1;
					}
					break;
					IL_009F:
					text = string.Empty;
					num3 = 0;
					num2 = 5;
					continue;
					IL_00A1:
					num2 = 1;
				}
			}
			IL_00E1:
			IL_011E:
			if (true)
			{
			}
			spr\u19CF.ᜀ(template.Graphics, sprἥ, text, base.GetFont(), base.StringFormat, this.Multiline, this.Scrollable);
		}

		// Token: 0x04000570 RID: 1392
		private new const string ᜀ = "*";

		// Token: 0x04000571 RID: 1393
		private new string ᜁ = string.Empty;

		// Token: 0x04000572 RID: 1394
		private string ᜂ = string.Empty;

		// Token: 0x04000573 RID: 1395
		private long[] \u25D9\u0083\u0091\u00A0;

		// Token: 0x04000574 RID: 1396
		private bool ᜃ;

		// Token: 0x04000575 RID: 1397
		private string[] \u2460\u007F\u00AD\u0096;

		// Token: 0x04000576 RID: 1398
		private bool ᜄ;

		// Token: 0x04000577 RID: 1399
		private bool ᜅ;

		// Token: 0x04000578 RID: 1400
		private bool ᜆ;

		// Token: 0x04000579 RID: 1401
		private string[] \u25D9\u0084\u00A9\u007F;

		// Token: 0x0400057A RID: 1402
		private bool ᜇ = true;

		// Token: 0x0400057B RID: 1403
		private int ᜈ;
	}
}
