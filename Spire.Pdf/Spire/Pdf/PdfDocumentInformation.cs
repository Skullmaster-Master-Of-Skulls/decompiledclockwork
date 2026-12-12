using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Xmp;

namespace Spire.Pdf
{
	/// <summary>
	/// A class containing the information about the document.
	/// </summary>
	// Token: 0x02000DE8 RID: 3560
	public class PdfDocumentInformation : sprℓ
	{
		// Token: 0x06006907 RID: 26887 RVA: 0x0054E59C File Offset: 0x0054D59C
		internal PdfDocumentInformation(spr\u21D8 A_0)
		{
			int num = 11;
			this.ᜈ = DateTime.Now;
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uea88\uea8a歷\uee8e\ufd90ﲒ\uf294", num));
			}
			this.ᜊ = new spr\u1C3E();
			if (PdfNewDocument.ᜉ != PdfConformanceLevel.Pdf_A1B)
			{
				this.ᜊ.ᜀ(PdfNamedAction.b("쪈力\ue88c\uee8e\ue590朗杖練\udd98漢\ue99c爵", num), this.ᜈ);
			}
			this.ᜁ = A_0;
		}

		// Token: 0x06006908 RID: 26888 RVA: 0x0054E61C File Offset: 0x0054D61C
		internal PdfDocumentInformation(spr\u1C3E A_0, spr\u21D8 A_1)
		{
			int num = 19;
			this.ᜈ = DateTime.Now;
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf590朗\uf694\ue396\uf098\uf49a\uf39cﺞ펠\udaa2", num));
			}
			if (A_1 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf290\uf292\ue194\uf696\uf598\uf49a煮", num));
			}
			this.ᜊ = A_0;
			this.ᜁ = A_1;
		}

		/// <summary>
		/// Gets or sets the creation date.
		/// </summary>
		/// <value>The creation date.</value>
		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06006909 RID: 26889 RVA: 0x0054E684 File Offset: 0x0054D684
		// (set) Token: 0x0600690A RID: 26890 RVA: 0x0054E714 File Offset: 0x0054D714
		public DateTime CreationDate
		{
			get
			{
				int num = 18;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (true)
					{
					}
					if (false)
					{
					}
					sprᡧ sprᡧ = this.ᜊ.ᜈ(PdfNamedAction.b("펏\ue091\uf193\uf795\uec97\uf399\uf39b\uf09d\ue49f쎡킣쎥", num)) as sprᡧ;
					if (sprᡧ != null)
					{
						this.ᜈ = this.ᜊ.ᜀ(sprᡧ);
						return this.ᜈ;
					}
					break;
				}
				}
				return this.ᜈ = DateTime.Now;
			}
			set
			{
				int num = 18;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0061:
					num2 = 1;
					break;
				default:
					if (false)
					{
					}
					num2 = 0;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_002D;
					case 1:
						this.ᜈ = value;
						this.ᜊ.ᜀ(PdfNamedAction.b("펏\ue091\uf193\uf795\uec97\uf399\uf39b\uf09d\ue49f쎡킣쎥", num), this.ᜈ);
						num2 = 2;
						continue;
					case 2:
						return;
					}
					goto IL_0053;
				}
				IL_002D:
				if (true)
				{
				}
				IL_0053:
				if (this.ᜈ != value)
				{
					goto IL_0061;
				}
			}
		}

		/// <summary>
		/// Gets or sets the modification date.
		/// </summary>
		/// <value>The modification date.</value>
		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x0600690B RID: 26891 RVA: 0x0054E7BC File Offset: 0x0054D7BC
		// (set) Token: 0x0600690C RID: 26892 RVA: 0x0054E84C File Offset: 0x0054D84C
		public DateTime ModificationDate
		{
			get
			{
				int num = 2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					sprᡧ sprᡧ = this.ᜊ.ᜈ(PdfNamedAction.b("쵿\ued81\ue083슅\ue987ﺉ\ue98b", num)) as sprᡧ;
					if (sprᡧ != null)
					{
						this.ᜉ = this.ᜊ.ᜀ(sprᡧ);
						return this.ᜉ;
					}
					break;
				}
				}
				if (true)
				{
				}
				return this.ᜈ = DateTime.Now;
			}
			set
			{
				int num = 1;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0059:
					num2 = 0;
					break;
				default:
					if (false)
					{
					}
					num2 = 2;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜉ = value;
						this.ᜊ.ᜀ(PdfNamedAction.b("㉾\uee80\ue782솄\ue686ﶈ\uee8a", num), this.ᜉ);
						if (true)
						{
						}
						num2 = 1;
						continue;
					case 1:
						return;
					}
					break;
				}
				if (this.ᜉ != value)
				{
					goto IL_0059;
				}
			}
		}

		/// <summary>
		/// Gets or sets the title.
		/// </summary>
		/// <value>The title.</value>
		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x0600690D RID: 26893 RVA: 0x0054E8F4 File Offset: 0x0054D8F4
		// (set) Token: 0x0600690E RID: 26894 RVA: 0x0054E980 File Offset: 0x0054D980
		public string Title
		{
			get
			{
				int num = 2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					sprᡧ sprᡧ = this.ᜊ.ᜈ(PdfNamedAction.b("푿\ueb81\uf083\uea85\ued87", num)) as sprᡧ;
					if (sprᡧ != null)
					{
						this.ᜃ = sprᡧ.ᜋ();
						return this.ᜃ;
					}
					break;
				}
				}
				if (true)
				{
				}
				return this.ᜃ = string.Empty;
			}
			set
			{
				int num = 16;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0061:
					num2 = 1;
					break;
				default:
					if (false)
					{
					}
					num2 = 2;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						this.ᜃ = value;
						this.ᜊ.ᜂ(PdfNamedAction.b("\uda8d憐\ue691\uf893\uf395", num), this.ᜃ);
						num2 = 0;
						continue;
					case 2:
						goto IL_002D;
					}
					goto IL_0053;
				}
				IL_002D:
				if (true)
				{
				}
				IL_0053:
				if (this.ᜃ != value)
				{
					goto IL_0061;
				}
			}
		}

		/// <summary>
		/// Gets or sets the author.
		/// </summary>
		/// <value>The author of the document.</value>
		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x0600690F RID: 26895 RVA: 0x0054EA28 File Offset: 0x0054DA28
		// (set) Token: 0x06006910 RID: 26896 RVA: 0x0054EAB4 File Offset: 0x0054DAB4
		public string Author
		{
			get
			{
				int num = 2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (true)
					{
					}
					if (false)
					{
					}
					sprᡧ sprᡧ = this.ᜊ.ᜈ(PdfNamedAction.b("셿\uf781\uf083\uee85\ue787\uf889", num)) as sprᡧ;
					if (sprᡧ != null)
					{
						this.ᜂ = sprᡧ.ᜋ();
						return this.ᜂ;
					}
					break;
				}
				}
				return this.ᜂ = string.Empty;
			}
			set
			{
				int num = 16;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0059:
					if (true)
					{
					}
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					num2 = 0;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 1:
						return;
					case 2:
						this.ᜂ = value;
						this.ᜊ.ᜂ(PdfNamedAction.b("쾍\ue58f\ue691ﲓ秊\uea97", num), this.ᜂ);
						num2 = 1;
						continue;
					}
					break;
				}
				if (this.ᜂ != value)
				{
					goto IL_0059;
				}
			}
		}

		/// <summary>
		/// Gets or sets the subject.
		/// </summary>
		/// <value>The subject.</value>
		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06006911 RID: 26897 RVA: 0x0054EB5C File Offset: 0x0054DB5C
		// (set) Token: 0x06006912 RID: 26898 RVA: 0x0054EBE8 File Offset: 0x0054DBE8
		public string Subject
		{
			get
			{
				int num = 5;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (true)
					{
					}
					if (false)
					{
					}
					sprᡧ sprᡧ = this.ᜊ.ᜈ(PdfNamedAction.b("킂\uf084\ue586\ue388\uee8a\uee8cﮎ", num)) as sprᡧ;
					if (sprᡧ != null)
					{
						this.ᜄ = sprᡧ.ᜋ();
						return this.ᜄ;
					}
					break;
				}
				}
				return this.ᜄ = string.Empty;
			}
			set
			{
				int num = 14;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0059:
					num2 = 0;
					break;
				default:
					if (false)
					{
					}
					num2 = 1;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜄ = value;
						this.ᜊ.ᜂ(PdfNamedAction.b("\udf8bﮍ\uf28f\uf891\uf193\uf595\uec97", num), this.ᜄ);
						if (true)
						{
						}
						num2 = 2;
						continue;
					case 2:
						return;
					}
					break;
				}
				if (this.ᜄ != value)
				{
					goto IL_0059;
				}
			}
		}

		/// <summary>
		/// Gets or sets the keywords.
		/// </summary>
		/// <value>The keywords.</value>
		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06006913 RID: 26899 RVA: 0x0054EC90 File Offset: 0x0054DC90
		// (set) Token: 0x06006914 RID: 26900 RVA: 0x0054ED1C File Offset: 0x0054DD1C
		public string Keywords
		{
			get
			{
				int num = 7;
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					sprᡧ sprᡧ = this.ᜊ.ᜈ(PdfNamedAction.b("캄\ue286\uf088ﲊ\ue28cﶎ\uf590\ue092", num)) as sprᡧ;
					if (sprᡧ != null)
					{
						this.ᜅ = sprᡧ.ᜋ();
						return this.ᜅ;
					}
					break;
				}
				}
				return this.ᜅ = string.Empty;
			}
			set
			{
				int num = 8;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0061:
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					num2 = 0;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_002D;
					case 1:
						return;
					case 2:
						this.ᜅ = value;
						this.ᜊ.ᜂ(PdfNamedAction.b("춅\ued87\uf389ﮋ\ue18d\ue28f\uf691\ue793", num), this.ᜅ);
						num2 = 1;
						continue;
					}
					goto IL_0053;
				}
				IL_002D:
				if (true)
				{
				}
				IL_0053:
				if (value != this.ᜅ)
				{
					goto IL_0061;
				}
			}
		}

		/// <summary>
		/// Gets or sets the creator.
		/// </summary>
		/// <value>The creator.</value>
		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06006915 RID: 26901 RVA: 0x0054EDC4 File Offset: 0x0054DDC4
		// (set) Token: 0x06006916 RID: 26902 RVA: 0x0054EE50 File Offset: 0x0054DE50
		public string Creator
		{
			get
			{
				int num = 7;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (true)
					{
					}
					if (false)
					{
					}
					sprᡧ sprᡧ = this.ᜊ.ᜈ(PdfNamedAction.b("욄\uf586\uec88\uea8a歷\ue08e\ue390", num)) as sprᡧ;
					if (sprᡧ != null)
					{
						this.ᜆ = sprᡧ.ᜋ();
						return this.ᜆ;
					}
					break;
				}
				}
				return this.ᜆ = string.Empty;
			}
			set
			{
				int num = 8;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0061:
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					num2 = 0;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_002D;
					case 1:
						return;
					case 2:
						this.ᜆ = value;
						this.ᜊ.ᜂ(PdfNamedAction.b("얅慎\uef89\ued8b揄ﾏ\ue091", num), this.ᜆ);
						num2 = 1;
						continue;
					}
					goto IL_0053;
				}
				IL_002D:
				if (true)
				{
				}
				IL_0053:
				if (this.ᜆ != value)
				{
					goto IL_0061;
				}
			}
		}

		/// <summary>
		/// If the document was converted to PDF from another format,
		/// the name of the application (for example, Acrobat Distiller)
		/// that converted it to PDF.
		/// </summary>
		/// <value>The producer of the document.</value>
		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06006917 RID: 26903 RVA: 0x0054EEF8 File Offset: 0x0054DEF8
		// (set) Token: 0x06006918 RID: 26904 RVA: 0x0054EF84 File Offset: 0x0054DF84
		public string Producer
		{
			get
			{
				int num = 9;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					if (true)
					{
					}
					sprᡧ sprᡧ = this.ᜊ.ᜈ(PdfNamedAction.b("힆ﮈ\ue48a\ue98c搜\uf290\uf692\ue794", num)) as sprᡧ;
					if (sprᡧ != null)
					{
						this.ᜇ = sprᡧ.ᜋ();
						return this.ᜇ;
					}
					break;
				}
				}
				return this.ᜇ = string.Empty;
			}
			set
			{
				int num = 10;
				if (true)
				{
				}
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0061:
					num2 = 0;
					break;
				default:
					if (false)
					{
					}
					num2 = 1;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜇ = value;
						this.ᜊ.ᜂ(PdfNamedAction.b("\ud887\uf889\ue38b\uea8d\ue58f\uf191\uf193\ue495", num), this.ᜇ);
						num2 = 2;
						continue;
					case 2:
						return;
					}
					break;
				}
				if (this.ᜇ != value)
				{
					goto IL_0061;
				}
			}
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06006919 RID: 26905 RVA: 0x0054F02C File Offset: 0x0054E02C
		internal XmpMetadata XmpMetadata
		{
			get
			{
				int num = 4;
				int num2 = 5;
				for (;;)
				{
					PdfDocumentInformation pdfDocumentInformation;
					switch (num2)
					{
					case 0:
					{
						PdfDocumentBase pdfDocumentBase;
						if (pdfDocumentBase != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_006E;
					}
					case 1:
					{
						PdfDocumentBase pdfDocumentBase;
						pdfDocumentInformation = pdfDocumentBase.DocumentInformation;
						num2 = 4;
						continue;
					}
					case 2:
						if (this.ᜁ.ᜉ() == null)
						{
							num2 = 3;
							continue;
						}
						this.ᜀ = this.ᜁ.ᜉ();
						num2 = 7;
						continue;
					case 3:
					{
						if (true)
						{
						}
						pdfDocumentInformation = this;
						PdfDocumentBase pdfDocumentBase = this.ᜁ.ᜊ();
						num2 = 0;
						continue;
					}
					case 4:
						goto IL_006E;
					case 6:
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
					case 7:
						goto IL_0103;
					case 8:
						goto IL_00A9;
					}
					IL_003D:
					if (this.ᜀ == null)
					{
						num2 = 6;
						continue;
					}
					break;
					goto IL_003D;
					IL_006E:
					this.ᜀ = new XmpMetadata(pdfDocumentInformation);
					this.ᜁ.ᜁ(PdfNamedAction.b("쾁\ue183\uf285\ue987\uee89\ued8b揄\uf18f", num), new spr\u1736(this.ᜀ));
					num2 = 8;
				}
				IL_00A9:
				IL_0103:
				return this.ᜀ;
			}
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x0600691A RID: 26906 RVA: 0x0054F188 File Offset: 0x0054E188
		internal spr\u1C3E Dictionary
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
				return this.ᜊ;
			}
		}

		// Token: 0x0600691B RID: 26907 RVA: 0x0054F1CC File Offset: 0x0054E1CC
		public XmpMetadata GetMetaData()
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
			return this.XmpMetadata;
		}

		// Token: 0x0600691C RID: 26908 RVA: 0x0054F210 File Offset: 0x0054E210
		internal void ᜀ()
		{
			int num = 15;
			for (;;)
			{
				IL_0009:
				for (;;)
				{
					IL_0041:
					this.Dictionary.ᜀ(PdfNamedAction.b("쪌\udb8e슐첒얔펖\udf98쎚\ude9c\uf09e쾠얢쪤햦쒨쪪쎬첮풰", num), new sprᡧ(PdfNamedAction.b("\udd8c쮎힐벒추몖ꢘ漢Ꞝ궞醠鎢钤", num)));
					this.Dictionary.ᜀ(PdfNamedAction.b("\ud98cﶎ\uf090\ue392\ue594\uf296ﶘ", num), new spr\u2017(PdfNamedAction.b("쮌\uee8e\ufd90\ue092\uf094", num)));
					this.Dictionary.ᜀ(PdfNamedAction.b("쪌\udb8e슐첒얔펖\udf98쎚쮜爵펠킢첤좦잨", num), new sprᡧ(PdfNamedAction.b("\udd8c쮎힐벒추몖ꢘꆚ꾜꾞醠銢", num)));
					this.ModificationDate = DateTime.Now;
					int num2 = 0;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							switch (num2)
							{
							case 0:
								if (this.Title == string.Empty)
								{
									num2 = 1;
									continue;
								}
								return;
							case 1:
								this.Title = PdfNamedAction.b("권", num);
								num2 = 2;
								continue;
							case 2:
								return;
							}
							goto IL_0041;
						}
					}
				}
			}
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x0600691D RID: 26909 RVA: 0x0054F344 File Offset: 0x0054E344
		spr\u23E2 sprℓ.Element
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
				return this.ᜊ;
			}
		}

		// Token: 0x040053BB RID: 21435
		private XmpMetadata ᜀ;

		// Token: 0x040053BC RID: 21436
		private string[] \u2593\u0096\u0098\u0086;

		// Token: 0x040053BD RID: 21437
		private spr\u21D8 ᜁ;

		// Token: 0x040053BE RID: 21438
		private string ᜂ;

		// Token: 0x040053BF RID: 21439
		private string ᜃ;

		// Token: 0x040053C0 RID: 21440
		private string[] \u2609\u00A8\u00A4\u0087;

		// Token: 0x040053C1 RID: 21441
		private string ᜄ;

		// Token: 0x040053C2 RID: 21442
		private string[] \u2609\u008D\u0084\u0094;

		// Token: 0x040053C3 RID: 21443
		private string ᜅ;

		// Token: 0x040053C4 RID: 21444
		private string ᜆ;

		// Token: 0x040053C5 RID: 21445
		private string ᜇ;

		// Token: 0x040053C6 RID: 21446
		private byte \u25D9\u0090\u0083\u00AB;

		// Token: 0x040053C7 RID: 21447
		private DateTime ᜈ;

		// Token: 0x040053C8 RID: 21448
		private DateTime ᜉ;

		// Token: 0x040053C9 RID: 21449
		private spr\u1C3E ᜊ;
	}
}
