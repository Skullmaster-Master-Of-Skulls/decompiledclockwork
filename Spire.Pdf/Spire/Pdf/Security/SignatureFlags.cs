using System;

namespace Spire.Pdf.Security
{
	/// <summary>
	/// Enumeration of signature flags.
	/// </summary>
	// Token: 0x02000D3F RID: 3391
	[Flags]
	internal enum SignatureFlags
	{
		/// <summary>
		/// No flags specified.
		/// </summary>
		// Token: 0x04004D6D RID: 19821
		None = 0,
		/// <summary>
		/// If set, the document contains at least one signature field. This flag allows a viewer 
		/// application to enable user interface items (such as menu items or pushbuttons) related 
		/// to signature processing without having to scan the entire document for the presence 
		/// of signature fields.
		/// </summary>
		// Token: 0x04004D6E RID: 19822
		SignaturesExists = 1,
		/// <summary>
		/// If set, the document contains signatures that may be invalidated if the file is saved 
		/// (written) in a way that alters its previous contents, as opposed to an incremental 
		/// update. Merely updating the file by appending new information to the end of the 
		/// previous version is safe. Viewer applications can use this flag to present 
		/// a user requesting a full save with an additional alert box warning that signatures 
		/// will be invalidated and requiring explicit confirmation before continuing with the operation.
		/// </summary>
		// Token: 0x04004D6F RID: 19823
		AppendOnly = 2
	}
}
