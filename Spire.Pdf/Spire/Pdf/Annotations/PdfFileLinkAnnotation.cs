using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the annotation link to external file.
	/// </summary>
	// Token: 0x020000BB RID: 187
	public class PdfFileLinkAnnotation : PdfActionLinkAnnotation
	{
		/// <value>A string value specifying the full path to the file to be embedded.</value>
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x0009DBF8 File Offset: 0x0009CBF8
		// (set) Token: 0x060006B0 RID: 1712 RVA: 0x0009DC40 File Offset: 0x0009CC40
		public string FileName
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
				return this.ᜀ.FileName;
			}
			set
			{
				int num = 5;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0043;
					case 1:
						if (this.ᜀ.FileName != value)
						{
							num2 = 2;
							continue;
						}
						return;
					case 2:
						for (;;)
						{
							this.ᜀ.FileName = value;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_00C9;
							}
						}
						IL_00C9:
						if (false)
						{
						}
						num2 = 3;
						continue;
					case 3:
						goto IL_00DA;
					case 4:
						goto IL_00FD;
					case 6:
						if (value.Length == 0)
						{
							num2 = 4;
							continue;
						}
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					if (value == null)
					{
						num2 = 0;
					}
					else
					{
						num2 = 6;
					}
				}
				IL_0043:
				throw new ArgumentNullException(PdfNamedAction.b("얂\uec84\ueb86\uec88얊\uec8c\ue28e\uf490", num));
				IL_00DA:
				return;
				IL_00FD:
				throw new ArgumentException(PdfNamedAction.b("얂\uec84\ueb86\uec88얊\uec8c\ue28e\uf490뎒뢔랖\uea98\uef9a\uef9c\uf69e쾠쒢薤쒦좨얪趬솮\udeb0잲閴햶\udcb8鮺\ud8bc튾뇀럂별", num));
			}
		}

		/// <summary>
		/// Gets or sets the action.
		/// </summary>
		/// <value>The action to be executed when the annotation is activated.</value>
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x0009DD4C File Offset: 0x0009CD4C
		// (set) Token: 0x060006B2 RID: 1714 RVA: 0x0009DD90 File Offset: 0x0009CD90
		public override PdfAction Action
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
				return base.Action;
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
				base.Action = value;
				this.ᜀ.NextAction = value;
			}
		}

		/// <param name="rectangle">Bounds of the annotation.</param>
		/// <param name="fileName">A string value specifying the full path to the file to be embedded.</param>
		// Token: 0x060006B3 RID: 1715 RVA: 0x0009DDE0 File Offset: 0x0009CDE0
		public PdfFileLinkAnnotation(RectangleF rectangle, string fileName)
		{
			int num = 18;
			base..ctor(rectangle);
			if (fileName == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf68fﮑ\uf893\uf395횗ﮙ\uf19bﮝ", num));
			}
			if (fileName.Length == 0)
			{
				throw new ArgumentException(PdfNamedAction.b("\uf68fﮑ\uf893\uf395횗ﮙ\uf19bﮝ肟辡蒣향\udca7\ud8a9얫삭\ud7af銱ힳힵ횷骹튻톽뒿\ue2c1ꛃꏅ\ue8c7꿉ꇋ뻍\ua4cfꯑ", num));
			}
			this.ᜀ = new PdfLaunchAction(fileName);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0009DE40 File Offset: 0x0009CE40
		protected override void Save()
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
			base.Save();
			base.Dictionary.ᜀ(PdfNamedAction.b("쒄", num), this.ᜀ);
		}

		// Token: 0x04000641 RID: 1601
		private bool \u25D9\u00A8\u0086\u00A3;

		// Token: 0x04000642 RID: 1602
		private int \u2460\u0083\u00B0\u008C;

		// Token: 0x04000643 RID: 1603
		private bool \u2609\u00A6\u008Aª;

		// Token: 0x04000644 RID: 1604
		private int \u2460\u009E\u0096\u00A0;

		// Token: 0x04000645 RID: 1605
		private float \u2609\u0095\u008A\u009E;

		// Token: 0x04000646 RID: 1606
		private new PdfLaunchAction ᜀ;
	}
}
