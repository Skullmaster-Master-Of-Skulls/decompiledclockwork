using System;
using System.Collections;
using System.Text;

namespace Telerik.Pdf
{
	/// <summary>
	///     A sub-section in a PDF file's cross-reference table.
	/// </summary>
	/// <remarks>
	///     The cross-reference table is described in section 3.4.3 of
	///     the PDF specification.
	/// </remarks>
	// Token: 0x0200167C RID: 5756
	internal class XRefSubSection
	{
		/// <summary>
		///     Creates a new blank sub-section, that initially contains no entries.
		/// </summary>
		// Token: 0x0600DE90 RID: 56976 RVA: 0x00309BFB File Offset: 0x00307DFB
		internal XRefSubSection()
		{
			this.entries = new ArrayList();
		}

		/// <summary>
		///     Adds an entry to the sub-section.
		/// </summary>
		// Token: 0x0600DE91 RID: 56977 RVA: 0x00309C0E File Offset: 0x00307E0E
		internal void Add(PdfObjectId objectId, long offset)
		{
			this.entries.Add(new XRefSubSection.Entry(objectId, offset));
		}

		/// <summary>
		///     Writes the cross reference sub-section to the passed PDF writer.
		/// </summary>
		// Token: 0x0600DE92 RID: 56978 RVA: 0x00309C28 File Offset: 0x00307E28
		internal void Write(PdfWriter writer)
		{
			string text = "{0:0000000000} {1:00000} {2}";
			if (writer.NewLine.Length == 1)
			{
				text += " ";
			}
			this.entries.Sort();
			int num = 0;
			PdfObjectId objectId = ((XRefSubSection.Entry)this.entries[this.entries.Count - 1]).objectId;
			int objectNumber = objectId.ObjectNumber;
			int num2 = objectNumber - num + 1;
			writer.Write(num);
			writer.WriteSpace();
			writer.WriteLine(num2);
			byte[] array = Encoding.ASCII.GetBytes(string.Format(text, 0, 65535, "f"));
			writer.WriteLine(array);
			foreach (object obj in this.entries)
			{
				XRefSubSection.Entry entry = (XRefSubSection.Entry)obj;
				Encoding ascii = Encoding.ASCII;
				string text2 = text;
				object obj2 = entry.offset;
				PdfObjectId objectId2 = entry.objectId;
				array = ascii.GetBytes(string.Format(text2, obj2, objectId2.GenerationNumber, "n"));
				writer.WriteLine(array);
			}
		}

		/// <summary>
		///     This entries contained in this subsection.
		/// </summary>
		// Token: 0x04004002 RID: 16386
		private ArrayList entries;

		/// <summary>
		///     Structure representing a single cross-reference entry.
		/// </summary>
		// Token: 0x0200167D RID: 5757
		private struct Entry : IComparable
		{
			// Token: 0x0600DE93 RID: 56979 RVA: 0x00309D64 File Offset: 0x00307F64
			internal Entry(PdfObjectId objectId, long offset)
			{
				this.objectId = objectId;
				this.offset = offset;
			}

			/// <summary>
			///     Implementation of IComparable.
			/// </summary>
			// Token: 0x0600DE94 RID: 56980 RVA: 0x00309D74 File Offset: 0x00307F74
			public int CompareTo(object obj)
			{
				int objectNumber = this.objectId.ObjectNumber;
				PdfObjectId pdfObjectId = ((XRefSubSection.Entry)obj).objectId;
				return objectNumber.CompareTo(pdfObjectId.ObjectNumber);
			}

			/// <summary>
			///     The object number and generation number.
			/// </summary>
			// Token: 0x04004003 RID: 16387
			internal PdfObjectId objectId;

			/// <summary>
			///     The number of bytes from the beginning of the file to
			///     the beginning of the object.
			/// </summary>
			// Token: 0x04004004 RID: 16388
			internal long offset;
		}
	}
}
