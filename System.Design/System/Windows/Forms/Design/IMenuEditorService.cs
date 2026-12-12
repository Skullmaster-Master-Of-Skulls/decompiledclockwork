using System;

namespace System.Windows.Forms.Design
{
	/// <summary>Provides access to the menu editing service.</summary>
	// Token: 0x020002F7 RID: 759
	public interface IMenuEditorService
	{
		/// <summary>Gets the current menu.</summary>
		/// <returns>The current <see cref="T:System.Windows.Forms.Menu" />.</returns>
		// Token: 0x06001E47 RID: 7751
		Menu GetMenu();

		/// <summary>Indicates whether the current menu is active.</summary>
		/// <returns>
		///   <see langword="true" /> if the current menu is currently active; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001E48 RID: 7752
		bool IsActive();

		/// <summary>Sets the specified menu visible on the form.</summary>
		/// <param name="menu">The <see cref="T:System.Windows.Forms.Menu" /> to render.</param>
		// Token: 0x06001E49 RID: 7753
		void SetMenu(Menu menu);

		/// <summary>Sets the selected menu item of the current menu.</summary>
		/// <param name="item">A <see cref="T:System.Windows.Forms.MenuItem" /> to set as the currently selected menu item.</param>
		// Token: 0x06001E4A RID: 7754
		void SetSelection(MenuItem item);

		/// <summary>Allows the editor service to intercept Win32 messages.</summary>
		/// <param name="m">The <see cref="T:System.Windows.Forms.Message" /> to process.</param>
		/// <returns>
		///   <see langword="true" /> if the message is for the control; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001E4B RID: 7755
		bool MessageFilter(ref Message m);
	}
}
