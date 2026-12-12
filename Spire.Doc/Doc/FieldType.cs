using System;

namespace Spire.Doc
{
	/// <summary>
	/// Type of fields
	/// </summary>
	// Token: 0x020000A8 RID: 168
	public enum FieldType
	{
		/// <summary>
		///  Field type is not specified or unknown.
		/// </summary>
		// Token: 0x04000A01 RID: 2561
		FieldNone,
		/// <summary>
		/// Specifies that the field contains data created by an add-in. 
		/// </summary>
		// Token: 0x04000A02 RID: 2562
		FieldAddin = 81,
		/// <summary>
		///   Offset subsequent text within a line to the left, right, up or down. 
		/// </summary>
		// Token: 0x04000A03 RID: 2563
		FieldAdvance = 84,
		/// <summary>
		///  Prompt the user for text to assign to a bookmark. 
		/// </summary>
		// Token: 0x04000A04 RID: 2564
		FieldAsk = 38,
		/// <summary>
		/// The name of the document's author from Summary Info. 
		/// </summary>
		// Token: 0x04000A05 RID: 2565
		FieldAuthor = 17,
		/// <summary>
		/// Insert an automatic number. 
		/// </summary>
		// Token: 0x04000A06 RID: 2566
		FieldAutoNum = 54,
		/// <summary>
		///    Insert an automatic number in legal format. 
		/// </summary>
		// Token: 0x04000A07 RID: 2567
		FieldAutoNumLegal = 53,
		/// <summary>
		/// Insert an automatic number in outline format.
		/// </summary>
		// Token: 0x04000A08 RID: 2568
		FieldAutoNumOutline = 52,
		/// <summary>
		/// Insert an AutoText entry. 
		/// </summary>
		// Token: 0x04000A09 RID: 2569
		FieldAutoText = 79,
		/// <summary>
		///  Insert text based on style. 
		/// </summary>
		// Token: 0x04000A0A RID: 2570
		FieldAutoTextList = 89,
		/// <summary>
		/// Insert a delivery point barcode. 
		/// </summary>
		// Token: 0x04000A0B RID: 2571
		FieldBarCode = 63,
		/// <summary>
		/// The comments from Summary Info. 
		/// </summary>
		// Token: 0x04000A0C RID: 2572
		FieldComments = 19,
		/// <summary>
		/// Compares two values. 
		/// </summary>
		// Token: 0x04000A0D RID: 2573
		FieldCompare = 80,
		/// <summary>
		/// The date the document was created.
		/// </summary>
		// Token: 0x04000A0E RID: 2574
		FieldCreateDate = 21,
		/// <summary>
		/// Specifies data. 
		/// </summary>
		// Token: 0x04000A0F RID: 2575
		FieldData = 40,
		/// <summary>
		/// Insert data from an external database. 
		/// </summary>
		// Token: 0x04000A10 RID: 2576
		FieldDatabase = 78,
		/// <summary>
		/// Specified Today`s Date.
		/// </summary>
		// Token: 0x04000A11 RID: 2577
		FieldDate = 31,
		/// <summary>
		/// Specified Type as DDE. 
		/// </summary>
		// Token: 0x04000A12 RID: 2578
		FieldDDE = 45,
		/// <summary>
		/// Specified Type as DDEAuto. 
		/// </summary>
		// Token: 0x04000A13 RID: 2579
		FieldDDEAuto,
		/// <summary>
		///  Insert the value of the property
		/// </summary>
		// Token: 0x04000A14 RID: 2580
		FieldDocProperty = 85,
		/// <summary>
		/// Insert the value of the document variable. 
		/// </summary>
		// Token: 0x04000A15 RID: 2581
		FieldDocVariable = 64,
		/// <summary>
		/// The total document editing time. 
		/// </summary>
		// Token: 0x04000A16 RID: 2582
		FieldEditTime = 25,
		/// <summary>
		/// Specifies OLE embedded object.
		/// </summary>
		// Token: 0x04000A17 RID: 2583
		FieldEmbed = 58,
		/// <summary>
		/// Specified Empty Field.
		/// </summary>
		// Token: 0x04000A18 RID: 2584
		FieldEmpty = -1,
		/// <summary>
		/// Specifies Field Expression.
		/// </summary>
		// Token: 0x04000A19 RID: 2585
		FieldExpression = 34,
		/// <summary>
		///  The document's name.
		/// </summary>
		// Token: 0x04000A1A RID: 2586
		FieldFileName = 29,
		/// <summary>
		/// The size on disk of the active document. 
		/// </summary>
		// Token: 0x04000A1B RID: 2587
		FieldFileSize = 69,
		/// <summary>
		///  Prompt the user for text to insert in the document. 
		/// </summary>
		// Token: 0x04000A1C RID: 2588
		FieldFillIn = 39,
		/// <summary>
		/// Specifies Type as FootnoteRef.
		/// </summary>
		// Token: 0x04000A1D RID: 2589
		FieldFootnoteRef = 5,
		/// <summary>
		/// Specifies Check box control.
		/// </summary>
		// Token: 0x04000A1E RID: 2590
		FieldFormCheckBox = 71,
		/// <summary>
		/// Specifies Drop Down box control.
		/// </summary>
		// Token: 0x04000A1F RID: 2591
		FieldFormDropDown = 83,
		/// <summary>
		/// Specifies Text control.
		/// </summary>
		// Token: 0x04000A20 RID: 2592
		FieldFormTextInput = 70,
		/// <summary>
		///  Calculates the result of an expression.
		/// </summary>
		// Token: 0x04000A21 RID: 2593
		FieldFormula = 49,
		/// <summary>
		/// Specifies FieldGlossary.
		/// </summary>
		// Token: 0x04000A22 RID: 2594
		FieldGlossary = 47,
		/// <summary>
		/// Specifies GoToButton control.
		/// </summary>
		// Token: 0x04000A23 RID: 2595
		FieldGoToButton = 50,
		/// <summary>
		/// Specifies HTMLActiveX control.
		/// </summary>
		// Token: 0x04000A24 RID: 2596
		FieldHTMLActiveX = 91,
		/// <summary>
		/// Specifies Hyperlink control.
		/// </summary>
		// Token: 0x04000A25 RID: 2597
		FieldHyperlink = 88,
		/// <summary>
		/// Evaluate arguments conditionally. 
		/// </summary>
		// Token: 0x04000A26 RID: 2598
		FieldIf = 7,
		/// <summary>
		/// Specifies Type as Import.
		/// </summary>
		// Token: 0x04000A27 RID: 2599
		FieldImport = 55,
		/// <summary>
		/// Specifies Type as Export.
		/// </summary>
		// Token: 0x04000A28 RID: 2600
		FieldInclude = 36,
		/// <summary>
		/// Insert a picture from a file. 
		/// </summary>
		// Token: 0x04000A29 RID: 2601
		FieldIncludePicture = 67,
		/// <summary>
		/// Insert text from a file. 
		/// </summary>
		// Token: 0x04000A2A RID: 2602
		FieldIncludeText,
		/// <summary>
		/// Create an index. 
		/// </summary>
		// Token: 0x04000A2B RID: 2603
		FieldIndex = 8,
		/// <summary>
		///   Mark an index entry. 
		/// </summary>
		// Token: 0x04000A2C RID: 2604
		FieldIndexEntry = 4,
		/// <summary>
		/// Data from Summary Info. 
		/// </summary>
		// Token: 0x04000A2D RID: 2605
		FieldInfo = 14,
		/// <summary>
		/// The keywords from Summary Info. 
		/// </summary>
		// Token: 0x04000A2E RID: 2606
		FieldKeyWord = 18,
		/// <summary>
		/// Name of user who last saved the document. 
		/// </summary>
		// Token: 0x04000A2F RID: 2607
		FieldLastSavedBy = 20,
		/// <summary>
		/// Linked OLE2 object.
		/// </summary>
		// Token: 0x04000A30 RID: 2608
		FieldLink = 56,
		/// <summary>
		/// Insert an element in a list. 
		/// </summary>
		// Token: 0x04000A31 RID: 2609
		FieldListNum = 90,
		/// <summary>
		/// Run a macro. 
		/// </summary>
		// Token: 0x04000A32 RID: 2610
		FieldMacroButton = 51,
		/// <summary>
		/// Insert a mail merge field. 
		/// </summary>
		// Token: 0x04000A33 RID: 2611
		FieldMergeField = 59,
		/// <summary>
		/// The number of the current merge record.
		/// </summary>
		// Token: 0x04000A34 RID: 2612
		FieldMergeRec = 44,
		/// <summary>
		/// Merge record sequence number. 
		/// </summary>
		// Token: 0x04000A35 RID: 2613
		FieldMergeSeq = 75,
		/// <summary>
		/// Go to the next record in a mail merge. 
		/// </summary>
		// Token: 0x04000A36 RID: 2614
		FieldNext = 41,
		/// <summary>
		/// Conditionally go to the next record in a mail merge. 
		/// </summary>
		// Token: 0x04000A37 RID: 2615
		FieldNextIf,
		/// <summary>
		/// Insert the number of a footnote or endnote.
		/// </summary>
		// Token: 0x04000A38 RID: 2616
		FieldNoteRef = 72,
		/// <summary>
		/// The number of characters in the document. 
		/// </summary>
		// Token: 0x04000A39 RID: 2617
		FieldNumChars = 28,
		/// <summary>
		///  The number of pages in the document. 
		/// </summary>
		// Token: 0x04000A3A RID: 2618
		FieldNumPages = 26,
		/// <summary>
		/// The number of words in the document. 
		/// </summary>
		// Token: 0x04000A3B RID: 2619
		FieldNumWords,
		/// <summary>
		/// Represents an ActiveX control such as a command button etc.
		/// </summary>
		// Token: 0x04000A3C RID: 2620
		FieldOCX = 87,
		/// <summary>
		/// Insert the number of the current page. 
		/// </summary>
		// Token: 0x04000A3D RID: 2621
		FieldPage = 33,
		/// <summary>
		/// Insert the number of the page containing the specified bookmark. 
		/// </summary>
		// Token: 0x04000A3E RID: 2622
		FieldPageRef = 37,
		/// <summary>
		/// Download commands to a printer. 
		/// </summary>
		// Token: 0x04000A3F RID: 2623
		FieldPrint = 48,
		/// <summary>
		/// The date the document was last printed. 
		/// </summary>
		// Token: 0x04000A40 RID: 2624
		FieldPrintDate = 23,
		/// <summary>
		/// Stores data for documents converted from other file formats.
		/// </summary>
		// Token: 0x04000A41 RID: 2625
		FieldPrivate = 77,
		/// <summary>
		/// Insert literal text. 
		/// </summary>
		// Token: 0x04000A42 RID: 2626
		FieldQuote = 35,
		/// <summary>
		/// Insert the text marked by a bookmark. 
		/// </summary>
		// Token: 0x04000A43 RID: 2627
		FieldRef = 3,
		/// <summary>
		/// Create an index, table of contents, table of figures, and/or table of authorities by using multiple documents. 
		/// </summary>
		// Token: 0x04000A44 RID: 2628
		FieldRefDoc = 11,
		/// <summary>
		/// Insert the number of times the document has been saved. 
		/// </summary>
		// Token: 0x04000A45 RID: 2629
		FieldRevisionNum = 24,
		/// <summary>
		/// The date the document was last saved.
		/// </summary>
		// Token: 0x04000A46 RID: 2630
		FieldSaveDate = 22,
		/// <summary>
		/// Insert the number of the current section. 
		/// </summary>
		// Token: 0x04000A47 RID: 2631
		FieldSection = 65,
		/// <summary>
		/// Insert the total number of pages in the section. 
		/// </summary>
		// Token: 0x04000A48 RID: 2632
		FieldSectionPages,
		/// <summary>
		/// Insert an automatic sequence number. 
		/// </summary>
		// Token: 0x04000A49 RID: 2633
		FieldSequence = 12,
		/// <summary>
		/// Assign new text to a bookmark. 
		/// </summary>
		// Token: 0x04000A4A RID: 2634
		FieldSet = 6,
		/// <summary>
		/// Conditionally skip a record in a mail merge. 
		/// </summary>
		// Token: 0x04000A4B RID: 2635
		FieldSkipIf = 43,
		/// <summary>
		/// Insert the text from a like-style paragraph. 
		/// </summary>
		// Token: 0x04000A4C RID: 2636
		FieldStyleRef = 10,
		/// <summary>
		///  The document's subject from Summary Info. 
		/// </summary>
		// Token: 0x04000A4D RID: 2637
		FieldSubject = 16,
		/// <summary>
		///  The document's Subscriber from Summary Info. 
		/// </summary>
		// Token: 0x04000A4E RID: 2638
		FieldSubscriber = 82,
		/// <summary>
		///  Insert a special character
		/// </summary>
		// Token: 0x04000A4F RID: 2639
		FieldSymbol = 57,
		/// <summary>
		/// The name of the template attached to the document. 
		/// </summary>
		// Token: 0x04000A50 RID: 2640
		FieldTemplate = 30,
		/// <summary>
		///  The current time. 
		/// </summary>
		// Token: 0x04000A51 RID: 2641
		FieldTime = 32,
		/// <summary>
		/// The document's title from Summary Info. 
		/// </summary>
		// Token: 0x04000A52 RID: 2642
		FieldTitle = 15,
		/// <summary>
		/// Create a table of authorities. 
		/// </summary>
		// Token: 0x04000A53 RID: 2643
		FieldTOA = 73,
		/// <summary>
		/// Make a table of authorities entry. 
		/// </summary>
		// Token: 0x04000A54 RID: 2644
		FieldTOAEntry,
		/// <summary>
		/// Create a table of contents. 
		/// </summary>
		// Token: 0x04000A55 RID: 2645
		FieldTOC = 13,
		/// <summary>
		///  Make a table of contents entry. 
		/// </summary>
		// Token: 0x04000A56 RID: 2646
		FieldTOCEntry = 9,
		/// <summary>
		/// Address from Tools Options User Info. 
		/// </summary>
		// Token: 0x04000A57 RID: 2647
		FieldUserAddress = 62,
		/// <summary>
		/// Initials form Tools Options User Info. 
		/// </summary>
		// Token: 0x04000A58 RID: 2648
		FieldUserInitials = 61,
		/// <summary>
		///  Name from Tools Options User Info. 
		/// </summary>
		// Token: 0x04000A59 RID: 2649
		FieldUserName = 60,
		/// <summary>
		/// Specifies Type as Shape.
		/// </summary>
		// Token: 0x04000A5A RID: 2650
		FieldShape = 95,
		/// <summary>
		/// Specifies Type as BIDIOUTLINE.
		/// </summary>
		// Token: 0x04000A5B RID: 2651
		FieldBidiOutline = 92,
		/// <summary>
		/// Specifies AddressBlock
		/// </summary>
		// Token: 0x04000A5C RID: 2652
		FieldAddressBlock,
		/// <summary>
		///  Specifies Type as Unknown.
		/// </summary>
		// Token: 0x04000A5D RID: 2653
		FieldUnknown = 1000
	}
}
