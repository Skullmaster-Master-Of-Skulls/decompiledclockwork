using System;
using System.Xml;

namespace System.Data
{
	// Token: 0x020000F9 RID: 249
	internal sealed class DataTextReader : XmlReader
	{
		// Token: 0x06000E67 RID: 3687 RVA: 0x00221C18 File Offset: 0x00221018
		internal static XmlReader CreateReader(XmlReader xr)
		{
			return new DataTextReader(xr);
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x00221C38 File Offset: 0x00221038
		private DataTextReader(XmlReader input)
		{
			this._xmlreader = input;
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x00221C58 File Offset: 0x00221058
		public override XmlReaderSettings Settings
		{
			get
			{
				return this._xmlreader.Settings;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x00221C78 File Offset: 0x00221078
		public override XmlNodeType NodeType
		{
			get
			{
				return this._xmlreader.NodeType;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x00221C98 File Offset: 0x00221098
		public override string Name
		{
			get
			{
				return this._xmlreader.Name;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000E6C RID: 3692 RVA: 0x00221CB8 File Offset: 0x002210B8
		public override string LocalName
		{
			get
			{
				return this._xmlreader.LocalName;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000E6D RID: 3693 RVA: 0x00221CD8 File Offset: 0x002210D8
		public override string NamespaceURI
		{
			get
			{
				return this._xmlreader.NamespaceURI;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000E6E RID: 3694 RVA: 0x00221CF8 File Offset: 0x002210F8
		public override string Prefix
		{
			get
			{
				return this._xmlreader.Prefix;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x00221D18 File Offset: 0x00221118
		public override bool HasValue
		{
			get
			{
				return this._xmlreader.HasValue;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000E70 RID: 3696 RVA: 0x00221D38 File Offset: 0x00221138
		public override string Value
		{
			get
			{
				return this._xmlreader.Value;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000E71 RID: 3697 RVA: 0x00221D58 File Offset: 0x00221158
		public override int Depth
		{
			get
			{
				return this._xmlreader.Depth;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000E72 RID: 3698 RVA: 0x00221D78 File Offset: 0x00221178
		public override string BaseURI
		{
			get
			{
				return this._xmlreader.BaseURI;
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000E73 RID: 3699 RVA: 0x00221D98 File Offset: 0x00221198
		public override bool IsEmptyElement
		{
			get
			{
				return this._xmlreader.IsEmptyElement;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000E74 RID: 3700 RVA: 0x00221DB8 File Offset: 0x002211B8
		public override bool IsDefault
		{
			get
			{
				return this._xmlreader.IsDefault;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x00221DD8 File Offset: 0x002211D8
		public override char QuoteChar
		{
			get
			{
				return this._xmlreader.QuoteChar;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000E76 RID: 3702 RVA: 0x00221DF8 File Offset: 0x002211F8
		public override XmlSpace XmlSpace
		{
			get
			{
				return this._xmlreader.XmlSpace;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000E77 RID: 3703 RVA: 0x00221E18 File Offset: 0x00221218
		public override string XmlLang
		{
			get
			{
				return this._xmlreader.XmlLang;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000E78 RID: 3704 RVA: 0x00221E38 File Offset: 0x00221238
		public override int AttributeCount
		{
			get
			{
				return this._xmlreader.AttributeCount;
			}
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x00221E58 File Offset: 0x00221258
		public override string GetAttribute(string name)
		{
			return this._xmlreader.GetAttribute(name);
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x00221E78 File Offset: 0x00221278
		public override string GetAttribute(string localName, string namespaceURI)
		{
			return this._xmlreader.GetAttribute(localName, namespaceURI);
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x00221E98 File Offset: 0x00221298
		public override string GetAttribute(int i)
		{
			return this._xmlreader.GetAttribute(i);
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x00221EB8 File Offset: 0x002212B8
		public override bool MoveToAttribute(string name)
		{
			return this._xmlreader.MoveToAttribute(name);
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x00221ED8 File Offset: 0x002212D8
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			return this._xmlreader.MoveToAttribute(localName, namespaceURI);
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x00221EF8 File Offset: 0x002212F8
		public override void MoveToAttribute(int i)
		{
			this._xmlreader.MoveToAttribute(i);
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x00221F18 File Offset: 0x00221318
		public override bool MoveToFirstAttribute()
		{
			return this._xmlreader.MoveToFirstAttribute();
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x00221F38 File Offset: 0x00221338
		public override bool MoveToNextAttribute()
		{
			return this._xmlreader.MoveToNextAttribute();
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x00221F58 File Offset: 0x00221358
		public override bool MoveToElement()
		{
			return this._xmlreader.MoveToElement();
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x00221F78 File Offset: 0x00221378
		public override bool ReadAttributeValue()
		{
			return this._xmlreader.ReadAttributeValue();
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x00221F98 File Offset: 0x00221398
		public override bool Read()
		{
			return this._xmlreader.Read();
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000E84 RID: 3716 RVA: 0x00221FB8 File Offset: 0x002213B8
		public override bool EOF
		{
			get
			{
				return this._xmlreader.EOF;
			}
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x00221FD8 File Offset: 0x002213D8
		public override void Close()
		{
			this._xmlreader.Close();
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000E86 RID: 3718 RVA: 0x00221FF8 File Offset: 0x002213F8
		public override ReadState ReadState
		{
			get
			{
				return this._xmlreader.ReadState;
			}
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x00222018 File Offset: 0x00221418
		public override void Skip()
		{
			this._xmlreader.Skip();
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000E88 RID: 3720 RVA: 0x00222038 File Offset: 0x00221438
		public override XmlNameTable NameTable
		{
			get
			{
				return this._xmlreader.NameTable;
			}
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x00222058 File Offset: 0x00221458
		public override string LookupNamespace(string prefix)
		{
			return this._xmlreader.LookupNamespace(prefix);
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000E8A RID: 3722 RVA: 0x00222078 File Offset: 0x00221478
		public override bool CanResolveEntity
		{
			get
			{
				return this._xmlreader.CanResolveEntity;
			}
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x00222098 File Offset: 0x00221498
		public override void ResolveEntity()
		{
			this._xmlreader.ResolveEntity();
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000E8C RID: 3724 RVA: 0x002220B8 File Offset: 0x002214B8
		public override bool CanReadBinaryContent
		{
			get
			{
				return this._xmlreader.CanReadBinaryContent;
			}
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x002220D8 File Offset: 0x002214D8
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			return this._xmlreader.ReadContentAsBase64(buffer, index, count);
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x002220F8 File Offset: 0x002214F8
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			return this._xmlreader.ReadElementContentAsBase64(buffer, index, count);
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x00222118 File Offset: 0x00221518
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			return this._xmlreader.ReadContentAsBinHex(buffer, index, count);
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x00222138 File Offset: 0x00221538
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			return this._xmlreader.ReadElementContentAsBinHex(buffer, index, count);
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000E91 RID: 3729 RVA: 0x00222158 File Offset: 0x00221558
		public override bool CanReadValueChunk
		{
			get
			{
				return this._xmlreader.CanReadValueChunk;
			}
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x00222178 File Offset: 0x00221578
		public override string ReadString()
		{
			return this._xmlreader.ReadString();
		}

		// Token: 0x04000A90 RID: 2704
		private XmlReader _xmlreader;
	}
}
