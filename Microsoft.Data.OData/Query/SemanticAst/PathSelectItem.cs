using System;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Class to represent the selection of a specific path.
	/// </summary>
	// Token: 0x02000074 RID: 116
	public sealed class PathSelectItem : SelectItem
	{
		/// <summary>
		/// Constructs a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.SelectItem" /> to indicate that a specific path is selected.
		/// </summary>
		/// <param name="selectedPath">The selected path.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input selectedPath is null.</exception>
		// Token: 0x060002BE RID: 702 RVA: 0x0000A7DC File Offset: 0x000089DC
		public PathSelectItem(ODataSelectPath selectedPath)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataSelectPath>(selectedPath, "selectedPath");
			this.selectedPath = selectedPath;
		}

		/// <summary>
		/// Gets the selected path.
		/// </summary>
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060002BF RID: 703 RVA: 0x0000A7F6 File Offset: 0x000089F6
		public ODataSelectPath SelectedPath
		{
			get
			{
				return this.selectedPath;
			}
		}

		/// <summary>
		/// The selected path.
		/// </summary>
		// Token: 0x040000BE RID: 190
		private readonly ODataSelectPath selectedPath;
	}
}
