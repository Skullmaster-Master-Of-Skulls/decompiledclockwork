using System;
using System.Collections.Generic;
using iTextSharp.text.error_messages;
using iTextSharp.text.factories;

namespace iTextSharp.text.pdf
{
	/// Page labels are used to identify each
	/// page visually on the screen or in print.
	/// @author  Paulo Soares (psoares@consiste.pt)
	// Token: 0x020002CC RID: 716
	public class PdfPageLabels
	{
		/// Creates a new PdfPageLabel with a default logical page 1
		// Token: 0x06001AD2 RID: 6866 RVA: 0x0009DF28 File Offset: 0x0009CF28
		public PdfPageLabels()
		{
			this.map = new Dictionary<int, PdfDictionary>();
			this.AddPageLabel(1, 0, null, 1);
		}

		/// Adds or replaces a page label.
		/// @param page the real page to start the numbering. First page is 1
		/// @param numberStyle the numbering style such as LOWERCASE_ROMAN_NUMERALS
		/// @param text the text to prefix the number. Can be <CODE>null</CODE> or empty
		/// @param firstPage the first logical page number
		// Token: 0x06001AD3 RID: 6867 RVA: 0x0009DF48 File Offset: 0x0009CF48
		public void AddPageLabel(int page, int numberStyle, string text, int firstPage)
		{
			if (page < 1 || firstPage < 1)
			{
				throw new ArgumentException(MessageLocalization.GetComposedMessage("in.a.page.label.the.page.numbers.must.be.greater.or.equal.to.1"));
			}
			PdfDictionary pdfDictionary = new PdfDictionary();
			if (numberStyle >= 0 && numberStyle < PdfPageLabels.numberingStyle.Length)
			{
				pdfDictionary.Put(PdfName.S, PdfPageLabels.numberingStyle[numberStyle]);
			}
			if (text != null)
			{
				pdfDictionary.Put(PdfName.P, new PdfString(text, "UnicodeBig"));
			}
			if (firstPage != 1)
			{
				pdfDictionary.Put(PdfName.ST, new PdfNumber(firstPage));
			}
			this.map[page - 1] = pdfDictionary;
		}

		/// Adds or replaces a page label. The first logical page has the default
		/// of 1.
		/// @param page the real page to start the numbering. First page is 1
		/// @param numberStyle the numbering style such as LOWERCASE_ROMAN_NUMERALS
		/// @param text the text to prefix the number. Can be <CODE>null</CODE> or empty
		// Token: 0x06001AD4 RID: 6868 RVA: 0x0009DFD3 File Offset: 0x0009CFD3
		public void AddPageLabel(int page, int numberStyle, string text)
		{
			this.AddPageLabel(page, numberStyle, text, 1);
		}

		/// Adds or replaces a page label. There is no text prefix and the first
		/// logical page has the default of 1.
		/// @param page the real page to start the numbering. First page is 1
		/// @param numberStyle the numbering style such as LOWERCASE_ROMAN_NUMERALS
		// Token: 0x06001AD5 RID: 6869 RVA: 0x0009DFDF File Offset: 0x0009CFDF
		public void AddPageLabel(int page, int numberStyle)
		{
			this.AddPageLabel(page, numberStyle, null, 1);
		}

		/// Adds or replaces a page label.
		// Token: 0x06001AD6 RID: 6870 RVA: 0x0009DFEB File Offset: 0x0009CFEB
		public void AddPageLabel(PdfPageLabels.PdfPageLabelFormat format)
		{
			this.AddPageLabel(format.physicalPage, format.numberStyle, format.prefix, format.logicalPage);
		}

		/// Removes a page label. The first page lagel can not be removed, only changed.
		/// @param page the real page to remove
		// Token: 0x06001AD7 RID: 6871 RVA: 0x0009E00B File Offset: 0x0009D00B
		public void RemovePageLabel(int page)
		{
			if (page <= 1)
			{
				return;
			}
			this.map.Remove(page - 1);
		}

		/// Gets the page label dictionary to insert into the document.
		/// @return the page label dictionary
		// Token: 0x06001AD8 RID: 6872 RVA: 0x0009E021 File Offset: 0x0009D021
		internal PdfDictionary GetDictionary(PdfWriter writer)
		{
			return PdfNumberTree.WriteTree<PdfDictionary>(this.map, writer);
		}

		/// Retrieves the page labels from a PDF as an array of String objects.
		/// @param reader a PdfReader object that has the page labels you want to retrieve
		/// @return  a String array or <code>null</code> if no page labels are present
		// Token: 0x06001AD9 RID: 6873 RVA: 0x0009E030 File Offset: 0x0009D030
		public static string[] GetPageLabels(PdfReader reader)
		{
			int numberOfPages = reader.NumberOfPages;
			PdfDictionary catalog = reader.Catalog;
			PdfDictionary pdfDictionary = (PdfDictionary)PdfReader.GetPdfObjectRelease(catalog.Get(PdfName.PAGELABELS));
			if (pdfDictionary == null)
			{
				return null;
			}
			string[] array = new string[numberOfPages];
			Dictionary<int, PdfObject> dictionary = PdfNumberTree.ReadTree(pdfDictionary);
			int num = 1;
			string text = "";
			char c = 'D';
			int i = 0;
			while (i < numberOfPages)
			{
				if (dictionary.ContainsKey(i))
				{
					PdfDictionary pdfDictionary2 = (PdfDictionary)PdfReader.GetPdfObjectRelease(dictionary[i]);
					if (pdfDictionary2.Contains(PdfName.ST))
					{
						num = ((PdfNumber)pdfDictionary2.Get(PdfName.ST)).IntValue;
					}
					else
					{
						num = 1;
					}
					if (pdfDictionary2.Contains(PdfName.P))
					{
						text = ((PdfString)pdfDictionary2.Get(PdfName.P)).ToUnicodeString();
					}
					if (pdfDictionary2.Contains(PdfName.S))
					{
						c = ((PdfName)pdfDictionary2.Get(PdfName.S)).ToString()[1];
					}
				}
				char c2 = c;
				if (c2 <= 'R')
				{
					if (c2 != 'A')
					{
						if (c2 != 'R')
						{
							goto IL_0112;
						}
						array[i] = text + RomanNumberFactory.GetUpperCaseString(num);
					}
					else
					{
						array[i] = text + RomanAlphabetFactory.GetUpperCaseString(num);
					}
				}
				else if (c2 != 'a')
				{
					if (c2 != 'r')
					{
						goto IL_0112;
					}
					array[i] = text + RomanNumberFactory.GetLowerCaseString(num);
				}
				else
				{
					array[i] = text + RomanAlphabetFactory.GetLowerCaseString(num);
				}
				IL_0174:
				num++;
				i++;
				continue;
				IL_0112:
				array[i] = text + num;
				goto IL_0174;
			}
			return array;
		}

		/// Retrieves the page labels from a PDF as an array of {@link PdfPageLabelFormat} objects.
		/// @param reader a PdfReader object that has the page labels you want to retrieve
		/// @return  a PdfPageLabelEntry array, containing an entry for each format change
		/// or <code>null</code> if no page labels are present
		// Token: 0x06001ADA RID: 6874 RVA: 0x0009E1C8 File Offset: 0x0009D1C8
		public static PdfPageLabels.PdfPageLabelFormat[] GetPageLabelFormats(PdfReader reader)
		{
			PdfDictionary catalog = reader.Catalog;
			PdfDictionary pdfDictionary = (PdfDictionary)PdfReader.GetPdfObjectRelease(catalog.Get(PdfName.PAGELABELS));
			if (pdfDictionary == null)
			{
				return null;
			}
			Dictionary<int, PdfObject> dictionary = PdfNumberTree.ReadTree(pdfDictionary);
			int[] array = new int[dictionary.Count];
			dictionary.Keys.CopyTo(array, 0);
			Array.Sort<int>(array);
			PdfPageLabels.PdfPageLabelFormat[] array2 = new PdfPageLabels.PdfPageLabelFormat[dictionary.Count];
			for (int i = 0; i < array.Length; i++)
			{
				int num = array[i];
				PdfDictionary pdfDictionary2 = (PdfDictionary)PdfReader.GetPdfObjectRelease(dictionary[num]);
				int num2;
				if (pdfDictionary2.Contains(PdfName.ST))
				{
					num2 = ((PdfNumber)pdfDictionary2.Get(PdfName.ST)).IntValue;
				}
				else
				{
					num2 = 1;
				}
				string text;
				if (pdfDictionary2.Contains(PdfName.P))
				{
					text = ((PdfString)pdfDictionary2.Get(PdfName.P)).ToUnicodeString();
				}
				else
				{
					text = "";
				}
				int num3;
				if (pdfDictionary2.Contains(PdfName.S))
				{
					char c = ((PdfName)pdfDictionary2.Get(PdfName.S)).ToString()[1];
					char c2 = c;
					if (c2 <= 'R')
					{
						if (c2 == 'A')
						{
							num3 = 3;
							goto IL_013F;
						}
						if (c2 == 'R')
						{
							num3 = 1;
							goto IL_013F;
						}
					}
					else
					{
						if (c2 == 'a')
						{
							num3 = 4;
							goto IL_013F;
						}
						if (c2 == 'r')
						{
							num3 = 2;
							goto IL_013F;
						}
					}
					num3 = 0;
				}
				else
				{
					num3 = 5;
				}
				IL_013F:
				array2[i] = new PdfPageLabels.PdfPageLabelFormat(num + 1, num3, text, num2);
			}
			return array2;
		}

		/// Logical pages will have the form 1,2,3,...
		// Token: 0x040011DB RID: 4571
		public const int DECIMAL_ARABIC_NUMERALS = 0;

		/// Logical pages will have the form I,II,III,IV,...
		// Token: 0x040011DC RID: 4572
		public const int UPPERCASE_ROMAN_NUMERALS = 1;

		/// Logical pages will have the form i,ii,iii,iv,...
		// Token: 0x040011DD RID: 4573
		public const int LOWERCASE_ROMAN_NUMERALS = 2;

		/// Logical pages will have the form of uppercase letters
		/// (A to Z for the first 26 pages, AA to ZZ for the next 26, and so on)
		// Token: 0x040011DE RID: 4574
		public const int UPPERCASE_LETTERS = 3;

		/// Logical pages will have the form of uppercase letters
		/// (a to z for the first 26 pages, aa to zz for the next 26, and so on)
		// Token: 0x040011DF RID: 4575
		public const int LOWERCASE_LETTERS = 4;

		/// No logical page numbers are generated but fixed text may
		/// still exist
		// Token: 0x040011E0 RID: 4576
		public const int EMPTY = 5;

		/// Dictionary values to set the logical page styles
		// Token: 0x040011E1 RID: 4577
		internal static PdfName[] numberingStyle = new PdfName[]
		{
			PdfName.D,
			PdfName.R,
			new PdfName("r"),
			PdfName.A,
			new PdfName("a")
		};

		/// The sequence of logical pages. Will contain at least a value for page 1
		// Token: 0x040011E2 RID: 4578
		internal Dictionary<int, PdfDictionary> map;

		// Token: 0x020002CD RID: 717
		public class PdfPageLabelFormat
		{
			/// Creates a page label format.
			/// @param physicalPage the real page to start the numbering. First page is 1
			/// @param numberStyle the numbering style such as LOWERCASE_ROMAN_NUMERALS
			/// @param prefix the text to prefix the number. Can be <CODE>null</CODE> or empty
			/// @param logicalPage the first logical page number
			// Token: 0x06001ADC RID: 6876 RVA: 0x0009E388 File Offset: 0x0009D388
			public PdfPageLabelFormat(int physicalPage, int numberStyle, string prefix, int logicalPage)
			{
				this.physicalPage = physicalPage;
				this.numberStyle = numberStyle;
				this.prefix = prefix;
				this.logicalPage = logicalPage;
			}

			// Token: 0x040011E3 RID: 4579
			public int physicalPage;

			// Token: 0x040011E4 RID: 4580
			public int numberStyle;

			// Token: 0x040011E5 RID: 4581
			public string prefix;

			// Token: 0x040011E6 RID: 4582
			public int logicalPage;
		}
	}
}
