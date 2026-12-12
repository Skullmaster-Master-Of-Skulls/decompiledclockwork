using System;

namespace Spire.Xls
{
	/// <summary>
	/// Paper size type.
	/// </summary>
	// Token: 0x02000070 RID: 112
	public enum PaperSizeType
	{
		/// <summary>
		/// Represents paper size of 10 inches X 14 inches 
		/// </summary>
		// Token: 0x040002A2 RID: 674
		Paper10x14 = 16,
		/// <summary>
		///             Represents paper size of 11 inches X 17 inches 
		/// </summary>
		// Token: 0x040002A3 RID: 675
		Paper11x17,
		/// <summary>
		///             Represents A3 (297 mm x  420 mm) paper size.
		/// </summary>
		// Token: 0x040002A4 RID: 676
		PaperA3 = 8,
		/// <summary>
		///             Represents A4 (210 mm x  297 mm) paper size.
		/// </summary>
		// Token: 0x040002A5 RID: 677
		PaperA4,
		/// <summary>
		///             Represents A4 Small (210 mm x  297 mm) paper size.
		/// </summary>
		// Token: 0x040002A6 RID: 678
		PaperA4Small,
		/// <summary>
		///             Represents A5 (148 mm x  210 mm) paper size.
		/// </summary>
		// Token: 0x040002A7 RID: 679
		PaperA5,
		/// <summary>
		///             Represents B4 (250 mm x  353 mm) paper size.
		/// </summary>
		// Token: 0x040002A8 RID: 680
		PaperB4,
		/// <summary>
		///             Represents B5 (176 mm x  250 mm) paper size.
		/// </summary>
		// Token: 0x040002A9 RID: 681
		PaperB5,
		/// <summary>
		///             Represents C paper size.
		/// </summary>
		// Token: 0x040002AA RID: 682
		PaperCSheet = 24,
		/// <summary>
		///             Represents D paper size.
		/// </summary>
		// Token: 0x040002AB RID: 683
		PaperDSheet,
		/// <summary>
		///             Represents Envelope# 10 paper size(4-1/8 X 9-1/2 inches). 
		/// </summary>
		// Token: 0x040002AC RID: 684
		PaperEnvelope10 = 20,
		/// <summary>
		///             Represents Envelope# 11 paper size( (4-1/2 X 10-3/8 inches). 
		/// </summary>
		// Token: 0x040002AD RID: 685
		PaperEnvelope11,
		/// <summary>
		///             Represents Envelope# 12 paper size(4-3/4 X 11 inches). 
		/// </summary>
		// Token: 0x040002AE RID: 686
		PaperEnvelope12,
		/// <summary>
		///             Represents Envelope# 14 paper size(5 X 11-1/2 inches). 
		/// </summary>
		// Token: 0x040002AF RID: 687
		PaperEnvelope14,
		/// <summary>
		///             Represents Envelope# 9 paper size(3-7/8  X 8-7/8 inches). 
		/// </summary>
		// Token: 0x040002B0 RID: 688
		PaperEnvelope9 = 19,
		/// <summary>
		///             Represents B4 Envelope paper size (250 mm x 353 mm).
		/// </summary>
		// Token: 0x040002B1 RID: 689
		PaperEnvelopeB4 = 33,
		/// <summary>
		///             Represents B5 Envelope paper size (176 mm x 250 mm). 
		/// </summary>
		// Token: 0x040002B2 RID: 690
		PaperEnvelopeB5,
		/// <summary>
		///             Represents B6 Envelope paper size (176 mm x 125 mm). 
		/// </summary>
		// Token: 0x040002B3 RID: 691
		PaperEnvelopeB6,
		/// <summary>
		///             Represents C3 Envelope paper size (324 mm x 458 mm). 
		/// </summary>
		// Token: 0x040002B4 RID: 692
		PaperEnvelopeC3 = 29,
		/// <summary>
		///             Represents C4 Envelope paper size (229 mm x 324 mm). 
		/// </summary>
		// Token: 0x040002B5 RID: 693
		PaperEnvelopeC4,
		/// <summary>
		///             Represents C5 Envelope paper size (162 mm x 229 mm).  
		/// </summary>
		// Token: 0x040002B6 RID: 694
		PaperEnvelopeC5 = 28,
		/// <summary>
		///             Represents C6 Envelope paper size (114 mm x 162 mm). 
		/// </summary>
		// Token: 0x040002B7 RID: 695
		PaperEnvelopeC6 = 31,
		/// <summary>
		///             Represents C65 Envelope paper size (114 mm x 229 mm). 
		/// </summary>
		// Token: 0x040002B8 RID: 696
		PaperEnvelopeC65,
		/// <summary>
		///             Represents DL Envelope paper size (110 mm x 220 mm). 
		/// </summary>
		// Token: 0x040002B9 RID: 697
		PaperEnvelopeDL = 27,
		/// <summary>
		///             Represents Italy Envelope paper size (110 mm x 230 mm). 
		/// </summary>
		// Token: 0x040002BA RID: 698
		PaperEnvelopeItaly = 36,
		/// <summary>
		///             Represents Monarch Envelope paper size (3-7/8  X 7-1/2 inches). 
		/// </summary>
		// Token: 0x040002BB RID: 699
		PaperEnvelopeMonarch,
		/// <summary>
		///             Represents Personal Envelope paper size (3-5/8  X 6-1/2 inches). 
		/// </summary>
		// Token: 0x040002BC RID: 700
		PaperEnvelopePersonal,
		/// <summary>
		///             Represents E paper size.
		/// </summary>
		// Token: 0x040002BD RID: 701
		PaperEsheet = 26,
		/// <summary>
		///             Represents Executive paper size (7-1/2  X 10-1/2 inches).
		/// </summary>
		// Token: 0x040002BE RID: 702
		PaperExecutive = 7,
		/// <summary>
		///             Represents German Fanfold paper size (8-1/2  X 13 inches).
		/// </summary>
		// Token: 0x040002BF RID: 703
		PaperFanfoldLegalGerman = 41,
		/// <summary>
		///             Represents German Standard Fanfold paper size (8-1/2  X 12 inches).
		/// </summary>
		// Token: 0x040002C0 RID: 704
		PaperFanfoldStdGerman = 40,
		/// <summary>
		///             Represents U.S. Standard Fanfold  paper size (14-7/8  X 11 inches).
		/// </summary>
		// Token: 0x040002C1 RID: 705
		PaperFanfoldUS = 39,
		/// <summary>
		///             Represents Folio paper size (8-1/2  X 13 inches).
		/// </summary>
		// Token: 0x040002C2 RID: 706
		PaperFolio = 14,
		/// <summary>
		///             Represents Ledger paper size (17  X 11 inches).
		/// </summary>
		// Token: 0x040002C3 RID: 707
		PaperLedger = 4,
		/// <summary>
		///             Represents Legal paper size (8-1/2  X 14 inches).
		/// </summary>
		// Token: 0x040002C4 RID: 708
		PaperLegal,
		/// <summary>
		///             Represents Letter paper size (8-1/2  X 11 inches).
		/// </summary>
		// Token: 0x040002C5 RID: 709
		PaperLetter = 1,
		/// <summary>
		///             Represents Letter Small paper size.
		/// </summary>
		// Token: 0x040002C6 RID: 710
		PaperLetterSmall,
		/// <summary>
		///             Represents Note paper size.
		/// </summary>
		// Token: 0x040002C7 RID: 711
		PaperNote = 18,
		/// <summary>
		///             Represents Quarto paper size(215 mm x 275 mm).
		/// </summary>
		// Token: 0x040002C8 RID: 712
		PaperQuarto = 15,
		/// <summary>
		///             Represents Statement paper size(5-1/2  X 8-1/2 inches).
		/// </summary>
		// Token: 0x040002C9 RID: 713
		PaperStatement = 6,
		/// <summary>
		///             Represents Tabloid paper size(11 X 17 inches).
		/// </summary>
		// Token: 0x040002CA RID: 714
		PaperTabloid = 3,
		/// <summary>
		///             Represents User paper size.
		/// </summary>
		// Token: 0x040002CB RID: 715
		PaperUser = 256,
		/// <summary>
		/// Represents ISO B4 paper size(250 mm by 353 mm).
		/// </summary>
		// Token: 0x040002CC RID: 716
		ISOB4 = 42,
		/// <summary>
		/// Represents Japanese double postcard(200 mm by 148 mm).
		/// </summary>
		// Token: 0x040002CD RID: 717
		JapaneseDoublePostcard,
		/// <summary>
		/// Represents Standard paper(9 in. by 11 in.).
		/// </summary>
		// Token: 0x040002CE RID: 718
		StandardPaper9By11,
		/// <summary>
		/// Represents Standard paper(10 in. by 11 in.).
		/// </summary>
		// Token: 0x040002CF RID: 719
		StandardPaper10By11,
		/// <summary>
		/// Represents Standard paper(15 in. by 11 in.).
		/// </summary>
		// Token: 0x040002D0 RID: 720
		StandardPaper15By11,
		/// <summary>
		/// Represents Invite envelope (220 mm by 220 mm).
		/// </summary>
		// Token: 0x040002D1 RID: 721
		InviteEnvelope,
		/// <summary>
		/// Represents Letter extra paper (9.275 in. by 12 in.).
		/// </summary>
		// Token: 0x040002D2 RID: 722
		LetterExtraPaper9275By12 = 50,
		/// <summary>
		/// Represents Legal extra paper (9.275 in. by 15 in.).
		/// </summary>
		// Token: 0x040002D3 RID: 723
		LegalExtraPaper9275By15,
		/// <summary>
		/// Represents Tabloid extra paper (11.69 in. by 18 in.).
		/// </summary>
		// Token: 0x040002D4 RID: 724
		TabloidExtraPaper,
		/// <summary>
		/// Represents A4 extra paper (236 mm by 322 mm).
		/// </summary>
		// Token: 0x040002D5 RID: 725
		A4ExtraPaper,
		/// <summary>
		/// Represents Letter transverse paper (8.275 in. by 11 in.).
		/// </summary>
		// Token: 0x040002D6 RID: 726
		LetterTransversePaper,
		/// <summary>
		/// Represents A4 transverse paper (210 mm by 297 mm).
		/// </summary>
		// Token: 0x040002D7 RID: 727
		A4TransversePaper,
		/// <summary>
		/// Represents Letter extra transverse paper (9.275 in. by 12 in.).
		/// </summary>
		// Token: 0x040002D8 RID: 728
		LetterExtraTransversePaper,
		/// <summary>
		/// Represents SuperA/SuperA/A4 paper (227 mm by 356 mm).
		/// </summary>
		// Token: 0x040002D9 RID: 729
		SuperASuperAA4Paper,
		/// <summary>
		/// Represents SuperB/SuperB/A3 paper (305 mm by 487 mm).
		/// </summary>
		// Token: 0x040002DA RID: 730
		SuperBSuperBA3Paper,
		/// <summary>
		/// Represents Letter plus paper (8.5 in. by 12.69 in.).
		/// </summary>
		// Token: 0x040002DB RID: 731
		LetterPlusPaper,
		/// <summary>
		/// Represents A4 plus paper (210 mm by 330 mm).
		/// </summary>
		// Token: 0x040002DC RID: 732
		A4PlusPaper,
		/// <summary>
		/// Represents A5 transverse paper (148 mm by 210 mm).
		/// </summary>
		// Token: 0x040002DD RID: 733
		A5TransversePaper,
		/// <summary>
		/// Represents JIS B5 transverse paper (182 mm by 257 mm).
		/// </summary>
		// Token: 0x040002DE RID: 734
		JISB5TransversePaper,
		/// <summary>
		/// Represents A3 extra paper (322 mm by 445 mm).
		/// </summary>
		// Token: 0x040002DF RID: 735
		A3ExtraPaper,
		/// <summary>
		/// Represents A5 extra paper (174 mm by 235 mm).
		/// </summary>
		// Token: 0x040002E0 RID: 736
		A5ExtraPpaper,
		/// <summary>
		/// Represents ISO B5 extra paper (201 mm by 276 mm).
		/// </summary>
		// Token: 0x040002E1 RID: 737
		ISOB5ExtraPaper,
		/// <summary>
		/// Represents A2 paper (420 mm by 594 mm).
		/// </summary>
		// Token: 0x040002E2 RID: 738
		A2Paper,
		/// <summary>
		/// Represents A3 transverse paper (297 mm by 420 mm).
		/// </summary>
		// Token: 0x040002E3 RID: 739
		A3TransversePaper,
		/// <summary>
		/// Represents A3 extra transverse paper (322 mm by 445 mm).
		/// </summary>
		// Token: 0x040002E4 RID: 740
		A3ExtraTransversePaper
	}
}
