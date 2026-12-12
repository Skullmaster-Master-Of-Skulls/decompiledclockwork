using System;
using System.Collections;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;

namespace Spire.Xls
{
	/// <summary>
	/// Represents a hyperlink.
	/// </summary>
	// Token: 0x02000167 RID: 359
	public class HyperLink : XlsHyperLink
	{
		// Token: 0x0600111D RID: 4381 RVA: 0x000A8B9C File Offset: 0x000A7B9C
		internal HyperLink(spr\u2158 A_0, object A_1)
			: base(A_0, A_1)
		{
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x000A8BB4 File Offset: 0x000A7BB4
		internal HyperLink(spr\u2158 A_0, object A_1, IXLSRange A_2)
			: base(A_0, A_1, A_2)
		{
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x000A8BCC File Offset: 0x000A7BCC
		internal HyperLink(spr\u2158 A_0, object A_1, IList A_2, ref int A_3)
			: base(A_0, A_1, A_2, ref A_3)
		{
		}

		/// <summary>
		/// Returns a Range object that represents the range the specified hyperlink is attached to.
		/// </summary>
		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06001120 RID: 4384 RVA: 0x000A8BE4 File Offset: 0x000A7BE4
		// (set) Token: 0x06001121 RID: 4385 RVA: 0x000A8C2C File Offset: 0x000A7C2C
		public new CellRange Range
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
				return base.Range as CellRange;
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
				base.Range = value;
			}
		}
	}
}
