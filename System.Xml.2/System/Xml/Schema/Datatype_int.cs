using System;

namespace System.Xml.Schema
{
	// Token: 0x02000233 RID: 563
	internal class Datatype_int : Datatype_long
	{
		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06002245 RID: 8773 RVA: 0x000B76C1 File Offset: 0x000B58C1
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_int.numeric10FacetsChecker;
			}
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06002246 RID: 8774 RVA: 0x000B76C8 File Offset: 0x000B58C8
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Int;
			}
		}

		// Token: 0x06002247 RID: 8775 RVA: 0x000B76CC File Offset: 0x000B58CC
		internal override int Compare(object value1, object value2)
		{
			return ((int)value1).CompareTo(value2);
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06002248 RID: 8776 RVA: 0x000B76E8 File Offset: 0x000B58E8
		public override Type ValueType
		{
			get
			{
				return Datatype_int.atomicValueType;
			}
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06002249 RID: 8777 RVA: 0x000B76EF File Offset: 0x000B58EF
		internal override Type ListValueType
		{
			get
			{
				return Datatype_int.listValueType;
			}
		}

		// Token: 0x0600224A RID: 8778 RVA: 0x000B76F8 File Offset: 0x000B58F8
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_int.numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				int num;
				ex = XmlConvert.TryToInt32(s, out num);
				if (ex == null)
				{
					ex = Datatype_int.numeric10FacetsChecker.CheckValueFacets(num, this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x04000E89 RID: 3721
		private static readonly Type atomicValueType = typeof(int);

		// Token: 0x04000E8A RID: 3722
		private static readonly Type listValueType = typeof(int[]);

		// Token: 0x04000E8B RID: 3723
		private static readonly FacetsChecker numeric10FacetsChecker = new Numeric10FacetsChecker(-2147483648m, 2147483647m);
	}
}
