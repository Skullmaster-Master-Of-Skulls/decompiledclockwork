using System;

namespace Spire.Doc.Reporting
{
	/// <summary>
	/// Represents the Method that handles Merage group event.
	/// </summary>
	/// <param name="doc">Document object</param>
	/// <param name="Name">Group or table name</param>
	/// <param name="rowIndex">Represents the Row Index.</param>
	/// <param name="IsTable">Indicates is table, otherwise is group</param>
	// Token: 0x02000101 RID: 257
	// (Invoke) Token: 0x060006D0 RID: 1744
	public delegate void MergeGroupEventHandler(object sender, MergeGroupEventArgs args);
}
