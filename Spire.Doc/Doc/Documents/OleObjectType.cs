using System;

namespace Spire.Doc.Documents
{
	/// <summary>
	/// defines the types of OLE object
	/// </summary>
	// Token: 0x020004DC RID: 1244
	public enum OleObjectType
	{
		/// <summary>
		/// Type is not defined
		/// </summary>
		// Token: 0x040032E9 RID: 13033
		Undefined,
		/// <summary>
		/// Adobe Acrobat Document. File has ".pdf" extension.
		/// </summary>
		// Token: 0x040032EA RID: 13034
		AdobeAcrobatDocument,
		/// <summary>
		/// Bitmap Image. File has ".png" extension.
		/// </summary>
		// Token: 0x040032EB RID: 13035
		BitmapImage,
		/// <summary>
		/// Media Clip
		/// </summary>
		// Token: 0x040032EC RID: 13036
		MediaClip,
		/// <summary>
		/// Equation
		/// </summary>
		// Token: 0x040032ED RID: 13037
		Equation,
		/// <summary>
		/// Graph Chart
		/// </summary>
		// Token: 0x040032EE RID: 13038
		GraphChart,
		/// <summary>
		/// Excel 97-2003 Worksheet. File has ".xls" extension
		/// </summary>
		// Token: 0x040032EF RID: 13039
		Excel_97_2003_Worksheet,
		/// <summary>
		/// Excel Binary Worksheet. File has ".xlsb" extension
		/// </summary>
		// Token: 0x040032F0 RID: 13040
		ExcelBinaryWorksheet,
		/// <summary>
		/// Excel chart. File has ".xls" extension
		/// </summary>
		// Token: 0x040032F1 RID: 13041
		ExcelChart,
		/// <summary>   
		/// Excel Macro-Enabled Worksheet. File has ".xlsm" extension.
		/// </summary>
		// Token: 0x040032F2 RID: 13042
		ExcelMacroWorksheet,
		/// <summary>
		/// Excel Worksheet. File has ".xlsx" extension.
		/// </summary>
		// Token: 0x040032F3 RID: 13043
		ExcelWorksheet,
		/// <summary>
		/// PowerPoint 97-2003 Presentation. File has ".ppt" extension.
		/// </summary>
		// Token: 0x040032F4 RID: 13044
		PowerPoint_97_2003_Presentation,
		/// <summary>
		/// PowerPoint 97-2003 Slide. File has ".sld" extension.
		/// </summary>
		// Token: 0x040032F5 RID: 13045
		PowerPoint_97_2003_Slide,
		/// <summary>
		/// PowerPoint Macro-Enabled Presentation. File has ".pptm" extension.
		/// </summary>
		// Token: 0x040032F6 RID: 13046
		PowerPointMacroPresentation,
		/// <summary>
		/// PowerPoint Macro-Enabled Slide. File has ".sldm" extension.
		/// </summary>
		// Token: 0x040032F7 RID: 13047
		PowerPointMacroSlide,
		/// <summary>
		/// PowerPoint Presentation. File has ".pptx" extension.
		/// </summary>
		// Token: 0x040032F8 RID: 13048
		PowerPointPresentation,
		/// <summary>
		/// PowerPoint Slide. File has ".sldx" extension.
		/// </summary>
		// Token: 0x040032F9 RID: 13049
		PowerPointSlide,
		/// <summary>
		/// Word 97-2003 Document. File has ".doc" extension.
		/// </summary>
		// Token: 0x040032FA RID: 13050
		Word_97_2003_Document,
		/// <summary>
		/// Word Document. File has ".docx" extension.
		/// </summary>
		// Token: 0x040032FB RID: 13051
		WordDocument,
		/// <summary>
		/// Word Macro-Enabled Document. File has ".docm" extension.
		/// </summary>
		// Token: 0x040032FC RID: 13052
		WordMacroDocument,
		/// <summary>
		/// Visio Deawing
		/// </summary>
		// Token: 0x040032FD RID: 13053
		VisioDrawing,
		/// <summary>
		/// MIDI Sequence
		/// </summary>
		// Token: 0x040032FE RID: 13054
		MIDISequence,
		/// <summary>
		/// OpenDocument Presentation
		/// </summary>
		// Token: 0x040032FF RID: 13055
		OpenDocumentPresentation,
		/// <summary>
		/// OpenDocument Spreadsheet
		/// </summary>
		// Token: 0x04003300 RID: 13056
		OpenDocumentSpreadsheet,
		/// <summary>
		/// OpenDocument Text
		/// </summary>
		// Token: 0x04003301 RID: 13057
		OpenDocumentText,
		/// <summary>
		/// OpenOffice.org 1.1 Spreadsheet
		/// </summary>
		// Token: 0x04003302 RID: 13058
		OpenOfficeSpreadsheet1_1,
		/// <summary>
		/// OpenOffice.org 1.1 Text
		/// </summary>
		// Token: 0x04003303 RID: 13059
		OpenOfficeText_1_1,
		/// <summary>
		/// Package
		/// </summary>
		// Token: 0x04003304 RID: 13060
		Package,
		/// <summary>
		/// Video Clip
		/// </summary>
		// Token: 0x04003305 RID: 13061
		VideoClip,
		/// <summary>
		/// Wave Sound
		/// </summary>
		// Token: 0x04003306 RID: 13062
		WaveSound,
		/// <summary>
		/// WordPad Document
		/// </summary>
		// Token: 0x04003307 RID: 13063
		WordPadDocument,
		/// <summary>
		/// OpenOffice spreadsheet
		/// </summary>
		// Token: 0x04003308 RID: 13064
		OpenOfficeSpreadsheet,
		/// <summary>
		/// OpenOffice Text
		/// </summary>
		// Token: 0x04003309 RID: 13065
		OpenOfficeText
	}
}
