using System;

namespace System.Xml.Schema
{
	// Token: 0x02000234 RID: 564
	internal class Datatype_short : Datatype_int
	{
		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x0600224D RID: 8781 RVA: 0x000B7788 File Offset: 0x000B5988
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_short.numeric10FacetsChecker;
			}
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x0600224E RID: 8782 RVA: 0x000B778F File Offset: 0x000B598F
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Short;
			}
		}

		// Token: 0x0600224F RID: 8783 RVA: 0x000B7794 File Offset: 0x000B5994
		internal override int Compare(object value1, object value2)
		{
			return ((short)value1).CompareTo(value2);
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06002250 RID: 8784 RVA: 0x000B77B0 File Offset: 0x000B59B0
		public override Type ValueType
		{
			get
			{
				return Datatype_short.atomicValueType;
			}
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06002251 RID: 8785 RVA: 0x000B77B7 File Offset: 0x000B59B7
		internal override Type ListValueType
		{
			get
			{
				return Datatype_short.listValueType;
			}
		}

		// Token: 0x06002252 RID: 8786 RVA: 0x000B77C0 File Offset: 0x000B59C0
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_short.numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				short num;
				ex = XmlConvert.TryToInt16(s, out num);
				if (ex == null)
				{
					ex = Datatype_short.numeric10FacetsChecker.CheckValueFacets(num, this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x04000E8C RID: 3724
		private static readonly Type atomicValueType = typeof(short);

		// Token: 0x04000E8D RID: 3725
		private static readonly Type listValueType = typeof(short[]);

		// Token: 0x04000E8E RID: 3726
		private static readonly FacetsChecker numeric10FacetsChecker = new Numeric10FacetsChecker(-32768m, 32767m);
	}
}
