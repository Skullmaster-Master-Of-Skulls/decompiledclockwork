using System;
using System.Collections;

namespace System.ComponentModel.Design.Data
{
	/// <summary>Represents a table in the data store.</summary>
	// Token: 0x02000201 RID: 513
	public abstract class DesignerDataTable : DesignerDataTableBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.Data.DesignerDataTable" /> class with the specified name.</summary>
		/// <param name="name">The name of the table.</param>
		// Token: 0x0600134B RID: 4939 RVA: 0x0006F3B8 File Offset: 0x0006D5B8
		protected DesignerDataTable(string name)
			: base(name)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.Data.DesignerDataTable" /> class with the specified name and owner.</summary>
		/// <param name="name">The name of the table.</param>
		/// <param name="owner">The owner of the table.</param>
		// Token: 0x0600134C RID: 4940 RVA: 0x0006F3C1 File Offset: 0x0006D5C1
		protected DesignerDataTable(string name, string owner)
			: base(name, owner)
		{
		}

		/// <summary>Gets a collection of relationships defined for a table.</summary>
		/// <returns>A collection of <see cref="T:System.ComponentModel.Design.Data.DesignerDataRelationship" /> objects.</returns>
		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x0600134D RID: 4941 RVA: 0x0006F3CB File Offset: 0x0006D5CB
		public ICollection Relationships
		{
			get
			{
				if (this._relationships == null)
				{
					this._relationships = this.CreateRelationships();
				}
				return this._relationships;
			}
		}

		/// <summary>When overridden in a derived class, returns a collection of relationship objects.</summary>
		/// <returns>A collection of <see cref="T:System.ComponentModel.Design.Data.DesignerDataRelationship" /> objects.</returns>
		// Token: 0x0600134E RID: 4942
		protected abstract ICollection CreateRelationships();

		// Token: 0x04000A71 RID: 2673
		private ICollection _relationships;
	}
}
