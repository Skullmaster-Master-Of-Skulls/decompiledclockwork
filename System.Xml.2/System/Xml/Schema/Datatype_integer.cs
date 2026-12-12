using System;

namespace System.Xml.Schema
{
	// Token: 0x0200022F RID: 559
	internal class Datatype_integer : Datatype_decimal
	{
		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06002230 RID: 8752 RVA: 0x000B7527 File Offset: 0x000B5727
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Integer;
			}
		}

		// Token: 0x06002231 RID: 8753 RVA: 0x000B752C File Offset: 0x000B572C
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = this.FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				decimal num;
				ex = XmlConvert.TryToInteger(s, out num);
				if (ex == null)
				{
					ex = this.FacetsChecker.CheckValueFacets(num, this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}
	}
}
