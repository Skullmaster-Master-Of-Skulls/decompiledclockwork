using System;
using System.Xml;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Xmp
{
	/// <summary>
	/// Represents XMP metadata of the document.
	/// </summary>
	// Token: 0x0200018A RID: 394
	public class XmpMetadata : sprℓ
	{
		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000B40 RID: 2880 RVA: 0x000C0088 File Offset: 0x000BF088
		internal sprἩ DublinCoreSchema
		{
			get
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_005C:
					this.ᜅ = new sprἩ(this);
					num = 1;
					break;
				default:
					if (false)
					{
					}
					num = 0;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						break;
					case 1:
						goto IL_0070;
					case 2:
						goto IL_005A;
					}
					if (this.ᜅ != null)
					{
						goto IL_0072;
					}
					num = 2;
				}
				IL_005A:
				goto IL_005C;
				IL_0070:
				IL_0072:
				return this.ᜅ;
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000B41 RID: 2881 RVA: 0x000C0110 File Offset: 0x000BF110
		internal sprᦘ PagedTextSchema
		{
			get
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_005C:
					this.ᜆ = new sprᦘ(this);
					num = 0;
					break;
				default:
					if (false)
					{
					}
					num = 1;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0070;
					case 1:
						if (true)
						{
						}
						break;
					case 2:
						goto IL_005A;
					}
					if (this.ᜆ != null)
					{
						goto IL_0072;
					}
					num = 2;
				}
				IL_005A:
				goto IL_005C;
				IL_0070:
				IL_0072:
				return this.ᜆ;
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000B42 RID: 2882 RVA: 0x000C0198 File Offset: 0x000BF198
		internal spr\u23AF BasicJobTicketSchema
		{
			get
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0054:
					this.ᜇ = new spr\u23AF(this);
					if (true)
					{
					}
					num = 0;
					break;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0070;
					case 1:
						goto IL_0052;
					}
					if (this.ᜇ != null)
					{
						goto IL_0072;
					}
					num = 1;
				}
				IL_0052:
				goto IL_0054;
				IL_0070:
				IL_0072:
				return this.ᜇ;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000B43 RID: 2883 RVA: 0x000C0220 File Offset: 0x000BF220
		internal spr\u2421 BasicSchema
		{
			get
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0054:
					this.ᜈ = new spr\u2421(this);
					if (true)
					{
					}
					num = 1;
					break;
				default:
					if (false)
					{
					}
					num = 0;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_0070;
					case 2:
						goto IL_0052;
					}
					if (this.ᜈ != null)
					{
						goto IL_0072;
					}
					num = 2;
				}
				IL_0052:
				goto IL_0054;
				IL_0070:
				IL_0072:
				return this.ᜈ;
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000B44 RID: 2884 RVA: 0x000C02A8 File Offset: 0x000BF2A8
		internal spr\u1AFC RightsManagementSchema
		{
			get
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_005C:
					this.ᜉ = new spr\u1AFC(this);
					num = 0;
					break;
				default:
					if (false)
					{
					}
					num = 1;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0070;
					case 2:
						goto IL_0052;
					}
					if (this.ᜉ != null)
					{
						goto IL_0072;
					}
					num = 2;
				}
				IL_0052:
				if (true)
				{
				}
				goto IL_005C;
				IL_0070:
				IL_0072:
				return this.ᜉ;
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000B45 RID: 2885 RVA: 0x000C0330 File Offset: 0x000BF330
		internal spr\u1FED PDFSchema
		{
			get
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_005C:
					this.ᜊ = new spr\u1FED(this);
					num = 2;
					break;
				default:
					if (false)
					{
					}
					num = 0;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						break;
					case 1:
						goto IL_005A;
					case 2:
						goto IL_0070;
					}
					if (this.ᜊ != null)
					{
						goto IL_0072;
					}
					num = 1;
				}
				IL_005A:
				goto IL_005C;
				IL_0070:
				IL_0072:
				return this.ᜊ;
			}
		}

		/// <summary>
		/// Gets XMP data in XML format.
		/// </summary>
		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000B46 RID: 2886 RVA: 0x000C03B8 File Offset: 0x000BF3B8
		public XmlDocument XmlData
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
				return this.ᜃ;
			}
		}

		/// <summary>
		/// Gets namespace manager of the Xmp metadata.
		/// </summary>
		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000B47 RID: 2887 RVA: 0x000C03FC File Offset: 0x000BF3FC
		public XmlNamespaceManager NamespaceManager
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
				return this.ᜄ;
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x000C0440 File Offset: 0x000BF440
		internal XmlElement Xmpmeta
		{
			get
			{
				int num = 17;
				XmlNode xmlNode = this.XmlData.SelectSingleNode(PdfNamedAction.b("ꂎ\ue990ꦒ\ued94殺\ue998\uf69a\uf89c\ueb9e삠", num), this.NamespaceManager);
				if (xmlNode == null)
				{
					if (true)
					{
					}
				}
				else
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						return xmlNode as XmlElement;
					}
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue18eﺐ\uf792\uf094", num));
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x000C04C4 File Offset: 0x000BF4C4
		internal XmlElement Rdf
		{
			get
			{
				int num = 17;
				XmlNode xmlNode;
				for (;;)
				{
					IL_0041:
					string text = PdfNamedAction.b("ꂎ\ue990ꦒ\ued94殺\ue998\uf69a\uf89c\ueb9e삠貢\ud7a4쎦쾨醪ﾬ\uebae\uf7b0", num);
					int num2 = 1;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0041;
						default:
							if (false)
							{
							}
							switch (num2)
							{
							case 0:
								if (xmlNode == null)
								{
									num2 = 3;
									continue;
								}
								goto IL_00F9;
							case 1:
								if (!this.XmlData.DocumentElement.Prefix.Equals(PdfNamedAction.b("\uf78e", num)))
								{
									num2 = 4;
									continue;
								}
								goto IL_009B;
							case 2:
								goto IL_009B;
							case 3:
								goto IL_00D1;
							case 4:
								if (true)
								{
								}
								text = this.XmlData.DocumentElement.Name;
								num2 = 2;
								continue;
							}
							goto IL_0041;
							IL_009B:
							xmlNode = this.XmlData.SelectSingleNode(text, this.NamespaceManager);
							num2 = 0;
							break;
						}
					}
				}
				IL_00D1:
				throw new ArgumentNullException(PdfNamedAction.b("\ue18eﺐ\uf792\uf094", num));
				IL_00F9:
				return xmlNode as XmlElement;
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06000B4A RID: 2890 RVA: 0x000C05D0 File Offset: 0x000BF5D0
		public XmpMetadata(PdfDocumentInformation documentInfo)
		{
			this.ᜁ(documentInfo);
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="xmp">The XMP.</param>
		// Token: 0x06000B4B RID: 2891 RVA: 0x000C05EC File Offset: 0x000BF5EC
		public XmpMetadata(XmlDocument xmp)
		{
			int num = 12;
			base..ctor();
			if (xmp == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf289\ue18bﺍ\udd8f\uf791\ue093\uf795ﲗﮙ\ue89bﾝ", num));
			}
			this.Load(xmp);
		}

		/// <summary>
		/// Loads XMP from the XML.
		/// </summary>
		/// <param name="xmp">XMP data in XMLDocument.</param>
		/// <remarks>If there was any data in this XMP, it will be replaced by the data from the XML.</remarks>
		// Token: 0x06000B4C RID: 2892 RVA: 0x000C0628 File Offset: 0x000BF628
		public void Load(XmlDocument xmp)
		{
			int num = 15;
			if (true)
			{
			}
			if (xmp != null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					this.ᜀ();
					this.ᜃ = xmp;
					this.ᜄ = new XmlNamespaceManager(this.ᜃ.NameTable);
					this.ᜀ(this.ᜃ.DocumentElement, this.ᜄ);
					return;
				}
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf58c\ue28e\ue190", num));
		}

		/// <summary>
		/// Adds schema to the XMP in XML format.
		/// </summary>
		/// <param name="schema">XMP schema in XML format.</param>
		/// <remarks>If XMP already contains such schema - there will be two equal schemas at the xmp.</remarks>
		// Token: 0x06000B4D RID: 2893 RVA: 0x000C06C0 File Offset: 0x000BF6C0
		public void Add(XmlElement schema)
		{
			int num = 19;
			if (schema != null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					schema = this.XmlData.ImportNode(schema, true) as XmlElement;
					this.ᜀ(schema, this.ᜄ);
					this.Rdf.AppendChild(schema);
					return;
				}
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue290\uf092ﶔ\uf296\uf498漢", num));
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x000C074C File Offset: 0x000BF74C
		private void ᜁ(PdfDocumentInformation A_0)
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
			this.ᜃ = new XmlDocument();
			this.ᜄ = new XmlNamespaceManager(this.XmlData.NameTable);
			this.ᜋ = new sprᩏ();
			this.ᜄ();
			this.ᜃ();
			this.ᜂ();
			this.ᜀ(A_0);
			this.ᜁ();
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x000C07D4 File Offset: 0x000BF7D4
		private void ᜄ()
		{
			int num = 2;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜋ.ᜁ(new sprỨ(this.ᜁ));
			this.ᜋ.ᜃ(new sprỨ(this.ᜀ));
			this.ᜋ.ᜀ(PdfNamedAction.b("푿ﮁ\uf483\ue385", num), new spr\u2017(PdfNamedAction.b("쵿\ue781\uf083\ue785\uec87\ueb89\uf88b\uef8d", num)));
			this.ᜋ.ᜀ(PdfNamedAction.b("퍿\uf781\ue683\uf285\uf187憎\ue98b", num), new spr\u2017(PdfNamedAction.b("\ud87f쾁좃", num)));
			this.ᜋ.ᜀ(false);
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x000C08AC File Offset: 0x000BF8AC
		private void ᜃ()
		{
			int num = 19;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			string text = PdfNamedAction.b("\uf390\uf692\uf294ﺖ\uf798Ꚛ뾜恠莠莢첤쎦钨親窱骮ﲰ莲\uf8b4잶視\udeba햼횾觀맂럄ꋆ髈뇊菌鯎닐꧒뻔듖\ue0d8뿚ￜ", num);
			XmlProcessingInstruction xmlProcessingInstruction = this.XmlData.CreateProcessingInstruction(PdfNamedAction.b("\ue990\ue392\uf494\uf496\uf298ﺚ\ue99c", num), text);
			this.XmlData.AppendChild(xmlProcessingInstruction);
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x000C0928 File Offset: 0x000BF928
		private void ᜂ()
		{
			int num = 6;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			XmlElement xmlElement = this.ᜀ(PdfNamedAction.b("ﲃ", num), PdfNamedAction.b("ﲃ\ueb85\uf887\ue789\ue98b揄\uf18f", num), PdfNamedAction.b("\ue583\ue285\ue787\ue889\ue98b뒍ﺏ\ue191꺓ﮕﶗ\uee99ﶛ", num));
			this.XmlData.AppendChild(xmlElement);
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x000C09AC File Offset: 0x000BF9AC
		private void ᜀ(PdfDocumentInformation A_0)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				XmlElement xmlElement;
				for (;;)
				{
					xmlElement = this.ᜀ(PdfNamedAction.b("\uf683\ue285\uee87", num), PdfNamedAction.b("횃슅캇", num), PdfNamedAction.b("\uec83\uf285ﲇ憎뚋ꆍ뾏\ue591\ue393\ue195뚗\ued99꾛낝쾟킡쎣覥馧鎩閫鞭龯花蚳馵誷袹醻첽꒿꓁\ue9c3뗅뇇\ua4c9룋꿍꣏\uffd1뫓ꗕﯗ", num));
					int num2 = 9;
					for (;;)
					{
						XmlElement xmlElement3;
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_05A4;
							default:
								goto IL_0438;
							}
							break;
						case 1:
							goto IL_0111;
						case 2:
							goto IL_05A4;
						case 3:
						{
							XmlElement xmlElement2 = this.ᜀ(PdfNamedAction.b("\uf483\ue285\uee87", num), PdfNamedAction.b("쾃\ue385\uf187ﶉ\ue38bﲍ\uf48f\ue191", num), PdfNamedAction.b("\uec83\uf285ﲇ憎뚋ꆍ뾏ﲑ\ue793뢕聯ﺙ\uf39bﲝ얟財잣즥얧薩\udcab쪭횯鶱薳颵讷閹", num));
							xmlElement2.InnerText = A_0.Keywords;
							xmlElement3.AppendChild(xmlElement2);
							num2 = 10;
							continue;
						}
						case 4:
							num2 = 11;
							continue;
						case 5:
							if (string.IsNullOrEmpty(A_0.Producer))
							{
								num2 = 4;
								continue;
							}
							goto IL_04F4;
						case 6:
							num2 = 5;
							continue;
						case 7:
							if (!string.IsNullOrEmpty(A_0.Keywords))
							{
								num2 = 3;
								continue;
							}
							goto IL_0470;
						case 8:
							goto IL_04F4;
						case 9:
							if (PdfNewDocument.ᜉ == PdfConformanceLevel.Pdf_A1B)
							{
								num2 = 6;
								continue;
							}
							goto IL_05C5;
						case 10:
							goto IL_0470;
						case 11:
							if (!string.IsNullOrEmpty(A_0.Keywords))
							{
								num2 = 8;
								continue;
							}
							goto IL_016B;
						case 12:
							goto IL_016B;
						case 13:
						{
							XmlElement xmlElement4 = this.ᜀ(PdfNamedAction.b("\uf483\ue285\uee87", num), PdfNamedAction.b("풃\uf485\ue787\uee89曆\ued8d\uf58f\ue091", num), PdfNamedAction.b("\uec83\uf285ﲇ憎뚋ꆍ뾏ﲑ\ue793뢕聯ﺙ\uf39bﲝ얟財잣즥얧薩\udcab쪭횯鶱薳颵讷閹", num));
							xmlElement4.InnerText = A_0.Producer;
							xmlElement3.AppendChild(xmlElement4);
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						}
						break;
						IL_0111:
						num2 = 7;
						continue;
						IL_05A4:
						if (!string.IsNullOrEmpty(A_0.Producer))
						{
							num2 = 13;
							continue;
						}
						goto IL_0111;
						IL_016B:
						XmlElement xmlElement5 = this.ᜀ(PdfNamedAction.b("\uf683\ue285\uee87", num), PdfNamedAction.b("삃\ue385ﮇ\ue989ﺋ\ue78d\ue08f\ue691ﶓ秊\uf697", num), PdfNamedAction.b("\uec83\uf285ﲇ憎뚋ꆍ뾏ﲑ\ue793뢕聯ﺙ\uf39bﲝ얟財잣즥얧薩\udcab쪭횯鶱薳颵讷閹", num));
						XmlAttribute xmlAttribute = this.ᜀ(PdfNamedAction.b("ﲃ\ueb85\ue487\ue489ﾋ", num), PdfNamedAction.b("\ue083\ue585", num), PdfNamedAction.b("\uec83\uf285ﲇ憎뚋ꆍ뾏\ue291\ue193\ue495\uf497뒙\uf39b\uec9d잟趡삣얥螧쾩삫쮭\uddafힱ\udab3습쮷閹趻邽\uf1bf\uedc1", num), PdfNamedAction.b("\uec83\uf285ﲇ憎뚋ꆍ뾏\ue291\ue193\ue495\uf497뒙\uf39b\uec9d잟趡삣얥螧쾩삫쮭\uddafힱ\udab3습쮷閹趻邽\uf1bf\uedc1", num));
						xmlElement5.Attributes.Append(xmlAttribute);
						XmlElement xmlElement6 = this.ᜀ(PdfNamedAction.b("\ue083\ue585", num), PdfNamedAction.b("\ue283\ue985慎\ue789\ued8b揄", num), PdfNamedAction.b("\uec83\uf285ﲇ憎뚋ꆍ뾏\ue291\ue193\ue495\uf497뒙\uf39b\uec9d잟趡삣얥螧쾩삫쮭\uddafힱ\udab3습쮷閹趻邽\uf1bf\uedc1", num));
						xmlElement6.InnerText = PdfNamedAction.b("\ue583\uf685\uf887\ue689\ue58b\ued8d\uf18f\ue691ﶓ秊\uf697떙\uec9b瞧욟", num);
						xmlElement5.AppendChild(xmlElement6);
						this.ᜀ(xmlElement, xmlElement5, PdfNamedAction.b("\uf083\uef85ﲇ\ue689\ue98b", num), A_0.Title, true, XmpArrayType.Alt);
						this.ᜀ(xmlElement, xmlElement5, PdfNamedAction.b("\ue083\ue385ﮇ\ue989ﺋ\ue78d\ue08f\ue691ﶓ秊\uf697", num), A_0.Subject, true, XmpArrayType.Alt);
						this.ᜀ(xmlElement, xmlElement5, PdfNamedAction.b("\uf783\uf385\uea87\ue089\ue98b\ued8d\ue48f", num), A_0.Keywords, false, XmpArrayType.Bag);
						this.ᜀ(xmlElement, xmlElement5, PdfNamedAction.b("\ue783\uf485\ued87\ueb89\uf88b\ue18d\ue28f", num), A_0.Author, false, XmpArrayType.Seq);
						this.NamespaceManager.AddNamespace(PdfNamedAction.b("\uf483\ue285\uee87\ueb89\ue58b\uea8d", num), PdfNamedAction.b("\uec83\uf285ﲇ憎뚋ꆍ뾏\ue591\ue393\ue195뚗ﮙ\uf59b\uf79d춟財쮣풥쾧薩\udcab쪭횯펱鮳\ud8b5쮷閹햻\udabd\uefbf", num));
						XmlElement xmlElement7 = this.ᜀ(PdfNamedAction.b("\uf683\ue285\uee87", num), PdfNamedAction.b("삃\ue385ﮇ\ue989ﺋ\ue78d\ue08f\ue691ﶓ秊\uf697", num), PdfNamedAction.b("\uec83\uf285ﲇ憎뚋ꆍ뾏\ue591\ue393\ue195뚗\ued99꾛낝쾟킡쎣覥馧鎩閫鞭龯花蚳馵誷袹醻첽꒿꓁\ue9c3뗅뇇\ua4c9룋꿍꣏\uffd1뫓ꗕﯗ", num));
						XmlAttribute xmlAttribute2 = this.ᜀ(PdfNamedAction.b("\uf683\ue285\uee87", num), PdfNamedAction.b("\ue583\ue485\ue787ﾉ\uf88b", num), PdfNamedAction.b("\uec83\uf285ﲇ憎뚋ꆍ뾏\ue591\ue393\ue195뚗\ued99꾛낝쾟킡쎣覥馧鎩閫鞭龯花蚳馵誷袹醻첽꒿꓁\ue9c3뗅뇇\ua4c9룋꿍꣏\uffd1뫓ꗕﯗ", num), PdfNamedAction.b("ꒃ", num));
						XmlAttribute xmlAttribute3 = this.ᜀ(PdfNamedAction.b("\uf483\ue285\uee87\ueb89\ue58b\uea8d", num), PdfNamedAction.b("\uf483\ue785慎ﺉ", num), PdfNamedAction.b("\uec83\uf285ﲇ憎뚋ꆍ뾏\ue591\ue393\ue195뚗ﮙ\uf59b\uf79d춟財쮣풥쾧薩\udcab쪭횯펱鮳\ud8b5쮷閹햻\udabd\uefbf", num), PdfNamedAction.b("떃", num));
						XmlAttribute xmlAttribute4 = this.ᜀ(PdfNamedAction.b("\uf483\ue285\uee87\ueb89\ue58b\uea8d", num), PdfNamedAction.b("\ue783\ue985\ue687\uec89\ue38bﲍﶏ\uf391望\uf595ﶗ", num), PdfNamedAction.b("\uec83\uf285ﲇ憎뚋ꆍ뾏\ue591\ue393\ue195뚗ﮙ\uf59b\uf79d춟財쮣풥쾧薩\udcab쪭횯펱鮳\ud8b5쮷閹햻\udabd\uefbf", num), PdfNamedAction.b("욃", num));
						xmlElement7.Attributes.Append(xmlAttribute2);
						xmlElement7.Attributes.Append(xmlAttribute3);
						xmlElement7.Attributes.Append(xmlAttribute4);
						this.Xmpmeta.AppendChild(xmlElement7);
						xmlElement.AppendChild(xmlElement7);
						num2 = 0;
						continue;
						IL_0470:
						this.Xmpmeta.AppendChild(xmlElement3);
						xmlElement.AppendChild(xmlElement3);
						num2 = 12;
						continue;
						IL_04F4:
						this.NamespaceManager.AddNamespace(PdfNamedAction.b("\uf483\ue285\uee87", num), PdfNamedAction.b("\uec83\uf285ﲇ憎뚋ꆍ뾏ﲑ\ue793뢕聯ﺙ\uf39bﲝ얟財잣즥얧薩\udcab쪭횯鶱薳颵讷閹", num));
						xmlElement3 = this.ᜀ(PdfNamedAction.b("\uf683\ue285\uee87", num), PdfNamedAction.b("삃\ue385ﮇ\ue989ﺋ\ue78d\ue08f\ue691ﶓ秊\uf697", num), PdfNamedAction.b("\uec83\uf285ﲇ憎뚋ꆍ뾏ﲑ\ue793뢕聯ﺙ\uf39bﲝ얟財잣즥얧薩\udcab쪭횯鶱薳颵讷閹", num));
						XmlAttribute xmlAttribute5 = this.ᜀ(PdfNamedAction.b("ﲃ\ueb85\ue487\ue489ﾋ", num), PdfNamedAction.b("\uf483\ue285\uee87", num), PdfNamedAction.b("\uec83\uf285ﲇ憎뚋ꆍ뾏ﲑ\ue793뢕聯ﺙ\uf39bﲝ얟財잣즥얧薩\udcab쪭횯鶱薳颵讷閹", num), PdfNamedAction.b("\uec83\uf285ﲇ憎뚋ꆍ뾏ﲑ\ue793뢕聯ﺙ\uf39bﲝ얟財잣즥얧薩\udcab쪭횯鶱薳颵讷閹", num));
						xmlElement3.Attributes.Append(xmlAttribute5);
						num2 = 2;
					}
				}
				IL_0438:
				if (false)
				{
				}
				IL_05C5:
				this.Xmpmeta.AppendChild(xmlElement);
				return;
			}
			}
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x000C0F8C File Offset: 0x000BFF8C
		private void ᜀ(XmlElement A_0, XmlElement A_1, string A_2, string A_3, bool A_4, XmpArrayType A_5)
		{
			int num = 19;
			for (;;)
			{
				switch (0)
				{
				default:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					goto Block_1;
				}
			}
			Block_1:
			if (false)
			{
			}
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_4)
					{
						num2 = 4;
						continue;
					}
					goto IL_01A4;
				case 1:
					goto IL_00DA;
				case 3:
				{
					XmlElement xmlElement = this.ᜀ(PdfNamedAction.b("\uf590\uf092", num), A_2, PdfNamedAction.b("戀\ue792\ue194\ue796ꎘ뒚늜\uef9e풠톢즤覦욨\ud9aa쪬肮햰킲骴튶햸\udeba킼\udabe꿀럂뛄\ue8c6\uf8c8\ue5caﳌ\ue0ce", num));
					XmlElement xmlElement2 = this.ᜀ(PdfNamedAction.b("\ue390\uf792\uf394", num), A_5.ToString(), PdfNamedAction.b("戀\ue792\ue194\ue796ꎘ뒚늜\uef9e풠톢즤覦욨\ud9aa쪬肮햰킲骴튶햸\udeba킼\udabe꿀럂뛄\ue8c6\uf8c8\ue5caﳌ\ue0ce", num));
					XmlElement xmlElement3 = this.ᜀ(PdfNamedAction.b("\ue390\uf792\uf394", num), PdfNamedAction.b("\ufd90朗", num), PdfNamedAction.b("戀\ue792\ue194\ue796ꎘ뒚늜\uef9e풠톢즤覦욨\ud9aa쪬肮햰킲骴튶햸\udeba킼\udabe꿀럂뛄\ue8c6\uf8c8\ue5caﳌ\ue0ce", num));
					xmlElement3.InnerText = A_3;
					xmlElement2.AppendChild(xmlElement3);
					xmlElement.AppendChild(xmlElement2);
					A_1.AppendChild(xmlElement);
					num2 = 0;
					continue;
				}
				case 4:
				{
					XmlAttribute xmlAttribute = this.ᜀ(PdfNamedAction.b("\ue990ﺒ璉", num), PdfNamedAction.b("\ufd90\uf292ﮔ\uf096", num), PdfNamedAction.b("戀\ue792\ue194\ue796ꎘ뒚늜\uef9e풠톢즤覦욨\ud9aa쪬肮햰킲骴튶햸\udeba킼\udabe꿀럂뛄\ue8c6\uf8c8\ue5caﳌ\ue0ce", num), PdfNamedAction.b("\ue990뺒\uf194\uf296ﾘ漢\ue89c\uf39e햠", num));
					XmlElement xmlElement3;
					xmlElement3.Attributes.Append(xmlAttribute);
					num2 = 1;
					continue;
				}
				}
				if (true)
				{
				}
				if (string.IsNullOrEmpty(A_3))
				{
					break;
				}
				num2 = 3;
			}
			IL_00DA:
			IL_01A4:
			A_0.AppendChild(A_1);
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x000C1148 File Offset: 0x000C0148
		private void ᜁ()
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
			string text = PdfNamedAction.b("\uef89\ue28b\uea8d궏낑\ue693뒕", num);
			XmlProcessingInstruction xmlProcessingInstruction = this.XmlData.CreateProcessingInstruction(PdfNamedAction.b("\uf289ﲋ\uef8d\uf38f撚\uf193\ue295", num), text);
			this.XmlData.AppendChild(xmlProcessingInstruction);
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x000C11C4 File Offset: 0x000C01C4
		private void ᜀ()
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
			this.ᜃ = null;
			this.ᜄ = null;
			this.ᜅ = null;
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x000C1214 File Offset: 0x000C0214
		private void ᜀ(XmlElement A_0, XmlNamespaceManager A_1)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				for (;;)
				{
					XmlNode xmlNode;
					switch (num2)
					{
					case 0:
					{
						string prefix;
						if (prefix.Length > 0)
						{
							num2 = 14;
							continue;
						}
						goto IL_01F4;
					}
					case 1:
						goto IL_01DC;
					case 2:
					{
						if (A_1 == null)
						{
							num2 = 3;
							continue;
						}
						if (true)
						{
						}
						string prefix = A_0.Prefix;
						string namespaceURI = A_0.NamespaceURI;
						goto IL_01BF;
					}
					case 3:
						goto IL_0110;
					case 4:
						goto IL_0159;
					case 5:
					{
						string prefix;
						if (!A_1.HasNamespace(prefix))
						{
							num2 = 16;
							continue;
						}
						goto IL_01F4;
					}
					case 7:
						if (A_0.HasChildNodes)
						{
							num2 = 11;
							continue;
						}
						return;
					case 8:
						goto IL_008D;
					case 9:
					{
						if (xmlNode == null)
						{
							num2 = 18;
							continue;
						}
						XmlNode xmlNode2 = xmlNode;
						num2 = 21;
						continue;
					}
					case 10:
						goto IL_0159;
					case 11:
						xmlNode = A_0.FirstChild;
						num2 = 10;
						continue;
					case 12:
						num2 = 0;
						continue;
					case 13:
					{
						XmlNode xmlNode2;
						this.ᜀ(xmlNode2 as XmlElement, A_1);
						num2 = 1;
						continue;
					}
					case 14:
						num2 = 20;
						continue;
					case 15:
						goto IL_01F4;
					case 16:
					{
						string prefix;
						string namespaceURI;
						A_1.AddNamespace(prefix, namespaceURI);
						num2 = 15;
						continue;
					}
					case 17:
						num2 = 5;
						continue;
					case 18:
						return;
					case 19:
					{
						string prefix;
						if (prefix != null)
						{
							num2 = 12;
							continue;
						}
						goto IL_01F4;
					}
					case 20:
					{
						string namespaceURI;
						if (namespaceURI != null)
						{
							num2 = 17;
							continue;
						}
						goto IL_01F4;
					}
					case 21:
					{
						XmlNode xmlNode2;
						if (xmlNode2.NodeType != XmlNodeType.Element)
						{
							goto IL_01DC;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01BF;
						default:
							if (false)
							{
							}
							num2 = 13;
							continue;
						}
						break;
					}
					}
					if (A_0 == null)
					{
						num2 = 8;
						continue;
					}
					num2 = 2;
					continue;
					IL_0159:
					num2 = 9;
					continue;
					IL_01BF:
					num2 = 19;
					continue;
					IL_01DC:
					xmlNode = xmlNode.NextSibling;
					num2 = 4;
					continue;
					IL_01F4:
					num2 = 7;
				}
				IL_008D:
				throw new ArgumentNullException(PdfNamedAction.b("\ue98b\ue28dﶏ", num));
				IL_0110:
				throw new ArgumentNullException(PdfNamedAction.b("\ue28bﶍﶏ", num));
			}
			}
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x000C1494 File Offset: 0x000C0494
		internal XmlElement ᜀ(string A_0)
		{
			int num = 1;
			if (A_0 != null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					return this.XmlData.CreateElement(A_0);
				}
			}
			throw new ArgumentNullException(PdfNamedAction.b("ᅾ\ue080\uee82\ue084", num));
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x000C1500 File Offset: 0x000C0500
		internal XmlElement ᜀ(string A_0, string A_1, string A_2)
		{
			int num = 11;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_008B;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_008B;
				case 2:
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_00A1;
				case 3:
					goto IL_0062;
				}
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_0062:
			throw new ArgumentNullException(PdfNamedAction.b("麗力\ue88c\ue98e\uf890\ueb92", num));
			IL_00A1:
			A_2 = this.ᜀ(A_0, A_2);
			return this.XmlData.CreateElement(A_0, A_1, A_2);
			IL_008B:
			throw new ArgumentNullException(PdfNamedAction.b("\ue588\ue48a\uee8c\uee8e\ufd90\udd92\uf494殺ﲘ", num));
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x000C15C8 File Offset: 0x000C05C8
		internal XmlAttribute ᜁ(string A_0, string A_1)
		{
			int num = 17;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_008B;
			}
			if (false)
			{
			}
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 == null)
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					goto IL_00A1;
				case 1:
					goto IL_005A;
				case 3:
					goto IL_008B;
				}
				if (A_0 == null)
				{
					num2 = 1;
				}
				else
				{
					num2 = 0;
				}
			}
			IL_005A:
			throw new ArgumentNullException(PdfNamedAction.b("\ue18e\uf090ﺒ\uf094", num));
			IL_00A1:
			XmlAttribute xmlAttribute = this.XmlData.CreateAttribute(A_0);
			xmlAttribute.Value = A_1;
			return xmlAttribute;
			IL_008B:
			throw new ArgumentNullException(PdfNamedAction.b("年\uf090ﾒ\ue094\uf296", num));
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x000C168C File Offset: 0x000C068C
		internal XmlAttribute ᜀ(string A_0, string A_1, string A_2, string A_3)
		{
			int num = 12;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_3 == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_00D1;
				case 1:
					goto IL_006E;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 3:
					if (A_1 == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 0;
					continue;
				case 4:
					goto IL_0058;
				case 5:
					goto IL_00CF;
				}
				if (A_0 == null)
				{
					num2 = 4;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_0058:
			throw new ArgumentNullException(PdfNamedAction.b("憎ﺋ\ueb8d\uf68fﮑ\uec93", num));
			IL_006E:
			throw new ArgumentNullException(PdfNamedAction.b("ﲉ\ued8b\ue28d\ue58f\uf791", num));
			IL_00CF:
			throw new ArgumentNullException(PdfNamedAction.b("\ue689\ue38b\ued8d\uf18fﺑ\uda93\uf795\uf597ﾙ", num));
			IL_00D1:
			if (true)
			{
			}
			A_2 = this.ᜀ(A_0, A_2);
			XmlAttribute xmlAttribute = this.XmlData.CreateAttribute(A_0, A_1, A_2);
			xmlAttribute.Value = A_3;
			return xmlAttribute;
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x000C1794 File Offset: 0x000C0794
		internal string ᜀ(string A_0, string A_1)
		{
			int num = 12;
			int num2 = 9;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					num2 = 8;
					continue;
				case 1:
					goto IL_007D;
				case 2:
					return text;
				case 3:
					if (A_0 != PdfNamedAction.b("\uf289\ue18b\ue28dﺏ\ue191", num))
					{
						num2 = 10;
						continue;
					}
					goto IL_00A7;
				case 4:
					goto IL_00F5;
				case 5:
					goto IL_0054;
				case 6:
					return text;
				case 7:
					if (!this.NamespaceManager.HasNamespace(A_0))
					{
						num2 = 0;
						continue;
					}
					goto IL_00A7;
				case 8:
					if (A_0 != PdfNamedAction.b("\uf289\ue18b\ue28d", num))
					{
						num2 = 4;
						continue;
					}
					goto IL_00A7;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F5;
					default:
						if (false)
						{
						}
						num2 = 11;
						continue;
					}
					break;
				case 11:
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					this.NamespaceManager.AddNamespace(A_0, A_1);
					num2 = 6;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				text = A_1;
				num2 = 7;
				continue;
				IL_00A7:
				text = this.NamespaceManager.LookupNamespace(A_0);
				num2 = 2;
				continue;
				IL_00F5:
				num2 = 3;
			}
			IL_0054:
			throw new ArgumentNullException(PdfNamedAction.b("憎ﺋ\ueb8d\uf68fﮑ\uec93", num));
			IL_007D:
			throw new ArgumentNullException(PdfNamedAction.b("\ue489\ued8b\ue38d\uf58f\ue191\ue493\uf795ﮗﾙ즛첝\ue99f", num));
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000B5C RID: 2908 RVA: 0x000C192C File Offset: 0x000C092C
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
				return this.ᜋ;
			}
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x000C1970 File Offset: 0x000C0970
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
			this.XmlData.Save(this.ᜋ.ᜆ());
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x000C19C4 File Offset: 0x000C09C4
		private void ᜀ(object A_0, spr\u2353 A_1)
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
			this.ᜋ.ᜋ();
		}

		// Token: 0x04000B78 RID: 2936
		protected internal const string c_xpathRdf = "/x:xmpmeta/rdf:RDF";

		// Token: 0x04000B79 RID: 2937
		protected internal const string c_xmlnsPrefix = "xmlns";

		// Token: 0x04000B7A RID: 2938
		private float \u2593\u0096ª\u009F;

		// Token: 0x04000B7B RID: 2939
		protected internal const string c_xmlnsUri = "http://www.w3.org/2000/xmlns/";

		// Token: 0x04000B7C RID: 2940
		protected internal const string c_xmlPefix = "xml";

		// Token: 0x04000B7D RID: 2941
		protected internal const string c_xmlUri = "http://www.w3.org/XML/1998/namespace";

		// Token: 0x04000B7E RID: 2942
		protected internal const string c_rdfUri = "http://www.w3.org/1999/02/22-rdf-syntax-ns#";

		// Token: 0x04000B7F RID: 2943
		protected internal const string c_rdfPrefix = "rdf";

		// Token: 0x04000B80 RID: 2944
		private const string ᜀ = "begin=\"\ufeff\" id=\"W5M0MpCehiHzreSzNTczkc9d\"";

		// Token: 0x04000B81 RID: 2945
		private const string ᜁ = "adobe:ns:meta";

		// Token: 0x04000B82 RID: 2946
		private const string ᜂ = "end=\"r\"";

		// Token: 0x04000B83 RID: 2947
		protected internal const string c_rdfPdfa = "http://www.aiim.org/pdfa/ns/id/";

		// Token: 0x04000B84 RID: 2948
		protected internal const string c_xap = "http://ns.adobe.com/xap/1.0/";

		// Token: 0x04000B85 RID: 2949
		private bool \u25D9\u0081\u0087\u00B0;

		// Token: 0x04000B86 RID: 2950
		protected internal const string c_pdfschema = "http://ns.adobe.com/pdf/1.3/";

		// Token: 0x04000B87 RID: 2951
		protected internal const string c_dublinSchema = "http://purl.org/dc/elements/1.1/";

		// Token: 0x04000B88 RID: 2952
		private XmlDocument ᜃ;

		// Token: 0x04000B89 RID: 2953
		private bool[] \u25D8\u0093\u0080\u0084;

		// Token: 0x04000B8A RID: 2954
		private XmlNamespaceManager ᜄ;

		// Token: 0x04000B8B RID: 2955
		private sprἩ ᜅ;

		// Token: 0x04000B8C RID: 2956
		private sprᦘ ᜆ;

		// Token: 0x04000B8D RID: 2957
		private spr\u23AF ᜇ;

		// Token: 0x04000B8E RID: 2958
		private spr\u2421 ᜈ;

		// Token: 0x04000B8F RID: 2959
		private spr\u1AFC ᜉ;

		// Token: 0x04000B90 RID: 2960
		private spr\u1FED ᜊ;

		// Token: 0x04000B91 RID: 2961
		private sprᩏ ᜋ;

		// Token: 0x04000B92 RID: 2962
		internal bool ᜌ;
	}
}
