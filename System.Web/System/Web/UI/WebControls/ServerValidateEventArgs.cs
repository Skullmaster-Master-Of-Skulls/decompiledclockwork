using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.CustomValidator.ServerValidate" /> event of the <see cref="T:System.Web.UI.WebControls.CustomValidator" /> control. This class cannot be inherited.</summary>
	// Token: 0x020004C3 RID: 1219
	public class ServerValidateEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ServerValidateEventArgs" /> class.</summary>
		/// <param name="value">The value to validate. </param>
		/// <param name="isValid">
		///       <see langword="true" /> to indicate that the value passes validation; otherwise, <see langword="false" />. </param>
		// Token: 0x06003CAA RID: 15530 RVA: 0x000C44B3 File Offset: 0x000C26B3
		public ServerValidateEventArgs(string value, bool isValid)
		{
			this.isValid = isValid;
			this.value = value;
		}

		/// <summary>Gets the value to validate in the custom event handler for the <see cref="E:System.Web.UI.WebControls.CustomValidator.ServerValidate" /> event.</summary>
		/// <returns>The value to validate in the custom event handler for the <see cref="E:System.Web.UI.WebControls.CustomValidator.ServerValidate" /> event.</returns>
		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x06003CAB RID: 15531 RVA: 0x000C44C9 File Offset: 0x000C26C9
		public string Value
		{
			get
			{
				return this.value;
			}
		}

		/// <summary>Gets or sets whether the value specified by the <see cref="P:System.Web.UI.WebControls.ServerValidateEventArgs.Value" /> property passed validation.</summary>
		/// <returns>
		///     <see langword="true" /> to indicate that the value specified by the <see cref="P:System.Web.UI.WebControls.ServerValidateEventArgs.Value" /> property passed validation; otherwise, <see langword="false" />.</returns>
		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x06003CAC RID: 15532 RVA: 0x000C44D1 File Offset: 0x000C26D1
		// (set) Token: 0x06003CAD RID: 15533 RVA: 0x000C44D9 File Offset: 0x000C26D9
		public bool IsValid
		{
			get
			{
				return this.isValid;
			}
			set
			{
				this.isValid = value;
			}
		}

		// Token: 0x0400238F RID: 9103
		private bool isValid;

		// Token: 0x04002390 RID: 9104
		private string value;
	}
}
