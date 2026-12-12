using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;
using Spire.Pdf.Widget;

namespace Spire.Pdf
{
	/// <summary>
	/// Represents a booklet creator, which allows to create a booklet from a Pdf document.
	/// </summary>
	// Token: 0x02000DE7 RID: 3559
	public sealed class PdfBookletCreator
	{
		// Token: 0x060068FF RID: 26879 RVA: 0x0054D8C8 File Offset: 0x0054C8C8
		private PdfBookletCreator()
		{
			int num = 4;
			base..ctor();
			throw new NotSupportedException(PdfNamedAction.b("쮁\uea83\uf585ﲇ\ueb89\ue28b揄憐ﲑ\uf593\ue295\uf197\uf599\uf29b뺝쾟쒡蒣\ue4a5잧얩잫슭햯욱\uf7b3쒵\uddb7\udbb9좻톽늿\ue2c1ꟃ\uaac5꧇막뿋\ueecd맏ꇑ\uf4d3룕럗껙ﳛ귝闟鋡铣觥髧黩觫諭", num));
		}

		// Token: 0x06006900 RID: 26880 RVA: 0x0054D8F8 File Offset: 0x0054C8F8
		internal static PdfNewDocument ᜀ(spr\u2586 A_0, SizeF A_1)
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
			return PdfBookletCreator.ᜀ(A_0, A_1, false);
		}

		// Token: 0x06006901 RID: 26881 RVA: 0x0054D93C File Offset: 0x0054C93C
		public static void CreateBooklet(string from, string into, SizeF pageSize, bool twoSide)
		{
			int num = 10;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_017F;
				case 1:
					if (true)
					{
					}
					if (from == string.Empty)
					{
						num2 = 7;
						continue;
					}
					goto IL_0166;
				case 2:
					if (pageSize == SizeF.Empty)
					{
						num2 = 6;
						continue;
					}
					goto IL_01A6;
				case 3:
					if (into == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 8;
					continue;
				case 4:
					goto IL_004C;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0166;
					default:
						goto IL_013E;
					}
					break;
				case 7:
					goto IL_00BF;
				case 8:
					if (into == string.Empty)
					{
						num2 = 9;
						continue;
					}
					num2 = 2;
					continue;
				case 9:
					goto IL_0123;
				}
				if (from == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 1;
				continue;
				IL_0166:
				num2 = 3;
			}
			IL_004C:
			throw new ArgumentNullException(PdfNamedAction.b("\uee87\uf889\ue38b\ue38d", num));
			IL_00BF:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uee87\uf889\ue38b\ue38d", num), PdfNamedAction.b("\ud887\ueb89ﺋ\uef8dﶏ\uf791\ue093\uf395\uea97몙ﾛﾝ캟芡쪣즥\udca7誩캫쮭邯ힱ\ud9b3욵첷쎹", num));
			IL_0123:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue187\ue489\uf88b\ue18d", num), PdfNamedAction.b("\ud887\ueb89ﺋ\uef8dﶏ\uf791\ue093\uf395\uea97몙ﾛﾝ캟芡쪣즥\udca7誩캫쮭邯ힱ\ud9b3욵첷쎹", num));
			IL_013E:
			if (false)
			{
			}
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf887\ueb89\ueb8b\ueb8d쎏ﮑ\uee93\uf395", num), PdfNamedAction.b("\ud887\ueb89ﺋ\uef8dﶏ\uf791\ue093\uf395\uea97몙ﾛﾝ캟芡쪣즥\udca7誩캫쮭邯ힱ\ud9b3욵첷쎹", num));
			IL_017F:
			throw new ArgumentNullException(PdfNamedAction.b("\ue187\ue489\uf88b\ue18d", num));
			IL_01A6:
			spr\u2586 spr_u = new spr\u2586(from);
			PdfNewDocument pdfNewDocument = PdfBookletCreator.ᜀ(spr_u, pageSize, twoSide);
			pdfNewDocument.Save(into);
			pdfNewDocument.Close();
		}

		// Token: 0x06006902 RID: 26882 RVA: 0x0054DB0C File Offset: 0x0054CB0C
		public static void CreateBooklet(string from, string into, SizeF pageSize)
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
			PdfBookletCreator.CreateBooklet(from, into, pageSize, false);
		}

		// Token: 0x06006903 RID: 26883 RVA: 0x0054DB50 File Offset: 0x0054CB50
		internal static PdfNewDocument ᜀ(spr\u2586 A_0, SizeF A_1, bool A_2)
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
			return PdfBookletCreator.ᜀ(A_0, A_1, A_2, null, null, null);
		}

		// Token: 0x06006904 RID: 26884 RVA: 0x0054DB98 File Offset: 0x0054CB98
		internal static PdfNewDocument ᜀ(spr\u2586 A_0, SizeF A_1, bool A_2, PdfDocument A_3, DrawPageInBookletEventHandler A_4, DrawPageInBookletEventHandler A_5)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 31;
				for (;;)
				{
					int num3;
					PdfPageBase pdfPageBase;
					int num4;
					PdfNewPage pdfNewPage;
					int num5;
					int num6;
					int[] array;
					SizeF sizeF;
					PointF empty;
					PointF pointF;
					switch (num2)
					{
					case 0:
						num2 = 13;
						continue;
					case 1:
						if (A_2)
						{
							num2 = 21;
							continue;
						}
						goto IL_02D0;
					case 2:
						num3 = 1;
						goto IL_03EA;
					case 3:
						if (A_5 != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_01BE;
					case 4:
						goto IL_04B9;
					case 5:
						A_5(A_3, new DrawPageInBookletEventArgs(pdfPageBase, num4, pdfNewPage, num5));
						num2 = 25;
						continue;
					case 6:
						goto IL_0388;
					case 7:
					{
						PdfNewDocument pdfNewDocument;
						return pdfNewDocument;
					}
					case 8:
						A_4(A_3, new DrawPageInBookletEventArgs(pdfPageBase, num4, pdfNewPage, num5));
						num2 = 26;
						continue;
					case 9:
						goto IL_0248;
					case 10:
						if (A_5 != null)
						{
							num2 = 28;
							continue;
						}
						goto IL_0449;
					case 11:
						num2 = 16;
						continue;
					case 12:
						num3 = 0;
						goto IL_03EA;
					case 13:
					{
						bool flag;
						if (!flag)
						{
							num2 = 6;
							continue;
						}
						num2 = 2;
						continue;
					}
					case 14:
					{
						bool flag;
						if (!flag)
						{
							num2 = 11;
							continue;
						}
						num2 = 29;
						continue;
					}
					case 15:
						goto IL_0284;
					case 16:
						num6 = 1;
						goto IL_03BC;
					case 17:
						if (A_2)
						{
							num2 = 0;
							continue;
						}
						goto IL_0388;
					case 18:
					{
						int num7;
						if (num5 >= num7)
						{
							num2 = 7;
							continue;
						}
						PdfNewDocument pdfNewDocument;
						pdfNewPage = pdfNewDocument.Pages.Add(A_1, pdfNewDocument.PageSettings.Margins) as PdfNewPage;
						int count;
						array = PdfBookletCreator.ᜀ(num5, count, A_2);
						num2 = 17;
						continue;
					}
					case 19:
					{
						PdfPageCollection pages;
						pdfPageBase = pages[num4];
						num2 = 22;
						continue;
					}
					case 20:
						A_4(A_3, new DrawPageInBookletEventArgs(pdfPageBase, num4, pdfNewPage, num5));
						num2 = 9;
						continue;
					case 21:
					{
						int num7;
						bool flag = num7 % 2 == 0;
						num2 = 35;
						continue;
					}
					case 22:
						goto IL_04D5;
					case 23:
					{
						PdfPageCollection pages;
						pdfPageBase = pages[num4];
						num2 = 34;
						continue;
					}
					case 24:
					{
						if (A_1 == SizeF.Empty)
						{
							num2 = 4;
							continue;
						}
						sizeF = new SizeF(A_1.Width / 2f, A_1.Height);
						empty = PointF.Empty;
						pointF = new PointF(sizeF.Width, 0f);
						PdfNewDocument pdfNewDocument = new PdfNewDocument();
						pdfNewDocument.PageSettings.Size = A_1;
						pdfNewDocument.PageSettings.Margins.All = 0f;
						int count = A_0.Pages.Count;
						PdfPageCollection pages = A_0.Pages;
						int num7 = count / 2 + count % 2;
						bool flag = false;
						num2 = 1;
						continue;
					}
					case 25:
						goto IL_01BE;
					case 26:
						goto IL_010F;
					case 27:
						goto IL_0284;
					case 28:
						A_5(A_3, new DrawPageInBookletEventArgs(pdfPageBase, num4, pdfNewPage, num5));
						num2 = 32;
						continue;
					case 29:
						num6 = 0;
						goto IL_03BC;
					case 30:
						goto IL_00F8;
					case 32:
						goto IL_0449;
					case 33:
						if (num4 >= 0)
						{
							num2 = 19;
							continue;
						}
						goto IL_01BE;
					case 34:
						if (A_4 != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_010F;
					case 35:
						goto IL_02D0;
					case 36:
						if (num4 >= 0)
						{
							num2 = 23;
							continue;
						}
						goto IL_0449;
					}
					if (A_0 == null)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_04D5;
						}
						if (false)
						{
						}
						num2 = 30;
						continue;
					}
					num2 = 24;
					continue;
					IL_010F:
					PdfTemplate pdfTemplate = pdfPageBase.CreateTemplate();
					pdfNewPage.Canvas.DrawTemplate(pdfTemplate, empty, sizeF);
					num2 = 10;
					continue;
					IL_01BE:
					num5++;
					num2 = 27;
					continue;
					IL_0248:
					pdfTemplate = pdfPageBase.CreateTemplate();
					pdfNewPage.Canvas.DrawTemplate(pdfTemplate, pointF, sizeF);
					num2 = 3;
					continue;
					IL_04D5:
					if (A_4 != null)
					{
						num2 = 20;
						continue;
					}
					goto IL_0248;
					IL_0284:
					num2 = 18;
					continue;
					IL_02D0:
					num5 = 0;
					num2 = 15;
					continue;
					IL_0388:
					num2 = 12;
					continue;
					IL_03BC:
					num4 = num6;
					num4 = array[num4];
					num2 = 33;
					continue;
					IL_03EA:
					num4 = num3;
					num4 = array[num4];
					if (true)
					{
					}
					num2 = 36;
					continue;
					IL_0449:
					num2 = 14;
				}
				IL_00F8:
				throw new ArgumentNullException(PdfNamedAction.b("\uec87\ue589\uef8bﮍﶏ\uf791望\ue295쾗\uf399\uf89b劣얟횡", num));
				IL_04B9:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf887\ueb89\ueb8b\ueb8d쎏ﮑ\uee93\uf395", num), PdfNamedAction.b("\ud887\ueb89ﺋ\uef8dﶏ\uf791\ue093\uf395\uea97몙ﾛﾝ캟芡쪣즥\udca7誩캫쮭邯ힱ\ud9b3욵첷쎹", num));
			}
			}
		}

		// Token: 0x06006905 RID: 26885 RVA: 0x0054E0BC File Offset: 0x0054D0BC
		internal static PdfNewDocument ᜀ(spr\u2586 A_0, SizeF A_1, bool A_2, PdfMargins A_3)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				int num2 = 12;
				for (;;)
				{
					int num3;
					int num5;
					int num6;
					int num7;
					int[] array;
					switch (num2)
					{
					case 0:
						if (num3 >= 0)
						{
							num2 = 18;
							continue;
						}
						goto IL_00D0;
					case 1:
						if (num3 >= 0)
						{
							num2 = 19;
							continue;
						}
						goto IL_02CC;
					case 2:
					{
						bool flag;
						if (!flag)
						{
							num2 = 21;
							continue;
						}
						num2 = 15;
						continue;
					}
					case 3:
						goto IL_00A7;
					case 4:
						goto IL_02CC;
					case 5:
						goto IL_00D0;
					case 6:
						num2 = 2;
						continue;
					case 7:
					{
						if (A_1 == SizeF.Empty)
						{
							num2 = 23;
							continue;
						}
						SizeF sizeF = new SizeF(A_1.Height / 2f, A_1.Width);
						PointF empty = PointF.Empty;
						PointF pointF = new PointF(sizeF.Width, 0f);
						PdfNewDocument pdfNewDocument = new PdfNewDocument();
						pdfNewDocument.PageSettings.Margins = A_3;
						int count = A_0.Pages.Count;
						PdfPageCollection pages = A_0.Pages;
						int num4 = count / 2 + count % 2;
						bool flag = false;
						num2 = 20;
						continue;
					}
					case 8:
						goto IL_00F4;
					case 9:
						num2 = 17;
						continue;
					case 10:
						goto IL_030E;
					case 11:
						goto IL_030E;
					case 13:
					{
						int num4;
						bool flag = num4 % 2 == 0;
						num2 = 8;
						continue;
					}
					case 14:
					{
						bool flag;
						if (!flag)
						{
							num2 = 9;
							continue;
						}
						num2 = 26;
						continue;
					}
					case 15:
						num5 = 1;
						goto IL_02E0;
					case 16:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0220;
						default:
							if (false)
							{
							}
							num5 = 0;
							goto IL_02E0;
						}
						break;
					case 17:
						num6 = 1;
						goto IL_038F;
					case 18:
					{
						PdfPageCollection pages;
						PdfPageBase pdfPageBase = pages[num3];
						PdfTemplate pdfTemplate = pdfPageBase.CreateTemplate();
						SizeF sizeF;
						PointF empty;
						PdfNewPage pdfNewPage;
						pdfNewPage.Canvas.DrawTemplate(pdfTemplate, empty, sizeF);
						num2 = 5;
						continue;
					}
					case 19:
					{
						if (true)
						{
						}
						PdfPageCollection pages;
						PdfPageBase pdfPageBase = pages[num3];
						PdfTemplate pdfTemplate = pdfPageBase.CreateTemplate();
						SizeF sizeF;
						PointF pointF;
						PdfNewPage pdfNewPage;
						pdfNewPage.Canvas.DrawTemplate(pdfTemplate, pointF, sizeF);
						num2 = 4;
						continue;
					}
					case 20:
						if (A_2)
						{
							num2 = 13;
							continue;
						}
						goto IL_00F4;
					case 21:
						goto IL_0361;
					case 22:
					{
						int num4;
						if (num7 >= num4)
						{
							num2 = 24;
							continue;
						}
						PdfNewDocument pdfNewDocument;
						PdfNewPage pdfNewPage = pdfNewDocument.Pages.Add() as PdfNewPage;
						pdfNewDocument.PageSettings.Size = A_1;
						int count;
						array = PdfBookletCreator.ᜀ(num7, count, A_2);
						num2 = 25;
						continue;
					}
					case 23:
						goto IL_035C;
					case 24:
					{
						PdfNewDocument pdfNewDocument;
						return pdfNewDocument;
					}
					case 25:
						goto IL_0220;
					case 26:
						num6 = 0;
						goto IL_038F;
					}
					if (A_0 == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 7;
					continue;
					IL_00D0:
					num2 = 14;
					continue;
					IL_00F4:
					num7 = 0;
					num2 = 11;
					continue;
					IL_0220:
					if (A_2)
					{
						num2 = 6;
						continue;
					}
					goto IL_0361;
					IL_02CC:
					num7++;
					num2 = 10;
					continue;
					IL_02E0:
					num3 = num5;
					num3 = array[num3];
					num2 = 0;
					continue;
					IL_030E:
					num2 = 22;
					continue;
					IL_0361:
					num2 = 16;
					continue;
					IL_038F:
					num3 = num6;
					num3 = array[num3];
					num2 = 1;
				}
				IL_00A7:
				throw new ArgumentNullException(PdfNamedAction.b("\ue782\uea84\ue486ﲈ\ue68a\ue88c\ue18e\ue590쒒ﲔ\uf396ﺘﺚ\ue99c", num));
				IL_035C:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf382\ue484\ue086\uec88\ud88a\ue48c\uf58e\uf490", num), PdfNamedAction.b("펂\ue484\uf586\ue888\ue68a\ue88cﮎ\uf490\ue192떔\uf496\uf898\uf59a붜\uf19e캠힢薤얦첨讪좬슮솰잲체", num));
			}
			}
		}

		// Token: 0x06006906 RID: 26886 RVA: 0x0054E498 File Offset: 0x0054D498
		private static int[] ᜀ(int A_0, int A_1, bool A_2)
		{
			int[] array;
			for (;;)
			{
				array = new int[2];
				int num = A_1 - A_0 - (A_1 + 1) % 2;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num == A_1)
						{
							num2 = 1;
							continue;
						}
						goto IL_00CE;
					case 1:
						goto IL_00AA;
					case 2:
						if (A_0 % 2 > 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_00B9;
					case 3:
						return array;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AA;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							array[1] = A_0;
							array[0] = num;
							num2 = 3;
							continue;
						}
						break;
					case 5:
						return array;
					case 6:
						num2 = 2;
						continue;
					case 7:
						if (A_2)
						{
							num2 = 6;
							continue;
						}
						goto IL_00B9;
					case 8:
						goto IL_00CE;
					}
					break;
					IL_00AA:
					num = -1;
					num2 = 8;
					continue;
					IL_00B9:
					array[0] = A_0;
					array[1] = num;
					num2 = 5;
					continue;
					IL_00CE:
					num2 = 7;
				}
			}
			return array;
		}
	}
}
