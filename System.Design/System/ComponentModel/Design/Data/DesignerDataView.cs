using System;

namespace System.ComponentModel.Design.Data
{
	/// <summary>Represents a data view in the data store.</summary>
	// Token: 0x02000203 RID: 515
	public abstract class DesignerDataView : DesignerDataTableBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.Data.DesignerDataView" /> class with the specified name.</summary>
		/// <param name="name">The name of the view.</param>
		// Token: 0x06001355 RID: 4949 RVA: 0x0006F3B8 File Offset: 0x0006D5B8
		protected DesignerDataView(string name)
			: base(name)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.Data.DesignerDataView" /> class with the specified name and owner.</summary>
		/// <param name="name">The name of the view.</param>
		/// <param name="owner">The data-store owner of the view.</param>
		// Token: 0x06001356 RID: 4950 RVA: 0x0006F3C1 File Offset: 0x0006D5C1
		protected DesignerDataView(string name, string owner)
			: base(name, owner)
		{
		}
	}
}
