using System;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Web.Globalization;

namespace System.Web.ModelBinding
{
	// Token: 0x02000624 RID: 1572
	internal sealed class DisplayAttributeAdapter
	{
		// Token: 0x06004EBE RID: 20158 RVA: 0x00111EEF File Offset: 0x001100EF
		public DisplayAttributeAdapter(DisplayAttribute displayAttribute)
		{
			if (displayAttribute == null)
			{
				throw new ArgumentNullException("displayAttribute");
			}
			this._displayAttribute = displayAttribute;
		}

		// Token: 0x06004EBF RID: 20159 RVA: 0x00111F0C File Offset: 0x0011010C
		public string GetDescription()
		{
			string text = this.GetLocalizedString(this._displayAttribute.Description);
			if (text == null)
			{
				text = this._displayAttribute.GetDescription();
			}
			return text;
		}

		// Token: 0x06004EC0 RID: 20160 RVA: 0x00111F3C File Offset: 0x0011013C
		public string GetShortName()
		{
			string text = this.GetLocalizedString(this._displayAttribute.ShortName);
			if (text == null)
			{
				text = this._displayAttribute.GetShortName();
			}
			return text;
		}

		// Token: 0x06004EC1 RID: 20161 RVA: 0x00111F6C File Offset: 0x0011016C
		public string GetPrompt()
		{
			string text = this.GetLocalizedString(this._displayAttribute.Prompt);
			if (text == null)
			{
				text = this._displayAttribute.GetPrompt();
			}
			return text;
		}

		// Token: 0x06004EC2 RID: 20162 RVA: 0x00111F9C File Offset: 0x0011019C
		public string GetName()
		{
			string text = this.GetLocalizedString(this._displayAttribute.Name);
			if (text == null)
			{
				text = this._displayAttribute.GetName();
			}
			return text;
		}

		// Token: 0x06004EC3 RID: 20163 RVA: 0x00111FCB File Offset: 0x001101CB
		public int? GetOrder()
		{
			return this._displayAttribute.GetOrder();
		}

		// Token: 0x06004EC4 RID: 20164 RVA: 0x00111FD8 File Offset: 0x001101D8
		private string GetLocalizedString(string name)
		{
			if (this._displayAttribute.ResourceType != null)
			{
				return null;
			}
			return StringLocalizerProviders.DataAnnotationStringLocalizerProvider.GetLocalizedString(Thread.CurrentThread.CurrentUICulture, name, new object[0]);
		}

		// Token: 0x04002A4C RID: 10828
		private DisplayAttribute _displayAttribute;
	}
}
