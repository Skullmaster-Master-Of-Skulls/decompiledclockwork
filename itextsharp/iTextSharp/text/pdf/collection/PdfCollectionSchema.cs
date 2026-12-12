using System;

namespace iTextSharp.text.pdf.collection
{
	// Token: 0x0200005C RID: 92
	public class PdfCollectionSchema : PdfDictionary
	{
		/// Creates a Collection Schema dictionary.
		// Token: 0x060002B0 RID: 688 RVA: 0x0000CF0E File Offset: 0x0000BF0E
		public PdfCollectionSchema()
			: base(PdfName.COLLECTIONSCHEMA)
		{
		}

		/// Adds a Collection field to the Schema.
		/// @param name  the name of the collection field
		/// @param field a Collection Field
		// Token: 0x060002B1 RID: 689 RVA: 0x0000CF1B File Offset: 0x0000BF1B
		public void AddField(string name, PdfCollectionField field)
		{
			base.Put(new PdfName(name), field);
		}
	}
}
