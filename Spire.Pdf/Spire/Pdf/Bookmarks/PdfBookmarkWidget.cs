using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Bookmarks
{
	/// <summary>
	/// Represents loaded bookmark class.
	/// </summary>
	// Token: 0x02000020 RID: 32
	public class PdfBookmarkWidget : PdfBookmark
	{
		// Token: 0x060000BC RID: 188 RVA: 0x00049A50 File Offset: 0x00048A50
		internal PdfBookmarkWidget(spr\u1C3E A_0, spr\u202B A_1)
			: base(A_0, A_1)
		{
		}

		/// <summary>
		/// Gets or sets the outline destination.
		/// </summary>
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00049A68 File Offset: 0x00048A68
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00049AAC File Offset: 0x00048AAC
		public override PdfDestination Destination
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				base.Destination = value;
			}
		}

		/// <summary>
		/// Gets or sets the outline title.
		/// </summary>
		/// <remarks>The outline title is the text,
		/// which appears in the outline tree as a tree node.</remarks>
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00049AF0 File Offset: 0x00048AF0
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00049B34 File Offset: 0x00048B34
		public override string Title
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
				return this.ᜅ();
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
				base.Title = value;
			}
		}

		/// <summary>
		/// Gets or sets the color.
		/// </summary>
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00049B78 File Offset: 0x00048B78
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00049BBC File Offset: 0x00048BBC
		public override PdfRGBColor Color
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
				return this.ᜄ();
			}
			set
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
				this.ᜀ(value);
			}
		}

		/// <summary>
		/// Gets or sets the text style.
		/// </summary>
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00049C00 File Offset: 0x00048C00
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00049C44 File Offset: 0x00048C44
		public override PdfTextStyle DisplayStyle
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
				return this.ᜃ();
			}
			set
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
				this.ᜀ(value);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00049C88 File Offset: 0x00048C88
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00049CCC File Offset: 0x00048CCC
		internal override PdfBookmark Next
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
				return this.ᜂ();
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
				base.Next = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00049D10 File Offset: 0x00048D10
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00049D54 File Offset: 0x00048D54
		internal override PdfBookmark Previous
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.ᜁ();
			}
			set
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
				base.Previous = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00049D98 File Offset: 0x00048D98
		internal override PdfBookmarkCollection Parent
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
				return base.Parent;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00049DDC File Offset: 0x00048DDC
		internal override List<PdfBookmarkCollection> List
		{
			get
			{
				List<PdfBookmarkCollection> list;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return list;
					default:
					{
						if (true)
						{
						}
						if (false)
						{
						}
						list = base.List;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								base.ᜇ();
								num = 1;
								continue;
							case 1:
								return list;
							case 2:
								if (list.Count == 0)
								{
									num = 0;
									continue;
								}
								return list;
							}
							break;
						}
						break;
					}
					}
				}
				return list;
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00049E60 File Offset: 0x00048E60
		private string ᜅ()
		{
			int num = 12;
			string text;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return text;
				default:
				{
					if (false)
					{
					}
					text = string.Empty;
					if (true)
					{
					}
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (base.Dictionary.ᜆ(PdfNamedAction.b("\ude89\ue58b揄ﲏ\uf791", num)))
							{
								num2 = 1;
								continue;
							}
							return text;
						case 1:
						{
							sprᡧ sprᡧ = base.CrossTable.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("\ude89\ue58b揄ﲏ\uf791", num))) as sprᡧ;
							string text2 = Encoding.Default.GetString(sprᡧ.ᜆ());
							text2 = text2.Replace(PdfNamedAction.b("횉", num), "");
							text = text2;
							num2 = 2;
							continue;
						}
						case 2:
							return text;
						}
						break;
					}
					break;
				}
				}
			}
			return text;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00049F58 File Offset: 0x00048F58
		private PdfRGBColor ᜄ()
		{
			int num = 5;
			if (true)
			{
			}
			switch (0)
			{
			default:
			{
				PdfRGBColor pdfRGBColor;
				for (;;)
				{
					pdfRGBColor = new PdfRGBColor(0, 0, 0);
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0051;
							default:
							{
								if (false)
								{
								}
								spr\u2077 spr_u = base.CrossTable.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("삂", num))) as spr\u2077;
								float num3 = (spr_u.ᜂ(0) as spr\u22BC).ᜂ();
								float num4 = (spr_u.ᜂ(1) as spr\u22BC).ᜂ();
								float num5 = (spr_u.ᜂ(2) as spr\u22BC).ᜂ();
								pdfRGBColor = new PdfRGBColor(num3, num4, num5);
								num2 = 1;
								continue;
							}
							}
							break;
						case 1:
							return pdfRGBColor;
						case 2:
							goto IL_0051;
						}
						break;
						IL_0051:
						if (!base.Dictionary.ᜆ(PdfNamedAction.b("삂", num)))
						{
							return pdfRGBColor;
						}
						num2 = 0;
					}
				}
				return pdfRGBColor;
			}
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0004A078 File Offset: 0x00049078
		private PdfTextStyle ᜃ()
		{
			int num = 14;
			PdfTextStyle pdfTextStyle;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return pdfTextStyle;
				default:
				{
					if (false)
					{
					}
					pdfTextStyle = PdfTextStyle.Regular;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							spr\u22BC spr_u22BC = base.CrossTable.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("쪋", num))) as spr\u22BC;
							int num3 = spr_u22BC.ᜀ();
							pdfTextStyle |= (PdfTextStyle)num3;
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						case 1:
							return pdfTextStyle;
						case 2:
							if (base.Dictionary.ᜆ(PdfNamedAction.b("쪋", num)))
							{
								num2 = 0;
								continue;
							}
							return pdfTextStyle;
						}
						break;
					}
					break;
				}
				}
			}
			return pdfTextStyle;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0004A144 File Offset: 0x00049144
		private PdfBookmark ᜂ()
		{
			int num = 15;
			PdfBookmark pdfBookmark;
			for (;;)
			{
				pdfBookmark = null;
				int num2 = this.Parent.List.IndexOf(this);
				num2++;
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_00B3;
					case 1:
						goto IL_00CD;
					case 2:
						if (true)
						{
						}
						pdfBookmark = this.Parent.List[num2] as PdfBookmark;
						num3 = 5;
						continue;
					case 3:
						if (num2 < this.Parent.List.Count)
						{
							num3 = 2;
							continue;
						}
						num3 = 1;
						continue;
					case 4:
					{
						spr\u1C3E spr_u1C3E = base.CrossTable.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("쎌\uea8e\ue990\ue792", num))) as spr\u1C3E;
						pdfBookmark = new PdfBookmarkWidget(spr_u1C3E, base.CrossTable);
						num3 = 0;
						continue;
					}
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00CD;
						default:
							goto IL_0130;
						}
						break;
					}
					break;
					IL_00CD:
					if (!base.Dictionary.ᜆ(PdfNamedAction.b("쎌\uea8e\ue990\ue792", num)))
					{
						return pdfBookmark;
					}
					num3 = 4;
				}
			}
			IL_00B3:
			return pdfBookmark;
			IL_0130:
			if (false)
			{
			}
			return pdfBookmark;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0004A28C File Offset: 0x0004928C
		private PdfBookmark ᜁ()
		{
			int num = 18;
			PdfBookmark pdfBookmark;
			for (;;)
			{
				pdfBookmark = null;
				int num2 = this.List.IndexOf(this);
				num2--;
				int num3 = 4;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_00A1;
					case 1:
						pdfBookmark = this.List[num2] as PdfBookmark;
						num3 = 2;
						continue;
					case 2:
						goto IL_0112;
					case 3:
						if (base.Dictionary.ᜆ(PdfNamedAction.b("삏\ue091\uf193\ue095", num)))
						{
							num3 = 5;
							continue;
						}
						goto IL_0114;
					case 4:
						if (num2 >= 0)
						{
							num3 = 1;
							continue;
						}
						num3 = 3;
						continue;
					case 5:
					{
						spr\u1C3E spr_u1C3E = base.CrossTable.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("삏\ue091\uf193\ue095", num))) as spr\u1C3E;
						pdfBookmark = new PdfBookmarkWidget(spr_u1C3E, base.CrossTable);
						num3 = 0;
						continue;
					}
					}
					break;
				}
			}
			IL_00A1:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0112:
				break;
			default:
				if (false)
				{
				}
				break;
			}
			IL_0114:
			if (true)
			{
			}
			return pdfBookmark;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0004A3B8 File Offset: 0x000493B8
		private void ᜀ(PdfRGBColor A_0)
		{
			int num = 17;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			float[] array = new float[] { A_0.Red, A_0.Green, A_0.Blue };
			spr\u2077 spr_u = new spr\u2077(array);
			base.Dictionary.ᜁ(PdfNamedAction.b("첎", num), spr_u);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0004A444 File Offset: 0x00049444
		private void ᜀ(PdfTextStyle A_0)
		{
			int num = 4;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			int num2 = (int)this.ᜃ();
			num2 |= (int)A_0;
			base.Dictionary.ᜀ(PdfNamedAction.b("쒁", num), num2);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0004A4B0 File Offset: 0x000494B0
		private PdfDestination ᜀ()
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				int num2 = 88;
				for (;;)
				{
					float num3;
					spr\u2017 spr_u;
					float num4;
					spr\u23E2 spr_u23E;
					spr\u1736 spr_u2;
					float num5;
					float num6;
					float num7;
					PdfPageBase pdfPageBase;
					spr\u2077 spr_u3;
					spr\u2586 spr_u5;
					spr\u2017 spr_u6;
					spr\u2077 spr_u4;
					PdfPageBase pdfPageBase2;
					sprᡧ sprᡧ2;
					float num8;
					float num9;
					switch (num2)
					{
					case 0:
						num3 = 0f;
						goto IL_0E02;
					case 1:
					{
						spr\u22BC spr_u22BC;
						if (spr_u22BC == null)
						{
							num2 = 62;
							continue;
						}
						goto IL_0F7B;
					}
					case 2:
						if (base.Destination == null)
						{
							num2 = 59;
							continue;
						}
						goto IL_08DC;
					case 3:
						if (spr_u.ᜅ() == PdfNamedAction.b("♽\ud97f\ud881", num))
						{
							num2 = 117;
							continue;
						}
						num2 = 99;
						continue;
					case 4:
					{
						spr\u22BC spr_u22BC2;
						num4 = spr_u22BC2.ᜂ();
						goto IL_04D0;
					}
					case 5:
						goto IL_09CD;
					case 6:
						if (spr_u23E is spr\u1736)
						{
							num2 = 36;
							continue;
						}
						goto IL_0EF1;
					case 7:
					{
						spr\u22BC spr_u22BC2;
						if (spr_u22BC2 != null)
						{
							num2 = 113;
							continue;
						}
						goto IL_046F;
					}
					case 8:
						goto IL_0960;
					case 9:
						if (spr\u1736.ᜁ(spr_u2, null))
						{
							num2 = 17;
							continue;
						}
						goto IL_0C21;
					case 10:
					{
						sprᡧ sprᡧ;
						if (sprᡧ != null)
						{
							num2 = 74;
							continue;
						}
						goto IL_0530;
					}
					case 11:
						num2 = 13;
						continue;
					case 12:
					{
						SizeF size;
						spr\u22BC spr_u22BC3;
						num5 = size.Height - spr_u22BC3.ᜂ();
						goto IL_0D4F;
					}
					case 13:
					{
						spr\u22BC spr_u22BC4;
						if (spr_u22BC4 != null)
						{
							num2 = 82;
							continue;
						}
						num2 = 15;
						continue;
					}
					case 14:
						goto IL_02F1;
					case 15:
						num6 = 0f;
						goto IL_0854;
					case 16:
					{
						spr\u22BC spr_u22BC5;
						num7 = spr_u22BC5.ᜂ();
						goto IL_0AF2;
					}
					case 17:
						num2 = 57;
						continue;
					case 18:
						base.Destination = new PdfDestination(pdfPageBase);
						base.Destination.Mode = PdfDestinationMode.FitToPage;
						num2 = 48;
						continue;
					case 19:
					{
						spr\u22BC spr_u22BC6 = spr_u3.ᜂ(2) as spr\u22BC;
						spr\u22BC spr_u22BC7 = spr_u3.ᜂ(3) as spr\u22BC;
						spr\u22BC spr_u22BC8 = spr_u3.ᜂ(4) as spr\u22BC;
						num2 = 77;
						continue;
					}
					case 20:
						goto IL_02F6;
					case 21:
					{
						spr\u22BC spr_u22BC5;
						if (spr_u22BC5 != null)
						{
							num2 = 102;
							continue;
						}
						num2 = 65;
						continue;
					}
					case 22:
						goto IL_0B5C;
					case 23:
						goto IL_050C;
					case 24:
						goto IL_0C21;
					case 25:
						base.Destination = new PdfDestination(pdfPageBase);
						base.Destination.Mode = PdfDestinationMode.FitToPage;
						num2 = 8;
						continue;
					case 26:
						num2 = 4;
						continue;
					case 27:
						spr_u4 = spr_u5.ᜀ(spr_u6);
						num2 = 23;
						continue;
					case 28:
					{
						spr\u1736 spr_u7 = spr_u4.ᜂ(0) as spr\u1736;
						pdfPageBase2 = null;
						num2 = 121;
						continue;
					}
					case 29:
						num4 = 0f;
						goto IL_04D0;
					case 30:
					{
						SizeF size = pdfPageBase2.Size;
						num2 = 12;
						continue;
					}
					case 31:
						num2 = 2;
						continue;
					case 32:
						if (sprᡧ2 != null)
						{
							num2 = 38;
							continue;
						}
						goto IL_050C;
					case 33:
						goto IL_0343;
					case 34:
					{
						spr\u22BC spr_u22BC4;
						SizeF size2;
						num6 = size2.Height - spr_u22BC4.ᜂ();
						goto IL_0854;
					}
					case 35:
						num8 = 0f;
						goto IL_0BFB;
					case 36:
						spr_u23E = (spr_u23E as spr\u1736).ᜅ();
						num2 = 78;
						continue;
					case 37:
					{
						spr\u22BC spr_u22BC9;
						if (spr_u22BC9 != null)
						{
							num2 = 85;
							continue;
						}
						goto IL_09CD;
					}
					case 38:
						spr_u4 = spr_u5.ᜀ(sprᡧ2);
						num2 = 107;
						continue;
					case 39:
					{
						spr\u22BC spr_u22BC5 = spr_u3.ᜂ(2) as spr\u22BC;
						spr\u22BC spr_u22BC10 = spr_u3.ᜂ(3) as spr\u22BC;
						spr\u22BC spr_u22BC = spr_u3.ᜂ(4) as spr\u22BC;
						num2 = 56;
						continue;
					}
					case 40:
					{
						spr\u22BC spr_u22BC7;
						SizeF size3;
						num9 = size3.Height - spr_u22BC7.ᜂ();
						goto IL_0C4B;
					}
					case 41:
					{
						spr\u22BC spr_u22BC;
						if (spr_u22BC != null)
						{
							num2 = 61;
							continue;
						}
						goto IL_07BE;
					}
					case 42:
					{
						spr\u22BC spr_u22BC10;
						if (spr_u22BC10 != null)
						{
							num2 = 119;
							continue;
						}
						goto IL_0AD5;
					}
					case 43:
					{
						spr\u22BC spr_u22BC5;
						if (spr_u22BC5 != null)
						{
							num2 = 100;
							continue;
						}
						goto IL_0AD5;
					}
					case 44:
						goto IL_07BE;
					case 45:
						if (spr_u.ᜅ() == PdfNamedAction.b("㡽\ue97f\uf681욃캅", num))
						{
							num2 = 111;
							continue;
						}
						num2 = 3;
						continue;
					case 46:
					{
						spr\u22BC spr_u22BC9;
						if (spr_u22BC9 == null)
						{
							num2 = 91;
							continue;
						}
						goto IL_0F7B;
					}
					case 47:
						if (base.Destination != null)
						{
							goto IL_0F7B;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0E6E;
						default:
							if (false)
							{
							}
							num2 = 96;
							continue;
						}
						break;
					case 48:
						goto IL_0C21;
					case 49:
					{
						spr\u1736 spr_u7;
						spr\u1C3E spr_u1C3E = base.CrossTable.ᜄ(spr_u7) as spr\u1C3E;
						pdfPageBase2 = (base.CrossTable.ᜍ() as spr\u2586).Pages.ᜄ(spr_u1C3E);
						num2 = 33;
						continue;
					}
					case 50:
						num2 = 70;
						continue;
					case 51:
						num2 = 93;
						continue;
					case 52:
					{
						spr\u2017 spr_u8;
						if (spr\u2017.ᜀ(spr_u8, null))
						{
							num2 = 60;
							continue;
						}
						num2 = 110;
						continue;
					}
					case 53:
						goto IL_0530;
					case 54:
					{
						spr\u2017 spr_u8;
						if (spr_u8.ᜅ() == PdfNamedAction.b("♽\ud97f\ud881", num))
						{
							num2 = 39;
							continue;
						}
						goto IL_0F7B;
					}
					case 55:
						num2 = 101;
						continue;
					case 56:
					{
						spr\u22BC spr_u22BC10;
						if (spr_u22BC10 != null)
						{
							num2 = 89;
							continue;
						}
						num2 = 35;
						continue;
					}
					case 57:
						if (spr_u3.ᜂ(0) is spr\u22BC)
						{
							num2 = 104;
							continue;
						}
						goto IL_0C21;
					case 58:
					{
						spr\u2017 spr_u9;
						if (spr\u2017.ᜀ(spr_u9, null))
						{
							num2 = 81;
							continue;
						}
						num2 = 10;
						continue;
					}
					case 59:
					{
						spr\u23E2 spr_u23E2 = base.CrossTable.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("㩽\ue57f\uf181\uf083", num)));
						spr_u3 = spr_u23E2 as spr\u2077;
						spr\u2017 spr_u9 = spr_u23E2 as spr\u2017;
						sprᡧ sprᡧ = spr_u23E2 as sprᡧ;
						spr\u2586 spr_u10 = base.CrossTable.ᜍ() as spr\u2586;
						num2 = 98;
						continue;
					}
					case 60:
						num2 = 54;
						continue;
					case 61:
					{
						spr\u22BC spr_u22BC;
						base.Destination.Zoom = spr_u22BC.ᜂ();
						num2 = 44;
						continue;
					}
					case 62:
						goto IL_0AD5;
					case 63:
						goto IL_0AB1;
					case 64:
						if (spr\u2017.ᜀ(spr_u6, null))
						{
							num2 = 27;
							continue;
						}
						num2 = 32;
						continue;
					case 65:
						num7 = 0f;
						goto IL_0AF2;
					case 66:
					{
						spr\u22BC spr_u22BC10;
						SizeF size4;
						num8 = size4.Height - spr_u22BC10.ᜂ();
						goto IL_0BFB;
					}
					case 67:
						num2 = 47;
						continue;
					case 68:
						base.Destination.ᜀ(false);
						num2 = 22;
						continue;
					case 69:
						num9 = 0f;
						goto IL_0C4B;
					case 70:
					{
						spr\u22BC spr_u22BC7;
						if (spr_u22BC7 != null)
						{
							num2 = 55;
							continue;
						}
						goto IL_02F6;
					}
					case 71:
					{
						spr\u22BC spr_u22BC2;
						if (spr_u22BC2 != null)
						{
							num2 = 26;
							continue;
						}
						num2 = 29;
						continue;
					}
					case 72:
						if (spr_u5 != null)
						{
							num2 = 105;
							continue;
						}
						goto IL_050C;
					case 73:
						goto IL_0487;
					case 74:
					{
						sprᡧ sprᡧ;
						spr\u2586 spr_u10;
						spr_u3 = spr_u10.ᜀ(sprᡧ);
						num2 = 53;
						continue;
					}
					case 75:
					{
						SizeF size3 = pdfPageBase.Size;
						num2 = 40;
						continue;
					}
					case 76:
						goto IL_0AED;
					case 77:
					{
						spr\u22BC spr_u22BC7;
						if (spr_u22BC7 != null)
						{
							num2 = 75;
							continue;
						}
						num2 = 69;
						continue;
					}
					case 78:
						goto IL_0EF1;
					case 79:
						if (spr\u1736.ᜀ(spr_u2, null))
						{
							num2 = 84;
							continue;
						}
						goto IL_0F7B;
					case 80:
						num2 = 46;
						continue;
					case 81:
					{
						spr\u2017 spr_u9;
						spr\u2586 spr_u10;
						spr_u3 = spr_u10.ᜀ(spr_u9);
						num2 = 86;
						continue;
					}
					case 82:
					{
						SizeF size2 = pdfPageBase2.Size;
						num2 = 34;
						continue;
					}
					case 83:
					{
						spr\u22BC spr_u22BC8;
						base.Destination.Zoom = spr_u22BC8.ᜂ();
						num2 = 63;
						continue;
					}
					case 84:
					{
						spr\u1C3E spr_u1C3E2 = base.CrossTable.ᜄ(spr_u2) as spr\u1C3E;
						pdfPageBase = (base.CrossTable.ᜍ() as spr\u2586).Pages.ᜄ(spr_u1C3E2);
						spr\u2017 spr_u8 = spr_u3.ᜂ(1) as spr\u2017;
						num2 = 52;
						continue;
					}
					case 85:
					{
						spr\u22BC spr_u22BC9;
						base.Destination.Zoom = spr_u22BC9.ᜂ();
						num2 = 5;
						continue;
					}
					case 86:
						goto IL_0530;
					case 87:
					{
						spr\u22BC spr_u22BC3;
						if (spr_u22BC3 == null)
						{
							num2 = 68;
							continue;
						}
						goto IL_0F7B;
					}
					case 89:
					{
						SizeF size4 = pdfPageBase.Size;
						num2 = 66;
						continue;
					}
					case 90:
						if (pdfPageBase != null)
						{
							num2 = 18;
							continue;
						}
						goto IL_0C21;
					case 91:
						goto IL_046F;
					case 92:
						base.Destination = new PdfDestination(pdfPageBase2);
						base.Destination.Mode = PdfDestinationMode.FitToPage;
						num2 = 14;
						continue;
					case 93:
					{
						spr\u22BC spr_u22BC6;
						num3 = spr_u22BC6.ᜂ();
						goto IL_0E02;
					}
					case 94:
					{
						spr\u2017 spr_u11;
						if (spr_u11.ᜅ() == PdfNamedAction.b("♽\ud97f\ud881", num))
						{
							num2 = 19;
							continue;
						}
						goto IL_0C21;
					}
					case 95:
					{
						spr\u22BC spr_u22BC8;
						if (spr_u22BC8 != null)
						{
							num2 = 83;
							continue;
						}
						goto IL_0AB1;
					}
					case 96:
					{
						spr_u23E = base.CrossTable.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("㽽", num)));
						spr\u1C3E spr_u1C3E3 = spr_u23E as spr\u1C3E;
						spr_u23E = spr_u1C3E3.ᜈ(PdfNamedAction.b("㩽", num));
						num2 = 6;
						continue;
					}
					case 97:
						if (base.Dictionary.ᜆ(PdfNamedAction.b("㽽", num)))
						{
							num2 = 67;
							continue;
						}
						goto IL_0F7B;
					case 98:
					{
						spr\u2586 spr_u10;
						if (spr_u10 != null)
						{
							num2 = 116;
							continue;
						}
						goto IL_0530;
					}
					case 99:
						goto IL_0E6E;
					case 100:
						num2 = 42;
						continue;
					case 101:
					{
						spr\u22BC spr_u22BC8;
						if (spr_u22BC8 == null)
						{
							num2 = 20;
							continue;
						}
						goto IL_0C21;
					}
					case 102:
						num2 = 16;
						continue;
					case 103:
					{
						spr\u22BC spr_u22BC6;
						if (spr_u22BC6 != null)
						{
							num2 = 51;
							continue;
						}
						num2 = 0;
						continue;
					}
					case 104:
					{
						spr\u22BC spr_u22BC11 = spr_u3.ᜂ(0) as spr\u22BC;
						pdfPageBase = (base.CrossTable.ᜍ() as spr\u2586).Pages[spr_u22BC11.ᜀ()];
						spr\u2017 spr_u11 = spr_u3.ᜂ(1) as spr\u2017;
						num2 = 108;
						continue;
					}
					case 105:
						num2 = 64;
						continue;
					case 106:
						if (spr_u4 != null)
						{
							num2 = 28;
							continue;
						}
						goto IL_0F7B;
					case 107:
						goto IL_050C;
					case 108:
					{
						spr\u2017 spr_u11;
						if (spr\u2017.ᜀ(spr_u11, null))
						{
							num2 = 112;
							continue;
						}
						num2 = 90;
						continue;
					}
					case 109:
						num5 = 0f;
						goto IL_0D4F;
					case 110:
						if (pdfPageBase != null)
						{
							num2 = 25;
							continue;
						}
						goto IL_0F7B;
					case 111:
					{
						spr\u22BC spr_u22BC3 = spr_u4.ᜂ(2) as spr\u22BC;
						num2 = 115;
						continue;
					}
					case 112:
						num2 = 94;
						continue;
					case 113:
						num2 = 118;
						continue;
					case 114:
						if (pdfPageBase2 != null)
						{
							num2 = 11;
							continue;
						}
						goto IL_0F7B;
					case 115:
					{
						spr\u22BC spr_u22BC3;
						if (spr_u22BC3 != null)
						{
							num2 = 30;
							continue;
						}
						num2 = 109;
						continue;
					}
					case 116:
						num2 = 58;
						continue;
					case 117:
					{
						spr\u22BC spr_u22BC2 = spr_u4.ᜂ(2) as spr\u22BC;
						spr\u22BC spr_u22BC4 = spr_u4.ᜂ(3) as spr\u22BC;
						spr\u22BC spr_u22BC9 = spr_u4.ᜂ(4) as spr\u22BC;
						num2 = 114;
						continue;
					}
					case 118:
					{
						spr\u22BC spr_u22BC4;
						if (spr_u22BC4 != null)
						{
							num2 = 80;
							continue;
						}
						goto IL_046F;
					}
					case 119:
						num2 = 1;
						continue;
					case 120:
					{
						spr\u22BC spr_u22BC6;
						if (spr_u22BC6 != null)
						{
							num2 = 50;
							continue;
						}
						goto IL_02F6;
					}
					case 121:
					{
						spr\u1736 spr_u7;
						if (spr\u1736.ᜀ(spr_u7, null))
						{
							num2 = 49;
							continue;
						}
						goto IL_0343;
					}
					}
					if (base.Dictionary.ᜆ(PdfNamedAction.b("㩽\ue57f\uf181\uf083", num)))
					{
						num2 = 31;
						continue;
					}
					goto IL_08DC;
					IL_02F6:
					base.Destination.ᜀ(false);
					num2 = 24;
					continue;
					IL_0343:
					spr_u = spr_u4.ᜂ(1) as spr\u2017;
					num2 = 45;
					continue;
					IL_046F:
					base.Destination.ᜀ(false);
					num2 = 73;
					continue;
					IL_04D0:
					float num10 = num4;
					float num11;
					base.Destination = new PdfDestination(pdfPageBase2, new PointF(num10, num11));
					num2 = 37;
					continue;
					IL_050C:
					num2 = 106;
					continue;
					IL_0530:
					spr_u2 = spr_u3.ᜂ(0) as spr\u1736;
					pdfPageBase = null;
					num2 = 9;
					continue;
					IL_07BE:
					num2 = 43;
					continue;
					IL_0854:
					num11 = num6;
					num2 = 71;
					continue;
					IL_08DC:
					num2 = 97;
					continue;
					IL_09CD:
					num2 = 7;
					continue;
					IL_0AB1:
					num2 = 120;
					continue;
					IL_0AD5:
					base.Destination.ᜀ(false);
					num2 = 76;
					continue;
					IL_0AF2:
					float num12 = num7;
					float num13;
					base.Destination = new PdfDestination(pdfPageBase, new PointF(num12, num13));
					num2 = 41;
					continue;
					IL_0BFB:
					num13 = num8;
					num2 = 21;
					continue;
					IL_0C21:
					num2 = 79;
					continue;
					IL_0C4B:
					float num14 = num9;
					num2 = 103;
					continue;
					IL_0D4F:
					float num15 = num5;
					base.Destination = new PdfDestination(pdfPageBase2, new PointF(0f, num15));
					if (true)
					{
					}
					num2 = 87;
					continue;
					IL_0E02:
					float num16 = num3;
					base.Destination = new PdfDestination(pdfPageBase, new PointF(num16, num14));
					num2 = 95;
					continue;
					IL_0E6E:
					if (pdfPageBase2 != null)
					{
						num2 = 92;
						continue;
					}
					break;
					IL_0EF1:
					spr_u4 = spr_u23E as spr\u2077;
					spr_u6 = spr_u23E as spr\u2017;
					sprᡧ2 = spr_u23E as sprᡧ;
					spr_u5 = base.CrossTable.ᜍ() as spr\u2586;
					num2 = 72;
				}
				IL_02F1:
				IL_0487:
				IL_0960:
				IL_0AED:
				IL_0B5C:
				IL_0F7B:
				return base.Destination;
			}
			}
		}
	}
}
