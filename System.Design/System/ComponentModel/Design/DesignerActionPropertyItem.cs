using System;

namespace System.ComponentModel.Design
{
	/// <summary>Represents a panel item that is associated with a property in a class derived from <see cref="T:System.ComponentModel.Design.DesignerActionList" />. This class cannot be inherited.</summary>
	// Token: 0x020001A4 RID: 420
	public sealed class DesignerActionPropertyItem : DesignerActionItem
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerActionPropertyItem" /> class, with the specified property and category names, and display and description text.</summary>
		/// <param name="memberName">The case-sensitive name of the property associated with this panel item.</param>
		/// <param name="displayName">The panel text for this item.</param>
		/// <param name="category">The case-sensitive <see cref="T:System.String" /> used to group similar items on the panel.</param>
		/// <param name="description">Supplemental text for this item, used in ToolTips or the status bar.</param>
		// Token: 0x06000F8F RID: 3983 RVA: 0x00059156 File Offset: 0x00057356
		public DesignerActionPropertyItem(string memberName, string displayName, string category, string description)
			: base(displayName, category, description)
		{
			this.memberName = memberName;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerActionPropertyItem" /> class, with the specified property and display names.</summary>
		/// <param name="memberName">The case-sensitive name of the property associated with this panel item.</param>
		/// <param name="displayName">The panel text for this item.</param>
		// Token: 0x06000F90 RID: 3984 RVA: 0x00059169 File Offset: 0x00057369
		public DesignerActionPropertyItem(string memberName, string displayName)
			: this(memberName, displayName, null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerActionPropertyItem" /> class, with the specified property and category names, and display text.</summary>
		/// <param name="memberName">The case-sensitive name of the property associated with this panel item.</param>
		/// <param name="displayName">The panel text for this item.</param>
		/// <param name="category">The case-sensitive <see cref="T:System.String" /> used to group similar items on the panel.</param>
		// Token: 0x06000F91 RID: 3985 RVA: 0x00059175 File Offset: 0x00057375
		public DesignerActionPropertyItem(string memberName, string displayName, string category)
			: this(memberName, displayName, category, null)
		{
		}

		/// <summary>Gets the name of the property that this item is associated with.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the name of the associated property.</returns>
		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000F92 RID: 3986 RVA: 0x00059181 File Offset: 0x00057381
		public string MemberName
		{
			get
			{
				return this.memberName;
			}
		}

		/// <summary>Gets or sets a component that contributes its items to the current panel.</summary>
		/// <returns>The contributing component, which should have an associated designer that supplies <see cref="T:System.ComponentModel.Design.DesignerActionItem" /> objects.</returns>
		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000F93 RID: 3987 RVA: 0x00059189 File Offset: 0x00057389
		// (set) Token: 0x06000F94 RID: 3988 RVA: 0x00059191 File Offset: 0x00057391
		public IComponent RelatedComponent
		{
			get
			{
				return this.relatedComponent;
			}
			set
			{
				this.relatedComponent = value;
			}
		}

		// Token: 0x0400091E RID: 2334
		private string memberName;

		// Token: 0x0400091F RID: 2335
		private IComponent relatedComponent;
	}
}
