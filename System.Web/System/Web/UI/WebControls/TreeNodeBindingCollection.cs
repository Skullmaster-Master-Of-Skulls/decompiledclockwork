using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a collection of <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> objects in the <see cref="T:System.Web.UI.WebControls.TreeView" /> control. This class cannot be inherited.</summary>
	// Token: 0x020004FB RID: 1275
	public sealed class TreeNodeBindingCollection : StateManagedCollection
	{
		// Token: 0x06003FE3 RID: 16355 RVA: 0x00095BEF File Offset: 0x00093DEF
		internal TreeNodeBindingCollection()
		{
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object at the specified index in the <see cref="T:System.Web.UI.WebControls.TreeNodeBindingCollection" /> object.</summary>
		/// <param name="i">The zero-based index of the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> to retrieve. </param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> at the specified index in the <see cref="T:System.Web.UI.WebControls.TreeNodeBindingCollection" />.</returns>
		// Token: 0x170012B2 RID: 4786
		public TreeNodeBinding this[int i]
		{
			get
			{
				return (TreeNodeBinding)((IList)this)[i];
			}
			set
			{
				((IList)this)[i] = value;
			}
		}

		/// <summary>Appends the specified <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object to the end of the <see cref="T:System.Web.UI.WebControls.TreeNodeBindingCollection" /> object.</summary>
		/// <param name="binding">The <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> to append. </param>
		/// <returns>The zero-based index of the location of the added <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> in the <see cref="T:System.Web.UI.WebControls.TreeNodeBindingCollection" />.</returns>
		// Token: 0x06003FE6 RID: 16358 RVA: 0x000A9915 File Offset: 0x000A7B15
		public int Add(TreeNodeBinding binding)
		{
			return ((IList)this).Add(binding);
		}

		/// <summary>Determines whether the specified <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object is in the collection.</summary>
		/// <param name="binding">The <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> to find.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> is in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003FE7 RID: 16359 RVA: 0x00095A94 File Offset: 0x00093C94
		public bool Contains(TreeNodeBinding binding)
		{
			return ((IList)this).Contains(binding);
		}

		/// <summary>Copies all the items from the <see cref="T:System.Web.UI.WebControls.TreeNodeBindingCollection" /> object to a compatible one-dimensional array of <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> objects, starting at the specified index in the target array.</summary>
		/// <param name="bindingArray">A zero-based array of <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> objects that receives the copied items from the <see cref="T:System.Web.UI.WebControls.TreeNodeBindingCollection" />.</param>
		/// <param name="index">The position in <paramref name="bindingArray" /> at which to start receiving the copied content.</param>
		// Token: 0x06003FE8 RID: 16360 RVA: 0x000B7855 File Offset: 0x000B5A55
		public void CopyTo(TreeNodeBinding[] bindingArray, int index)
		{
			base.CopyTo(bindingArray, index);
		}

		// Token: 0x06003FE9 RID: 16361 RVA: 0x000CE487 File Offset: 0x000CC687
		protected override object CreateKnownType(int index)
		{
			return new TreeNodeBinding();
		}

		// Token: 0x06003FEA RID: 16362 RVA: 0x000CE490 File Offset: 0x000CC690
		private void FindDefaultBinding()
		{
			this._defaultBinding = null;
			foreach (object obj in this)
			{
				TreeNodeBinding treeNodeBinding = (TreeNodeBinding)obj;
				if (treeNodeBinding.Depth == -1 && treeNodeBinding.DataMember.Length == 0)
				{
					this._defaultBinding = treeNodeBinding;
					break;
				}
			}
		}

		// Token: 0x06003FEB RID: 16363 RVA: 0x000CE504 File Offset: 0x000CC704
		internal TreeNodeBinding GetBinding(string dataMember, int depth)
		{
			TreeNodeBinding treeNodeBinding = null;
			int num = 0;
			if (dataMember != null && dataMember.Length == 0)
			{
				dataMember = null;
			}
			foreach (object obj in this)
			{
				TreeNodeBinding treeNodeBinding2 = (TreeNodeBinding)obj;
				if (treeNodeBinding2.Depth == depth)
				{
					if (string.Equals(treeNodeBinding2.DataMember, dataMember, StringComparison.CurrentCultureIgnoreCase))
					{
						return treeNodeBinding2;
					}
					if (num < 1 && treeNodeBinding2.DataMember.Length == 0)
					{
						treeNodeBinding = treeNodeBinding2;
						num = 1;
					}
				}
				else if (string.Equals(treeNodeBinding2.DataMember, dataMember, StringComparison.CurrentCultureIgnoreCase) && num < 2 && treeNodeBinding2.Depth == -1)
				{
					treeNodeBinding = treeNodeBinding2;
					num = 2;
				}
			}
			if (treeNodeBinding == null && this._defaultBinding != null)
			{
				if (this._defaultBinding.Depth != -1 || this._defaultBinding.DataMember.Length != 0)
				{
					this.FindDefaultBinding();
				}
				treeNodeBinding = this._defaultBinding;
			}
			return treeNodeBinding;
		}

		// Token: 0x06003FEC RID: 16364 RVA: 0x000CE5FC File Offset: 0x000CC7FC
		protected override Type[] GetKnownTypes()
		{
			return TreeNodeBindingCollection.knownTypes;
		}

		/// <summary>Determines the index of the specified <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object in the collection.</summary>
		/// <param name="binding">The <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> to locate.</param>
		/// <returns>The zero-based index of the first occurrence of <paramref name="binding" /> within the <see cref="T:System.Web.UI.WebControls.TreeNodeBindingCollection" />, if found; otherwise, -1.</returns>
		// Token: 0x06003FED RID: 16365 RVA: 0x00095B19 File Offset: 0x00093D19
		public int IndexOf(TreeNodeBinding binding)
		{
			return ((IList)this).IndexOf(binding);
		}

		/// <summary>Inserts the specified <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object into the <see cref="T:System.Web.UI.WebControls.TreeNodeBindingCollection" /> object at the specified index location.</summary>
		/// <param name="index">The zero-based index location at which to insert the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" />. </param>
		/// <param name="binding">The <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> to insert. </param>
		// Token: 0x06003FEE RID: 16366 RVA: 0x00095B22 File Offset: 0x00093D22
		public void Insert(int index, TreeNodeBinding binding)
		{
			((IList)this).Insert(index, binding);
		}

		// Token: 0x06003FEF RID: 16367 RVA: 0x000CE603 File Offset: 0x000CC803
		protected override void OnClear()
		{
			base.OnClear();
			this._defaultBinding = null;
		}

		// Token: 0x06003FF0 RID: 16368 RVA: 0x000CE612 File Offset: 0x000CC812
		protected override void OnRemoveComplete(int index, object value)
		{
			if (value == this._defaultBinding)
			{
				this.FindDefaultBinding();
			}
		}

		// Token: 0x06003FF1 RID: 16369 RVA: 0x000CE624 File Offset: 0x000CC824
		protected override void OnValidate(object value)
		{
			base.OnValidate(value);
			TreeNodeBinding treeNodeBinding = value as TreeNodeBinding;
			if (treeNodeBinding != null && treeNodeBinding.DataMember.Length == 0 && treeNodeBinding.Depth == -1)
			{
				this._defaultBinding = treeNodeBinding;
			}
		}

		/// <summary>Removes the specified <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object from the <see cref="T:System.Web.UI.WebControls.TreeNodeBindingCollection" /> object.</summary>
		/// <param name="binding">The <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> to remove. </param>
		// Token: 0x06003FF2 RID: 16370 RVA: 0x00095BD9 File Offset: 0x00093DD9
		public void Remove(TreeNodeBinding binding)
		{
			((IList)this).Remove(binding);
		}

		/// <summary>Removes the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> object at the specified index location from the <see cref="T:System.Web.UI.WebControls.TreeNodeBindingCollection" /> object.</summary>
		/// <param name="index">The zero-based index location of the <see cref="T:System.Web.UI.WebControls.TreeNodeBinding" /> to remove. </param>
		// Token: 0x06003FF3 RID: 16371 RVA: 0x00095BD0 File Offset: 0x00093DD0
		public void RemoveAt(int index)
		{
			((IList)this).RemoveAt(index);
		}

		// Token: 0x06003FF4 RID: 16372 RVA: 0x000CE65F File Offset: 0x000CC85F
		protected override void SetDirtyObject(object o)
		{
			if (o is TreeNodeBinding)
			{
				((TreeNodeBinding)o).SetDirty();
			}
		}

		// Token: 0x0400245F RID: 9311
		private static readonly Type[] knownTypes = new Type[] { typeof(TreeNodeBinding) };

		// Token: 0x04002460 RID: 9312
		private TreeNodeBinding _defaultBinding;
	}
}
