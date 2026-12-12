using System;
using System.Collections.Generic;

namespace System.Web.WebPages.Html
{
	/// <summary>Encapsulates the state of model binding to a property of an action-method argument, or to the argument itself.</summary>
	// Token: 0x02000086 RID: 134
	public class ModelState
	{
		/// <summary>Returns a list of strings that contains any errors that occurred during model binding.</summary>
		/// <returns>The errors that occurred during model binding.</returns>
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x0000CF12 File Offset: 0x0000B112
		public IList<string> Errors
		{
			get
			{
				return this._errors;
			}
		}

		/// <summary>Returns an object that encapsulates the value that was bound during model binding.</summary>
		/// <returns>The value that was bound.</returns>
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x0000CF1A File Offset: 0x0000B11A
		// (set) Token: 0x0600040D RID: 1037 RVA: 0x0000CF22 File Offset: 0x0000B122
		public object Value { get; set; }

		// Token: 0x04000127 RID: 295
		private List<string> _errors = new List<string>();
	}
}
