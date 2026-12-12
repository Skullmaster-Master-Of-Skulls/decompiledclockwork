using System;
using System.Design;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace System.ComponentModel.Design
{
	/// <summary>Implements the basic functionality that can be used to design value editors. These editors can, in turn, provide a user interface for representing and editing the values of objects of the supported data types.</summary>
	// Token: 0x020001BC RID: 444
	public abstract class ObjectSelectorEditor : UITypeEditor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.ObjectSelectorEditor" /> class.</summary>
		// Token: 0x06001021 RID: 4129 RVA: 0x00003939 File Offset: 0x00001B39
		public ObjectSelectorEditor()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.ObjectSelectorEditor" /> class.</summary>
		/// <param name="subObjectSelector">The specified sub-object selector value.</param>
		// Token: 0x06001022 RID: 4130 RVA: 0x0005B5A4 File Offset: 0x000597A4
		public ObjectSelectorEditor(bool subObjectSelector)
		{
			this.SubObjectSelector = subObjectSelector;
		}

		/// <summary>Edits the value of the specified object using the editor style indicated by <see cref="Overload:System.ComponentModel.Design.ObjectSelectorEditor.GetEditStyle" />.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
		/// <param name="provider">An <see cref="T:System.IServiceProvider" /> that this editor can use to obtain services.</param>
		/// <param name="value">The object to edit.</param>
		/// <returns>The new value of the object. If the value of the object has not changed, the method should return the same object it was passed.</returns>
		// Token: 0x06001023 RID: 4131 RVA: 0x0005B5B4 File Offset: 0x000597B4
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null)
				{
					if (this.selector == null)
					{
						this.selector = new ObjectSelectorEditor.Selector(this);
						DesignerUtils.ApplyTreeViewThemeStyles(this.selector);
					}
					this.prevValue = value;
					this.currValue = value;
					this.FillTreeWithData(this.selector, context, provider);
					this.selector.Start(windowsFormsEditorService, value);
					windowsFormsEditorService.DropDownControl(this.selector);
					this.selector.Stop();
					if (this.prevValue != this.currValue)
					{
						value = this.currValue;
					}
				}
			}
			return value;
		}

		/// <summary>Gets the editor style used by the <see cref="Overload:System.ComponentModel.Design.ObjectSelectorEditor.EditValue" /> method.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
		/// <returns>A <see cref="T:System.Drawing.Design.UITypeEditorEditStyle" /> value that indicates the style of editor used by <see cref="Overload:System.ComponentModel.Design.ObjectSelectorEditor.EditValue" />.</returns>
		// Token: 0x06001024 RID: 4132 RVA: 0x0003DFAE File Offset: 0x0003C1AE
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.DropDown;
		}

		/// <summary>Determines whether the specified <see cref="T:System.Object" /> is equal to the current <see cref="T:System.Object" />.</summary>
		/// <param name="value">The <see cref="T:System.Object" /> to compare with the current <see cref="T:System.Object" />.</param>
		/// <returns>
		///   <see langword="true" /> if the specified <see cref="T:System.Object" /> is equal to the current <see cref="T:System.Object" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001025 RID: 4133 RVA: 0x0005B656 File Offset: 0x00059856
		public bool EqualsToValue(object value)
		{
			return value == this.currValue;
		}

		/// <summary>Fills a hierarchical collection of labeled items, with each item represented by a <see cref="T:System.Windows.Forms.TreeNode" />.</summary>
		/// <param name="selector">A hierarchical collection of labeled items.</param>
		/// <param name="context">The context information for a component.</param>
		/// <param name="provider">The <see cref="M:System.IServiceProvider.GetService(System.Type)" /> method of this interface that obtains the object that provides the service.</param>
		// Token: 0x06001026 RID: 4134 RVA: 0x0005B664 File Offset: 0x00059864
		protected virtual void FillTreeWithData(ObjectSelectorEditor.Selector selector, ITypeDescriptorContext context, IServiceProvider provider)
		{
			selector.Clear();
		}

		/// <summary>Sets the current <see cref="T:System.ComponentModel.Design.ObjectSelectorEditor" /> to the specified value.</summary>
		/// <param name="value">The specified value.</param>
		// Token: 0x06001027 RID: 4135 RVA: 0x0005B66C File Offset: 0x0005986C
		public virtual void SetValue(object value)
		{
			this.currValue = value;
		}

		/// <summary>Controls whether or not the nodes within the hierarchical collection of labeled items are accessible.</summary>
		// Token: 0x0400095D RID: 2397
		public bool SubObjectSelector;

		/// <summary>Represents the previous value of <see cref="T:System.ComponentModel.Design.ObjectSelectorEditor" />.</summary>
		// Token: 0x0400095E RID: 2398
		protected object prevValue;

		/// <summary>Represents the current value of <see cref="T:System.ComponentModel.Design.ObjectSelectorEditor" />.</summary>
		// Token: 0x0400095F RID: 2399
		protected object currValue;

		// Token: 0x04000960 RID: 2400
		private ObjectSelectorEditor.Selector selector;

		/// <summary>Displays a hierarchical collection of labeled items, each represented by a <see cref="T:System.Windows.Forms.TreeNode" />.</summary>
		// Token: 0x02000495 RID: 1173
		public class Selector : TreeView
		{
			/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.ObjectSelectorEditor.Selector" /> class.</summary>
			/// <param name="editor">The <see cref="T:System.ComponentModel.Design.ObjectSelectorEditor" />.</param>
			// Token: 0x06002B48 RID: 11080 RVA: 0x0010304C File Offset: 0x0010124C
			public Selector(ObjectSelectorEditor editor)
			{
				this.CreateHandle();
				this.editor = editor;
				base.BorderStyle = BorderStyle.None;
				base.FullRowSelect = !editor.SubObjectSelector;
				base.Scrollable = true;
				base.CheckBoxes = false;
				base.ShowPlusMinus = editor.SubObjectSelector;
				base.ShowLines = editor.SubObjectSelector;
				base.ShowRootLines = editor.SubObjectSelector;
				base.AfterSelect += this.OnAfterSelect;
			}

			/// <summary>Adds a new tree node to the collection.</summary>
			/// <param name="label">The label for the node.</param>
			/// <param name="value">The <see cref="T:System.Object" /> that represents the value for the node.</param>
			/// <param name="parent">The parent of the node.</param>
			/// <returns>A <see cref="T:System.ComponentModel.Design.ObjectSelectorEditor.SelectorNode" /> added to the collection.</returns>
			// Token: 0x06002B49 RID: 11081 RVA: 0x001030C8 File Offset: 0x001012C8
			public ObjectSelectorEditor.SelectorNode AddNode(string label, object value, ObjectSelectorEditor.SelectorNode parent)
			{
				ObjectSelectorEditor.SelectorNode selectorNode = new ObjectSelectorEditor.SelectorNode(label, value);
				if (parent != null)
				{
					parent.Nodes.Add(selectorNode);
				}
				else
				{
					base.Nodes.Add(selectorNode);
				}
				return selectorNode;
			}

			// Token: 0x06002B4A RID: 11082 RVA: 0x00103100 File Offset: 0x00101300
			private bool ChooseSelectedNodeIfEqual()
			{
				if (this.editor != null && this.edSvc != null)
				{
					this.editor.SetValue(((ObjectSelectorEditor.SelectorNode)base.SelectedNode).value);
					if (this.editor.EqualsToValue(((ObjectSelectorEditor.SelectorNode)base.SelectedNode).value))
					{
						this.edSvc.CloseDropDown();
						return true;
					}
				}
				return false;
			}

			/// <summary>Removes all tree nodes from the collection.</summary>
			// Token: 0x06002B4B RID: 11083 RVA: 0x00103163 File Offset: 0x00101363
			public void Clear()
			{
				this.clickSeen = false;
				base.Nodes.Clear();
			}

			/// <summary>Occurs after the tree node is selected.</summary>
			/// <param name="sender">The source of an event.</param>
			/// <param name="e">A <see cref="T:System.Windows.Forms.TreeViewEventArgs" /> that contains the event data.</param>
			// Token: 0x06002B4C RID: 11084 RVA: 0x00103177 File Offset: 0x00101377
			protected void OnAfterSelect(object sender, TreeViewEventArgs e)
			{
				if (this.clickSeen)
				{
					this.ChooseSelectedNodeIfEqual();
					this.clickSeen = false;
				}
			}

			/// <summary>Occurs when a key is pressed while the control has focus.</summary>
			/// <param name="e">Provides data for the <see cref="E:System.Windows.Forms.Control.KeyDown" /> event.</param>
			// Token: 0x06002B4D RID: 11085 RVA: 0x00103190 File Offset: 0x00101390
			protected override void OnKeyDown(KeyEventArgs e)
			{
				Keys keyCode = e.KeyCode;
				if (keyCode != Keys.Return)
				{
					if (keyCode == Keys.Escape)
					{
						this.editor.SetValue(this.editor.prevValue);
						e.Handled = true;
						this.edSvc.CloseDropDown();
					}
				}
				else if (this.ChooseSelectedNodeIfEqual())
				{
					e.Handled = true;
				}
				base.OnKeyDown(e);
			}

			/// <summary>Occurs when a key is pressed while the control has focus.</summary>
			/// <param name="e">Provides data for the <see cref="E:System.Windows.Forms.Control.KeyPress" /> event.</param>
			// Token: 0x06002B4E RID: 11086 RVA: 0x001031F0 File Offset: 0x001013F0
			protected override void OnKeyPress(KeyPressEventArgs e)
			{
				char keyChar = e.KeyChar;
				if (keyChar == '\r')
				{
					e.Handled = true;
				}
				base.OnKeyPress(e);
			}

			/// <summary>Occurs when the mouse pointer is over the control and a mouse button is clicked.</summary>
			/// <param name="e">Provides data for the <see cref="E:System.Windows.Forms.Control.MouseUp" />, <see cref="E:System.Windows.Forms.Control.MouseDown" />, and <see cref="E:System.Windows.Forms.Control.MouseMove" /> events.</param>
			// Token: 0x06002B4F RID: 11087 RVA: 0x00103217 File Offset: 0x00101417
			protected override void OnNodeMouseClick(TreeNodeMouseClickEventArgs e)
			{
				if (e.Node == base.SelectedNode)
				{
					this.ChooseSelectedNodeIfEqual();
				}
				base.OnNodeMouseClick(e);
			}

			/// <summary>Sets the collection nodes to a specific value.</summary>
			/// <param name="value">The value to be set.</param>
			/// <param name="nodes">The nodes collection.</param>
			/// <returns>
			///   <see langword="true" /> if the collection nodes were set; otherwise, <see langword="false" />.</returns>
			// Token: 0x06002B50 RID: 11088 RVA: 0x00103238 File Offset: 0x00101438
			public bool SetSelection(object value, TreeNodeCollection nodes)
			{
				TreeNode[] array;
				if (nodes == null)
				{
					array = new TreeNode[base.Nodes.Count];
					base.Nodes.CopyTo(array, 0);
				}
				else
				{
					array = new TreeNode[nodes.Count];
					nodes.CopyTo(array, 0);
				}
				int num = array.Length;
				if (num == 0)
				{
					return false;
				}
				for (int i = 0; i < num; i++)
				{
					if (((ObjectSelectorEditor.SelectorNode)array[i]).value == value)
					{
						base.SelectedNode = array[i];
						return true;
					}
					if (array[i].Nodes != null && array[i].Nodes.Count != 0)
					{
						array[i].Expand();
						if (this.SetSelection(value, array[i].Nodes))
						{
							return true;
						}
						array[i].Collapse();
					}
				}
				return false;
			}

			/// <summary>Initializes the editor service.</summary>
			/// <param name="edSvc">The editor service.</param>
			/// <param name="value">The value to be set.</param>
			// Token: 0x06002B51 RID: 11089 RVA: 0x001032E9 File Offset: 0x001014E9
			public void Start(IWindowsFormsEditorService edSvc, object value)
			{
				this.edSvc = edSvc;
				this.clickSeen = false;
				this.SetSelection(value, base.Nodes);
			}

			/// <summary>Removes the editor service.</summary>
			// Token: 0x06002B52 RID: 11090 RVA: 0x00103307 File Offset: 0x00101507
			public void Stop()
			{
				this.edSvc = null;
			}

			/// <summary>Processes Windows messages.</summary>
			/// <param name="m">The Windows <see cref="T:System.Windows.Forms.Message" /> to process.</param>
			// Token: 0x06002B53 RID: 11091 RVA: 0x00103310 File Offset: 0x00101510
			protected override void WndProc(ref Message m)
			{
				int msg = m.Msg;
				if (msg != 135)
				{
					if (msg != 512)
					{
						if (msg == 8270)
						{
							NativeMethods.NMTREEVIEW nmtreeview = (NativeMethods.NMTREEVIEW)Marshal.PtrToStructure(m.LParam, typeof(NativeMethods.NMTREEVIEW));
							if (nmtreeview.nmhdr.code == -2)
							{
								this.clickSeen = true;
							}
						}
					}
					else if (this.clickSeen)
					{
						this.clickSeen = false;
					}
					base.WndProc(ref m);
					return;
				}
				m.Result = (IntPtr)((long)m.Result | 4L);
			}

			// Token: 0x04001E16 RID: 7702
			private ObjectSelectorEditor editor;

			// Token: 0x04001E17 RID: 7703
			private IWindowsFormsEditorService edSvc;

			/// <summary>This field is for internal use only.</summary>
			// Token: 0x04001E18 RID: 7704
			public bool clickSeen;
		}

		/// <summary>Represents a node of a <see cref="T:System.Windows.Forms.TreeView" />.</summary>
		// Token: 0x02000496 RID: 1174
		public class SelectorNode : TreeNode
		{
			/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.ObjectSelectorEditor.SelectorNode" /> class.</summary>
			/// <param name="label">The label for the node.</param>
			/// <param name="value">The <see cref="T:System.Object" /> that represents the value for the node.</param>
			// Token: 0x06002B54 RID: 11092 RVA: 0x001033A1 File Offset: 0x001015A1
			public SelectorNode(string label, object value)
				: base(label)
			{
				this.value = value;
			}

			/// <summary>Represents the value for the node.</summary>
			// Token: 0x04001E19 RID: 7705
			public object value;
		}
	}
}
