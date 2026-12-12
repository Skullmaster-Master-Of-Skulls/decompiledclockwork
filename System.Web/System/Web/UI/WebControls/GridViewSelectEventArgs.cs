using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.GridView.SelectedIndexChanging" /> event.</summary>
	// Token: 0x02000425 RID: 1061
	public class GridViewSelectEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.GridViewSelectEventArgs" /> class.</summary>
		/// <param name="newSelectedIndex">The index of the new row to select in the <see cref="T:System.Web.UI.WebControls.GridView" /> control. </param>
		// Token: 0x060033AA RID: 13226 RVA: 0x000A8E14 File Offset: 0x000A7014
		public GridViewSelectEventArgs(int newSelectedIndex)
		{
			this._newSelectedIndex = newSelectedIndex;
		}

		/// <summary>Gets or sets the index of the new row to select in the <see cref="T:System.Web.UI.WebControls.GridView" /> control.</summary>
		/// <returns>The index of the new row to select in the <see cref="T:System.Web.UI.WebControls.GridView" /> control.</returns>
		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x060033AB RID: 13227 RVA: 0x000A8E23 File Offset: 0x000A7023
		// (set) Token: 0x060033AC RID: 13228 RVA: 0x000A8E2B File Offset: 0x000A702B
		public int NewSelectedIndex
		{
			get
			{
				return this._newSelectedIndex;
			}
			set
			{
				this._newSelectedIndex = value;
			}
		}

		// Token: 0x04002170 RID: 8560
		private int _newSelectedIndex;
	}
}
