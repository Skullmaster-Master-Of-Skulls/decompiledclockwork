using System;
using Spire.Pdf.Annotations.Appearance;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents form field with appearance custom support.
	/// </summary>   
	// Token: 0x0200009A RID: 154
	public abstract class PdfSignatureAppearanceField : PdfSignatureStyledField
	{
		// Token: 0x06000577 RID: 1399 RVA: 0x00094A90 File Offset: 0x00093A90
		protected PdfSignatureAppearanceField()
		{
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00094AA4 File Offset: 0x00093AA4
		protected PdfSignatureAppearanceField(PdfPageBase page, string name)
			: base(page, name)
		{
		}

		/// <summary>
		/// Gets the appearance.
		/// </summary>
		/// <value>The appearance.</value>
		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x00094ABC File Offset: 0x00093ABC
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

		// Token: 0x0600057A RID: 1402 RVA: 0x00094B04 File Offset: 0x00093B04
		internal override void Save()
		{
			for (;;)
			{
				for (;;)
				{
					base.Save();
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							this.DrawAppearance(base.Widget.ᜀ().Normal);
							num = 6;
							continue;
						case 1:
							if (true)
							{
							}
							num = 2;
							continue;
						case 2:
							if (!this.Form.NeedAppearances)
							{
								num = 5;
								continue;
							}
							return;
						case 3:
							if (this.Form != null)
							{
								num = 1;
								continue;
							}
							return;
						case 4:
							if (base.Widget.ᜈ() != null)
							{
								return;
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
								num = 0;
								continue;
							}
							break;
						case 5:
							num = 4;
							continue;
						case 6:
							return;
						}
						break;
					}
				}
			}
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00094BF0 File Offset: 0x00093BF0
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

		// Token: 0x0600057C RID: 1404 RVA: 0x00094C34 File Offset: 0x00093C34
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
