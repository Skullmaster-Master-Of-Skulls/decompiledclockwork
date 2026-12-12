using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the attachment annotation from the loaded document.
	/// </summary>
	// Token: 0x020000EC RID: 236
	public class PdfAttachmentAnnotationWidget : PdfStyledAnnotationWidget
	{
		/// <summary>
		/// Gets or sets the icon of the annotation.
		/// </summary>
		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x000A7208 File Offset: 0x000A6208
		// (set) Token: 0x060007E2 RID: 2018 RVA: 0x000A724C File Offset: 0x000A624C
		public PdfAttachmentIcon Icon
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
				this.ᜁ = value;
				base.Dictionary.ᜀ(PdfNamedAction.b("종\ue987\ue789\ue98b", num), this.ᜁ.ToString());
			}
		}

		/// <summary>
		///  Gets the attachment file name of the annotation.
		/// </summary>
		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060007E3 RID: 2019 RVA: 0x000A72C0 File Offset: 0x000A62C0
		public string FileName
		{
			get
			{
				int num = 12;
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				spr\u1C3E spr_u1C3E = this.ᜀ.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("첉\udf8b", num))) as spr\u1C3E;
				sprᡧ sprᡧ = spr_u1C3E.ᜈ(PdfNamedAction.b("캉\ue98bﶍ\uf38f", num)) as sprᡧ;
				return sprᡧ.ᜋ().ToString();
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x000A7354 File Offset: 0x000A6354
		public byte[] Data
		{
			get
			{
				int num = 0;
				spr\u1736 spr_u;
				for (;;)
				{
					spr\u1C3E spr_u1C3E = this.ᜀ.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("㡽퍿", num))) as spr\u1C3E;
					spr\u1C3E spr_u1C3E2 = spr_u1C3E.ᜈ(PdfNamedAction.b("㭽왿", num)) as spr\u1C3E;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0105;
							default:
								if (false)
								{
								}
								spr_u = spr_u1C3E2.ᜈ(PdfNamedAction.b("㡽", num)) as spr\u1736;
								num2 = 1;
								continue;
							}
							break;
						case 1:
							if (spr\u1736.ᜀ(spr_u, null))
							{
								if (true)
								{
								}
								num2 = 2;
								continue;
							}
							goto IL_010A;
						case 2:
							goto IL_0105;
						case 3:
							if (spr_u1C3E2 != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_010A;
						}
						break;
					}
				}
				IL_0105:
				(spr_u.ᜅ() as sprᩏ).ᜅ();
				return (spr_u.ᜅ() as sprᩏ).ᜃ();
				IL_010A:
				return null;
			}
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x000A746C File Offset: 0x000A646C
		internal PdfAttachmentAnnotationWidget(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2, string A_3)
		{
			int num = 16;
			base..ctor(A_0, A_1);
			if (A_3 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("揄\uf58f\uea91\ue093", num));
			}
			base.Dictionary = A_0;
			this.ᜀ = A_1;
			base.Text = A_3;
		}

		// Token: 0x040007A6 RID: 1958
		private bool \u2593\u0083\u007F\u0096;

		// Token: 0x040007A7 RID: 1959
		private byte[] \u25D9\u008B\u008D\u0087;

		// Token: 0x040007A8 RID: 1960
		private int[] \u2460\u0089\u00AC\u00AF;

		// Token: 0x040007A9 RID: 1961
		private float \u25D8\u0093\u0090\u0096;

		// Token: 0x040007AA RID: 1962
		private new spr\u202B ᜀ;

		// Token: 0x040007AB RID: 1963
		private bool \u2460\u0080\u0098\u00A0;

		// Token: 0x040007AC RID: 1964
		private byte \u2609\u0096\u00AC\u009B;

		// Token: 0x040007AD RID: 1965
		private new PdfAttachmentIcon ᜁ;
	}
}
