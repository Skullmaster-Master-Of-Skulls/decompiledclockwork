using System;

namespace Spire.Xls.Core
{
	/// <summary>
	/// This interface represents TextBoxes collection inside single worksheet.
	/// </summary>
	// Token: 0x02000211 RID: 529
	public interface ITextBoxes
	{
		/// <summary>
		/// Returns number of items in the collection.
		/// </summary>
		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x06001EE0 RID: 7904
		int Count { get; }

		/// <summary>
		/// Returns single item from the collection.
		/// </summary>
		/// <param name="index">Item's index to get.</param>
		/// <returns>Single item from the collection.</returns>
		// Token: 0x17000B61 RID: 2913
		ITextBoxShape this[int index] { get; }

		/// <summary>
		/// Adds new item to the collection.
		/// </summary>
		/// <param name="row">One-based row index of the top-left corner of the new item.</param>
		/// <param name="column">One-based column index of the top-left corner of the new item.</param>
		/// <param name="height">Height in pixels of the new item.</param>
		/// <param name="width">Width in pixels of the new item.</param>
		/// <returns>Newly added item.</returns>
		// Token: 0x06001EE2 RID: 7906
		ITextBoxShape AddTextBox(int row, int column, int height, int width);
	}
}
