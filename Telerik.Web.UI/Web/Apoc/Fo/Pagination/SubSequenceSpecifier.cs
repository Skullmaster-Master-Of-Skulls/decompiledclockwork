using System;

namespace Telerik.Web.Apoc.Fo.Pagination
{
	/// Classes that implement this interface can be added to a PageSequenceMaster,
	/// and are capable of looking up an appropriate PageMaster.
	// Token: 0x0200142C RID: 5164
	internal interface SubSequenceSpecifier
	{
		// Token: 0x0600D31F RID: 54047
		string GetNextPageMaster(int currentPageNumber, bool thisIsFirstPage, bool isEmptyPage);

		/// Called before a new page sequence is rendered so subsequences can reset
		/// any state they keep during the formatting process.
		// Token: 0x0600D320 RID: 54048
		void Reset();
	}
}
