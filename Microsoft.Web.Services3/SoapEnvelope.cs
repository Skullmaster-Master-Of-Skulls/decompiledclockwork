using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Web.Services3.Mime;
using Microsoft.Web.Services3.Security;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000047 RID: 71
	public class SoapEnvelope : XopDocument
	{
		// Token: 0x06000283 RID: 643 RVA: 0x0000A2AC File Offset: 0x000092AC
		public SoapEnvelope()
			: this(SoapProtocolVersion.Default)
		{
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000A2B5 File Offset: 0x000092B5
		public SoapEnvelope(SoapProtocolVersion soapVersion)
			: this(soapVersion, null, false)
		{
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000A2C0 File Offset: 0x000092C0
		internal SoapEnvelope(SoapProtocolVersion soapVersion, SoapContext context)
			: this(soapVersion, context, false)
		{
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000A2CC File Offset: 0x000092CC
		internal SoapEnvelope(SoapProtocolVersion soapVersion, SoapContext context, bool bare)
		{
			this._soapVersion = soapVersion;
			if (this.SoapVersion == SoapProtocolVersion.Soap12)
			{
				this._soap = SoapHelper.Soap12;
			}
			else if (this.SoapVersion == SoapProtocolVersion.Soap11)
			{
				this._soap = SoapHelper.Soap11;
			}
			else
			{
				this._soap = SoapHelper.DefaultSoap;
			}
			base.PreserveWhitespace = true;
			if (!bare)
			{
				this.AppendChild(this.CurrentSoap.CreateEnvelopeElement(this));
				this.CreateBody();
			}
			if (context != null)
			{
				this._context = context;
				this._context.SetEnvelope(this);
			}
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000A357 File Offset: 0x00009357
		internal SoapEnvelope(Exception ex, Uri actor)
			: this(ex, actor, SoapProtocolVersion.Default)
		{
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000A362 File Offset: 0x00009362
		internal SoapEnvelope(Exception ex, Uri actor, SoapProtocolVersion soapVersion)
			: this(soapVersion)
		{
			if (ex == null)
			{
				throw new ArgumentNullException("ex");
			}
			this.Context.SetActor(actor);
			this.Fault = ex;
			this._faultException = ex;
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0000A393 File Offset: 0x00009393
		public XmlElement Body
		{
			get
			{
				return this._body;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600028A RID: 650 RVA: 0x0000A39B File Offset: 0x0000939B
		// (set) Token: 0x0600028B RID: 651 RVA: 0x0000A3B7 File Offset: 0x000093B7
		public SoapContext Context
		{
			get
			{
				if (this._context == null)
				{
					this._context = new SoapContext(this);
				}
				return this._context;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Context");
				}
				this._context = value;
				this._context.SetEnvelope(this);
			}
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000A3DA File Offset: 0x000093DA
		internal void SetContext(SoapContext context)
		{
			this._context = context;
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000A3E4 File Offset: 0x000093E4
		public XmlElement CreateBody()
		{
			if (this._body != null)
			{
				return this._body;
			}
			this._ex = null;
			this._body = this.CurrentSoap.CreateBodyElement(this);
			base.DocumentElement.AppendChild(this._body);
			return this._body;
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000A431 File Offset: 0x00009431
		public XmlElement CreateHeader()
		{
			if (this._header != null)
			{
				return this._header;
			}
			this._header = this.CurrentSoap.CreateHeaderElement(this);
			base.DocumentElement.PrependChild(this._header);
			return this._header;
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600028F RID: 655 RVA: 0x0000A46C File Offset: 0x0000946C
		public XmlElement Envelope
		{
			get
			{
				return base.DocumentElement;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0000A474 File Offset: 0x00009474
		// (set) Token: 0x06000291 RID: 657 RVA: 0x0000A50C File Offset: 0x0000950C
		public Exception Fault
		{
			get
			{
				if (this._ex == null && this._body != null)
				{
					foreach (object obj in this._body.ChildNodes)
					{
						XmlNode xmlNode = (XmlNode)obj;
						if (xmlNode is XmlElement)
						{
							XmlElement xmlElement = xmlNode as XmlElement;
							if (SoapHelper.IsFaultElement(xmlElement))
							{
								this._ex = this.CurrentSoap.FromFaultXml(xmlElement);
							}
						}
					}
				}
				return this._ex;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Fault");
				}
				if (this._body != null)
				{
					this._body.RemoveAll();
				}
				else
				{
					this.CreateBody();
				}
				if (this._context != null && this._context.Actor != null)
				{
					this._body.AppendChild(this.CurrentSoap.GetFaultXml(this, value, this._context.Actor.ToString()));
				}
				else
				{
					this._body.AppendChild(this.CurrentSoap.GetFaultXml(this, value, string.Empty));
				}
				this._ex = null;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0000A5AE File Offset: 0x000095AE
		internal Exception FaultInternal
		{
			get
			{
				return this._faultException;
			}
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000A5B6 File Offset: 0x000095B6
		public object GetBodyObject(Type bodyType)
		{
			return this.GetBodyObject(bodyType, "http://tempuri.org/");
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000A5C4 File Offset: 0x000095C4
		public object GetBodyObject(Type bodyType, string defaultNamespace)
		{
			if (bodyType == null)
			{
				throw new ArgumentNullException("bodyType");
			}
			if (this._body == null)
			{
				return null;
			}
			if (this._body.ChildNodes.Count == 0)
			{
				return null;
			}
			if (defaultNamespace == null)
			{
				throw new ArgumentNullException("defaultNamespace");
			}
			XmlElement xmlElement = null;
			int num = 0;
			while (num < this._body.ChildNodes.Count && xmlElement == null)
			{
				xmlElement = this._body.ChildNodes[num] as XmlElement;
				num++;
			}
			object obj = null;
			SoapContext soapContext = SoapContext.Current;
			SoapContext.Current = this.Context;
			try
			{
				if (bodyType.Equals(typeof(XmlElement)))
				{
					obj = xmlElement;
				}
				else if (Utility.ImplementsInterface(bodyType, typeof(IXmlElement)))
				{
					ConstructorInfo xmlElementConstructor = XmlSerializerCache.GetXmlElementConstructor(bodyType);
					if (xmlElementConstructor == null)
					{
						throw new InvalidOperationException(SR.GetString("WSE903", new object[] { bodyType.FullName }));
					}
					obj = xmlElementConstructor.Invoke(new object[] { xmlElement });
				}
				else if (xmlElement != null)
				{
					ArrayList arrayList = null;
					try
					{
						arrayList = MessageSignature.SetPropagatedAttributes(xmlElement, this._body);
						obj = XmlSerializerCache.GetXmlSerializer(bodyType, defaultNamespace).Deserialize(new XmlNodeReader(xmlElement));
					}
					finally
					{
						if (arrayList != null && arrayList.Count > 0)
						{
							MessageSignature.RemovePropagatedAttributes(arrayList, xmlElement);
						}
					}
				}
			}
			finally
			{
				SoapContext.Current = soapContext;
			}
			return obj;
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000A730 File Offset: 0x00009730
		public XmlReader GetBodyReader()
		{
			XmlReader xmlReader = null;
			if (this._body != null)
			{
				xmlReader = this.GetReaderForNode(this._body);
				xmlReader.MoveToContent();
			}
			return xmlReader;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000A75C File Offset: 0x0000975C
		public XmlWriter GetBodyWriter()
		{
			return this.GetWriterForNode(this._body);
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000A76C File Offset: 0x0000976C
		public XmlReader GetHeaderReader()
		{
			XmlReader xmlReader = null;
			if (this._header != null)
			{
				xmlReader = this.GetReaderForNode(this._header);
				xmlReader.MoveToContent();
			}
			return xmlReader;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000A798 File Offset: 0x00009798
		public XmlWriter GetHeaderWriter()
		{
			return this.GetWriterForNode(this.Envelope);
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000299 RID: 665 RVA: 0x0000A7A6 File Offset: 0x000097A6
		public XmlElement Header
		{
			get
			{
				return this._header;
			}
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000A7B0 File Offset: 0x000097B0
		public override void Load(Stream inStream)
		{
			this._postLoad = false;
			this._header = null;
			this._body = null;
			this._ex = null;
			XmlTextReader xmlTextReader = new XmlSkipDTDReader(inStream);
			base.Load(xmlTextReader);
			if (!this._postLoad)
			{
				this.PostLoad();
			}
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000A7F5 File Offset: 0x000097F5
		public override void Load(string filename)
		{
			this._postLoad = false;
			this._header = null;
			this._body = null;
			this._ex = null;
			base.Load(filename);
			if (!this._postLoad)
			{
				this.PostLoad();
			}
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000A828 File Offset: 0x00009828
		public override void Load(TextReader txtReader)
		{
			this._postLoad = false;
			this._header = null;
			this._body = null;
			this._ex = null;
			base.Load(txtReader);
			if (!this._postLoad)
			{
				this.PostLoad();
			}
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000A85B File Offset: 0x0000985B
		public override void Load(XmlReader reader)
		{
			this._postLoad = false;
			this._header = null;
			this._body = null;
			this._ex = null;
			base.Load(reader);
			if (!this._postLoad)
			{
				this.PostLoad();
			}
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000A88E File Offset: 0x0000988E
		public virtual void PostLoad()
		{
			this.PostLoad(true);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000A898 File Offset: 0x00009898
		internal virtual void PostLoad(bool loadAddressing)
		{
			this._soap = SoapHelper.GetSoap(base.DocumentElement.NamespaceURI);
			if (this._soap == null)
			{
				throw new SoapFormatException(SR.GetString("WSE005", new object[]
				{
					base.DocumentElement.LocalName,
					base.DocumentElement.NamespaceURI
				}));
			}
			this._soapVersion = this._soap.SoapVersion;
			if (!this.CurrentSoap.IsEnvelopeElement(base.DocumentElement))
			{
				throw new SoapFormatException(SR.GetString("WSE005", new object[]
				{
					base.DocumentElement.LocalName,
					base.DocumentElement.NamespaceURI
				}));
			}
			foreach (object obj in base.DocumentElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlElement xmlElement = xmlNode as XmlElement;
				if (xmlElement != null)
				{
					if (this.CurrentSoap.IsBodyElement(xmlElement))
					{
						if (this._body != null)
						{
							throw new SoapException(SR.GetString("WSE006", new object[] { "<Body>" }), SoapException.ClientFaultCode);
						}
						this._body = xmlElement;
					}
					else
					{
						if (!this.CurrentSoap.IsHeaderElement(xmlElement))
						{
							throw new SoapFormatException(SR.GetString("WSE003"));
						}
						if (this._header != null)
						{
							throw new SoapFormatException(SR.GetString("WSE006", new object[] { "<Header>" }));
						}
						this._header = xmlElement;
					}
				}
			}
			if (this._body == null)
			{
				throw new SoapFormatException(SR.GetString("WSE004"));
			}
			if (this.FirstChild is XmlDeclaration && ((XmlDeclaration)this.FirstChild).Encoding.Length > 0)
			{
				XmlDeclaration xmlDeclaration = this.FirstChild as XmlDeclaration;
				base.Encoding = Encoding.GetEncoding(xmlDeclaration.Encoding);
			}
			if (loadAddressing)
			{
				this.Context.Addressing.Load(this);
			}
			this._postLoad = true;
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000AAC8 File Offset: 0x00009AC8
		public bool Processed
		{
			get
			{
				return this._processed;
			}
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000AAD0 File Offset: 0x00009AD0
		public void RemoveHeader()
		{
			if (this._header != null)
			{
				this._header.ParentNode.RemoveChild(this._header);
				this._header = null;
			}
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000AAF8 File Offset: 0x00009AF8
		internal void SetHeader(XmlElement element)
		{
			base.DocumentElement.RemoveChild(element);
			this._header = element;
			base.DocumentElement.PrependChild(this._header);
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000AB20 File Offset: 0x00009B20
		internal void SetProcessed(bool processed)
		{
			this._processed = processed;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000AB2C File Offset: 0x00009B2C
		internal void SetSoapVersion(SoapProtocolVersion soapVersion)
		{
			if (!SoapHelper.Matches(soapVersion, this._soapVersion))
			{
				SoapEnvelope soapEnvelope = new SoapEnvelope(soapVersion);
				if (this.Body != null)
				{
					foreach (object obj in this.Body.ChildNodes)
					{
						XmlNode xmlNode = (XmlNode)obj;
						soapEnvelope.CreateBody().AppendChild(soapEnvelope.ImportNode(xmlNode, true));
					}
				}
				if (this.Header != null)
				{
					foreach (object obj2 in this.Header.ChildNodes)
					{
						XmlNode xmlNode2 = (XmlNode)obj2;
						soapEnvelope.CreateHeader().AppendChild(soapEnvelope.ImportNode(xmlNode2, true));
					}
				}
				XmlNodeReader xmlNodeReader = new XmlNodeReader(soapEnvelope.DocumentElement);
				this._postLoad = false;
				this._header = null;
				this._body = null;
				this._ex = null;
				base.Load(xmlNodeReader);
				if (!this._postLoad)
				{
					this.PostLoad(false);
				}
			}
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000AC68 File Offset: 0x00009C68
		public override void Save(Stream outStream)
		{
			base.Save(new XmlTextWriter(outStream, base.Encoding));
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000AC7C File Offset: 0x00009C7C
		public override void Save(string filename)
		{
			XmlTextWriter xmlTextWriter = new XmlTextWriter(filename, base.Encoding);
			base.Save(xmlTextWriter);
			xmlTextWriter.Close();
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000ACA3 File Offset: 0x00009CA3
		public void SetBodyObject(object body)
		{
			this.SetBodyObject(body, "http://tempuri.org/");
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000ACB4 File Offset: 0x00009CB4
		public void SetBodyObject(object body, string defaultNamespace)
		{
			if (defaultNamespace == null)
			{
				throw new ArgumentNullException("defaultNamespace");
			}
			XmlElement xmlElement = this.CreateBody();
			if (body == null)
			{
				return;
			}
			SoapContext soapContext = SoapContext.Current;
			SoapContext.Current = this.Context;
			try
			{
				xmlElement.RemoveAll();
				if (body is XmlElement)
				{
					xmlElement.AppendChild(this.ImportNode((XmlNode)body, true));
				}
				else if (body is IXmlElement)
				{
					xmlElement.AppendChild(((IXmlElement)body).GetXml(this));
				}
				else
				{
					XmlWriter bodyWriter = this.GetBodyWriter();
					XmlSerializer xmlSerializer = XmlSerializerCache.GetXmlSerializer(body.GetType(), defaultNamespace);
					xmlSerializer.Serialize(bodyWriter, body);
				}
			}
			finally
			{
				SoapContext.Current = soapContext;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000AD64 File Offset: 0x00009D64
		public SoapProtocolVersion SoapVersion
		{
			get
			{
				return this._soapVersion;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0000AD6C File Offset: 0x00009D6C
		public Soap CurrentSoap
		{
			get
			{
				return this._soap;
			}
		}

		// Token: 0x040003BB RID: 955
		private const string DefaultBodyNamespace = "http://tempuri.org/";

		// Token: 0x040003BC RID: 956
		private Exception _ex;

		// Token: 0x040003BD RID: 957
		private XmlElement _body;

		// Token: 0x040003BE RID: 958
		private XmlElement _header;

		// Token: 0x040003BF RID: 959
		private bool _postLoad;

		// Token: 0x040003C0 RID: 960
		private bool _processed;

		// Token: 0x040003C1 RID: 961
		private SoapContext _context;

		// Token: 0x040003C2 RID: 962
		private Exception _faultException;

		// Token: 0x040003C3 RID: 963
		private SoapProtocolVersion _soapVersion;

		// Token: 0x040003C4 RID: 964
		private Soap _soap;
	}
}
