using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Enumerates all the possible controls or element for decoration. The flags are accumulating, i.e. combinations between values are possible
	/// </summary>
	// Token: 0x020019EE RID: 6638
	[Flags]
	public enum FormDecoratorDecoratedControls
	{
		/// <summary>
		/// No control should be decorate
		/// </summary>
		// Token: 0x040048BF RID: 18623
		None = 0,
		/// <summary>
		/// Decorate checkboxes only
		/// </summary>
		// Token: 0x040048C0 RID: 18624
		CheckBoxes = 1,
		/// <summary>
		/// Decorate radio buttons form elements
		/// </summary>
		// Token: 0x040048C1 RID: 18625
		RadioButtons = 2,
		/// <summary>
		/// Decorate buttons elements. There are inputs[type=button,submit,reset] or button elements.
		/// </summary>
		// Token: 0x040048C2 RID: 18626
		Buttons = 4,
		/// <summary>
		/// Decorate browser scrollbar elements, where applicable - not all browsers support scrollbar decoration.
		/// </summary>
		// Token: 0x040048C3 RID: 18627
		Scrollbars = 8,
		/// <summary>
		/// Decorate input form elements that work with text. Most prominent representative is input[type=text]. Other types like password, search, url, file, etc. are decorated as well.
		/// </summary>
		// Token: 0x040048C4 RID: 18628
		Textbox = 16,
		/// <summary>
		/// Decorate textarea elements.
		/// </summary>
		// Token: 0x040048C5 RID: 18629
		Textarea = 32,
		/// <summary>
		/// Apply decoration to fieldsets
		/// </summary>
		// Token: 0x040048C6 RID: 18630
		Fieldset = 64,
		/// <summary>
		/// Decorate label elements
		/// </summary>
		// Token: 0x040048C7 RID: 18631
		Label = 128,
		/// <summary>
		/// Decorate H[4-6] heading elements.
		/// </summary>
		// Token: 0x040048C8 RID: 18632
		H4H5H6 = 256,
		/// <summary>
		/// Decorate select elements.
		/// </summary>
		// Token: 0x040048C9 RID: 18633
		Select = 512,
		/// <summary>
		/// Styling the decoration zone or the <html /> tag of the page
		/// </summary>
		// Token: 0x040048CA RID: 18634
		Zone = 1024,
		/// <summary>
		/// Allow styling of GridView, FormView and DetailsView
		/// </summary>
		// Token: 0x040048CB RID: 18635
		GridFormDetailsViews = 2048,
		/// <summary>
		/// Decorate a ValidationSummary control
		/// </summary>
		// Token: 0x040048CC RID: 18636
		ValidationSummary = 4096,
		/// <summary>
		/// Decorate the standard Login control
		/// </summary>
		// Token: 0x040048CD RID: 18637
		LoginControls = 8192,
		/// <summary>
		/// Choose default decoration. It includes checkboxes, radio buttons, button and scrollbars
		/// </summary>
		// Token: 0x040048CE RID: 18638
		Default = 15,
		/// <summary>
		/// Apply decoration to all applicable elements
		/// </summary>
		// Token: 0x040048CF RID: 18639
		All = 65535
	}
}
