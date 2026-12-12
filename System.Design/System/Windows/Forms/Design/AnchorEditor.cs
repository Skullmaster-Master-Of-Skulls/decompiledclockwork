using System;
using System.ComponentModel;
using System.Design;
using System.Drawing;
using System.Drawing.Design;

namespace System.Windows.Forms.Design
{
	/// <summary>Provides a user interface for configuring an <see cref="P:System.Windows.Forms.Control.Anchor" /> property.</summary>
	// Token: 0x02000292 RID: 658
	public sealed class AnchorEditor : UITypeEditor
	{
		/// <summary>Edits the value of the specified object using the specified service provider and context.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
		/// <param name="provider">An <see cref="T:System.IServiceProvider" /> through which editing services may be obtained.</param>
		/// <param name="value">An instance of the value being edited.</param>
		/// <returns>The new value of the object. If the value of the object hasn't changed, this should return the same object it was passed.</returns>
		// Token: 0x06001908 RID: 6408 RVA: 0x0008BFEC File Offset: 0x0008A1EC
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null)
				{
					if (this.anchorUI == null)
					{
						this.anchorUI = DpiHelper.CreateInstanceInSystemAwareContext<AnchorEditor.AnchorUI>(() => new AnchorEditor.AnchorUI(this));
					}
					this.anchorUI.Start(windowsFormsEditorService, value);
					windowsFormsEditorService.DropDownControl(this.anchorUI);
					value = this.anchorUI.Value;
					this.anchorUI.End();
				}
			}
			return value;
		}

		/// <summary>Gets the editor style used by the <see cref="M:System.Windows.Forms.Design.AnchorEditor.EditValue(System.ComponentModel.ITypeDescriptorContext,System.IServiceProvider,System.Object)" /> method.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
		/// <returns>One of the <see cref="T:System.Drawing.Design.UITypeEditorEditStyle" /> values indicating the provided editing style. If the method is not supported, this method will return <see cref="F:System.Drawing.Design.UITypeEditorEditStyle.None" />.</returns>
		// Token: 0x06001909 RID: 6409 RVA: 0x0003DFAE File Offset: 0x0003C1AE
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.DropDown;
		}

		// Token: 0x04001556 RID: 5462
		private AnchorEditor.AnchorUI anchorUI;

		// Token: 0x0200051E RID: 1310
		private class AnchorUI : Control
		{
			// Token: 0x06003001 RID: 12289 RVA: 0x00107988 File Offset: 0x00105B88
			public AnchorUI(AnchorEditor editor)
			{
				this.editor = editor;
				this.left = new AnchorEditor.AnchorUI.SpringControl(this);
				this.right = new AnchorEditor.AnchorUI.SpringControl(this);
				this.top = new AnchorEditor.AnchorUI.SpringControl(this);
				this.bottom = new AnchorEditor.AnchorUI.SpringControl(this);
				this.tabOrder = new AnchorEditor.AnchorUI.SpringControl[] { this.left, this.top, this.right, this.bottom };
				this.InitializeComponent();
			}

			// Token: 0x1700095A RID: 2394
			// (get) Token: 0x06003002 RID: 12290 RVA: 0x00107A1E File Offset: 0x00105C1E
			public object Value
			{
				get
				{
					return this.value;
				}
			}

			// Token: 0x06003003 RID: 12291 RVA: 0x00107A26 File Offset: 0x00105C26
			public void End()
			{
				this.edSvc = null;
				this.value = null;
			}

			// Token: 0x06003004 RID: 12292 RVA: 0x00107A38 File Offset: 0x00105C38
			public virtual AnchorStyles GetSelectedAnchor()
			{
				AnchorStyles anchorStyles = AnchorStyles.None;
				if (this.left.GetSolid())
				{
					anchorStyles |= AnchorStyles.Left;
				}
				if (this.top.GetSolid())
				{
					anchorStyles |= AnchorStyles.Top;
				}
				if (this.bottom.GetSolid())
				{
					anchorStyles |= AnchorStyles.Bottom;
				}
				if (this.right.GetSolid())
				{
					anchorStyles |= AnchorStyles.Right;
				}
				return anchorStyles;
			}

			// Token: 0x06003005 RID: 12293 RVA: 0x00107A8C File Offset: 0x00105C8C
			internal virtual void InitializeComponent()
			{
				int width = SystemInformation.Border3DSize.Width;
				int height = SystemInformation.Border3DSize.Height;
				base.SetBounds(0, 0, 90, 90);
				base.AccessibleName = SR.GetString("AnchorEditorAccName");
				this.container.Location = new Point(0, 0);
				this.container.Size = new Size(90, 90);
				this.container.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
				this.control.Location = new Point(30, 30);
				this.control.Size = new Size(30, 30);
				this.control.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
				this.right.Location = new Point(60, 40);
				this.right.Size = new Size(30 - width, 10);
				this.right.TabIndex = 2;
				this.right.TabStop = true;
				this.right.Anchor = AnchorStyles.Right;
				this.right.AccessibleName = SR.GetString("AnchorEditorRightAccName");
				this.left.Location = new Point(width, 40);
				this.left.Size = new Size(30 - width, 10);
				this.left.TabIndex = 0;
				this.left.TabStop = true;
				this.left.Anchor = AnchorStyles.Left;
				this.left.AccessibleName = SR.GetString("AnchorEditorLeftAccName");
				this.top.Location = new Point(40, height);
				this.top.Size = new Size(10, 30 - height);
				this.top.TabIndex = 1;
				this.top.TabStop = true;
				this.top.Anchor = AnchorStyles.Top;
				this.top.AccessibleName = SR.GetString("AnchorEditorTopAccName");
				this.bottom.Location = new Point(40, 60);
				this.bottom.Size = new Size(10, 30 - height);
				this.bottom.TabIndex = 3;
				this.bottom.TabStop = true;
				this.bottom.Anchor = AnchorStyles.Bottom;
				this.bottom.AccessibleName = SR.GetString("AnchorEditorBottomAccName");
				base.Controls.Clear();
				base.Controls.AddRange(new Control[] { this.container });
				this.container.Controls.Clear();
				this.container.Controls.AddRange(new Control[] { this.control, this.top, this.left, this.bottom, this.right });
			}

			// Token: 0x06003006 RID: 12294 RVA: 0x00107D3B File Offset: 0x00105F3B
			protected override void OnGotFocus(EventArgs e)
			{
				base.OnGotFocus(e);
				this.top.Focus();
			}

			// Token: 0x06003007 RID: 12295 RVA: 0x00107D50 File Offset: 0x00105F50
			private void SetValue()
			{
				this.value = this.GetSelectedAnchor();
			}

			// Token: 0x06003008 RID: 12296 RVA: 0x00107D64 File Offset: 0x00105F64
			public void Start(IWindowsFormsEditorService edSvc, object value)
			{
				this.edSvc = edSvc;
				this.value = value;
				if (value is AnchorStyles)
				{
					this.left.SetSolid(((AnchorStyles)value & AnchorStyles.Left) == AnchorStyles.Left);
					this.top.SetSolid(((AnchorStyles)value & AnchorStyles.Top) == AnchorStyles.Top);
					this.bottom.SetSolid(((AnchorStyles)value & AnchorStyles.Bottom) == AnchorStyles.Bottom);
					this.right.SetSolid(((AnchorStyles)value & AnchorStyles.Right) == AnchorStyles.Right);
					this.oldAnchor = (AnchorStyles)value;
					return;
				}
				this.oldAnchor = AnchorStyles.Top | AnchorStyles.Left;
			}

			// Token: 0x06003009 RID: 12297 RVA: 0x00107DF3 File Offset: 0x00105FF3
			private void Teardown(bool saveAnchor)
			{
				if (!saveAnchor)
				{
					this.value = this.oldAnchor;
				}
				this.edSvc.CloseDropDown();
			}

			// Token: 0x0400208F RID: 8335
			private AnchorEditor.AnchorUI.ContainerPlaceholder container = new AnchorEditor.AnchorUI.ContainerPlaceholder();

			// Token: 0x04002090 RID: 8336
			private AnchorEditor.AnchorUI.ControlPlaceholder control = new AnchorEditor.AnchorUI.ControlPlaceholder();

			// Token: 0x04002091 RID: 8337
			private IWindowsFormsEditorService edSvc;

			// Token: 0x04002092 RID: 8338
			private AnchorEditor.AnchorUI.SpringControl left;

			// Token: 0x04002093 RID: 8339
			private AnchorEditor.AnchorUI.SpringControl right;

			// Token: 0x04002094 RID: 8340
			private AnchorEditor.AnchorUI.SpringControl top;

			// Token: 0x04002095 RID: 8341
			private AnchorEditor.AnchorUI.SpringControl bottom;

			// Token: 0x04002096 RID: 8342
			private AnchorEditor.AnchorUI.SpringControl[] tabOrder;

			// Token: 0x04002097 RID: 8343
			private AnchorEditor editor;

			// Token: 0x04002098 RID: 8344
			private AnchorStyles oldAnchor;

			// Token: 0x04002099 RID: 8345
			private object value;

			// Token: 0x020005E6 RID: 1510
			private class ContainerPlaceholder : Control
			{
				// Token: 0x060034BD RID: 13501 RVA: 0x0011EA45 File Offset: 0x0011CC45
				public ContainerPlaceholder()
				{
					this.BackColor = SystemColors.Window;
					this.ForeColor = SystemColors.WindowText;
					base.TabStop = false;
				}

				// Token: 0x060034BE RID: 13502 RVA: 0x0011EA6C File Offset: 0x0011CC6C
				protected override void OnPaint(PaintEventArgs e)
				{
					Rectangle clientRectangle = base.ClientRectangle;
					ControlPaint.DrawBorder3D(e.Graphics, clientRectangle, Border3DStyle.Sunken);
				}
			}

			// Token: 0x020005E7 RID: 1511
			private class ControlPlaceholder : Control
			{
				// Token: 0x060034BF RID: 13503 RVA: 0x0011EA8E File Offset: 0x0011CC8E
				public ControlPlaceholder()
				{
					this.BackColor = SystemColors.Control;
					base.TabStop = false;
					base.SetStyle(ControlStyles.Selectable, false);
				}

				// Token: 0x060034C0 RID: 13504 RVA: 0x0011EAB4 File Offset: 0x0011CCB4
				protected override void OnPaint(PaintEventArgs e)
				{
					Rectangle clientRectangle = base.ClientRectangle;
					ControlPaint.DrawButton(e.Graphics, clientRectangle, ButtonState.Normal);
				}
			}

			// Token: 0x020005E8 RID: 1512
			private class SpringControl : Control
			{
				// Token: 0x060034C1 RID: 13505 RVA: 0x0011EAD5 File Offset: 0x0011CCD5
				public SpringControl(AnchorEditor.AnchorUI picker)
				{
					if (picker == null)
					{
						throw new ArgumentException();
					}
					this.picker = picker;
					base.TabStop = true;
				}

				// Token: 0x060034C2 RID: 13506 RVA: 0x0011EAF4 File Offset: 0x0011CCF4
				protected override AccessibleObject CreateAccessibilityInstance()
				{
					return new AnchorEditor.AnchorUI.SpringControl.SpringControlAccessibleObject(this);
				}

				// Token: 0x060034C3 RID: 13507 RVA: 0x0011EAFC File Offset: 0x0011CCFC
				public virtual bool GetSolid()
				{
					return this.solid;
				}

				// Token: 0x060034C4 RID: 13508 RVA: 0x0011EB04 File Offset: 0x0011CD04
				protected override void OnGotFocus(EventArgs e)
				{
					if (!this.focused)
					{
						this.focused = true;
						base.Invalidate();
					}
					base.OnGotFocus(e);
				}

				// Token: 0x060034C5 RID: 13509 RVA: 0x0011EB22 File Offset: 0x0011CD22
				protected override void OnLostFocus(EventArgs e)
				{
					if (this.focused)
					{
						this.focused = false;
						base.Invalidate();
					}
					base.OnLostFocus(e);
				}

				// Token: 0x060034C6 RID: 13510 RVA: 0x0011EB40 File Offset: 0x0011CD40
				protected override void OnMouseDown(MouseEventArgs e)
				{
					this.SetSolid(!this.solid);
					base.Focus();
				}

				// Token: 0x060034C7 RID: 13511 RVA: 0x0011EB58 File Offset: 0x0011CD58
				protected override void OnPaint(PaintEventArgs e)
				{
					Rectangle clientRectangle = base.ClientRectangle;
					if (this.solid)
					{
						e.Graphics.FillRectangle(SystemBrushes.ControlDark, clientRectangle);
						e.Graphics.DrawRectangle(SystemPens.WindowFrame, clientRectangle.X, clientRectangle.Y, clientRectangle.Width - 1, clientRectangle.Height - 1);
					}
					else
					{
						ControlPaint.DrawFocusRectangle(e.Graphics, clientRectangle);
					}
					if (this.focused)
					{
						clientRectangle.Inflate(-2, -2);
						ControlPaint.DrawFocusRectangle(e.Graphics, clientRectangle);
					}
				}

				// Token: 0x060034C8 RID: 13512 RVA: 0x0011EBE2 File Offset: 0x0011CDE2
				protected override bool ProcessDialogChar(char charCode)
				{
					if (charCode == ' ')
					{
						this.SetSolid(!this.solid);
						return true;
					}
					return base.ProcessDialogChar(charCode);
				}

				// Token: 0x060034C9 RID: 13513 RVA: 0x0011EC04 File Offset: 0x0011CE04
				protected override bool ProcessDialogKey(Keys keyData)
				{
					if ((keyData & Keys.KeyCode) == Keys.Return && (keyData & (Keys.Control | Keys.Alt)) == Keys.None)
					{
						this.picker.Teardown(true);
						return true;
					}
					if ((keyData & Keys.KeyCode) == Keys.Escape && (keyData & (Keys.Control | Keys.Alt)) == Keys.None)
					{
						this.picker.Teardown(false);
						return true;
					}
					if ((keyData & Keys.KeyCode) == Keys.Tab && (keyData & (Keys.Control | Keys.Alt)) == Keys.None)
					{
						for (int i = 0; i < this.picker.tabOrder.Length; i++)
						{
							if (this.picker.tabOrder[i] == this)
							{
								i += (((keyData & Keys.Shift) == Keys.None) ? 1 : (-1));
								i = ((i < 0) ? (i + this.picker.tabOrder.Length) : (i % this.picker.tabOrder.Length));
								this.picker.tabOrder[i].Focus();
								break;
							}
						}
						return true;
					}
					return base.ProcessDialogKey(keyData);
				}

				// Token: 0x060034CA RID: 13514 RVA: 0x0011ECE4 File Offset: 0x0011CEE4
				public virtual void SetSolid(bool value)
				{
					if (this.solid != value)
					{
						this.solid = value;
						this.picker.SetValue();
						base.Invalidate();
					}
				}

				// Token: 0x0400232F RID: 9007
				internal bool solid;

				// Token: 0x04002330 RID: 9008
				internal bool focused;

				// Token: 0x04002331 RID: 9009
				private AnchorEditor.AnchorUI picker;

				// Token: 0x020005FC RID: 1532
				private class SpringControlAccessibleObject : Control.ControlAccessibleObject
				{
					// Token: 0x06003502 RID: 13570 RVA: 0x0011F00A File Offset: 0x0011D20A
					public SpringControlAccessibleObject(AnchorEditor.AnchorUI.SpringControl owner)
						: base(owner)
					{
					}

					// Token: 0x17000A38 RID: 2616
					// (get) Token: 0x06003503 RID: 13571 RVA: 0x0011F8CC File Offset: 0x0011DACC
					public override AccessibleStates State
					{
						get
						{
							AccessibleStates accessibleStates = base.State;
							if (((AnchorEditor.AnchorUI.SpringControl)base.Owner).GetSolid())
							{
								accessibleStates |= AccessibleStates.Selected;
							}
							return accessibleStates;
						}
					}
				}
			}
		}
	}
}
