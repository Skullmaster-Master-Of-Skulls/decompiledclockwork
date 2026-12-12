using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Specifies whether all, some, or none of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control's properties can be exported.</summary>
	// Token: 0x0200059E RID: 1438
	public enum WebPartExportMode
	{
		/// <summary>None of a Web Parts control's properties can be exported. </summary>
		// Token: 0x04002722 RID: 10018
		None,
		/// <summary>All of a Web Parts control's properties can be exported.</summary>
		// Token: 0x04002723 RID: 10019
		All,
		/// <summary>Only properties of a Web Parts control that have been defined as non-sensitive can be exported.  </summary>
		// Token: 0x04002724 RID: 10020
		NonSensitiveData
	}
}
