using System;
using System.Collections;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents the base class of all column editors in <see cref="T:Telerik.Web.UI.RadTreeList" />.
	/// </summary>
	// Token: 0x0200095A RID: 2394
	public abstract class TreeListColumnEditor : ITreeListColumnEditor
	{
		// Token: 0x06005B21 RID: 23329 RVA: 0x001154BB File Offset: 0x001136BB
		public TreeListColumnEditor(TreeListEditableColumn column)
		{
			this.Column = column;
		}

		/// <summary>
		/// Gets the column for which the column editor is created.
		/// </summary>
		// Token: 0x17001E12 RID: 7698
		// (get) Token: 0x06005B22 RID: 23330 RVA: 0x001154CA File Offset: 0x001136CA
		// (set) Token: 0x06005B23 RID: 23331 RVA: 0x001154D2 File Offset: 0x001136D2
		public TreeListEditableColumn Column { get; private set; }

		// Token: 0x06005B24 RID: 23332 RVA: 0x001154DB File Offset: 0x001136DB
		protected virtual string GenerateControlID()
		{
			return this.Column.UniqueName + "Editor";
		}

		/// <summary>
		/// Returns the first value from an object implementing IEnumerable, passed as argument. 
		/// If the collection is empty, returns null.
		/// </summary>
		/// <param name="enumerable">An instance of a class that implements IEnumerable.</param>
		/// <returns>The first value form the enumerable collection.</returns>
		// Token: 0x06005B25 RID: 23333 RVA: 0x001154F4 File Offset: 0x001136F4
		public static object GetFirstValueFromEnumerable(IEnumerable enumerable)
		{
			if (enumerable != null)
			{
				IEnumerator enumerator = enumerable.GetEnumerator();
				if (enumerator.MoveNext())
				{
					return enumerator.Current;
				}
			}
			return null;
		}

		/// <summary>
		/// Get the first value from the values of the current <see cref="T:Telerik.Web.UI.TreeListColumnEditor" />.
		/// This method returns the first item from <see cref="M:Telerik.Web.UI.ITreeListColumnEditor.GetValues" />, if any.
		/// </summary>
		// Token: 0x06005B26 RID: 23334 RVA: 0x0011551B File Offset: 0x0011371B
		public virtual object GetFirstValue()
		{
			return TreeListColumnEditor.GetFirstValueFromEnumerable(this.GetValues());
		}

		/// <summary>
		/// Initializes the column editor for the TreeListColumn.
		/// </summary>
		/// <param name="editItem">The <see cref="T:Telerik.Web.UI.TreeListEditableItem" /> which will hold the edit control.</param>
		/// <param name="container">The container control to which the editor will be added.</param>
		// Token: 0x06005B27 RID: 23335
		public abstract void Initialize(TreeListEditableItem editItem, Control container);

		/// <summary>
		/// Sets the edit values in the column editor.
		/// </summary>
		/// <param name="values">A collection of the values which will be used to populate the editor control.</param>
		// Token: 0x06005B28 RID: 23336
		public abstract void SetValues(IEnumerable values);

		/// <summary>
		/// Returns a collection of the values in the editor control.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06005B29 RID: 23337
		public abstract IEnumerable GetValues();
	}
}
