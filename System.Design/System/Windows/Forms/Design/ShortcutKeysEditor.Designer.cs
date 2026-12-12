using System;
using System.ComponentModel;
using System.Design;
using System.Drawing;
using System.Drawing.Design;
using System.Security;
using System.Security.Permissions;

namespace System.Windows.Forms.Design
{
	/// <summary>Provides an editor for picking shortcut keys.</summary>
	// Token: 0x0200032F RID: 815
	[SecurityCritical]
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class ShortcutKeysEditor : UITypeEditor
	{
		/// <summary>Edits the given object value using the editor style provided by the <see cref="M:System.Windows.Forms.Design.ShortcutKeysEditor.GetEditStyle(System.ComponentModel.ITypeDescriptorContext)" /> method.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
		/// <param name="provider">An <see cref="T:System.IServiceProvider" /> that this editor can use to obtain services.</param>
		/// <param name="value">The <see cref="T:System.Object" /> to edit.</param>
		/// <returns>The new value of the <see cref="T:System.Object" />.</returns>
		// Token: 0x06002030 RID: 8240 RVA: 0x000C35E8 File Offset: 0x000C17E8
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null)
				{
					if (this.shortcutKeysUI == null)
					{
						this.shortcutKeysUI = new ShortcutKeysEditor.ShortcutKeysUI(this);
						this.shortcutKeysUI.BackColor = SystemColors.Control;
					}
					this.shortcutKeysUI.Start(windowsFormsEditorService, value);
					windowsFormsEditorService.DropDownControl(this.shortcutKeysUI);
					if (this.shortcutKeysUI.Value != null)
					{
						value = this.shortcutKeysUI.Value;
					}
					this.shortcutKeysUI.End();
				}
			}
			return value;
		}

		/// <summary>Gets the editor style used by the <see cref="Overload:System.Windows.Forms.Design.ShortcutKeysEditor.EditValue" /> method.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that can be used to gain additional context information.</param>
		/// <returns>A <see cref="T:System.Drawing.Design.UITypeEditorEditStyle" /> value that indicates the style of editor used by the <see cref="Overload:System.Windows.Forms.Design.ShortcutKeysEditor.EditValue" /> method.</returns>
		// Token: 0x06002031 RID: 8241 RVA: 0x0003DFAE File Offset: 0x0003C1AE
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.DropDown;
		}

		// Token: 0x040018C8 RID: 6344
		private ShortcutKeysEditor.ShortcutKeysUI shortcutKeysUI;

		// Token: 0x0200058D RID: 1421
		private class ShortcutKeysUI : UserControl
		{
			// Token: 0x060032BC RID: 12988 RVA: 0x00112D61 File Offset: 0x00110F61
			public ShortcutKeysUI(ShortcutKeysEditor editor)
			{
				this.editor = editor;
				this.keysConverter = null;
				this.End();
				this.InitializeComponent();
				this.AdjustSize();
			}

			// Token: 0x170009F3 RID: 2547
			// (get) Token: 0x060032BD RID: 12989 RVA: 0x00112D89 File Offset: 0x00110F89
			public IWindowsFormsEditorService EditorService
			{
				get
				{
					return this.edSvc;
				}
			}

			// Token: 0x170009F4 RID: 2548
			// (get) Token: 0x060032BE RID: 12990 RVA: 0x00112D91 File Offset: 0x00110F91
			private TypeConverter KeysConverter
			{
				get
				{
					if (this.keysConverter == null)
					{
						this.keysConverter = TypeDescriptor.GetConverter(typeof(Keys));
					}
					return this.keysConverter;
				}
			}

			// Token: 0x170009F5 RID: 2549
			// (get) Token: 0x060032BF RID: 12991 RVA: 0x00112DB6 File Offset: 0x00110FB6
			public object Value
			{
				get
				{
					if (((Keys)this.currentValue & Keys.KeyCode) == Keys.None)
					{
						return Keys.None;
					}
					return this.currentValue;
				}
			}

			// Token: 0x060032C0 RID: 12992 RVA: 0x00112DD8 File Offset: 0x00110FD8
			private void btnReset_Click(object sender, EventArgs e)
			{
				this.chkCtrl.Checked = false;
				this.chkAlt.Checked = false;
				this.chkShift.Checked = false;
				this.cmbKey.SelectedIndex = -1;
			}

			// Token: 0x060032C1 RID: 12993 RVA: 0x00112E0A File Offset: 0x0011100A
			private void chkModifier_CheckedChanged(object sender, EventArgs e)
			{
				this.UpdateCurrentValue();
			}

			// Token: 0x060032C2 RID: 12994 RVA: 0x00112E0A File Offset: 0x0011100A
			private void cmbKey_SelectedIndexChanged(object sender, EventArgs e)
			{
				this.UpdateCurrentValue();
			}

			// Token: 0x060032C3 RID: 12995 RVA: 0x00112E12 File Offset: 0x00111012
			public void End()
			{
				this.edSvc = null;
				this.originalValue = null;
				this.currentValue = null;
				this.updateCurrentValue = false;
				if (this.unknownKeyCode != Keys.None)
				{
					this.cmbKey.Items.RemoveAt(0);
					this.unknownKeyCode = Keys.None;
				}
			}

			// Token: 0x060032C4 RID: 12996 RVA: 0x00112E50 File Offset: 0x00111050
			private void InitializeComponent()
			{
				ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(ShortcutKeysEditor));
				this.tlpOuter = new TableLayoutPanel();
				this.lblModifiers = new Label();
				this.chkCtrl = new CheckBox();
				this.chkAlt = new CheckBox();
				this.chkShift = new CheckBox();
				this.tlpInner = new TableLayoutPanel();
				this.lblKey = new Label();
				this.cmbKey = new ComboBox();
				this.btnReset = new Button();
				this.tlpOuter.SuspendLayout();
				this.tlpInner.SuspendLayout();
				base.SuspendLayout();
				componentResourceManager.ApplyResources(this.tlpOuter, "tlpOuter");
				this.tlpOuter.ColumnCount = 3;
				this.tlpOuter.ColumnStyles.Add(new ColumnStyle());
				this.tlpOuter.ColumnStyles.Add(new ColumnStyle());
				this.tlpOuter.ColumnStyles.Add(new ColumnStyle());
				this.tlpOuter.Controls.Add(this.lblModifiers, 0, 0);
				this.tlpOuter.Controls.Add(this.chkCtrl, 0, 1);
				this.tlpOuter.Controls.Add(this.chkShift, 1, 1);
				this.tlpOuter.Controls.Add(this.chkAlt, 2, 1);
				this.tlpOuter.Name = "tlpOuter";
				this.tlpOuter.RowCount = 2;
				this.tlpOuter.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
				this.tlpOuter.RowStyles.Add(new RowStyle(SizeType.Absolute, 24f));
				componentResourceManager.ApplyResources(this.lblModifiers, "lblModifiers");
				this.tlpOuter.SetColumnSpan(this.lblModifiers, 3);
				this.lblModifiers.Name = "lblModifiers";
				componentResourceManager.ApplyResources(this.chkCtrl, "chkCtrl");
				this.chkCtrl.Name = "chkCtrl";
				this.chkCtrl.Margin = new Padding(12, 3, 3, 3);
				this.chkCtrl.CheckedChanged += this.chkModifier_CheckedChanged;
				componentResourceManager.ApplyResources(this.chkAlt, "chkAlt");
				this.chkAlt.Name = "chkAlt";
				this.chkAlt.CheckedChanged += this.chkModifier_CheckedChanged;
				componentResourceManager.ApplyResources(this.chkShift, "chkShift");
				this.chkShift.Name = "chkShift";
				this.chkShift.CheckedChanged += this.chkModifier_CheckedChanged;
				componentResourceManager.ApplyResources(this.tlpInner, "tlpInner");
				this.tlpInner.ColumnCount = 2;
				this.tlpInner.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
				this.tlpInner.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
				this.tlpInner.Controls.Add(this.lblKey, 0, 0);
				this.tlpInner.Controls.Add(this.cmbKey, 0, 1);
				this.tlpInner.Controls.Add(this.btnReset, 1, 1);
				this.tlpInner.Name = "tlpInner";
				this.tlpInner.RowCount = 2;
				this.tlpInner.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
				this.tlpInner.RowStyles.Add(new RowStyle(SizeType.AutoSize));
				componentResourceManager.ApplyResources(this.lblKey, "lblKey");
				this.tlpInner.SetColumnSpan(this.lblKey, 2);
				this.lblKey.Name = "lblKey";
				componentResourceManager.ApplyResources(this.cmbKey, "cmbKey");
				this.cmbKey.DropDownStyle = ComboBoxStyle.DropDownList;
				this.cmbKey.Name = "cmbKey";
				this.cmbKey.Margin = new Padding(12, 4, 3, 3);
				this.cmbKey.Padding = this.cmbKey.Margin;
				foreach (Keys keys in ShortcutKeysEditor.ShortcutKeysUI.validKeys)
				{
					this.cmbKey.Items.Add(this.KeysConverter.ConvertToString(keys));
				}
				this.cmbKey.SelectedIndexChanged += this.cmbKey_SelectedIndexChanged;
				componentResourceManager.ApplyResources(this.btnReset, "btnReset");
				this.btnReset.Name = "btnReset";
				this.btnReset.Click += this.btnReset_Click;
				componentResourceManager.ApplyResources(this, "$this");
				base.Controls.AddRange(new Control[] { this.tlpInner, this.tlpOuter });
				base.Name = "ShortcutKeysUI";
				base.Padding = new Padding(4);
				this.tlpOuter.ResumeLayout(false);
				this.tlpOuter.PerformLayout();
				this.tlpInner.ResumeLayout(false);
				this.tlpInner.PerformLayout();
				base.ResumeLayout(false);
				base.PerformLayout();
			}

			// Token: 0x060032C5 RID: 12997 RVA: 0x00113368 File Offset: 0x00111568
			private void AdjustSize()
			{
				ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(ShortcutKeysEditor));
				Size size = (Size)componentResourceManager.GetObject("btnReset.Size");
				base.Size = new Size(base.Size.Width + this.btnReset.Size.Width - size.Width, base.Size.Height);
			}

			// Token: 0x060032C6 RID: 12998 RVA: 0x001133DC File Offset: 0x001115DC
			private static bool IsValidKey(Keys keyCode)
			{
				foreach (Keys keys in ShortcutKeysEditor.ShortcutKeysUI.validKeys)
				{
					if (keys == keyCode)
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x060032C7 RID: 12999 RVA: 0x00113408 File Offset: 0x00111608
			protected override void OnGotFocus(EventArgs e)
			{
				base.OnGotFocus(e);
				this.chkCtrl.Focus();
			}

			// Token: 0x060032C8 RID: 13000 RVA: 0x00113420 File Offset: 0x00111620
			protected override bool ProcessDialogKey(Keys keyData)
			{
				Keys keys = keyData & Keys.KeyCode;
				Keys keys2 = keyData & Keys.Modifiers;
				if (keys <= Keys.Escape)
				{
					if (keys != Keys.Tab)
					{
						if (keys == Keys.Escape)
						{
							if (!this.cmbKey.Focused || (keys2 & (Keys.Control | Keys.Alt)) != Keys.None || !this.cmbKey.DroppedDown)
							{
								this.currentValue = this.originalValue;
							}
						}
					}
					else if (keys2 == Keys.Shift && this.chkCtrl.Focused)
					{
						this.btnReset.Focus();
						return true;
					}
				}
				else if (keys != Keys.Left)
				{
					if (keys == Keys.Right)
					{
						if ((keys2 & (Keys.Control | Keys.Alt)) == Keys.None)
						{
							if (this.chkShift.Focused)
							{
								this.cmbKey.Focus();
								return true;
							}
							if (this.btnReset.Focused)
							{
								this.chkCtrl.Focus();
								return true;
							}
						}
					}
				}
				else if ((keys2 & (Keys.Control | Keys.Alt)) == Keys.None && this.chkCtrl.Focused)
				{
					this.btnReset.Focus();
					return true;
				}
				return base.ProcessDialogKey(keyData);
			}

			// Token: 0x060032C9 RID: 13001 RVA: 0x00113528 File Offset: 0x00111728
			public void Start(IWindowsFormsEditorService edSvc, object value)
			{
				this.edSvc = edSvc;
				this.currentValue = value;
				this.originalValue = value;
				Keys keys = (Keys)value;
				this.chkCtrl.Checked = (keys & Keys.Control) > Keys.None;
				this.chkAlt.Checked = (keys & Keys.Alt) > Keys.None;
				this.chkShift.Checked = (keys & Keys.Shift) > Keys.None;
				Keys keys2 = keys & Keys.KeyCode;
				if (keys2 == Keys.None)
				{
					this.cmbKey.SelectedIndex = -1;
				}
				else if (ShortcutKeysEditor.ShortcutKeysUI.IsValidKey(keys2))
				{
					this.cmbKey.SelectedItem = this.KeysConverter.ConvertToString(keys2);
				}
				else
				{
					this.cmbKey.Items.Insert(0, SR.GetString("ShortcutKeys_InvalidKey"));
					this.cmbKey.SelectedIndex = 0;
					this.unknownKeyCode = keys2;
				}
				this.updateCurrentValue = true;
			}

			// Token: 0x060032CA RID: 13002 RVA: 0x00113608 File Offset: 0x00111808
			private void UpdateCurrentValue()
			{
				if (!this.updateCurrentValue)
				{
					return;
				}
				int selectedIndex = this.cmbKey.SelectedIndex;
				Keys keys = Keys.None;
				if (this.chkCtrl.Checked)
				{
					keys |= Keys.Control;
				}
				if (this.chkAlt.Checked)
				{
					keys |= Keys.Alt;
				}
				if (this.chkShift.Checked)
				{
					keys |= Keys.Shift;
				}
				if (this.unknownKeyCode != Keys.None && selectedIndex == 0)
				{
					keys |= this.unknownKeyCode;
				}
				else if (selectedIndex != -1)
				{
					keys |= ShortcutKeysEditor.ShortcutKeysUI.validKeys[(this.unknownKeyCode == Keys.None) ? selectedIndex : (selectedIndex - 1)];
				}
				this.currentValue = keys;
			}

			// Token: 0x040021DD RID: 8669
			private ShortcutKeysEditor editor;

			// Token: 0x040021DE RID: 8670
			private IWindowsFormsEditorService edSvc;

			// Token: 0x040021DF RID: 8671
			private object originalValue;

			// Token: 0x040021E0 RID: 8672
			private object currentValue;

			// Token: 0x040021E1 RID: 8673
			private TypeConverter keysConverter;

			// Token: 0x040021E2 RID: 8674
			private Keys unknownKeyCode;

			// Token: 0x040021E3 RID: 8675
			private bool updateCurrentValue;

			// Token: 0x040021E4 RID: 8676
			private TableLayoutPanel tlpOuter;

			// Token: 0x040021E5 RID: 8677
			private TableLayoutPanel tlpInner;

			// Token: 0x040021E6 RID: 8678
			private Label lblModifiers;

			// Token: 0x040021E7 RID: 8679
			private Label lblKey;

			// Token: 0x040021E8 RID: 8680
			private CheckBox chkCtrl;

			// Token: 0x040021E9 RID: 8681
			private CheckBox chkAlt;

			// Token: 0x040021EA RID: 8682
			private CheckBox chkShift;

			// Token: 0x040021EB RID: 8683
			private ComboBox cmbKey;

			// Token: 0x040021EC RID: 8684
			private Button btnReset;

			// Token: 0x040021ED RID: 8685
			private static Keys[] validKeys = new Keys[]
			{
				Keys.A,
				Keys.B,
				Keys.C,
				Keys.D,
				Keys.D0,
				Keys.D1,
				Keys.D2,
				Keys.D3,
				Keys.D4,
				Keys.D5,
				Keys.D6,
				Keys.D7,
				Keys.D8,
				Keys.D9,
				Keys.Delete,
				Keys.Down,
				Keys.E,
				Keys.End,
				Keys.F,
				Keys.F1,
				Keys.F10,
				Keys.F11,
				Keys.F12,
				Keys.F13,
				Keys.F14,
				Keys.F15,
				Keys.F16,
				Keys.F17,
				Keys.F18,
				Keys.F19,
				Keys.F2,
				Keys.F20,
				Keys.F21,
				Keys.F22,
				Keys.F23,
				Keys.F24,
				Keys.F3,
				Keys.F4,
				Keys.F5,
				Keys.F6,
				Keys.F7,
				Keys.F8,
				Keys.F9,
				Keys.G,
				Keys.H,
				Keys.I,
				Keys.Insert,
				Keys.J,
				Keys.K,
				Keys.L,
				Keys.Left,
				Keys.M,
				Keys.N,
				Keys.NumLock,
				Keys.NumPad0,
				Keys.NumPad1,
				Keys.NumPad2,
				Keys.NumPad3,
				Keys.NumPad4,
				Keys.NumPad5,
				Keys.NumPad6,
				Keys.NumPad7,
				Keys.NumPad8,
				Keys.NumPad9,
				Keys.O,
				Keys.OemBackslash,
				Keys.OemClear,
				Keys.OemCloseBrackets,
				Keys.Oemcomma,
				Keys.OemMinus,
				Keys.OemOpenBrackets,
				Keys.OemPeriod,
				Keys.OemPipe,
				Keys.Oemplus,
				Keys.OemQuestion,
				Keys.OemQuotes,
				Keys.OemSemicolon,
				Keys.Oemtilde,
				Keys.P,
				Keys.Pause,
				Keys.Q,
				Keys.R,
				Keys.Right,
				Keys.S,
				Keys.Space,
				Keys.T,
				Keys.Tab,
				Keys.U,
				Keys.Up,
				Keys.V,
				Keys.W,
				Keys.X,
				Keys.Y,
				Keys.Z
			};
		}
	}
}
