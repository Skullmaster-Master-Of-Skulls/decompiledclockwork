using System;
using Spire.Xls.Core.Spreadsheet;

namespace Spire.Xls
{
	/// <summary>
	/// Represents data validation for a worksheet range.
	/// </summary>
	// Token: 0x02000161 RID: 353
	public class Validation : XlsValidationWrapper
	{
		// Token: 0x06001004 RID: 4100 RVA: 0x000A1460 File Offset: 0x000A0460
		internal Validation(XlsRange A_0, XlsValidation A_1)
			: base(A_0, A_1)
		{
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x000A1478 File Offset: 0x000A0478
		internal Validation(XlsRange A_0, spr\u173D A_1)
			: base(A_0, null)
		{
		}

		/// <summary>
		/// Returns data type validation for a range
		/// </summary>
		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06001006 RID: 4102 RVA: 0x000A1490 File Offset: 0x000A0490
		// (set) Token: 0x06001007 RID: 4103 RVA: 0x000A14D8 File Offset: 0x000A04D8
		public new CellRange DataRange
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return (CellRange)base.DataRange;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				base.DataRange = value;
			}
		}
	}
}
