using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.GridView.RowEditing" /> event.</summary>
	// Token: 0x0200041D RID: 1053
	public class GridViewEditEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.GridViewEditEventArgs" /> class.</summary>
		/// <param name="newEditIndex">The index of the row to edit. </param>
		// Token: 0x06003380 RID: 13184 RVA: 0x000A8C8E File Offset: 0x000A6E8E
		public GridViewEditEventArgs(int newEditIndex)
		{
			this._newEditIndex = newEditIndex;
		}

		/// <summary>Gets or sets the index of the row being edited.</summary>
		/// <returns>The index of the row being edited.</returns>
		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x06003381 RID: 13185 RVA: 0x000A8C9D File Offset: 0x000A6E9D
		// (set) Token: 0x06003382 RID: 13186 RVA: 0x000A8CA5 File Offset: 0x000A6EA5
		public int NewEditIndex
		{
			get
			{
				return this._newEditIndex;
			}
			set
			{
				this._newEditIndex = value;
			}
		}

		// Token: 0x04002167 RID: 8551
		private int _newEditIndex;
	}
}
