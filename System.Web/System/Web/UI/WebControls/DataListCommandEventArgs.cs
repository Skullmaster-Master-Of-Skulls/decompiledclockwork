using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.DataList.CancelCommand" />, <see cref="E:System.Web.UI.WebControls.DataList.DeleteCommand" />, <see cref="E:System.Web.UI.WebControls.DataList.EditCommand" />, <see cref="E:System.Web.UI.WebControls.DataList.ItemCommand" />, and <see cref="E:System.Web.UI.WebControls.DataList.UpdateCommand" /> events of the <see cref="T:System.Web.UI.WebControls.DataList" /> control. This class cannot be inherited.</summary>
	// Token: 0x020003CC RID: 972
	public class DataListCommandEventArgs : CommandEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DataListCommandEventArgs" /> class.</summary>
		/// <param name="item">The selected item from the <see cref="T:System.Web.UI.WebControls.DataList" />. </param>
		/// <param name="commandSource">The source of the command. </param>
		/// <param name="originalArgs">A <see cref="T:System.Web.UI.WebControls.CommandEventArgs" /> that contains the original event data. </param>
		// Token: 0x06002F0D RID: 12045 RVA: 0x00099DF9 File Offset: 0x00097FF9
		public DataListCommandEventArgs(DataListItem item, object commandSource, CommandEventArgs originalArgs)
			: base(originalArgs)
		{
			this.item = item;
			this.commandSource = commandSource;
		}

		/// <summary>Gets the item containing the command source in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DataListItem" /> object that represents the selected item in the <see cref="T:System.Web.UI.WebControls.DataList" /> control.</returns>
		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06002F0E RID: 12046 RVA: 0x00099E10 File Offset: 0x00098010
		public DataListItem Item
		{
			get
			{
				return this.item;
			}
		}

		/// <summary>Gets the source of the command.</summary>
		/// <returns>The source of the command.</returns>
		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06002F0F RID: 12047 RVA: 0x00099E18 File Offset: 0x00098018
		public object CommandSource
		{
			get
			{
				return this.commandSource;
			}
		}

		// Token: 0x0400201F RID: 8223
		private DataListItem item;

		// Token: 0x04002020 RID: 8224
		private object commandSource;
	}
}
