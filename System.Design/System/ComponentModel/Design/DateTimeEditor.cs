using System;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace System.ComponentModel.Design
{
	/// <summary>This date time editor is a <see cref="T:System.Drawing.Design.UITypeEditor" /> suitable for visually editing <see cref="T:System.DateTime" /> objects.</summary>
	// Token: 0x0200019A RID: 410
	public class DateTimeEditor : UITypeEditor
	{
		/// <summary>Edits the specified object value using the editor style provided by GetEditorStyle. A service provider is provided so that any required editing services can be obtained.</summary>
		/// <param name="context">A type descriptor context that can be used to provide additional context information.</param>
		/// <param name="provider">A service provider object through which editing services may be obtained.</param>
		/// <param name="value">An instance of the value being edited.</param>
		/// <returns>The new value of the object. If the value of the object hasn't changed, this should return the same object it was passed.</returns>
		// Token: 0x06000F23 RID: 3875 RVA: 0x000575B0 File Offset: 0x000557B0
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null)
				{
					using (DateTimeEditor.DateTimeUI dateTimeUI = new DateTimeEditor.DateTimeUI())
					{
						dateTimeUI.Start(windowsFormsEditorService, value);
						windowsFormsEditorService.DropDownControl(dateTimeUI);
						value = dateTimeUI.Value;
						dateTimeUI.End();
					}
				}
			}
			return value;
		}

		/// <summary>Retrieves the editing style of the <see cref="Overload:System.ComponentModel.Design.DateTimeEditor.EditValue" /> method. If the method is not supported, this will return None.</summary>
		/// <param name="context">A type descriptor context that can be used to provide additional context information.</param>
		/// <returns>An <see langword="enum" /> value indicating the provided editing style.</returns>
		// Token: 0x06000F24 RID: 3876 RVA: 0x0003DFAE File Offset: 0x0003C1AE
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.DropDown;
		}

		// Token: 0x02000483 RID: 1155
		private class DateTimeUI : Control
		{
			// Token: 0x06002A9A RID: 10906 RVA: 0x00100340 File Offset: 0x000FE540
			public DateTimeUI()
			{
				this.InitializeComponent();
				base.Size = this.monthCalendar.SingleMonthSize;
				this.monthCalendar.Resize += this.MonthCalResize;
			}

			// Token: 0x17000903 RID: 2307
			// (get) Token: 0x06002A9B RID: 10907 RVA: 0x0010038C File Offset: 0x000FE58C
			public object Value
			{
				get
				{
					return this.value;
				}
			}

			// Token: 0x06002A9C RID: 10908 RVA: 0x00100394 File Offset: 0x000FE594
			public void End()
			{
				this.edSvc = null;
				this.value = null;
			}

			// Token: 0x06002A9D RID: 10909 RVA: 0x001003A4 File Offset: 0x000FE5A4
			private void MonthCalKeyDown(object sender, KeyEventArgs e)
			{
				Keys keyCode = e.KeyCode;
				if (keyCode == Keys.Return)
				{
					this.OnDateSelected(sender, null);
				}
			}

			// Token: 0x06002A9E RID: 10910 RVA: 0x001003C8 File Offset: 0x000FE5C8
			private void InitializeComponent()
			{
				this.monthCalendar.DateSelected += this.OnDateSelected;
				this.monthCalendar.KeyDown += this.MonthCalKeyDown;
				base.Controls.Add(this.monthCalendar);
			}

			// Token: 0x06002A9F RID: 10911 RVA: 0x00100414 File Offset: 0x000FE614
			private void MonthCalResize(object sender, EventArgs e)
			{
				base.Size = this.monthCalendar.Size;
			}

			// Token: 0x06002AA0 RID: 10912 RVA: 0x00100427 File Offset: 0x000FE627
			private void OnDateSelected(object sender, DateRangeEventArgs e)
			{
				this.value = this.monthCalendar.SelectionStart;
				this.edSvc.CloseDropDown();
			}

			// Token: 0x06002AA1 RID: 10913 RVA: 0x0010044A File Offset: 0x000FE64A
			protected override void OnGotFocus(EventArgs e)
			{
				base.OnGotFocus(e);
				this.monthCalendar.Focus();
			}

			// Token: 0x06002AA2 RID: 10914 RVA: 0x00100460 File Offset: 0x000FE660
			public void Start(IWindowsFormsEditorService edSvc, object value)
			{
				this.edSvc = edSvc;
				this.value = value;
				if (value != null)
				{
					DateTime dateTime = (DateTime)value;
					this.monthCalendar.SetDate(dateTime.Equals(DateTime.MinValue) ? DateTime.Today : dateTime);
				}
			}

			// Token: 0x04001DD5 RID: 7637
			private MonthCalendar monthCalendar = new DateTimeEditor.DateTimeUI.DateTimeMonthCalendar();

			// Token: 0x04001DD6 RID: 7638
			private object value;

			// Token: 0x04001DD7 RID: 7639
			private IWindowsFormsEditorService edSvc;

			// Token: 0x020005CE RID: 1486
			private class DateTimeMonthCalendar : MonthCalendar
			{
				// Token: 0x0600342F RID: 13359 RVA: 0x0011C6B4 File Offset: 0x0011A8B4
				protected override bool IsInputKey(Keys keyData)
				{
					return keyData == Keys.Return || base.IsInputKey(keyData);
				}
			}
		}
	}
}
