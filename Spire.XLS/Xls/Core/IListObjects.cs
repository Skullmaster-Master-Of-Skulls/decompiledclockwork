using System;
using System.Collections.Generic;

namespace Spire.Xls.Core
{
	/// <summary>
	/// This interface represents collection of ListObjects in the worksheet.
	/// </summary>
	// Token: 0x0200017B RID: 379
	public interface IListObjects : IList<IListObject>
	{
		/// <summary>
		/// Creates new list object and adds it to the collection.
		/// </summary>
		/// <param name="name">Name of the new list object.</param>
		/// <param name="range">Destination range.</param>
		/// <returns>Newly created object.</returns>
		// Token: 0x06001219 RID: 4633
		IListObject Create(string name, IXLSRange range);
	}
}
