using System;

namespace System.Web.UI
{
	// Token: 0x020002C0 RID: 704
	internal sealed class ResourceBasedLiteralControl : LiteralControl
	{
		// Token: 0x06001FE1 RID: 8161 RVA: 0x00065584 File Offset: 0x00063784
		internal ResourceBasedLiteralControl(TemplateControl tplControl, int offset, int size, bool fAsciiOnly)
		{
			if (offset < 0 || offset + size > tplControl.MaxResourceOffset)
			{
				throw new ArgumentException();
			}
			this._tplControl = tplControl;
			this._offset = offset;
			this._size = size;
			this._fAsciiOnly = fAsciiOnly;
			base.PreventAutoID();
			this.EnableViewState = false;
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06001FE2 RID: 8162 RVA: 0x000655D6 File Offset: 0x000637D6
		// (set) Token: 0x06001FE3 RID: 8163 RVA: 0x00065603 File Offset: 0x00063803
		public override string Text
		{
			get
			{
				if (this._size == 0)
				{
					return base.Text;
				}
				return StringResourceManager.ResourceToString(this._tplControl.StringResourcePointer, this._offset, this._size);
			}
			set
			{
				this._size = 0;
				base.Text = value;
			}
		}

		// Token: 0x06001FE4 RID: 8164 RVA: 0x00065613 File Offset: 0x00063813
		protected internal override void Render(HtmlTextWriter output)
		{
			if (this._size == 0)
			{
				base.Render(output);
				return;
			}
			output.WriteUTF8ResourceString(this._tplControl.StringResourcePointer, this._offset, this._size, this._fAsciiOnly);
		}

		// Token: 0x04001AB6 RID: 6838
		private TemplateControl _tplControl;

		// Token: 0x04001AB7 RID: 6839
		private int _offset;

		// Token: 0x04001AB8 RID: 6840
		private int _size;

		// Token: 0x04001AB9 RID: 6841
		private bool _fAsciiOnly;
	}
}
