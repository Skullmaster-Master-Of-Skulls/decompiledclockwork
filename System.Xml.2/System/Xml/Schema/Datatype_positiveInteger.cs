using System;

namespace System.Xml.Schema
{
	// Token: 0x0200023B RID: 571
	internal class Datatype_positiveInteger : Datatype_nonNegativeInteger
	{
		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06002282 RID: 8834 RVA: 0x000B7C4F File Offset: 0x000B5E4F
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_positiveInteger.numeric10FacetsChecker;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06002283 RID: 8835 RVA: 0x000B7C56 File Offset: 0x000B5E56
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.PositiveInteger;
			}
		}

		// Token: 0x04000E9F RID: 3743
		private static readonly FacetsChecker numeric10FacetsChecker = new Numeric10FacetsChecker(1m, decimal.MaxValue);
	}
}
