using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Class representing the combined semantic meaning of any select or expand clauses in the uri.
	/// </summary>
	// Token: 0x02000077 RID: 119
	public sealed class SelectExpandClause
	{
		/// <summary>
		/// Constructs a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.SelectExpandClause" /> from the given parameters.
		/// </summary>
		/// <param name="selectedItems">The selected properties and operations. This list should include any expanded navigation properties.</param>
		/// <param name="allSelected">Flag indicating if all items have been selected at this level.</param>
		// Token: 0x060002C8 RID: 712 RVA: 0x0000A8EE File Offset: 0x00008AEE
		public SelectExpandClause(ICollection<SelectItem> selectedItems, bool allSelected)
		{
			this.usedInternalLegacyConsturctor = false;
			this.selectedItems = selectedItems;
			this.allSelected = new bool?(allSelected);
		}

		/// <summary>
		/// Constructs a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.SelectExpandClause" /> from the given parameters.
		/// </summary>
		/// <param name="selection">The <see cref="P:Microsoft.Data.OData.Query.SemanticAst.SelectExpandClause.Selection" /> object that describes what properties and functions should be selected from the associated <see cref="T:Microsoft.Data.Edm.IEdmEntityType" />.</param>
		/// <param name="expansion">Mapping that contains the set of navigation properties for the associated entity that should be expanded, and respective details about the expansions. </param>
		// Token: 0x060002C9 RID: 713 RVA: 0x0000A910 File Offset: 0x00008B10
		internal SelectExpandClause(Selection selection, Expansion expansion)
		{
			this.usedInternalLegacyConsturctor = true;
			this.selection = selection;
			this.expansion = expansion ?? new Expansion(new List<ExpandedNavigationSelectItem>());
			this.selectedItems = null;
			this.allSelected = null;
		}

		/// <summary>
		/// Gets the selected properties and operations.
		/// </summary>
		/// <remarks>This list includes expanded navigations properties, which may have additional nested selections and expansions.</remarks>
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060002CA RID: 714 RVA: 0x0000A94E File Offset: 0x00008B4E
		public IEnumerable<SelectItem> SelectedItems
		{
			get
			{
				return this.selectedItems;
			}
		}

		/// <summary>
		/// Gets a flag indicating that everything at this level has been selected. 
		/// </summary>
		/// <remarks>
		/// If true, then all structural properties, bound actions and functions, and all navigations in the SelectedItems list have been selected.
		/// </remarks>
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060002CB RID: 715 RVA: 0x0000A956 File Offset: 0x00008B56
		public bool AllSelected
		{
			get
			{
				if (this.usedInternalLegacyConsturctor)
				{
					return this.Selection is AllSelection;
				}
				return this.allSelected.Value;
			}
		}

		/// <summary>
		/// Gets the <see cref="P:Microsoft.Data.OData.Query.SemanticAst.SelectExpandClause.Selection" /> object that describes what properties and functions should be selected from the associated <see cref="T:Microsoft.Data.Edm.IEdmEntityType" />.
		///
		/// TODO : Note that this is a legacy internal concept. 
		/// At the last minute we changed the public API but chose not to change how the implementation work to manage risk.
		/// We should clean this up and remove this property.
		/// </summary>
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060002CC RID: 716 RVA: 0x0000A97A File Offset: 0x00008B7A
		internal Selection Selection
		{
			get
			{
				return this.selection;
			}
		}

		/// <summary>
		/// Mapping that contains the set of navigation properties for the associated entity that should be expanded, and respective details about the expansions. 
		///
		/// TODO : Note that this is a legacy internal concept. 
		/// At the last minute we changed the public API but chose not to change how the implementation work to manage risk.
		/// We should clean this up and remove this property.
		/// </summary>
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060002CD RID: 717 RVA: 0x0000A982 File Offset: 0x00008B82
		internal Expansion Expansion
		{
			get
			{
				return this.expansion;
			}
		}

		/// <summary>
		/// Add a selection item to the current selection.
		/// </summary>
		/// <param name="itemToAdd">the new selection item to add</param>
		// Token: 0x060002CE RID: 718 RVA: 0x0000A998 File Offset: 0x00008B98
		internal void AddSelectItem(SelectItem itemToAdd)
		{
			ExceptionUtils.CheckArgumentNotNull<SelectItem>(itemToAdd, "itemToAdd");
			if (this.selection is AllSelection)
			{
				return;
			}
			if (this.selection is ExpansionsOnly || this.selection is UnknownSelection)
			{
				this.selection = new PartialSelection(new List<SelectItem> { itemToAdd });
				return;
			}
			List<SelectItem> list = ((PartialSelection)this.selection).SelectedItems.ToList<SelectItem>();
			if (itemToAdd is WildcardSelectItem)
			{
				IEnumerable<SelectItem> enumerable = list.Where<SelectItem>(new Func<SelectItem, bool>(UriUtils.IsStructuralOrNavigationPropertySelectionItem)).ToArray<SelectItem>();
				using (IEnumerator<SelectItem> enumerator = enumerable.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SelectItem selectItem = enumerator.Current;
						list.Remove(selectItem);
					}
					goto IL_00E2;
				}
			}
			if (UriUtils.IsStructuralOrNavigationPropertySelectionItem(itemToAdd))
			{
				if (list.Any<SelectItem>((SelectItem item) => item is WildcardSelectItem))
				{
					return;
				}
			}
			IL_00E2:
			list.Add(itemToAdd);
			this.selection = new PartialSelection(list);
		}

		/// <summary>
		/// Switch to an AllSelection at this level and recursively at all levels below this one.
		/// This is non-reversable because once everything is selected, selecting a specific property or other item is redundant.
		/// </summary>
		// Token: 0x060002CF RID: 719 RVA: 0x0000AAAC File Offset: 0x00008CAC
		internal void SetAllSelectionRecursively()
		{
			this.selection = AllSelection.Instance;
			foreach (ExpandedNavigationSelectItem expandedNavigationSelectItem in this.expansion.ExpandItems)
			{
				expandedNavigationSelectItem.SelectAndExpand.SetAllSelectionRecursively();
			}
		}

		/// <summary>
		/// Initializes the selection for this clause as ExpansionsOnly if it is not already partial.
		/// </summary>
		// Token: 0x060002D0 RID: 720 RVA: 0x0000AB10 File Offset: 0x00008D10
		internal void InitializeEmptySelection()
		{
			if (this.selection is UnknownSelection)
			{
				this.selection = ExpansionsOnly.Instance;
			}
		}

		/// <summary>
		/// Computes the list of SelectItems that will be publically availible to consumers.
		/// </summary>
		// Token: 0x060002D1 RID: 721 RVA: 0x0000AB2C File Offset: 0x00008D2C
		internal void ComputeFinalSelectedItems()
		{
			if (this.selectedItems != null)
			{
				throw new InvalidOperationException("This should only be called once at the end of processing.");
			}
			this.selectedItems = new List<SelectItem>();
			PartialSelection partialSelection = this.Selection as PartialSelection;
			if (partialSelection != null)
			{
				foreach (SelectItem selectItem in partialSelection.SelectedItems)
				{
					this.selectedItems.Add(selectItem);
				}
			}
			foreach (ExpandedNavigationSelectItem expandedNavigationSelectItem in this.Expansion.ExpandItems)
			{
				if (expandedNavigationSelectItem.SelectAndExpand != null)
				{
					expandedNavigationSelectItem.SelectAndExpand.ComputeFinalSelectedItems();
				}
				this.selectedItems.Add(expandedNavigationSelectItem);
			}
		}

		/// <summary>
		/// Mapping that contains the set of navigation properties for the associated entity that should be expanded, and respective details about the expansions. 
		/// </summary>
		// Token: 0x040000C1 RID: 193
		private readonly Expansion expansion;

		/// <summary>
		/// Internal flag indicating that this clause was built using the legacy Selection and Expansion classes. In this case, we must 
		/// call ComputeFinalSelectedItems() before handing out the object publically.
		/// </summary>
		// Token: 0x040000C2 RID: 194
		private readonly bool usedInternalLegacyConsturctor;

		/// <summary>
		/// The <see cref="P:Microsoft.Data.OData.Query.SemanticAst.SelectExpandClause.Selection" /> object that describes what properties and functions should be selected from the associated <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> at this level.
		/// </summary>
		// Token: 0x040000C3 RID: 195
		private Selection selection;

		/// <summary>
		/// The selected properties and operations.
		/// </summary>
		/// <remarks>This list includes expanded navigations properties, which may have additional nested selections and expansions.</remarks>
		// Token: 0x040000C4 RID: 196
		private ICollection<SelectItem> selectedItems;

		/// <summary>
		/// Gets a flag indicating that everything at this level has been selected. 
		/// </summary>
		/// <remarks>
		/// If true, then all structural properties, bound actions and functions, and all navigations in the SelectedItems list have been selected.
		/// </remarks>
		// Token: 0x040000C5 RID: 197
		private bool? allSelected;
	}
}
