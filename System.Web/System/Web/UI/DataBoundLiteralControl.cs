using System;
using System.ComponentModel;
using System.Text;

namespace System.Web.UI
{
	/// <summary>Retains data-binding expressions and static literal text. This class cannot be inherited.</summary>
	// Token: 0x02000272 RID: 626
	[ToolboxItem(false)]
	public sealed class DataBoundLiteralControl : Control, ITextControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.DataBoundLiteralControl" /> class. </summary>
		/// <param name="staticLiteralsCount">Defines the size of the array to create for storing static literal strings.</param>
		/// <param name="dataBoundLiteralCount">Defines the size of the array to create for storing data-bound literal strings.</param>
		// Token: 0x06001DC4 RID: 7620 RVA: 0x00060761 File Offset: 0x0005E961
		public DataBoundLiteralControl(int staticLiteralsCount, int dataBoundLiteralCount)
		{
			this._staticLiterals = new string[staticLiteralsCount];
			this._dataBoundLiteral = new string[dataBoundLiteralCount];
			base.PreventAutoID();
		}

		/// <summary>Assigns a string value to an array containing static values.</summary>
		/// <param name="index">The position in an array at which to retain the <paramref name="s" /> parameter value.</param>
		/// <param name="s">A <see cref="T:System.String" /> containing the value for the data-bound expression.</param>
		// Token: 0x06001DC5 RID: 7621 RVA: 0x00060787 File Offset: 0x0005E987
		public void SetStaticString(int index, string s)
		{
			this._staticLiterals[index] = s;
		}

		/// <summary>Assigns a string value to an array containing data-bound values.</summary>
		/// <param name="index">The position in an array at which to retain the <paramref name="s" /> parameter value. </param>
		/// <param name="s">A <see cref="T:System.String" /> containing the value for the data-bound expression.</param>
		// Token: 0x06001DC6 RID: 7622 RVA: 0x00060792 File Offset: 0x0005E992
		public void SetDataBoundString(int index, string s)
		{
			this._dataBoundLiteral[index] = s;
			this._hasDataBoundStrings = true;
		}

		/// <summary>Gets the text content of the <see cref="T:System.Web.UI.DataBoundLiteralControl" /> object. </summary>
		/// <returns>A <see cref="T:System.String" /> that represents the text content of the <see cref="T:System.Web.UI.DataBoundLiteralControl" />.</returns>
		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06001DC7 RID: 7623 RVA: 0x000607A4 File Offset: 0x0005E9A4
		public string Text
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				int num = this._dataBoundLiteral.Length;
				for (int i = 0; i < this._staticLiterals.Length; i++)
				{
					if (this._staticLiterals[i] != null)
					{
						stringBuilder.Append(this._staticLiterals[i]);
					}
					if (i < num && this._dataBoundLiteral[i] != null)
					{
						stringBuilder.Append(this._dataBoundLiteral[i]);
					}
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06001DC8 RID: 7624 RVA: 0x0006080F File Offset: 0x0005EA0F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		// Token: 0x06001DC9 RID: 7625 RVA: 0x00060817 File Offset: 0x0005EA17
		protected override void LoadViewState(object savedState)
		{
			if (savedState != null)
			{
				this._dataBoundLiteral = (string[])savedState;
				this._hasDataBoundStrings = true;
			}
		}

		// Token: 0x06001DCA RID: 7626 RVA: 0x0006082F File Offset: 0x0005EA2F
		protected override object SaveViewState()
		{
			if (!this._hasDataBoundStrings)
			{
				return null;
			}
			return this._dataBoundLiteral;
		}

		// Token: 0x06001DCB RID: 7627 RVA: 0x00060844 File Offset: 0x0005EA44
		protected internal override void Render(HtmlTextWriter output)
		{
			int num = this._dataBoundLiteral.Length;
			for (int i = 0; i < this._staticLiterals.Length; i++)
			{
				if (this._staticLiterals[i] != null)
				{
					output.Write(this._staticLiterals[i]);
				}
				if (i < num && this._dataBoundLiteral[i] != null)
				{
					output.Write(this._dataBoundLiteral[i]);
				}
			}
		}

		/// <summary>Gets or sets the text content of the <see cref="T:System.Web.UI.DataBoundLiteralControl" /> object.</summary>
		/// <returns>A <see cref="T:System.String" /> that represents the text content of the <see cref="T:System.Web.UI.DataBoundLiteralControl" />.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt to set the value is made.</exception>
		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06001DCC RID: 7628 RVA: 0x000608A1 File Offset: 0x0005EAA1
		// (set) Token: 0x06001DCD RID: 7629 RVA: 0x00010D64 File Offset: 0x0000EF64
		string ITextControl.Text
		{
			get
			{
				return this.Text;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x04001966 RID: 6502
		private string[] _staticLiterals;

		// Token: 0x04001967 RID: 6503
		private string[] _dataBoundLiteral;

		// Token: 0x04001968 RID: 6504
		private bool _hasDataBoundStrings;
	}
}
