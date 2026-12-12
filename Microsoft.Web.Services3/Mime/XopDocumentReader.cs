using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000FD RID: 253
	internal class XopDocumentReader : XmlReader, IXmlNamespaceResolver, IStreamXmlReader
	{
		// Token: 0x060007FF RID: 2047 RVA: 0x00022F03 File Offset: 0x00021F03
		public XopDocumentReader(XmlNode xmlNode)
		{
			this.Init(xmlNode);
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x00022F12 File Offset: 0x00021F12
		private void Init(XmlNode node)
		{
			this.readerNav = new XopNodeReaderNavigator(node);
			this.curDepth = 0;
			this.readState = ReadState.Initial;
			this.fEOF = false;
			this.nodeType = XmlNodeType.None;
			this.bResolveEntity = false;
			this.bStartFromDocument = false;
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00022F4A File Offset: 0x00021F4A
		internal bool IsInReadingStates()
		{
			return this.readState == ReadState.Interactive;
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000802 RID: 2050 RVA: 0x00022F55 File Offset: 0x00021F55
		public override XmlNodeType NodeType
		{
			get
			{
				if (!this.IsInReadingStates())
				{
					return XmlNodeType.None;
				}
				return this.nodeType;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x00022F67 File Offset: 0x00021F67
		public override string Name
		{
			get
			{
				if (!this.IsInReadingStates())
				{
					return string.Empty;
				}
				return this.readerNav.Name;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000804 RID: 2052 RVA: 0x00022F82 File Offset: 0x00021F82
		public XmlNode CurrentNode
		{
			get
			{
				if (this.IsInReadingStates() && this.readerNav != null)
				{
					return this.readerNav.CurrentNode;
				}
				return null;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x00022FA1 File Offset: 0x00021FA1
		public override string LocalName
		{
			get
			{
				if (!this.IsInReadingStates())
				{
					return string.Empty;
				}
				return this.readerNav.LocalName;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x00022FBC File Offset: 0x00021FBC
		public override string NamespaceURI
		{
			get
			{
				if (!this.IsInReadingStates())
				{
					return string.Empty;
				}
				return this.readerNav.NamespaceURI;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000807 RID: 2055 RVA: 0x00022FD7 File Offset: 0x00021FD7
		public override string Prefix
		{
			get
			{
				if (!this.IsInReadingStates())
				{
					return string.Empty;
				}
				return this.readerNav.Prefix;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x00022FF2 File Offset: 0x00021FF2
		public override bool HasValue
		{
			get
			{
				return this.IsInReadingStates() && this.readerNav.HasValue;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x00023009 File Offset: 0x00022009
		public override string Value
		{
			get
			{
				if (!this.IsInReadingStates())
				{
					return string.Empty;
				}
				return this.readerNav.Value;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x00023024 File Offset: 0x00022024
		public override int Depth
		{
			get
			{
				return this.curDepth;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x0002302C File Offset: 0x0002202C
		public override string BaseURI
		{
			get
			{
				return this.readerNav.BaseURI;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x00023039 File Offset: 0x00022039
		public override bool CanResolveEntity
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x0002303C File Offset: 0x0002203C
		public override bool IsEmptyElement
		{
			get
			{
				return this.IsInReadingStates() && this.readerNav.IsEmptyElement;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x00023053 File Offset: 0x00022053
		public override bool IsDefault
		{
			get
			{
				return this.IsInReadingStates() && this.readerNav.IsDefault;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x0002306A File Offset: 0x0002206A
		public override XmlSpace XmlSpace
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x00023071 File Offset: 0x00022071
		public override string XmlLang
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x00023078 File Offset: 0x00022078
		public override IXmlSchemaInfo SchemaInfo
		{
			get
			{
				if (!this.IsInReadingStates())
				{
					return null;
				}
				return this.readerNav.SchemaInfo;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x0002308F File Offset: 0x0002208F
		public override int AttributeCount
		{
			get
			{
				if (!this.IsInReadingStates() || this.nodeType == XmlNodeType.EndElement)
				{
					return 0;
				}
				return this.readerNav.AttributeCount;
			}
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x000230B0 File Offset: 0x000220B0
		public override string GetAttribute(string name)
		{
			if (!this.IsInReadingStates())
			{
				return null;
			}
			return this.readerNav.GetAttribute(name);
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x000230C8 File Offset: 0x000220C8
		public override string GetAttribute(string name, string namespaceURI)
		{
			if (!this.IsInReadingStates())
			{
				return null;
			}
			string text = ((namespaceURI == null) ? string.Empty : namespaceURI);
			return this.readerNav.GetAttribute(name, text);
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x000230F8 File Offset: 0x000220F8
		public override string GetAttribute(int attributeIndex)
		{
			if (!this.IsInReadingStates())
			{
				throw new ArgumentOutOfRangeException("attributeIndex");
			}
			return this.readerNav.GetAttribute(attributeIndex);
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x0002311C File Offset: 0x0002211C
		public override bool MoveToAttribute(string name)
		{
			if (!this.IsInReadingStates())
			{
				return false;
			}
			this.readerNav.ResetMove(ref this.curDepth, ref this.nodeType);
			if (this.readerNav.MoveToAttribute(name))
			{
				this.curDepth++;
				this.nodeType = this.readerNav.NodeType;
				if (this.bInReadBinary)
				{
					this.FinishReadBinary();
				}
				return true;
			}
			this.readerNav.RollBackMove(ref this.curDepth);
			return false;
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x0002319C File Offset: 0x0002219C
		public override bool MoveToAttribute(string name, string namespaceURI)
		{
			if (!this.IsInReadingStates())
			{
				return false;
			}
			this.readerNav.ResetMove(ref this.curDepth, ref this.nodeType);
			string text = ((namespaceURI == null) ? string.Empty : namespaceURI);
			if (this.readerNav.MoveToAttribute(name, text))
			{
				this.curDepth++;
				this.nodeType = this.readerNav.NodeType;
				if (this.bInReadBinary)
				{
					this.FinishReadBinary();
				}
				return true;
			}
			this.readerNav.RollBackMove(ref this.curDepth);
			return false;
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00023228 File Offset: 0x00022228
		public override void MoveToAttribute(int attributeIndex)
		{
			if (!this.IsInReadingStates())
			{
				throw new ArgumentOutOfRangeException("attributeIndex");
			}
			this.readerNav.ResetMove(ref this.curDepth, ref this.nodeType);
			try
			{
				if (this.AttributeCount <= 0)
				{
					throw new ArgumentOutOfRangeException("attributeIndex");
				}
				this.readerNav.MoveToAttribute(attributeIndex);
				if (this.bInReadBinary)
				{
					this.FinishReadBinary();
				}
			}
			catch
			{
				this.readerNav.RollBackMove(ref this.curDepth);
				throw;
			}
			this.curDepth++;
			this.nodeType = this.readerNav.NodeType;
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x000232D4 File Offset: 0x000222D4
		public override bool MoveToFirstAttribute()
		{
			if (!this.IsInReadingStates())
			{
				return false;
			}
			this.readerNav.ResetMove(ref this.curDepth, ref this.nodeType);
			if (this.AttributeCount > 0)
			{
				this.readerNav.MoveToAttribute(0);
				this.curDepth++;
				this.nodeType = this.readerNav.NodeType;
				if (this.bInReadBinary)
				{
					this.FinishReadBinary();
				}
				return true;
			}
			this.readerNav.RollBackMove(ref this.curDepth);
			return false;
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x00023358 File Offset: 0x00022358
		public override bool MoveToNextAttribute()
		{
			if (!this.IsInReadingStates() || this.nodeType == XmlNodeType.EndElement)
			{
				return false;
			}
			this.readerNav.LogMove(this.curDepth);
			this.readerNav.ResetToAttribute(ref this.curDepth);
			if (this.readerNav.MoveToNextAttribute(ref this.curDepth))
			{
				this.nodeType = this.readerNav.NodeType;
				if (this.bInReadBinary)
				{
					this.FinishReadBinary();
				}
				return true;
			}
			this.readerNav.RollBackMove(ref this.curDepth);
			return false;
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x000233E4 File Offset: 0x000223E4
		public override bool MoveToElement()
		{
			if (!this.IsInReadingStates())
			{
				return false;
			}
			this.readerNav.LogMove(this.curDepth);
			this.readerNav.ResetToAttribute(ref this.curDepth);
			if (this.readerNav.MoveToElement())
			{
				this.curDepth--;
				this.nodeType = this.readerNav.NodeType;
				if (this.bInReadBinary)
				{
					this.FinishReadBinary();
				}
				return true;
			}
			this.readerNav.RollBackMove(ref this.curDepth);
			return false;
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x0002346B File Offset: 0x0002246B
		public override bool Read()
		{
			return this.Read(false);
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00023474 File Offset: 0x00022474
		private bool Read(bool fSkipChildren)
		{
			if (this.fEOF)
			{
				return false;
			}
			if (this.readState == ReadState.Initial)
			{
				if (this.readerNav.NodeType == XmlNodeType.Document || this.readerNav.NodeType == XmlNodeType.DocumentFragment)
				{
					this.bStartFromDocument = true;
					if (!this.ReadNextNode(fSkipChildren))
					{
						this.readState = ReadState.Error;
						return false;
					}
				}
				this.ReSetReadingMarks();
				this.readState = ReadState.Interactive;
				this.nodeType = this.readerNav.NodeType;
				this.curDepth = 0;
				return true;
			}
			if (this.bInReadBinary)
			{
				this.FinishReadBinary();
			}
			if (this.readerNav.CreatedOnAttribute)
			{
				return false;
			}
			this.ReSetReadingMarks();
			bool flag = this.ReadNextNode(fSkipChildren);
			if (flag)
			{
				return true;
			}
			if (this.readState == ReadState.Initial || this.readState == ReadState.Interactive)
			{
				this.readState = ReadState.Error;
			}
			if (this.readState == ReadState.EndOfFile)
			{
				this.nodeType = XmlNodeType.None;
			}
			return false;
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x0002354C File Offset: 0x0002254C
		private bool ReadNextNode(bool fSkipChildren)
		{
			if (this.readState != ReadState.Interactive && this.readState != ReadState.Initial)
			{
				this.nodeType = XmlNodeType.None;
				return false;
			}
			bool flag = !fSkipChildren;
			XmlNodeType xmlNodeType = this.readerNav.NodeType;
			flag = flag && this.nodeType != XmlNodeType.EndElement && this.nodeType != XmlNodeType.EndEntity && (xmlNodeType == XmlNodeType.Element || (xmlNodeType == XmlNodeType.EntityReference && this.bResolveEntity) || ((this.readerNav.NodeType == XmlNodeType.Document || this.readerNav.NodeType == XmlNodeType.DocumentFragment) && this.readState == ReadState.Initial));
			if (flag)
			{
				if (this.readerNav.MoveToFirstChild())
				{
					this.nodeType = this.readerNav.NodeType;
					this.curDepth++;
					if (this.bResolveEntity)
					{
						this.bResolveEntity = false;
					}
					return true;
				}
				if (this.readerNav.NodeType == XmlNodeType.Element && !this.readerNav.IsEmptyElement)
				{
					this.nodeType = XmlNodeType.EndElement;
					return true;
				}
				return this.ReadForward(fSkipChildren);
			}
			else
			{
				if (this.readerNav.NodeType == XmlNodeType.EntityReference && this.bResolveEntity)
				{
					this.readerNav.MoveToFirstChild();
					this.nodeType = this.readerNav.NodeType;
					this.curDepth++;
					this.bResolveEntity = false;
					return true;
				}
				return this.ReadForward(fSkipChildren);
			}
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x0002369A File Offset: 0x0002269A
		private void SetEndOfFile()
		{
			this.fEOF = true;
			this.readState = ReadState.EndOfFile;
			this.nodeType = XmlNodeType.None;
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x000236B1 File Offset: 0x000226B1
		private bool ReadAtZeroLevel(bool fSkipChildren)
		{
			if (!fSkipChildren && this.nodeType != XmlNodeType.EndElement && this.readerNav.NodeType == XmlNodeType.Element && !this.readerNav.IsEmptyElement)
			{
				this.nodeType = XmlNodeType.EndElement;
				return true;
			}
			this.SetEndOfFile();
			return false;
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x000236EC File Offset: 0x000226EC
		private bool ReadForward(bool fSkipChildren)
		{
			if (this.readState == ReadState.Error)
			{
				return false;
			}
			if (!this.bStartFromDocument && this.curDepth == 0)
			{
				return this.ReadAtZeroLevel(fSkipChildren);
			}
			if (this.readerNav.MoveToNext())
			{
				this.nodeType = this.readerNav.NodeType;
				return true;
			}
			if (this.curDepth == 0)
			{
				return this.ReadAtZeroLevel(fSkipChildren);
			}
			if (!this.readerNav.MoveToParent())
			{
				return false;
			}
			if (this.readerNav.NodeType == XmlNodeType.Element)
			{
				this.curDepth--;
				this.nodeType = XmlNodeType.EndElement;
				return true;
			}
			if (this.readerNav.NodeType == XmlNodeType.EntityReference)
			{
				this.curDepth--;
				this.nodeType = XmlNodeType.EndEntity;
				return true;
			}
			return true;
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x000237A8 File Offset: 0x000227A8
		private void ReSetReadingMarks()
		{
			this.readerNav.ResetMove(ref this.curDepth, ref this.nodeType);
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000823 RID: 2083 RVA: 0x000237C1 File Offset: 0x000227C1
		public override bool EOF
		{
			get
			{
				return this.readState != ReadState.Closed && this.fEOF;
			}
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x000237D4 File Offset: 0x000227D4
		public override void Close()
		{
			this.readState = ReadState.Closed;
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000825 RID: 2085 RVA: 0x000237DD File Offset: 0x000227DD
		public override ReadState ReadState
		{
			get
			{
				return this.readState;
			}
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x000237E5 File Offset: 0x000227E5
		public override void Skip()
		{
			this.Read(true);
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x000237EF File Offset: 0x000227EF
		public override string ReadString()
		{
			if (this.NodeType == XmlNodeType.EntityReference && this.bResolveEntity && !this.Read())
			{
				throw new InvalidOperationException(SR.GetString("WSE2211"));
			}
			return base.ReadString();
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000828 RID: 2088 RVA: 0x00023820 File Offset: 0x00022820
		public override bool HasAttributes
		{
			get
			{
				return this.AttributeCount > 0;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x0002382B File Offset: 0x0002282B
		public override XmlNameTable NameTable
		{
			get
			{
				return this.readerNav.NameTable;
			}
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x00023838 File Offset: 0x00022838
		public override string LookupNamespace(string prefix)
		{
			if (!this.IsInReadingStates())
			{
				return null;
			}
			return this.readerNav.LookupNamespace(prefix);
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x00023850 File Offset: 0x00022850
		public override void ResolveEntity()
		{
			if (!this.IsInReadingStates() || this.nodeType != XmlNodeType.EntityReference)
			{
				throw new InvalidOperationException(SR.GetString("WSE2212"));
			}
			this.bResolveEntity = true;
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x0002387A File Offset: 0x0002287A
		public override bool ReadAttributeValue()
		{
			if (!this.IsInReadingStates())
			{
				return false;
			}
			if (this.readerNav.ReadAttributeValue(ref this.curDepth, ref this.bResolveEntity, ref this.nodeType))
			{
				this.bInReadBinary = false;
				return true;
			}
			return false;
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600082D RID: 2093 RVA: 0x000238AF File Offset: 0x000228AF
		public override bool CanReadBinaryContent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x0600082E RID: 2094 RVA: 0x000238B4 File Offset: 0x000228B4
		public bool CanStreamContents
		{
			get
			{
				XopContentsNode xopContentsNode = this.CurrentNode as XopContentsNode;
				return xopContentsNode != null && (xopContentsNode.XopNodeData.Type == XopNodeData.DataType.Stream || xopContentsNode.XopNodeData.Type == XopNodeData.DataType.DemandLoadedStream);
			}
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x000238F0 File Offset: 0x000228F0
		public Stream ReadContentsAsStream()
		{
			XopContentsNode xopContentsNode = this.CurrentNode as XopContentsNode;
			if (xopContentsNode == null)
			{
				throw new XopDocumentException(SR.GetString("WSE1613"));
			}
			return xopContentsNode.BinaryStream;
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x00023924 File Offset: 0x00022924
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			if (this.readState != ReadState.Interactive)
			{
				return 0;
			}
			if (!this.bInReadBinary)
			{
				this.readBinaryHelper = XopDocumentBinaryReader.CreateOrReset(this.readBinaryHelper, this);
			}
			int num = 0;
			this.bInReadBinary = false;
			try
			{
				num = this.readBinaryHelper.ReadContentAsBase64(buffer, index, count);
			}
			finally
			{
				this.bInReadBinary = true;
			}
			return num;
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0002398C File Offset: 0x0002298C
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x00023994 File Offset: 0x00022994
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			if (this.readState != ReadState.Interactive)
			{
				return 0;
			}
			if (!this.bInReadBinary)
			{
				this.readBinaryHelper = XopDocumentBinaryReader.CreateOrReset(this.readBinaryHelper, this);
			}
			this.bInReadBinary = false;
			int num = 0;
			try
			{
				num = this.readBinaryHelper.ReadElementContentAsBase64(buffer, index, count);
			}
			finally
			{
				this.bInReadBinary = true;
			}
			return num;
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x000239FC File Offset: 0x000229FC
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x00023A03 File Offset: 0x00022A03
		private void FinishReadBinary()
		{
			this.bInReadBinary = false;
			this.readBinaryHelper.Finish();
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x00023A17 File Offset: 0x00022A17
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.readerNav.GetNamespacesInScope(scope);
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x00023A25 File Offset: 0x00022A25
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this.readerNav.LookupPrefix(namespaceName);
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x00023A33 File Offset: 0x00022A33
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			if (!this.IsInReadingStates())
			{
				return this.readerNav.DefaultLookupNamespace(prefix);
			}
			return this.readerNav.LookupNamespace(prefix);
		}

		// Token: 0x04000623 RID: 1571
		private XopNodeReaderNavigator readerNav;

		// Token: 0x04000624 RID: 1572
		private XmlNodeType nodeType;

		// Token: 0x04000625 RID: 1573
		private int curDepth;

		// Token: 0x04000626 RID: 1574
		private ReadState readState;

		// Token: 0x04000627 RID: 1575
		private bool fEOF;

		// Token: 0x04000628 RID: 1576
		private bool bResolveEntity;

		// Token: 0x04000629 RID: 1577
		private bool bStartFromDocument;

		// Token: 0x0400062A RID: 1578
		private bool bInReadBinary;

		// Token: 0x0400062B RID: 1579
		private XopDocumentBinaryReader readBinaryHelper;
	}
}
