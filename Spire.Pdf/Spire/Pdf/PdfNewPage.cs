using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Annotations;
using Spire.Pdf.Exceptions;

namespace Spire.Pdf
{
	/// <summary>
	/// Represents a single PDF page.
	/// </summary>
	// Token: 0x02000E0D RID: 3597
	public class PdfNewPage : PdfPageBase
	{
		/// <summary>
		/// Gets the size of the page.
		/// </summary>
		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x06006AF5 RID: 27381 RVA: 0x0056AF28 File Offset: 0x00569F28
		public override SizeF Size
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
				return base.Section.PageSettings.Size;
			}
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x06006AF6 RID: 27382 RVA: 0x0056AF74 File Offset: 0x00569F74
		internal override PointF Origin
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
				return base.Section.PageSettings.Origin;
			}
		}

		/// <summary>
		/// Gets a collection of the annotations of the page.
		/// </summary>
		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x06006AF7 RID: 27383 RVA: 0x0056AFC0 File Offset: 0x00569FC0
		public PdfAnnotationCollection Annotations
		{
			get
			{
				int num = 14;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_009D;
					case 1:
						this.ᜀ = new PdfAnnotationCollection(this);
						base.Dictionary.ᜀ(PdfNamedAction.b("춋\ue08dﺏ\ufd91\ue093\ue595", num), ((sprℓ)this.ᜀ).ᜀ());
						goto IL_008D;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008D;
						}
						if (false)
						{
						}
						break;
					}
					if (this.ᜀ == null)
					{
						num2 = 1;
						continue;
					}
					break;
					IL_008D:
					if (true)
					{
					}
					num2 = 0;
				}
				IL_009D:
				return this.ᜀ;
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006AF8 RID: 27384 RVA: 0x0056B074 File Offset: 0x0056A074
		public PdfNewPage()
			: base(new spr\u1C3E())
		{
			this.ᜀ();
		}

		// Token: 0x06006AF9 RID: 27385 RVA: 0x0056B094 File Offset: 0x0056A094
		internal PdfNewPage(spr\u202B A_0)
			: base(new spr\u1C3E(), A_0)
		{
			this.ᜀ();
		}

		// Token: 0x06006AFA RID: 27386 RVA: 0x0056B0B4 File Offset: 0x0056A0B4
		internal void ᜀ(PdfSection A_0)
		{
			int num = 5;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (this.ᜃ == null)
				{
					this.ᜃ = A_0;
					base.Dictionary.ᜀ(PdfNamedAction.b("펂\ue484\uf586\uec88\ue58a歷", num), new spr\u1736(A_0));
					return;
				}
				break;
			}
			if (true)
			{
			}
			throw new PdfException(PdfNamedAction.b("힂\ued84\ue286ꦈﮊ\uec8c\ue88e\uf490뎒\uf494ﮖ\ueb98ﺚﲜﮞ\ud8a0莢삤\udfa6삨\ud8aa\ud9ac\udcae醰\udab2\udbb4鞶쪸풺킼\udabe\ue1c0냂ꃄ꓆뷈ꋊꋌꇎ\ufdd0\uf3d2볔ꏖ律룚볜뇞쇠跢諤鏦짨觪裬쿮鋰鳲鯴菶飸鋺鏼髾攀⌂朄縆⤈砊栌礎琐愒琔笖㤘栚砜簞唠䨢䨤䤦娨", num));
		}

		// Token: 0x06006AFB RID: 27387 RVA: 0x0056B13C File Offset: 0x0056A13C
		internal void ᜂ()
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
			this.ᜁ = true;
		}

		// Token: 0x06006AFC RID: 27388 RVA: 0x0056B180 File Offset: 0x0056A180
		internal void ᜁ()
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
			this.ᜁ = false;
		}

		// Token: 0x06006AFD RID: 27389 RVA: 0x0056B1C4 File Offset: 0x0056A1C4
		private void ᜀ()
		{
			int num = 12;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.Dictionary.ᜀ(PdfNamedAction.b("\ude89\uf58bﺍ\uf58f", num), new spr\u2017(PdfNamedAction.b("\uda89\ued8b\ue98d\uf58f", num)));
			base.Dictionary.ᜁ(new sprỨ(this.ᜁ));
			base.Dictionary.ᜃ(new sprỨ(this.ᜀ));
		}

		// Token: 0x06006AFE RID: 27390 RVA: 0x0056B264 File Offset: 0x0056A264
		private void ᜁ(PdfNewDocument A_0)
		{
			switch (0)
			{
			default:
			{
				int num = 5;
				for (;;)
				{
					bool flag;
					bool flag2;
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (flag)
						{
							num = 6;
							continue;
						}
						goto IL_005E;
					case 2:
						if (!flag2)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0125;
						default:
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					case 3:
						return;
					case 4:
					{
						PdfPageLayer pdfPageLayer = new PdfPageLayer(this, false);
						base.PageLayers.Add(pdfPageLayer);
						base.Section.ᜀ(this, pdfPageLayer, A_0, true);
						num = 3;
						continue;
					}
					case 6:
					{
						PdfPageLayer pdfPageLayer2 = new PdfPageLayer(this, false);
						base.PageLayers.Insert(0, pdfPageLayer2);
						base.Section.ᜀ(this, pdfPageLayer2, A_0, false);
						if (true)
						{
						}
						num = 7;
						continue;
					}
					case 7:
						goto IL_005E;
					}
					if (A_0 == null)
					{
						num = 0;
						continue;
					}
					flag = base.Section.ᜀ(A_0, this, false);
					goto IL_0125;
					IL_005E:
					flag2 = base.Section.ᜀ(A_0, this, true);
					num = 2;
					continue;
					IL_0125:
					num = 1;
				}
				return;
			}
			}
		}

		// Token: 0x06006AFF RID: 27391 RVA: 0x0056B3BC File Offset: 0x0056A3BC
		private void ᜀ(PdfNewDocument A_0)
		{
			int num = 5;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_006D;
				case 1:
				{
					bool flag;
					if (flag)
					{
						num2 = 6;
						continue;
					}
					return;
				}
				case 2:
					return;
				case 3:
					goto IL_006B;
				case 5:
					goto IL_011B;
				case 6:
					base.PageLayers.RemoveAt(base.PageLayers.Count - 1);
					num2 = 2;
					continue;
				case 7:
				{
					bool flag2;
					if (flag2)
					{
						num2 = 5;
						continue;
					}
					goto IL_006D;
				}
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_011B:
					base.PageLayers.RemoveAt(0);
					num2 = 0;
					continue;
				default:
				{
					if (false)
					{
					}
					if (true)
					{
					}
					if (A_0 == null)
					{
						num2 = 3;
						continue;
					}
					bool flag2 = base.Section.ᜀ(A_0, this, false);
					bool flag = base.Section.ᜀ(A_0, this, true);
					num2 = 7;
					continue;
				}
				}
				IL_006D:
				num2 = 1;
			}
			IL_006B:
			throw new ArgumentNullException(PdfNamedAction.b("\ue782\uea84\ue486ﲈ\ue68a\ue88c\ue18e\ue590", num));
		}

		// Token: 0x06006B00 RID: 27392 RVA: 0x0056B4EC File Offset: 0x0056A4EC
		private void ᜁ(object A_0, spr\u2353 A_1)
		{
			int num = 2;
			for (;;)
			{
				PdfNewDocument pdfNewDocument = A_1.ᜀ().ᜂ() as PdfNewDocument;
				int num2 = 2;
				for (;;)
				{
					PdfPageTransition pdfPageTransition;
					switch (num2)
					{
					case 0:
						if (PdfNewDocument.ᜉ == PdfConformanceLevel.Pdf_X1A2001)
						{
							num2 = 9;
							continue;
						}
						goto IL_0070;
					case 1:
						this.ᜁ(pdfNewDocument);
						num2 = 8;
						continue;
					case 2:
						if (pdfNewDocument != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_01E0;
					case 3:
						base.Dictionary.ᜁ(PdfNamedAction.b("쑿\uf781\uf683", num), new spr\u22BC(pdfPageTransition.PageDuration));
						base.Dictionary.ᜁ(PdfNamedAction.b("푿\uf081\ue583\ue885ﮇ", num), ((sprℓ)pdfPageTransition).ᜀ());
						num2 = 6;
						continue;
					case 4:
						if (pdfPageTransition != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_01E0;
					case 5:
						goto IL_0097;
					case 6:
						goto IL_014B;
					case 7:
						goto IL_0070;
					case 8:
						if (this.ᜁ)
						{
							num2 = 10;
							continue;
						}
						goto IL_0097;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							base.Dictionary.ᜀ(PdfNamedAction.b("쵿\ue781\ue083\uef85\ue987좉\ue38b\uf68d", num), spr\u2077.ᜀ(new RectangleF(PointF.Empty, this.Size)));
							base.Dictionary.ᜀ(PdfNamedAction.b("푿\uf081\ued83\ueb85쪇\ue589\uf48b", num), spr\u2077.ᜀ(new RectangleF(PointF.Empty, this.Size)));
							num2 = 7;
							continue;
						}
						break;
					case 10:
						if (true)
						{
						}
						base.Section.ᜅ(this);
						num2 = 5;
						continue;
					}
					break;
					IL_0070:
					pdfPageTransition = base.Section.ᜅ();
					num2 = 4;
					continue;
					IL_0097:
					num2 = 0;
				}
			}
			IL_014B:
			IL_01E0:
			this.OnBeginSave(new EventArgs());
		}

		// Token: 0x06006B01 RID: 27393 RVA: 0x0056B6E4 File Offset: 0x0056A6E4
		private void ᜀ(object A_0, spr\u2353 A_1)
		{
			for (;;)
			{
				IL_0038:
				PdfNewDocument pdfNewDocument = A_1.ᜀ().ᜂ() as PdfNewDocument;
				int num = 0;
				for (;;)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0038;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							if (pdfNewDocument != null)
							{
								num = 2;
								continue;
							}
							return;
						case 1:
							return;
						case 2:
							this.ᜀ(pdfNewDocument);
							num = 1;
							continue;
						}
						goto IL_0038;
					}
				}
			}
		}

		// Token: 0x040054F6 RID: 21750
		private int \u2460\u00A1\u00A6\u00B0;

		// Token: 0x040054F7 RID: 21751
		private int[] \u25D8\u008A\u0089\u00A2;

		// Token: 0x040054F8 RID: 21752
		private new PdfAnnotationCollection ᜀ;

		// Token: 0x040054F9 RID: 21753
		private string \u25D8\u0089\u0098\u0086;

		// Token: 0x040054FA RID: 21754
		private byte \u2609\u00A9\u0095\u0088;

		// Token: 0x040054FB RID: 21755
		private int \u2609\u0087\u009E\u00AE;

		// Token: 0x040054FC RID: 21756
		private new bool ᜁ;
	}
}
