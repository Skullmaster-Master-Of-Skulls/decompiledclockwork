using System;
using iTextSharp.text.error_messages;

namespace iTextSharp.text.pdf.collection
{
	// Token: 0x02000461 RID: 1121
	public class PdfCollectionItem : PdfDictionary
	{
		/// Constructs a Collection Item that can be added to a PdfFileSpecification.
		// Token: 0x06002622 RID: 9762 RVA: 0x000E6460 File Offset: 0x000E5460
		public PdfCollectionItem(PdfCollectionSchema schema)
			: base(PdfName.COLLECTIONITEM)
		{
			this.schema = schema;
		}

		/// Sets the value of the collection item.
		/// @param value
		// Token: 0x06002623 RID: 9763 RVA: 0x000E6474 File Offset: 0x000E5474
		public void AddItem(string key, string value)
		{
			PdfName pdfName = new PdfName(key);
			PdfCollectionField pdfCollectionField = (PdfCollectionField)this.schema.Get(pdfName);
			base.Put(pdfName, pdfCollectionField.GetValue(value));
		}

		/// Sets the value of the collection item.
		/// @param value
		// Token: 0x06002624 RID: 9764 RVA: 0x000E64A8 File Offset: 0x000E54A8
		public void AddItem(string key, PdfString value)
		{
			PdfName pdfName = new PdfName(key);
			PdfCollectionField pdfCollectionField = (PdfCollectionField)this.schema.Get(pdfName);
			if (pdfCollectionField.fieldType == 0)
			{
				base.Put(pdfName, value);
			}
		}

		/// Sets the value of the collection item.
		/// @param value
		// Token: 0x06002625 RID: 9765 RVA: 0x000E64E0 File Offset: 0x000E54E0
		public void AddItem(string key, PdfDate d)
		{
			PdfName pdfName = new PdfName(key);
			PdfCollectionField pdfCollectionField = (PdfCollectionField)this.schema.Get(pdfName);
			if (pdfCollectionField.fieldType == 1)
			{
				base.Put(pdfName, d);
			}
		}

		/// Sets the value of the collection item.
		/// @param value
		// Token: 0x06002626 RID: 9766 RVA: 0x000E6518 File Offset: 0x000E5518
		public void AddItem(string key, PdfNumber n)
		{
			PdfName pdfName = new PdfName(key);
			PdfCollectionField pdfCollectionField = (PdfCollectionField)this.schema.Get(pdfName);
			if (pdfCollectionField.fieldType == 2)
			{
				base.Put(pdfName, n);
			}
		}

		/// Sets the value of the collection item.
		/// @param value
		// Token: 0x06002627 RID: 9767 RVA: 0x000E654F File Offset: 0x000E554F
		public void AddItem(string key, DateTime c)
		{
			this.AddItem(key, new PdfDate(c));
		}

		/// Sets the value of the collection item.
		/// @param value
		// Token: 0x06002628 RID: 9768 RVA: 0x000E655E File Offset: 0x000E555E
		public void AddItem(string key, int i)
		{
			this.AddItem(key, new PdfNumber(i));
		}

		/// Sets the value of the collection item.
		/// @param value
		// Token: 0x06002629 RID: 9769 RVA: 0x000E656D File Offset: 0x000E556D
		public void AddItem(string key, float f)
		{
			this.AddItem(key, new PdfNumber(f));
		}

		/// Sets the value of the collection item.
		/// @param value
		// Token: 0x0600262A RID: 9770 RVA: 0x000E657C File Offset: 0x000E557C
		public void AddItem(string key, double d)
		{
			this.AddItem(key, new PdfNumber(d));
		}

		/// Adds a prefix for the Collection item.
		/// You can only use this method after you have set the value of the item.
		/// @param prefix    a prefix
		// Token: 0x0600262B RID: 9771 RVA: 0x000E658C File Offset: 0x000E558C
		public void SetPrefix(string key, string prefix)
		{
			PdfName pdfName = new PdfName(key);
			PdfObject pdfObject = base.Get(pdfName);
			if (pdfObject == null)
			{
				throw new InvalidOperationException(MessageLocalization.GetComposedMessage("you.must.set.a.value.before.adding.a.prefix"));
			}
			PdfDictionary pdfDictionary = new PdfDictionary(PdfName.COLLECTIONSUBITEM);
			pdfDictionary.Put(PdfName.D, pdfObject);
			pdfDictionary.Put(PdfName.P, new PdfString(prefix, "UnicodeBig"));
			base.Put(pdfName, pdfDictionary);
		}

		/// The PdfCollectionSchema with the names and types of the items. 
		// Token: 0x04001A7A RID: 6778
		internal PdfCollectionSchema schema;
	}
}
