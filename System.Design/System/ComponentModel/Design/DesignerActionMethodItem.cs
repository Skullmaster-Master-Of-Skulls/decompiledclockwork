using System;
using System.Design;
using System.Reflection;

namespace System.ComponentModel.Design
{
	/// <summary>Represents a smart tag panel item that is associated with a method in a class derived from <see cref="T:System.ComponentModel.Design.DesignerActionList" />.</summary>
	// Token: 0x020001A2 RID: 418
	public class DesignerActionMethodItem : DesignerActionItem
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerActionMethodItem" /> class, with the specified method and category names, display and description text, and a flag that indicates whether the item should appear in other user interface contexts.</summary>
		/// <param name="actionList">The <see cref="T:System.ComponentModel.Design.DesignerActionList" /> that contains the method this item is associated with.</param>
		/// <param name="memberName">The case-sensitive name of the method in the class derived from <see cref="T:System.ComponentModel.Design.DesignerActionList" /> to invoke through the panel item.</param>
		/// <param name="displayName">The panel text for this item.</param>
		/// <param name="category">The case-sensitive <see cref="T:System.String" /> used to group similar items on the panel.</param>
		/// <param name="description">Supplemental text for this item, used in ToolTips or the status bar.</param>
		/// <param name="includeAsDesignerVerb">A flag that specifies whether to also treat the associated method as a designer verb for the associated component.</param>
		// Token: 0x06000F54 RID: 3924 RVA: 0x00057A99 File Offset: 0x00055C99
		public DesignerActionMethodItem(DesignerActionList actionList, string memberName, string displayName, string category, string description, bool includeAsDesignerVerb)
			: base(displayName, category, description)
		{
			this.actionList = actionList;
			this.memberName = memberName;
			this.includeAsDesignerVerb = includeAsDesignerVerb;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerActionMethodItem" /> class, with the specified method and display names.</summary>
		/// <param name="actionList">The <see cref="T:System.ComponentModel.Design.DesignerActionList" /> that contains the method this item is associated with.</param>
		/// <param name="memberName">The case-sensitive name of the method in the class derived from <see cref="T:System.ComponentModel.Design.DesignerActionList" /> to invoke through the panel item.</param>
		/// <param name="displayName">The panel text for this item.</param>
		// Token: 0x06000F55 RID: 3925 RVA: 0x00057ABC File Offset: 0x00055CBC
		public DesignerActionMethodItem(DesignerActionList actionList, string memberName, string displayName)
			: this(actionList, memberName, displayName, null, null, false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerActionMethodItem" /> class, with the specified method and display names, and a flag that indicates whether the item should appear in other user interface contexts.</summary>
		/// <param name="actionList">The <see cref="T:System.ComponentModel.Design.DesignerActionList" /> that contains the method this item is associated with.</param>
		/// <param name="memberName">The case-sensitive name of the method in the class derived from <see cref="T:System.ComponentModel.Design.DesignerActionList" /> to invoke through the panel item.</param>
		/// <param name="displayName">The panel text for this item.</param>
		/// <param name="includeAsDesignerVerb">A flag that specifies whether to also treat the associated method as a designer verb.</param>
		// Token: 0x06000F56 RID: 3926 RVA: 0x00057ACA File Offset: 0x00055CCA
		public DesignerActionMethodItem(DesignerActionList actionList, string memberName, string displayName, bool includeAsDesignerVerb)
			: this(actionList, memberName, displayName, null, null, includeAsDesignerVerb)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerActionMethodItem" /> class, with the specified method, display, and category names.</summary>
		/// <param name="actionList">The <see cref="T:System.ComponentModel.Design.DesignerActionList" /> that contains the method this item is associated with.</param>
		/// <param name="memberName">The case-sensitive name of the method in the class derived from <see cref="T:System.ComponentModel.Design.DesignerActionList" /> to invoke through the panel item.</param>
		/// <param name="displayName">The panel text for this item.</param>
		/// <param name="category">The case-sensitive <see cref="T:System.String" /> used to group similar items on the panel.</param>
		// Token: 0x06000F57 RID: 3927 RVA: 0x00057AD9 File Offset: 0x00055CD9
		public DesignerActionMethodItem(DesignerActionList actionList, string memberName, string displayName, string category)
			: this(actionList, memberName, displayName, category, null, false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerActionMethodItem" /> class, with the specified method, display, and category names, and a flag that indicates whether the item should appear in other user interface contexts.</summary>
		/// <param name="actionList">The <see cref="T:System.ComponentModel.Design.DesignerActionList" /> that contains the method this item is associated with.</param>
		/// <param name="memberName">The case-sensitive name of the method in the class derived from <see cref="T:System.ComponentModel.Design.DesignerActionList" /> to invoke through the panel item.</param>
		/// <param name="displayName">The panel text for this item.</param>
		/// <param name="category">The case-sensitive <see cref="T:System.String" /> used to group similar items on the panel.</param>
		/// <param name="includeAsDesignerVerb">A flag that specifies whether to also treat the associated method as a designer verb for the associated component.</param>
		// Token: 0x06000F58 RID: 3928 RVA: 0x00057AE8 File Offset: 0x00055CE8
		public DesignerActionMethodItem(DesignerActionList actionList, string memberName, string displayName, string category, bool includeAsDesignerVerb)
			: this(actionList, memberName, displayName, category, null, includeAsDesignerVerb)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.DesignerActionMethodItem" /> class, with the specified method and category names, and display and description text.</summary>
		/// <param name="actionList">The <see cref="T:System.ComponentModel.Design.DesignerActionList" /> that contains the method this item is associated with.</param>
		/// <param name="memberName">The case-sensitive name of the method in the class derived from <see cref="T:System.ComponentModel.Design.DesignerActionList" /> to invoke through the panel item.</param>
		/// <param name="displayName">The panel text for this item.</param>
		/// <param name="category">The case-sensitive <see cref="T:System.String" /> used to group similar items on the panel.</param>
		/// <param name="description">Supplemental text for this item, used in ToolTips or the status bar.</param>
		// Token: 0x06000F59 RID: 3929 RVA: 0x00057AF8 File Offset: 0x00055CF8
		public DesignerActionMethodItem(DesignerActionList actionList, string memberName, string displayName, string category, string description)
			: this(actionList, memberName, displayName, category, description, false)
		{
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x00057B08 File Offset: 0x00055D08
		internal DesignerActionMethodItem()
		{
		}

		/// <summary>Gets the name of the method that this <see cref="T:System.ComponentModel.Design.DesignerActionMethodItem" /> is associated with.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the name of the associated method.</returns>
		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000F5B RID: 3931 RVA: 0x00057B10 File Offset: 0x00055D10
		public virtual string MemberName
		{
			get
			{
				return this.memberName;
			}
		}

		/// <summary>Gets or sets a component that contributes its <see cref="T:System.ComponentModel.Design.DesignerActionMethodItem" /> objects to the current panel.</summary>
		/// <returns>The contributing component, which should have an associated designer that supplies items.</returns>
		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000F5C RID: 3932 RVA: 0x00057B18 File Offset: 0x00055D18
		// (set) Token: 0x06000F5D RID: 3933 RVA: 0x00057B20 File Offset: 0x00055D20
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

		/// <summary>Gets a value that indicates the <see cref="T:System.ComponentModel.Design.DesignerActionMethodItem" /> should appear in other user interface contexts.</summary>
		/// <returns>
		///   <see langword="true" /> if the item is to be used in shortcut menus; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000F5E RID: 3934 RVA: 0x00057B29 File Offset: 0x00055D29
		public virtual bool IncludeAsDesignerVerb
		{
			get
			{
				return this.includeAsDesignerVerb;
			}
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x00057B31 File Offset: 0x00055D31
		internal void Invoke(object sender, EventArgs args)
		{
			this.Invoke();
		}

		/// <summary>Programmatically executes the method associated with the <see cref="T:System.ComponentModel.Design.DesignerActionMethodItem" />.</summary>
		/// <exception cref="T:System.InvalidOperationException">The method, named in <see cref="P:System.ComponentModel.Design.DesignerActionMethodItem.MemberName" /> cannot be found.</exception>
		// Token: 0x06000F60 RID: 3936 RVA: 0x00057B3C File Offset: 0x00055D3C
		public virtual void Invoke()
		{
			if (this.methodInfo == null)
			{
				this.methodInfo = this.actionList.GetType().GetMethod(this.memberName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			if (this.methodInfo != null)
			{
				this.methodInfo.Invoke(this.actionList, null);
				return;
			}
			throw new InvalidOperationException(SR.GetString("DesignerActionPanel_CouldNotFindMethod", new object[] { this.MemberName }));
		}

		// Token: 0x040008F1 RID: 2289
		private string memberName;

		// Token: 0x040008F2 RID: 2290
		private bool includeAsDesignerVerb;

		// Token: 0x040008F3 RID: 2291
		private DesignerActionList actionList;

		// Token: 0x040008F4 RID: 2292
		private MethodInfo methodInfo;

		// Token: 0x040008F5 RID: 2293
		private IComponent relatedComponent;
	}
}
