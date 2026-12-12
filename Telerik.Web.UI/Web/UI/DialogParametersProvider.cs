using System;
using System.Web.UI;

namespace Telerik.Web.UI
{
	// Token: 0x02001039 RID: 4153
	public abstract class DialogParametersProvider
	{
		// Token: 0x1700339E RID: 13214
		// (get) Token: 0x0600A387 RID: 41863 RVA: 0x002462F9 File Offset: 0x002444F9
		protected Page Page
		{
			get
			{
				return this._page;
			}
		}

		/// <summary>
		/// Instantiates the DialogParametersProvider
		/// </summary>
		/// <param name="page">The page that uses the DialogParametersProvider</param>
		// Token: 0x0600A388 RID: 41864 RVA: 0x00246301 File Offset: 0x00244501
		public DialogParametersProvider(Page page)
		{
			this._page = page;
		}

		/// <summary>
		/// Returns the <see cref="T:Telerik.Web.UI.DialogParameters">DialogParameters</see> for a dialog
		/// </summary>
		/// <param name="dialogOpenerIdentifier">the unique identifier of the dialogOpener, which
		/// 	parameters are stored</param>
		/// <param name="dialogName">the name of the dialog which parameters are requested</param>
		/// <returns>the DialogParameters for the specified dialog of the exact editor</returns>
		// Token: 0x0600A389 RID: 41865
		public abstract DialogParameters GetDialogParameters(string dialogOpenerIdentifier, string dialogName);

		/// <summary>
		/// Stores the <see cref="T:Telerik.Web.UI.DialogParameters">DialogParameters</see> for
		/// all the dialogs of a specified RadDialogOpener
		/// </summary>
		/// <param name="dialogOpenerIdentifier">the unique identifier of the editor
		/// which <see cref="T:Telerik.Web.UI.DialogParameters">DialogParameters</see>
		/// will be stored</param>
		/// <param name="dialogParameters"> The list of dialog parameters</param>
		// Token: 0x0600A38A RID: 41866
		public abstract void StoreAllParameters(string dialogOpenerIdentifier, DialogParametersDictionary dialogParameters);

		// Token: 0x04002D7D RID: 11645
		private readonly Page _page;
	}
}
