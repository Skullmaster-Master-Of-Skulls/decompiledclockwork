using System;
using Spire.Pdf.Annotations.Appearance;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents form field with appearance custom support.
	/// </summary>
	// Token: 0x02000095 RID: 149
	public abstract class PdfAppearanceField : PdfStyledField
	{
		// Token: 0x06000524 RID: 1316 RVA: 0x00092414 File Offset: 0x00091414
		protected PdfAppearanceField()
		{
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00092428 File Offset: 0x00091428
		protected PdfAppearanceField(PdfPageBase page, string name)
			: base(page, name)
		{
		}

		/// <summary>
		/// Gets the appearance.
		/// </summary>
		/// <value>The appearance.</value>
		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x00092440 File Offset: 0x00091440
		public PdfAppearance Appearance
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
				return base.Widget.ᜀ();
			}
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00092488 File Offset: 0x00091488
		internal override void Save()
		{
			for (;;)
			{
				for (;;)
				{
					base.Save();
					int num = 5;
					for (;;)
					{
						switch (num)
						{
						case 0:
							this.DrawAppearance(base.Widget.ᜀ().Normal);
							num = 4;
							continue;
						case 1:
							num = 3;
							continue;
						case 2:
							num = 6;
							continue;
						case 3:
							if (base.Widget.ᜈ() == null)
							{
								num = 0;
								continue;
							}
							return;
						case 4:
							return;
						case 5:
							if (this.Form == null)
							{
								return;
							}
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
								num = 2;
								continue;
							}
							break;
						case 6:
							if (!this.Form.NeedAppearances)
							{
								num = 1;
								continue;
							}
							return;
						}
						break;
					}
				}
			}
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00092578 File Offset: 0x00091578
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

		// Token: 0x06000529 RID: 1321 RVA: 0x000925BC File Offset: 0x000915BC
		protected virtual void DrawAppearance(PdfTemplate template)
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
		}
	}
}
