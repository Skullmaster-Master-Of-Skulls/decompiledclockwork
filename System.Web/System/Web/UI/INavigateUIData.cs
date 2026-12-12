using System;

namespace System.Web.UI
{
	/// <summary>Provides an interface that classes implement to provide navigation user interface data and values to navigation controls. </summary>
	// Token: 0x020002AB RID: 683
	public interface INavigateUIData
	{
		/// <summary>Gets text that represents the description of a navigation node of a navigation control.</summary>
		/// <returns>Text that is the description of a node of a navigation control; otherwise, <see langword="null" />.</returns>
		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06001F9E RID: 8094
		string Description { get; }

		/// <summary>Gets the text that represents the name of a navigation node of a navigation control.</summary>
		/// <returns>Text that represents the name of a node of a navigation control; otherwise, <see langword="null" />.</returns>
		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06001F9F RID: 8095
		string Name { get; }

		/// <summary>Gets the URL to navigate to when the navigation node is clicked.</summary>
		/// <returns>The URL to navigate to when the node is clicked; otherwise, <see langword="null" />.</returns>
		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06001FA0 RID: 8096
		string NavigateUrl { get; }

		/// <summary>Gets a non-displayed value that is used to store any additional data about the navigation node.</summary>
		/// <returns>A value that is not displayed and is used to store additional data about the navigation node; otherwise, <see langword="null" />.</returns>
		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06001FA1 RID: 8097
		string Value { get; }
	}
}
