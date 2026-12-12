using System;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Interface that describes the baseic column editor functionality, needed for a
	/// class that should be responsible for editing of a content of a cell in a
	/// <see cref="T:Telerik.Web.UI.GridEditableItem" /> 
	/// </summary>
	/// <remarks>
	/// Implement column editor to provide extended editing functionality in RadGrid. The column-editor inheritors should provide the methods for
	/// creating the column editor control inside the container (generally a grid TableCell). For example the default column editor for GridBoundColumn
	/// creates a TextBox control and adds it to the corresponding GridTableCell when the InstantiateInControl method is called.
	/// To inherit the base implementation of a column editor control in RadGrid you may consider deriving from <see cref="T:Telerik.Web.UI.GridColumnEditorBase" /> instead implementing the IColumnEditor interface.
	/// </remarks>
	// Token: 0x02000363 RID: 867
	public interface IGridColumnEditor
	{
		/// <summary>
		/// Gets the instance of the Container control (generally a TableCell), after the last call of InstantiateInControl method
		/// </summary>
		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x06001DD9 RID: 7641
		Control ContainerControl { get; }

		/// <summary>
		/// Implement this member to add control in the given container. 
		/// After the call to this method the ContainerControl property should return the instance of containerControl parameter passed to this function.
		/// </summary>
		/// <param name="containerControl"></param>
		// Token: 0x06001DDA RID: 7642
		void InitializeInControl(Control containerControl);

		/// <summary>
		/// The editor should recreate its state and input controls from the Container.
		/// </summary>
		/// <param name="containerControl">control (generally a TableCell) that contains the input controls, previously instantiated within the InitializeInControl method call</param>
		// Token: 0x06001DDB RID: 7643
		void InitializeFromControl(Control containerControl);

		/// <summary>
		/// Get value if the editor has been initialized after an InitializeInControl or InitializeFromControl method call
		/// </summary>
		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x06001DDC RID: 7644
		bool IsInitialized { get; }

		/// <summary>
		/// Get a value indicating whether the current row/column editor is in edit mode.
		/// </summary>
		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x06001DDD RID: 7645
		bool IsInEditMode { get; }

		// Token: 0x06001DDE RID: 7646
		void SetOwner(IGridEditableColumn owner);
	}
}
