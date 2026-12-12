using System;
using System.Linq;
using Microsoft.Data.OData.Query.SemanticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// A component for walking an expand tree and determining if the depth or number of items exceed user-specified limits.
	/// </summary>
	// Token: 0x02000010 RID: 16
	internal sealed class ExpandDepthAndCountValidator
	{
		/// <summary>
		/// Initializes a new instance of <see cref="T:Microsoft.Data.OData.Query.ExpandDepthAndCountValidator" />.
		/// </summary>
		/// <param name="maxDepth">The maximum depth of an expand tree.</param>
		/// <param name="maxCount">The maximum number of expanded items allowed in a tree.</param>
		// Token: 0x0600005B RID: 91 RVA: 0x00002F2B File Offset: 0x0000112B
		internal ExpandDepthAndCountValidator(int maxDepth, int maxCount)
		{
			this.maxDepth = maxDepth;
			this.maxCount = maxCount;
		}

		/// <summary>
		/// Validates the given tree against the user-specified limits.
		/// </summary>
		/// <param name="expandTree">The expand tree to validate.</param>
		// Token: 0x0600005C RID: 92 RVA: 0x00002F41 File Offset: 0x00001141
		internal void Validate(SelectExpandClause expandTree)
		{
			this.currentCount = 0;
			this.EnsureMaximumCountAndDepthAreNotExceeded(expandTree, 0);
		}

		/// <summary>
		/// Recursively ensures that the maximum count/depth are not exceeded by walking the tree.
		/// </summary>
		/// <param name="expandTree">The expand tree to walk and validate.</param>
		/// <param name="currentDepth">The current depth of the tree walk.</param>
		// Token: 0x0600005D RID: 93 RVA: 0x00002F54 File Offset: 0x00001154
		private void EnsureMaximumCountAndDepthAreNotExceeded(SelectExpandClause expandTree, int currentDepth)
		{
			if (currentDepth > this.maxDepth)
			{
				throw ExceptionUtil.CreateBadRequestError(Strings.UriParser_ExpandDepthExceeded(currentDepth, this.maxDepth));
			}
			foreach (ExpandedNavigationSelectItem expandedNavigationSelectItem in expandTree.SelectedItems.OfType<ExpandedNavigationSelectItem>())
			{
				this.currentCount++;
				if (this.currentCount > this.maxCount)
				{
					throw ExceptionUtil.CreateBadRequestError(Strings.UriParser_ExpandCountExceeded(this.currentCount, this.maxCount));
				}
				this.EnsureMaximumCountAndDepthAreNotExceeded(expandedNavigationSelectItem.SelectAndExpand, currentDepth + 1);
			}
		}

		/// <summary>
		/// The maximum depth of any expand tree being validated.
		/// </summary>
		// Token: 0x04000029 RID: 41
		private readonly int maxDepth;

		/// <summary>
		/// The maximum number of expand items allowed in any expand tree being validated, including leaf and non-leaf nodes.
		/// </summary>
		// Token: 0x0400002A RID: 42
		private readonly int maxCount;

		/// <summary>
		/// The current count when validating a particular tree.
		/// </summary>
		// Token: 0x0400002B RID: 43
		private int currentCount;
	}
}
