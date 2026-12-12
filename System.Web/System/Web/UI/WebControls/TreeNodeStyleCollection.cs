using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a collection of <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> objects that is in a <see cref="T:System.Web.UI.WebControls.TreeView" /> control.</summary>
	// Token: 0x02000501 RID: 1281
	public sealed class TreeNodeStyleCollection : StateManagedCollection
	{
		// Token: 0x06004027 RID: 16423 RVA: 0x00095BEF File Offset: 0x00093DEF
		internal TreeNodeStyleCollection()
		{
		}

		// Token: 0x06004028 RID: 16424 RVA: 0x000CF4B4 File Offset: 0x000CD6B4
		protected override void OnInsert(int index, object value)
		{
			base.OnInsert(index, value);
			if (value is TreeNodeStyle)
			{
				TreeNodeStyle treeNodeStyle = (TreeNodeStyle)value;
				treeNodeStyle.Font.Underline = treeNodeStyle.Font.Underline;
				return;
			}
			throw new ArgumentException(SR.GetString("TreeNodeStyleCollection_InvalidArgument"), "value");
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> object at the specified index in the <see cref="T:System.Web.UI.WebControls.TreeNodeStyleCollection" /> object.</summary>
		/// <param name="i">The zero-based index of the <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> to retrieve. </param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> at the specified index in the <see cref="T:System.Web.UI.WebControls.TreeNodeStyleCollection" />.</returns>
		// Token: 0x170012C0 RID: 4800
		public TreeNodeStyle this[int i]
		{
			get
			{
				return (TreeNodeStyle)((IList)this)[i];
			}
			set
			{
				((IList)this)[i] = value;
			}
		}

		/// <summary>Appends the specified <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> object to the end of the <see cref="T:System.Web.UI.WebControls.TreeNodeStyleCollection" /> object.</summary>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> to append. </param>
		/// <returns>The position into which the new <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> was inserted.</returns>
		// Token: 0x0600402B RID: 16427 RVA: 0x000A9915 File Offset: 0x000A7B15
		public int Add(TreeNodeStyle style)
		{
			return ((IList)this).Add(style);
		}

		/// <summary>Determines whether the specified <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> object is in the collection.</summary>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> to find. </param>
		/// <returns>
		///     <see langword="true" />, if the specified <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> object is contained in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600402C RID: 16428 RVA: 0x00095A94 File Offset: 0x00093C94
		public bool Contains(TreeNodeStyle style)
		{
			return ((IList)this).Contains(style);
		}

		/// <summary>Copies all the items from the <see cref="T:System.Web.UI.WebControls.TreeNodeStyleCollection" /> object to a compatible one-dimensional array of <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> objects, starting at the specified index in the target array.</summary>
		/// <param name="styleArray">A zero-based array of <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> objects that receives the copied items from the <see cref="T:System.Web.UI.WebControls.TreeNodeStyleCollection" />.</param>
		/// <param name="index">The position in the target array at which to start receiving the copied content.</param>
		// Token: 0x0600402D RID: 16429 RVA: 0x000B7855 File Offset: 0x000B5A55
		public void CopyTo(TreeNodeStyle[] styleArray, int index)
		{
			base.CopyTo(styleArray, index);
		}

		/// <summary>Determines the index of the specified <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> object in the collection.</summary>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> to locate.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="style" /> within the <see cref="T:System.Web.UI.WebControls.TreeNodeStyleCollection" />, if found; otherwise, -1.</returns>
		// Token: 0x0600402E RID: 16430 RVA: 0x00095B19 File Offset: 0x00093D19
		public int IndexOf(TreeNodeStyle style)
		{
			return ((IList)this).IndexOf(style);
		}

		/// <summary>Inserts the specified <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> object into the <see cref="T:System.Web.UI.WebControls.TreeNodeStyleCollection" /> object at the specified index location.</summary>
		/// <param name="index">The zero-based index location at which to insert the <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" />. </param>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> to insert. </param>
		// Token: 0x0600402F RID: 16431 RVA: 0x00095B22 File Offset: 0x00093D22
		public void Insert(int index, TreeNodeStyle style)
		{
			((IList)this).Insert(index, style);
		}

		// Token: 0x06004030 RID: 16432 RVA: 0x000CF511 File Offset: 0x000CD711
		protected override object CreateKnownType(int index)
		{
			return new TreeNodeStyle();
		}

		// Token: 0x06004031 RID: 16433 RVA: 0x000CF518 File Offset: 0x000CD718
		protected override Type[] GetKnownTypes()
		{
			return TreeNodeStyleCollection.knownTypes;
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> object from the <see cref="T:System.Web.UI.WebControls.TreeNodeStyleCollection" /> object.</summary>
		/// <param name="style">The <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> to remove. </param>
		// Token: 0x06004032 RID: 16434 RVA: 0x00095BD9 File Offset: 0x00093DD9
		public void Remove(TreeNodeStyle style)
		{
			((IList)this).Remove(style);
		}

		/// <summary>Removes the <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> object at the specified index location from the <see cref="T:System.Web.UI.WebControls.TreeNodeStyleCollection" /> object.</summary>
		/// <param name="index">The zero-based index location of the <see cref="T:System.Web.UI.WebControls.TreeNodeStyle" /> to remove. </param>
		// Token: 0x06004033 RID: 16435 RVA: 0x00095BD0 File Offset: 0x00093DD0
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		// Token: 0x06004034 RID: 16436 RVA: 0x000CF51F File Offset: 0x000CD71F
		protected override void SetDirtyObject(object o)
		{
			if (o is TreeNodeStyle)
			{
				((TreeNodeStyle)o).SetDirty();
			}
		}

		// Token: 0x04002473 RID: 9331
		private static readonly Type[] knownTypes = new Type[] { typeof(TreeNodeStyle) };
	}
}
