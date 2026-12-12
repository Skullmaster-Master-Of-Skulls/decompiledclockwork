using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.DataList.ItemCreated" /> and <see cref="E:System.Web.UI.WebControls.DataList.ItemDataBound" /> events of a <see cref="T:System.Web.UI.WebControls.DataList" /> control. This class cannot be inherited.</summary>
	// Token: 0x020003D0 RID: 976
	public class DataListItemEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DataListItemEventArgs" /> class.</summary>
		/// <param name="item">A <see cref="T:System.Web.UI.WebControls.DataListItem" /> object that represents an item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control. </param>
		// Token: 0x06002F2A RID: 12074 RVA: 0x0009A041 File Offset: 0x00098241
		public DataListItemEventArgs(DataListItem item)
		{
			this.item = item;
		}

		/// <summary>Gets the referenced item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control when the event is raised.</summary>
		/// <returns>The referenced item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control when the event is raised.</returns>
		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06002F2B RID: 12075 RVA: 0x0009A050 File Offset: 0x00098250
		public DataListItem Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x04002025 RID: 8229
		private DataListItem item;
	}
}
