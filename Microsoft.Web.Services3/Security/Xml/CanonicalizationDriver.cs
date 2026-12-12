using System;
using System.IO;
using System.Security.Cryptography;
using System.Xml;

namespace Microsoft.Web.Services3.Security.Xml
{
	// Token: 0x02000273 RID: 627
	internal sealed class CanonicalizationDriver
	{
		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x0600120A RID: 4618 RVA: 0x0004F91A File Offset: 0x0004E91A
		// (set) Token: 0x0600120B RID: 4619 RVA: 0x0004F922 File Offset: 0x0004E922
		public bool CloseReadersAfterProcessing
		{
			get
			{
				return this.closeReadersAfterProcessing;
			}
			set
			{
				this.closeReadersAfterProcessing = value;
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x0600120C RID: 4620 RVA: 0x0004F92B File Offset: 0x0004E92B
		// (set) Token: 0x0600120D RID: 4621 RVA: 0x0004F933 File Offset: 0x0004E933
		public bool IncludeComments
		{
			get
			{
				return this.includeComments;
			}
			set
			{
				this.includeComments = value;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x0600120E RID: 4622 RVA: 0x0004F93C File Offset: 0x0004E93C
		// (set) Token: 0x0600120F RID: 4623 RVA: 0x0004F944 File Offset: 0x0004E944
		public string InclusiveNamespacesPrefixList
		{
			get
			{
				return this.inclusiveNamespacesPrefixList;
			}
			set
			{
				this.inclusiveNamespacesPrefixList = value;
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06001210 RID: 4624 RVA: 0x0004F94D File Offset: 0x0004E94D
		// (set) Token: 0x06001211 RID: 4625 RVA: 0x0004F955 File Offset: 0x0004E955
		public bool IsFullDocument
		{
			get
			{
				return this.isFullDocument;
			}
			set
			{
				this.isFullDocument = value;
			}
		}

		// Token: 0x06001212 RID: 4626 RVA: 0x0004F95E File Offset: 0x0004E95E
		public void Reset()
		{
			this.documentRoot = null;
			this.nodeSet = null;
			this._reader = null;
			this.isNodeListInput = false;
		}

		// Token: 0x06001213 RID: 4627 RVA: 0x0004F97C File Offset: 0x0004E97C
		public void SetInput(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this._reader = XmlReader.Create(stream);
			this.isFullDocument = true;
		}

		// Token: 0x06001214 RID: 4628 RVA: 0x0004F99F File Offset: 0x0004E99F
		public void SetInput(XmlReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this._reader = reader;
		}

		// Token: 0x06001215 RID: 4629 RVA: 0x0004F9B6 File Offset: 0x0004E9B6
		public void SetInput(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			this.nodeSet = new NodeSet(this.includeComments);
			this.documentRoot = document;
		}

		// Token: 0x06001216 RID: 4630 RVA: 0x0004F9E0 File Offset: 0x0004E9E0
		public void SetInput(XmlNodeList nodeList)
		{
			if (nodeList == null)
			{
				throw new ArgumentNullException("nodeList");
			}
			this.nodeSet = new NodeSet(this.includeComments, nodeList);
			this.documentRoot = this.nodeSet.Root;
			if (this.documentRoot == null)
			{
				throw new ArgumentException("Cannont find the document root", "nodeList");
			}
			this.isNodeListInput = true;
		}

		// Token: 0x06001217 RID: 4631 RVA: 0x0004FA3D File Offset: 0x0004EA3D
		public void SetInput(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			this.targetElement = element;
		}

		// Token: 0x06001218 RID: 4632 RVA: 0x0004FA54 File Offset: 0x0004EA54
		public byte[] GetBytes()
		{
			return this.GetMemoryStream().ToArray();
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x0004FA64 File Offset: 0x0004EA64
		public MemoryStream GetMemoryStream()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.WriteTo(memoryStream);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return memoryStream;
		}

		// Token: 0x0600121A RID: 4634 RVA: 0x0004FA89 File Offset: 0x0004EA89
		public void WriteTo(Stream stream)
		{
			this.WriteTo(new CanonicalStreamEncoder(stream));
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x0004FA97 File Offset: 0x0004EA97
		public void WriteTo(HashAlgorithm hashAlgorithm)
		{
			this.WriteTo(new CanonicalHashEncoder(hashAlgorithm));
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x0004FAA8 File Offset: 0x0004EAA8
		public void WriteTo(CanonicalEncoder encoder)
		{
			if (this.namespaceManager == null)
			{
				this.namespaceManager = new ExclusiveCanonicalNamespaceManager();
			}
			if (this.attributeManager == null)
			{
				this.attributeManager = new CanonicalAttributeManager();
			}
			if (this._reader != null)
			{
				ReaderCanonicalizationDispatcher readerCanonicalizationDispatcher = new ReaderCanonicalizationDispatcher(encoder, this.namespaceManager, this.attributeManager, this.inclusiveNamespacesPrefixList, this.includeComments, this.isFullDocument);
				readerCanonicalizationDispatcher.Start(this._reader);
				if (this.closeReadersAfterProcessing)
				{
					this._reader.Close();
				}
				this._reader = null;
			}
			else if (this.nodeSet != null)
			{
				DocumentCanonicalizationDispatcher documentCanonicalizationDispatcher = new DocumentCanonicalizationDispatcher(encoder, this.namespaceManager, this.attributeManager, this.inclusiveNamespacesPrefixList, this.nodeSet, this.isNodeListInput);
				documentCanonicalizationDispatcher.Start(this.documentRoot);
				this.nodeSet = null;
				this.documentRoot = null;
			}
			else
			{
				if (this.targetElement == null)
				{
					throw new InvalidOperationException("NoInputIsSetForCanonicalization");
				}
				ElementCanonicalizationDispatcher elementCanonicalizationDispatcher = new ElementCanonicalizationDispatcher(encoder, this.namespaceManager, this.attributeManager, this.inclusiveNamespacesPrefixList, this.includeComments);
				elementCanonicalizationDispatcher.Start(this.targetElement);
				this.nodeSet = null;
				this.documentRoot = null;
			}
			encoder.Flush();
			this.namespaceManager.Reset();
			this.attributeManager.Clear();
		}

		// Token: 0x04000AE1 RID: 2785
		private bool closeReadersAfterProcessing;

		// Token: 0x04000AE2 RID: 2786
		private XmlDocument documentRoot;

		// Token: 0x04000AE3 RID: 2787
		private NodeSet nodeSet;

		// Token: 0x04000AE4 RID: 2788
		private XmlReader _reader;

		// Token: 0x04000AE5 RID: 2789
		private XmlElement targetElement;

		// Token: 0x04000AE6 RID: 2790
		private bool isNodeListInput;

		// Token: 0x04000AE7 RID: 2791
		private string inclusiveNamespacesPrefixList;

		// Token: 0x04000AE8 RID: 2792
		private bool includeComments;

		// Token: 0x04000AE9 RID: 2793
		private bool isFullDocument;

		// Token: 0x04000AEA RID: 2794
		private ExclusiveCanonicalNamespaceManager namespaceManager;

		// Token: 0x04000AEB RID: 2795
		private CanonicalAttributeManager attributeManager;
	}
}
