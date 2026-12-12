using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.Annotations;

namespace Spire.Pdf
{
	/// <summary>
	/// Represents a page loaded from a document.
	/// </summary>
	// Token: 0x02000DEC RID: 3564
	public class PdfPageWidget : PdfPageBase
	{
		/// <summary>
		/// Gets the size of the page.
		/// </summary>
		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x060069AC RID: 27052 RVA: 0x0055BE80 File Offset: 0x0055AE80
		public override SizeF Size
		{
			get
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
				spr\u2077 spr_u = base.Dictionary.ᜀ(base.CrossTable, PdfNamedAction.b("잉\ue98b\uea8d憐\uf391횓秊\ue097", num), PdfNamedAction.b("\uda89\ued8bﲍ\uf58fﲑ\ue093", num)) as spr\u2077;
				float num2 = (spr_u.ᜂ(2) as spr\u22BC).ᜂ();
				float num3 = (spr_u.ᜂ(3) as spr\u22BC).ᜂ();
				SizeF sizeF = new SizeF(num2, num3);
				return sizeF;
			}
		}

		/// <summary>
		/// Gets the document.
		/// </summary>
		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x060069AD RID: 27053 RVA: 0x0055BF28 File Offset: 0x0055AF28
		public override PdfDocumentBase Document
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

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x060069AE RID: 27054 RVA: 0x0055BF6C File Offset: 0x0055AF6C
		internal override PointF Origin
		{
			get
			{
				int num = 8;
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				spr\u2077 spr_u = base.Dictionary.ᜀ(base.CrossTable, PdfNamedAction.b("쮅\ued87\uee89\ue58b\uef8d튏\ufd91\uec93", num), PdfNamedAction.b("횅\ue987\uf889\ue98b\ue08d\ue48f", num)) as spr\u2077;
				float num2 = (spr_u.ᜂ(0) as spr\u22BC).ᜂ();
				float num3 = (spr_u.ᜂ(1) as spr\u22BC).ᜂ();
				PointF pointF = new PointF(num2, num3);
				return pointF;
			}
		}

		// Token: 0x060069AF RID: 27055 RVA: 0x0055C014 File Offset: 0x0055B014
		internal override spr\u25C9 GetResources()
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				spr\u25C9 spr_u25C;
				for (;;)
				{
					spr_u25C = null;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							spr\u23E2 spr_u23E;
							if (spr_u23E is spr\u1736)
							{
								num2 = 13;
								continue;
							}
							spr\u1C3E spr_u1C3E = spr_u23E as spr\u1C3E;
							num2 = 15;
							continue;
						}
						case 1:
							if (spr_u25C.ᜂ().Count != 0)
							{
								num2 = 12;
								continue;
							}
							goto IL_0129;
						case 2:
							num2 = 8;
							continue;
						case 3:
							if (base.Dictionary.ᜆ(PdfNamedAction.b("ⱽ\ue57f\uf181\ueb83\uf385慎\ue989\ue98bﶍ", num)))
							{
								num2 = 22;
								continue;
							}
							goto IL_018D;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_030F;
							default:
							{
								if (false)
								{
								}
								if (this.ᜀ)
								{
									num2 = 10;
									continue;
								}
								spr\u23E2 spr_u23E2 = base.Dictionary.ᜈ(PdfNamedAction.b("ⱽ\ue57f\uf181\ueb83\uf385慎\ue989\ue98bﶍ", num));
								spr\u1C3E spr_u1C3E2 = this.ᜄ.ᜄ(spr_u23E2) as spr\u1C3E;
								spr_u25C = new spr\u25C9(spr_u1C3E2);
								num2 = 28;
								continue;
							}
							}
							break;
						case 5:
							goto IL_0308;
						case 6:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("ⱽ\ue57f\uf181\ueb83\uf385慎\ue989\ue98bﶍ", num)))
							{
								num2 = 27;
								continue;
							}
							goto IL_0447;
						}
						case 7:
							if (base.Dictionary.ᜆ(PdfNamedAction.b("\u2e7d\ue17f\uf081\ue183\ue885ﲇ", num)))
							{
								num2 = 20;
								continue;
							}
							goto IL_0447;
						case 8:
						{
							spr\u23E2 spr_u23E;
							if ((spr_u23E as spr\u1C3E).\u1714().Count > 0)
							{
								num2 = 21;
								continue;
							}
							goto IL_00D1;
						}
						case 9:
						{
							spr\u23E2 spr_u23E;
							if (spr_u23E is spr\u1736)
							{
								num2 = 16;
								continue;
							}
							goto IL_0447;
						}
						case 10:
							goto IL_018D;
						case 11:
							goto IL_0308;
						case 12:
							num2 = 25;
							continue;
						case 13:
						{
							spr\u23E2 spr_u23E;
							spr\u1C3E spr_u1C3E = (spr_u23E as spr\u1736).ᜅ() as spr\u1C3E;
							num2 = 18;
							continue;
						}
						case 14:
						{
							spr\u1C3E spr_u1C3E2;
							this.ᜄ.ᜍ().PdfObjects.ᜀ(spr_u1C3E2, spr_u25C);
							num2 = 11;
							continue;
						}
						case 15:
							goto IL_0237;
						case 16:
						{
							spr\u23E2 spr_u23E;
							base.Dictionary.ᜀ(PdfNamedAction.b("ⱽ\ue57f\uf181\ueb83\uf385慎\ue989\ue98bﶍ", num), spr_u23E);
							spr_u25C = new spr\u25C9((spr\u1C3E)(spr_u23E as spr\u1736).ᜅ());
							num2 = 17;
							continue;
						}
						case 17:
							goto IL_01FD;
						case 18:
							goto IL_0237;
						case 19:
							goto IL_031B;
						case 20:
						{
							spr\u23E2 spr_u23E = base.Dictionary.ᜈ(PdfNamedAction.b("\u2e7d\ue17f\uf081\ue183\ue885ﲇ", num));
							spr\u1C3E spr_u1C3E = null;
							num2 = 0;
							continue;
						}
						case 21:
						{
							spr\u23E2 spr_u23E;
							base.Dictionary.ᜀ(PdfNamedAction.b("ⱽ\ue57f\uf181\ueb83\uf385慎\ue989\ue98bﶍ", num), spr_u23E);
							spr_u25C = new spr\u25C9((spr\u1C3E)spr_u23E);
							num2 = 26;
							continue;
						}
						case 22:
							num2 = 4;
							continue;
						case 23:
							if (true)
							{
							}
							goto IL_0129;
						case 24:
						{
							spr\u23E2 spr_u23E;
							if (spr_u23E is spr\u1C3E)
							{
								num2 = 2;
								continue;
							}
							goto IL_00D1;
						}
						case 25:
							if (spr_u25C.\u1714().Count == 0)
							{
								num2 = 23;
								continue;
							}
							goto IL_0447;
						case 26:
							goto IL_0442;
						case 27:
						{
							spr\u1C3E spr_u1C3E;
							spr\u23E2 spr_u23E = spr_u1C3E.ᜈ(PdfNamedAction.b("ⱽ\ue57f\uf181\ueb83\uf385慎\ue989\ue98bﶍ", num));
							num2 = 24;
							continue;
						}
						case 28:
						{
							spr\u23E2 spr_u23E2;
							spr\u1C3E spr_u1C3E2;
							if (spr_u1C3E2 != spr_u23E2)
							{
								num2 = 14;
								continue;
							}
							base.Dictionary.ᜀ(PdfNamedAction.b("ⱽ\ue57f\uf181\ueb83\uf385慎\ue989\ue98bﶍ", num), spr_u25C);
							num2 = 5;
							continue;
						}
						}
						break;
						IL_00D1:
						num2 = 9;
						continue;
						IL_0129:
						num2 = 7;
						continue;
						IL_018D:
						spr_u25C = base.GetResources();
						num2 = 1;
						continue;
						IL_0237:
						num2 = 6;
						continue;
						IL_030F:
						num2 = 19;
						continue;
						IL_0308:
						base.ᜁ(spr_u25C);
						goto IL_030F;
					}
				}
				IL_01FD:
				IL_031B:
				IL_0442:
				IL_0447:
				this.ᜀ = true;
				return spr_u25C;
			}
			}
		}

		// Token: 0x060069B0 RID: 27056 RVA: 0x0055C470 File Offset: 0x0055B470
		internal PdfPageWidget(PdfDocumentBase A_0, spr\u202B A_1, spr\u1C3E A_2)
		{
			int num = 0;
			base..ctor(A_2, A_1);
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\u1a7d\uef7f\ue181\uf183\ueb85\ued87\ue489\uf88b", num));
			}
			if (A_1 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("ᵽ푿\ue381\ue683\uea85\ued87", num));
			}
			this.ᜁ = A_0;
			this.ᜄ = A_1;
			base.\u1713();
			base.Dictionary.ᜁ(new sprỨ(this.ᜁ));
			base.Dictionary.ᜃ(new sprỨ(this.ᜀ));
		}

		// Token: 0x060069B1 RID: 27057 RVA: 0x0055C504 File Offset: 0x0055B504
		internal new void ᜀ(PdfAnnotation A_0)
		{
			int num = 4;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					if (true)
					{
					}
					goto IL_00C9;
				case 2:
				{
					spr\u2077 spr_u = this.ᜄ.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("쎁\uea83\ue885\ue787ﺉﾋ", num))) as spr\u2077;
					spr\u1736 spr_u2 = new spr\u1736(A_0.Dictionary);
					spr_u.ᜂ(spr_u2);
					spr_u.ᜇ();
					base.Dictionary.ᜁ(PdfNamedAction.b("쎁\uea83\ue885\ue787ﺉﾋ", num), spr_u);
					num2 = 1;
					continue;
				}
				}
				goto IL_0025;
				IL_0043:
				num2 = 2;
				continue;
				IL_0025:
				if (base.Dictionary.ᜆ(PdfNamedAction.b("쎁\uea83\ue885\ue787ﺉﾋ", num)))
				{
					goto IL_0043;
				}
				IL_00C9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0043;
				default:
					goto IL_00DF;
				}
			}
			IL_00DF:
			if (false)
			{
			}
			PdfAnnotationWidget pdfAnnotationWidget = A_0 as PdfAnnotationWidget;
		}

		// Token: 0x060069B2 RID: 27058 RVA: 0x0055C600 File Offset: 0x0055B600
		private void ᜁ(object A_0, spr\u2353 A_1)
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
			this.OnBeginSave(new EventArgs());
		}

		// Token: 0x060069B3 RID: 27059 RVA: 0x0055C648 File Offset: 0x0055B648
		private void ᜀ(object A_0, spr\u2353 A_1)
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

		// Token: 0x060069B4 RID: 27060 RVA: 0x0055C684 File Offset: 0x0055B684
		internal string ᜀ(string A_0, out float A_1)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				string text3;
				for (;;)
				{
					byte[] bytes = Encoding.ASCII.GetBytes(A_0);
					MemoryStream memoryStream = new MemoryStream(bytes);
					spr\u239C spr_u239C = new spr\u239C(memoryStream);
					spr_u239C.ᜀ(0L);
					string text = spr_u239C.ᜂ();
					string text2 = spr_u239C.ᜂ();
					text3 = null;
					A_1 = 0f;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00E2;
						case 1:
							if (text2 != null)
							{
								num2 = 7;
								continue;
							}
							return text3;
						case 2:
							goto IL_0086;
						case 3:
							if (text2 == PdfNamedAction.b("\udd88\ued8a", num))
							{
								num2 = 6;
								continue;
							}
							goto IL_0086;
						case 4:
							if (!(text2 != string.Empty))
							{
								num2 = 5;
								continue;
							}
							text3 = text;
							text = text2;
							text2 = spr_u239C.ᜂ();
							num2 = 3;
							continue;
						case 5:
							return text3;
						case 6:
							A_1 = (float)double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
							num2 = 0;
							continue;
						case 7:
							num2 = 4;
							continue;
						}
						break;
						IL_0086:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return text3;
						default:
							if (false)
							{
							}
							num2 = 1;
							break;
						}
					}
				}
				IL_00E2:
				if (true)
				{
				}
				return text3;
			}
			}
		}

		// Token: 0x0400540D RID: 21517
		private string \u2609\u00A7\u00AC\u00A2;

		// Token: 0x0400540E RID: 21518
		private bool \u25D8\u008F\u00A2\u00A3;

		// Token: 0x0400540F RID: 21519
		private float[] \u2609\u0087\u0099\u0080;

		// Token: 0x04005410 RID: 21520
		private new bool ᜀ;

		// Token: 0x04005411 RID: 21521
		private bool[] \u25D8\u0094\u008A\u009A;

		// Token: 0x04005412 RID: 21522
		private int[] \u2593\u0090\u009B\u00AB;

		// Token: 0x04005413 RID: 21523
		private new PdfDocumentBase ᜁ;
	}
}
