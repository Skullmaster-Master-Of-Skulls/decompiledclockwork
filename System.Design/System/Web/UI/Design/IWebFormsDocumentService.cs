using System;

namespace System.Web.UI.Design
{
	/// <summary>Provides methods to access services for tracking the loading state of a Web Forms document, handling events at load time, accessing a document's location, managing a document's undo service, and setting a new selection within the document.</summary>
	// Token: 0x0200005F RID: 95
	[Obsolete("The recommended alternative is System.Web.UI.Design.WebFormsRootDesigner. The WebFormsRootDesigner contains additional functionality and allows for more extensibility. To get the WebFormsRootDesigner use the RootDesigner property from your ControlDesigner. http://go.microsoft.com/fwlink/?linkid=14202")]
	public interface IWebFormsDocumentService
	{
		/// <summary>Gets the URL at which the document is located.</summary>
		/// <returns>The URL at which the document is located, or <see langword="null" /> if the document has no associated URL.</returns>
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060002E1 RID: 737
		string DocumentUrl { get; }

		/// <summary>Gets a value indicating whether the document service is currently loading.</summary>
		/// <returns>
		///   <see langword="true" /> if the document service is loading; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060002E2 RID: 738
		bool IsLoading { get; }

		/// <summary>Occurs when the service has finished loading.</summary>
		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060002E3 RID: 739
		// (remove) Token: 0x060002E4 RID: 740
		event EventHandler LoadComplete;

		/// <summary>Creates a discardable undo unit.</summary>
		/// <returns>The new discardable undo unit.</returns>
		// Token: 0x060002E5 RID: 741
		object CreateDiscardableUndoUnit();

		/// <summary>Discards the specified undo unit.</summary>
		/// <param name="discardableUndoUnit">The undo unit to discard.</param>
		// Token: 0x060002E6 RID: 742
		void DiscardUndoUnit(object discardableUndoUnit);

		/// <summary>Enables the ability to undo actions that occur within undoable action units or transactions.</summary>
		/// <param name="enable">
		///   <see langword="true" /> if actions should be undoable; otherwise, <see langword="false" />.</param>
		// Token: 0x060002E7 RID: 743
		void EnableUndo(bool enable);

		/// <summary>When implemented in a derived class, updates the current selection.</summary>
		// Token: 0x060002E8 RID: 744
		void UpdateSelection();
	}
}
