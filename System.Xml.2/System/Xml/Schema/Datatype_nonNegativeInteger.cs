using System;

namespace System.Xml.Schema
{
	// Token: 0x02000236 RID: 566
	internal class Datatype_nonNegativeInteger : Datatype_integer
	{
		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x0600225D RID: 8797 RVA: 0x000B7912 File Offset: 0x000B5B12
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_nonNegativeInteger.numeric10FacetsChecker;
			}
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x0600225E RID: 8798 RVA: 0x000B7919 File Offset: 0x000B5B19
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.NonNegativeInteger;
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x0600225F RID: 8799 RVA: 0x000B791D File Offset: 0x000B5B1D
		internal override bool HasValueFacets
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000E92 RID: 3730
		private static readonly FacetsChecker numeric10FacetsChecker = new Numeric10FacetsChecker(0m, decimal.MaxValue);
	}
}
