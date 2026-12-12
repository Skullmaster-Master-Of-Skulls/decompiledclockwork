using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.BulletedList.Click" /> event of a <see cref="T:System.Web.UI.WebControls.BulletedList" /> control.</summary>
	// Token: 0x02000382 RID: 898
	public class BulletedListEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.BulletedListEventArgs" /> class.</summary>
		/// <param name="index">The zero-based index of the list item in a <see cref="T:System.Web.UI.WebControls.BulletedList" /> that raised the event. </param>
		// Token: 0x060029E7 RID: 10727 RVA: 0x0008798D File Offset: 0x00085B8D
		public BulletedListEventArgs(int index)
		{
			this._index = index;
		}

		/// <summary>Gets the index of the list item in a <see cref="T:System.Web.UI.WebControls.BulletedList" /> control that raised the event.</summary>
		/// <returns>The index of the list item in a <see cref="T:System.Web.UI.WebControls.BulletedList" /> control that raised the event.</returns>
		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x060029E8 RID: 10728 RVA: 0x0008799C File Offset: 0x00085B9C
		public int Index
		{
			get
			{
				return this._index;
			}
		}

		// Token: 0x04001E7F RID: 7807
		private int _index;
	}
}
