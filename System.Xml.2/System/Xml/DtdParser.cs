using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x02000128 RID: 296
	internal class DtdParser : IDtdParser
	{
		// Token: 0x0600154A RID: 5450 RVA: 0x0005B450 File Offset: 0x00059650
		private DtdParser()
		{
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x0005B4BD File Offset: 0x000596BD
		internal static IDtdParser Create()
		{
			return new DtdParser();
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x0005B4C4 File Offset: 0x000596C4
		private void Initialize(IDtdParserAdapter readerAdapter)
		{
			this.readerAdapter = readerAdapter;
			this.readerAdapterWithValidation = readerAdapter as IDtdParserAdapterWithValidation;
			this.nameTable = readerAdapter.NameTable;
			IDtdParserAdapterWithValidation dtdParserAdapterWithValidation = readerAdapter as IDtdParserAdapterWithValidation;
			if (dtdParserAdapterWithValidation != null)
			{
				this.validate = dtdParserAdapterWithValidation.DtdValidation;
			}
			IDtdParserAdapterV1 dtdParserAdapterV = readerAdapter as IDtdParserAdapterV1;
			if (dtdParserAdapterV != null)
			{
				this.v1Compat = dtdParserAdapterV.V1CompatibilityMode;
				this.normalize = dtdParserAdapterV.Normalization;
				this.supportNamespaces = dtdParserAdapterV.Namespaces;
			}
			this.schemaInfo = new SchemaInfo();
			this.schemaInfo.SchemaType = SchemaType.DTD;
			this.stringBuilder = new StringBuilder();
			Uri baseUri = readerAdapter.BaseUri;
			if (baseUri != null)
			{
				this.documentBaseUri = baseUri.ToString();
			}
			this.freeFloatingDtd = false;
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x0005B57C File Offset: 0x0005977C
		private void InitializeFreeFloatingDtd(string baseUri, string docTypeName, string publicId, string systemId, string internalSubset, IDtdParserAdapter adapter)
		{
			this.Initialize(adapter);
			if (docTypeName == null || docTypeName.Length == 0)
			{
				throw XmlConvert.CreateInvalidNameArgumentException(docTypeName, "docTypeName");
			}
			XmlConvert.VerifyName(docTypeName);
			int num = docTypeName.IndexOf(':');
			if (num == -1)
			{
				this.schemaInfo.DocTypeName = new XmlQualifiedName(this.nameTable.Add(docTypeName));
			}
			else
			{
				this.schemaInfo.DocTypeName = new XmlQualifiedName(this.nameTable.Add(docTypeName.Substring(0, num)), this.nameTable.Add(docTypeName.Substring(num + 1)));
			}
			if (systemId != null && systemId.Length > 0)
			{
				int num2;
				if ((num2 = this.xmlCharType.IsOnlyCharData(systemId)) >= 0)
				{
					this.ThrowInvalidChar(this.curPos, systemId, num2);
				}
				this.systemId = systemId;
			}
			if (publicId != null && publicId.Length > 0)
			{
				int num2;
				if ((num2 = this.xmlCharType.IsPublicId(publicId)) >= 0)
				{
					this.ThrowInvalidChar(this.curPos, publicId, num2);
				}
				this.publicId = publicId;
			}
			if (internalSubset != null && internalSubset.Length > 0)
			{
				this.readerAdapter.PushInternalDtd(baseUri, internalSubset);
				this.hasFreeFloatingInternalSubset = true;
			}
			Uri baseUri2 = this.readerAdapter.BaseUri;
			if (baseUri2 != null)
			{
				this.documentBaseUri = baseUri2.ToString();
			}
			this.freeFloatingDtd = true;
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x0005B6C5 File Offset: 0x000598C5
		IDtdInfo IDtdParser.ParseInternalDtd(IDtdParserAdapter adapter, bool saveInternalSubset)
		{
			this.Initialize(adapter);
			this.Parse(saveInternalSubset);
			return this.schemaInfo;
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x0005B6DB File Offset: 0x000598DB
		IDtdInfo IDtdParser.ParseFreeFloatingDtd(string baseUri, string docTypeName, string publicId, string systemId, string internalSubset, IDtdParserAdapter adapter)
		{
			this.InitializeFreeFloatingDtd(baseUri, docTypeName, publicId, systemId, internalSubset, adapter);
			this.Parse(false);
			return this.schemaInfo;
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06001550 RID: 5456 RVA: 0x0005B6F9 File Offset: 0x000598F9
		private bool ParsingInternalSubset
		{
			get
			{
				return this.externalEntitiesDepth == 0;
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06001551 RID: 5457 RVA: 0x0005B704 File Offset: 0x00059904
		private bool IgnoreEntityReferences
		{
			get
			{
				return this.scanningFunction == DtdParser.ScanningFunction.CondSection3;
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06001552 RID: 5458 RVA: 0x0005B710 File Offset: 0x00059910
		private bool SaveInternalSubsetValue
		{
			get
			{
				return this.readerAdapter.EntityStackLength == 0 && this.internalSubsetValueSb != null;
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001553 RID: 5459 RVA: 0x0005B72A File Offset: 0x0005992A
		private bool ParsingTopLevelMarkup
		{
			get
			{
				return this.scanningFunction == DtdParser.ScanningFunction.SubsetContent || (this.scanningFunction == DtdParser.ScanningFunction.ParamEntitySpace && this.savedScanningFunction == DtdParser.ScanningFunction.SubsetContent);
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001554 RID: 5460 RVA: 0x0005B74B File Offset: 0x0005994B
		private bool SupportNamespaces
		{
			get
			{
				return this.supportNamespaces;
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06001555 RID: 5461 RVA: 0x0005B753 File Offset: 0x00059953
		private bool Normalize
		{
			get
			{
				return this.normalize;
			}
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x0005B75C File Offset: 0x0005995C
		private void Parse(bool saveInternalSubset)
		{
			if (this.freeFloatingDtd)
			{
				this.ParseFreeFloatingDtd();
			}
			else
			{
				this.ParseInDocumentDtd(saveInternalSubset);
			}
			this.schemaInfo.Finish();
			if (this.validate && this.undeclaredNotations != null)
			{
				foreach (DtdParser.UndeclaredNotation undeclaredNotation in this.undeclaredNotations.Values)
				{
					for (DtdParser.UndeclaredNotation undeclaredNotation2 = undeclaredNotation; undeclaredNotation2 != null; undeclaredNotation2 = undeclaredNotation2.next)
					{
						this.SendValidationEvent(XmlSeverityType.Error, new XmlSchemaException("Sch_UndeclaredNotation", undeclaredNotation.name, this.BaseUriStr, undeclaredNotation.lineNo, undeclaredNotation.linePos));
					}
				}
			}
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x0005B818 File Offset: 0x00059A18
		private void ParseInDocumentDtd(bool saveInternalSubset)
		{
			this.LoadParsingBuffer();
			this.scanningFunction = DtdParser.ScanningFunction.QName;
			this.nextScaningFunction = DtdParser.ScanningFunction.Doctype1;
			if (this.GetToken(false) != DtdParser.Token.QName)
			{
				this.OnUnexpectedError();
			}
			this.schemaInfo.DocTypeName = this.GetNameQualified(true);
			DtdParser.Token token = this.GetToken(false);
			if (token == DtdParser.Token.SYSTEM || token == DtdParser.Token.PUBLIC)
			{
				this.ParseExternalId(token, DtdParser.Token.DOCTYPE, out this.publicId, out this.systemId);
				token = this.GetToken(false);
			}
			if (token != DtdParser.Token.GreaterThan)
			{
				if (token == DtdParser.Token.LeftBracket)
				{
					if (saveInternalSubset)
					{
						this.SaveParsingBuffer();
						this.internalSubsetValueSb = new StringBuilder();
					}
					this.ParseInternalSubset();
				}
				else
				{
					this.OnUnexpectedError();
				}
			}
			this.SaveParsingBuffer();
			if (this.systemId != null && this.systemId.Length > 0)
			{
				this.ParseExternalSubset();
			}
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x0005B8D9 File Offset: 0x00059AD9
		private void ParseFreeFloatingDtd()
		{
			if (this.hasFreeFloatingInternalSubset)
			{
				this.LoadParsingBuffer();
				this.ParseInternalSubset();
				this.SaveParsingBuffer();
			}
			if (this.systemId != null && this.systemId.Length > 0)
			{
				this.ParseExternalSubset();
			}
		}

		// Token: 0x06001559 RID: 5465 RVA: 0x0005B911 File Offset: 0x00059B11
		private void ParseInternalSubset()
		{
			this.ParseSubset();
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x0005B91C File Offset: 0x00059B1C
		private void ParseExternalSubset()
		{
			if (!this.readerAdapter.PushExternalSubset(this.systemId, this.publicId))
			{
				return;
			}
			Uri baseUri = this.readerAdapter.BaseUri;
			if (baseUri != null)
			{
				this.externalDtdBaseUri = baseUri.ToString();
			}
			this.externalEntitiesDepth++;
			this.LoadParsingBuffer();
			this.ParseSubset();
		}

		// Token: 0x0600155B RID: 5467 RVA: 0x0005B980 File Offset: 0x00059B80
		private void ParseSubset()
		{
			for (;;)
			{
				DtdParser.Token token = this.GetToken(false);
				int num = this.currentEntityId;
				switch (token)
				{
				case DtdParser.Token.AttlistDecl:
					this.ParseAttlistDecl();
					break;
				case DtdParser.Token.ElementDecl:
					this.ParseElementDecl();
					break;
				case DtdParser.Token.EntityDecl:
					this.ParseEntityDecl();
					break;
				case DtdParser.Token.NotationDecl:
					this.ParseNotationDecl();
					break;
				case DtdParser.Token.Comment:
					this.ParseComment();
					break;
				case DtdParser.Token.PI:
					this.ParsePI();
					break;
				case DtdParser.Token.CondSectionStart:
					if (this.ParsingInternalSubset)
					{
						this.Throw(this.curPos - 3, "Xml_InvalidConditionalSection");
					}
					this.ParseCondSection();
					num = this.currentEntityId;
					break;
				case DtdParser.Token.CondSectionEnd:
					if (this.condSectionDepth > 0)
					{
						this.condSectionDepth--;
						if (this.validate && this.currentEntityId != this.condSectionEntityIds[this.condSectionDepth])
						{
							this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_ParEntityRefNesting", string.Empty);
						}
					}
					else
					{
						this.Throw(this.curPos - 3, "Xml_UnexpectedCDataEnd");
					}
					break;
				case DtdParser.Token.Eof:
					goto IL_01A9;
				default:
					if (token == DtdParser.Token.RightBracket)
					{
						goto IL_0126;
					}
					break;
				}
				if (this.currentEntityId != num)
				{
					if (this.validate)
					{
						this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_ParEntityRefNesting", string.Empty);
					}
					else if (!this.v1Compat)
					{
						this.Throw(this.curPos, "Sch_ParEntityRefNesting");
					}
				}
			}
			IL_0126:
			if (this.ParsingInternalSubset)
			{
				if (this.condSectionDepth != 0)
				{
					this.Throw(this.curPos, "Xml_UnclosedConditionalSection");
				}
				if (this.internalSubsetValueSb != null)
				{
					this.SaveParsingBuffer(this.curPos - 1);
					this.schemaInfo.InternalDtdSubset = this.internalSubsetValueSb.ToString();
					this.internalSubsetValueSb = null;
				}
				if (this.GetToken(false) != DtdParser.Token.GreaterThan)
				{
					this.ThrowUnexpectedToken(this.curPos, ">");
					return;
				}
			}
			else
			{
				this.Throw(this.curPos, "Xml_ExpectDtdMarkup");
			}
			return;
			IL_01A9:
			if (this.ParsingInternalSubset && !this.freeFloatingDtd)
			{
				this.Throw(this.curPos, "Xml_IncompleteDtdContent");
			}
			if (this.condSectionDepth != 0)
			{
				this.Throw(this.curPos, "Xml_UnclosedConditionalSection");
			}
		}

		// Token: 0x0600155C RID: 5468 RVA: 0x0005BBC4 File Offset: 0x00059DC4
		private void ParseAttlistDecl()
		{
			if (this.GetToken(true) == DtdParser.Token.QName)
			{
				XmlQualifiedName nameQualified = this.GetNameQualified(true);
				SchemaElementDecl schemaElementDecl;
				if (!this.schemaInfo.ElementDecls.TryGetValue(nameQualified, out schemaElementDecl) && !this.schemaInfo.UndeclaredElementDecls.TryGetValue(nameQualified, out schemaElementDecl))
				{
					schemaElementDecl = new SchemaElementDecl(nameQualified, nameQualified.Namespace);
					this.schemaInfo.UndeclaredElementDecls.Add(nameQualified, schemaElementDecl);
				}
				SchemaAttDef schemaAttDef = null;
				DtdParser.Token token;
				for (;;)
				{
					token = this.GetToken(false);
					if (token != DtdParser.Token.QName)
					{
						break;
					}
					XmlQualifiedName nameQualified2 = this.GetNameQualified(true);
					schemaAttDef = new SchemaAttDef(nameQualified2, nameQualified2.Namespace);
					schemaAttDef.IsDeclaredInExternal = !this.ParsingInternalSubset;
					schemaAttDef.LineNumber = this.LineNo;
					schemaAttDef.LinePosition = this.LinePos - (this.curPos - this.tokenStartPos);
					bool flag = schemaElementDecl.GetAttDef(schemaAttDef.Name) != null;
					this.ParseAttlistType(schemaAttDef, schemaElementDecl, flag);
					this.ParseAttlistDefault(schemaAttDef, flag);
					if (schemaAttDef.Prefix.Length > 0 && schemaAttDef.Prefix.Equals("xml"))
					{
						if (schemaAttDef.Name.Name == "space")
						{
							if (this.v1Compat)
							{
								string text = schemaAttDef.DefaultValueExpanded.Trim();
								if (text.Equals("preserve") || text.Equals("default"))
								{
									schemaAttDef.Reserved = SchemaAttDef.Reserve.XmlSpace;
								}
							}
							else
							{
								schemaAttDef.Reserved = SchemaAttDef.Reserve.XmlSpace;
								if (schemaAttDef.TokenizedType != XmlTokenizedType.ENUMERATION)
								{
									this.Throw("Xml_EnumerationRequired", string.Empty, schemaAttDef.LineNumber, schemaAttDef.LinePosition);
								}
								if (this.validate)
								{
									schemaAttDef.CheckXmlSpace(this.readerAdapterWithValidation.ValidationEventHandling);
								}
							}
						}
						else if (schemaAttDef.Name.Name == "lang")
						{
							schemaAttDef.Reserved = SchemaAttDef.Reserve.XmlLang;
						}
					}
					if (!flag)
					{
						schemaElementDecl.AddAttDef(schemaAttDef);
					}
				}
				if (token == DtdParser.Token.GreaterThan)
				{
					if (this.v1Compat && schemaAttDef != null && schemaAttDef.Prefix.Length > 0 && schemaAttDef.Prefix.Equals("xml") && schemaAttDef.Name.Name == "space")
					{
						schemaAttDef.Reserved = SchemaAttDef.Reserve.XmlSpace;
						if (schemaAttDef.Datatype.TokenizedType != XmlTokenizedType.ENUMERATION)
						{
							this.Throw("Xml_EnumerationRequired", string.Empty, schemaAttDef.LineNumber, schemaAttDef.LinePosition);
						}
						if (this.validate)
						{
							schemaAttDef.CheckXmlSpace(this.readerAdapterWithValidation.ValidationEventHandling);
						}
					}
					return;
				}
			}
			this.OnUnexpectedError();
		}

		// Token: 0x0600155D RID: 5469 RVA: 0x0005BE4C File Offset: 0x0005A04C
		private void ParseAttlistType(SchemaAttDef attrDef, SchemaElementDecl elementDecl, bool ignoreErrors)
		{
			DtdParser.Token token = this.GetToken(true);
			if (token != DtdParser.Token.CDATA)
			{
				elementDecl.HasNonCDataAttribute = true;
			}
			if (this.IsAttributeValueType(token))
			{
				attrDef.TokenizedType = (XmlTokenizedType)token;
				attrDef.SchemaType = XmlSchemaType.GetBuiltInSimpleType(attrDef.Datatype.TypeCode);
				if (token == DtdParser.Token.ID)
				{
					if (this.validate && elementDecl.IsIdDeclared)
					{
						SchemaAttDef attDef = elementDecl.GetAttDef(attrDef.Name);
						if ((attDef == null || attDef.Datatype.TokenizedType != XmlTokenizedType.ID) && !ignoreErrors)
						{
							this.SendValidationEvent(XmlSeverityType.Error, "Sch_IdAttrDeclared", elementDecl.Name.ToString());
						}
					}
					elementDecl.IsIdDeclared = true;
					return;
				}
				if (token != DtdParser.Token.NOTATION)
				{
					return;
				}
				if (this.validate)
				{
					if (elementDecl.IsNotationDeclared && !ignoreErrors)
					{
						this.SendValidationEvent(this.curPos - 8, XmlSeverityType.Error, "Sch_DupNotationAttribute", elementDecl.Name.ToString());
					}
					else
					{
						if (elementDecl.ContentValidator != null && elementDecl.ContentValidator.ContentType == XmlSchemaContentType.Empty && !ignoreErrors)
						{
							this.SendValidationEvent(this.curPos - 8, XmlSeverityType.Error, "Sch_NotationAttributeOnEmptyElement", elementDecl.Name.ToString());
						}
						elementDecl.IsNotationDeclared = true;
					}
				}
				if (this.GetToken(true) == DtdParser.Token.LeftParen && this.GetToken(false) == DtdParser.Token.Name)
				{
					do
					{
						string nameString = this.GetNameString();
						if (!this.schemaInfo.Notations.ContainsKey(nameString))
						{
							this.AddUndeclaredNotation(nameString);
						}
						if (this.validate && !this.v1Compat && attrDef.Values != null && attrDef.Values.Contains(nameString) && !ignoreErrors)
						{
							this.SendValidationEvent(XmlSeverityType.Error, new XmlSchemaException("Xml_AttlistDuplNotationValue", nameString, this.BaseUriStr, this.LineNo, this.LinePos));
						}
						attrDef.AddValue(nameString);
						DtdParser.Token token2 = this.GetToken(false);
						if (token2 == DtdParser.Token.RightParen)
						{
							return;
						}
						if (token2 != DtdParser.Token.Or)
						{
							break;
						}
					}
					while (this.GetToken(false) == DtdParser.Token.Name);
				}
			}
			else if (token == DtdParser.Token.LeftParen)
			{
				attrDef.TokenizedType = XmlTokenizedType.ENUMERATION;
				attrDef.SchemaType = XmlSchemaType.GetBuiltInSimpleType(attrDef.Datatype.TypeCode);
				if (this.GetToken(false) == DtdParser.Token.Nmtoken)
				{
					attrDef.AddValue(this.GetNameString());
					for (;;)
					{
						DtdParser.Token token3 = this.GetToken(false);
						if (token3 == DtdParser.Token.RightParen)
						{
							break;
						}
						if (token3 != DtdParser.Token.Or || this.GetToken(false) != DtdParser.Token.Nmtoken)
						{
							goto IL_0286;
						}
						string nmtokenString = this.GetNmtokenString();
						if (this.validate && !this.v1Compat && attrDef.Values != null && attrDef.Values.Contains(nmtokenString) && !ignoreErrors)
						{
							this.SendValidationEvent(XmlSeverityType.Error, new XmlSchemaException("Xml_AttlistDuplEnumValue", nmtokenString, this.BaseUriStr, this.LineNo, this.LinePos));
						}
						attrDef.AddValue(nmtokenString);
					}
					return;
				}
			}
			IL_0286:
			this.OnUnexpectedError();
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x0005C0E8 File Offset: 0x0005A2E8
		private void ParseAttlistDefault(SchemaAttDef attrDef, bool ignoreErrors)
		{
			DtdParser.Token token = this.GetToken(true);
			switch (token)
			{
			case DtdParser.Token.REQUIRED:
				attrDef.Presence = SchemaDeclBase.Use.Required;
				return;
			case DtdParser.Token.IMPLIED:
				attrDef.Presence = SchemaDeclBase.Use.Implied;
				return;
			case DtdParser.Token.FIXED:
				attrDef.Presence = SchemaDeclBase.Use.Fixed;
				if (this.GetToken(true) != DtdParser.Token.Literal)
				{
					goto IL_00CF;
				}
				break;
			default:
				if (token != DtdParser.Token.Literal)
				{
					goto IL_00CF;
				}
				break;
			}
			if (this.validate && attrDef.Datatype.TokenizedType == XmlTokenizedType.ID && !ignoreErrors)
			{
				this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_AttListPresence", string.Empty);
			}
			if (attrDef.TokenizedType != XmlTokenizedType.CDATA)
			{
				attrDef.DefaultValueExpanded = this.GetValueWithStrippedSpaces();
			}
			else
			{
				attrDef.DefaultValueExpanded = this.GetValue();
			}
			attrDef.ValueLineNumber = this.literalLineInfo.lineNo;
			attrDef.ValueLinePosition = this.literalLineInfo.linePos + 1;
			DtdValidator.SetDefaultTypedValue(attrDef, this.readerAdapter);
			return;
			IL_00CF:
			this.OnUnexpectedError();
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x0005C1CC File Offset: 0x0005A3CC
		private void ParseElementDecl()
		{
			if (this.GetToken(true) == DtdParser.Token.QName)
			{
				SchemaElementDecl schemaElementDecl = null;
				XmlQualifiedName nameQualified = this.GetNameQualified(true);
				if (this.schemaInfo.ElementDecls.TryGetValue(nameQualified, out schemaElementDecl))
				{
					if (this.validate)
					{
						this.SendValidationEvent(this.curPos - nameQualified.Name.Length, XmlSeverityType.Error, "Sch_DupElementDecl", this.GetNameString());
					}
				}
				else
				{
					if (this.schemaInfo.UndeclaredElementDecls.TryGetValue(nameQualified, out schemaElementDecl))
					{
						this.schemaInfo.UndeclaredElementDecls.Remove(nameQualified);
					}
					else
					{
						schemaElementDecl = new SchemaElementDecl(nameQualified, nameQualified.Namespace);
					}
					this.schemaInfo.ElementDecls.Add(nameQualified, schemaElementDecl);
				}
				schemaElementDecl.IsDeclaredInExternal = !this.ParsingInternalSubset;
				DtdParser.Token token = this.GetToken(true);
				if (token != DtdParser.Token.LeftParen)
				{
					if (token != DtdParser.Token.ANY)
					{
						if (token != DtdParser.Token.EMPTY)
						{
							goto IL_0181;
						}
						schemaElementDecl.ContentValidator = ContentValidator.Empty;
					}
					else
					{
						schemaElementDecl.ContentValidator = ContentValidator.Any;
					}
				}
				else
				{
					int num = this.currentEntityId;
					DtdParser.Token token2 = this.GetToken(false);
					if (token2 != DtdParser.Token.None)
					{
						if (token2 != DtdParser.Token.PCDATA)
						{
							goto IL_0181;
						}
						ParticleContentValidator particleContentValidator = new ParticleContentValidator(XmlSchemaContentType.Mixed);
						particleContentValidator.Start();
						particleContentValidator.OpenGroup();
						this.ParseElementMixedContent(particleContentValidator, num);
						schemaElementDecl.ContentValidator = particleContentValidator.Finish(true);
					}
					else
					{
						ParticleContentValidator particleContentValidator2 = new ParticleContentValidator(XmlSchemaContentType.ElementOnly);
						particleContentValidator2.Start();
						particleContentValidator2.OpenGroup();
						this.ParseElementOnlyContent(particleContentValidator2, num);
						schemaElementDecl.ContentValidator = particleContentValidator2.Finish(true);
					}
				}
				if (this.GetToken(false) != DtdParser.Token.GreaterThan)
				{
					this.ThrowUnexpectedToken(this.curPos, ">");
				}
				return;
			}
			IL_0181:
			this.OnUnexpectedError();
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x0005C360 File Offset: 0x0005A560
		private void ParseElementOnlyContent(ParticleContentValidator pcv, int startParenEntityId)
		{
			Stack<DtdParser.ParseElementOnlyContent_LocalFrame> stack = new Stack<DtdParser.ParseElementOnlyContent_LocalFrame>();
			DtdParser.ParseElementOnlyContent_LocalFrame parseElementOnlyContent_LocalFrame = new DtdParser.ParseElementOnlyContent_LocalFrame(startParenEntityId);
			stack.Push(parseElementOnlyContent_LocalFrame);
			for (;;)
			{
				DtdParser.Token token = this.GetToken(false);
				if (token != DtdParser.Token.QName)
				{
					if (token == DtdParser.Token.LeftParen)
					{
						pcv.OpenGroup();
						parseElementOnlyContent_LocalFrame = new DtdParser.ParseElementOnlyContent_LocalFrame(this.currentEntityId);
						stack.Push(parseElementOnlyContent_LocalFrame);
						continue;
					}
					if (token != DtdParser.Token.GreaterThan)
					{
						goto IL_0148;
					}
					this.Throw(this.curPos, "Xml_InvalidContentModel");
					goto IL_014E;
				}
				else
				{
					pcv.AddName(this.GetNameQualified(true), null);
					this.ParseHowMany(pcv);
				}
				IL_0078:
				DtdParser.Token token2 = this.GetToken(false);
				switch (token2)
				{
				case DtdParser.Token.RightParen:
					pcv.CloseGroup();
					if (this.validate && this.currentEntityId != parseElementOnlyContent_LocalFrame.startParenEntityId)
					{
						this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_ParEntityRefNesting", string.Empty);
					}
					this.ParseHowMany(pcv);
					break;
				case DtdParser.Token.GreaterThan:
					this.Throw(this.curPos, "Xml_InvalidContentModel");
					break;
				case DtdParser.Token.Or:
					if (parseElementOnlyContent_LocalFrame.parsingSchema == DtdParser.Token.Comma)
					{
						this.Throw(this.curPos, "Xml_InvalidContentModel");
					}
					pcv.AddChoice();
					parseElementOnlyContent_LocalFrame.parsingSchema = DtdParser.Token.Or;
					continue;
				default:
					if (token2 == DtdParser.Token.Comma)
					{
						if (parseElementOnlyContent_LocalFrame.parsingSchema == DtdParser.Token.Or)
						{
							this.Throw(this.curPos, "Xml_InvalidContentModel");
						}
						pcv.AddSequence();
						parseElementOnlyContent_LocalFrame.parsingSchema = DtdParser.Token.Comma;
						continue;
					}
					goto IL_0148;
				}
				IL_014E:
				stack.Pop();
				if (stack.Count > 0)
				{
					parseElementOnlyContent_LocalFrame = stack.Peek();
					goto IL_0078;
				}
				break;
				IL_0148:
				this.OnUnexpectedError();
				goto IL_014E;
			}
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x0005C4D8 File Offset: 0x0005A6D8
		private void ParseHowMany(ParticleContentValidator pcv)
		{
			switch (this.GetToken(false))
			{
			case DtdParser.Token.Star:
				pcv.AddStar();
				return;
			case DtdParser.Token.QMark:
				pcv.AddQMark();
				return;
			case DtdParser.Token.Plus:
				pcv.AddPlus();
				return;
			default:
				return;
			}
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x0005C518 File Offset: 0x0005A718
		private void ParseElementMixedContent(ParticleContentValidator pcv, int startParenEntityId)
		{
			bool flag = false;
			int num = -1;
			int num2 = this.currentEntityId;
			for (;;)
			{
				DtdParser.Token token = this.GetToken(false);
				if (token == DtdParser.Token.RightParen)
				{
					break;
				}
				if (token == DtdParser.Token.Or)
				{
					if (!flag)
					{
						flag = true;
					}
					else
					{
						pcv.AddChoice();
					}
					if (this.validate)
					{
						num = this.currentEntityId;
						if (num2 < num)
						{
							this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_ParEntityRefNesting", string.Empty);
						}
					}
					if (this.GetToken(false) == DtdParser.Token.QName)
					{
						XmlQualifiedName nameQualified = this.GetNameQualified(true);
						if (pcv.Exists(nameQualified) && this.validate)
						{
							this.SendValidationEvent(XmlSeverityType.Error, "Sch_DupElement", nameQualified.ToString());
						}
						pcv.AddName(nameQualified, null);
						if (!this.validate)
						{
							continue;
						}
						num2 = this.currentEntityId;
						if (num2 < num)
						{
							this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_ParEntityRefNesting", string.Empty);
							continue;
						}
						continue;
					}
				}
				this.OnUnexpectedError();
			}
			pcv.CloseGroup();
			if (this.validate && this.currentEntityId != startParenEntityId)
			{
				this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_ParEntityRefNesting", string.Empty);
			}
			if (this.GetToken(false) == DtdParser.Token.Star && flag)
			{
				pcv.AddStar();
				return;
			}
			if (flag)
			{
				this.ThrowUnexpectedToken(this.curPos, "*");
			}
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x0005C658 File Offset: 0x0005A858
		private void ParseEntityDecl()
		{
			bool flag = false;
			DtdParser.Token token = this.GetToken(true);
			if (token != DtdParser.Token.Name)
			{
				if (token != DtdParser.Token.Percent)
				{
					goto IL_01D6;
				}
				flag = true;
				if (this.GetToken(true) != DtdParser.Token.Name)
				{
					goto IL_01D6;
				}
			}
			XmlQualifiedName nameQualified = this.GetNameQualified(false);
			SchemaEntity schemaEntity = new SchemaEntity(nameQualified, flag);
			schemaEntity.BaseURI = this.BaseUriStr;
			schemaEntity.DeclaredURI = ((this.externalDtdBaseUri.Length == 0) ? this.documentBaseUri : this.externalDtdBaseUri);
			if (flag)
			{
				if (!this.schemaInfo.ParameterEntities.ContainsKey(nameQualified))
				{
					this.schemaInfo.ParameterEntities.Add(nameQualified, schemaEntity);
				}
			}
			else if (!this.schemaInfo.GeneralEntities.ContainsKey(nameQualified))
			{
				this.schemaInfo.GeneralEntities.Add(nameQualified, schemaEntity);
			}
			schemaEntity.DeclaredInExternal = !this.ParsingInternalSubset;
			schemaEntity.ParsingInProgress = true;
			DtdParser.Token token2 = this.GetToken(true);
			if (token2 - DtdParser.Token.PUBLIC > 1)
			{
				if (token2 != DtdParser.Token.Literal)
				{
					goto IL_01D6;
				}
				schemaEntity.Text = this.GetValue();
				schemaEntity.Line = this.literalLineInfo.lineNo;
				schemaEntity.Pos = this.literalLineInfo.linePos;
			}
			else
			{
				string text;
				string text2;
				this.ParseExternalId(token2, DtdParser.Token.EntityDecl, out text, out text2);
				schemaEntity.IsExternal = true;
				schemaEntity.Url = text2;
				schemaEntity.Pubid = text;
				if (this.GetToken(false) == DtdParser.Token.NData)
				{
					if (flag)
					{
						this.ThrowUnexpectedToken(this.curPos - 5, ">");
					}
					if (!this.whitespaceSeen)
					{
						this.Throw(this.curPos - 5, "Xml_ExpectingWhiteSpace", "NDATA");
					}
					if (this.GetToken(true) != DtdParser.Token.Name)
					{
						goto IL_01D6;
					}
					schemaEntity.NData = this.GetNameQualified(false);
					string name = schemaEntity.NData.Name;
					if (!this.schemaInfo.Notations.ContainsKey(name))
					{
						this.AddUndeclaredNotation(name);
					}
				}
			}
			if (this.GetToken(false) == DtdParser.Token.GreaterThan)
			{
				schemaEntity.ParsingInProgress = false;
				return;
			}
			IL_01D6:
			this.OnUnexpectedError();
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x0005C844 File Offset: 0x0005AA44
		private void ParseNotationDecl()
		{
			if (this.GetToken(true) != DtdParser.Token.Name)
			{
				this.OnUnexpectedError();
			}
			XmlQualifiedName nameQualified = this.GetNameQualified(false);
			SchemaNotation schemaNotation = null;
			if (!this.schemaInfo.Notations.ContainsKey(nameQualified.Name))
			{
				if (this.undeclaredNotations != null)
				{
					this.undeclaredNotations.Remove(nameQualified.Name);
				}
				schemaNotation = new SchemaNotation(nameQualified);
				this.schemaInfo.Notations.Add(schemaNotation.Name.Name, schemaNotation);
			}
			else if (this.validate)
			{
				this.SendValidationEvent(this.curPos - nameQualified.Name.Length, XmlSeverityType.Error, "Sch_DupNotation", nameQualified.Name);
			}
			DtdParser.Token token = this.GetToken(true);
			if (token == DtdParser.Token.SYSTEM || token == DtdParser.Token.PUBLIC)
			{
				string text;
				string text2;
				this.ParseExternalId(token, DtdParser.Token.NOTATION, out text, out text2);
				if (schemaNotation != null)
				{
					schemaNotation.SystemLiteral = text2;
					schemaNotation.Pubid = text;
				}
			}
			else
			{
				this.OnUnexpectedError();
			}
			if (this.GetToken(false) != DtdParser.Token.GreaterThan)
			{
				this.OnUnexpectedError();
			}
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x0005C938 File Offset: 0x0005AB38
		private void AddUndeclaredNotation(string notationName)
		{
			if (this.undeclaredNotations == null)
			{
				this.undeclaredNotations = new Dictionary<string, DtdParser.UndeclaredNotation>();
			}
			DtdParser.UndeclaredNotation undeclaredNotation = new DtdParser.UndeclaredNotation(notationName, this.LineNo, this.LinePos - notationName.Length);
			DtdParser.UndeclaredNotation undeclaredNotation2;
			if (this.undeclaredNotations.TryGetValue(notationName, out undeclaredNotation2))
			{
				undeclaredNotation.next = undeclaredNotation2.next;
				undeclaredNotation2.next = undeclaredNotation;
				return;
			}
			this.undeclaredNotations.Add(notationName, undeclaredNotation);
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x0005C9A4 File Offset: 0x0005ABA4
		private void ParseComment()
		{
			this.SaveParsingBuffer();
			try
			{
				if (this.SaveInternalSubsetValue)
				{
					this.readerAdapter.ParseComment(this.internalSubsetValueSb);
					this.internalSubsetValueSb.Append("-->");
				}
				else
				{
					this.readerAdapter.ParseComment(null);
				}
			}
			catch (XmlException ex)
			{
				if (!(ex.ResString == "Xml_UnexpectedEOF") || this.currentEntityId == 0)
				{
					throw;
				}
				this.SendValidationEvent(XmlSeverityType.Error, "Sch_ParEntityRefNesting", null);
			}
			this.LoadParsingBuffer();
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x0005CA38 File Offset: 0x0005AC38
		private void ParsePI()
		{
			this.SaveParsingBuffer();
			if (this.SaveInternalSubsetValue)
			{
				this.readerAdapter.ParsePI(this.internalSubsetValueSb);
				this.internalSubsetValueSb.Append("?>");
			}
			else
			{
				this.readerAdapter.ParsePI(null);
			}
			this.LoadParsingBuffer();
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x0005CA8C File Offset: 0x0005AC8C
		private void ParseCondSection()
		{
			int num = this.currentEntityId;
			DtdParser.Token token = this.GetToken(false);
			if (token != DtdParser.Token.IGNORE)
			{
				if (token == DtdParser.Token.INCLUDE && this.GetToken(false) == DtdParser.Token.LeftBracket)
				{
					if (this.validate && num != this.currentEntityId)
					{
						this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_ParEntityRefNesting", string.Empty);
					}
					if (this.validate)
					{
						if (this.condSectionEntityIds == null)
						{
							this.condSectionEntityIds = new int[2];
						}
						else if (this.condSectionEntityIds.Length == this.condSectionDepth)
						{
							int[] array = new int[this.condSectionEntityIds.Length * 2];
							Array.Copy(this.condSectionEntityIds, 0, array, 0, this.condSectionEntityIds.Length);
							this.condSectionEntityIds = array;
						}
						this.condSectionEntityIds[this.condSectionDepth] = num;
					}
					this.condSectionDepth++;
					return;
				}
			}
			else if (this.GetToken(false) == DtdParser.Token.LeftBracket)
			{
				if (this.validate && num != this.currentEntityId)
				{
					this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_ParEntityRefNesting", string.Empty);
				}
				if (this.GetToken(false) == DtdParser.Token.CondSectionEnd)
				{
					if (this.validate && num != this.currentEntityId)
					{
						this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_ParEntityRefNesting", string.Empty);
						return;
					}
					return;
				}
			}
			this.OnUnexpectedError();
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x0005CBD4 File Offset: 0x0005ADD4
		private void ParseExternalId(DtdParser.Token idTokenType, DtdParser.Token declType, out string publicId, out string systemId)
		{
			LineInfo lineInfo = new LineInfo(this.LineNo, this.LinePos - 6);
			publicId = null;
			systemId = null;
			if (this.GetToken(true) != DtdParser.Token.Literal)
			{
				this.ThrowUnexpectedToken(this.curPos, "\"", "'");
			}
			if (idTokenType == DtdParser.Token.SYSTEM)
			{
				systemId = this.GetValue();
				if (systemId.IndexOf('#') >= 0)
				{
					this.Throw(this.curPos - systemId.Length - 1, "Xml_FragmentId", new string[]
					{
						systemId.Substring(systemId.IndexOf('#')),
						systemId
					});
				}
				if (declType == DtdParser.Token.DOCTYPE && !this.freeFloatingDtd)
				{
					this.literalLineInfo.linePos = this.literalLineInfo.linePos + 1;
					this.readerAdapter.OnSystemId(systemId, lineInfo, this.literalLineInfo);
					return;
				}
			}
			else
			{
				publicId = this.GetValue();
				int num;
				if ((num = this.xmlCharType.IsPublicId(publicId)) >= 0)
				{
					this.ThrowInvalidChar(this.curPos - 1 - publicId.Length + num, publicId, num);
				}
				if (declType == DtdParser.Token.DOCTYPE && !this.freeFloatingDtd)
				{
					this.literalLineInfo.linePos = this.literalLineInfo.linePos + 1;
					this.readerAdapter.OnPublicId(publicId, lineInfo, this.literalLineInfo);
					if (this.GetToken(false) == DtdParser.Token.Literal)
					{
						if (!this.whitespaceSeen)
						{
							this.Throw("Xml_ExpectingWhiteSpace", new string(this.literalQuoteChar, 1), this.literalLineInfo.lineNo, this.literalLineInfo.linePos);
						}
						systemId = this.GetValue();
						this.literalLineInfo.linePos = this.literalLineInfo.linePos + 1;
						this.readerAdapter.OnSystemId(systemId, lineInfo, this.literalLineInfo);
						return;
					}
					this.ThrowUnexpectedToken(this.curPos, "\"", "'");
					return;
				}
				else
				{
					if (this.GetToken(false) == DtdParser.Token.Literal)
					{
						if (!this.whitespaceSeen)
						{
							this.Throw("Xml_ExpectingWhiteSpace", new string(this.literalQuoteChar, 1), this.literalLineInfo.lineNo, this.literalLineInfo.linePos);
						}
						systemId = this.GetValue();
						return;
					}
					if (declType != DtdParser.Token.NOTATION)
					{
						this.ThrowUnexpectedToken(this.curPos, "\"", "'");
					}
				}
			}
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x0005CE08 File Offset: 0x0005B008
		private DtdParser.Token GetToken(bool needWhiteSpace)
		{
			this.whitespaceSeen = false;
			for (;;)
			{
				char c = this.chars[this.curPos];
				if (c <= '\r')
				{
					if (c != '\0')
					{
						switch (c)
						{
						case '\t':
							goto IL_014D;
						case '\n':
							this.whitespaceSeen = true;
							this.curPos++;
							this.readerAdapter.OnNewLine(this.curPos);
							continue;
						case '\r':
							this.whitespaceSeen = true;
							if (this.chars[this.curPos + 1] == '\n')
							{
								if (this.Normalize)
								{
									this.SaveParsingBuffer();
									IDtdParserAdapter dtdParserAdapter = this.readerAdapter;
									int currentPosition = dtdParserAdapter.CurrentPosition;
									dtdParserAdapter.CurrentPosition = currentPosition + 1;
								}
								this.curPos += 2;
							}
							else
							{
								if (this.curPos + 1 >= this.charsUsed && !this.readerAdapter.IsEof)
								{
									goto IL_0388;
								}
								this.chars[this.curPos] = '\n';
								this.curPos++;
							}
							this.readerAdapter.OnNewLine(this.curPos);
							continue;
						}
						break;
					}
					if (this.curPos != this.charsUsed)
					{
						this.ThrowInvalidChar(this.chars, this.charsUsed, this.curPos);
						goto IL_0388;
					}
					goto IL_0388;
				}
				else if (c != ' ')
				{
					if (c != '%')
					{
						break;
					}
					if (this.charsUsed - this.curPos < 2)
					{
						goto IL_0388;
					}
					if (this.xmlCharType.IsWhiteSpace(this.chars[this.curPos + 1]))
					{
						break;
					}
					if (this.IgnoreEntityReferences)
					{
						this.curPos++;
						continue;
					}
					this.HandleEntityReference(true, false, false);
					continue;
				}
				IL_014D:
				this.whitespaceSeen = true;
				this.curPos++;
				continue;
				IL_0388:
				if ((this.readerAdapter.IsEof || this.ReadData() == 0) && !this.HandleEntityEnd(false))
				{
					if (this.scanningFunction == DtdParser.ScanningFunction.SubsetContent)
					{
						return DtdParser.Token.Eof;
					}
					this.Throw(this.curPos, "Xml_IncompleteDtdContent");
				}
			}
			if (needWhiteSpace && !this.whitespaceSeen && this.scanningFunction != DtdParser.ScanningFunction.ParamEntitySpace)
			{
				this.Throw(this.curPos, "Xml_ExpectingWhiteSpace", this.ParseUnexpectedToken(this.curPos));
			}
			this.tokenStartPos = this.curPos;
			for (;;)
			{
				switch (this.scanningFunction)
				{
				case DtdParser.ScanningFunction.SubsetContent:
					goto IL_02A9;
				case DtdParser.ScanningFunction.Name:
					goto IL_0294;
				case DtdParser.ScanningFunction.QName:
					goto IL_029B;
				case DtdParser.ScanningFunction.Nmtoken:
					goto IL_02A2;
				case DtdParser.ScanningFunction.Doctype1:
					goto IL_02B0;
				case DtdParser.ScanningFunction.Doctype2:
					goto IL_02B7;
				case DtdParser.ScanningFunction.Element1:
					goto IL_02BE;
				case DtdParser.ScanningFunction.Element2:
					goto IL_02C5;
				case DtdParser.ScanningFunction.Element3:
					goto IL_02CC;
				case DtdParser.ScanningFunction.Element4:
					goto IL_02D3;
				case DtdParser.ScanningFunction.Element5:
					goto IL_02DA;
				case DtdParser.ScanningFunction.Element6:
					goto IL_02E1;
				case DtdParser.ScanningFunction.Element7:
					goto IL_02E8;
				case DtdParser.ScanningFunction.Attlist1:
					goto IL_02EF;
				case DtdParser.ScanningFunction.Attlist2:
					goto IL_02F6;
				case DtdParser.ScanningFunction.Attlist3:
					goto IL_02FD;
				case DtdParser.ScanningFunction.Attlist4:
					goto IL_0304;
				case DtdParser.ScanningFunction.Attlist5:
					goto IL_030B;
				case DtdParser.ScanningFunction.Attlist6:
					goto IL_0312;
				case DtdParser.ScanningFunction.Attlist7:
					goto IL_0319;
				case DtdParser.ScanningFunction.Entity1:
					goto IL_033C;
				case DtdParser.ScanningFunction.Entity2:
					goto IL_0343;
				case DtdParser.ScanningFunction.Entity3:
					goto IL_034A;
				case DtdParser.ScanningFunction.Notation1:
					goto IL_0320;
				case DtdParser.ScanningFunction.CondSection1:
					goto IL_0351;
				case DtdParser.ScanningFunction.CondSection2:
					goto IL_0358;
				case DtdParser.ScanningFunction.CondSection3:
					goto IL_035F;
				case DtdParser.ScanningFunction.SystemId:
					goto IL_0327;
				case DtdParser.ScanningFunction.PublicId1:
					goto IL_032E;
				case DtdParser.ScanningFunction.PublicId2:
					goto IL_0335;
				case DtdParser.ScanningFunction.ClosingTag:
					goto IL_0366;
				case DtdParser.ScanningFunction.ParamEntitySpace:
					this.whitespaceSeen = true;
					this.scanningFunction = this.savedScanningFunction;
					continue;
				}
				break;
			}
			return DtdParser.Token.None;
			IL_0294:
			return this.ScanNameExpected();
			IL_029B:
			return this.ScanQNameExpected();
			IL_02A2:
			return this.ScanNmtokenExpected();
			IL_02A9:
			return this.ScanSubsetContent();
			IL_02B0:
			return this.ScanDoctype1();
			IL_02B7:
			return this.ScanDoctype2();
			IL_02BE:
			return this.ScanElement1();
			IL_02C5:
			return this.ScanElement2();
			IL_02CC:
			return this.ScanElement3();
			IL_02D3:
			return this.ScanElement4();
			IL_02DA:
			return this.ScanElement5();
			IL_02E1:
			return this.ScanElement6();
			IL_02E8:
			return this.ScanElement7();
			IL_02EF:
			return this.ScanAttlist1();
			IL_02F6:
			return this.ScanAttlist2();
			IL_02FD:
			return this.ScanAttlist3();
			IL_0304:
			return this.ScanAttlist4();
			IL_030B:
			return this.ScanAttlist5();
			IL_0312:
			return this.ScanAttlist6();
			IL_0319:
			return this.ScanAttlist7();
			IL_0320:
			return this.ScanNotation1();
			IL_0327:
			return this.ScanSystemId();
			IL_032E:
			return this.ScanPublicId1();
			IL_0335:
			return this.ScanPublicId2();
			IL_033C:
			return this.ScanEntity1();
			IL_0343:
			return this.ScanEntity2();
			IL_034A:
			return this.ScanEntity3();
			IL_0351:
			return this.ScanCondSection1();
			IL_0358:
			return this.ScanCondSection2();
			IL_035F:
			return this.ScanCondSection3();
			IL_0366:
			return this.ScanClosingTag();
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x0005D1E4 File Offset: 0x0005B3E4
		private DtdParser.Token ScanSubsetContent()
		{
			for (;;)
			{
				char c = this.chars[this.curPos];
				if (c != '<')
				{
					if (c == ']')
					{
						if (this.charsUsed - this.curPos < 2 && !this.readerAdapter.IsEof)
						{
							goto IL_0513;
						}
						if (this.chars[this.curPos + 1] != ']')
						{
							goto Block_40;
						}
						if (this.charsUsed - this.curPos < 3 && !this.readerAdapter.IsEof)
						{
							goto IL_0513;
						}
						if (this.chars[this.curPos + 1] == ']' && this.chars[this.curPos + 2] == '>')
						{
							goto Block_43;
						}
					}
					if (this.charsUsed - this.curPos != 0)
					{
						this.Throw(this.curPos, "Xml_ExpectDtdMarkup");
					}
				}
				else
				{
					char c2 = this.chars[this.curPos + 1];
					if (c2 != '!')
					{
						if (c2 == '?')
						{
							goto IL_041B;
						}
						if (this.charsUsed - this.curPos >= 2)
						{
							goto Block_38;
						}
					}
					else
					{
						char c3 = this.chars[this.curPos + 2];
						if (c3 <= 'A')
						{
							if (c3 != '-')
							{
								if (c3 == 'A')
								{
									if (this.charsUsed - this.curPos >= 9)
									{
										goto Block_22;
									}
									goto IL_0513;
								}
							}
							else
							{
								if (this.chars[this.curPos + 3] == '-')
								{
									goto Block_35;
								}
								if (this.charsUsed - this.curPos >= 4)
								{
									this.Throw(this.curPos, "Xml_ExpectDtdMarkup");
									goto IL_0513;
								}
								goto IL_0513;
							}
						}
						else if (c3 != 'E')
						{
							if (c3 != 'N')
							{
								if (c3 == '[')
								{
									goto IL_038A;
								}
							}
							else
							{
								if (this.charsUsed - this.curPos >= 10)
								{
									goto Block_28;
								}
								goto IL_0513;
							}
						}
						else if (this.chars[this.curPos + 3] == 'L')
						{
							if (this.charsUsed - this.curPos >= 9)
							{
								break;
							}
							goto IL_0513;
						}
						else if (this.chars[this.curPos + 3] == 'N')
						{
							if (this.charsUsed - this.curPos >= 8)
							{
								goto Block_17;
							}
							goto IL_0513;
						}
						else
						{
							if (this.charsUsed - this.curPos >= 4)
							{
								goto Block_21;
							}
							goto IL_0513;
						}
						if (this.charsUsed - this.curPos >= 3)
						{
							this.Throw(this.curPos + 2, "Xml_ExpectDtdMarkup");
						}
					}
				}
				IL_0513:
				if (this.ReadData() == 0)
				{
					this.Throw(this.charsUsed, "Xml_IncompleteDtdContent");
				}
			}
			if (this.chars[this.curPos + 4] != 'E' || this.chars[this.curPos + 5] != 'M' || this.chars[this.curPos + 6] != 'E' || this.chars[this.curPos + 7] != 'N' || this.chars[this.curPos + 8] != 'T')
			{
				this.Throw(this.curPos, "Xml_ExpectDtdMarkup");
			}
			this.curPos += 9;
			this.scanningFunction = DtdParser.ScanningFunction.QName;
			this.nextScaningFunction = DtdParser.ScanningFunction.Element1;
			return DtdParser.Token.ElementDecl;
			Block_17:
			if (this.chars[this.curPos + 4] != 'T' || this.chars[this.curPos + 5] != 'I' || this.chars[this.curPos + 6] != 'T' || this.chars[this.curPos + 7] != 'Y')
			{
				this.Throw(this.curPos, "Xml_ExpectDtdMarkup");
			}
			this.curPos += 8;
			this.scanningFunction = DtdParser.ScanningFunction.Entity1;
			return DtdParser.Token.EntityDecl;
			Block_21:
			this.Throw(this.curPos, "Xml_ExpectDtdMarkup");
			return DtdParser.Token.None;
			Block_22:
			if (this.chars[this.curPos + 3] != 'T' || this.chars[this.curPos + 4] != 'T' || this.chars[this.curPos + 5] != 'L' || this.chars[this.curPos + 6] != 'I' || this.chars[this.curPos + 7] != 'S' || this.chars[this.curPos + 8] != 'T')
			{
				this.Throw(this.curPos, "Xml_ExpectDtdMarkup");
			}
			this.curPos += 9;
			this.scanningFunction = DtdParser.ScanningFunction.QName;
			this.nextScaningFunction = DtdParser.ScanningFunction.Attlist1;
			return DtdParser.Token.AttlistDecl;
			Block_28:
			if (this.chars[this.curPos + 3] != 'O' || this.chars[this.curPos + 4] != 'T' || this.chars[this.curPos + 5] != 'A' || this.chars[this.curPos + 6] != 'T' || this.chars[this.curPos + 7] != 'I' || this.chars[this.curPos + 8] != 'O' || this.chars[this.curPos + 9] != 'N')
			{
				this.Throw(this.curPos, "Xml_ExpectDtdMarkup");
			}
			this.curPos += 10;
			this.scanningFunction = DtdParser.ScanningFunction.Name;
			this.nextScaningFunction = DtdParser.ScanningFunction.Notation1;
			return DtdParser.Token.NotationDecl;
			IL_038A:
			this.curPos += 3;
			this.scanningFunction = DtdParser.ScanningFunction.CondSection1;
			return DtdParser.Token.CondSectionStart;
			Block_35:
			this.curPos += 4;
			return DtdParser.Token.Comment;
			IL_041B:
			this.curPos += 2;
			return DtdParser.Token.PI;
			Block_38:
			this.Throw(this.curPos, "Xml_ExpectDtdMarkup");
			return DtdParser.Token.None;
			Block_40:
			this.curPos++;
			this.scanningFunction = DtdParser.ScanningFunction.ClosingTag;
			return DtdParser.Token.RightBracket;
			Block_43:
			this.curPos += 3;
			return DtdParser.Token.CondSectionEnd;
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x0005D724 File Offset: 0x0005B924
		private DtdParser.Token ScanNameExpected()
		{
			this.ScanName();
			this.scanningFunction = this.nextScaningFunction;
			return DtdParser.Token.Name;
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x0005D73A File Offset: 0x0005B93A
		private DtdParser.Token ScanQNameExpected()
		{
			this.ScanQName();
			this.scanningFunction = this.nextScaningFunction;
			return DtdParser.Token.QName;
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x0005D750 File Offset: 0x0005B950
		private DtdParser.Token ScanNmtokenExpected()
		{
			this.ScanNmtoken();
			this.scanningFunction = this.nextScaningFunction;
			return DtdParser.Token.Nmtoken;
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x0005D768 File Offset: 0x0005B968
		private DtdParser.Token ScanDoctype1()
		{
			char c = this.chars[this.curPos];
			if (c <= 'P')
			{
				if (c == '>')
				{
					this.curPos++;
					this.scanningFunction = DtdParser.ScanningFunction.SubsetContent;
					return DtdParser.Token.GreaterThan;
				}
				if (c == 'P')
				{
					if (!this.EatPublicKeyword())
					{
						this.Throw(this.curPos, "Xml_ExpectExternalOrClose");
					}
					this.nextScaningFunction = DtdParser.ScanningFunction.Doctype2;
					this.scanningFunction = DtdParser.ScanningFunction.PublicId1;
					return DtdParser.Token.PUBLIC;
				}
			}
			else
			{
				if (c == 'S')
				{
					if (!this.EatSystemKeyword())
					{
						this.Throw(this.curPos, "Xml_ExpectExternalOrClose");
					}
					this.nextScaningFunction = DtdParser.ScanningFunction.Doctype2;
					this.scanningFunction = DtdParser.ScanningFunction.SystemId;
					return DtdParser.Token.SYSTEM;
				}
				if (c == '[')
				{
					this.curPos++;
					this.scanningFunction = DtdParser.ScanningFunction.SubsetContent;
					return DtdParser.Token.LeftBracket;
				}
			}
			this.Throw(this.curPos, "Xml_ExpectExternalOrClose");
			return DtdParser.Token.None;
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x0005D844 File Offset: 0x0005BA44
		private DtdParser.Token ScanDoctype2()
		{
			char c = this.chars[this.curPos];
			if (c == '>')
			{
				this.curPos++;
				this.scanningFunction = DtdParser.ScanningFunction.SubsetContent;
				return DtdParser.Token.GreaterThan;
			}
			if (c == '[')
			{
				this.curPos++;
				this.scanningFunction = DtdParser.ScanningFunction.SubsetContent;
				return DtdParser.Token.LeftBracket;
			}
			this.Throw(this.curPos, "Xml_ExpectSubOrClose");
			return DtdParser.Token.None;
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x0005D8AC File Offset: 0x0005BAAC
		private DtdParser.Token ScanClosingTag()
		{
			if (this.chars[this.curPos] != '>')
			{
				this.ThrowUnexpectedToken(this.curPos, ">");
			}
			this.curPos++;
			this.scanningFunction = DtdParser.ScanningFunction.SubsetContent;
			return DtdParser.Token.GreaterThan;
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x0005D8E8 File Offset: 0x0005BAE8
		private DtdParser.Token ScanElement1()
		{
			for (;;)
			{
				char c = this.chars[this.curPos];
				if (c != '(')
				{
					if (c != 'A')
					{
						if (c != 'E')
						{
							goto IL_010A;
						}
						if (this.charsUsed - this.curPos >= 5)
						{
							if (this.chars[this.curPos + 1] == 'M' && this.chars[this.curPos + 2] == 'P' && this.chars[this.curPos + 3] == 'T' && this.chars[this.curPos + 4] == 'Y')
							{
								goto Block_7;
							}
							goto IL_010A;
						}
					}
					else if (this.charsUsed - this.curPos >= 3)
					{
						if (this.chars[this.curPos + 1] == 'N' && this.chars[this.curPos + 2] == 'Y')
						{
							goto Block_10;
						}
						goto IL_010A;
					}
					IL_011B:
					if (this.ReadData() == 0)
					{
						this.Throw(this.curPos, "Xml_IncompleteDtdContent");
						continue;
					}
					continue;
					IL_010A:
					this.Throw(this.curPos, "Xml_InvalidContentModel");
					goto IL_011B;
				}
				break;
			}
			this.scanningFunction = DtdParser.ScanningFunction.Element2;
			this.curPos++;
			return DtdParser.Token.LeftParen;
			Block_7:
			this.curPos += 5;
			this.scanningFunction = DtdParser.ScanningFunction.ClosingTag;
			return DtdParser.Token.EMPTY;
			Block_10:
			this.curPos += 3;
			this.scanningFunction = DtdParser.ScanningFunction.ClosingTag;
			return DtdParser.Token.ANY;
		}

		// Token: 0x06001573 RID: 5491 RVA: 0x0005DA30 File Offset: 0x0005BC30
		private DtdParser.Token ScanElement2()
		{
			if (this.chars[this.curPos] == '#')
			{
				while (this.charsUsed - this.curPos < 7)
				{
					if (this.ReadData() == 0)
					{
						this.Throw(this.curPos, "Xml_IncompleteDtdContent");
					}
				}
				if (this.chars[this.curPos + 1] == 'P' && this.chars[this.curPos + 2] == 'C' && this.chars[this.curPos + 3] == 'D' && this.chars[this.curPos + 4] == 'A' && this.chars[this.curPos + 5] == 'T' && this.chars[this.curPos + 6] == 'A')
				{
					this.curPos += 7;
					this.scanningFunction = DtdParser.ScanningFunction.Element6;
					return DtdParser.Token.PCDATA;
				}
				this.Throw(this.curPos + 1, "Xml_ExpectPcData");
			}
			this.scanningFunction = DtdParser.ScanningFunction.Element3;
			return DtdParser.Token.None;
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x0005DB24 File Offset: 0x0005BD24
		private DtdParser.Token ScanElement3()
		{
			char c = this.chars[this.curPos];
			if (c == '(')
			{
				this.curPos++;
				return DtdParser.Token.LeftParen;
			}
			if (c != '>')
			{
				this.ScanQName();
				this.scanningFunction = DtdParser.ScanningFunction.Element4;
				return DtdParser.Token.QName;
			}
			this.curPos++;
			this.scanningFunction = DtdParser.ScanningFunction.SubsetContent;
			return DtdParser.Token.GreaterThan;
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x0005DB84 File Offset: 0x0005BD84
		private DtdParser.Token ScanElement4()
		{
			this.scanningFunction = DtdParser.ScanningFunction.Element5;
			char c = this.chars[this.curPos];
			DtdParser.Token token;
			if (c != '*')
			{
				if (c != '+')
				{
					if (c != '?')
					{
						return DtdParser.Token.None;
					}
					token = DtdParser.Token.QMark;
				}
				else
				{
					token = DtdParser.Token.Plus;
				}
			}
			else
			{
				token = DtdParser.Token.Star;
			}
			if (this.whitespaceSeen)
			{
				this.Throw(this.curPos, "Xml_ExpectNoWhitespace");
			}
			this.curPos++;
			return token;
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x0005DBF4 File Offset: 0x0005BDF4
		private DtdParser.Token ScanElement5()
		{
			char c = this.chars[this.curPos];
			if (c <= ',')
			{
				if (c == ')')
				{
					this.curPos++;
					this.scanningFunction = DtdParser.ScanningFunction.Element4;
					return DtdParser.Token.RightParen;
				}
				if (c == ',')
				{
					this.curPos++;
					this.scanningFunction = DtdParser.ScanningFunction.Element3;
					return DtdParser.Token.Comma;
				}
			}
			else
			{
				if (c == '>')
				{
					this.curPos++;
					this.scanningFunction = DtdParser.ScanningFunction.SubsetContent;
					return DtdParser.Token.GreaterThan;
				}
				if (c == '|')
				{
					this.curPos++;
					this.scanningFunction = DtdParser.ScanningFunction.Element3;
					return DtdParser.Token.Or;
				}
			}
			this.Throw(this.curPos, "Xml_ExpectOp");
			return DtdParser.Token.None;
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x0005DCA0 File Offset: 0x0005BEA0
		private DtdParser.Token ScanElement6()
		{
			char c = this.chars[this.curPos];
			if (c == ')')
			{
				this.curPos++;
				this.scanningFunction = DtdParser.ScanningFunction.Element7;
				return DtdParser.Token.RightParen;
			}
			if (c != '|')
			{
				this.ThrowUnexpectedToken(this.curPos, ")", "|");
				return DtdParser.Token.None;
			}
			this.curPos++;
			this.nextScaningFunction = DtdParser.ScanningFunction.Element6;
			this.scanningFunction = DtdParser.ScanningFunction.QName;
			return DtdParser.Token.Or;
		}

		// Token: 0x06001578 RID: 5496 RVA: 0x0005DD18 File Offset: 0x0005BF18
		private DtdParser.Token ScanElement7()
		{
			this.scanningFunction = DtdParser.ScanningFunction.ClosingTag;
			if (this.chars[this.curPos] == '*' && !this.whitespaceSeen)
			{
				this.curPos++;
				return DtdParser.Token.Star;
			}
			return DtdParser.Token.None;
		}

		// Token: 0x06001579 RID: 5497 RVA: 0x0005DD50 File Offset: 0x0005BF50
		private DtdParser.Token ScanAttlist1()
		{
			char c = this.chars[this.curPos];
			if (c == '>')
			{
				this.curPos++;
				this.scanningFunction = DtdParser.ScanningFunction.SubsetContent;
				return DtdParser.Token.GreaterThan;
			}
			if (!this.whitespaceSeen)
			{
				this.Throw(this.curPos, "Xml_ExpectingWhiteSpace", this.ParseUnexpectedToken(this.curPos));
			}
			this.ScanQName();
			this.scanningFunction = DtdParser.ScanningFunction.Attlist2;
			return DtdParser.Token.QName;
		}

		// Token: 0x0600157A RID: 5498 RVA: 0x0005DDC0 File Offset: 0x0005BFC0
		private DtdParser.Token ScanAttlist2()
		{
			for (;;)
			{
				char c = this.chars[this.curPos];
				if (c <= 'C')
				{
					if (c == '(')
					{
						break;
					}
					if (c != 'C')
					{
						goto IL_044E;
					}
					if (this.charsUsed - this.curPos >= 5)
					{
						goto Block_6;
					}
				}
				else if (c != 'E')
				{
					if (c != 'I')
					{
						if (c != 'N')
						{
							goto IL_044E;
						}
						if (this.charsUsed - this.curPos >= 8 || this.readerAdapter.IsEof)
						{
							char c2 = this.chars[this.curPos + 1];
							if (c2 == 'M')
							{
								goto IL_0390;
							}
							if (c2 == 'O')
							{
								goto Block_24;
							}
							this.Throw(this.curPos, "Xml_InvalidAttributeType");
						}
					}
					else if (this.charsUsed - this.curPos >= 6)
					{
						goto Block_17;
					}
				}
				else if (this.charsUsed - this.curPos >= 9)
				{
					this.scanningFunction = DtdParser.ScanningFunction.Attlist6;
					if (this.chars[this.curPos + 1] != 'N' || this.chars[this.curPos + 2] != 'T' || this.chars[this.curPos + 3] != 'I' || this.chars[this.curPos + 4] != 'T')
					{
						this.Throw(this.curPos, "Xml_InvalidAttributeType");
					}
					char c3 = this.chars[this.curPos + 5];
					if (c3 == 'I')
					{
						goto IL_017C;
					}
					if (c3 == 'Y')
					{
						goto IL_01C3;
					}
					this.Throw(this.curPos, "Xml_InvalidAttributeType");
				}
				IL_045F:
				if (this.ReadData() == 0)
				{
					this.Throw(this.curPos, "Xml_IncompleteDtdContent");
					continue;
				}
				continue;
				IL_044E:
				this.Throw(this.curPos, "Xml_InvalidAttributeType");
				goto IL_045F;
			}
			this.curPos++;
			this.scanningFunction = DtdParser.ScanningFunction.Nmtoken;
			this.nextScaningFunction = DtdParser.ScanningFunction.Attlist5;
			return DtdParser.Token.LeftParen;
			Block_6:
			if (this.chars[this.curPos + 1] != 'D' || this.chars[this.curPos + 2] != 'A' || this.chars[this.curPos + 3] != 'T' || this.chars[this.curPos + 4] != 'A')
			{
				this.Throw(this.curPos, "Xml_InvalidAttributeType1");
			}
			this.curPos += 5;
			this.scanningFunction = DtdParser.ScanningFunction.Attlist6;
			return DtdParser.Token.CDATA;
			IL_017C:
			if (this.chars[this.curPos + 6] != 'E' || this.chars[this.curPos + 7] != 'S')
			{
				this.Throw(this.curPos, "Xml_InvalidAttributeType");
			}
			this.curPos += 8;
			return DtdParser.Token.ENTITIES;
			IL_01C3:
			this.curPos += 6;
			return DtdParser.Token.ENTITY;
			Block_17:
			this.scanningFunction = DtdParser.ScanningFunction.Attlist6;
			if (this.chars[this.curPos + 1] != 'D')
			{
				this.Throw(this.curPos, "Xml_InvalidAttributeType");
			}
			if (this.chars[this.curPos + 2] != 'R')
			{
				this.curPos += 2;
				return DtdParser.Token.ID;
			}
			if (this.chars[this.curPos + 3] != 'E' || this.chars[this.curPos + 4] != 'F')
			{
				this.Throw(this.curPos, "Xml_InvalidAttributeType");
			}
			if (this.chars[this.curPos + 5] != 'S')
			{
				this.curPos += 5;
				return DtdParser.Token.IDREF;
			}
			this.curPos += 6;
			return DtdParser.Token.IDREFS;
			Block_24:
			if (this.chars[this.curPos + 2] != 'T' || this.chars[this.curPos + 3] != 'A' || this.chars[this.curPos + 4] != 'T' || this.chars[this.curPos + 5] != 'I' || this.chars[this.curPos + 6] != 'O' || this.chars[this.curPos + 7] != 'N')
			{
				this.Throw(this.curPos, "Xml_InvalidAttributeType");
			}
			this.curPos += 8;
			this.scanningFunction = DtdParser.ScanningFunction.Attlist3;
			return DtdParser.Token.NOTATION;
			IL_0390:
			if (this.chars[this.curPos + 2] != 'T' || this.chars[this.curPos + 3] != 'O' || this.chars[this.curPos + 4] != 'K' || this.chars[this.curPos + 5] != 'E' || this.chars[this.curPos + 6] != 'N')
			{
				this.Throw(this.curPos, "Xml_InvalidAttributeType");
			}
			this.scanningFunction = DtdParser.ScanningFunction.Attlist6;
			if (this.chars[this.curPos + 7] == 'S')
			{
				this.curPos += 8;
				return DtdParser.Token.NMTOKENS;
			}
			this.curPos += 7;
			return DtdParser.Token.NMTOKEN;
		}

		// Token: 0x0600157B RID: 5499 RVA: 0x0005E24C File Offset: 0x0005C44C
		private DtdParser.Token ScanAttlist3()
		{
			if (this.chars[this.curPos] == '(')
			{
				this.curPos++;
				this.scanningFunction = DtdParser.ScanningFunction.Name;
				this.nextScaningFunction = DtdParser.ScanningFunction.Attlist4;
				return DtdParser.Token.LeftParen;
			}
			this.ThrowUnexpectedToken(this.curPos, "(");
			return DtdParser.Token.None;
		}

		// Token: 0x0600157C RID: 5500 RVA: 0x0005E2A0 File Offset: 0x0005C4A0
		private DtdParser.Token ScanAttlist4()
		{
			char c = this.chars[this.curPos];
			if (c == ')')
			{
				this.curPos++;
				this.scanningFunction = DtdParser.ScanningFunction.Attlist6;
				return DtdParser.Token.RightParen;
			}
			if (c != '|')
			{
				this.ThrowUnexpectedToken(this.curPos, ")", "|");
				return DtdParser.Token.None;
			}
			this.curPos++;
			this.scanningFunction = DtdParser.ScanningFunction.Name;
			this.nextScaningFunction = DtdParser.ScanningFunction.Attlist4;
			return DtdParser.Token.Or;
		}

		// Token: 0x0600157D RID: 5501 RVA: 0x0005E318 File Offset: 0x0005C518
		private DtdParser.Token ScanAttlist5()
		{
			char c = this.chars[this.curPos];
			if (c == ')')
			{
				this.curPos++;
				this.scanningFunction = DtdParser.ScanningFunction.Attlist6;
				return DtdParser.Token.RightParen;
			}
			if (c != '|')
			{
				this.ThrowUnexpectedToken(this.curPos, ")", "|");
				return DtdParser.Token.None;
			}
			this.curPos++;
			this.scanningFunction = DtdParser.ScanningFunction.Nmtoken;
			this.nextScaningFunction = DtdParser.ScanningFunction.Attlist5;
			return DtdParser.Token.Or;
		}

		// Token: 0x0600157E RID: 5502 RVA: 0x0005E390 File Offset: 0x0005C590
		private DtdParser.Token ScanAttlist6()
		{
			for (;;)
			{
				char c = this.chars[this.curPos];
				if (c == '"')
				{
					break;
				}
				if (c != '#')
				{
					if (c == '\'')
					{
						break;
					}
					this.Throw(this.curPos, "Xml_ExpectAttType");
				}
				else if (this.charsUsed - this.curPos >= 6)
				{
					char c2 = this.chars[this.curPos + 1];
					if (c2 == 'F')
					{
						goto IL_01E1;
					}
					if (c2 != 'I')
					{
						if (c2 == 'R')
						{
							if (this.charsUsed - this.curPos >= 9)
							{
								goto Block_6;
							}
						}
						else
						{
							this.Throw(this.curPos, "Xml_ExpectAttType");
						}
					}
					else if (this.charsUsed - this.curPos >= 8)
					{
						goto Block_13;
					}
				}
				if (this.ReadData() == 0)
				{
					this.Throw(this.curPos, "Xml_IncompleteDtdContent");
				}
			}
			this.ScanLiteral(DtdParser.LiteralType.AttributeValue);
			this.scanningFunction = DtdParser.ScanningFunction.Attlist1;
			return DtdParser.Token.Literal;
			Block_6:
			if (this.chars[this.curPos + 2] != 'E' || this.chars[this.curPos + 3] != 'Q' || this.chars[this.curPos + 4] != 'U' || this.chars[this.curPos + 5] != 'I' || this.chars[this.curPos + 6] != 'R' || this.chars[this.curPos + 7] != 'E' || this.chars[this.curPos + 8] != 'D')
			{
				this.Throw(this.curPos, "Xml_ExpectAttType");
			}
			this.curPos += 9;
			this.scanningFunction = DtdParser.ScanningFunction.Attlist1;
			return DtdParser.Token.REQUIRED;
			Block_13:
			if (this.chars[this.curPos + 2] != 'M' || this.chars[this.curPos + 3] != 'P' || this.chars[this.curPos + 4] != 'L' || this.chars[this.curPos + 5] != 'I' || this.chars[this.curPos + 6] != 'E' || this.chars[this.curPos + 7] != 'D')
			{
				this.Throw(this.curPos, "Xml_ExpectAttType");
			}
			this.curPos += 8;
			this.scanningFunction = DtdParser.ScanningFunction.Attlist1;
			return DtdParser.Token.IMPLIED;
			IL_01E1:
			if (this.chars[this.curPos + 2] != 'I' || this.chars[this.curPos + 3] != 'X' || this.chars[this.curPos + 4] != 'E' || this.chars[this.curPos + 5] != 'D')
			{
				this.Throw(this.curPos, "Xml_ExpectAttType");
			}
			this.curPos += 6;
			this.scanningFunction = DtdParser.ScanningFunction.Attlist7;
			return DtdParser.Token.FIXED;
		}

		// Token: 0x0600157F RID: 5503 RVA: 0x0005E638 File Offset: 0x0005C838
		private DtdParser.Token ScanAttlist7()
		{
			char c = this.chars[this.curPos];
			if (c == '"' || c == '\'')
			{
				this.ScanLiteral(DtdParser.LiteralType.AttributeValue);
				this.scanningFunction = DtdParser.ScanningFunction.Attlist1;
				return DtdParser.Token.Literal;
			}
			this.ThrowUnexpectedToken(this.curPos, "\"", "'");
			return DtdParser.Token.None;
		}

		// Token: 0x06001580 RID: 5504 RVA: 0x0005E688 File Offset: 0x0005C888
		private unsafe DtdParser.Token ScanLiteral(DtdParser.LiteralType literalType)
		{
			char c = this.chars[this.curPos];
			char c2 = ((literalType == DtdParser.LiteralType.AttributeValue) ? ' ' : '\n');
			int num = this.currentEntityId;
			this.literalLineInfo.Set(this.LineNo, this.LinePos);
			this.curPos++;
			this.tokenStartPos = this.curPos;
			this.stringBuilder.Length = 0;
			for (;;)
			{
				if ((this.xmlCharType.charProperties[this.chars[this.curPos]] & 128) == 0 || this.chars[this.curPos] == '%')
				{
					if (this.chars[this.curPos] == c && this.currentEntityId == num)
					{
						break;
					}
					int num2 = this.curPos - this.tokenStartPos;
					if (num2 > 0)
					{
						this.stringBuilder.Append(this.chars, this.tokenStartPos, num2);
						this.tokenStartPos = this.curPos;
					}
					char c3 = this.chars[this.curPos];
					if (c3 <= '\'')
					{
						switch (c3)
						{
						case '\t':
							if (literalType == DtdParser.LiteralType.AttributeValue && this.Normalize)
							{
								this.stringBuilder.Append(' ');
								this.tokenStartPos++;
							}
							this.curPos++;
							continue;
						case '\n':
							this.curPos++;
							if (this.Normalize)
							{
								this.stringBuilder.Append(c2);
								this.tokenStartPos = this.curPos;
							}
							this.readerAdapter.OnNewLine(this.curPos);
							continue;
						case '\v':
						case '\f':
							goto IL_054E;
						case '\r':
							if (this.chars[this.curPos + 1] == '\n')
							{
								if (this.Normalize)
								{
									if (literalType == DtdParser.LiteralType.AttributeValue)
									{
										this.stringBuilder.Append(this.readerAdapter.IsEntityEolNormalized ? "  " : " ");
									}
									else
									{
										this.stringBuilder.Append(this.readerAdapter.IsEntityEolNormalized ? "\r\n" : "\n");
									}
									this.tokenStartPos = this.curPos + 2;
									this.SaveParsingBuffer();
									IDtdParserAdapter dtdParserAdapter = this.readerAdapter;
									int currentPosition = dtdParserAdapter.CurrentPosition;
									dtdParserAdapter.CurrentPosition = currentPosition + 1;
								}
								this.curPos += 2;
							}
							else
							{
								if (this.curPos + 1 == this.charsUsed)
								{
									goto IL_05D4;
								}
								this.curPos++;
								if (this.Normalize)
								{
									this.stringBuilder.Append(c2);
									this.tokenStartPos = this.curPos;
								}
							}
							this.readerAdapter.OnNewLine(this.curPos);
							continue;
						default:
							switch (c3)
							{
							case '"':
							case '\'':
								break;
							case '#':
							case '$':
								goto IL_054E;
							case '%':
								if (literalType != DtdParser.LiteralType.EntityReplText)
								{
									this.curPos++;
									continue;
								}
								this.HandleEntityReference(true, true, literalType == DtdParser.LiteralType.AttributeValue);
								this.tokenStartPos = this.curPos;
								continue;
							case '&':
								if (literalType == DtdParser.LiteralType.SystemOrPublicID)
								{
									this.curPos++;
									continue;
								}
								if (this.curPos + 1 == this.charsUsed)
								{
									goto IL_05D4;
								}
								if (this.chars[this.curPos + 1] == '#')
								{
									this.SaveParsingBuffer();
									int num3 = this.readerAdapter.ParseNumericCharRef(this.SaveInternalSubsetValue ? this.internalSubsetValueSb : null);
									this.LoadParsingBuffer();
									this.stringBuilder.Append(this.chars, this.curPos, num3 - this.curPos);
									this.readerAdapter.CurrentPosition = num3;
									this.tokenStartPos = num3;
									this.curPos = num3;
									continue;
								}
								this.SaveParsingBuffer();
								if (literalType == DtdParser.LiteralType.AttributeValue)
								{
									int num4 = this.readerAdapter.ParseNamedCharRef(true, this.SaveInternalSubsetValue ? this.internalSubsetValueSb : null);
									this.LoadParsingBuffer();
									if (num4 >= 0)
									{
										this.stringBuilder.Append(this.chars, this.curPos, num4 - this.curPos);
										this.readerAdapter.CurrentPosition = num4;
										this.tokenStartPos = num4;
										this.curPos = num4;
										continue;
									}
									this.HandleEntityReference(false, true, true);
									this.tokenStartPos = this.curPos;
									continue;
								}
								else
								{
									int num5 = this.readerAdapter.ParseNamedCharRef(false, null);
									this.LoadParsingBuffer();
									if (num5 >= 0)
									{
										this.tokenStartPos = this.curPos;
										this.curPos = num5;
										continue;
									}
									this.stringBuilder.Append('&');
									this.curPos++;
									this.tokenStartPos = this.curPos;
									XmlQualifiedName xmlQualifiedName = this.ScanEntityName();
									this.VerifyEntityReference(xmlQualifiedName, false, false, false);
									continue;
								}
								break;
							default:
								goto IL_054E;
							}
							break;
						}
					}
					else
					{
						if (c3 == '<')
						{
							if (literalType == DtdParser.LiteralType.AttributeValue)
							{
								this.Throw(this.curPos, "Xml_BadAttributeChar", XmlException.BuildCharExceptionArgs('<', '\0'));
							}
							this.curPos++;
							continue;
						}
						if (c3 != '>')
						{
							goto IL_054E;
						}
					}
					this.curPos++;
					continue;
					IL_054E:
					if (this.curPos != this.charsUsed)
					{
						char c4 = this.chars[this.curPos];
						if (!XmlCharType.IsHighSurrogate((int)c4))
						{
							goto IL_05B9;
						}
						if (this.curPos + 1 != this.charsUsed)
						{
							this.curPos++;
							if (XmlCharType.IsLowSurrogate((int)this.chars[this.curPos]))
							{
								this.curPos++;
								continue;
							}
							goto IL_05B9;
						}
					}
					IL_05D4:
					if ((this.readerAdapter.IsEof || this.ReadData() == 0) && (literalType == DtdParser.LiteralType.SystemOrPublicID || !this.HandleEntityEnd(true)))
					{
						this.Throw(this.curPos, "Xml_UnclosedQuote");
					}
					this.tokenStartPos = this.curPos;
				}
				else
				{
					this.curPos++;
				}
			}
			if (this.stringBuilder.Length > 0)
			{
				this.stringBuilder.Append(this.chars, this.tokenStartPos, this.curPos - this.tokenStartPos);
			}
			this.curPos++;
			this.literalQuoteChar = c;
			return DtdParser.Token.Literal;
			IL_05B9:
			this.ThrowInvalidChar(this.chars, this.charsUsed, this.curPos);
			return DtdParser.Token.None;
		}

		// Token: 0x06001581 RID: 5505 RVA: 0x0005ECAC File Offset: 0x0005CEAC
		private XmlQualifiedName ScanEntityName()
		{
			try
			{
				this.ScanName();
			}
			catch (XmlException ex)
			{
				this.Throw("Xml_ErrorParsingEntityName", string.Empty, ex.LineNumber, ex.LinePosition);
			}
			if (this.chars[this.curPos] != ';')
			{
				this.ThrowUnexpectedToken(this.curPos, ";");
			}
			XmlQualifiedName nameQualified = this.GetNameQualified(false);
			this.curPos++;
			return nameQualified;
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x0005ED2C File Offset: 0x0005CF2C
		private DtdParser.Token ScanNotation1()
		{
			char c = this.chars[this.curPos];
			if (c == 'P')
			{
				if (!this.EatPublicKeyword())
				{
					this.Throw(this.curPos, "Xml_ExpectExternalOrClose");
				}
				this.nextScaningFunction = DtdParser.ScanningFunction.ClosingTag;
				this.scanningFunction = DtdParser.ScanningFunction.PublicId1;
				return DtdParser.Token.PUBLIC;
			}
			if (c != 'S')
			{
				this.Throw(this.curPos, "Xml_ExpectExternalOrPublicId");
				return DtdParser.Token.None;
			}
			if (!this.EatSystemKeyword())
			{
				this.Throw(this.curPos, "Xml_ExpectExternalOrClose");
			}
			this.nextScaningFunction = DtdParser.ScanningFunction.ClosingTag;
			this.scanningFunction = DtdParser.ScanningFunction.SystemId;
			return DtdParser.Token.SYSTEM;
		}

		// Token: 0x06001583 RID: 5507 RVA: 0x0005EDC0 File Offset: 0x0005CFC0
		private DtdParser.Token ScanSystemId()
		{
			if (this.chars[this.curPos] != '"' && this.chars[this.curPos] != '\'')
			{
				this.ThrowUnexpectedToken(this.curPos, "\"", "'");
			}
			this.ScanLiteral(DtdParser.LiteralType.SystemOrPublicID);
			this.scanningFunction = this.nextScaningFunction;
			return DtdParser.Token.Literal;
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x0005EE1C File Offset: 0x0005D01C
		private DtdParser.Token ScanEntity1()
		{
			if (this.chars[this.curPos] == '%')
			{
				this.curPos++;
				this.nextScaningFunction = DtdParser.ScanningFunction.Entity2;
				this.scanningFunction = DtdParser.ScanningFunction.Name;
				return DtdParser.Token.Percent;
			}
			this.ScanName();
			this.scanningFunction = DtdParser.ScanningFunction.Entity2;
			return DtdParser.Token.Name;
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x0005EE6C File Offset: 0x0005D06C
		private DtdParser.Token ScanEntity2()
		{
			char c = this.chars[this.curPos];
			if (c <= '\'')
			{
				if (c == '"' || c == '\'')
				{
					this.ScanLiteral(DtdParser.LiteralType.EntityReplText);
					this.scanningFunction = DtdParser.ScanningFunction.ClosingTag;
					return DtdParser.Token.Literal;
				}
			}
			else
			{
				if (c == 'P')
				{
					if (!this.EatPublicKeyword())
					{
						this.Throw(this.curPos, "Xml_ExpectExternalOrClose");
					}
					this.nextScaningFunction = DtdParser.ScanningFunction.Entity3;
					this.scanningFunction = DtdParser.ScanningFunction.PublicId1;
					return DtdParser.Token.PUBLIC;
				}
				if (c == 'S')
				{
					if (!this.EatSystemKeyword())
					{
						this.Throw(this.curPos, "Xml_ExpectExternalOrClose");
					}
					this.nextScaningFunction = DtdParser.ScanningFunction.Entity3;
					this.scanningFunction = DtdParser.ScanningFunction.SystemId;
					return DtdParser.Token.SYSTEM;
				}
			}
			this.Throw(this.curPos, "Xml_ExpectExternalIdOrEntityValue");
			return DtdParser.Token.None;
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x0005EF24 File Offset: 0x0005D124
		private DtdParser.Token ScanEntity3()
		{
			if (this.chars[this.curPos] == 'N')
			{
				while (this.charsUsed - this.curPos < 5)
				{
					if (this.ReadData() == 0)
					{
						goto IL_009A;
					}
				}
				if (this.chars[this.curPos + 1] == 'D' && this.chars[this.curPos + 2] == 'A' && this.chars[this.curPos + 3] == 'T' && this.chars[this.curPos + 4] == 'A')
				{
					this.curPos += 5;
					this.scanningFunction = DtdParser.ScanningFunction.Name;
					this.nextScaningFunction = DtdParser.ScanningFunction.ClosingTag;
					return DtdParser.Token.NData;
				}
			}
			IL_009A:
			this.scanningFunction = DtdParser.ScanningFunction.ClosingTag;
			return DtdParser.Token.None;
		}

		// Token: 0x06001587 RID: 5511 RVA: 0x0005EFD8 File Offset: 0x0005D1D8
		private DtdParser.Token ScanPublicId1()
		{
			if (this.chars[this.curPos] != '"' && this.chars[this.curPos] != '\'')
			{
				this.ThrowUnexpectedToken(this.curPos, "\"", "'");
			}
			this.ScanLiteral(DtdParser.LiteralType.SystemOrPublicID);
			this.scanningFunction = DtdParser.ScanningFunction.PublicId2;
			return DtdParser.Token.Literal;
		}

		// Token: 0x06001588 RID: 5512 RVA: 0x0005F030 File Offset: 0x0005D230
		private DtdParser.Token ScanPublicId2()
		{
			if (this.chars[this.curPos] != '"' && this.chars[this.curPos] != '\'')
			{
				this.scanningFunction = this.nextScaningFunction;
				return DtdParser.Token.None;
			}
			this.ScanLiteral(DtdParser.LiteralType.SystemOrPublicID);
			this.scanningFunction = this.nextScaningFunction;
			return DtdParser.Token.Literal;
		}

		// Token: 0x06001589 RID: 5513 RVA: 0x0005F084 File Offset: 0x0005D284
		private DtdParser.Token ScanCondSection1()
		{
			if (this.chars[this.curPos] != 'I')
			{
				this.Throw(this.curPos, "Xml_ExpectIgnoreOrInclude");
			}
			this.curPos++;
			for (;;)
			{
				if (this.charsUsed - this.curPos >= 5)
				{
					char c = this.chars[this.curPos];
					if (c == 'G')
					{
						goto IL_0121;
					}
					if (c != 'N')
					{
						goto IL_01AA;
					}
					if (this.charsUsed - this.curPos >= 6)
					{
						break;
					}
				}
				if (this.ReadData() == 0)
				{
					this.Throw(this.curPos, "Xml_IncompleteDtdContent");
				}
			}
			if (this.chars[this.curPos + 1] == 'C' && this.chars[this.curPos + 2] == 'L' && this.chars[this.curPos + 3] == 'U' && this.chars[this.curPos + 4] == 'D' && this.chars[this.curPos + 5] == 'E' && !this.xmlCharType.IsNameSingleChar(this.chars[this.curPos + 6]))
			{
				this.nextScaningFunction = DtdParser.ScanningFunction.SubsetContent;
				this.scanningFunction = DtdParser.ScanningFunction.CondSection2;
				this.curPos += 6;
				return DtdParser.Token.INCLUDE;
			}
			goto IL_01AA;
			IL_0121:
			if (this.chars[this.curPos + 1] == 'N' && this.chars[this.curPos + 2] == 'O' && this.chars[this.curPos + 3] == 'R' && this.chars[this.curPos + 4] == 'E' && !this.xmlCharType.IsNameSingleChar(this.chars[this.curPos + 5]))
			{
				this.nextScaningFunction = DtdParser.ScanningFunction.CondSection3;
				this.scanningFunction = DtdParser.ScanningFunction.CondSection2;
				this.curPos += 5;
				return DtdParser.Token.IGNORE;
			}
			IL_01AA:
			this.Throw(this.curPos - 1, "Xml_ExpectIgnoreOrInclude");
			return DtdParser.Token.None;
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x0005F271 File Offset: 0x0005D471
		private DtdParser.Token ScanCondSection2()
		{
			if (this.chars[this.curPos] != '[')
			{
				this.ThrowUnexpectedToken(this.curPos, "[");
			}
			this.curPos++;
			this.scanningFunction = this.nextScaningFunction;
			return DtdParser.Token.LeftBracket;
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x0005F2B4 File Offset: 0x0005D4B4
		private unsafe DtdParser.Token ScanCondSection3()
		{
			int num = 0;
			for (;;)
			{
				if ((this.xmlCharType.charProperties[this.chars[this.curPos]] & 64) == 0 || this.chars[this.curPos] == ']')
				{
					char c = this.chars[this.curPos];
					if (c <= '&')
					{
						switch (c)
						{
						case '\t':
							break;
						case '\n':
							this.curPos++;
							this.readerAdapter.OnNewLine(this.curPos);
							continue;
						case '\v':
						case '\f':
							goto IL_021B;
						case '\r':
							if (this.chars[this.curPos + 1] == '\n')
							{
								this.curPos += 2;
							}
							else
							{
								if (this.curPos + 1 >= this.charsUsed && !this.readerAdapter.IsEof)
								{
									goto IL_029F;
								}
								this.curPos++;
							}
							this.readerAdapter.OnNewLine(this.curPos);
							continue;
						default:
							if (c != '"' && c != '&')
							{
								goto IL_021B;
							}
							break;
						}
					}
					else if (c != '\'')
					{
						if (c != '<')
						{
							if (c != ']')
							{
								goto IL_021B;
							}
							if (this.charsUsed - this.curPos < 3)
							{
								goto IL_029F;
							}
							if (this.chars[this.curPos + 1] != ']' || this.chars[this.curPos + 2] != '>')
							{
								this.curPos++;
								continue;
							}
							if (num > 0)
							{
								num--;
								this.curPos += 3;
								continue;
							}
							break;
						}
						else
						{
							if (this.charsUsed - this.curPos < 3)
							{
								goto IL_029F;
							}
							if (this.chars[this.curPos + 1] != '!' || this.chars[this.curPos + 2] != '[')
							{
								this.curPos++;
								continue;
							}
							num++;
							this.curPos += 3;
							continue;
						}
					}
					this.curPos++;
					continue;
					IL_021B:
					if (this.curPos != this.charsUsed)
					{
						char c2 = this.chars[this.curPos];
						if (!XmlCharType.IsHighSurrogate((int)c2))
						{
							goto IL_0284;
						}
						if (this.curPos + 1 != this.charsUsed)
						{
							this.curPos++;
							if (XmlCharType.IsLowSurrogate((int)this.chars[this.curPos]))
							{
								this.curPos++;
								continue;
							}
							goto IL_0284;
						}
					}
					IL_029F:
					if (this.readerAdapter.IsEof || this.ReadData() == 0)
					{
						if (this.HandleEntityEnd(false))
						{
							continue;
						}
						this.Throw(this.curPos, "Xml_UnclosedConditionalSection");
					}
					this.tokenStartPos = this.curPos;
				}
				else
				{
					this.curPos++;
				}
			}
			this.curPos += 3;
			this.scanningFunction = DtdParser.ScanningFunction.SubsetContent;
			return DtdParser.Token.CondSectionEnd;
			IL_0284:
			this.ThrowInvalidChar(this.chars, this.charsUsed, this.curPos);
			return DtdParser.Token.None;
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x0005F5A2 File Offset: 0x0005D7A2
		private void ScanName()
		{
			this.ScanQName(false);
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x0005F5AB File Offset: 0x0005D7AB
		private void ScanQName()
		{
			this.ScanQName(this.SupportNamespaces);
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x0005F5BC File Offset: 0x0005D7BC
		private unsafe void ScanQName(bool isQName)
		{
			this.tokenStartPos = this.curPos;
			int num = -1;
			for (;;)
			{
				if ((this.xmlCharType.charProperties[this.chars[this.curPos]] & 4) != 0 || this.chars[this.curPos] == ':')
				{
					this.curPos++;
				}
				else if (this.curPos + 1 >= this.charsUsed)
				{
					if (this.ReadDataInName())
					{
						continue;
					}
					this.Throw(this.curPos, "Xml_UnexpectedEOF", "Name");
				}
				else
				{
					this.Throw(this.curPos, "Xml_BadStartNameChar", XmlException.BuildCharExceptionArgs(this.chars, this.charsUsed, this.curPos));
				}
				for (;;)
				{
					if ((this.xmlCharType.charProperties[this.chars[this.curPos]] & 8) != 0)
					{
						this.curPos++;
					}
					else if (this.chars[this.curPos] == ':')
					{
						if (isQName)
						{
							break;
						}
						this.curPos++;
					}
					else
					{
						if (this.curPos != this.charsUsed)
						{
							goto IL_0175;
						}
						if (!this.ReadDataInName())
						{
							goto Block_9;
						}
					}
				}
				if (num != -1)
				{
					this.Throw(this.curPos, "Xml_BadNameChar", XmlException.BuildCharExceptionArgs(':', '\0'));
				}
				num = this.curPos - this.tokenStartPos;
				this.curPos++;
			}
			Block_9:
			if (this.tokenStartPos == this.curPos)
			{
				this.Throw(this.curPos, "Xml_UnexpectedEOF", "Name");
			}
			IL_0175:
			this.colonPos = ((num == -1) ? (-1) : (this.tokenStartPos + num));
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x0005F754 File Offset: 0x0005D954
		private bool ReadDataInName()
		{
			int num = this.curPos - this.tokenStartPos;
			this.curPos = this.tokenStartPos;
			bool flag = this.ReadData() != 0;
			this.tokenStartPos = this.curPos;
			this.curPos += num;
			return flag;
		}

		// Token: 0x06001590 RID: 5520 RVA: 0x0005F7A0 File Offset: 0x0005D9A0
		private unsafe void ScanNmtoken()
		{
			this.tokenStartPos = this.curPos;
			int num;
			for (;;)
			{
				if ((this.xmlCharType.charProperties[this.chars[this.curPos]] & 8) != 0 || this.chars[this.curPos] == ':')
				{
					this.curPos++;
				}
				else
				{
					if (this.curPos < this.charsUsed)
					{
						break;
					}
					num = this.curPos - this.tokenStartPos;
					this.curPos = this.tokenStartPos;
					if (this.ReadData() == 0)
					{
						if (num > 0)
						{
							goto Block_5;
						}
						this.Throw(this.curPos, "Xml_UnexpectedEOF", "NmToken");
					}
					this.tokenStartPos = this.curPos;
					this.curPos += num;
				}
			}
			if (this.curPos - this.tokenStartPos == 0)
			{
				this.Throw(this.curPos, "Xml_BadNameChar", XmlException.BuildCharExceptionArgs(this.chars, this.charsUsed, this.curPos));
			}
			return;
			Block_5:
			this.tokenStartPos = this.curPos;
			this.curPos += num;
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x0005F8B4 File Offset: 0x0005DAB4
		private bool EatPublicKeyword()
		{
			while (this.charsUsed - this.curPos < 6)
			{
				if (this.ReadData() == 0)
				{
					return false;
				}
			}
			if (this.chars[this.curPos + 1] != 'U' || this.chars[this.curPos + 2] != 'B' || this.chars[this.curPos + 3] != 'L' || this.chars[this.curPos + 4] != 'I' || this.chars[this.curPos + 5] != 'C')
			{
				return false;
			}
			this.curPos += 6;
			return true;
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x0005F950 File Offset: 0x0005DB50
		private bool EatSystemKeyword()
		{
			while (this.charsUsed - this.curPos < 6)
			{
				if (this.ReadData() == 0)
				{
					return false;
				}
			}
			if (this.chars[this.curPos + 1] != 'Y' || this.chars[this.curPos + 2] != 'S' || this.chars[this.curPos + 3] != 'T' || this.chars[this.curPos + 4] != 'E' || this.chars[this.curPos + 5] != 'M')
			{
				return false;
			}
			this.curPos += 6;
			return true;
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x0005F9EC File Offset: 0x0005DBEC
		private XmlQualifiedName GetNameQualified(bool canHavePrefix)
		{
			if (this.colonPos == -1)
			{
				return new XmlQualifiedName(this.nameTable.Add(this.chars, this.tokenStartPos, this.curPos - this.tokenStartPos));
			}
			if (canHavePrefix)
			{
				return new XmlQualifiedName(this.nameTable.Add(this.chars, this.colonPos + 1, this.curPos - this.colonPos - 1), this.nameTable.Add(this.chars, this.tokenStartPos, this.colonPos - this.tokenStartPos));
			}
			this.Throw(this.tokenStartPos, "Xml_ColonInLocalName", this.GetNameString());
			return null;
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x0005FA99 File Offset: 0x0005DC99
		private string GetNameString()
		{
			return new string(this.chars, this.tokenStartPos, this.curPos - this.tokenStartPos);
		}

		// Token: 0x06001595 RID: 5525 RVA: 0x0005FAB9 File Offset: 0x0005DCB9
		private string GetNmtokenString()
		{
			return this.GetNameString();
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x0005FAC1 File Offset: 0x0005DCC1
		private string GetValue()
		{
			if (this.stringBuilder.Length == 0)
			{
				return new string(this.chars, this.tokenStartPos, this.curPos - this.tokenStartPos - 1);
			}
			return this.stringBuilder.ToString();
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x0005FAFC File Offset: 0x0005DCFC
		private string GetValueWithStrippedSpaces()
		{
			string text = ((this.stringBuilder.Length == 0) ? new string(this.chars, this.tokenStartPos, this.curPos - this.tokenStartPos - 1) : this.stringBuilder.ToString());
			return DtdParser.StripSpaces(text);
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x0005FB4C File Offset: 0x0005DD4C
		private int ReadData()
		{
			this.SaveParsingBuffer();
			int num = this.readerAdapter.ReadData();
			this.LoadParsingBuffer();
			return num;
		}

		// Token: 0x06001599 RID: 5529 RVA: 0x0005FB72 File Offset: 0x0005DD72
		private void LoadParsingBuffer()
		{
			this.chars = this.readerAdapter.ParsingBuffer;
			this.charsUsed = this.readerAdapter.ParsingBufferLength;
			this.curPos = this.readerAdapter.CurrentPosition;
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x0005FBA7 File Offset: 0x0005DDA7
		private void SaveParsingBuffer()
		{
			this.SaveParsingBuffer(this.curPos);
		}

		// Token: 0x0600159B RID: 5531 RVA: 0x0005FBB8 File Offset: 0x0005DDB8
		private void SaveParsingBuffer(int internalSubsetValueEndPos)
		{
			if (this.SaveInternalSubsetValue)
			{
				int currentPosition = this.readerAdapter.CurrentPosition;
				if (internalSubsetValueEndPos - currentPosition > 0)
				{
					this.internalSubsetValueSb.Append(this.chars, currentPosition, internalSubsetValueEndPos - currentPosition);
				}
			}
			this.readerAdapter.CurrentPosition = this.curPos;
		}

		// Token: 0x0600159C RID: 5532 RVA: 0x0005FC06 File Offset: 0x0005DE06
		private bool HandleEntityReference(bool paramEntity, bool inLiteral, bool inAttribute)
		{
			this.curPos++;
			return this.HandleEntityReference(this.ScanEntityName(), paramEntity, inLiteral, inAttribute);
		}

		// Token: 0x0600159D RID: 5533 RVA: 0x0005FC28 File Offset: 0x0005DE28
		private bool HandleEntityReference(XmlQualifiedName entityName, bool paramEntity, bool inLiteral, bool inAttribute)
		{
			this.SaveParsingBuffer();
			if (paramEntity && this.ParsingInternalSubset && !this.ParsingTopLevelMarkup)
			{
				this.Throw(this.curPos - entityName.Name.Length - 1, "Xml_InvalidParEntityRef");
			}
			SchemaEntity schemaEntity = this.VerifyEntityReference(entityName, paramEntity, true, inAttribute);
			if (schemaEntity == null)
			{
				return false;
			}
			if (schemaEntity.ParsingInProgress)
			{
				this.Throw(this.curPos - entityName.Name.Length - 1, paramEntity ? "Xml_RecursiveParEntity" : "Xml_RecursiveGenEntity", entityName.Name);
			}
			int num;
			if (schemaEntity.IsExternal)
			{
				if (!this.readerAdapter.PushEntity(schemaEntity, out num))
				{
					return false;
				}
				this.externalEntitiesDepth++;
			}
			else
			{
				if (schemaEntity.Text.Length == 0)
				{
					return false;
				}
				if (!this.readerAdapter.PushEntity(schemaEntity, out num))
				{
					return false;
				}
			}
			this.currentEntityId = num;
			if (paramEntity && !inLiteral && this.scanningFunction != DtdParser.ScanningFunction.ParamEntitySpace)
			{
				this.savedScanningFunction = this.scanningFunction;
				this.scanningFunction = DtdParser.ScanningFunction.ParamEntitySpace;
			}
			this.LoadParsingBuffer();
			return true;
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x0005FD34 File Offset: 0x0005DF34
		private bool HandleEntityEnd(bool inLiteral)
		{
			this.SaveParsingBuffer();
			IDtdEntityInfo dtdEntityInfo;
			if (!this.readerAdapter.PopEntity(out dtdEntityInfo, out this.currentEntityId))
			{
				return false;
			}
			this.LoadParsingBuffer();
			if (dtdEntityInfo == null)
			{
				if (this.scanningFunction == DtdParser.ScanningFunction.ParamEntitySpace)
				{
					this.scanningFunction = this.savedScanningFunction;
				}
				return false;
			}
			if (dtdEntityInfo.IsExternal)
			{
				this.externalEntitiesDepth--;
			}
			if (!inLiteral && this.scanningFunction != DtdParser.ScanningFunction.ParamEntitySpace)
			{
				this.savedScanningFunction = this.scanningFunction;
				this.scanningFunction = DtdParser.ScanningFunction.ParamEntitySpace;
			}
			return true;
		}

		// Token: 0x0600159F RID: 5535 RVA: 0x0005FDB8 File Offset: 0x0005DFB8
		private SchemaEntity VerifyEntityReference(XmlQualifiedName entityName, bool paramEntity, bool mustBeDeclared, bool inAttribute)
		{
			SchemaEntity schemaEntity;
			if (paramEntity)
			{
				this.schemaInfo.ParameterEntities.TryGetValue(entityName, out schemaEntity);
			}
			else
			{
				this.schemaInfo.GeneralEntities.TryGetValue(entityName, out schemaEntity);
			}
			if (schemaEntity == null)
			{
				if (paramEntity)
				{
					if (this.validate)
					{
						this.SendValidationEvent(this.curPos - entityName.Name.Length - 1, XmlSeverityType.Error, "Xml_UndeclaredParEntity", entityName.Name);
					}
				}
				else if (mustBeDeclared)
				{
					if (!this.ParsingInternalSubset)
					{
						if (this.validate)
						{
							this.SendValidationEvent(this.curPos - entityName.Name.Length - 1, XmlSeverityType.Error, "Xml_UndeclaredEntity", entityName.Name);
						}
					}
					else
					{
						this.Throw(this.curPos - entityName.Name.Length - 1, "Xml_UndeclaredEntity", entityName.Name);
					}
				}
				return null;
			}
			if (!schemaEntity.NData.IsEmpty)
			{
				this.Throw(this.curPos - entityName.Name.Length - 1, "Xml_UnparsedEntityRef", entityName.Name);
			}
			if (inAttribute && schemaEntity.IsExternal)
			{
				this.Throw(this.curPos - entityName.Name.Length - 1, "Xml_ExternalEntityInAttValue", entityName.Name);
			}
			return schemaEntity;
		}

		// Token: 0x060015A0 RID: 5536 RVA: 0x0005FEF4 File Offset: 0x0005E0F4
		private void SendValidationEvent(int pos, XmlSeverityType severity, string code, string arg)
		{
			this.SendValidationEvent(severity, new XmlSchemaException(code, arg, this.BaseUriStr, this.LineNo, this.LinePos + (pos - this.curPos)));
		}

		// Token: 0x060015A1 RID: 5537 RVA: 0x0005FF2B File Offset: 0x0005E12B
		private void SendValidationEvent(XmlSeverityType severity, string code, string arg)
		{
			this.SendValidationEvent(severity, new XmlSchemaException(code, arg, this.BaseUriStr, this.LineNo, this.LinePos));
		}

		// Token: 0x060015A2 RID: 5538 RVA: 0x0005FF50 File Offset: 0x0005E150
		private void SendValidationEvent(XmlSeverityType severity, XmlSchemaException e)
		{
			IValidationEventHandling validationEventHandling = this.readerAdapterWithValidation.ValidationEventHandling;
			if (validationEventHandling != null)
			{
				validationEventHandling.SendEvent(e, severity);
			}
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x0005FF74 File Offset: 0x0005E174
		private bool IsAttributeValueType(DtdParser.Token token)
		{
			return token >= DtdParser.Token.CDATA && token <= DtdParser.Token.NOTATION;
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x060015A4 RID: 5540 RVA: 0x0005FF83 File Offset: 0x0005E183
		private int LineNo
		{
			get
			{
				return this.readerAdapter.LineNo;
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x060015A5 RID: 5541 RVA: 0x0005FF90 File Offset: 0x0005E190
		private int LinePos
		{
			get
			{
				return this.curPos - this.readerAdapter.LineStartPosition;
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x060015A6 RID: 5542 RVA: 0x0005FFA4 File Offset: 0x0005E1A4
		private string BaseUriStr
		{
			get
			{
				Uri baseUri = this.readerAdapter.BaseUri;
				if (!(baseUri != null))
				{
					return string.Empty;
				}
				return baseUri.ToString();
			}
		}

		// Token: 0x060015A7 RID: 5543 RVA: 0x0005FFD2 File Offset: 0x0005E1D2
		private void OnUnexpectedError()
		{
			this.Throw(this.curPos, "Xml_InternalError");
		}

		// Token: 0x060015A8 RID: 5544 RVA: 0x0005FFE5 File Offset: 0x0005E1E5
		private void Throw(int curPos, string res)
		{
			this.Throw(curPos, res, string.Empty);
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x0005FFF4 File Offset: 0x0005E1F4
		private void Throw(int curPos, string res, string arg)
		{
			this.curPos = curPos;
			Uri baseUri = this.readerAdapter.BaseUri;
			this.readerAdapter.Throw(new XmlException(res, arg, this.LineNo, this.LinePos, (baseUri == null) ? null : baseUri.ToString()));
		}

		// Token: 0x060015AA RID: 5546 RVA: 0x00060044 File Offset: 0x0005E244
		private void Throw(int curPos, string res, string[] args)
		{
			this.curPos = curPos;
			Uri baseUri = this.readerAdapter.BaseUri;
			this.readerAdapter.Throw(new XmlException(res, args, this.LineNo, this.LinePos, (baseUri == null) ? null : baseUri.ToString()));
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x00060094 File Offset: 0x0005E294
		private void Throw(string res, string arg, int lineNo, int linePos)
		{
			Uri baseUri = this.readerAdapter.BaseUri;
			this.readerAdapter.Throw(new XmlException(res, arg, lineNo, linePos, (baseUri == null) ? null : baseUri.ToString()));
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x000600D4 File Offset: 0x0005E2D4
		private void ThrowInvalidChar(int pos, string data, int invCharPos)
		{
			this.Throw(pos, "Xml_InvalidCharacter", XmlException.BuildCharExceptionArgs(data, invCharPos));
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x000600E9 File Offset: 0x0005E2E9
		private void ThrowInvalidChar(char[] data, int length, int invCharPos)
		{
			this.Throw(invCharPos, "Xml_InvalidCharacter", XmlException.BuildCharExceptionArgs(data, length, invCharPos));
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x000600FF File Offset: 0x0005E2FF
		private void ThrowUnexpectedToken(int pos, string expectedToken)
		{
			this.ThrowUnexpectedToken(pos, expectedToken, null);
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x0006010C File Offset: 0x0005E30C
		private void ThrowUnexpectedToken(int pos, string expectedToken1, string expectedToken2)
		{
			string text = this.ParseUnexpectedToken(pos);
			if (expectedToken2 != null)
			{
				this.Throw(this.curPos, "Xml_UnexpectedTokens2", new string[] { text, expectedToken1, expectedToken2 });
				return;
			}
			this.Throw(this.curPos, "Xml_UnexpectedTokenEx", new string[] { text, expectedToken1 });
		}

		// Token: 0x060015B0 RID: 5552 RVA: 0x00060168 File Offset: 0x0005E368
		private string ParseUnexpectedToken(int startPos)
		{
			if (this.xmlCharType.IsNCNameSingleChar(this.chars[startPos]))
			{
				int num = startPos;
				while (this.xmlCharType.IsNCNameSingleChar(this.chars[num]))
				{
					num++;
				}
				int num2 = num - startPos;
				return new string(this.chars, startPos, (num2 > 0) ? num2 : 1);
			}
			return new string(this.chars, startPos, 1);
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x000601D0 File Offset: 0x0005E3D0
		internal static string StripSpaces(string value)
		{
			int length = value.Length;
			if (length <= 0)
			{
				return string.Empty;
			}
			int num = 0;
			StringBuilder stringBuilder = null;
			while (value[num] == ' ')
			{
				num++;
				if (num == length)
				{
					return " ";
				}
			}
			int i;
			for (i = num; i < length; i++)
			{
				if (value[i] == ' ')
				{
					int num2 = i + 1;
					while (num2 < length && value[num2] == ' ')
					{
						num2++;
					}
					if (num2 == length)
					{
						if (stringBuilder == null)
						{
							return value.Substring(num, i - num);
						}
						stringBuilder.Append(value, num, i - num);
						return stringBuilder.ToString();
					}
					else if (num2 > i + 1)
					{
						if (stringBuilder == null)
						{
							stringBuilder = new StringBuilder(length);
						}
						stringBuilder.Append(value, num, i - num + 1);
						num = num2;
						i = num2 - 1;
					}
				}
			}
			if (stringBuilder != null)
			{
				if (i > num)
				{
					stringBuilder.Append(value, num, i - num);
				}
				return stringBuilder.ToString();
			}
			if (num != 0)
			{
				return value.Substring(num, length - num);
			}
			return value;
		}

		// Token: 0x060015B2 RID: 5554 RVA: 0x000602B8 File Offset: 0x0005E4B8
		async Task<IDtdInfo> IDtdParser.ParseInternalDtdAsync(IDtdParserAdapter adapter, bool saveInternalSubset)
		{
			this.Initialize(adapter);
			await this.ParseAsync(saveInternalSubset).ConfigureAwait(false);
			return this.schemaInfo;
		}

		// Token: 0x060015B3 RID: 5555 RVA: 0x0006030C File Offset: 0x0005E50C
		async Task<IDtdInfo> IDtdParser.ParseFreeFloatingDtdAsync(string baseUri, string docTypeName, string publicId, string systemId, string internalSubset, IDtdParserAdapter adapter)
		{
			this.InitializeFreeFloatingDtd(baseUri, docTypeName, publicId, systemId, internalSubset, adapter);
			await this.ParseAsync(false).ConfigureAwait(false);
			return this.schemaInfo;
		}

		// Token: 0x060015B4 RID: 5556 RVA: 0x00060384 File Offset: 0x0005E584
		private async Task ParseAsync(bool saveInternalSubset)
		{
			if (this.freeFloatingDtd)
			{
				await this.ParseFreeFloatingDtdAsync().ConfigureAwait(false);
			}
			else
			{
				await this.ParseInDocumentDtdAsync(saveInternalSubset).ConfigureAwait(false);
			}
			this.schemaInfo.Finish();
			if (this.validate && this.undeclaredNotations != null)
			{
				foreach (DtdParser.UndeclaredNotation undeclaredNotation in this.undeclaredNotations.Values)
				{
					DtdParser.UndeclaredNotation undeclaredNotation3;
					DtdParser.UndeclaredNotation undeclaredNotation2 = (undeclaredNotation3 = undeclaredNotation);
					while (undeclaredNotation3 != null)
					{
						this.SendValidationEvent(XmlSeverityType.Error, new XmlSchemaException("Sch_UndeclaredNotation", undeclaredNotation2.name, this.BaseUriStr, undeclaredNotation2.lineNo, undeclaredNotation2.linePos));
						undeclaredNotation3 = undeclaredNotation3.next;
					}
				}
			}
		}

		// Token: 0x060015B5 RID: 5557 RVA: 0x000603D0 File Offset: 0x0005E5D0
		private async Task ParseInDocumentDtdAsync(bool saveInternalSubset)
		{
			this.LoadParsingBuffer();
			this.scanningFunction = DtdParser.ScanningFunction.QName;
			this.nextScaningFunction = DtdParser.ScanningFunction.Doctype1;
			DtdParser.Token token = await this.GetTokenAsync(false).ConfigureAwait(false);
			if (token != DtdParser.Token.QName)
			{
				this.OnUnexpectedError();
			}
			this.schemaInfo.DocTypeName = this.GetNameQualified(true);
			DtdParser.Token token2 = await this.GetTokenAsync(false).ConfigureAwait(false);
			if (token2 == DtdParser.Token.SYSTEM || token2 == DtdParser.Token.PUBLIC)
			{
				Tuple<string, string> tuple = await this.ParseExternalIdAsync(token2, DtdParser.Token.DOCTYPE).ConfigureAwait(false);
				this.publicId = tuple.Item1;
				this.systemId = tuple.Item2;
				token2 = await this.GetTokenAsync(false).ConfigureAwait(false);
			}
			if (token2 != DtdParser.Token.GreaterThan)
			{
				if (token2 == DtdParser.Token.LeftBracket)
				{
					if (saveInternalSubset)
					{
						this.SaveParsingBuffer();
						this.internalSubsetValueSb = new StringBuilder();
					}
					await this.ParseInternalSubsetAsync().ConfigureAwait(false);
				}
				else
				{
					this.OnUnexpectedError();
				}
			}
			this.SaveParsingBuffer();
			if (this.systemId != null && this.systemId.Length > 0)
			{
				await this.ParseExternalSubsetAsync().ConfigureAwait(false);
			}
		}

		// Token: 0x060015B6 RID: 5558 RVA: 0x0006041C File Offset: 0x0005E61C
		private async Task ParseFreeFloatingDtdAsync()
		{
			if (this.hasFreeFloatingInternalSubset)
			{
				this.LoadParsingBuffer();
				await this.ParseInternalSubsetAsync().ConfigureAwait(false);
				this.SaveParsingBuffer();
			}
			if (this.systemId != null && this.systemId.Length > 0)
			{
				await this.ParseExternalSubsetAsync().ConfigureAwait(false);
			}
		}

		// Token: 0x060015B7 RID: 5559 RVA: 0x0006045F File Offset: 0x0005E65F
		private Task ParseInternalSubsetAsync()
		{
			return this.ParseSubsetAsync();
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x00060468 File Offset: 0x0005E668
		private async Task ParseExternalSubsetAsync()
		{
			ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.readerAdapter.PushExternalSubsetAsync(this.systemId, this.publicId).ConfigureAwait(false).GetAwaiter();
			if (!configuredTaskAwaiter.IsCompleted)
			{
				await configuredTaskAwaiter;
				ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
				configuredTaskAwaiter = configuredTaskAwaiter2;
				configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
			}
			if (configuredTaskAwaiter.GetResult())
			{
				Uri baseUri = this.readerAdapter.BaseUri;
				if (baseUri != null)
				{
					this.externalDtdBaseUri = baseUri.ToString();
				}
				this.externalEntitiesDepth++;
				this.LoadParsingBuffer();
				await this.ParseSubsetAsync().ConfigureAwait(false);
			}
		}

		// Token: 0x060015B9 RID: 5561 RVA: 0x000604AC File Offset: 0x0005E6AC
		private async Task ParseSubsetAsync()
		{
			for (;;)
			{
				DtdParser.Token token = await this.GetTokenAsync(false).ConfigureAwait(false);
				DtdParser.Token token2 = token;
				int startTagEntityId = this.currentEntityId;
				switch (token2)
				{
				case DtdParser.Token.AttlistDecl:
					await this.ParseAttlistDeclAsync().ConfigureAwait(false);
					break;
				case DtdParser.Token.ElementDecl:
					await this.ParseElementDeclAsync().ConfigureAwait(false);
					break;
				case DtdParser.Token.EntityDecl:
					await this.ParseEntityDeclAsync().ConfigureAwait(false);
					break;
				case DtdParser.Token.NotationDecl:
					await this.ParseNotationDeclAsync().ConfigureAwait(false);
					break;
				case DtdParser.Token.Comment:
					await this.ParseCommentAsync().ConfigureAwait(false);
					break;
				case DtdParser.Token.PI:
					await this.ParsePIAsync().ConfigureAwait(false);
					break;
				case DtdParser.Token.CondSectionStart:
					if (this.ParsingInternalSubset)
					{
						this.Throw(this.curPos - 3, "Xml_InvalidConditionalSection");
					}
					await this.ParseCondSectionAsync().ConfigureAwait(false);
					startTagEntityId = this.currentEntityId;
					break;
				case DtdParser.Token.CondSectionEnd:
					if (this.condSectionDepth > 0)
					{
						this.condSectionDepth--;
						if (this.validate && this.currentEntityId != this.condSectionEntityIds[this.condSectionDepth])
						{
							this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_ParEntityRefNesting", string.Empty);
						}
					}
					else
					{
						this.Throw(this.curPos - 3, "Xml_UnexpectedCDataEnd");
					}
					break;
				case DtdParser.Token.Eof:
					goto IL_056B;
				default:
					if (token2 == DtdParser.Token.RightBracket)
					{
						goto IL_047A;
					}
					break;
				}
				if (this.currentEntityId != startTagEntityId)
				{
					if (this.validate)
					{
						this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_ParEntityRefNesting", string.Empty);
					}
					else if (!this.v1Compat)
					{
						this.Throw(this.curPos, "Sch_ParEntityRefNesting");
					}
				}
			}
			IL_047A:
			if (this.ParsingInternalSubset)
			{
				if (this.condSectionDepth != 0)
				{
					this.Throw(this.curPos, "Xml_UnclosedConditionalSection");
				}
				if (this.internalSubsetValueSb != null)
				{
					this.SaveParsingBuffer(this.curPos - 1);
					this.schemaInfo.InternalDtdSubset = this.internalSubsetValueSb.ToString();
					this.internalSubsetValueSb = null;
				}
				if (await this.GetTokenAsync(false).ConfigureAwait(false) != 29)
				{
					this.ThrowUnexpectedToken(this.curPos, ">");
				}
			}
			else
			{
				this.Throw(this.curPos, "Xml_ExpectDtdMarkup");
			}
			return;
			IL_056B:
			if (this.ParsingInternalSubset && !this.freeFloatingDtd)
			{
				this.Throw(this.curPos, "Xml_IncompleteDtdContent");
			}
			if (this.condSectionDepth != 0)
			{
				this.Throw(this.curPos, "Xml_UnclosedConditionalSection");
			}
		}

		// Token: 0x060015BA RID: 5562 RVA: 0x000604F0 File Offset: 0x0005E6F0
		private async Task ParseAttlistDeclAsync()
		{
			DtdParser.Token token = await this.GetTokenAsync(true).ConfigureAwait(false);
			if (token == DtdParser.Token.QName)
			{
				XmlQualifiedName nameQualified = this.GetNameQualified(true);
				SchemaElementDecl elementDecl;
				if (!this.schemaInfo.ElementDecls.TryGetValue(nameQualified, out elementDecl) && !this.schemaInfo.UndeclaredElementDecls.TryGetValue(nameQualified, out elementDecl))
				{
					elementDecl = new SchemaElementDecl(nameQualified, nameQualified.Namespace);
					this.schemaInfo.UndeclaredElementDecls.Add(nameQualified, elementDecl);
				}
				SchemaAttDef attrDef = null;
				DtdParser.Token token2;
				for (;;)
				{
					token2 = await this.GetTokenAsync(false).ConfigureAwait(false);
					if (token2 != DtdParser.Token.QName)
					{
						break;
					}
					XmlQualifiedName nameQualified2 = this.GetNameQualified(true);
					attrDef = new SchemaAttDef(nameQualified2, nameQualified2.Namespace);
					attrDef.IsDeclaredInExternal = !this.ParsingInternalSubset;
					attrDef.LineNumber = this.LineNo;
					attrDef.LinePosition = this.LinePos - (this.curPos - this.tokenStartPos);
					bool attrDefAlreadyExists = elementDecl.GetAttDef(attrDef.Name) != null;
					await this.ParseAttlistTypeAsync(attrDef, elementDecl, attrDefAlreadyExists).ConfigureAwait(false);
					await this.ParseAttlistDefaultAsync(attrDef, attrDefAlreadyExists).ConfigureAwait(false);
					if (attrDef.Prefix.Length > 0 && attrDef.Prefix.Equals("xml"))
					{
						if (attrDef.Name.Name == "space")
						{
							if (this.v1Compat)
							{
								string text = attrDef.DefaultValueExpanded.Trim();
								if (text.Equals("preserve") || text.Equals("default"))
								{
									attrDef.Reserved = SchemaAttDef.Reserve.XmlSpace;
								}
							}
							else
							{
								attrDef.Reserved = SchemaAttDef.Reserve.XmlSpace;
								if (attrDef.TokenizedType != XmlTokenizedType.ENUMERATION)
								{
									this.Throw("Xml_EnumerationRequired", string.Empty, attrDef.LineNumber, attrDef.LinePosition);
								}
								if (this.validate)
								{
									attrDef.CheckXmlSpace(this.readerAdapterWithValidation.ValidationEventHandling);
								}
							}
						}
						else if (attrDef.Name.Name == "lang")
						{
							attrDef.Reserved = SchemaAttDef.Reserve.XmlLang;
						}
					}
					if (!attrDefAlreadyExists)
					{
						elementDecl.AddAttDef(attrDef);
					}
				}
				if (token2 == DtdParser.Token.GreaterThan)
				{
					if (this.v1Compat && attrDef != null && attrDef.Prefix.Length > 0 && attrDef.Prefix.Equals("xml") && attrDef.Name.Name == "space")
					{
						attrDef.Reserved = SchemaAttDef.Reserve.XmlSpace;
						if (attrDef.Datatype.TokenizedType != XmlTokenizedType.ENUMERATION)
						{
							this.Throw("Xml_EnumerationRequired", string.Empty, attrDef.LineNumber, attrDef.LinePosition);
						}
						if (this.validate)
						{
							attrDef.CheckXmlSpace(this.readerAdapterWithValidation.ValidationEventHandling);
						}
					}
					return;
				}
			}
			this.OnUnexpectedError();
		}

		// Token: 0x060015BB RID: 5563 RVA: 0x00060534 File Offset: 0x0005E734
		private async Task ParseAttlistTypeAsync(SchemaAttDef attrDef, SchemaElementDecl elementDecl, bool ignoreErrors)
		{
			DtdParser.Token token = await this.GetTokenAsync(true).ConfigureAwait(false);
			DtdParser.Token token2 = token;
			if (token2 != DtdParser.Token.CDATA)
			{
				elementDecl.HasNonCDataAttribute = true;
			}
			if (this.IsAttributeValueType(token2))
			{
				attrDef.TokenizedType = (XmlTokenizedType)token2;
				attrDef.SchemaType = XmlSchemaType.GetBuiltInSimpleType(attrDef.Datatype.TypeCode);
				if (token2 != DtdParser.Token.ID)
				{
					if (token2 == DtdParser.Token.NOTATION)
					{
						if (this.validate)
						{
							if (elementDecl.IsNotationDeclared && !ignoreErrors)
							{
								this.SendValidationEvent(this.curPos - 8, XmlSeverityType.Error, "Sch_DupNotationAttribute", elementDecl.Name.ToString());
							}
							else
							{
								if (elementDecl.ContentValidator != null && elementDecl.ContentValidator.ContentType == XmlSchemaContentType.Empty && !ignoreErrors)
								{
									this.SendValidationEvent(this.curPos - 8, XmlSeverityType.Error, "Sch_NotationAttributeOnEmptyElement", elementDecl.Name.ToString());
								}
								elementDecl.IsNotationDeclared = true;
							}
						}
						if (await this.GetTokenAsync(true).ConfigureAwait(false) != 27 || await this.GetTokenAsync(false).ConfigureAwait(false) != 24)
						{
							goto IL_06A0;
						}
						do
						{
							string nameString = this.GetNameString();
							if (!this.schemaInfo.Notations.ContainsKey(nameString))
							{
								this.AddUndeclaredNotation(nameString);
							}
							if (this.validate && !this.v1Compat && attrDef.Values != null && attrDef.Values.Contains(nameString) && !ignoreErrors)
							{
								this.SendValidationEvent(XmlSeverityType.Error, new XmlSchemaException("Xml_AttlistDuplNotationValue", nameString, this.BaseUriStr, this.LineNo, this.LinePos));
							}
							attrDef.AddValue(nameString);
							DtdParser.Token token3 = await this.GetTokenAsync(false).ConfigureAwait(false);
							if (token3 == DtdParser.Token.RightParen)
							{
								goto IL_0475;
							}
							if (token3 != DtdParser.Token.Or)
							{
								break;
							}
						}
						while (await this.GetTokenAsync(false).ConfigureAwait(false) == 24);
						goto IL_06A0;
						IL_0475:;
					}
				}
				else
				{
					if (this.validate && elementDecl.IsIdDeclared)
					{
						SchemaAttDef attDef = elementDecl.GetAttDef(attrDef.Name);
						if ((attDef == null || attDef.Datatype.TokenizedType != XmlTokenizedType.ID) && !ignoreErrors)
						{
							this.SendValidationEvent(XmlSeverityType.Error, "Sch_IdAttrDeclared", elementDecl.Name.ToString());
						}
					}
					elementDecl.IsIdDeclared = true;
				}
				return;
			}
			if (token2 == DtdParser.Token.LeftParen)
			{
				attrDef.TokenizedType = XmlTokenizedType.ENUMERATION;
				attrDef.SchemaType = XmlSchemaType.GetBuiltInSimpleType(attrDef.Datatype.TypeCode);
				if (await this.GetTokenAsync(false).ConfigureAwait(false) == 25)
				{
					attrDef.AddValue(this.GetNameString());
					for (;;)
					{
						DtdParser.Token token4 = await this.GetTokenAsync(false).ConfigureAwait(false);
						if (token4 == DtdParser.Token.RightParen)
						{
							break;
						}
						if (token4 != DtdParser.Token.Or || await this.GetTokenAsync(false).ConfigureAwait(false) != 25)
						{
							goto IL_06A0;
						}
						string nmtokenString = this.GetNmtokenString();
						if (this.validate && !this.v1Compat && attrDef.Values != null && attrDef.Values.Contains(nmtokenString) && !ignoreErrors)
						{
							this.SendValidationEvent(XmlSeverityType.Error, new XmlSchemaException("Xml_AttlistDuplEnumValue", nmtokenString, this.BaseUriStr, this.LineNo, this.LinePos));
						}
						attrDef.AddValue(nmtokenString);
					}
					return;
				}
			}
			IL_06A0:
			this.OnUnexpectedError();
		}

		// Token: 0x060015BC RID: 5564 RVA: 0x00060590 File Offset: 0x0005E790
		private async Task ParseAttlistDefaultAsync(SchemaAttDef attrDef, bool ignoreErrors)
		{
			DtdParser.Token token = await this.GetTokenAsync(true).ConfigureAwait(false);
			DtdParser.Token token2 = token;
			switch (token2)
			{
			case DtdParser.Token.REQUIRED:
				attrDef.Presence = SchemaDeclBase.Use.Required;
				return;
			case DtdParser.Token.IMPLIED:
				attrDef.Presence = SchemaDeclBase.Use.Implied;
				return;
			case DtdParser.Token.FIXED:
				attrDef.Presence = SchemaDeclBase.Use.Fixed;
				if (await this.GetTokenAsync(true).ConfigureAwait(false) != 35)
				{
					goto IL_01F4;
				}
				break;
			default:
				if (token2 != DtdParser.Token.Literal)
				{
					goto IL_01F4;
				}
				break;
			}
			if (this.validate && attrDef.Datatype.TokenizedType == XmlTokenizedType.ID && !ignoreErrors)
			{
				this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_AttListPresence", string.Empty);
			}
			if (attrDef.TokenizedType != XmlTokenizedType.CDATA)
			{
				attrDef.DefaultValueExpanded = this.GetValueWithStrippedSpaces();
			}
			else
			{
				attrDef.DefaultValueExpanded = this.GetValue();
			}
			attrDef.ValueLineNumber = this.literalLineInfo.lineNo;
			attrDef.ValueLinePosition = this.literalLineInfo.linePos + 1;
			DtdValidator.SetDefaultTypedValue(attrDef, this.readerAdapter);
			return;
			IL_01F4:
			this.OnUnexpectedError();
		}

		// Token: 0x060015BD RID: 5565 RVA: 0x000605E4 File Offset: 0x0005E7E4
		private async Task ParseElementDeclAsync()
		{
			DtdParser.Token token = await this.GetTokenAsync(true).ConfigureAwait(false);
			if (token == DtdParser.Token.QName)
			{
				SchemaElementDecl elementDecl = null;
				XmlQualifiedName nameQualified = this.GetNameQualified(true);
				if (this.schemaInfo.ElementDecls.TryGetValue(nameQualified, out elementDecl))
				{
					if (this.validate)
					{
						this.SendValidationEvent(this.curPos - nameQualified.Name.Length, XmlSeverityType.Error, "Sch_DupElementDecl", this.GetNameString());
					}
				}
				else
				{
					if (this.schemaInfo.UndeclaredElementDecls.TryGetValue(nameQualified, out elementDecl))
					{
						this.schemaInfo.UndeclaredElementDecls.Remove(nameQualified);
					}
					else
					{
						elementDecl = new SchemaElementDecl(nameQualified, nameQualified.Namespace);
					}
					this.schemaInfo.ElementDecls.Add(nameQualified, elementDecl);
				}
				elementDecl.IsDeclaredInExternal = !this.ParsingInternalSubset;
				DtdParser.Token token2 = await this.GetTokenAsync(true).ConfigureAwait(false);
				if (token2 != DtdParser.Token.LeftParen)
				{
					if (token2 != DtdParser.Token.ANY)
					{
						if (token2 != DtdParser.Token.EMPTY)
						{
							goto IL_0483;
						}
						elementDecl.ContentValidator = ContentValidator.Empty;
					}
					else
					{
						elementDecl.ContentValidator = ContentValidator.Any;
					}
				}
				else
				{
					int startParenEntityId = this.currentEntityId;
					DtdParser.Token token3 = await this.GetTokenAsync(false).ConfigureAwait(false);
					if (token3 != DtdParser.Token.None)
					{
						if (token3 != DtdParser.Token.PCDATA)
						{
							goto IL_0483;
						}
						ParticleContentValidator pcv = new ParticleContentValidator(XmlSchemaContentType.Mixed);
						pcv.Start();
						pcv.OpenGroup();
						await this.ParseElementMixedContentAsync(pcv, startParenEntityId).ConfigureAwait(false);
						elementDecl.ContentValidator = pcv.Finish(true);
					}
					else
					{
						ParticleContentValidator pcv = null;
						pcv = new ParticleContentValidator(XmlSchemaContentType.ElementOnly);
						pcv.Start();
						pcv.OpenGroup();
						await this.ParseElementOnlyContentAsync(pcv, startParenEntityId).ConfigureAwait(false);
						elementDecl.ContentValidator = pcv.Finish(true);
					}
				}
				if (await this.GetTokenAsync(false).ConfigureAwait(false) != 29)
				{
					this.ThrowUnexpectedToken(this.curPos, ">");
				}
				return;
			}
			IL_0483:
			this.OnUnexpectedError();
		}

		// Token: 0x060015BE RID: 5566 RVA: 0x00060628 File Offset: 0x0005E828
		private async Task ParseElementOnlyContentAsync(ParticleContentValidator pcv, int startParenEntityId)
		{
			Stack<DtdParser.ParseElementOnlyContent_LocalFrame> localFrames = new Stack<DtdParser.ParseElementOnlyContent_LocalFrame>();
			DtdParser.ParseElementOnlyContent_LocalFrame currentFrame = new DtdParser.ParseElementOnlyContent_LocalFrame(startParenEntityId);
			localFrames.Push(currentFrame);
			for (;;)
			{
				DtdParser.Token token = await this.GetTokenAsync(false).ConfigureAwait(false);
				DtdParser.Token token2 = token;
				if (token2 != DtdParser.Token.QName)
				{
					if (token2 == DtdParser.Token.LeftParen)
					{
						pcv.OpenGroup();
						currentFrame = new DtdParser.ParseElementOnlyContent_LocalFrame(this.currentEntityId);
						localFrames.Push(currentFrame);
						continue;
					}
					if (token2 != DtdParser.Token.GreaterThan)
					{
						goto IL_036A;
					}
					this.Throw(this.curPos, "Xml_InvalidContentModel");
					goto IL_0370;
				}
				else
				{
					pcv.AddName(this.GetNameQualified(true), null);
					await this.ParseHowManyAsync(pcv).ConfigureAwait(false);
				}
				IL_01A2:
				DtdParser.Token token3 = await this.GetTokenAsync(false).ConfigureAwait(false);
				switch (token3)
				{
				case DtdParser.Token.RightParen:
					pcv.CloseGroup();
					if (this.validate && this.currentEntityId != currentFrame.startParenEntityId)
					{
						this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_ParEntityRefNesting", string.Empty);
					}
					await this.ParseHowManyAsync(pcv).ConfigureAwait(false);
					break;
				case DtdParser.Token.GreaterThan:
					this.Throw(this.curPos, "Xml_InvalidContentModel");
					break;
				case DtdParser.Token.Or:
					if (currentFrame.parsingSchema == DtdParser.Token.Comma)
					{
						this.Throw(this.curPos, "Xml_InvalidContentModel");
					}
					pcv.AddChoice();
					currentFrame.parsingSchema = DtdParser.Token.Or;
					continue;
				default:
					if (token3 == DtdParser.Token.Comma)
					{
						if (currentFrame.parsingSchema == DtdParser.Token.Or)
						{
							this.Throw(this.curPos, "Xml_InvalidContentModel");
						}
						pcv.AddSequence();
						currentFrame.parsingSchema = DtdParser.Token.Comma;
						continue;
					}
					goto IL_036A;
				}
				IL_0370:
				localFrames.Pop();
				if (localFrames.Count > 0)
				{
					currentFrame = localFrames.Peek();
					goto IL_01A2;
				}
				break;
				IL_036A:
				this.OnUnexpectedError();
				goto IL_0370;
			}
		}

		// Token: 0x060015BF RID: 5567 RVA: 0x0006067C File Offset: 0x0005E87C
		private async Task ParseHowManyAsync(ParticleContentValidator pcv)
		{
			ConfiguredTaskAwaitable<DtdParser.Token>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.GetTokenAsync(false).ConfigureAwait(false).GetAwaiter();
			if (!configuredTaskAwaiter.IsCompleted)
			{
				await configuredTaskAwaiter;
				ConfiguredTaskAwaitable<DtdParser.Token>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
				configuredTaskAwaiter = configuredTaskAwaiter2;
				configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<DtdParser.Token>.ConfiguredTaskAwaiter);
			}
			switch (configuredTaskAwaiter.GetResult())
			{
			case DtdParser.Token.Star:
				pcv.AddStar();
				break;
			case DtdParser.Token.QMark:
				pcv.AddQMark();
				break;
			case DtdParser.Token.Plus:
				pcv.AddPlus();
				break;
			}
		}

		// Token: 0x060015C0 RID: 5568 RVA: 0x000606C8 File Offset: 0x0005E8C8
		private async Task ParseElementMixedContentAsync(ParticleContentValidator pcv, int startParenEntityId)
		{
			bool hasNames = false;
			int connectorEntityId = -1;
			int contentEntityId = this.currentEntityId;
			for (;;)
			{
				DtdParser.Token token = await this.GetTokenAsync(false).ConfigureAwait(false);
				DtdParser.Token token2 = token;
				if (token2 == DtdParser.Token.RightParen)
				{
					break;
				}
				if (token2 == DtdParser.Token.Or)
				{
					if (!hasNames)
					{
						hasNames = true;
					}
					else
					{
						pcv.AddChoice();
					}
					if (this.validate)
					{
						connectorEntityId = this.currentEntityId;
						if (contentEntityId < connectorEntityId)
						{
							this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_ParEntityRefNesting", string.Empty);
						}
					}
					if (await this.GetTokenAsync(false).ConfigureAwait(false) == 23)
					{
						XmlQualifiedName nameQualified = this.GetNameQualified(true);
						if (pcv.Exists(nameQualified) && this.validate)
						{
							this.SendValidationEvent(XmlSeverityType.Error, "Sch_DupElement", nameQualified.ToString());
						}
						pcv.AddName(nameQualified, null);
						if (!this.validate)
						{
							continue;
						}
						contentEntityId = this.currentEntityId;
						if (contentEntityId < connectorEntityId)
						{
							this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_ParEntityRefNesting", string.Empty);
							continue;
						}
						continue;
					}
				}
				this.OnUnexpectedError();
			}
			pcv.CloseGroup();
			if (this.validate && this.currentEntityId != startParenEntityId)
			{
				this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_ParEntityRefNesting", string.Empty);
			}
			if (await this.GetTokenAsync(false).ConfigureAwait(false) == 39 && hasNames)
			{
				pcv.AddStar();
			}
			else if (hasNames)
			{
				this.ThrowUnexpectedToken(this.curPos, "*");
			}
		}

		// Token: 0x060015C1 RID: 5569 RVA: 0x0006071C File Offset: 0x0005E91C
		private async Task ParseEntityDeclAsync()
		{
			bool isParamEntity = false;
			SchemaEntity entity = null;
			DtdParser.Token token = await this.GetTokenAsync(true).ConfigureAwait(false);
			DtdParser.Token token2 = token;
			if (token2 != DtdParser.Token.Name)
			{
				if (token2 != DtdParser.Token.Percent)
				{
					goto IL_0552;
				}
				isParamEntity = true;
				if (await this.GetTokenAsync(true).ConfigureAwait(false) != 24)
				{
					goto IL_0552;
				}
			}
			XmlQualifiedName nameQualified = this.GetNameQualified(false);
			entity = new SchemaEntity(nameQualified, isParamEntity);
			entity.BaseURI = this.BaseUriStr;
			entity.DeclaredURI = ((this.externalDtdBaseUri.Length == 0) ? this.documentBaseUri : this.externalDtdBaseUri);
			if (isParamEntity)
			{
				if (!this.schemaInfo.ParameterEntities.ContainsKey(nameQualified))
				{
					this.schemaInfo.ParameterEntities.Add(nameQualified, entity);
				}
			}
			else if (!this.schemaInfo.GeneralEntities.ContainsKey(nameQualified))
			{
				this.schemaInfo.GeneralEntities.Add(nameQualified, entity);
			}
			entity.DeclaredInExternal = !this.ParsingInternalSubset;
			entity.ParsingInProgress = true;
			DtdParser.Token token3 = await this.GetTokenAsync(true).ConfigureAwait(false);
			if (token3 - DtdParser.Token.PUBLIC > 1)
			{
				if (token3 != DtdParser.Token.Literal)
				{
					goto IL_0552;
				}
				entity.Text = this.GetValue();
				entity.Line = this.literalLineInfo.lineNo;
				entity.Pos = this.literalLineInfo.linePos;
			}
			else
			{
				Tuple<string, string> tuple = await this.ParseExternalIdAsync(token3, DtdParser.Token.EntityDecl).ConfigureAwait(false);
				string item = tuple.Item1;
				string item2 = tuple.Item2;
				entity.IsExternal = true;
				entity.Url = item2;
				entity.Pubid = item;
				if (await this.GetTokenAsync(false).ConfigureAwait(false) == 37)
				{
					if (isParamEntity)
					{
						this.ThrowUnexpectedToken(this.curPos - 5, ">");
					}
					if (!this.whitespaceSeen)
					{
						this.Throw(this.curPos - 5, "Xml_ExpectingWhiteSpace", "NDATA");
					}
					if (await this.GetTokenAsync(true).ConfigureAwait(false) != 24)
					{
						goto IL_0552;
					}
					entity.NData = this.GetNameQualified(false);
					string name = entity.NData.Name;
					if (!this.schemaInfo.Notations.ContainsKey(name))
					{
						this.AddUndeclaredNotation(name);
					}
				}
			}
			if (await this.GetTokenAsync(false).ConfigureAwait(false) == 29)
			{
				entity.ParsingInProgress = false;
				return;
			}
			IL_0552:
			this.OnUnexpectedError();
		}

		// Token: 0x060015C2 RID: 5570 RVA: 0x00060760 File Offset: 0x0005E960
		private async Task ParseNotationDeclAsync()
		{
			DtdParser.Token token = await this.GetTokenAsync(true).ConfigureAwait(false);
			if (token != DtdParser.Token.Name)
			{
				this.OnUnexpectedError();
			}
			XmlQualifiedName nameQualified = this.GetNameQualified(false);
			SchemaNotation notation = null;
			if (!this.schemaInfo.Notations.ContainsKey(nameQualified.Name))
			{
				if (this.undeclaredNotations != null)
				{
					this.undeclaredNotations.Remove(nameQualified.Name);
				}
				notation = new SchemaNotation(nameQualified);
				this.schemaInfo.Notations.Add(notation.Name.Name, notation);
			}
			else if (this.validate)
			{
				this.SendValidationEvent(this.curPos - nameQualified.Name.Length, XmlSeverityType.Error, "Sch_DupNotation", nameQualified.Name);
			}
			DtdParser.Token token2 = await this.GetTokenAsync(true).ConfigureAwait(false);
			if (token2 == DtdParser.Token.SYSTEM || token2 == DtdParser.Token.PUBLIC)
			{
				Tuple<string, string> tuple = await this.ParseExternalIdAsync(token2, DtdParser.Token.NOTATION).ConfigureAwait(false);
				string item = tuple.Item1;
				string item2 = tuple.Item2;
				if (notation != null)
				{
					notation.SystemLiteral = item2;
					notation.Pubid = item;
				}
			}
			else
			{
				this.OnUnexpectedError();
			}
			if (await this.GetTokenAsync(false).ConfigureAwait(false) != 29)
			{
				this.OnUnexpectedError();
			}
		}

		// Token: 0x060015C3 RID: 5571 RVA: 0x000607A4 File Offset: 0x0005E9A4
		private async Task ParseCommentAsync()
		{
			this.SaveParsingBuffer();
			try
			{
				if (this.SaveInternalSubsetValue)
				{
					await this.readerAdapter.ParseCommentAsync(this.internalSubsetValueSb).ConfigureAwait(false);
					this.internalSubsetValueSb.Append("-->");
				}
				else
				{
					await this.readerAdapter.ParseCommentAsync(null).ConfigureAwait(false);
				}
			}
			catch (XmlException ex)
			{
				if (!(ex.ResString == "Xml_UnexpectedEOF") || this.currentEntityId == 0)
				{
					throw;
				}
				this.SendValidationEvent(XmlSeverityType.Error, "Sch_ParEntityRefNesting", null);
			}
			this.LoadParsingBuffer();
		}

		// Token: 0x060015C4 RID: 5572 RVA: 0x000607E8 File Offset: 0x0005E9E8
		private async Task ParsePIAsync()
		{
			this.SaveParsingBuffer();
			if (this.SaveInternalSubsetValue)
			{
				await this.readerAdapter.ParsePIAsync(this.internalSubsetValueSb).ConfigureAwait(false);
				this.internalSubsetValueSb.Append("?>");
			}
			else
			{
				await this.readerAdapter.ParsePIAsync(null).ConfigureAwait(false);
			}
			this.LoadParsingBuffer();
		}

		// Token: 0x060015C5 RID: 5573 RVA: 0x0006082C File Offset: 0x0005EA2C
		private async Task ParseCondSectionAsync()
		{
			int csEntityId = this.currentEntityId;
			DtdParser.Token token = await this.GetTokenAsync(false).ConfigureAwait(false);
			DtdParser.Token token2 = token;
			if (token2 != DtdParser.Token.IGNORE)
			{
				if (token2 == DtdParser.Token.INCLUDE && await this.GetTokenAsync(false).ConfigureAwait(false) == 31)
				{
					if (this.validate && csEntityId != this.currentEntityId)
					{
						this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_ParEntityRefNesting", string.Empty);
					}
					if (this.validate)
					{
						if (this.condSectionEntityIds == null)
						{
							this.condSectionEntityIds = new int[2];
						}
						else if (this.condSectionEntityIds.Length == this.condSectionDepth)
						{
							int[] array = new int[this.condSectionEntityIds.Length * 2];
							Array.Copy(this.condSectionEntityIds, 0, array, 0, this.condSectionEntityIds.Length);
							this.condSectionEntityIds = array;
						}
						this.condSectionEntityIds[this.condSectionDepth] = csEntityId;
					}
					this.condSectionDepth++;
					return;
				}
			}
			else if (await this.GetTokenAsync(false).ConfigureAwait(false) == 31)
			{
				if (this.validate && csEntityId != this.currentEntityId)
				{
					this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_ParEntityRefNesting", string.Empty);
				}
				if (await this.GetTokenAsync(false).ConfigureAwait(false) == 18)
				{
					if (this.validate && csEntityId != this.currentEntityId)
					{
						this.SendValidationEvent(this.curPos, XmlSeverityType.Error, "Sch_ParEntityRefNesting", string.Empty);
						return;
					}
					return;
				}
			}
			this.OnUnexpectedError();
		}

		// Token: 0x060015C6 RID: 5574 RVA: 0x00060870 File Offset: 0x0005EA70
		private async Task<Tuple<string, string>> ParseExternalIdAsync(DtdParser.Token idTokenType, DtdParser.Token declType)
		{
			LineInfo keywordLineInfo = new LineInfo(this.LineNo, this.LinePos - 6);
			string publicId = null;
			string systemId = null;
			DtdParser.Token token = await this.GetTokenAsync(true).ConfigureAwait(false);
			if (token != DtdParser.Token.Literal)
			{
				this.ThrowUnexpectedToken(this.curPos, "\"", "'");
			}
			if (idTokenType == DtdParser.Token.SYSTEM)
			{
				systemId = this.GetValue();
				if (systemId.IndexOf('#') >= 0)
				{
					this.Throw(this.curPos - systemId.Length - 1, "Xml_FragmentId", new string[]
					{
						systemId.Substring(systemId.IndexOf('#')),
						systemId
					});
				}
				if (declType == DtdParser.Token.DOCTYPE && !this.freeFloatingDtd)
				{
					this.literalLineInfo.linePos = this.literalLineInfo.linePos + 1;
					this.readerAdapter.OnSystemId(systemId, keywordLineInfo, this.literalLineInfo);
				}
			}
			else
			{
				publicId = this.GetValue();
				int num = this.xmlCharType.IsPublicId(publicId);
				if (num >= 0)
				{
					this.ThrowInvalidChar(this.curPos - 1 - publicId.Length + num, publicId, num);
				}
				if (declType == DtdParser.Token.DOCTYPE && !this.freeFloatingDtd)
				{
					this.literalLineInfo.linePos = this.literalLineInfo.linePos + 1;
					this.readerAdapter.OnPublicId(publicId, keywordLineInfo, this.literalLineInfo);
					if (await this.GetTokenAsync(false).ConfigureAwait(false) == 35)
					{
						if (!this.whitespaceSeen)
						{
							this.Throw("Xml_ExpectingWhiteSpace", new string(this.literalQuoteChar, 1), this.literalLineInfo.lineNo, this.literalLineInfo.linePos);
						}
						systemId = this.GetValue();
						this.literalLineInfo.linePos = this.literalLineInfo.linePos + 1;
						this.readerAdapter.OnSystemId(systemId, keywordLineInfo, this.literalLineInfo);
					}
					else
					{
						this.ThrowUnexpectedToken(this.curPos, "\"", "'");
					}
				}
				else if (await this.GetTokenAsync(false).ConfigureAwait(false) == 35)
				{
					if (!this.whitespaceSeen)
					{
						this.Throw("Xml_ExpectingWhiteSpace", new string(this.literalQuoteChar, 1), this.literalLineInfo.lineNo, this.literalLineInfo.linePos);
					}
					systemId = this.GetValue();
				}
				else if (declType != DtdParser.Token.NOTATION)
				{
					this.ThrowUnexpectedToken(this.curPos, "\"", "'");
				}
			}
			return new Tuple<string, string>(publicId, systemId);
		}

		// Token: 0x060015C7 RID: 5575 RVA: 0x000608C4 File Offset: 0x0005EAC4
		private async Task<DtdParser.Token> GetTokenAsync(bool needWhiteSpace)
		{
			this.whitespaceSeen = false;
			for (;;)
			{
				char c = this.chars[this.curPos];
				if (c <= '\r')
				{
					if (c != '\0')
					{
						switch (c)
						{
						case '\t':
							goto IL_01BB;
						case '\n':
							this.whitespaceSeen = true;
							this.curPos++;
							this.readerAdapter.OnNewLine(this.curPos);
							continue;
						case '\r':
							this.whitespaceSeen = true;
							if (this.chars[this.curPos + 1] == '\n')
							{
								if (this.Normalize)
								{
									this.SaveParsingBuffer();
									IDtdParserAdapter dtdParserAdapter = this.readerAdapter;
									int currentPosition = dtdParserAdapter.CurrentPosition;
									dtdParserAdapter.CurrentPosition = currentPosition + 1;
								}
								this.curPos += 2;
							}
							else
							{
								if (this.curPos + 1 >= this.charsUsed && !this.readerAdapter.IsEof)
								{
									goto IL_0D06;
								}
								this.chars[this.curPos] = '\n';
								this.curPos++;
							}
							this.readerAdapter.OnNewLine(this.curPos);
							continue;
						}
						break;
					}
					if (this.curPos != this.charsUsed)
					{
						this.ThrowInvalidChar(this.chars, this.charsUsed, this.curPos);
						goto IL_0D06;
					}
					goto IL_0D06;
				}
				else if (c != ' ')
				{
					if (c != '%')
					{
						break;
					}
					if (this.charsUsed - this.curPos < 2)
					{
						goto IL_0D06;
					}
					if (this.xmlCharType.IsWhiteSpace(this.chars[this.curPos + 1]))
					{
						break;
					}
					if (this.IgnoreEntityReferences)
					{
						this.curPos++;
						continue;
					}
					await this.HandleEntityReferenceAsync(true, false, false).ConfigureAwait(false);
					continue;
				}
				IL_01BB:
				this.whitespaceSeen = true;
				this.curPos++;
				continue;
				IL_0D06:
				bool flag = this.readerAdapter.IsEof;
				if (!flag)
				{
					flag = await this.ReadDataAsync().ConfigureAwait(false) == 0;
				}
				if (flag && !this.HandleEntityEnd(false))
				{
					if (this.scanningFunction == DtdParser.ScanningFunction.SubsetContent)
					{
						goto Block_20;
					}
					this.Throw(this.curPos, "Xml_IncompleteDtdContent");
				}
			}
			if (needWhiteSpace && !this.whitespaceSeen && this.scanningFunction != DtdParser.ScanningFunction.ParamEntitySpace)
			{
				this.Throw(this.curPos, "Xml_ExpectingWhiteSpace", this.ParseUnexpectedToken(this.curPos));
			}
			this.tokenStartPos = this.curPos;
			for (;;)
			{
				switch (this.scanningFunction)
				{
				case DtdParser.ScanningFunction.SubsetContent:
					goto IL_04C4;
				case DtdParser.ScanningFunction.Name:
					goto IL_036E;
				case DtdParser.ScanningFunction.QName:
					goto IL_03E0;
				case DtdParser.ScanningFunction.Nmtoken:
					goto IL_0452;
				case DtdParser.ScanningFunction.Doctype1:
					goto IL_0536;
				case DtdParser.ScanningFunction.Doctype2:
					goto IL_05A8;
				case DtdParser.ScanningFunction.Element1:
					goto IL_05B4;
				case DtdParser.ScanningFunction.Element2:
					goto IL_0626;
				case DtdParser.ScanningFunction.Element3:
					goto IL_0698;
				case DtdParser.ScanningFunction.Element4:
					goto IL_070A;
				case DtdParser.ScanningFunction.Element5:
					goto IL_0716;
				case DtdParser.ScanningFunction.Element6:
					goto IL_0722;
				case DtdParser.ScanningFunction.Element7:
					goto IL_072E;
				case DtdParser.ScanningFunction.Attlist1:
					goto IL_073A;
				case DtdParser.ScanningFunction.Attlist2:
					goto IL_07AD;
				case DtdParser.ScanningFunction.Attlist3:
					goto IL_0820;
				case DtdParser.ScanningFunction.Attlist4:
					goto IL_082C;
				case DtdParser.ScanningFunction.Attlist5:
					goto IL_0838;
				case DtdParser.ScanningFunction.Attlist6:
					goto IL_0844;
				case DtdParser.ScanningFunction.Attlist7:
					goto IL_08B7;
				case DtdParser.ScanningFunction.Entity1:
					goto IL_0A8F;
				case DtdParser.ScanningFunction.Entity2:
					goto IL_0B02;
				case DtdParser.ScanningFunction.Entity3:
					goto IL_0B75;
				case DtdParser.ScanningFunction.Notation1:
					goto IL_08C3;
				case DtdParser.ScanningFunction.CondSection1:
					goto IL_0BE8;
				case DtdParser.ScanningFunction.CondSection2:
					goto IL_0C5B;
				case DtdParser.ScanningFunction.CondSection3:
					goto IL_0C67;
				case DtdParser.ScanningFunction.SystemId:
					goto IL_0936;
				case DtdParser.ScanningFunction.PublicId1:
					goto IL_09A9;
				case DtdParser.ScanningFunction.PublicId2:
					goto IL_0A1C;
				case DtdParser.ScanningFunction.ClosingTag:
					goto IL_0CDA;
				case DtdParser.ScanningFunction.ParamEntitySpace:
					this.whitespaceSeen = true;
					this.scanningFunction = this.savedScanningFunction;
					continue;
				}
				break;
			}
			goto IL_0CFE;
			IL_036E:
			return await this.ScanNameExpectedAsync().ConfigureAwait(false);
			IL_03E0:
			return await this.ScanQNameExpectedAsync().ConfigureAwait(false);
			IL_0452:
			return await this.ScanNmtokenExpectedAsync().ConfigureAwait(false);
			IL_04C4:
			return await this.ScanSubsetContentAsync().ConfigureAwait(false);
			IL_0536:
			return await this.ScanDoctype1Async().ConfigureAwait(false);
			IL_05A8:
			return this.ScanDoctype2();
			IL_05B4:
			return await this.ScanElement1Async().ConfigureAwait(false);
			IL_0626:
			return await this.ScanElement2Async().ConfigureAwait(false);
			IL_0698:
			return await this.ScanElement3Async().ConfigureAwait(false);
			IL_070A:
			return this.ScanElement4();
			IL_0716:
			return this.ScanElement5();
			IL_0722:
			return this.ScanElement6();
			IL_072E:
			return this.ScanElement7();
			IL_073A:
			return await this.ScanAttlist1Async().ConfigureAwait(false);
			IL_07AD:
			return await this.ScanAttlist2Async().ConfigureAwait(false);
			IL_0820:
			return this.ScanAttlist3();
			IL_082C:
			return this.ScanAttlist4();
			IL_0838:
			return this.ScanAttlist5();
			IL_0844:
			return await this.ScanAttlist6Async().ConfigureAwait(false);
			IL_08B7:
			return this.ScanAttlist7();
			IL_08C3:
			return await this.ScanNotation1Async().ConfigureAwait(false);
			IL_0936:
			return await this.ScanSystemIdAsync().ConfigureAwait(false);
			IL_09A9:
			return await this.ScanPublicId1Async().ConfigureAwait(false);
			IL_0A1C:
			return await this.ScanPublicId2Async().ConfigureAwait(false);
			IL_0A8F:
			return await this.ScanEntity1Async().ConfigureAwait(false);
			IL_0B02:
			return await this.ScanEntity2Async().ConfigureAwait(false);
			IL_0B75:
			return await this.ScanEntity3Async().ConfigureAwait(false);
			IL_0BE8:
			return await this.ScanCondSection1Async().ConfigureAwait(false);
			IL_0C5B:
			return this.ScanCondSection2();
			IL_0C67:
			return await this.ScanCondSection3Async().ConfigureAwait(false);
			IL_0CDA:
			return this.ScanClosingTag();
			IL_0CFE:
			return DtdParser.Token.None;
			Block_20:
			return DtdParser.Token.Eof;
		}

		// Token: 0x060015C8 RID: 5576 RVA: 0x00060910 File Offset: 0x0005EB10
		private async Task<DtdParser.Token> ScanSubsetContentAsync()
		{
			for (;;)
			{
				char c = this.chars[this.curPos];
				if (c != '<')
				{
					if (c == ']')
					{
						if (this.charsUsed - this.curPos < 2 && !this.readerAdapter.IsEof)
						{
							goto IL_0568;
						}
						if (this.chars[this.curPos + 1] != ']')
						{
							goto Block_40;
						}
						if (this.charsUsed - this.curPos < 3 && !this.readerAdapter.IsEof)
						{
							goto IL_0568;
						}
						if (this.chars[this.curPos + 1] == ']' && this.chars[this.curPos + 2] == '>')
						{
							goto Block_43;
						}
					}
					if (this.charsUsed - this.curPos != 0)
					{
						this.Throw(this.curPos, "Xml_ExpectDtdMarkup");
					}
				}
				else
				{
					char c2 = this.chars[this.curPos + 1];
					if (c2 != '!')
					{
						if (c2 == '?')
						{
							goto IL_045C;
						}
						if (this.charsUsed - this.curPos >= 2)
						{
							goto Block_38;
						}
					}
					else
					{
						char c3 = this.chars[this.curPos + 2];
						if (c3 <= 'A')
						{
							if (c3 != '-')
							{
								if (c3 == 'A')
								{
									if (this.charsUsed - this.curPos >= 9)
									{
										goto Block_22;
									}
									goto IL_0568;
								}
							}
							else
							{
								if (this.chars[this.curPos + 3] == '-')
								{
									goto Block_35;
								}
								if (this.charsUsed - this.curPos >= 4)
								{
									this.Throw(this.curPos, "Xml_ExpectDtdMarkup");
									goto IL_0568;
								}
								goto IL_0568;
							}
						}
						else if (c3 != 'E')
						{
							if (c3 != 'N')
							{
								if (c3 == '[')
								{
									goto IL_03C1;
								}
							}
							else
							{
								if (this.charsUsed - this.curPos >= 10)
								{
									goto Block_28;
								}
								goto IL_0568;
							}
						}
						else if (this.chars[this.curPos + 3] == 'L')
						{
							if (this.charsUsed - this.curPos >= 9)
							{
								break;
							}
							goto IL_0568;
						}
						else if (this.chars[this.curPos + 3] == 'N')
						{
							if (this.charsUsed - this.curPos >= 8)
							{
								goto Block_17;
							}
							goto IL_0568;
						}
						else
						{
							if (this.charsUsed - this.curPos >= 4)
							{
								goto Block_21;
							}
							goto IL_0568;
						}
						if (this.charsUsed - this.curPos >= 3)
						{
							this.Throw(this.curPos + 2, "Xml_ExpectDtdMarkup");
						}
					}
				}
				IL_0568:
				ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.ReadDataAsync().ConfigureAwait(false).GetAwaiter();
				if (!configuredTaskAwaiter.IsCompleted)
				{
					await configuredTaskAwaiter;
					ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
					configuredTaskAwaiter = configuredTaskAwaiter2;
					configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter);
				}
				if (configuredTaskAwaiter.GetResult() == 0)
				{
					this.Throw(this.charsUsed, "Xml_IncompleteDtdContent");
				}
			}
			if (this.chars[this.curPos + 4] != 'E' || this.chars[this.curPos + 5] != 'M' || this.chars[this.curPos + 6] != 'E' || this.chars[this.curPos + 7] != 'N' || this.chars[this.curPos + 8] != 'T')
			{
				this.Throw(this.curPos, "Xml_ExpectDtdMarkup");
			}
			this.curPos += 9;
			this.scanningFunction = DtdParser.ScanningFunction.QName;
			this.nextScaningFunction = DtdParser.ScanningFunction.Element1;
			return DtdParser.Token.ElementDecl;
			Block_17:
			if (this.chars[this.curPos + 4] != 'T' || this.chars[this.curPos + 5] != 'I' || this.chars[this.curPos + 6] != 'T' || this.chars[this.curPos + 7] != 'Y')
			{
				this.Throw(this.curPos, "Xml_ExpectDtdMarkup");
			}
			this.curPos += 8;
			this.scanningFunction = DtdParser.ScanningFunction.Entity1;
			return DtdParser.Token.EntityDecl;
			Block_21:
			this.Throw(this.curPos, "Xml_ExpectDtdMarkup");
			return DtdParser.Token.None;
			Block_22:
			if (this.chars[this.curPos + 3] != 'T' || this.chars[this.curPos + 4] != 'T' || this.chars[this.curPos + 5] != 'L' || this.chars[this.curPos + 6] != 'I' || this.chars[this.curPos + 7] != 'S' || this.chars[this.curPos + 8] != 'T')
			{
				this.Throw(this.curPos, "Xml_ExpectDtdMarkup");
			}
			this.curPos += 9;
			this.scanningFunction = DtdParser.ScanningFunction.QName;
			this.nextScaningFunction = DtdParser.ScanningFunction.Attlist1;
			return DtdParser.Token.AttlistDecl;
			Block_28:
			if (this.chars[this.curPos + 3] != 'O' || this.chars[this.curPos + 4] != 'T' || this.chars[this.curPos + 5] != 'A' || this.chars[this.curPos + 6] != 'T' || this.chars[this.curPos + 7] != 'I' || this.chars[this.curPos + 8] != 'O' || this.chars[this.curPos + 9] != 'N')
			{
				this.Throw(this.curPos, "Xml_ExpectDtdMarkup");
			}
			this.curPos += 10;
			this.scanningFunction = DtdParser.ScanningFunction.Name;
			this.nextScaningFunction = DtdParser.ScanningFunction.Notation1;
			return DtdParser.Token.NotationDecl;
			IL_03C1:
			this.curPos += 3;
			this.scanningFunction = DtdParser.ScanningFunction.CondSection1;
			return DtdParser.Token.CondSectionStart;
			Block_35:
			this.curPos += 4;
			return DtdParser.Token.Comment;
			IL_045C:
			this.curPos += 2;
			return DtdParser.Token.PI;
			Block_38:
			this.Throw(this.curPos, "Xml_ExpectDtdMarkup");
			return DtdParser.Token.None;
			Block_40:
			this.curPos++;
			this.scanningFunction = DtdParser.ScanningFunction.ClosingTag;
			return DtdParser.Token.RightBracket;
			Block_43:
			this.curPos += 3;
			return DtdParser.Token.CondSectionEnd;
		}

		// Token: 0x060015C9 RID: 5577 RVA: 0x00060954 File Offset: 0x0005EB54
		private async Task<DtdParser.Token> ScanNameExpectedAsync()
		{
			await this.ScanNameAsync().ConfigureAwait(false);
			this.scanningFunction = this.nextScaningFunction;
			return DtdParser.Token.Name;
		}

		// Token: 0x060015CA RID: 5578 RVA: 0x00060998 File Offset: 0x0005EB98
		private async Task<DtdParser.Token> ScanQNameExpectedAsync()
		{
			await this.ScanQNameAsync().ConfigureAwait(false);
			this.scanningFunction = this.nextScaningFunction;
			return DtdParser.Token.QName;
		}

		// Token: 0x060015CB RID: 5579 RVA: 0x000609DC File Offset: 0x0005EBDC
		private async Task<DtdParser.Token> ScanNmtokenExpectedAsync()
		{
			await this.ScanNmtokenAsync().ConfigureAwait(false);
			this.scanningFunction = this.nextScaningFunction;
			return DtdParser.Token.Nmtoken;
		}

		// Token: 0x060015CC RID: 5580 RVA: 0x00060A20 File Offset: 0x0005EC20
		private async Task<DtdParser.Token> ScanDoctype1Async()
		{
			char c = this.chars[this.curPos];
			if (c <= 'P')
			{
				if (c == '>')
				{
					this.curPos++;
					this.scanningFunction = DtdParser.ScanningFunction.SubsetContent;
					return DtdParser.Token.GreaterThan;
				}
				if (c == 'P')
				{
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.EatPublicKeywordAsync().ConfigureAwait(false).GetAwaiter();
					if (!configuredTaskAwaiter.IsCompleted)
					{
						await configuredTaskAwaiter;
						ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
						configuredTaskAwaiter = configuredTaskAwaiter2;
						configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
					}
					if (!configuredTaskAwaiter.GetResult())
					{
						this.Throw(this.curPos, "Xml_ExpectExternalOrClose");
					}
					this.nextScaningFunction = DtdParser.ScanningFunction.Doctype2;
					this.scanningFunction = DtdParser.ScanningFunction.PublicId1;
					return DtdParser.Token.PUBLIC;
				}
			}
			else
			{
				if (c == 'S')
				{
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter3 = this.EatSystemKeywordAsync().ConfigureAwait(false).GetAwaiter();
					if (!configuredTaskAwaiter3.IsCompleted)
					{
						await configuredTaskAwaiter3;
						ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
						configuredTaskAwaiter3 = configuredTaskAwaiter2;
						configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
					}
					if (!configuredTaskAwaiter3.GetResult())
					{
						this.Throw(this.curPos, "Xml_ExpectExternalOrClose");
					}
					this.nextScaningFunction = DtdParser.ScanningFunction.Doctype2;
					this.scanningFunction = DtdParser.ScanningFunction.SystemId;
					return DtdParser.Token.SYSTEM;
				}
				if (c == '[')
				{
					this.curPos++;
					this.scanningFunction = DtdParser.ScanningFunction.SubsetContent;
					return DtdParser.Token.LeftBracket;
				}
			}
			this.Throw(this.curPos, "Xml_ExpectExternalOrClose");
			return DtdParser.Token.None;
		}

		// Token: 0x060015CD RID: 5581 RVA: 0x00060A64 File Offset: 0x0005EC64
		private async Task<DtdParser.Token> ScanElement1Async()
		{
			for (;;)
			{
				char c = this.chars[this.curPos];
				if (c != '(')
				{
					if (c != 'A')
					{
						if (c != 'E')
						{
							goto IL_0130;
						}
						if (this.charsUsed - this.curPos >= 5)
						{
							if (this.chars[this.curPos + 1] == 'M' && this.chars[this.curPos + 2] == 'P' && this.chars[this.curPos + 3] == 'T' && this.chars[this.curPos + 4] == 'Y')
							{
								goto Block_7;
							}
							goto IL_0130;
						}
					}
					else if (this.charsUsed - this.curPos >= 3)
					{
						if (this.chars[this.curPos + 1] == 'N' && this.chars[this.curPos + 2] == 'Y')
						{
							goto Block_10;
						}
						goto IL_0130;
					}
					IL_0141:
					ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.ReadDataAsync().ConfigureAwait(false).GetAwaiter();
					if (!configuredTaskAwaiter.IsCompleted)
					{
						await configuredTaskAwaiter;
						ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
						configuredTaskAwaiter = configuredTaskAwaiter2;
						configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter);
					}
					if (configuredTaskAwaiter.GetResult() == 0)
					{
						this.Throw(this.curPos, "Xml_IncompleteDtdContent");
						continue;
					}
					continue;
					IL_0130:
					this.Throw(this.curPos, "Xml_InvalidContentModel");
					goto IL_0141;
				}
				break;
			}
			this.scanningFunction = DtdParser.ScanningFunction.Element2;
			this.curPos++;
			return DtdParser.Token.LeftParen;
			Block_7:
			this.curPos += 5;
			this.scanningFunction = DtdParser.ScanningFunction.ClosingTag;
			return DtdParser.Token.EMPTY;
			Block_10:
			this.curPos += 3;
			this.scanningFunction = DtdParser.ScanningFunction.ClosingTag;
			return DtdParser.Token.ANY;
		}

		// Token: 0x060015CE RID: 5582 RVA: 0x00060AA8 File Offset: 0x0005ECA8
		private async Task<DtdParser.Token> ScanElement2Async()
		{
			if (this.chars[this.curPos] == '#')
			{
				while (this.charsUsed - this.curPos < 7)
				{
					ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.ReadDataAsync().ConfigureAwait(false).GetAwaiter();
					if (!configuredTaskAwaiter.IsCompleted)
					{
						await configuredTaskAwaiter;
						ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
						configuredTaskAwaiter = configuredTaskAwaiter2;
						configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter);
					}
					if (configuredTaskAwaiter.GetResult() == 0)
					{
						this.Throw(this.curPos, "Xml_IncompleteDtdContent");
					}
				}
				if (this.chars[this.curPos + 1] == 'P' && this.chars[this.curPos + 2] == 'C' && this.chars[this.curPos + 3] == 'D' && this.chars[this.curPos + 4] == 'A' && this.chars[this.curPos + 5] == 'T' && this.chars[this.curPos + 6] == 'A')
				{
					this.curPos += 7;
					this.scanningFunction = DtdParser.ScanningFunction.Element6;
					return DtdParser.Token.PCDATA;
				}
				this.Throw(this.curPos + 1, "Xml_ExpectPcData");
			}
			this.scanningFunction = DtdParser.ScanningFunction.Element3;
			return DtdParser.Token.None;
		}

		// Token: 0x060015CF RID: 5583 RVA: 0x00060AEC File Offset: 0x0005ECEC
		private async Task<DtdParser.Token> ScanElement3Async()
		{
			char c = this.chars[this.curPos];
			DtdParser.Token token;
			if (c != '(')
			{
				if (c != '>')
				{
					await this.ScanQNameAsync().ConfigureAwait(false);
					this.scanningFunction = DtdParser.ScanningFunction.Element4;
					token = DtdParser.Token.QName;
				}
				else
				{
					this.curPos++;
					this.scanningFunction = DtdParser.ScanningFunction.SubsetContent;
					token = DtdParser.Token.GreaterThan;
				}
			}
			else
			{
				this.curPos++;
				token = DtdParser.Token.LeftParen;
			}
			return token;
		}

		// Token: 0x060015D0 RID: 5584 RVA: 0x00060B30 File Offset: 0x0005ED30
		private async Task<DtdParser.Token> ScanAttlist1Async()
		{
			char c = this.chars[this.curPos];
			DtdParser.Token token;
			if (c == '>')
			{
				this.curPos++;
				this.scanningFunction = DtdParser.ScanningFunction.SubsetContent;
				token = DtdParser.Token.GreaterThan;
			}
			else
			{
				if (!this.whitespaceSeen)
				{
					this.Throw(this.curPos, "Xml_ExpectingWhiteSpace", this.ParseUnexpectedToken(this.curPos));
				}
				await this.ScanQNameAsync().ConfigureAwait(false);
				this.scanningFunction = DtdParser.ScanningFunction.Attlist2;
				token = DtdParser.Token.QName;
			}
			return token;
		}

		// Token: 0x060015D1 RID: 5585 RVA: 0x00060B74 File Offset: 0x0005ED74
		private async Task<DtdParser.Token> ScanAttlist2Async()
		{
			for (;;)
			{
				char c = this.chars[this.curPos];
				if (c <= 'C')
				{
					if (c == '(')
					{
						break;
					}
					if (c != 'C')
					{
						goto IL_049A;
					}
					if (this.charsUsed - this.curPos >= 5)
					{
						goto Block_6;
					}
				}
				else if (c != 'E')
				{
					if (c != 'I')
					{
						if (c != 'N')
						{
							goto IL_049A;
						}
						if (this.charsUsed - this.curPos >= 8 || this.readerAdapter.IsEof)
						{
							char c2 = this.chars[this.curPos + 1];
							if (c2 == 'M')
							{
								goto IL_03D2;
							}
							if (c2 == 'O')
							{
								goto Block_24;
							}
							this.Throw(this.curPos, "Xml_InvalidAttributeType");
						}
					}
					else if (this.charsUsed - this.curPos >= 6)
					{
						goto Block_17;
					}
				}
				else if (this.charsUsed - this.curPos >= 9)
				{
					this.scanningFunction = DtdParser.ScanningFunction.Attlist6;
					if (this.chars[this.curPos + 1] != 'N' || this.chars[this.curPos + 2] != 'T' || this.chars[this.curPos + 3] != 'I' || this.chars[this.curPos + 4] != 'T')
					{
						this.Throw(this.curPos, "Xml_InvalidAttributeType");
					}
					char c3 = this.chars[this.curPos + 5];
					if (c3 == 'I')
					{
						goto IL_019D;
					}
					if (c3 == 'Y')
					{
						goto IL_01E9;
					}
					this.Throw(this.curPos, "Xml_InvalidAttributeType");
				}
				IL_04AB:
				ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.ReadDataAsync().ConfigureAwait(false).GetAwaiter();
				if (!configuredTaskAwaiter.IsCompleted)
				{
					await configuredTaskAwaiter;
					ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
					configuredTaskAwaiter = configuredTaskAwaiter2;
					configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter);
				}
				if (configuredTaskAwaiter.GetResult() == 0)
				{
					this.Throw(this.curPos, "Xml_IncompleteDtdContent");
					continue;
				}
				continue;
				IL_049A:
				this.Throw(this.curPos, "Xml_InvalidAttributeType");
				goto IL_04AB;
			}
			this.curPos++;
			this.scanningFunction = DtdParser.ScanningFunction.Nmtoken;
			this.nextScaningFunction = DtdParser.ScanningFunction.Attlist5;
			return DtdParser.Token.LeftParen;
			Block_6:
			if (this.chars[this.curPos + 1] != 'D' || this.chars[this.curPos + 2] != 'A' || this.chars[this.curPos + 3] != 'T' || this.chars[this.curPos + 4] != 'A')
			{
				this.Throw(this.curPos, "Xml_InvalidAttributeType1");
			}
			this.curPos += 5;
			this.scanningFunction = DtdParser.ScanningFunction.Attlist6;
			return DtdParser.Token.CDATA;
			IL_019D:
			if (this.chars[this.curPos + 6] != 'E' || this.chars[this.curPos + 7] != 'S')
			{
				this.Throw(this.curPos, "Xml_InvalidAttributeType");
			}
			this.curPos += 8;
			return DtdParser.Token.ENTITIES;
			IL_01E9:
			this.curPos += 6;
			return DtdParser.Token.ENTITY;
			Block_17:
			this.scanningFunction = DtdParser.ScanningFunction.Attlist6;
			if (this.chars[this.curPos + 1] != 'D')
			{
				this.Throw(this.curPos, "Xml_InvalidAttributeType");
			}
			if (this.chars[this.curPos + 2] != 'R')
			{
				this.curPos += 2;
				return DtdParser.Token.ID;
			}
			if (this.chars[this.curPos + 3] != 'E' || this.chars[this.curPos + 4] != 'F')
			{
				this.Throw(this.curPos, "Xml_InvalidAttributeType");
			}
			if (this.chars[this.curPos + 5] != 'S')
			{
				this.curPos += 5;
				return DtdParser.Token.IDREF;
			}
			this.curPos += 6;
			return DtdParser.Token.IDREFS;
			Block_24:
			if (this.chars[this.curPos + 2] != 'T' || this.chars[this.curPos + 3] != 'A' || this.chars[this.curPos + 4] != 'T' || this.chars[this.curPos + 5] != 'I' || this.chars[this.curPos + 6] != 'O' || this.chars[this.curPos + 7] != 'N')
			{
				this.Throw(this.curPos, "Xml_InvalidAttributeType");
			}
			this.curPos += 8;
			this.scanningFunction = DtdParser.ScanningFunction.Attlist3;
			return DtdParser.Token.NOTATION;
			IL_03D2:
			if (this.chars[this.curPos + 2] != 'T' || this.chars[this.curPos + 3] != 'O' || this.chars[this.curPos + 4] != 'K' || this.chars[this.curPos + 5] != 'E' || this.chars[this.curPos + 6] != 'N')
			{
				this.Throw(this.curPos, "Xml_InvalidAttributeType");
			}
			this.scanningFunction = DtdParser.ScanningFunction.Attlist6;
			DtdParser.Token token;
			if (this.chars[this.curPos + 7] == 'S')
			{
				this.curPos += 8;
				token = DtdParser.Token.NMTOKENS;
			}
			else
			{
				this.curPos += 7;
				token = DtdParser.Token.NMTOKEN;
			}
			return token;
		}

		// Token: 0x060015D2 RID: 5586 RVA: 0x00060BB8 File Offset: 0x0005EDB8
		private async Task<DtdParser.Token> ScanAttlist6Async()
		{
			for (;;)
			{
				char c = this.chars[this.curPos];
				if (c == '"')
				{
					break;
				}
				if (c != '#')
				{
					if (c == '\'')
					{
						break;
					}
					this.Throw(this.curPos, "Xml_ExpectAttType");
				}
				else if (this.charsUsed - this.curPos >= 6)
				{
					char c2 = this.chars[this.curPos + 1];
					if (c2 == 'F')
					{
						goto IL_0271;
					}
					if (c2 != 'I')
					{
						if (c2 == 'R')
						{
							if (this.charsUsed - this.curPos >= 9)
							{
								goto Block_6;
							}
						}
						else
						{
							this.Throw(this.curPos, "Xml_ExpectAttType");
						}
					}
					else if (this.charsUsed - this.curPos >= 8)
					{
						goto Block_13;
					}
				}
				ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.ReadDataAsync().ConfigureAwait(false).GetAwaiter();
				if (!configuredTaskAwaiter.IsCompleted)
				{
					await configuredTaskAwaiter;
					ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
					configuredTaskAwaiter = configuredTaskAwaiter2;
					configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter);
				}
				if (configuredTaskAwaiter.GetResult() == 0)
				{
					this.Throw(this.curPos, "Xml_IncompleteDtdContent");
				}
			}
			await this.ScanLiteralAsync(DtdParser.LiteralType.AttributeValue).ConfigureAwait(false);
			this.scanningFunction = DtdParser.ScanningFunction.Attlist1;
			return DtdParser.Token.Literal;
			Block_6:
			if (this.chars[this.curPos + 2] != 'E' || this.chars[this.curPos + 3] != 'Q' || this.chars[this.curPos + 4] != 'U' || this.chars[this.curPos + 5] != 'I' || this.chars[this.curPos + 6] != 'R' || this.chars[this.curPos + 7] != 'E' || this.chars[this.curPos + 8] != 'D')
			{
				this.Throw(this.curPos, "Xml_ExpectAttType");
			}
			this.curPos += 9;
			this.scanningFunction = DtdParser.ScanningFunction.Attlist1;
			return DtdParser.Token.REQUIRED;
			Block_13:
			if (this.chars[this.curPos + 2] != 'M' || this.chars[this.curPos + 3] != 'P' || this.chars[this.curPos + 4] != 'L' || this.chars[this.curPos + 5] != 'I' || this.chars[this.curPos + 6] != 'E' || this.chars[this.curPos + 7] != 'D')
			{
				this.Throw(this.curPos, "Xml_ExpectAttType");
			}
			this.curPos += 8;
			this.scanningFunction = DtdParser.ScanningFunction.Attlist1;
			return DtdParser.Token.IMPLIED;
			IL_0271:
			if (this.chars[this.curPos + 2] != 'I' || this.chars[this.curPos + 3] != 'X' || this.chars[this.curPos + 4] != 'E' || this.chars[this.curPos + 5] != 'D')
			{
				this.Throw(this.curPos, "Xml_ExpectAttType");
			}
			this.curPos += 6;
			this.scanningFunction = DtdParser.ScanningFunction.Attlist7;
			return DtdParser.Token.FIXED;
		}

		// Token: 0x060015D3 RID: 5587 RVA: 0x00060BFC File Offset: 0x0005EDFC
		private unsafe async Task<DtdParser.Token> ScanLiteralAsync(DtdParser.LiteralType literalType)
		{
			char quoteChar = this.chars[this.curPos];
			char replaceChar = ((literalType == DtdParser.LiteralType.AttributeValue) ? ' ' : '\n');
			int startQuoteEntityId = this.currentEntityId;
			this.literalLineInfo.Set(this.LineNo, this.LinePos);
			this.curPos++;
			this.tokenStartPos = this.curPos;
			this.stringBuilder.Length = 0;
			for (;;)
			{
				if ((this.xmlCharType.charProperties[this.chars[this.curPos]] & 128) == 0 || this.chars[this.curPos] == '%')
				{
					if (this.chars[this.curPos] == quoteChar && this.currentEntityId == startQuoteEntityId)
					{
						break;
					}
					int num = this.curPos - this.tokenStartPos;
					if (num > 0)
					{
						this.stringBuilder.Append(this.chars, this.tokenStartPos, num);
						this.tokenStartPos = this.curPos;
					}
					char c = this.chars[this.curPos];
					if (c <= '\'')
					{
						switch (c)
						{
						case '\t':
							if (literalType == DtdParser.LiteralType.AttributeValue && this.Normalize)
							{
								this.stringBuilder.Append(' ');
								this.tokenStartPos++;
							}
							this.curPos++;
							continue;
						case '\n':
							this.curPos++;
							if (this.Normalize)
							{
								this.stringBuilder.Append(replaceChar);
								this.tokenStartPos = this.curPos;
							}
							this.readerAdapter.OnNewLine(this.curPos);
							continue;
						case '\v':
						case '\f':
							goto IL_07C8;
						case '\r':
							if (this.chars[this.curPos + 1] == '\n')
							{
								if (this.Normalize)
								{
									if (literalType == DtdParser.LiteralType.AttributeValue)
									{
										this.stringBuilder.Append(this.readerAdapter.IsEntityEolNormalized ? "  " : " ");
									}
									else
									{
										this.stringBuilder.Append(this.readerAdapter.IsEntityEolNormalized ? "\r\n" : "\n");
									}
									this.tokenStartPos = this.curPos + 2;
									this.SaveParsingBuffer();
									IDtdParserAdapter dtdParserAdapter = this.readerAdapter;
									int currentPosition = dtdParserAdapter.CurrentPosition;
									dtdParserAdapter.CurrentPosition = currentPosition + 1;
								}
								this.curPos += 2;
							}
							else
							{
								if (this.curPos + 1 == this.charsUsed)
								{
									goto IL_0853;
								}
								this.curPos++;
								if (this.Normalize)
								{
									this.stringBuilder.Append(replaceChar);
									this.tokenStartPos = this.curPos;
								}
							}
							this.readerAdapter.OnNewLine(this.curPos);
							continue;
						default:
							switch (c)
							{
							case '"':
							case '\'':
								break;
							case '#':
							case '$':
								goto IL_07C8;
							case '%':
								if (literalType != DtdParser.LiteralType.EntityReplText)
								{
									this.curPos++;
									continue;
								}
								await this.HandleEntityReferenceAsync(true, true, literalType == DtdParser.LiteralType.AttributeValue).ConfigureAwait(false);
								this.tokenStartPos = this.curPos;
								continue;
							case '&':
								if (literalType == DtdParser.LiteralType.SystemOrPublicID)
								{
									this.curPos++;
									continue;
								}
								if (this.curPos + 1 == this.charsUsed)
								{
									goto IL_0853;
								}
								if (this.chars[this.curPos + 1] == '#')
								{
									this.SaveParsingBuffer();
									int num2 = await this.readerAdapter.ParseNumericCharRefAsync(this.SaveInternalSubsetValue ? this.internalSubsetValueSb : null).ConfigureAwait(false);
									this.LoadParsingBuffer();
									this.stringBuilder.Append(this.chars, this.curPos, num2 - this.curPos);
									this.readerAdapter.CurrentPosition = num2;
									this.tokenStartPos = num2;
									this.curPos = num2;
									continue;
								}
								this.SaveParsingBuffer();
								if (literalType == DtdParser.LiteralType.AttributeValue)
								{
									int num3 = await this.readerAdapter.ParseNamedCharRefAsync(true, this.SaveInternalSubsetValue ? this.internalSubsetValueSb : null).ConfigureAwait(false);
									this.LoadParsingBuffer();
									if (num3 >= 0)
									{
										this.stringBuilder.Append(this.chars, this.curPos, num3 - this.curPos);
										this.readerAdapter.CurrentPosition = num3;
										this.tokenStartPos = num3;
										this.curPos = num3;
										continue;
									}
									await this.HandleEntityReferenceAsync(false, true, true).ConfigureAwait(false);
									this.tokenStartPos = this.curPos;
									continue;
								}
								else
								{
									int num4 = await this.readerAdapter.ParseNamedCharRefAsync(false, null).ConfigureAwait(false);
									this.LoadParsingBuffer();
									if (num4 >= 0)
									{
										this.tokenStartPos = this.curPos;
										this.curPos = num4;
										continue;
									}
									this.stringBuilder.Append('&');
									this.curPos++;
									this.tokenStartPos = this.curPos;
									this.VerifyEntityReference(this.ScanEntityName(), false, false, false);
									continue;
								}
								break;
							default:
								goto IL_07C8;
							}
							break;
						}
					}
					else
					{
						if (c == '<')
						{
							if (literalType == DtdParser.LiteralType.AttributeValue)
							{
								this.Throw(this.curPos, "Xml_BadAttributeChar", XmlException.BuildCharExceptionArgs('<', '\0'));
							}
							this.curPos++;
							continue;
						}
						if (c != '>')
						{
							goto IL_07C8;
						}
					}
					this.curPos++;
					continue;
					IL_07C8:
					if (this.curPos != this.charsUsed)
					{
						if (!XmlCharType.IsHighSurrogate((int)this.chars[this.curPos]))
						{
							goto IL_0833;
						}
						if (this.curPos + 1 != this.charsUsed)
						{
							this.curPos++;
							if (XmlCharType.IsLowSurrogate((int)this.chars[this.curPos]))
							{
								this.curPos++;
								continue;
							}
							goto IL_0833;
						}
					}
					IL_0853:
					bool flag = this.readerAdapter.IsEof;
					if (!flag)
					{
						flag = await this.ReadDataAsync().ConfigureAwait(false) == 0;
					}
					if (flag && (literalType == DtdParser.LiteralType.SystemOrPublicID || !this.HandleEntityEnd(true)))
					{
						this.Throw(this.curPos, "Xml_UnclosedQuote");
					}
					this.tokenStartPos = this.curPos;
				}
				else
				{
					this.curPos++;
				}
			}
			if (this.stringBuilder.Length > 0)
			{
				this.stringBuilder.Append(this.chars, this.tokenStartPos, this.curPos - this.tokenStartPos);
			}
			this.curPos++;
			this.literalQuoteChar = quoteChar;
			return DtdParser.Token.Literal;
			IL_0833:
			this.ThrowInvalidChar(this.chars, this.charsUsed, this.curPos);
			return DtdParser.Token.None;
		}

		// Token: 0x060015D4 RID: 5588 RVA: 0x00060C48 File Offset: 0x0005EE48
		private async Task<DtdParser.Token> ScanNotation1Async()
		{
			char c = this.chars[this.curPos];
			DtdParser.Token token;
			if (c != 'P')
			{
				if (c != 'S')
				{
					this.Throw(this.curPos, "Xml_ExpectExternalOrPublicId");
					token = DtdParser.Token.None;
				}
				else
				{
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.EatSystemKeywordAsync().ConfigureAwait(false).GetAwaiter();
					if (!configuredTaskAwaiter.IsCompleted)
					{
						await configuredTaskAwaiter;
						ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
						configuredTaskAwaiter = configuredTaskAwaiter2;
						configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
					}
					if (!configuredTaskAwaiter.GetResult())
					{
						this.Throw(this.curPos, "Xml_ExpectExternalOrClose");
					}
					this.nextScaningFunction = DtdParser.ScanningFunction.ClosingTag;
					this.scanningFunction = DtdParser.ScanningFunction.SystemId;
					token = DtdParser.Token.SYSTEM;
				}
			}
			else
			{
				ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter3 = this.EatPublicKeywordAsync().ConfigureAwait(false).GetAwaiter();
				if (!configuredTaskAwaiter3.IsCompleted)
				{
					await configuredTaskAwaiter3;
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
					configuredTaskAwaiter3 = configuredTaskAwaiter2;
					configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
				}
				if (!configuredTaskAwaiter3.GetResult())
				{
					this.Throw(this.curPos, "Xml_ExpectExternalOrClose");
				}
				this.nextScaningFunction = DtdParser.ScanningFunction.ClosingTag;
				this.scanningFunction = DtdParser.ScanningFunction.PublicId1;
				token = DtdParser.Token.PUBLIC;
			}
			return token;
		}

		// Token: 0x060015D5 RID: 5589 RVA: 0x00060C8C File Offset: 0x0005EE8C
		private async Task<DtdParser.Token> ScanSystemIdAsync()
		{
			if (this.chars[this.curPos] != '"' && this.chars[this.curPos] != '\'')
			{
				this.ThrowUnexpectedToken(this.curPos, "\"", "'");
			}
			await this.ScanLiteralAsync(DtdParser.LiteralType.SystemOrPublicID).ConfigureAwait(false);
			this.scanningFunction = this.nextScaningFunction;
			return DtdParser.Token.Literal;
		}

		// Token: 0x060015D6 RID: 5590 RVA: 0x00060CD0 File Offset: 0x0005EED0
		private async Task<DtdParser.Token> ScanEntity1Async()
		{
			DtdParser.Token token;
			if (this.chars[this.curPos] == '%')
			{
				this.curPos++;
				this.nextScaningFunction = DtdParser.ScanningFunction.Entity2;
				this.scanningFunction = DtdParser.ScanningFunction.Name;
				token = DtdParser.Token.Percent;
			}
			else
			{
				await this.ScanNameAsync().ConfigureAwait(false);
				this.scanningFunction = DtdParser.ScanningFunction.Entity2;
				token = DtdParser.Token.Name;
			}
			return token;
		}

		// Token: 0x060015D7 RID: 5591 RVA: 0x00060D14 File Offset: 0x0005EF14
		private async Task<DtdParser.Token> ScanEntity2Async()
		{
			char c = this.chars[this.curPos];
			if (c <= '\'')
			{
				if (c == '"' || c == '\'')
				{
					await this.ScanLiteralAsync(DtdParser.LiteralType.EntityReplText).ConfigureAwait(false);
					this.scanningFunction = DtdParser.ScanningFunction.ClosingTag;
					return DtdParser.Token.Literal;
				}
			}
			else
			{
				ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
				if (c == 'P')
				{
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.EatPublicKeywordAsync().ConfigureAwait(false).GetAwaiter();
					if (!configuredTaskAwaiter.IsCompleted)
					{
						await configuredTaskAwaiter;
						configuredTaskAwaiter = configuredTaskAwaiter2;
						configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
					}
					if (!configuredTaskAwaiter.GetResult())
					{
						this.Throw(this.curPos, "Xml_ExpectExternalOrClose");
					}
					this.nextScaningFunction = DtdParser.ScanningFunction.Entity3;
					this.scanningFunction = DtdParser.ScanningFunction.PublicId1;
					return DtdParser.Token.PUBLIC;
				}
				if (c == 'S')
				{
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter3 = this.EatSystemKeywordAsync().ConfigureAwait(false).GetAwaiter();
					if (!configuredTaskAwaiter3.IsCompleted)
					{
						await configuredTaskAwaiter3;
						configuredTaskAwaiter3 = configuredTaskAwaiter2;
						configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
					}
					if (!configuredTaskAwaiter3.GetResult())
					{
						this.Throw(this.curPos, "Xml_ExpectExternalOrClose");
					}
					this.nextScaningFunction = DtdParser.ScanningFunction.Entity3;
					this.scanningFunction = DtdParser.ScanningFunction.SystemId;
					return DtdParser.Token.SYSTEM;
				}
			}
			this.Throw(this.curPos, "Xml_ExpectExternalIdOrEntityValue");
			return DtdParser.Token.None;
		}

		// Token: 0x060015D8 RID: 5592 RVA: 0x00060D58 File Offset: 0x0005EF58
		private async Task<DtdParser.Token> ScanEntity3Async()
		{
			if (this.chars[this.curPos] == 'N')
			{
				while (this.charsUsed - this.curPos < 5)
				{
					int num = await this.ReadDataAsync().ConfigureAwait(false);
					if (num == 0)
					{
						goto IL_0111;
					}
				}
				if (this.chars[this.curPos + 1] == 'D' && this.chars[this.curPos + 2] == 'A' && this.chars[this.curPos + 3] == 'T' && this.chars[this.curPos + 4] == 'A')
				{
					this.curPos += 5;
					this.scanningFunction = DtdParser.ScanningFunction.Name;
					this.nextScaningFunction = DtdParser.ScanningFunction.ClosingTag;
					return DtdParser.Token.NData;
				}
			}
			IL_0111:
			this.scanningFunction = DtdParser.ScanningFunction.ClosingTag;
			return DtdParser.Token.None;
		}

		// Token: 0x060015D9 RID: 5593 RVA: 0x00060D9C File Offset: 0x0005EF9C
		private async Task<DtdParser.Token> ScanPublicId1Async()
		{
			if (this.chars[this.curPos] != '"' && this.chars[this.curPos] != '\'')
			{
				this.ThrowUnexpectedToken(this.curPos, "\"", "'");
			}
			await this.ScanLiteralAsync(DtdParser.LiteralType.SystemOrPublicID).ConfigureAwait(false);
			this.scanningFunction = DtdParser.ScanningFunction.PublicId2;
			return DtdParser.Token.Literal;
		}

		// Token: 0x060015DA RID: 5594 RVA: 0x00060DE0 File Offset: 0x0005EFE0
		private async Task<DtdParser.Token> ScanPublicId2Async()
		{
			DtdParser.Token token;
			if (this.chars[this.curPos] != '"' && this.chars[this.curPos] != '\'')
			{
				this.scanningFunction = this.nextScaningFunction;
				token = DtdParser.Token.None;
			}
			else
			{
				await this.ScanLiteralAsync(DtdParser.LiteralType.SystemOrPublicID).ConfigureAwait(false);
				this.scanningFunction = this.nextScaningFunction;
				token = DtdParser.Token.Literal;
			}
			return token;
		}

		// Token: 0x060015DB RID: 5595 RVA: 0x00060E24 File Offset: 0x0005F024
		private async Task<DtdParser.Token> ScanCondSection1Async()
		{
			if (this.chars[this.curPos] != 'I')
			{
				this.Throw(this.curPos, "Xml_ExpectIgnoreOrInclude");
			}
			this.curPos++;
			for (;;)
			{
				if (this.charsUsed - this.curPos >= 5)
				{
					char c = this.chars[this.curPos];
					if (c == 'G')
					{
						goto IL_013A;
					}
					if (c != 'N')
					{
						goto IL_01C8;
					}
					if (this.charsUsed - this.curPos >= 6)
					{
						break;
					}
				}
				ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.ReadDataAsync().ConfigureAwait(false).GetAwaiter();
				if (!configuredTaskAwaiter.IsCompleted)
				{
					await configuredTaskAwaiter;
					ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
					configuredTaskAwaiter = configuredTaskAwaiter2;
					configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter);
				}
				if (configuredTaskAwaiter.GetResult() == 0)
				{
					this.Throw(this.curPos, "Xml_IncompleteDtdContent");
				}
			}
			if (this.chars[this.curPos + 1] == 'C' && this.chars[this.curPos + 2] == 'L' && this.chars[this.curPos + 3] == 'U' && this.chars[this.curPos + 4] == 'D' && this.chars[this.curPos + 5] == 'E' && !this.xmlCharType.IsNameSingleChar(this.chars[this.curPos + 6]))
			{
				this.nextScaningFunction = DtdParser.ScanningFunction.SubsetContent;
				this.scanningFunction = DtdParser.ScanningFunction.CondSection2;
				this.curPos += 6;
				return DtdParser.Token.INCLUDE;
			}
			goto IL_01C8;
			IL_013A:
			if (this.chars[this.curPos + 1] == 'N' && this.chars[this.curPos + 2] == 'O' && this.chars[this.curPos + 3] == 'R' && this.chars[this.curPos + 4] == 'E' && !this.xmlCharType.IsNameSingleChar(this.chars[this.curPos + 5]))
			{
				this.nextScaningFunction = DtdParser.ScanningFunction.CondSection3;
				this.scanningFunction = DtdParser.ScanningFunction.CondSection2;
				this.curPos += 5;
				return DtdParser.Token.IGNORE;
			}
			IL_01C8:
			this.Throw(this.curPos - 1, "Xml_ExpectIgnoreOrInclude");
			return DtdParser.Token.None;
		}

		// Token: 0x060015DC RID: 5596 RVA: 0x00060E68 File Offset: 0x0005F068
		private unsafe async Task<DtdParser.Token> ScanCondSection3Async()
		{
			int ignoreSectionDepth = 0;
			for (;;)
			{
				if ((this.xmlCharType.charProperties[this.chars[this.curPos]] & 64) == 0 || this.chars[this.curPos] == ']')
				{
					char c = this.chars[this.curPos];
					if (c <= '&')
					{
						switch (c)
						{
						case '\t':
							break;
						case '\n':
							this.curPos++;
							this.readerAdapter.OnNewLine(this.curPos);
							continue;
						case '\v':
						case '\f':
							goto IL_025A;
						case '\r':
							if (this.chars[this.curPos + 1] == '\n')
							{
								this.curPos += 2;
							}
							else
							{
								if (this.curPos + 1 >= this.charsUsed && !this.readerAdapter.IsEof)
								{
									goto IL_02E5;
								}
								this.curPos++;
							}
							this.readerAdapter.OnNewLine(this.curPos);
							continue;
						default:
							if (c != '"' && c != '&')
							{
								goto IL_025A;
							}
							break;
						}
					}
					else if (c != '\'')
					{
						if (c != '<')
						{
							if (c != ']')
							{
								goto IL_025A;
							}
							if (this.charsUsed - this.curPos < 3)
							{
								goto IL_02E5;
							}
							if (this.chars[this.curPos + 1] != ']' || this.chars[this.curPos + 2] != '>')
							{
								this.curPos++;
								continue;
							}
							if (ignoreSectionDepth > 0)
							{
								int num = ignoreSectionDepth;
								ignoreSectionDepth = num - 1;
								this.curPos += 3;
								continue;
							}
							break;
						}
						else
						{
							if (this.charsUsed - this.curPos < 3)
							{
								goto IL_02E5;
							}
							if (this.chars[this.curPos + 1] != '!' || this.chars[this.curPos + 2] != '[')
							{
								this.curPos++;
								continue;
							}
							int num = ignoreSectionDepth;
							ignoreSectionDepth = num + 1;
							this.curPos += 3;
							continue;
						}
					}
					this.curPos++;
					continue;
					IL_025A:
					if (this.curPos != this.charsUsed)
					{
						char c2 = this.chars[this.curPos];
						if (!XmlCharType.IsHighSurrogate((int)c2))
						{
							goto IL_02C5;
						}
						if (this.curPos + 1 != this.charsUsed)
						{
							this.curPos++;
							if (XmlCharType.IsLowSurrogate((int)this.chars[this.curPos]))
							{
								this.curPos++;
								continue;
							}
							goto IL_02C5;
						}
					}
					IL_02E5:
					bool isEof = this.readerAdapter.IsEof;
					bool flag = isEof;
					if (!flag)
					{
						int num2 = await this.ReadDataAsync().ConfigureAwait(false);
						flag = num2 == 0;
					}
					if (flag)
					{
						if (this.HandleEntityEnd(false))
						{
							continue;
						}
						this.Throw(this.curPos, "Xml_UnclosedConditionalSection");
					}
					this.tokenStartPos = this.curPos;
				}
				else
				{
					this.curPos++;
				}
			}
			this.curPos += 3;
			this.scanningFunction = DtdParser.ScanningFunction.SubsetContent;
			return DtdParser.Token.CondSectionEnd;
			IL_02C5:
			this.ThrowInvalidChar(this.chars, this.charsUsed, this.curPos);
			return DtdParser.Token.None;
		}

		// Token: 0x060015DD RID: 5597 RVA: 0x00060EAB File Offset: 0x0005F0AB
		private Task ScanNameAsync()
		{
			return this.ScanQNameAsync(false);
		}

		// Token: 0x060015DE RID: 5598 RVA: 0x00060EB4 File Offset: 0x0005F0B4
		private Task ScanQNameAsync()
		{
			return this.ScanQNameAsync(this.SupportNamespaces);
		}

		// Token: 0x060015DF RID: 5599 RVA: 0x00060EC4 File Offset: 0x0005F0C4
		private unsafe async Task ScanQNameAsync(bool isQName)
		{
			this.tokenStartPos = this.curPos;
			int colonOffset = -1;
			for (;;)
			{
				bool flag = false;
				if ((this.xmlCharType.charProperties[this.chars[this.curPos]] & 4) != 0 || this.chars[this.curPos] == ':')
				{
					this.curPos++;
				}
				else if (this.curPos + 1 >= this.charsUsed)
				{
					flag = true;
				}
				else
				{
					this.Throw(this.curPos, "Xml_BadStartNameChar", XmlException.BuildCharExceptionArgs(this.chars, this.charsUsed, this.curPos));
				}
				ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
				if (flag)
				{
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.ReadDataInNameAsync().ConfigureAwait(false).GetAwaiter();
					if (!configuredTaskAwaiter.IsCompleted)
					{
						await configuredTaskAwaiter;
						configuredTaskAwaiter = configuredTaskAwaiter2;
						configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
					}
					if (configuredTaskAwaiter.GetResult())
					{
						continue;
					}
					this.Throw(this.curPos, "Xml_UnexpectedEOF", "Name");
				}
				for (;;)
				{
					if ((this.xmlCharType.charProperties[this.chars[this.curPos]] & 8) != 0)
					{
						this.curPos++;
					}
					else if (this.chars[this.curPos] == ':')
					{
						if (isQName)
						{
							break;
						}
						this.curPos++;
					}
					else
					{
						if (this.curPos != this.charsUsed)
						{
							goto IL_027E;
						}
						ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter3 = this.ReadDataInNameAsync().ConfigureAwait(false).GetAwaiter();
						if (!configuredTaskAwaiter3.IsCompleted)
						{
							await configuredTaskAwaiter3;
							configuredTaskAwaiter3 = configuredTaskAwaiter2;
							configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
						}
						if (!configuredTaskAwaiter3.GetResult())
						{
							goto Block_12;
						}
					}
				}
				if (colonOffset != -1)
				{
					this.Throw(this.curPos, "Xml_BadNameChar", XmlException.BuildCharExceptionArgs(':', '\0'));
				}
				colonOffset = this.curPos - this.tokenStartPos;
				this.curPos++;
			}
			Block_12:
			if (this.tokenStartPos == this.curPos)
			{
				this.Throw(this.curPos, "Xml_UnexpectedEOF", "Name");
			}
			IL_027E:
			this.colonPos = ((colonOffset == -1) ? (-1) : (this.tokenStartPos + colonOffset));
		}

		// Token: 0x060015E0 RID: 5600 RVA: 0x00060F10 File Offset: 0x0005F110
		private async Task<bool> ReadDataInNameAsync()
		{
			int offset = this.curPos - this.tokenStartPos;
			this.curPos = this.tokenStartPos;
			int num = await this.ReadDataAsync().ConfigureAwait(false);
			bool flag = num != 0;
			this.tokenStartPos = this.curPos;
			this.curPos += offset;
			return flag;
		}

		// Token: 0x060015E1 RID: 5601 RVA: 0x00060F54 File Offset: 0x0005F154
		private unsafe async Task ScanNmtokenAsync()
		{
			this.tokenStartPos = this.curPos;
			int len;
			for (;;)
			{
				if ((this.xmlCharType.charProperties[this.chars[this.curPos]] & 8) != 0 || this.chars[this.curPos] == ':')
				{
					this.curPos++;
				}
				else
				{
					if (this.curPos < this.charsUsed)
					{
						break;
					}
					len = this.curPos - this.tokenStartPos;
					this.curPos = this.tokenStartPos;
					ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.ReadDataAsync().ConfigureAwait(false).GetAwaiter();
					if (!configuredTaskAwaiter.IsCompleted)
					{
						await configuredTaskAwaiter;
						ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
						configuredTaskAwaiter = configuredTaskAwaiter2;
						configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter);
					}
					if (configuredTaskAwaiter.GetResult() == 0)
					{
						if (len > 0)
						{
							goto Block_6;
						}
						this.Throw(this.curPos, "Xml_UnexpectedEOF", "NmToken");
					}
					this.tokenStartPos = this.curPos;
					this.curPos += len;
				}
			}
			if (this.curPos - this.tokenStartPos == 0)
			{
				this.Throw(this.curPos, "Xml_BadNameChar", XmlException.BuildCharExceptionArgs(this.chars, this.charsUsed, this.curPos));
			}
			return;
			Block_6:
			this.tokenStartPos = this.curPos;
			this.curPos += len;
		}

		// Token: 0x060015E2 RID: 5602 RVA: 0x00060F98 File Offset: 0x0005F198
		private async Task<bool> EatPublicKeywordAsync()
		{
			while (this.charsUsed - this.curPos < 6)
			{
				ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.ReadDataAsync().ConfigureAwait(false).GetAwaiter();
				if (!configuredTaskAwaiter.IsCompleted)
				{
					await configuredTaskAwaiter;
					ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
					configuredTaskAwaiter = configuredTaskAwaiter2;
					configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter);
				}
				if (configuredTaskAwaiter.GetResult() == 0)
				{
					return false;
				}
			}
			if (this.chars[this.curPos + 1] != 'U' || this.chars[this.curPos + 2] != 'B' || this.chars[this.curPos + 3] != 'L' || this.chars[this.curPos + 4] != 'I' || this.chars[this.curPos + 5] != 'C')
			{
				return false;
			}
			this.curPos += 6;
			return true;
		}

		// Token: 0x060015E3 RID: 5603 RVA: 0x00060FDC File Offset: 0x0005F1DC
		private async Task<bool> EatSystemKeywordAsync()
		{
			while (this.charsUsed - this.curPos < 6)
			{
				ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.ReadDataAsync().ConfigureAwait(false).GetAwaiter();
				if (!configuredTaskAwaiter.IsCompleted)
				{
					await configuredTaskAwaiter;
					ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
					configuredTaskAwaiter = configuredTaskAwaiter2;
					configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<int>.ConfiguredTaskAwaiter);
				}
				if (configuredTaskAwaiter.GetResult() == 0)
				{
					return false;
				}
			}
			if (this.chars[this.curPos + 1] != 'Y' || this.chars[this.curPos + 2] != 'S' || this.chars[this.curPos + 3] != 'T' || this.chars[this.curPos + 4] != 'E' || this.chars[this.curPos + 5] != 'M')
			{
				return false;
			}
			this.curPos += 6;
			return true;
		}

		// Token: 0x060015E4 RID: 5604 RVA: 0x00061020 File Offset: 0x0005F220
		private async Task<int> ReadDataAsync()
		{
			this.SaveParsingBuffer();
			int num = await this.readerAdapter.ReadDataAsync().ConfigureAwait(false);
			int num2 = num;
			this.LoadParsingBuffer();
			return num2;
		}

		// Token: 0x060015E5 RID: 5605 RVA: 0x00061063 File Offset: 0x0005F263
		private Task<bool> HandleEntityReferenceAsync(bool paramEntity, bool inLiteral, bool inAttribute)
		{
			this.curPos++;
			return this.HandleEntityReferenceAsync(this.ScanEntityName(), paramEntity, inLiteral, inAttribute);
		}

		// Token: 0x060015E6 RID: 5606 RVA: 0x00061084 File Offset: 0x0005F284
		private async Task<bool> HandleEntityReferenceAsync(XmlQualifiedName entityName, bool paramEntity, bool inLiteral, bool inAttribute)
		{
			this.SaveParsingBuffer();
			if (paramEntity && this.ParsingInternalSubset && !this.ParsingTopLevelMarkup)
			{
				this.Throw(this.curPos - entityName.Name.Length - 1, "Xml_InvalidParEntityRef");
			}
			SchemaEntity schemaEntity = this.VerifyEntityReference(entityName, paramEntity, true, inAttribute);
			bool flag;
			if (schemaEntity == null)
			{
				flag = false;
			}
			else
			{
				if (schemaEntity.ParsingInProgress)
				{
					this.Throw(this.curPos - entityName.Name.Length - 1, paramEntity ? "Xml_RecursiveParEntity" : "Xml_RecursiveGenEntity", entityName.Name);
				}
				int num;
				if (schemaEntity.IsExternal)
				{
					Tuple<int, bool> tuple = await this.readerAdapter.PushEntityAsync(schemaEntity).ConfigureAwait(false);
					Tuple<int, bool> tuple2 = tuple;
					num = tuple2.Item1;
					if (!tuple2.Item2)
					{
						return false;
					}
					this.externalEntitiesDepth++;
				}
				else
				{
					if (schemaEntity.Text.Length == 0)
					{
						return false;
					}
					Tuple<int, bool> tuple3 = await this.readerAdapter.PushEntityAsync(schemaEntity).ConfigureAwait(false);
					num = tuple3.Item1;
					if (!tuple3.Item2)
					{
						return false;
					}
				}
				this.currentEntityId = num;
				if (paramEntity && !inLiteral && this.scanningFunction != DtdParser.ScanningFunction.ParamEntitySpace)
				{
					this.savedScanningFunction = this.scanningFunction;
					this.scanningFunction = DtdParser.ScanningFunction.ParamEntitySpace;
				}
				this.LoadParsingBuffer();
				flag = true;
			}
			return flag;
		}

		// Token: 0x04000626 RID: 1574
		private IDtdParserAdapter readerAdapter;

		// Token: 0x04000627 RID: 1575
		private IDtdParserAdapterWithValidation readerAdapterWithValidation;

		// Token: 0x04000628 RID: 1576
		private XmlNameTable nameTable;

		// Token: 0x04000629 RID: 1577
		private SchemaInfo schemaInfo;

		// Token: 0x0400062A RID: 1578
		private XmlCharType xmlCharType = XmlCharType.Instance;

		// Token: 0x0400062B RID: 1579
		private string systemId = string.Empty;

		// Token: 0x0400062C RID: 1580
		private string publicId = string.Empty;

		// Token: 0x0400062D RID: 1581
		private bool normalize = true;

		// Token: 0x0400062E RID: 1582
		private bool validate;

		// Token: 0x0400062F RID: 1583
		private bool supportNamespaces = true;

		// Token: 0x04000630 RID: 1584
		private bool v1Compat;

		// Token: 0x04000631 RID: 1585
		private char[] chars;

		// Token: 0x04000632 RID: 1586
		private int charsUsed;

		// Token: 0x04000633 RID: 1587
		private int curPos;

		// Token: 0x04000634 RID: 1588
		private DtdParser.ScanningFunction scanningFunction;

		// Token: 0x04000635 RID: 1589
		private DtdParser.ScanningFunction nextScaningFunction;

		// Token: 0x04000636 RID: 1590
		private DtdParser.ScanningFunction savedScanningFunction;

		// Token: 0x04000637 RID: 1591
		private bool whitespaceSeen;

		// Token: 0x04000638 RID: 1592
		private int tokenStartPos;

		// Token: 0x04000639 RID: 1593
		private int colonPos;

		// Token: 0x0400063A RID: 1594
		private StringBuilder internalSubsetValueSb;

		// Token: 0x0400063B RID: 1595
		private int externalEntitiesDepth;

		// Token: 0x0400063C RID: 1596
		private int currentEntityId;

		// Token: 0x0400063D RID: 1597
		private bool freeFloatingDtd;

		// Token: 0x0400063E RID: 1598
		private bool hasFreeFloatingInternalSubset;

		// Token: 0x0400063F RID: 1599
		private StringBuilder stringBuilder;

		// Token: 0x04000640 RID: 1600
		private int condSectionDepth;

		// Token: 0x04000641 RID: 1601
		private LineInfo literalLineInfo = new LineInfo(0, 0);

		// Token: 0x04000642 RID: 1602
		private char literalQuoteChar = '"';

		// Token: 0x04000643 RID: 1603
		private string documentBaseUri = string.Empty;

		// Token: 0x04000644 RID: 1604
		private string externalDtdBaseUri = string.Empty;

		// Token: 0x04000645 RID: 1605
		private Dictionary<string, DtdParser.UndeclaredNotation> undeclaredNotations;

		// Token: 0x04000646 RID: 1606
		private int[] condSectionEntityIds;

		// Token: 0x04000647 RID: 1607
		private const int CondSectionEntityIdsInitialSize = 2;

		// Token: 0x02000441 RID: 1089
		private enum Token
		{
			// Token: 0x04001C5F RID: 7263
			CDATA,
			// Token: 0x04001C60 RID: 7264
			ID,
			// Token: 0x04001C61 RID: 7265
			IDREF,
			// Token: 0x04001C62 RID: 7266
			IDREFS,
			// Token: 0x04001C63 RID: 7267
			ENTITY,
			// Token: 0x04001C64 RID: 7268
			ENTITIES,
			// Token: 0x04001C65 RID: 7269
			NMTOKEN,
			// Token: 0x04001C66 RID: 7270
			NMTOKENS,
			// Token: 0x04001C67 RID: 7271
			NOTATION,
			// Token: 0x04001C68 RID: 7272
			None,
			// Token: 0x04001C69 RID: 7273
			PERef,
			// Token: 0x04001C6A RID: 7274
			AttlistDecl,
			// Token: 0x04001C6B RID: 7275
			ElementDecl,
			// Token: 0x04001C6C RID: 7276
			EntityDecl,
			// Token: 0x04001C6D RID: 7277
			NotationDecl,
			// Token: 0x04001C6E RID: 7278
			Comment,
			// Token: 0x04001C6F RID: 7279
			PI,
			// Token: 0x04001C70 RID: 7280
			CondSectionStart,
			// Token: 0x04001C71 RID: 7281
			CondSectionEnd,
			// Token: 0x04001C72 RID: 7282
			Eof,
			// Token: 0x04001C73 RID: 7283
			REQUIRED,
			// Token: 0x04001C74 RID: 7284
			IMPLIED,
			// Token: 0x04001C75 RID: 7285
			FIXED,
			// Token: 0x04001C76 RID: 7286
			QName,
			// Token: 0x04001C77 RID: 7287
			Name,
			// Token: 0x04001C78 RID: 7288
			Nmtoken,
			// Token: 0x04001C79 RID: 7289
			Quote,
			// Token: 0x04001C7A RID: 7290
			LeftParen,
			// Token: 0x04001C7B RID: 7291
			RightParen,
			// Token: 0x04001C7C RID: 7292
			GreaterThan,
			// Token: 0x04001C7D RID: 7293
			Or,
			// Token: 0x04001C7E RID: 7294
			LeftBracket,
			// Token: 0x04001C7F RID: 7295
			RightBracket,
			// Token: 0x04001C80 RID: 7296
			PUBLIC,
			// Token: 0x04001C81 RID: 7297
			SYSTEM,
			// Token: 0x04001C82 RID: 7298
			Literal,
			// Token: 0x04001C83 RID: 7299
			DOCTYPE,
			// Token: 0x04001C84 RID: 7300
			NData,
			// Token: 0x04001C85 RID: 7301
			Percent,
			// Token: 0x04001C86 RID: 7302
			Star,
			// Token: 0x04001C87 RID: 7303
			QMark,
			// Token: 0x04001C88 RID: 7304
			Plus,
			// Token: 0x04001C89 RID: 7305
			PCDATA,
			// Token: 0x04001C8A RID: 7306
			Comma,
			// Token: 0x04001C8B RID: 7307
			ANY,
			// Token: 0x04001C8C RID: 7308
			EMPTY,
			// Token: 0x04001C8D RID: 7309
			IGNORE,
			// Token: 0x04001C8E RID: 7310
			INCLUDE
		}

		// Token: 0x02000442 RID: 1090
		private enum ScanningFunction
		{
			// Token: 0x04001C90 RID: 7312
			SubsetContent,
			// Token: 0x04001C91 RID: 7313
			Name,
			// Token: 0x04001C92 RID: 7314
			QName,
			// Token: 0x04001C93 RID: 7315
			Nmtoken,
			// Token: 0x04001C94 RID: 7316
			Doctype1,
			// Token: 0x04001C95 RID: 7317
			Doctype2,
			// Token: 0x04001C96 RID: 7318
			Element1,
			// Token: 0x04001C97 RID: 7319
			Element2,
			// Token: 0x04001C98 RID: 7320
			Element3,
			// Token: 0x04001C99 RID: 7321
			Element4,
			// Token: 0x04001C9A RID: 7322
			Element5,
			// Token: 0x04001C9B RID: 7323
			Element6,
			// Token: 0x04001C9C RID: 7324
			Element7,
			// Token: 0x04001C9D RID: 7325
			Attlist1,
			// Token: 0x04001C9E RID: 7326
			Attlist2,
			// Token: 0x04001C9F RID: 7327
			Attlist3,
			// Token: 0x04001CA0 RID: 7328
			Attlist4,
			// Token: 0x04001CA1 RID: 7329
			Attlist5,
			// Token: 0x04001CA2 RID: 7330
			Attlist6,
			// Token: 0x04001CA3 RID: 7331
			Attlist7,
			// Token: 0x04001CA4 RID: 7332
			Entity1,
			// Token: 0x04001CA5 RID: 7333
			Entity2,
			// Token: 0x04001CA6 RID: 7334
			Entity3,
			// Token: 0x04001CA7 RID: 7335
			Notation1,
			// Token: 0x04001CA8 RID: 7336
			CondSection1,
			// Token: 0x04001CA9 RID: 7337
			CondSection2,
			// Token: 0x04001CAA RID: 7338
			CondSection3,
			// Token: 0x04001CAB RID: 7339
			Literal,
			// Token: 0x04001CAC RID: 7340
			SystemId,
			// Token: 0x04001CAD RID: 7341
			PublicId1,
			// Token: 0x04001CAE RID: 7342
			PublicId2,
			// Token: 0x04001CAF RID: 7343
			ClosingTag,
			// Token: 0x04001CB0 RID: 7344
			ParamEntitySpace,
			// Token: 0x04001CB1 RID: 7345
			None
		}

		// Token: 0x02000443 RID: 1091
		private enum LiteralType
		{
			// Token: 0x04001CB3 RID: 7347
			AttributeValue,
			// Token: 0x04001CB4 RID: 7348
			EntityReplText,
			// Token: 0x04001CB5 RID: 7349
			SystemOrPublicID
		}

		// Token: 0x02000444 RID: 1092
		private class UndeclaredNotation
		{
			// Token: 0x0600305B RID: 12379 RVA: 0x00114336 File Offset: 0x00112536
			internal UndeclaredNotation(string name, int lineNo, int linePos)
			{
				this.name = name;
				this.lineNo = lineNo;
				this.linePos = linePos;
				this.next = null;
			}

			// Token: 0x04001CB6 RID: 7350
			internal string name;

			// Token: 0x04001CB7 RID: 7351
			internal int lineNo;

			// Token: 0x04001CB8 RID: 7352
			internal int linePos;

			// Token: 0x04001CB9 RID: 7353
			internal DtdParser.UndeclaredNotation next;
		}

		// Token: 0x02000445 RID: 1093
		private class ParseElementOnlyContent_LocalFrame
		{
			// Token: 0x0600305C RID: 12380 RVA: 0x0011435A File Offset: 0x0011255A
			public ParseElementOnlyContent_LocalFrame(int startParentEntityIdParam)
			{
				this.startParenEntityId = startParentEntityIdParam;
				this.parsingSchema = DtdParser.Token.None;
			}

			// Token: 0x04001CBA RID: 7354
			public int startParenEntityId;

			// Token: 0x04001CBB RID: 7355
			public DtdParser.Token parsingSchema;
		}
	}
}
