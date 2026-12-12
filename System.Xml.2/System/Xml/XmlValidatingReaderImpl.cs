using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x020000E0 RID: 224
	internal sealed class XmlValidatingReaderImpl : XmlReader, IXmlLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x06000DC2 RID: 3522 RVA: 0x0003ADD8 File Offset: 0x00038FD8
		internal XmlValidatingReaderImpl(XmlReader reader)
		{
			XmlAsyncCheckReader xmlAsyncCheckReader = reader as XmlAsyncCheckReader;
			if (xmlAsyncCheckReader != null)
			{
				reader = xmlAsyncCheckReader.CoreReader;
			}
			this.outerReader = this;
			this.coreReader = reader;
			this.coreReaderNSResolver = reader as IXmlNamespaceResolver;
			this.coreReaderImpl = reader as XmlTextReaderImpl;
			if (this.coreReaderImpl == null)
			{
				XmlTextReader xmlTextReader = reader as XmlTextReader;
				if (xmlTextReader != null)
				{
					this.coreReaderImpl = xmlTextReader.Impl;
				}
			}
			if (this.coreReaderImpl == null)
			{
				throw new ArgumentException(Res.GetString("Arg_ExpectingXmlTextReader"), "reader");
			}
			this.coreReaderImpl.EntityHandling = EntityHandling.ExpandEntities;
			this.coreReaderImpl.XmlValidatingReaderCompatibilityMode = true;
			this.processIdentityConstraints = true;
			this.schemaCollection = new XmlSchemaCollection(this.coreReader.NameTable);
			this.schemaCollection.XmlResolver = this.GetResolver();
			this.eventHandling = new XmlValidatingReaderImpl.ValidationEventHandling(this);
			this.coreReaderImpl.ValidationEventHandling = this.eventHandling;
			this.coreReaderImpl.OnDefaultAttributeUse = new XmlTextReaderImpl.OnDefaultAttributeUseDelegate(this.ValidateDefaultAttributeOnUse);
			this.validationType = ValidationType.Auto;
			this.SetupValidation(ValidationType.Auto);
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x0003AEF0 File Offset: 0x000390F0
		internal XmlValidatingReaderImpl(string xmlFragment, XmlNodeType fragType, XmlParserContext context)
			: this(new XmlTextReader(xmlFragment, fragType, context))
		{
			if (this.coreReader.BaseURI.Length > 0)
			{
				this.validator.BaseUri = this.GetResolver().ResolveUri(null, this.coreReader.BaseURI);
			}
			if (context != null)
			{
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.ParseDtdFromContext;
				this.parserContext = context;
			}
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x0003AF54 File Offset: 0x00039154
		internal XmlValidatingReaderImpl(Stream xmlFragment, XmlNodeType fragType, XmlParserContext context)
			: this(new XmlTextReader(xmlFragment, fragType, context))
		{
			if (this.coreReader.BaseURI.Length > 0)
			{
				this.validator.BaseUri = this.GetResolver().ResolveUri(null, this.coreReader.BaseURI);
			}
			if (context != null)
			{
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.ParseDtdFromContext;
				this.parserContext = context;
			}
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x0003AFB8 File Offset: 0x000391B8
		internal XmlValidatingReaderImpl(XmlReader reader, ValidationEventHandler settingsEventHandler, bool processIdentityConstraints)
		{
			XmlAsyncCheckReader xmlAsyncCheckReader = reader as XmlAsyncCheckReader;
			if (xmlAsyncCheckReader != null)
			{
				reader = xmlAsyncCheckReader.CoreReader;
			}
			this.outerReader = this;
			this.coreReader = reader;
			this.coreReaderImpl = reader as XmlTextReaderImpl;
			if (this.coreReaderImpl == null)
			{
				XmlTextReader xmlTextReader = reader as XmlTextReader;
				if (xmlTextReader != null)
				{
					this.coreReaderImpl = xmlTextReader.Impl;
				}
			}
			if (this.coreReaderImpl == null)
			{
				throw new ArgumentException(Res.GetString("Arg_ExpectingXmlTextReader"), "reader");
			}
			this.coreReaderImpl.XmlValidatingReaderCompatibilityMode = true;
			this.coreReaderNSResolver = reader as IXmlNamespaceResolver;
			this.processIdentityConstraints = processIdentityConstraints;
			this.schemaCollection = new XmlSchemaCollection(this.coreReader.NameTable);
			this.schemaCollection.XmlResolver = this.GetResolver();
			this.eventHandling = new XmlValidatingReaderImpl.ValidationEventHandling(this);
			if (settingsEventHandler != null)
			{
				this.eventHandling.AddHandler(settingsEventHandler);
			}
			this.coreReaderImpl.ValidationEventHandling = this.eventHandling;
			this.coreReaderImpl.OnDefaultAttributeUse = new XmlTextReaderImpl.OnDefaultAttributeUseDelegate(this.ValidateDefaultAttributeOnUse);
			this.validationType = ValidationType.DTD;
			this.SetupValidation(ValidationType.DTD);
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x0003B0D0 File Offset: 0x000392D0
		public override XmlReaderSettings Settings
		{
			get
			{
				XmlReaderSettings xmlReaderSettings;
				if (this.coreReaderImpl.V1Compat)
				{
					xmlReaderSettings = null;
				}
				else
				{
					xmlReaderSettings = this.coreReader.Settings;
				}
				if (xmlReaderSettings != null)
				{
					xmlReaderSettings = xmlReaderSettings.Clone();
				}
				else
				{
					xmlReaderSettings = new XmlReaderSettings();
				}
				xmlReaderSettings.ValidationType = ValidationType.DTD;
				if (!this.processIdentityConstraints)
				{
					xmlReaderSettings.ValidationFlags &= ~XmlSchemaValidationFlags.ProcessIdentityConstraints;
				}
				xmlReaderSettings.ReadOnly = true;
				return xmlReaderSettings;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x0003B132 File Offset: 0x00039332
		public override XmlNodeType NodeType
		{
			get
			{
				return this.coreReader.NodeType;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x0003B13F File Offset: 0x0003933F
		public override string Name
		{
			get
			{
				return this.coreReader.Name;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000DC9 RID: 3529 RVA: 0x0003B14C File Offset: 0x0003934C
		public override string LocalName
		{
			get
			{
				return this.coreReader.LocalName;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x0003B159 File Offset: 0x00039359
		public override string NamespaceURI
		{
			get
			{
				return this.coreReader.NamespaceURI;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000DCB RID: 3531 RVA: 0x0003B166 File Offset: 0x00039366
		public override string Prefix
		{
			get
			{
				return this.coreReader.Prefix;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x0003B173 File Offset: 0x00039373
		public override bool HasValue
		{
			get
			{
				return this.coreReader.HasValue;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x0003B180 File Offset: 0x00039380
		public override string Value
		{
			get
			{
				return this.coreReader.Value;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000DCE RID: 3534 RVA: 0x0003B18D File Offset: 0x0003938D
		public override int Depth
		{
			get
			{
				return this.coreReader.Depth;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000DCF RID: 3535 RVA: 0x0003B19A File Offset: 0x0003939A
		public override string BaseURI
		{
			get
			{
				return this.coreReader.BaseURI;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000DD0 RID: 3536 RVA: 0x0003B1A7 File Offset: 0x000393A7
		public override bool IsEmptyElement
		{
			get
			{
				return this.coreReader.IsEmptyElement;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x0003B1B4 File Offset: 0x000393B4
		public override bool IsDefault
		{
			get
			{
				return this.coreReader.IsDefault;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000DD2 RID: 3538 RVA: 0x0003B1C1 File Offset: 0x000393C1
		public override char QuoteChar
		{
			get
			{
				return this.coreReader.QuoteChar;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x0003B1CE File Offset: 0x000393CE
		public override XmlSpace XmlSpace
		{
			get
			{
				return this.coreReader.XmlSpace;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x0003B1DB File Offset: 0x000393DB
		public override string XmlLang
		{
			get
			{
				return this.coreReader.XmlLang;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x0003B1E8 File Offset: 0x000393E8
		public override ReadState ReadState
		{
			get
			{
				if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.Init)
				{
					return this.coreReader.ReadState;
				}
				return ReadState.Initial;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x0003B200 File Offset: 0x00039400
		public override bool EOF
		{
			get
			{
				return this.coreReader.EOF;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x0003B20D File Offset: 0x0003940D
		public override XmlNameTable NameTable
		{
			get
			{
				return this.coreReader.NameTable;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x0003B21A File Offset: 0x0003941A
		internal Encoding Encoding
		{
			get
			{
				return this.coreReaderImpl.Encoding;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x0003B227 File Offset: 0x00039427
		public override int AttributeCount
		{
			get
			{
				return this.coreReader.AttributeCount;
			}
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x0003B234 File Offset: 0x00039434
		public override string GetAttribute(string name)
		{
			return this.coreReader.GetAttribute(name);
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x0003B242 File Offset: 0x00039442
		public override string GetAttribute(string localName, string namespaceURI)
		{
			return this.coreReader.GetAttribute(localName, namespaceURI);
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x0003B251 File Offset: 0x00039451
		public override string GetAttribute(int i)
		{
			return this.coreReader.GetAttribute(i);
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x0003B25F File Offset: 0x0003945F
		public override bool MoveToAttribute(string name)
		{
			if (!this.coreReader.MoveToAttribute(name))
			{
				return false;
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x0003B279 File Offset: 0x00039479
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			if (!this.coreReader.MoveToAttribute(localName, namespaceURI))
			{
				return false;
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x0003B294 File Offset: 0x00039494
		public override void MoveToAttribute(int i)
		{
			this.coreReader.MoveToAttribute(i);
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x0003B2A9 File Offset: 0x000394A9
		public override bool MoveToFirstAttribute()
		{
			if (!this.coreReader.MoveToFirstAttribute())
			{
				return false;
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x0003B2C2 File Offset: 0x000394C2
		public override bool MoveToNextAttribute()
		{
			if (!this.coreReader.MoveToNextAttribute())
			{
				return false;
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x0003B2DB File Offset: 0x000394DB
		public override bool MoveToElement()
		{
			if (!this.coreReader.MoveToElement())
			{
				return false;
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x0003B2F4 File Offset: 0x000394F4
		public override bool Read()
		{
			switch (this.parsingFunction)
			{
			case XmlValidatingReaderImpl.ParsingFunction.Read:
				break;
			case XmlValidatingReaderImpl.ParsingFunction.Init:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				if (this.coreReader.ReadState == ReadState.Interactive)
				{
					this.ProcessCoreReaderEvent();
					return true;
				}
				break;
			case XmlValidatingReaderImpl.ParsingFunction.ParseDtdFromContext:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				this.ParseDtdFromParserContext();
				break;
			case XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				this.ResolveEntityInternally();
				break;
			case XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				this.readBinaryHelper.Finish();
				break;
			case XmlValidatingReaderImpl.ParsingFunction.ReaderClosed:
			case XmlValidatingReaderImpl.ParsingFunction.Error:
				return false;
			default:
				return false;
			}
			if (this.coreReader.Read())
			{
				this.ProcessCoreReaderEvent();
				return true;
			}
			this.validator.CompleteValidation();
			return false;
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x0003B3A0 File Offset: 0x000395A0
		public override void Close()
		{
			this.coreReader.Close();
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.ReaderClosed;
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x0003B3B4 File Offset: 0x000395B4
		public override string LookupNamespace(string prefix)
		{
			return this.coreReaderImpl.LookupNamespace(prefix);
		}

		// Token: 0x06000DE6 RID: 3558 RVA: 0x0003B3C2 File Offset: 0x000395C2
		public override bool ReadAttributeValue()
		{
			if (this.parsingFunction == XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				this.readBinaryHelper.Finish();
			}
			if (!this.coreReader.ReadAttributeValue())
			{
				return false;
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x0003B3F6 File Offset: 0x000395F6
		public override bool CanReadBinaryContent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x0003B3FC File Offset: 0x000395FC
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			int num = this.readBinaryHelper.ReadContentAsBase64(buffer, index, count);
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
			return num;
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x0003B454 File Offset: 0x00039654
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			int num = this.readBinaryHelper.ReadContentAsBinHex(buffer, index, count);
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
			return num;
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x0003B4AC File Offset: 0x000396AC
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			int num = this.readBinaryHelper.ReadElementContentAsBase64(buffer, index, count);
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
			return num;
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x0003B504 File Offset: 0x00039704
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			int num = this.readBinaryHelper.ReadElementContentAsBinHex(buffer, index, count);
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
			return num;
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x0003B55A File Offset: 0x0003975A
		public override bool CanResolveEntity
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x0003B55D File Offset: 0x0003975D
		public override void ResolveEntity()
		{
			if (this.parsingFunction == XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally)
			{
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			}
			this.coreReader.ResolveEntity();
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x0003B57A File Offset: 0x0003977A
		// (set) Token: 0x06000DEF RID: 3567 RVA: 0x0003B582 File Offset: 0x00039782
		internal XmlReader OuterReader
		{
			get
			{
				return this.outerReader;
			}
			set
			{
				this.outerReader = value;
			}
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x0003B58B File Offset: 0x0003978B
		internal void MoveOffEntityReference()
		{
			if (this.outerReader.NodeType == XmlNodeType.EntityReference && this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally && !this.outerReader.Read())
			{
				throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
			}
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x0003B5C1 File Offset: 0x000397C1
		public override string ReadString()
		{
			this.MoveOffEntityReference();
			return base.ReadString();
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x0003B5CF File Offset: 0x000397CF
		public bool HasLineInfo()
		{
			return true;
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x0003B5D2 File Offset: 0x000397D2
		public int LineNumber
		{
			get
			{
				return ((IXmlLineInfo)this.coreReader).LineNumber;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x0003B5E4 File Offset: 0x000397E4
		public int LinePosition
		{
			get
			{
				return ((IXmlLineInfo)this.coreReader).LinePosition;
			}
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x0003B5F6 File Offset: 0x000397F6
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.GetNamespacesInScope(scope);
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x0003B5FF File Offset: 0x000397FF
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this.LookupNamespace(prefix);
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x0003B608 File Offset: 0x00039808
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this.LookupPrefix(namespaceName);
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x0003B611 File Offset: 0x00039811
		internal IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.coreReaderNSResolver.GetNamespacesInScope(scope);
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x0003B61F File Offset: 0x0003981F
		internal string LookupPrefix(string namespaceName)
		{
			return this.coreReaderNSResolver.LookupPrefix(namespaceName);
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000DFA RID: 3578 RVA: 0x0003B62D File Offset: 0x0003982D
		// (remove) Token: 0x06000DFB RID: 3579 RVA: 0x0003B63B File Offset: 0x0003983B
		internal event ValidationEventHandler ValidationEventHandler
		{
			add
			{
				this.eventHandling.AddHandler(value);
			}
			remove
			{
				this.eventHandling.RemoveHandler(value);
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000DFC RID: 3580 RVA: 0x0003B64C File Offset: 0x0003984C
		internal object SchemaType
		{
			get
			{
				if (this.validationType == ValidationType.None)
				{
					return null;
				}
				XmlSchemaType xmlSchemaType = this.coreReaderImpl.InternalSchemaType as XmlSchemaType;
				if (xmlSchemaType != null && xmlSchemaType.QualifiedName.Namespace == "http://www.w3.org/2001/XMLSchema")
				{
					return xmlSchemaType.Datatype;
				}
				return this.coreReaderImpl.InternalSchemaType;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000DFD RID: 3581 RVA: 0x0003B6A0 File Offset: 0x000398A0
		internal XmlReader Reader
		{
			get
			{
				return this.coreReader;
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000DFE RID: 3582 RVA: 0x0003B6A8 File Offset: 0x000398A8
		internal XmlTextReaderImpl ReaderImpl
		{
			get
			{
				return this.coreReaderImpl;
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000DFF RID: 3583 RVA: 0x0003B6B0 File Offset: 0x000398B0
		// (set) Token: 0x06000E00 RID: 3584 RVA: 0x0003B6B8 File Offset: 0x000398B8
		internal ValidationType ValidationType
		{
			get
			{
				return this.validationType;
			}
			set
			{
				if (this.ReadState != ReadState.Initial)
				{
					throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
				}
				this.validationType = value;
				this.SetupValidation(value);
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000E01 RID: 3585 RVA: 0x0003B6E0 File Offset: 0x000398E0
		internal XmlSchemaCollection Schemas
		{
			get
			{
				return this.schemaCollection;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000E02 RID: 3586 RVA: 0x0003B6E8 File Offset: 0x000398E8
		// (set) Token: 0x06000E03 RID: 3587 RVA: 0x0003B6F5 File Offset: 0x000398F5
		internal EntityHandling EntityHandling
		{
			get
			{
				return this.coreReaderImpl.EntityHandling;
			}
			set
			{
				this.coreReaderImpl.EntityHandling = value;
			}
		}

		// Token: 0x1700029A RID: 666
		// (set) Token: 0x06000E04 RID: 3588 RVA: 0x0003B703 File Offset: 0x00039903
		internal XmlResolver XmlResolver
		{
			set
			{
				this.coreReaderImpl.XmlResolver = value;
				this.validator.XmlResolver = value;
				this.schemaCollection.XmlResolver = value;
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000E05 RID: 3589 RVA: 0x0003B729 File Offset: 0x00039929
		// (set) Token: 0x06000E06 RID: 3590 RVA: 0x0003B736 File Offset: 0x00039936
		internal bool Namespaces
		{
			get
			{
				return this.coreReaderImpl.Namespaces;
			}
			set
			{
				this.coreReaderImpl.Namespaces = value;
			}
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x0003B744 File Offset: 0x00039944
		public object ReadTypedValue()
		{
			if (this.validationType == ValidationType.None)
			{
				return null;
			}
			XmlNodeType nodeType = this.outerReader.NodeType;
			if (nodeType != XmlNodeType.Element)
			{
				if (nodeType == XmlNodeType.Attribute)
				{
					return this.coreReaderImpl.InternalTypedValue;
				}
				if (nodeType == XmlNodeType.EndElement)
				{
					return null;
				}
				if (this.coreReaderImpl.V1Compat)
				{
					return null;
				}
				return this.Value;
			}
			else
			{
				if (this.SchemaType == null)
				{
					return null;
				}
				XmlSchemaDatatype xmlSchemaDatatype = ((this.SchemaType is XmlSchemaDatatype) ? ((XmlSchemaDatatype)this.SchemaType) : ((XmlSchemaType)this.SchemaType).Datatype);
				if (xmlSchemaDatatype != null)
				{
					if (!this.outerReader.IsEmptyElement)
					{
						while (this.outerReader.Read())
						{
							XmlNodeType nodeType2 = this.outerReader.NodeType;
							if (nodeType2 != XmlNodeType.CDATA && nodeType2 != XmlNodeType.Text && nodeType2 != XmlNodeType.Whitespace && nodeType2 != XmlNodeType.SignificantWhitespace && nodeType2 != XmlNodeType.Comment && nodeType2 != XmlNodeType.ProcessingInstruction)
							{
								if (this.outerReader.NodeType != XmlNodeType.EndElement)
								{
									throw new XmlException("Xml_InvalidNodeType", this.outerReader.NodeType.ToString());
								}
								goto IL_00F5;
							}
						}
						throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
					}
					IL_00F5:
					return this.coreReaderImpl.InternalTypedValue;
				}
				return null;
			}
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x0003B86C File Offset: 0x00039A6C
		private void ParseDtdFromParserContext()
		{
			if (this.parserContext.DocTypeName == null || this.parserContext.DocTypeName.Length == 0)
			{
				return;
			}
			IDtdParser dtdParser = DtdParser.Create();
			XmlTextReaderImpl.DtdParserProxy dtdParserProxy = new XmlTextReaderImpl.DtdParserProxy(this.coreReaderImpl);
			IDtdInfo dtdInfo = dtdParser.ParseFreeFloatingDtd(this.parserContext.BaseURI, this.parserContext.DocTypeName, this.parserContext.PublicId, this.parserContext.SystemId, this.parserContext.InternalSubset, dtdParserProxy);
			this.coreReaderImpl.SetDtdInfo(dtdInfo);
			this.ValidateDtd();
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x0003B8FC File Offset: 0x00039AFC
		private void ValidateDtd()
		{
			IDtdInfo dtdInfo = this.coreReaderImpl.DtdInfo;
			if (dtdInfo != null)
			{
				switch (this.validationType)
				{
				case ValidationType.None:
				case ValidationType.DTD:
					break;
				case ValidationType.Auto:
					this.SetupValidation(ValidationType.DTD);
					break;
				default:
					return;
				}
				this.validator.DtdInfo = dtdInfo;
			}
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x0003B948 File Offset: 0x00039B48
		private void ResolveEntityInternally()
		{
			int depth = this.coreReader.Depth;
			this.outerReader.ResolveEntity();
			while (this.outerReader.Read() && this.coreReader.Depth > depth)
			{
			}
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x0003B988 File Offset: 0x00039B88
		private void SetupValidation(ValidationType valType)
		{
			this.validator = BaseValidator.CreateInstance(valType, this, this.schemaCollection, this.eventHandling, this.processIdentityConstraints);
			XmlResolver resolver = this.GetResolver();
			this.validator.XmlResolver = resolver;
			if (this.outerReader.BaseURI.Length > 0)
			{
				this.validator.BaseUri = ((resolver == null) ? new Uri(this.outerReader.BaseURI, UriKind.RelativeOrAbsolute) : resolver.ResolveUri(null, this.outerReader.BaseURI));
			}
			this.coreReaderImpl.ValidationEventHandling = ((this.validationType == ValidationType.None) ? null : this.eventHandling);
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x0003BA2C File Offset: 0x00039C2C
		private XmlResolver GetResolver()
		{
			XmlResolver resolver = this.coreReaderImpl.GetResolver();
			if (resolver == null && !this.coreReaderImpl.IsResolverSet && !XmlReaderSettings.EnableLegacyXmlSettings())
			{
				if (XmlValidatingReaderImpl.s_tempResolver == null)
				{
					XmlValidatingReaderImpl.s_tempResolver = new XmlUrlResolver();
				}
				return XmlValidatingReaderImpl.s_tempResolver;
			}
			return resolver;
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x0003BA74 File Offset: 0x00039C74
		private void ProcessCoreReaderEvent()
		{
			XmlNodeType nodeType = this.coreReader.NodeType;
			if (nodeType != XmlNodeType.EntityReference)
			{
				if (nodeType == XmlNodeType.DocumentType)
				{
					this.ValidateDtd();
					return;
				}
				if (nodeType == XmlNodeType.Whitespace && (this.coreReader.Depth > 0 || this.coreReaderImpl.FragmentType != XmlNodeType.Document) && this.validator.PreserveWhitespace)
				{
					this.coreReaderImpl.ChangeCurrentNodeType(XmlNodeType.SignificantWhitespace);
				}
			}
			else
			{
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally;
			}
			this.coreReaderImpl.InternalSchemaType = null;
			this.coreReaderImpl.InternalTypedValue = null;
			this.validator.Validate();
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x0003BB05 File Offset: 0x00039D05
		internal void Close(bool closeStream)
		{
			this.coreReaderImpl.Close(closeStream);
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.ReaderClosed;
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000E0F RID: 3599 RVA: 0x0003BB1A File Offset: 0x00039D1A
		// (set) Token: 0x06000E10 RID: 3600 RVA: 0x0003BB22 File Offset: 0x00039D22
		internal BaseValidator Validator
		{
			get
			{
				return this.validator;
			}
			set
			{
				this.validator = value;
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000E11 RID: 3601 RVA: 0x0003BB2B File Offset: 0x00039D2B
		internal override XmlNamespaceManager NamespaceManager
		{
			get
			{
				return this.coreReaderImpl.NamespaceManager;
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000E12 RID: 3602 RVA: 0x0003BB38 File Offset: 0x00039D38
		internal bool StandAlone
		{
			get
			{
				return this.coreReaderImpl.StandAlone;
			}
		}

		// Token: 0x1700029F RID: 671
		// (set) Token: 0x06000E13 RID: 3603 RVA: 0x0003BB45 File Offset: 0x00039D45
		internal object SchemaTypeObject
		{
			set
			{
				this.coreReaderImpl.InternalSchemaType = value;
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000E14 RID: 3604 RVA: 0x0003BB53 File Offset: 0x00039D53
		// (set) Token: 0x06000E15 RID: 3605 RVA: 0x0003BB60 File Offset: 0x00039D60
		internal object TypedValueObject
		{
			get
			{
				return this.coreReaderImpl.InternalTypedValue;
			}
			set
			{
				this.coreReaderImpl.InternalTypedValue = value;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000E16 RID: 3606 RVA: 0x0003BB6E File Offset: 0x00039D6E
		internal bool Normalization
		{
			get
			{
				return this.coreReaderImpl.Normalization;
			}
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x0003BB7B File Offset: 0x00039D7B
		internal bool AddDefaultAttribute(SchemaAttDef attdef)
		{
			return this.coreReaderImpl.AddDefaultAttributeNonDtd(attdef);
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000E18 RID: 3608 RVA: 0x0003BB89 File Offset: 0x00039D89
		internal override IDtdInfo DtdInfo
		{
			get
			{
				return this.coreReaderImpl.DtdInfo;
			}
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x0003BB98 File Offset: 0x00039D98
		internal void ValidateDefaultAttributeOnUse(IDtdDefaultAttributeInfo defaultAttribute, XmlTextReaderImpl coreReader)
		{
			SchemaAttDef schemaAttDef = defaultAttribute as SchemaAttDef;
			if (schemaAttDef == null)
			{
				return;
			}
			if (!schemaAttDef.DefaultValueChecked)
			{
				SchemaInfo schemaInfo = coreReader.DtdInfo as SchemaInfo;
				if (schemaInfo == null)
				{
					return;
				}
				DtdValidator.CheckDefaultValue(schemaAttDef, schemaInfo, this.eventHandling, coreReader.BaseURI);
			}
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x0003BBDB File Offset: 0x00039DDB
		public override Task<string> GetValueAsync()
		{
			return this.coreReader.GetValueAsync();
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x0003BBE8 File Offset: 0x00039DE8
		public override async Task<bool> ReadAsync()
		{
			switch (this.parsingFunction)
			{
			case XmlValidatingReaderImpl.ParsingFunction.Read:
				break;
			case XmlValidatingReaderImpl.ParsingFunction.Init:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				if (this.coreReader.ReadState == ReadState.Interactive)
				{
					this.ProcessCoreReaderEvent();
					return true;
				}
				break;
			case XmlValidatingReaderImpl.ParsingFunction.ParseDtdFromContext:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				await this.ParseDtdFromParserContextAsync().ConfigureAwait(false);
				break;
			case XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				await this.ResolveEntityInternallyAsync().ConfigureAwait(false);
				break;
			case XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				await this.readBinaryHelper.FinishAsync().ConfigureAwait(false);
				break;
			case XmlValidatingReaderImpl.ParsingFunction.ReaderClosed:
			case XmlValidatingReaderImpl.ParsingFunction.Error:
				return false;
			default:
				return false;
			}
			bool flag = await this.coreReader.ReadAsync().ConfigureAwait(false);
			bool flag2;
			if (flag)
			{
				this.ProcessCoreReaderEvent();
				flag2 = true;
			}
			else
			{
				this.validator.CompleteValidation();
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x0003BC2C File Offset: 0x00039E2C
		public override async Task<int> ReadContentAsBase64Async(byte[] buffer, int index, int count)
		{
			int num;
			if (this.ReadState != ReadState.Interactive)
			{
				num = 0;
			}
			else
			{
				if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
				{
					this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
				}
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				int num2 = await this.readBinaryHelper.ReadContentAsBase64Async(buffer, index, count).ConfigureAwait(false);
				int num3 = num2;
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
				num = num3;
			}
			return num;
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x0003BC88 File Offset: 0x00039E88
		public override async Task<int> ReadContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			int num;
			if (this.ReadState != ReadState.Interactive)
			{
				num = 0;
			}
			else
			{
				if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
				{
					this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
				}
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				int num2 = await this.readBinaryHelper.ReadContentAsBinHexAsync(buffer, index, count).ConfigureAwait(false);
				int num3 = num2;
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
				num = num3;
			}
			return num;
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x0003BCE4 File Offset: 0x00039EE4
		public override async Task<int> ReadElementContentAsBase64Async(byte[] buffer, int index, int count)
		{
			int num;
			if (this.ReadState != ReadState.Interactive)
			{
				num = 0;
			}
			else
			{
				if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
				{
					this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
				}
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				int num2 = await this.readBinaryHelper.ReadElementContentAsBase64Async(buffer, index, count).ConfigureAwait(false);
				int num3 = num2;
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
				num = num3;
			}
			return num;
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0003BD40 File Offset: 0x00039F40
		public override async Task<int> ReadElementContentAsBinHexAsync(byte[] buffer, int index, int count)
		{
			int num;
			if (this.ReadState != ReadState.Interactive)
			{
				num = 0;
			}
			else
			{
				if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
				{
					this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
				}
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				int num2 = await this.readBinaryHelper.ReadElementContentAsBinHexAsync(buffer, index, count).ConfigureAwait(false);
				int num3 = num2;
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
				num = num3;
			}
			return num;
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x0003BD9C File Offset: 0x00039F9C
		internal async Task MoveOffEntityReferenceAsync()
		{
			if (this.outerReader.NodeType == XmlNodeType.EntityReference && this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally)
			{
				ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.outerReader.ReadAsync().ConfigureAwait(false).GetAwaiter();
				if (!configuredTaskAwaiter.IsCompleted)
				{
					await configuredTaskAwaiter;
					ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
					configuredTaskAwaiter = configuredTaskAwaiter2;
					configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
				}
				if (!configuredTaskAwaiter.GetResult())
				{
					throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
				}
			}
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0003BDE0 File Offset: 0x00039FE0
		public async Task<object> ReadTypedValueAsync()
		{
			object obj;
			if (this.validationType == ValidationType.None)
			{
				obj = null;
			}
			else
			{
				XmlNodeType nodeType = this.outerReader.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType != XmlNodeType.Attribute)
					{
						if (nodeType != XmlNodeType.EndElement)
						{
							if (this.coreReaderImpl.V1Compat)
							{
								obj = null;
							}
							else
							{
								obj = await this.GetValueAsync().ConfigureAwait(false);
							}
						}
						else
						{
							obj = null;
						}
					}
					else
					{
						obj = this.coreReaderImpl.InternalTypedValue;
					}
				}
				else if (this.SchemaType == null)
				{
					obj = null;
				}
				else
				{
					XmlSchemaDatatype xmlSchemaDatatype = ((this.SchemaType is XmlSchemaDatatype) ? ((XmlSchemaDatatype)this.SchemaType) : ((XmlSchemaType)this.SchemaType).Datatype);
					if (xmlSchemaDatatype != null)
					{
						if (!this.outerReader.IsEmptyElement)
						{
							for (;;)
							{
								ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter = this.outerReader.ReadAsync().ConfigureAwait(false).GetAwaiter();
								if (!configuredTaskAwaiter.IsCompleted)
								{
									await configuredTaskAwaiter;
									ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter configuredTaskAwaiter2;
									configuredTaskAwaiter = configuredTaskAwaiter2;
									configuredTaskAwaiter2 = default(ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter);
								}
								if (!configuredTaskAwaiter.GetResult())
								{
									break;
								}
								XmlNodeType nodeType2 = this.outerReader.NodeType;
								if (nodeType2 != XmlNodeType.CDATA && nodeType2 != XmlNodeType.Text && nodeType2 != XmlNodeType.Whitespace && nodeType2 != XmlNodeType.SignificantWhitespace && nodeType2 != XmlNodeType.Comment && nodeType2 != XmlNodeType.ProcessingInstruction)
								{
									goto Block_15;
								}
							}
							throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
							Block_15:
							if (this.outerReader.NodeType != XmlNodeType.EndElement)
							{
								throw new XmlException("Xml_InvalidNodeType", this.outerReader.NodeType.ToString());
							}
						}
						obj = this.coreReaderImpl.InternalTypedValue;
					}
					else
					{
						obj = null;
					}
				}
			}
			return obj;
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x0003BE24 File Offset: 0x0003A024
		private async Task ParseDtdFromParserContextAsync()
		{
			if (this.parserContext.DocTypeName != null && this.parserContext.DocTypeName.Length != 0)
			{
				IDtdParser dtdParser = DtdParser.Create();
				XmlTextReaderImpl.DtdParserProxy dtdParserProxy = new XmlTextReaderImpl.DtdParserProxy(this.coreReaderImpl);
				IDtdInfo dtdInfo = await dtdParser.ParseFreeFloatingDtdAsync(this.parserContext.BaseURI, this.parserContext.DocTypeName, this.parserContext.PublicId, this.parserContext.SystemId, this.parserContext.InternalSubset, dtdParserProxy).ConfigureAwait(false);
				IDtdInfo dtdInfo2 = dtdInfo;
				this.coreReaderImpl.SetDtdInfo(dtdInfo2);
				this.ValidateDtd();
			}
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x0003BE68 File Offset: 0x0003A068
		private async Task ResolveEntityInternallyAsync()
		{
			int initialDepth = this.coreReader.Depth;
			this.outerReader.ResolveEntity();
			bool flag;
			do
			{
				flag = await this.outerReader.ReadAsync().ConfigureAwait(false);
			}
			while (flag && this.coreReader.Depth > initialDepth);
		}

		// Token: 0x0400040E RID: 1038
		private XmlReader coreReader;

		// Token: 0x0400040F RID: 1039
		private XmlTextReaderImpl coreReaderImpl;

		// Token: 0x04000410 RID: 1040
		private IXmlNamespaceResolver coreReaderNSResolver;

		// Token: 0x04000411 RID: 1041
		private ValidationType validationType;

		// Token: 0x04000412 RID: 1042
		private BaseValidator validator;

		// Token: 0x04000413 RID: 1043
		private XmlSchemaCollection schemaCollection;

		// Token: 0x04000414 RID: 1044
		private bool processIdentityConstraints;

		// Token: 0x04000415 RID: 1045
		private XmlValidatingReaderImpl.ParsingFunction parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Init;

		// Token: 0x04000416 RID: 1046
		private XmlValidatingReaderImpl.ValidationEventHandling eventHandling;

		// Token: 0x04000417 RID: 1047
		private XmlParserContext parserContext;

		// Token: 0x04000418 RID: 1048
		private ReadContentAsBinaryHelper readBinaryHelper;

		// Token: 0x04000419 RID: 1049
		private XmlReader outerReader;

		// Token: 0x0400041A RID: 1050
		private static XmlResolver s_tempResolver;

		// Token: 0x020003E8 RID: 1000
		private enum ParsingFunction
		{
			// Token: 0x04001A22 RID: 6690
			Read,
			// Token: 0x04001A23 RID: 6691
			Init,
			// Token: 0x04001A24 RID: 6692
			ParseDtdFromContext,
			// Token: 0x04001A25 RID: 6693
			ResolveEntityInternally,
			// Token: 0x04001A26 RID: 6694
			InReadBinaryContent,
			// Token: 0x04001A27 RID: 6695
			ReaderClosed,
			// Token: 0x04001A28 RID: 6696
			Error,
			// Token: 0x04001A29 RID: 6697
			None
		}

		// Token: 0x020003E9 RID: 1001
		internal class ValidationEventHandling : IValidationEventHandling
		{
			// Token: 0x06002F9A RID: 12186 RVA: 0x0010A126 File Offset: 0x00108326
			internal ValidationEventHandling(XmlValidatingReaderImpl reader)
			{
				this.reader = reader;
			}

			// Token: 0x17000A3E RID: 2622
			// (get) Token: 0x06002F9B RID: 12187 RVA: 0x0010A135 File Offset: 0x00108335
			object IValidationEventHandling.EventHandler
			{
				get
				{
					return this.eventHandler;
				}
			}

			// Token: 0x06002F9C RID: 12188 RVA: 0x0010A13D File Offset: 0x0010833D
			void IValidationEventHandling.SendEvent(Exception exception, XmlSeverityType severity)
			{
				if (this.eventHandler != null)
				{
					this.eventHandler(this.reader, new ValidationEventArgs((XmlSchemaException)exception, severity));
					return;
				}
				if (this.reader.ValidationType != ValidationType.None && severity == XmlSeverityType.Error)
				{
					throw exception;
				}
			}

			// Token: 0x06002F9D RID: 12189 RVA: 0x0010A177 File Offset: 0x00108377
			internal void AddHandler(ValidationEventHandler handler)
			{
				this.eventHandler = (ValidationEventHandler)Delegate.Combine(this.eventHandler, handler);
			}

			// Token: 0x06002F9E RID: 12190 RVA: 0x0010A190 File Offset: 0x00108390
			internal void RemoveHandler(ValidationEventHandler handler)
			{
				this.eventHandler = (ValidationEventHandler)Delegate.Remove(this.eventHandler, handler);
			}

			// Token: 0x04001A2A RID: 6698
			private XmlValidatingReaderImpl reader;

			// Token: 0x04001A2B RID: 6699
			private ValidationEventHandler eventHandler;
		}
	}
}
