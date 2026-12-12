using System;

namespace Spire.Doc
{
	/// <summary>
	/// Type of the protection in the document
	/// </summary>
	// Token: 0x020000A6 RID: 166
	public enum ProtectionType
	{
		/// <summary>
		/// Only modify comments in the document. 
		/// </summary>
		// Token: 0x040009C4 RID: 2500
		AllowOnlyComments = 1,
		/// <summary>
		/// Only enter data in the form fields in the document. 
		/// </summary>
		// Token: 0x040009C5 RID: 2501
		AllowOnlyFormFields,
		/// <summary>
		/// Only reading are allowed in the document. 
		/// </summary>
		// Token: 0x040009C6 RID: 2502
		AllowOnlyReading,
		/// <summary>
		/// Only add revision marks to the document. 
		/// </summary>
		// Token: 0x040009C7 RID: 2503
		AllowOnlyRevisions = 0,
		/// <summary>
		/// Not protected
		/// </summary>
		// Token: 0x040009C8 RID: 2504
		NoProtection = -1
	}
}
