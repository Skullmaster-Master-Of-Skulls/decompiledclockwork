using System;

namespace System.Xml.Schema
{
	// Token: 0x02000231 RID: 561
	internal class Datatype_negativeInteger : Datatype_nonPositiveInteger
	{
		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06002238 RID: 8760 RVA: 0x000B75B1 File Offset: 0x000B57B1
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_negativeInteger.numeric10FacetsChecker;
			}
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06002239 RID: 8761 RVA: 0x000B75B8 File Offset: 0x000B57B8
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.NegativeInteger;
			}
		}

		// Token: 0x04000E85 RID: 3717
		private static readonly FacetsChecker numeric10FacetsChecker = new Numeric10FacetsChecker(decimal.MinValue, -1m);
	}
}
