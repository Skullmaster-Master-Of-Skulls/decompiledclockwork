using System;

namespace Telerik.Web.UI
{
	// Token: 0x02000899 RID: 2201
	public class SpreadsheetToolCollection : SpreadsheetBaseCollection<SpreadsheetToolBase>
	{
		// Token: 0x060051D8 RID: 20952 RVA: 0x000FF363 File Offset: 0x000FD563
		public SpreadsheetToolCollection()
		{
		}

		// Token: 0x060051D9 RID: 20953 RVA: 0x000FF36B File Offset: 0x000FD56B
		public SpreadsheetToolCollection(ISpreadsheet owner)
			: base(owner)
		{
		}
	}
}
