using System;
using System.Web.UI.WebControls;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The event arguments passed when <see cref="T:Telerik.Web.UI.RadInputManager" /> fires
	/// InputSettingsCreating event. The event is fired before creating the 
	/// settings and could be canceled.
	/// </summary>
	// Token: 0x0200190B RID: 6411
	public class InputSettingCreatingEventArgs : EventArgs
	{
		// Token: 0x0600F8CC RID: 63692 RVA: 0x003830D4 File Offset: 0x003812D4
		public InputSettingCreatingEventArgs(TextBox textBox, TargetInput targetInput, InputSetting inputSetting)
		{
			this.textBox = textBox;
			this.targetInput = targetInput;
			this.inputSetting = inputSetting;
		}

		/// <summary>
		/// Gets or sets if the creation of the settings will be canceled.
		/// </summary>
		/// <value>Determines if the creation of the settings will be canceled.</value>
		// Token: 0x17004B30 RID: 19248
		// (get) Token: 0x0600F8CD RID: 63693 RVA: 0x003830F1 File Offset: 0x003812F1
		// (set) Token: 0x0600F8CE RID: 63694 RVA: 0x003830F9 File Offset: 0x003812F9
		public bool Canceled
		{
			get
			{
				return this.canceled;
			}
			set
			{
				this.canceled = value;
			}
		}

		/// <summary>
		/// Gets the <see cref="P:Telerik.Web.UI.InputSettingCreatingEventArgs.TextBox" /> on which the settings will be applied.
		/// </summary>
		/// <value>The <see cref="P:Telerik.Web.UI.InputSettingCreatingEventArgs.TextBox" /> on which the settings will be applied.</value>
		// Token: 0x17004B31 RID: 19249
		// (get) Token: 0x0600F8CF RID: 63695 RVA: 0x00383102 File Offset: 0x00381302
		public TextBox TextBox
		{
			get
			{
				return this.textBox;
			}
		}

		/// <summary>
		/// Gets the target input properties associated with the TextBox.
		/// </summary>
		/// <value>The target input properties associated with the TextBox.</value>
		// Token: 0x17004B32 RID: 19250
		// (get) Token: 0x0600F8D0 RID: 63696 RVA: 0x0038310A File Offset: 0x0038130A
		public TargetInput TargetInput
		{
			get
			{
				return this.targetInput;
			}
		}

		/// <summary>
		/// Gets the input setting which will be created.
		/// </summary>
		/// <value>The input setting which will be created.</value>
		// Token: 0x17004B33 RID: 19251
		// (get) Token: 0x0600F8D1 RID: 63697 RVA: 0x00383112 File Offset: 0x00381312
		public InputSetting InputSetting
		{
			get
			{
				return this.inputSetting;
			}
		}

		// Token: 0x040046CC RID: 18124
		private TextBox textBox;

		// Token: 0x040046CD RID: 18125
		private TargetInput targetInput;

		// Token: 0x040046CE RID: 18126
		private InputSetting inputSetting;

		// Token: 0x040046CF RID: 18127
		private bool canceled;
	}
}
