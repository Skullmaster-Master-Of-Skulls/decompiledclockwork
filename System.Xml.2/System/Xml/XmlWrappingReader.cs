using System;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x020000E2 RID: 226
	internal class XmlWrappingReader : XmlReader, IXmlLineInfo
	{
		// Token: 0x06000E9B RID: 3739 RVA: 0x0003FB8D File Offset: 0x0003DD8D
		internal XmlWrappingReader(XmlReader baseReader)
		{
			this.reader = baseReader;
			this.readerAsIXmlLineInfo = baseReader as IXmlLineInfo;
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000E9C RID: 3740 RVA: 0x0003FBA8 File Offset: 0x0003DDA8
		public override XmlReaderSettings Settings
		{
			get
			{
				return this.reader.Settings;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000E9D RID: 3741 RVA: 0x0003FBB5 File Offset: 0x0003DDB5
		public override XmlNodeType NodeType
		{
			get
			{
				return this.reader.NodeType;
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000E9E RID: 3742 RVA: 0x0003FBC2 File Offset: 0x0003DDC2
		public override string Name
		{
			get
			{
				return this.reader.Name;
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000E9F RID: 3743 RVA: 0x0003FBCF File Offset: 0x0003DDCF
		public override string LocalName
		{
			get
			{
				return this.reader.LocalName;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000EA0 RID: 3744 RVA: 0x0003FBDC File Offset: 0x0003DDDC
		public override string NamespaceURI
		{
			get
			{
				return this.reader.NamespaceURI;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x0003FBE9 File Offset: 0x0003DDE9
		public override string Prefix
		{
			get
			{
				return this.reader.Prefix;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000EA2 RID: 3746 RVA: 0x0003FBF6 File Offset: 0x0003DDF6
		public override bool HasValue
		{
			get
			{
				return this.reader.HasValue;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x0003FC03 File Offset: 0x0003DE03
		public override string Value
		{
			get
			{
				return this.reader.Value;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000EA4 RID: 3748 RVA: 0x0003FC10 File Offset: 0x0003DE10
		public override int Depth
		{
			get
			{
				return this.reader.Depth;
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000EA5 RID: 3749 RVA: 0x0003FC1D File Offset: 0x0003DE1D
		public override string BaseURI
		{
			get
			{
				return this.reader.BaseURI;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000EA6 RID: 3750 RVA: 0x0003FC2A File Offset: 0x0003DE2A
		public override bool IsEmptyElement
		{
			get
			{
				return this.reader.IsEmptyElement;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000EA7 RID: 3751 RVA: 0x0003FC37 File Offset: 0x0003DE37
		public override bool IsDefault
		{
			get
			{
				return this.reader.IsDefault;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000EA8 RID: 3752 RVA: 0x0003FC44 File Offset: 0x0003DE44
		public override XmlSpace XmlSpace
		{
			get
			{
				return this.reader.XmlSpace;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000EA9 RID: 3753 RVA: 0x0003FC51 File Offset: 0x0003DE51
		public override string XmlLang
		{
			get
			{
				return this.reader.XmlLang;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000EAA RID: 3754 RVA: 0x0003FC5E File Offset: 0x0003DE5E
		public override Type ValueType
		{
			get
			{
				return this.reader.ValueType;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x0003FC6B File Offset: 0x0003DE6B
		public override int AttributeCount
		{
			get
			{
				return this.reader.AttributeCount;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000EAC RID: 3756 RVA: 0x0003FC78 File Offset: 0x0003DE78
		public override bool EOF
		{
			get
			{
				return this.reader.EOF;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000EAD RID: 3757 RVA: 0x0003FC85 File Offset: 0x0003DE85
		public override ReadState ReadState
		{
			get
			{
				return this.reader.ReadState;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000EAE RID: 3758 RVA: 0x0003FC92 File Offset: 0x0003DE92
		public override bool HasAttributes
		{
			get
			{
				return this.reader.HasAttributes;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000EAF RID: 3759 RVA: 0x0003FC9F File Offset: 0x0003DE9F
		public override XmlNameTable NameTable
		{
			get
			{
				return this.reader.NameTable;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000EB0 RID: 3760 RVA: 0x0003FCAC File Offset: 0x0003DEAC
		public override bool CanResolveEntity
		{
			get
			{
				return this.reader.CanResolveEntity;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000EB1 RID: 3761 RVA: 0x0003FCB9 File Offset: 0x0003DEB9
		public override IXmlSchemaInfo SchemaInfo
		{
			get
			{
				return this.reader.SchemaInfo;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000EB2 RID: 3762 RVA: 0x0003FCC6 File Offset: 0x0003DEC6
		public override char QuoteChar
		{
			get
			{
				return this.reader.QuoteChar;
			}
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x0003FCD3 File Offset: 0x0003DED3
		public override string GetAttribute(string name)
		{
			return this.reader.GetAttribute(name);
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x0003FCE1 File Offset: 0x0003DEE1
		public override string GetAttribute(string name, string namespaceURI)
		{
			return this.reader.GetAttribute(name, namespaceURI);
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x0003FCF0 File Offset: 0x0003DEF0
		public override string GetAttribute(int i)
		{
			return this.reader.GetAttribute(i);
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x0003FCFE File Offset: 0x0003DEFE
		public override bool MoveToAttribute(string name)
		{
			return this.reader.MoveToAttribute(name);
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x0003FD0C File Offset: 0x0003DF0C
		public override bool MoveToAttribute(string name, string ns)
		{
			return this.reader.MoveToAttribute(name, ns);
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x0003FD1B File Offset: 0x0003DF1B
		public override void MoveToAttribute(int i)
		{
			this.reader.MoveToAttribute(i);
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x0003FD29 File Offset: 0x0003DF29
		public override bool MoveToFirstAttribute()
		{
			return this.reader.MoveToFirstAttribute();
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x0003FD36 File Offset: 0x0003DF36
		public override bool MoveToNextAttribute()
		{
			return this.reader.MoveToNextAttribute();
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x0003FD43 File Offset: 0x0003DF43
		public override bool MoveToElement()
		{
			return this.reader.MoveToElement();
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x0003FD50 File Offset: 0x0003DF50
		public override bool Read()
		{
			return this.reader.Read();
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x0003FD5D File Offset: 0x0003DF5D
		public override void Close()
		{
			this.reader.Close();
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x0003FD6A File Offset: 0x0003DF6A
		public override void Skip()
		{
			this.reader.Skip();
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x0003FD77 File Offset: 0x0003DF77
		public override string LookupNamespace(string prefix)
		{
			return this.reader.LookupNamespace(prefix);
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x0003FD85 File Offset: 0x0003DF85
		public override void ResolveEntity()
		{
			this.reader.ResolveEntity();
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x0003FD92 File Offset: 0x0003DF92
		public override bool ReadAttributeValue()
		{
			return this.reader.ReadAttributeValue();
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x0003FD9F File Offset: 0x0003DF9F
		public virtual bool HasLineInfo()
		{
			return this.readerAsIXmlLineInfo != null && this.readerAsIXmlLineInfo.HasLineInfo();
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000EC3 RID: 3779 RVA: 0x0003FDB6 File Offset: 0x0003DFB6
		public virtual int LineNumber
		{
			get
			{
				if (this.readerAsIXmlLineInfo != null)
				{
					return this.readerAsIXmlLineInfo.LineNumber;
				}
				return 0;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x0003FDCD File Offset: 0x0003DFCD
		public virtual int LinePosition
		{
			get
			{
				if (this.readerAsIXmlLineInfo != null)
				{
					return this.readerAsIXmlLineInfo.LinePosition;
				}
				return 0;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x0003FDE4 File Offset: 0x0003DFE4
		internal override IDtdInfo DtdInfo
		{
			get
			{
				return this.reader.DtdInfo;
			}
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x0003FDF1 File Offset: 0x0003DFF1
		public override Task<string> GetValueAsync()
		{
			return this.reader.GetValueAsync();
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x0003FDFE File Offset: 0x0003DFFE
		public override Task<bool> ReadAsync()
		{
			return this.reader.ReadAsync();
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x0003FE0B File Offset: 0x0003E00B
		public override Task SkipAsync()
		{
			return this.reader.SkipAsync();
		}

		// Token: 0x0400043E RID: 1086
		protected XmlReader reader;

		// Token: 0x0400043F RID: 1087
		protected IXmlLineInfo readerAsIXmlLineInfo;
	}
}
