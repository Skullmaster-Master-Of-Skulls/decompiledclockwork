using System;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents fields flags enum.
	/// </summary>
	// Token: 0x020000A0 RID: 160
	[Flags]
	internal enum FieldFlags
	{
		/// <summary>
		/// Default field flag.
		/// </summary>
		// Token: 0x0400059F RID: 1439
		Default = 0,
		/// <summary>
		/// If set, the user may not change the value of the field. Any associated widget annotations 
		/// will not interact with the user; that is, they will not respond to mouse clicks or 
		/// change their appearance in response to mouse motions. This flag is useful 
		/// for fields whose values are computed or imported from a database.
		/// </summary>
		// Token: 0x040005A0 RID: 1440
		ReadOnly = 1,
		/// <summary>
		/// If set, the field must have a value at the time it is exported by a submit-form action.
		/// </summary>
		// Token: 0x040005A1 RID: 1441
		Required = 2,
		/// <summary>
		/// If set, the field must not be exported by a submit-form action
		/// </summary>
		// Token: 0x040005A2 RID: 1442
		NoExport = 4,
		/// <summary>
		/// If set, the field can contain multiple lines of text; 
		/// if clear, the fields text is restricted to a single line.
		/// </summary>
		// Token: 0x040005A3 RID: 1443
		Multiline = 4096,
		/// <summary>
		/// If set, the field is intended for entering a secure password that should not be 
		/// echoed visibly to the screen. Characters typed from the keyboard should instead 
		/// be echoed in some unreadable form, such as asterisks or bullet characters.
		/// </summary>
		// Token: 0x040005A4 RID: 1444
		Password = 8192,
		/// <summary>
		/// If set, the text entered in the field represents the pathname of a file whose 
		/// contents are to be submitted as the value of the field.
		/// </summary>
		// Token: 0x040005A5 RID: 1445
		FileSelect = 1048576,
		/// <summary>
		/// If set, text entered in the field is not spell-checked.
		/// </summary>
		// Token: 0x040005A6 RID: 1446
		DoNotSpellCheck = 4194304,
		/// <summary>
		/// If set, the field does not scroll (horizontally for single-line fields, vertically 
		/// for multiple-line fields) to accommodate more text than fits within its annotation 
		/// rectangle. Once the field is full, no further text is accepted.
		/// </summary>
		// Token: 0x040005A7 RID: 1447
		DoNotScroll = 8388608,
		/// <summary>
		/// Meaningful only if the MaxLen entry is present in the text field dictionary and if 
		/// the Multiline, Password, and FileSelect flags are clear. If set, the field is 
		/// automatically divided into as many equally spaced positions, or combs, as the 
		/// value of MaxLen, and the text is laid out into those combs.
		/// </summary>
		// Token: 0x040005A8 RID: 1448
		Comb = 16777216,
		/// <summary>
		/// If set, the value of this field should be represented as a rich text string.
		/// If the field has a value, the RVentry of the field dictionary specifies 
		/// the rich text string.
		/// </summary>
		// Token: 0x040005A9 RID: 1449
		RichText = 33554432,
		/// <summary>
		/// If set, exactly one radio button must be selected at all times; clicking 
		/// the currently selected button has no effect. If clear, clicking the selected 
		/// button reselects it, leaving no button selected.
		/// </summary>
		// Token: 0x040005AA RID: 1450
		NoToggleToOff = 16384,
		/// <summary>
		/// If set, the field is a set of radio buttons; if clear, the field is a check box. 
		/// This flag is meaningful only if the Pushbutton flag is clear.
		/// </summary>
		// Token: 0x040005AB RID: 1451
		Radio = 32768,
		/// <summary>
		/// If set, the field is a pushbutton that does not retain a permanent value.
		/// </summary>
		// Token: 0x040005AC RID: 1452
		PushButton = 65536,
		/// <summary>
		/// If set, a group of radio buttons within a radio button field that use the same value 
		/// for the on state will turn on and off in unison; that is if one is checked, they 
		/// are all checked. If clear, the buttons are mutually exclusive.
		/// </summary>
		// Token: 0x040005AD RID: 1453
		RadiosInUnison = 33554432,
		/// <summary>
		/// If set, the field is a combo box; if clear, the field is a list box.
		/// </summary>
		// Token: 0x040005AE RID: 1454
		Combo = 131072,
		/// <summary>
		/// If set, the combo box includes an editable text box as well as a drop-down 
		/// list; if clear, it includes only a drop-down list. This flag is meaningful only 
		/// if the Combo flag is set.
		/// </summary>
		// Token: 0x040005AF RID: 1455
		Edit = 262144,
		/// <summary>
		/// If set, the fields option items should be sorted alphabetically. This flag 
		/// is intended for use by form authoring tools, not by PDF viewer applications.
		/// </summary>
		// Token: 0x040005B0 RID: 1456
		Sort = 524288,
		/// <summary>
		/// If set, more than one of the fields option items may be selected simultaneously; 
		/// if clear, no more than one item at a time may be selected.
		/// </summary>
		// Token: 0x040005B1 RID: 1457
		MultiSelect = 2097152,
		/// <summary>
		/// If set, the new value is committed as soon as a selection is made with the pointing 
		/// device. This option enables applications to perform an action once a selection is 
		/// made, without requiring the user to exit the field. If clear, the new value is not 
		/// committed until the user exits the field.
		/// </summary>
		// Token: 0x040005B2 RID: 1458
		CommitOnSelChange = 67108864
	}
}
