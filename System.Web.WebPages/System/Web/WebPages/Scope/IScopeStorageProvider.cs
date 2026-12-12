using System;
using System.Collections.Generic;

namespace System.Web.WebPages.Scope
{
	/// <summary>Defines a dictionary that provides scoped access to data.</summary>
	// Token: 0x02000076 RID: 118
	public interface IScopeStorageProvider
	{
		/// <summary>Gets and sets the dictionary that is used to store data in the current scope.</summary>
		/// <returns>The dictionary that stores current scope data.</returns>
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600038B RID: 907
		// (set) Token: 0x0600038C RID: 908
		IDictionary<object, object> CurrentScope { get; set; }

		/// <summary>Gets the dictionary that is used to store data in the global scope.</summary>
		/// <returns>The dictionary that stores global scope data.</returns>
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600038D RID: 909
		IDictionary<object, object> GlobalScope { get; }
	}
}
