using System;
using System.Collections.Generic;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the loaded rubber stamp annotation class.
	/// </summary>
	// Token: 0x020000C7 RID: 199
	public class PdfRubberStampAnnotationWidget : PdfStyledAnnotationWidget
	{
		/// <summary>
		/// Gets or sets the icon of the annotation.
		/// </summary>
		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x000A1380 File Offset: 0x000A0380
		// (set) Token: 0x06000728 RID: 1832 RVA: 0x000A13C4 File Offset: 0x000A03C4
		public PdfRubberStampAnnotationIcon Icon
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
				return this.ᜀ();
			}
			set
			{
				int num = 1;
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
				base.Dictionary.ᜀ(PdfNamedAction.b("ㅾ\ue080\uee82\ue084", num), this.ᜁ.ToString());
			}
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x000A1438 File Offset: 0x000A0438
		internal PdfRubberStampAnnotationWidget(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2, string A_3)
		{
			int num = 19;
			base..ctor(A_0, A_1);
			if (A_3 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue590\uf692\ued94\ue396", num));
			}
			base.Dictionary = A_0;
			this.ᜀ = A_1;
			base.Text = A_3;
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x000A1488 File Offset: 0x000A0488
		private new PdfRubberStampAnnotationIcon ᜀ()
		{
			int num = 3;
			PdfRubberStampAnnotationIcon pdfRubberStampAnnotationIcon;
			for (;;)
			{
				pdfRubberStampAnnotationIcon = PdfRubberStampAnnotationIcon.Draft;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return pdfRubberStampAnnotationIcon;
					case 1:
					{
						spr\u2017 spr_u = base.Dictionary.ᜈ(PdfNamedAction.b("쾀\ue282\ue884\ue286", num)) as spr\u2017;
						pdfRubberStampAnnotationIcon = this.ᜀ(spr_u.ᜅ().ToString());
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return pdfRubberStampAnnotationIcon;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					}
					case 2:
						if (base.Dictionary.ᜆ(PdfNamedAction.b("쾀\ue282\ue884\ue286", num)))
						{
							num2 = 1;
							continue;
						}
						return pdfRubberStampAnnotationIcon;
					}
					break;
				}
			}
			return pdfRubberStampAnnotationIcon;
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x000A1550 File Offset: 0x000A0550
		private new PdfRubberStampAnnotationIcon ᜀ(string A_0)
		{
			int num = 1;
			PdfRubberStampAnnotationIcon pdfRubberStampAnnotationIcon;
			for (;;)
			{
				pdfRubberStampAnnotationIcon = PdfRubberStampAnnotationIcon.Draft;
				int num2 = 18;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 20;
						continue;
					case 1:
						return pdfRubberStampAnnotationIcon;
					case 2:
						goto IL_01EC;
					case 3:
						num2 = 21;
						continue;
					case 4:
						goto IL_01BE;
					case 5:
						goto IL_0163;
					case 6:
					{
						int num3;
						switch (num3)
						{
						case 0:
							pdfRubberStampAnnotationIcon = PdfRubberStampAnnotationIcon.Approved;
							num2 = 16;
							continue;
						case 1:
							pdfRubberStampAnnotationIcon = PdfRubberStampAnnotationIcon.AsIs;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 2;
								continue;
							}
							break;
						case 2:
							pdfRubberStampAnnotationIcon = PdfRubberStampAnnotationIcon.Confidential;
							num2 = 13;
							continue;
						case 3:
							pdfRubberStampAnnotationIcon = PdfRubberStampAnnotationIcon.Departmental;
							num2 = 12;
							continue;
						case 4:
							pdfRubberStampAnnotationIcon = PdfRubberStampAnnotationIcon.Draft;
							num2 = 9;
							continue;
						case 5:
							pdfRubberStampAnnotationIcon = PdfRubberStampAnnotationIcon.Experimental;
							num2 = 10;
							continue;
						case 6:
							pdfRubberStampAnnotationIcon = PdfRubberStampAnnotationIcon.Expired;
							num2 = 1;
							continue;
						case 7:
							break;
						case 8:
							pdfRubberStampAnnotationIcon = PdfRubberStampAnnotationIcon.ForComment;
							num2 = 22;
							continue;
						case 9:
							pdfRubberStampAnnotationIcon = PdfRubberStampAnnotationIcon.ForPublicRelease;
							num2 = 8;
							continue;
						case 10:
							pdfRubberStampAnnotationIcon = PdfRubberStampAnnotationIcon.NotApproved;
							num2 = 11;
							continue;
						case 11:
							pdfRubberStampAnnotationIcon = PdfRubberStampAnnotationIcon.NotForPublicRelease;
							num2 = 15;
							continue;
						case 12:
							pdfRubberStampAnnotationIcon = PdfRubberStampAnnotationIcon.Sold;
							num2 = 7;
							continue;
						case 13:
							pdfRubberStampAnnotationIcon = PdfRubberStampAnnotationIcon.TopSecret;
							num2 = 4;
							continue;
						default:
							num2 = 3;
							continue;
						}
						pdfRubberStampAnnotationIcon = PdfRubberStampAnnotationIcon.Final;
						num2 = 5;
						continue;
					}
					case 7:
						goto IL_0176;
					case 8:
						return pdfRubberStampAnnotationIcon;
					case 9:
						goto IL_0188;
					case 10:
						goto IL_00B9;
					case 11:
						goto IL_0122;
					case 12:
						return pdfRubberStampAnnotationIcon;
					case 13:
						goto IL_037D;
					case 14:
						spr᱅.ᨸ = new Dictionary<string, int>(14)
						{
							{
								PdfNamedAction.b("㹾\uf180\uf382\uf784\ue886ﾈ\uee8a\ue98c", num),
								0
							},
							{
								PdfNamedAction.b("㹾\uf280쪂\uf684", num),
								1
							},
							{
								PdfNamedAction.b("㱾\uee80\ued82\ue384\uee86\ued88\uee8a\ue38cﮎ\uf890\uf292璉", num),
								2
							},
							{
								PdfNamedAction.b("㭾\ue480\uf382\ue484\uf586ﶈ\ue68a\ue88c\ue18e\ue590\uf292璉", num),
								3
							},
							{
								PdfNamedAction.b("㭾\uf380\ue282\ue384\uf386", num),
								4
							},
							{
								PdfNamedAction.b("㩾呂\uf382\ue084\uf586\ue088\ue68a\ue88c\ue18e\ue590\uf292璉", num),
								5
							},
							{
								PdfNamedAction.b("㩾呂\uf382\uec84\uf586\uec88\uef8a", num),
								6
							},
							{
								PdfNamedAction.b("㥾\ue880\ued82\ue484\ueb86", num),
								7
							},
							{
								PdfNamedAction.b("㥾\uee80\uf182욄\ue886\ue488\ue68a\ue88c\ue18e\ue590", num),
								8
							},
							{
								PdfNamedAction.b("㥾\uee80\uf182햄\uf286\ueb88\ue78a\ue48c\uec8e쎐\uf692璉\uf296\uf898\ue89a\uf89c", num),
								9
							},
							{
								PdfNamedAction.b("ㅾ\uee80\uf782쒄\uf786麗力\ue28c年\uf490\uf792", num),
								10
							},
							{
								PdfNamedAction.b("ㅾ\uee80\uf782쎄\ue886ﮈ\udb8a\uf88c\ued8e\ufd90朗\uf694얖ﲘ\uf79a\uf89cﺞ튠욢", num),
								11
							},
							{
								PdfNamedAction.b("Ȿ\uee80\uef82\ue184", num),
								12
							},
							{
								PdfNamedAction.b("⭾\uee80\uf382횄\ue286\uea88力\ue88cﮎ", num),
								13
							}
						};
						num2 = 17;
						continue;
					case 15:
						goto IL_01AB;
					case 16:
						goto IL_0222;
					case 17:
						goto IL_0127;
					case 18:
						if (A_0 != null)
						{
							num2 = 0;
							continue;
						}
						return pdfRubberStampAnnotationIcon;
					case 19:
						num2 = 6;
						continue;
					case 20:
						if (spr᱅.ᨸ == null)
						{
							num2 = 14;
							continue;
						}
						goto IL_0127;
					case 21:
						goto IL_0198;
					case 22:
						goto IL_00A7;
					case 23:
					{
						int num3;
						if (spr᱅.ᨸ.TryGetValue(A_0, out num3))
						{
							num2 = 19;
							continue;
						}
						return pdfRubberStampAnnotationIcon;
					}
					}
					break;
					IL_0127:
					num2 = 23;
				}
			}
			IL_00A7:
			IL_00B9:
			IL_0122:
			IL_0163:
			IL_0176:
			IL_0188:
			IL_0198:
			IL_01AB:
			IL_01BE:
			IL_01EC:
			IL_0222:
			return pdfRubberStampAnnotationIcon;
			IL_037D:
			if (true)
			{
			}
			return pdfRubberStampAnnotationIcon;
		}

		// Token: 0x0400068D RID: 1677
		private long \u2593\u00A7\u0083\u0086;

		// Token: 0x0400068E RID: 1678
		private long \u25D9\u00A4\u0080\u0089;

		// Token: 0x0400068F RID: 1679
		private bool \u25D8\u008A\u00A7\u0093;

		// Token: 0x04000690 RID: 1680
		private string[] \u2609\u00A7\u00A0\u00AC;

		// Token: 0x04000691 RID: 1681
		private string[] \u25D8\u00A0\u00B0\u0083;

		// Token: 0x04000692 RID: 1682
		private new spr\u202B ᜀ;

		// Token: 0x04000693 RID: 1683
		private byte \u2460\u0087\u008A\u008E;

		// Token: 0x04000694 RID: 1684
		private new PdfRubberStampAnnotationIcon ᜁ;
	}
}
