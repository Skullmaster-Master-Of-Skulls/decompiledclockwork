using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.HtmlConverter.Qt
{
	// Token: 0x02000CEB RID: 3307
	public class HtmlConverter
	{
		/// <summary>
		/// Convert an html page to a pdf file. The Qt html engine plugin is required.
		/// During conversion, JavaScript is enabled, default timeout is 30 seconds.
		/// The page size of output pdf file is A4 and margin is 90 (left-right) and 72 (top-bottom).
		/// </summary>
		/// <param name="url">Url address of the html page.</param>
		/// <param name="fileName">The output pdf file name.</param>
		// Token: 0x0600645F RID: 25695 RVA: 0x004FE228 File Offset: 0x004FD228
		[Obsolete("This method may be removed in the future.")]
		public static void Convert(string url, string fileName)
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
			HtmlConverter.Convert(url, fileName, true, 30000, new SizeF(612f, 792f), new PdfMargins(90f, 72f));
		}

		/// <summary>
		/// Convert an html page to a pdf file. The Qt html engine plugin is required.
		/// </summary>
		/// <param name="url">Url address of the html page.</param>
		/// <param name="fileName">The output pdf file name.</param>
		/// <param name="enableJavaScript">Indicates whether enable JavaScript.</param>
		/// <param name="timeout">The timeout of loading html.</param>
		/// <param name="pageSize">The page size of output pdf file.</param>
		/// <param name="margins">The margins of output pdf file.</param>
		// Token: 0x06006460 RID: 25696 RVA: 0x004FE290 File Offset: 0x004FD290
		[Obsolete("This method may be removed in the future.")]
		public static void Convert(string url, string fileName, bool enableJavaScript, int timeout, SizeF pageSize, PdfMargins margins)
		{
			int num = 10;
			HTML2PDFOption html2PDFOption = default(HTML2PDFOption);
			html2PDFOption.Resolution = 96;
			html2PDFOption.PageSize.Width = pageSize.Width;
			html2PDFOption.PageSize.Height = pageSize.Height;
			html2PDFOption.PageMargins.Left = margins.Left;
			html2PDFOption.PageMargins.Top = margins.Top;
			html2PDFOption.PageMargins.Right = margins.Right;
			html2PDFOption.PageMargins.Bottom = margins.Bottom;
			html2PDFOption.Layout = PdfLayoutType.Paginate;
			html2PDFOption.FitToPage = Clip.None;
			html2PDFOption.FitToHtml = Clip.Both;
			html2PDFOption.TrimPage = Clip.None;
			html2PDFOption.JavascriptEnabled = enableJavaScript;
			html2PDFOption.LoadHtmlTimeout = timeout;
			if (Proxy.HasProvider())
			{
				try
				{
					if (true)
					{
					}
					Proxy.ConvertToHTML(url, fileName, html2PDFOption);
					goto IL_00F9;
				}
				catch (Exception)
				{
					goto IL_00F9;
				}
				goto IL_00E5;
				IL_00F9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					return;
				}
			}
			IL_00E5:
			throw new InvalidOperationException(PdfNamedAction.b("\udc87\ue289\ue98b꺍\uf38f\ufd91望\ue095ﶗ\ue899\uef9b\uf79d쾟첡蒣횥\udaa7얩\udaab잭풯ힱ욳隵\udbb7\udbb9튻킽\ue7bf뛁\ue4c3꓅귇\ueac9\uaacbꇍꗏ병냓\uf8d5헗탙賛닝藟菡韣菥죧蟩跫藭闯틱蟳菵諷鿹웻\uf3fd\u0aff㌁⨃★簇戉椋⸍瘏紑砓爕紗栙㰛㰝借両儣䄥䄧䐩弫భ\u102f䜱娳刵崷䠹᰻䨽⠿❁摃㕅⥇❉⥋湍㙏㵑㡓㉕㵗⡙籛ㅝ\u065f䉡㝣ᙥŧᡩ५䁭\u206fᙱታ塵ᱷᙹၻ獽詿낁ꪃꚅ\ued87\uf289\ue58bﶍ\ue48f\ue191뒓뒕\ue897\uf699\ue99b劣즟첡힣瘟\ue0a7ﺩ\ue1ab\ue2ad\uf3af\uddb1\udab3삵\uddb7좹좻\udbbd늿\uecc1ꃃ\uaac5\ua4c7\ue8c9\ueccb꿍뻏뛑\uf4d3맕곗닙맛곝샟샡铣諥鷧跩藫胭華껱\udef3\ud8f5鳷雹郻\udcfd", num));
		}
	}
}
