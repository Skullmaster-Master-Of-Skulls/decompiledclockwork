using System;

namespace System.Xml
{
	// Token: 0x020000C1 RID: 193
	internal class ValidatingReaderNodeData
	{
		// Token: 0x060006B4 RID: 1716 RVA: 0x00017A8B File Offset: 0x00015C8B
		public ValidatingReaderNodeData()
		{
			this.Clear(XmlNodeType.None);
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00017A9A File Offset: 0x00015C9A
		public ValidatingReaderNodeData(XmlNodeType nodeType)
		{
			this.Clear(nodeType);
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00017AA9 File Offset: 0x00015CA9
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x00017AB1 File Offset: 0x00015CB1
		public string LocalName
		{
			get
			{
				return this.localName;
			}
			set
			{
				this.localName = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00017ABA File Offset: 0x00015CBA
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x00017AC2 File Offset: 0x00015CC2
		public string Namespace
		{
			get
			{
				return this.namespaceUri;
			}
			set
			{
				this.namespaceUri = value;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x00017ACB File Offset: 0x00015CCB
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x00017AD3 File Offset: 0x00015CD3
		public string Prefix
		{
			get
			{
				return this.prefix;
			}
			set
			{
				this.prefix = value;
			}
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00017ADC File Offset: 0x00015CDC
		public string GetAtomizedNameWPrefix(XmlNameTable nameTable)
		{
			if (this.nameWPrefix == null)
			{
				if (this.prefix.Length == 0)
				{
					this.nameWPrefix = this.localName;
				}
				else
				{
					this.nameWPrefix = nameTable.Add(this.prefix + ":" + this.localName);
				}
			}
			return this.nameWPrefix;
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x00017B34 File Offset: 0x00015D34
		// (set) Token: 0x060006BE RID: 1726 RVA: 0x00017B3C File Offset: 0x00015D3C
		public int Depth
		{
			get
			{
				return this.depth;
			}
			set
			{
				this.depth = value;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x00017B45 File Offset: 0x00015D45
		// (set) Token: 0x060006C0 RID: 1728 RVA: 0x00017B4D File Offset: 0x00015D4D
		public string RawValue
		{
			get
			{
				return this.rawValue;
			}
			set
			{
				this.rawValue = value;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x00017B56 File Offset: 0x00015D56
		// (set) Token: 0x060006C2 RID: 1730 RVA: 0x00017B5E File Offset: 0x00015D5E
		public string OriginalStringValue
		{
			get
			{
				return this.originalStringValue;
			}
			set
			{
				this.originalStringValue = value;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x00017B67 File Offset: 0x00015D67
		// (set) Token: 0x060006C4 RID: 1732 RVA: 0x00017B6F File Offset: 0x00015D6F
		public XmlNodeType NodeType
		{
			get
			{
				return this.nodeType;
			}
			set
			{
				this.nodeType = value;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x00017B78 File Offset: 0x00015D78
		// (set) Token: 0x060006C6 RID: 1734 RVA: 0x00017B80 File Offset: 0x00015D80
		public AttributePSVIInfo AttInfo
		{
			get
			{
				return this.attributePSVIInfo;
			}
			set
			{
				this.attributePSVIInfo = value;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x00017B89 File Offset: 0x00015D89
		public int LineNumber
		{
			get
			{
				return this.lineNo;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x00017B91 File Offset: 0x00015D91
		public int LinePosition
		{
			get
			{
				return this.linePos;
			}
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00017B9C File Offset: 0x00015D9C
		internal void Clear(XmlNodeType nodeType)
		{
			this.nodeType = nodeType;
			this.localName = string.Empty;
			this.prefix = string.Empty;
			this.namespaceUri = string.Empty;
			this.rawValue = string.Empty;
			if (this.attributePSVIInfo != null)
			{
				this.attributePSVIInfo.Reset();
			}
			this.nameWPrefix = null;
			this.lineNo = 0;
			this.linePos = 0;
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00017C04 File Offset: 0x00015E04
		internal void ClearName()
		{
			this.localName = string.Empty;
			this.prefix = string.Empty;
			this.namespaceUri = string.Empty;
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00017C27 File Offset: 0x00015E27
		internal void SetLineInfo(int lineNo, int linePos)
		{
			this.lineNo = lineNo;
			this.linePos = linePos;
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00017C37 File Offset: 0x00015E37
		internal void SetLineInfo(IXmlLineInfo lineInfo)
		{
			if (lineInfo != null)
			{
				this.lineNo = lineInfo.LineNumber;
				this.linePos = lineInfo.LinePosition;
			}
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00017C54 File Offset: 0x00015E54
		internal void SetItemData(string localName, string prefix, string ns, string value)
		{
			this.localName = localName;
			this.prefix = prefix;
			this.namespaceUri = ns;
			this.rawValue = value;
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00017C73 File Offset: 0x00015E73
		internal void SetItemData(string localName, string prefix, string ns, int depth)
		{
			this.localName = localName;
			this.prefix = prefix;
			this.namespaceUri = ns;
			this.depth = depth;
			this.rawValue = string.Empty;
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00017C9D File Offset: 0x00015E9D
		internal void SetItemData(string value)
		{
			this.SetItemData(value, value);
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00017CA7 File Offset: 0x00015EA7
		internal void SetItemData(string value, string originalStringValue)
		{
			this.rawValue = value;
			this.originalStringValue = originalStringValue;
		}

		// Token: 0x040002C5 RID: 709
		private string localName;

		// Token: 0x040002C6 RID: 710
		private string namespaceUri;

		// Token: 0x040002C7 RID: 711
		private string prefix;

		// Token: 0x040002C8 RID: 712
		private string nameWPrefix;

		// Token: 0x040002C9 RID: 713
		private string rawValue;

		// Token: 0x040002CA RID: 714
		private string originalStringValue;

		// Token: 0x040002CB RID: 715
		private int depth;

		// Token: 0x040002CC RID: 716
		private AttributePSVIInfo attributePSVIInfo;

		// Token: 0x040002CD RID: 717
		private XmlNodeType nodeType;

		// Token: 0x040002CE RID: 718
		private int lineNo;

		// Token: 0x040002CF RID: 719
		private int linePos;
	}
}
