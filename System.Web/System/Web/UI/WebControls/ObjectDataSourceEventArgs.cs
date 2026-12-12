using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.ObjectDataSource.ObjectCreating" /> and <see cref="E:System.Web.UI.WebControls.ObjectDataSource.ObjectCreated" /> events of the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control.</summary>
	// Token: 0x02000487 RID: 1159
	public class ObjectDataSourceEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceEventArgs" /> class using the specified object.</summary>
		/// <param name="objectInstance">The business object with which the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> interacts to perform data operations.</param>
		// Token: 0x06003999 RID: 14745 RVA: 0x000BAA5F File Offset: 0x000B8C5F
		public ObjectDataSourceEventArgs(object objectInstance)
		{
			this._objectInstance = objectInstance;
		}

		/// <summary>Gets or sets an object that represents the business object with which the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> control performs data operations.</summary>
		/// <returns>The business object the <see cref="T:System.Web.UI.WebControls.ObjectDataSource" /> uses to perform data operations; otherwise, <see langword="null" />, if <see langword="null" /> is passed to the <see cref="T:System.Web.UI.WebControls.ObjectDataSourceEventArgs" />.</returns>
		// Token: 0x170010C8 RID: 4296
		// (get) Token: 0x0600399A RID: 14746 RVA: 0x000BAA6E File Offset: 0x000B8C6E
		// (set) Token: 0x0600399B RID: 14747 RVA: 0x000BAA76 File Offset: 0x000B8C76
		public object ObjectInstance
		{
			get
			{
				return this._objectInstance;
			}
			set
			{
				this._objectInstance = value;
			}
		}

		// Token: 0x040022B6 RID: 8886
		private object _objectInstance;
	}
}
