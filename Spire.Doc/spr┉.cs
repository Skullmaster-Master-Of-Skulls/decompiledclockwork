using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Xml.Schema;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;

// Token: 0x0200022F RID: 559
internal class spr\u2509
{
	// Token: 0x06001AB6 RID: 6838 RVA: 0x001BE204 File Offset: 0x001BD204
	public static XmlSchema ᜀ()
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
		Stream stream = spr\u2509.ᜀ(ClipboardData.b("ᵸ\u177a\u0e7c剾\uf280\ue082\ued84\ue286\ue488\uea8aꎌ\uf78e\ue290\uf792", num));
		return XmlSchema.Read(stream, new ValidationEventHandler(spr\u2509.ᜀ));
	}

	// Token: 0x06001AB7 RID: 6839 RVA: 0x001BE270 File Offset: 0x001BD270
	public XmlSchema ᜂ()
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
		Stream stream = spr\u2509.ᜀ(ClipboardData.b("౧٩Ὣ䍭ᵯ\u1771s\u1775啷ॹύᙽ\ue57f\uef81\ue583ꢅ\uf087\ue789\ue08b", num));
		XmlDocument xmlDocument = spr\u2509.ᜀ(stream);
		return this.ᜀ(xmlDocument);
	}

	// Token: 0x06001AB8 RID: 6840 RVA: 0x001BE2D8 File Offset: 0x001BD2D8
	public XmlSchema ᜀ(XmlDocument A_0)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			this.ᜅ = new XmlNamespaceManager(A_0.NameTable);
			this.ᜅ.AddNamespace(ClipboardData.b("ᵯ", num), ClipboardData.b("ᡯٱsٵ䉷啹卻\u0a7d\ue57f\uef81\uf483\uf385慎\ue389ꊋ\ue18d\ue28f\uf591뮓튕풗즙톛ﮝ풟쎡\uf7a3얥삧쾩솫쾭麯쪱잳튵", num));
			this.ᜆ = A_0.DocumentElement;
			XmlNodeList xmlNodeList = this.ᜆ.SelectNodes(ClipboardData.b("ᵯ䡱ᵳᡵ᭷ᙹॻ\u1a7d\ue57f", num), this.ᜅ);
			IEnumerator enumerator = xmlNodeList.GetEnumerator();
			try
			{
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_02F4;
					case 1:
						num2 = 0;
						continue;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 1;
							continue;
						}
						XmlNode xmlNode = (XmlNode)enumerator.Current;
						string value = xmlNode.Attributes[ClipboardData.b("ṯ፱ᥳ፵", num)].Value;
						string value2 = xmlNode.Attributes[ClipboardData.b("ṯ፱ᥳ፵୷\u0a79ᵻᵽ\ue57f", num)].Value;
						Stream stream = this.ᜀ(value, value2);
						XmlDocument xmlDocument = spr\u2509.ᜀ(stream);
						this.ᜀ(A_0, xmlDocument);
						num2 = 3;
						continue;
					}
					}
					IL_0237:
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
					goto IL_0237;
				}
				IL_02F4:
				goto IL_0145;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							disposable.Dispose();
							num2 = 2;
							continue;
						case 1:
							if (disposable != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0349;
						case 2:
							goto IL_033F;
						}
						break;
					}
				}
				IL_033F:
				if (true)
				{
				}
				IL_0349:;
			}
			goto IL_034A;
			for (;;)
			{
				IL_0145:
				this.ᜄ = new XmlSchema();
				XmlElement xmlElement = this.ᜆ[ClipboardData.b("ᵯ䡱ٳ\u1975\u1777\u0e79", num)];
				XmlSchemaElement xmlSchemaElement = new XmlSchemaElement();
				xmlSchemaElement.Name = xmlElement.Attributes[ClipboardData.b("ṯ፱ᥳ፵", num)].Value;
				xmlSchemaElement.SchemaTypeName = new XmlQualifiedName(xmlElement.Attributes[ClipboardData.b("ѯୱѳ፵", num)].Value);
				this.ᜄ.Items.Add(xmlSchemaElement);
				XmlNodeList xmlNodeList2 = this.ᜆ.SelectNodes(ClipboardData.b("ᵯ䡱s\u0f75ࡷό", num), this.ᜅ);
				IEnumerator enumerator2 = xmlNodeList2.GetEnumerator();
				try
				{
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 2:
							goto IL_00F7;
						case 3:
							num2 = 2;
							continue;
						case 4:
						{
							if (!enumerator2.MoveNext())
							{
								num2 = 3;
								continue;
							}
							XmlNode xmlNode2 = (XmlNode)enumerator2.Current;
							this.ᜀ(xmlNode2);
							num2 = 0;
							continue;
						}
						}
						IL_00B0:
						num2 = 4;
						continue;
						goto IL_00B0;
					}
					IL_00F7:
					break;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable2 = enumerator2 as IDisposable;
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_0142;
							case 1:
								disposable2.Dispose();
								num2 = 0;
								continue;
							case 2:
								if (disposable2 != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_0144;
							}
							break;
						}
					}
					IL_0142:
					IL_0144:;
				}
			}
			IL_034A:
			return this.ᜄ;
		}
		}
	}

	// Token: 0x06001AB9 RID: 6841 RVA: 0x001BE654 File Offset: 0x001BD654
	protected virtual Stream ᜀ(string A_0, string A_1)
	{
		int num = 0;
		if (A_1 == ClipboardData.b("㕥ᡧ\u0369ṫ୭幯㙱\u1b73ᕵ噷㹹ほ\u2d7d", num))
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0041;
				}
			}
			IL_0041:
			if (true)
			{
			}
			if (false)
			{
			}
			return spr\u2509.ᜀ(A_0);
		}
		return null;
	}

	// Token: 0x06001ABA RID: 6842 RVA: 0x001BE6B8 File Offset: 0x001BD6B8
	protected static Stream ᜀ(string A_0)
	{
		int num = 5;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		return executingAssembly.GetManifestResourceStream(ClipboardData.b("㡪ᵬٮͰᙲ孴㍶ᙸ\u187a卼\u2d7e\ue480\uf082\uea84\uf286ﮈ\ue88a\ue88cﲎ뾐", num) + A_0);
	}

	// Token: 0x06001ABB RID: 6843 RVA: 0x001BE71C File Offset: 0x001BD71C
	protected static XmlDocument ᜀ(Stream A_0)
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
		StreamReader streamReader = new StreamReader(A_0);
		string text = streamReader.ReadToEnd();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(text);
		return xmlDocument;
	}

	// Token: 0x06001ABC RID: 6844 RVA: 0x001BE774 File Offset: 0x001BD774
	protected static void ᜀ(object A_0, ValidationEventArgs A_1)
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
		throw new DLSException(A_1.Message);
	}

	// Token: 0x06001ABD RID: 6845 RVA: 0x001BE7BC File Offset: 0x001BD7BC
	private void ᜀ(XmlNode A_0)
	{
		int num = 1;
		for (;;)
		{
			XmlAttribute xmlAttribute = A_0.Attributes[ClipboardData.b("੦٨ཪ\u086c", num)];
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 14;
					continue;
				case 1:
					num2 = 11;
					continue;
				case 2:
					num2 = 8;
					continue;
				case 3:
					num2 = 4;
					continue;
				case 4:
				{
					string value;
					if (!(value == ClipboardData.b("ɦݨṪl", num)))
					{
						num2 = 2;
						continue;
					}
					goto IL_008C;
				}
				case 5:
					if (xmlAttribute != null)
					{
						num2 = 1;
						continue;
					}
					this.ᜀ(new XmlSchemaChoice(), A_0, false);
					num2 = 10;
					continue;
				case 6:
				{
					string value;
					if (!(value == ClipboardData.b("ᑦᥨ੪\u0e6c੮", num)))
					{
						num2 = 9;
						continue;
					}
					goto IL_00CF;
				}
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
					{
						if (false)
						{
						}
						string value;
						if (!(value == ClipboardData.b("ѦŨѪѬ౮ᑰ", num)))
						{
							num2 = 0;
							continue;
						}
						goto IL_01C1;
					}
					}
					break;
				case 8:
				{
					string value;
					if (!(value == ClipboardData.b("ᝦࡨὪᥬ੮Ͱᵲ", num)))
					{
						num2 = 12;
						continue;
					}
					goto IL_01B8;
				}
				case 9:
					return;
				case 10:
					goto IL_014E;
				case 11:
				{
					string value;
					if ((value = xmlAttribute.Value) != null)
					{
						num2 = 13;
						continue;
					}
					return;
				}
				case 12:
					num2 = 6;
					continue;
				case 13:
					num2 = 7;
					continue;
				case 14:
				{
					if (true)
					{
					}
					string value;
					if (!(value == ClipboardData.b("f᭨ѪᡬὮᡰᵲቴ", num)))
					{
						num2 = 3;
						continue;
					}
					goto IL_0128;
				}
				}
				break;
			}
		}
		IL_008C:
		this.ᜀ(A_0, ModeType.Enum);
		return;
		IL_00CF:
		this.ᜀ(A_0, ModeType.Space);
		return;
		IL_0128:
		this.ᜀ(new XmlSchemaSequence(), A_0, true);
		return;
		IL_014E:
		return;
		IL_01B8:
		this.ᜀ(A_0, ModeType.Pattern);
		return;
		IL_01C1:
		this.ᜀ(new XmlSchemaChoice(), A_0, false);
	}

	// Token: 0x06001ABE RID: 6846 RVA: 0x001BE9F4 File Offset: 0x001BD9F4
	private void ᜀ(XmlNode A_0, ModeType A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			XmlSchemaSimpleType xmlSchemaSimpleType;
			for (;;)
			{
				xmlSchemaSimpleType = new XmlSchemaSimpleType();
				xmlSchemaSimpleType.Name = A_0.Attributes[ClipboardData.b("᭴ᙶᑸṺ", num)].Value;
				XmlSchemaSimpleTypeRestriction xmlSchemaSimpleTypeRestriction = new XmlSchemaSimpleTypeRestriction();
				xmlSchemaSimpleTypeRestriction.BaseTypeName = new XmlQualifiedName(ClipboardData.b("ٴͶ\u0b78ቺ፼\u187e", num), ClipboardData.b("ᵴͶ൸\u0b7a䝼偾꺀\uf482\uf284\uf086ꞈﲊ뺌ꆎﺐ\ue192\uf294뢖ꮘꮚ궜꺞躠ﮢ\ue8a4\ueba6直좪얬쪮\udcb0튲", num));
				xmlSchemaSimpleType.Content = xmlSchemaSimpleTypeRestriction;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0241;
					case 1:
						goto IL_02BF;
					case 2:
						goto IL_0257;
					case 3:
						goto IL_012C;
					case 4:
						try
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									goto IL_01D7;
								case 3:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 4;
										continue;
									}
									XmlNode xmlNode = (XmlNode)enumerator.Current;
									XmlSchemaEnumerationFacet xmlSchemaEnumerationFacet = new XmlSchemaEnumerationFacet();
									xmlSchemaEnumerationFacet.Value = xmlNode.Attributes[ClipboardData.b("ʹᙶᕸ\u0e7a\u187c", num)].Value;
									xmlSchemaSimpleTypeRestriction.Facets.Add(xmlSchemaEnumerationFacet);
									num2 = 0;
									continue;
								}
								case 4:
									num2 = 1;
									continue;
								}
								IL_0159:
								num2 = 3;
								continue;
								goto IL_0159;
							}
							IL_01D7:
							goto IL_02FD;
						}
						finally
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
								for (;;)
								{
									IEnumerator enumerator;
									IDisposable disposable = enumerator as IDisposable;
									num2 = 2;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											disposable.Dispose();
											num2 = 1;
											continue;
										case 1:
											goto IL_023E;
										case 2:
											if (disposable != null)
											{
												num2 = 0;
												continue;
											}
											goto IL_0240;
										}
										break;
									}
								}
								IL_023E:
								break;
							}
							IL_0240:;
						}
						goto IL_0241;
					case 5:
						switch (A_1)
						{
						case ModeType.Enum:
						{
							XmlNodeList xmlNodeList = A_0.SelectNodes(ClipboardData.b("ᡴ䵶ᱸᕺࡼቾ", num), this.ᜅ);
							IEnumerator enumerator = xmlNodeList.GetEnumerator();
							num2 = 4;
							continue;
						}
						case ModeType.Pattern:
						{
							XmlNode xmlNode2 = A_0.SelectSingleNode(ClipboardData.b("ᡴ䵶ॸ\u1a7aॼ\u0b7e\ue480\uf182\ueb84", num), this.ᜅ);
							XmlSchemaPatternFacet xmlSchemaPatternFacet = new XmlSchemaPatternFacet();
							xmlSchemaPatternFacet.Value = xmlNode2.Attributes[ClipboardData.b("ʹᙶᕸ\u0e7a\u187c", num)].Value;
							xmlSchemaSimpleTypeRestriction.Facets.Add(xmlSchemaPatternFacet);
							num2 = 3;
							continue;
						}
						case ModeType.Space:
						{
							XmlNode xmlNode3 = A_0.SelectSingleNode(ClipboardData.b("ᡴ䵶\u0e78፺ᑼ\u0b7e\ue480\uf082\uf584\ue686\uea88\uee8a", num), this.ᜅ);
							XmlSchemaWhiteSpaceFacet xmlSchemaWhiteSpaceFacet = new XmlSchemaWhiteSpaceFacet();
							xmlSchemaWhiteSpaceFacet.Value = xmlNode3.Attributes[ClipboardData.b("ʹᙶᕸ\u0e7a\u187c", num)].Value;
							xmlSchemaSimpleTypeRestriction.Facets.Add(xmlSchemaWhiteSpaceFacet);
							num2 = 1;
							continue;
						}
						default:
							num2 = 0;
							continue;
						}
						break;
					}
					break;
					IL_0241:
					num2 = 2;
				}
			}
			IL_012C:
			IL_0257:
			goto IL_02FD;
			IL_02BF:
			if (true)
			{
			}
			IL_02FD:
			this.ᜄ.Items.Add(xmlSchemaSimpleType);
			return;
		}
		}
	}

	// Token: 0x06001ABF RID: 6847 RVA: 0x001BED20 File Offset: 0x001BDD20
	private void ᜀ(XmlSchemaGroupBase A_0, XmlNode A_1, bool A_2)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			XmlSchemaComplexType xmlSchemaComplexType;
			for (;;)
			{
				xmlSchemaComplexType = new XmlSchemaComplexType();
				xmlSchemaComplexType.Name = A_1.Attributes[ClipboardData.b("ᱱᕳ᭵ᵷ", num)].Value;
				int num2 = 4;
				for (;;)
				{
					if (true)
					{
					}
					IEnumerator enumerator;
					IEnumerator enumerator2;
					switch (num2)
					{
					case 0:
					{
						string text = xmlSchemaComplexType.Name + ClipboardData.b("㍱sɵ\u0a77㵹\u0e7bᅽ\uf57f\uf281", num);
						XmlSchemaAttributeGroupRef xmlSchemaAttributeGroupRef = new XmlSchemaAttributeGroupRef();
						xmlSchemaAttributeGroupRef.RefName = new XmlQualifiedName(text);
						xmlSchemaComplexType.Attributes.Add(xmlSchemaAttributeGroupRef);
						XmlSchemaAttributeGroup xmlSchemaAttributeGroup = new XmlSchemaAttributeGroup();
						xmlSchemaAttributeGroup.Name = text;
						this.ᜄ.Items.Add(xmlSchemaAttributeGroup);
						XmlSchemaObjectCollection xmlSchemaObjectCollection = xmlSchemaAttributeGroup.Attributes;
						num2 = 1;
						continue;
					}
					case 1:
						goto IL_04FB;
					case 2:
					{
						string text2 = xmlSchemaComplexType.Name + ClipboardData.b("㕱ٳ\u1975൷\u0a79", num);
						xmlSchemaComplexType.Particle = new XmlSchemaGroupRef
						{
							RefName = new XmlQualifiedName(text2)
						};
						XmlSchemaGroup xmlSchemaGroup = new XmlSchemaGroup();
						xmlSchemaGroup.Name = text2;
						xmlSchemaGroup.Particle = A_0;
						this.ᜄ.Items.Add(xmlSchemaGroup);
						num2 = 3;
						continue;
					}
					case 3:
						goto IL_0274;
					case 4:
						if (A_2)
						{
							num2 = 2;
							continue;
						}
						goto IL_037B;
					case 5:
						goto IL_0274;
					case 6:
						if (A_2)
						{
							num2 = 0;
							continue;
						}
						goto IL_04FB;
					case 7:
						try
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									num2 = 3;
									continue;
								case 3:
									goto IL_032D;
								case 4:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 1;
										continue;
									}
									XmlNode xmlNode = (XmlNode)enumerator.Current;
									XmlSchemaObjectCollection xmlSchemaObjectCollection;
									this.ᜀ(xmlNode, xmlSchemaObjectCollection);
									num2 = 0;
									continue;
								}
								}
								IL_02E4:
								num2 = 4;
								continue;
								goto IL_02E4;
							}
							IL_032D:
							goto IL_05A5;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_0378;
									case 1:
										disposable.Dispose();
										num2 = 0;
										continue;
									case 2:
										if (disposable != null)
										{
											num2 = 1;
											continue;
										}
										goto IL_037A;
									}
									break;
								}
							}
							IL_0378:
							IL_037A:;
						}
						goto IL_037B;
					case 8:
					{
						goto IL_041E;
						try
						{
							for (;;)
							{
								IL_041E:
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_041E;
										default:
										{
											if (false)
											{
											}
											if (!enumerator2.MoveNext())
											{
												num2 = 3;
												continue;
											}
											XmlNode xmlNode2 = (XmlNode)enumerator2.Current;
											this.ᜁ(xmlNode2, A_0);
											num2 = 4;
											continue;
										}
										}
										break;
									case 2:
										goto IL_04AD;
									case 3:
										num2 = 2;
										continue;
									}
									IL_0468:
									num2 = 0;
									continue;
									goto IL_0468;
								}
							}
							IL_04AD:
							goto IL_03E8;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable2 = enumerator2 as IDisposable;
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										if (disposable2 != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_04FA;
									case 1:
										goto IL_04F8;
									case 2:
										disposable2.Dispose();
										num2 = 1;
										continue;
									}
									break;
								}
							}
							IL_04F8:
							IL_04FA:;
						}
						goto IL_04FB;
						IL_03E8:
						XmlNodeList xmlNodeList = A_1.SelectNodes(ClipboardData.b("ά乳ᅵ\u0a77ᕹॻ\u0e7d", num), this.ᜅ);
						IEnumerator enumerator3 = xmlNodeList.GetEnumerator();
						num2 = 9;
						continue;
					}
					case 9:
					{
						try
						{
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									IEnumerator enumerator3;
									if (!enumerator3.MoveNext())
									{
										num2 = 7;
										continue;
									}
									XmlNode xmlNode3 = (XmlNode)enumerator3.Current;
									XmlAttribute xmlAttribute = xmlNode3.Attributes[ClipboardData.b("qᅳၵ", num)];
									num2 = 3;
									continue;
								}
								case 2:
								{
									XmlAttribute xmlAttribute;
									XmlNode xmlNode4 = this.ᜆ.SelectSingleNode(ClipboardData.b("ά乳ᅵ\u0a77ᕹॻ\u0e7d\udb7f슁\uea83\ue785\ue587\uef89놋ꦍ", num) + xmlAttribute.Value + ClipboardData.b("啱⥳", num), this.ᜅ);
									this.ᜀ(xmlNode4, A_0);
									num2 = 6;
									continue;
								}
								case 3:
								{
									XmlAttribute xmlAttribute;
									if (xmlAttribute != null)
									{
										num2 = 2;
										continue;
									}
									XmlNode xmlNode3;
									this.ᜀ(xmlNode3, A_0);
									num2 = 4;
									continue;
								}
								case 5:
									goto IL_0226;
								case 7:
									num2 = 5;
									continue;
								}
								IL_01F4:
								num2 = 0;
								continue;
								goto IL_01F4;
							}
							IL_0226:
							goto IL_03BD;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator3;
								IDisposable disposable3 = enumerator3 as IDisposable;
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										disposable3.Dispose();
										num2 = 2;
										continue;
									case 1:
										if (disposable3 != null)
										{
											num2 = 0;
											continue;
										}
										goto IL_0273;
									case 2:
										goto IL_0271;
									}
									break;
								}
							}
							IL_0271:
							IL_0273:;
						}
						goto IL_0274;
						IL_03BD:
						XmlSchemaObjectCollection xmlSchemaObjectCollection = xmlSchemaComplexType.Attributes;
						num2 = 6;
						continue;
					}
					}
					break;
					IL_0274:
					this.ᜄ.Items.Add(xmlSchemaComplexType);
					XmlNodeList xmlNodeList2 = A_1.SelectNodes(ClipboardData.b("ά乳፵ᑷόᅻ᭽\uee7f\uf681", num), this.ᜅ);
					enumerator2 = xmlNodeList2.GetEnumerator();
					num2 = 8;
					continue;
					IL_037B:
					xmlSchemaComplexType.Particle = A_0;
					xmlSchemaComplexType.Particle.MaxOccursString = ClipboardData.b("ݱ\u1a73ᑵ\u1777\u0f79ቻ\u1a7d\ue57f\ue681", num);
					xmlSchemaComplexType.Particle.MinOccurs = 0m;
					num2 = 5;
					continue;
					IL_04FB:
					XmlNodeList xmlNodeList3 = A_1.SelectNodes(ClipboardData.b("ά乳\u1775౷\u0e79\u0e7b\u177d\ue27f\uf781\uf083\ue385", num), this.ᜅ);
					enumerator = xmlNodeList3.GetEnumerator();
					num2 = 7;
				}
			}
			IL_05A5:
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = ClipboardData.b("\u1b71\u1073", num);
			xmlSchemaAttribute.SchemaTypeName = new XmlQualifiedName(ClipboardData.b("\u1b71\u1a73ɵ", num), ClipboardData.b("\u1a71sɵࡷ䁹卻兽\uf77f\uf581\uf383ꢅﾇ릉ꊋ\ue18d\ue28f\uf591뮓꒕ꢗꪙ궛놝\uf89f\uefa1\ue8a3\uf5a5쮧슩즫쎭톯", num));
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			return;
		}
		}
	}

	// Token: 0x06001AC0 RID: 6848 RVA: 0x001BF370 File Offset: 0x001BE370
	private void ᜁ(XmlNode A_0, XmlSchemaGroupBase A_1)
	{
		int num = 4;
		XmlSchemaElement xmlSchemaElement;
		for (;;)
		{
			xmlSchemaElement = new XmlSchemaElement();
			xmlSchemaElement.Name = A_0.Attributes[ClipboardData.b("ѩ൫\u036dᕯ", num)].Value;
			XmlAttribute xmlAttribute = A_0.Attributes[ClipboardData.b("ṩᕫṭᕯ", num)];
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!((IList)this.ᜃ).Contains(xmlAttribute.Value))
					{
						xmlSchemaElement.SchemaTypeName = new XmlQualifiedName(xmlAttribute.Value);
						num2 = 3;
						continue;
					}
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0105;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 1:
					goto IL_0103;
				case 2:
					xmlSchemaElement.SchemaTypeName = new XmlQualifiedName(xmlAttribute.Value, ClipboardData.b("ɩᡫ\u1a6do䡱孳奵\u0f77൹\u0b7b偽\uf77f놁ꪃ\ue985慎\ued89ꎋ벍ꂏꊑꖓ릕삗힙킛춝쎟쪡솣쮥즧", num));
					num2 = 1;
					continue;
				case 3:
					goto IL_00CD;
				}
				break;
			}
		}
		IL_00CD:
		IL_0103:
		IL_0105:
		A_1.Items.Add(xmlSchemaElement);
	}

	// Token: 0x06001AC1 RID: 6849 RVA: 0x001BF490 File Offset: 0x001BE490
	private void ᜀ(XmlNode A_0, XmlSchemaGroupBase A_1)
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
		XmlSchemaElement xmlSchemaElement = new XmlSchemaElement();
		xmlSchemaElement.Name = A_0.Attributes[ClipboardData.b("०ࡨ٪\u086c", num)].Value;
		A_1.Items.Add(xmlSchemaElement);
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		xmlSchemaElement.SchemaType = xmlSchemaComplexType;
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		xmlSchemaComplexType.Particle.MaxOccursString = ClipboardData.b("ቦݨ४ɬ\u1a6eὰ\u1772\u1074፶", num);
		xmlSchemaComplexType.Particle.MinOccurs = 0m;
		XmlSchemaElement xmlSchemaElement2 = new XmlSchemaElement();
		xmlSchemaElement2.Name = A_0.Attributes[ClipboardData.b("\u0e66ᵨ\u0e6al", num)].Value;
		xmlSchemaElement2.SchemaTypeName = new XmlQualifiedName(A_0.Attributes[ClipboardData.b("፦\u1068᭪\u086c", num)].Value);
		xmlSchemaSequence.Items.Add(xmlSchemaElement2);
	}

	// Token: 0x06001AC2 RID: 6850 RVA: 0x001BF5B0 File Offset: 0x001BE5B0
	private void ᜀ(XmlNode A_0, XmlSchemaObjectCollection A_1)
	{
		int num = 8;
		XmlSchemaAttribute xmlSchemaAttribute;
		for (;;)
		{
			xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = A_0.Attributes[ClipboardData.b("mᅯάᅳ", num)].Value;
			XmlAttribute xmlAttribute = A_0.Attributes[ClipboardData.b("\u1a6d९ɱᅳ", num)];
			XmlAttribute xmlAttribute2 = A_0.Attributes[ClipboardData.b("\u086d\u196f\u0a71ᅳት", num)];
			int num2 = 0;
			for (;;)
			{
				IL_0015:
				switch (num2)
				{
				case 0:
					while (!((IList)this.ᜃ).Contains(xmlAttribute.Value))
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
							xmlSchemaAttribute.SchemaTypeName = new XmlQualifiedName(xmlAttribute.Value);
							num2 = 1;
							goto IL_0015;
						}
					}
					num2 = 5;
					continue;
				case 1:
					goto IL_00C0;
				case 2:
					xmlSchemaAttribute.FixedValue = xmlAttribute2.Value;
					num2 = 3;
					continue;
				case 3:
					goto IL_0166;
				case 4:
					goto IL_00C0;
				case 5:
					xmlSchemaAttribute.SchemaTypeName = new XmlQualifiedName(xmlAttribute.Value, ClipboardData.b("٭ѯٱѳ䱵坷啹\u0b7bॽ\uf77f겁\uf383떅ꚇ\ue589ﺋ\ue98d뾏ꂑ꒓ꚕꦗ떙쒛펝\uec9f\uf1a1잣캥춧잩춫", num));
					num2 = 4;
					continue;
				case 6:
					if (xmlAttribute2 != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0168;
				}
				break;
				IL_00C0:
				if (true)
				{
				}
				num2 = 6;
			}
		}
		IL_0166:
		IL_0168:
		A_1.Add(xmlSchemaAttribute);
	}

	// Token: 0x06001AC3 RID: 6851 RVA: 0x001BF730 File Offset: 0x001BE730
	private void ᜀ(XmlDocument A_0, XmlDocument A_1)
	{
		int num = 5;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜀ(A_1, A_0, ClipboardData.b("٪坬\u1b6eࡰͲ\u1074", num));
		this.ᜀ(A_1, A_0, ClipboardData.b("٪坬\u086eͰᱲtݶ", num));
	}

	// Token: 0x06001AC4 RID: 6852 RVA: 0x001BF7A0 File Offset: 0x001BE7A0
	private void ᜀ(XmlDocument A_0, XmlDocument A_1, string A_2)
	{
		int num = 18;
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			XmlNodeList xmlNodeList = A_0.DocumentElement.SelectNodes(A_2, this.ᜅ);
			IEnumerator enumerator = xmlNodeList.GetEnumerator();
			try
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_01A6;
					case 3:
					{
						XmlNode xmlNode = A_1.CreateNode(XmlNodeType.Element, ClipboardData.b("౷όᅻ\u0e7d", num), string.Empty);
						XmlNode xmlNode2;
						xmlNode.InnerXml = xmlNode2.OuterXml;
						A_1.DocumentElement.AppendChild(xmlNode.FirstChild);
						num2 = 7;
						continue;
					}
					case 4:
						num2 = 0;
						continue;
					case 5:
					{
						XmlNode xmlNode3;
						if (xmlNode3 == null)
						{
							num2 = 3;
							continue;
						}
						string innerXml = xmlNode3.InnerXml;
						XmlNode xmlNode2;
						xmlNode3.InnerXml = innerXml + xmlNode2.InnerXml;
						num2 = 1;
						continue;
					}
					case 6:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 4;
							continue;
						}
						XmlNode xmlNode2 = (XmlNode)enumerator.Current;
						string value = xmlNode2.Attributes[ClipboardData.b("ᙷ᭹ᅻ᭽", num)].Value;
						XmlNode xmlNode3 = A_1.DocumentElement.SelectSingleNode(A_2 + ClipboardData.b("⍷㩹ቻώ\ued7f\ue781릃ꆅ", num) + value + ClipboardData.b("彷❹", num), this.ᜅ);
						num2 = 5;
						continue;
					}
					}
					IL_00FE:
					num2 = 6;
					continue;
					goto IL_00FE;
				}
				IL_01A6:;
			}
			finally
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
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_020A;
							case 1:
								disposable.Dispose();
								num2 = 0;
								continue;
							case 2:
								if (disposable != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_020C;
							}
							break;
						}
					}
					IL_020A:
					break;
				}
				IL_020C:;
			}
			return;
		}
		}
	}

	// Token: 0x06001AC5 RID: 6853 RVA: 0x001BF9D8 File Offset: 0x001BE9D8
	public spr\u2509()
	{
		int num = 8;
		this.ᜃ = new string[]
		{
			ClipboardData.b("ᵭѯqᵳᡵί", num),
			ClipboardData.b("\u086dᱯᵱᕳɵ", num),
			ClipboardData.b("౭Ὧᵱᡳ፵\u1977ᑹ", num),
			ClipboardData.b("ݭṯٱ", num),
			ClipboardData.b("੭ᅯٱᅳɵᅷ\u1779\u197b", num),
			ClipboardData.b("౭ᅯűᅳ䁵䱷㡹ᕻၽ\ue17f\uf081ﶃ", num)
		};
		base..ctor();
	}

	// Token: 0x04001E63 RID: 7779
	protected const string ᜀ = "Spire.Doc.Resources";

	// Token: 0x04001E64 RID: 7780
	private const string ᜁ = "http://www.w3.org/2001/XMLSchema";

	// Token: 0x04001E65 RID: 7781
	private const string ᜂ = "http://tempuri.org/DLSMetaSchema.xsd";

	// Token: 0x04001E66 RID: 7782
	private readonly string[] ᜃ;

	// Token: 0x04001E67 RID: 7783
	private XmlSchema ᜄ;

	// Token: 0x04001E68 RID: 7784
	private XmlNamespaceManager ᜅ;

	// Token: 0x04001E69 RID: 7785
	private XmlElement ᜆ;
}
