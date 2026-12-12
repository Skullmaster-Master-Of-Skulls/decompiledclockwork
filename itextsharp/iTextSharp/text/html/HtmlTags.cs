using System;

namespace iTextSharp.text.html
{
	/// A class that contains all the possible tagnames and their attributes.
	// Token: 0x02000421 RID: 1057
	public class HtmlTags
	{
		/// the root tag. 
		// Token: 0x040018AB RID: 6315
		public const string HTML = "html";

		/// the head tag 
		// Token: 0x040018AC RID: 6316
		public const string HEAD = "head";

		/// This is a possible HTML attribute for the HEAD tag. 
		// Token: 0x040018AD RID: 6317
		public const string CONTENT = "content";

		/// the meta tag 
		// Token: 0x040018AE RID: 6318
		public const string META = "meta";

		/// attribute of the root tag 
		// Token: 0x040018AF RID: 6319
		public const string SUBJECT = "subject";

		/// attribute of the root tag 
		// Token: 0x040018B0 RID: 6320
		public const string KEYWORDS = "keywords";

		/// attribute of the root tag 
		// Token: 0x040018B1 RID: 6321
		public const string AUTHOR = "author";

		/// the title tag. 
		// Token: 0x040018B2 RID: 6322
		public const string TITLE = "title";

		/// the script tag. 
		// Token: 0x040018B3 RID: 6323
		public const string SCRIPT = "script";

		/// This is a possible HTML attribute for the SCRIPT tag. 
		// Token: 0x040018B4 RID: 6324
		public const string LANGUAGE = "language";

		/// This is a possible value for the LANGUAGE attribute. 
		// Token: 0x040018B5 RID: 6325
		public const string JAVASCRIPT = "JavaScript";

		/// the body tag. 
		// Token: 0x040018B6 RID: 6326
		public const string BODY = "body";

		/// This is a possible HTML attribute for the BODY tag 
		// Token: 0x040018B7 RID: 6327
		public const string JAVASCRIPT_ONLOAD = "onLoad";

		/// This is a possible HTML attribute for the BODY tag 
		// Token: 0x040018B8 RID: 6328
		public const string JAVASCRIPT_ONUNLOAD = "onUnLoad";

		/// This is a possible HTML attribute for the BODY tag. 
		// Token: 0x040018B9 RID: 6329
		public const string TOPMARGIN = "topmargin";

		/// This is a possible HTML attribute for the BODY tag. 
		// Token: 0x040018BA RID: 6330
		public const string BOTTOMMARGIN = "bottommargin";

		/// This is a possible HTML attribute for the BODY tag. 
		// Token: 0x040018BB RID: 6331
		public const string LEFTMARGIN = "leftmargin";

		/// This is a possible HTML attribute for the BODY tag. 
		// Token: 0x040018BC RID: 6332
		public const string RIGHTMARGIN = "rightmargin";

		/// the chunk tag 
		// Token: 0x040018BD RID: 6333
		public const string CHUNK = "font";

		/// the phrase tag 
		// Token: 0x040018BE RID: 6334
		public const string CODE = "code";

		/// the phrase tag 
		// Token: 0x040018BF RID: 6335
		public const string VAR = "var";

		/// the anchor tag 
		// Token: 0x040018C0 RID: 6336
		public const string ANCHOR = "a";

		/// the list tag 
		// Token: 0x040018C1 RID: 6337
		public const string ORDEREDLIST = "ol";

		/// the list tag 
		// Token: 0x040018C2 RID: 6338
		public const string UNORDEREDLIST = "ul";

		/// the listitem tag 
		// Token: 0x040018C3 RID: 6339
		public const string LISTITEM = "li";

		/// the paragraph tag 
		// Token: 0x040018C4 RID: 6340
		public const string PARAGRAPH = "p";

		/// attribute of anchor tag 
		// Token: 0x040018C5 RID: 6341
		public const string NAME = "name";

		/// attribute of anchor tag 
		// Token: 0x040018C6 RID: 6342
		public const string REFERENCE = "href";

		/// attribute of the chunk tag 
		// Token: 0x040018C7 RID: 6343
		public const string FONT = "face";

		/// attribute of the chunk tag 
		// Token: 0x040018C8 RID: 6344
		public const string SIZE = "point-size";

		/// attribute of the chunk/table/cell tag 
		// Token: 0x040018C9 RID: 6345
		public const string COLOR = "color";

		/// some phrase tag 
		// Token: 0x040018CA RID: 6346
		public const string EM = "em";

		/// some phrase tag 
		// Token: 0x040018CB RID: 6347
		public const string I = "i";

		/// some phrase tag 
		// Token: 0x040018CC RID: 6348
		public const string STRONG = "strong";

		/// some phrase tag 
		// Token: 0x040018CD RID: 6349
		public const string B = "b";

		/// some phrase tag 
		// Token: 0x040018CE RID: 6350
		public const string S = "s";

		/// some phrase tag 
		// Token: 0x040018CF RID: 6351
		public const string U = "u";

		/// some phrase tag 
		// Token: 0x040018D0 RID: 6352
		public const string SUB = "sub";

		/// some phrase tag 
		// Token: 0x040018D1 RID: 6353
		public const string SUP = "sup";

		/// the possible value of a tag 
		// Token: 0x040018D2 RID: 6354
		public const string HORIZONTALRULE = "hr";

		/// the table tag 
		// Token: 0x040018D3 RID: 6355
		public const string TABLE = "table";

		/// the cell tag 
		// Token: 0x040018D4 RID: 6356
		public const string ROW = "tr";

		/// the cell tag 
		// Token: 0x040018D5 RID: 6357
		public const string CELL = "td";

		/// attribute of the cell tag 
		// Token: 0x040018D6 RID: 6358
		public const string HEADERCELL = "th";

		/// attribute of the table tag 
		// Token: 0x040018D7 RID: 6359
		public const string COLUMNS = "cols";

		/// attribute of the table tag 
		// Token: 0x040018D8 RID: 6360
		public const string CELLPADDING = "cellpadding";

		/// attribute of the table tag 
		// Token: 0x040018D9 RID: 6361
		public const string CELLSPACING = "cellspacing";

		/// attribute of the cell tag 
		// Token: 0x040018DA RID: 6362
		public const string COLSPAN = "colspan";

		/// attribute of the cell tag 
		// Token: 0x040018DB RID: 6363
		public const string ROWSPAN = "rowspan";

		/// attribute of the cell tag 
		// Token: 0x040018DC RID: 6364
		public const string NOWRAP = "nowrap";

		/// attribute of the table/cell tag 
		// Token: 0x040018DD RID: 6365
		public const string BORDERWIDTH = "border";

		/// attribute of the table/cell tag 
		// Token: 0x040018DE RID: 6366
		public const string WIDTH = "width";

		/// attribute of the table/cell tag 
		// Token: 0x040018DF RID: 6367
		public const string BACKGROUNDCOLOR = "bgcolor";

		/// attribute of the table/cell tag 
		// Token: 0x040018E0 RID: 6368
		public const string BORDERCOLOR = "bordercolor";

		/// attribute of paragraph/image/table tag 
		// Token: 0x040018E1 RID: 6369
		public const string ALIGN = "align";

		/// attribute of chapter/section/paragraph/table/cell tag 
		// Token: 0x040018E2 RID: 6370
		public const string LEFT = "left";

		/// attribute of chapter/section/paragraph/table/cell tag 
		// Token: 0x040018E3 RID: 6371
		public const string RIGHT = "right";

		/// attribute of the cell tag 
		// Token: 0x040018E4 RID: 6372
		public const string HORIZONTALALIGN = "align";

		/// attribute of the cell tag 
		// Token: 0x040018E5 RID: 6373
		public const string VERTICALALIGN = "valign";

		/// attribute of the table/cell tag 
		// Token: 0x040018E6 RID: 6374
		public const string TOP = "top";

		/// attribute of the table/cell tag 
		// Token: 0x040018E7 RID: 6375
		public const string BOTTOM = "bottom";

		/// the image tag 
		// Token: 0x040018E8 RID: 6376
		public const string IMAGE = "img";

		/// attribute of the image tag 
		// Token: 0x040018E9 RID: 6377
		public const string URL = "src";

		/// attribute of the image tag 
		// Token: 0x040018EA RID: 6378
		public const string ALT = "alt";

		/// attribute of the image tag 
		// Token: 0x040018EB RID: 6379
		public const string PLAINWIDTH = "width";

		/// attribute of the image tag 
		// Token: 0x040018EC RID: 6380
		public const string PLAINHEIGHT = "height";

		/// the newpage tag 
		// Token: 0x040018ED RID: 6381
		public const string NEWLINE = "br";

		/// the possible value of an alignment attribute 
		// Token: 0x040018EE RID: 6382
		public const string ALIGN_LEFT = "Left";

		/// the possible value of an alignment attribute 
		// Token: 0x040018EF RID: 6383
		public const string ALIGN_CENTER = "Center";

		/// the possible value of an alignment attribute 
		// Token: 0x040018F0 RID: 6384
		public const string ALIGN_RIGHT = "Right";

		/// the possible value of an alignment attribute 
		// Token: 0x040018F1 RID: 6385
		public const string ALIGN_JUSTIFIED = "Justify";

		/// the possible value of an alignment attribute 
		// Token: 0x040018F2 RID: 6386
		public const string ALIGN_TOP = "Top";

		/// the possible value of an alignment attribute 
		// Token: 0x040018F3 RID: 6387
		public const string ALIGN_MIDDLE = "Middle";

		/// the possible value of an alignment attribute 
		// Token: 0x040018F4 RID: 6388
		public const string ALIGN_BOTTOM = "Bottom";

		/// the possible value of an alignment attribute 
		// Token: 0x040018F5 RID: 6389
		public const string ALIGN_BASELINE = "Baseline";

		/// the possible value of an alignment attribute 
		// Token: 0x040018F6 RID: 6390
		public const string DEFAULT = "Default";

		/// The DIV tag. 
		// Token: 0x040018F7 RID: 6391
		public const string DIV = "div";

		/// The SPAN tag. 
		// Token: 0x040018F8 RID: 6392
		public const string SPAN = "span";

		/// The LINK tag. 
		// Token: 0x040018F9 RID: 6393
		public const string LINK = "link";

		/// This is a possible HTML attribute for the LINK tag. 
		// Token: 0x040018FA RID: 6394
		public const string TEXT_CSS = "text/css";

		/// This is a possible HTML attribute for the LINK tag. 
		// Token: 0x040018FB RID: 6395
		public const string REL = "rel";

		/// This is used for inline css style information 
		// Token: 0x040018FC RID: 6396
		public const string STYLE = "style";

		/// This is a possible HTML attribute for the LINK tag. 
		// Token: 0x040018FD RID: 6397
		public const string TYPE = "type";

		/// This is a possible HTML attribute. 
		// Token: 0x040018FE RID: 6398
		public const string STYLESHEET = "stylesheet";

		/// This is a possible HTML attribute for auto-formated 
		/// @since 2.1.3
		// Token: 0x040018FF RID: 6399
		public const string PRE = "pre";

		/// attribute of anchor tag 
		// Token: 0x04001900 RID: 6400
		public static string[] H = new string[] { "h1", "h2", "h3", "h4", "h5", "h6" };
	}
}
