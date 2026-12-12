using System;

namespace iTextSharp.text.xml.xmp
{
	/// An implementation of an XmpSchema.
	// Token: 0x02000633 RID: 1587
	public class DublinCoreSchema : XmpSchema
	{
		/// @param shorthand
		/// @throws IOException
		// Token: 0x060035AA RID: 13738 RVA: 0x0014C4F4 File Offset: 0x0014B4F4
		public DublinCoreSchema()
			: base("xmlns:dc=\"http://purl.org/dc/elements/1.1/\"")
		{
			this["dc:format"] = "application/pdf";
		}

		/// Adds a title.
		/// @param title
		// Token: 0x060035AB RID: 13739 RVA: 0x0014C514 File Offset: 0x0014B514
		public void AddTitle(string title)
		{
			base.SetProperty("dc:title", new XmpArray("rdf:Alt") { title });
		}

		/// Adds a description.
		/// @param desc
		// Token: 0x060035AC RID: 13740 RVA: 0x0014C540 File Offset: 0x0014B540
		public void AddDescription(string desc)
		{
			base.SetProperty("dc:description", new XmpArray("rdf:Alt") { desc });
		}

		/// Adds a subject.
		/// @param subject
		// Token: 0x060035AD RID: 13741 RVA: 0x0014C56C File Offset: 0x0014B56C
		public void AddSubject(string subject)
		{
			base.SetProperty("dc:subject", new XmpArray("rdf:Bag") { subject });
		}

		/// Adds a subject.
		/// @param subject array of subjects
		// Token: 0x060035AE RID: 13742 RVA: 0x0014C598 File Offset: 0x0014B598
		public void addSubject(string[] subject)
		{
			XmpArray xmpArray = new XmpArray("rdf:Bag");
			for (int i = 0; i < subject.Length; i++)
			{
				xmpArray.Add(subject[i]);
			}
			base.SetProperty("dc:subject", xmpArray);
		}

		/// Adds a single author.
		/// @param author
		// Token: 0x060035AF RID: 13743 RVA: 0x0014C5D4 File Offset: 0x0014B5D4
		public void AddAuthor(string author)
		{
			base.SetProperty("dc:creator", new XmpArray("rdf:Seq") { author });
		}

		/// Adds an array of authors.
		/// @param author
		// Token: 0x060035B0 RID: 13744 RVA: 0x0014C600 File Offset: 0x0014B600
		public void AddAuthor(string[] author)
		{
			XmpArray xmpArray = new XmpArray("rdf:Seq");
			for (int i = 0; i < author.Length; i++)
			{
				xmpArray.Add(author[i]);
			}
			base.SetProperty("dc:creator", xmpArray);
		}

		/// Adds a single publisher.
		/// @param publisher
		// Token: 0x060035B1 RID: 13745 RVA: 0x0014C63C File Offset: 0x0014B63C
		public void AddPublisher(string publisher)
		{
			base.SetProperty("dc:publisher", new XmpArray("rdf:Seq") { publisher });
		}

		/// Adds an array of publishers.
		/// @param publisher
		// Token: 0x060035B2 RID: 13746 RVA: 0x0014C668 File Offset: 0x0014B668
		public void AddPublisher(string[] publisher)
		{
			XmpArray xmpArray = new XmpArray("rdf:Seq");
			for (int i = 0; i < publisher.Length; i++)
			{
				xmpArray.Add(publisher[i]);
			}
			base.SetProperty("dc:publisher", xmpArray);
		}

		/// default namespace identifier
		// Token: 0x040023FD RID: 9213
		public const string DEFAULT_XPATH_ID = "dc";

		/// default namespace uri
		// Token: 0x040023FE RID: 9214
		public const string DEFAULT_XPATH_URI = "http://purl.org/dc/elements/1.1/";

		/// External Contributors to the resource (other than the authors). 
		// Token: 0x040023FF RID: 9215
		public const string CONTRIBUTOR = "dc:contributor";

		/// The extent or scope of the resource. 
		// Token: 0x04002400 RID: 9216
		public const string COVERAGE = "dc:coverage";

		/// The authors of the resource (listed in order of precedence, if significant). 
		// Token: 0x04002401 RID: 9217
		public const string CREATOR = "dc:creator";

		/// Date(s) that something interesting happened to the resource. 
		// Token: 0x04002402 RID: 9218
		public const string DATE = "dc:date";

		/// A textual description of the content of the resource. Multiple values may be present for different languages. 
		// Token: 0x04002403 RID: 9219
		public const string DESCRIPTION = "dc:description";

		/// The file format used when saving the resource. Tools and applications should set this property to the save format of the data. It may include appropriate qualifiers. 
		// Token: 0x04002404 RID: 9220
		public const string FORMAT = "dc:format";

		/// Unique identifier of the resource. 
		// Token: 0x04002405 RID: 9221
		public const string IDENTIFIER = "dc:identifier";

		/// An unordered array specifying the languages used in the resource. 
		// Token: 0x04002406 RID: 9222
		public const string LANGUAGE = "dc:language";

		/// Publishers. 
		// Token: 0x04002407 RID: 9223
		public const string PUBLISHER = "dc:publisher";

		/// Relationships to other documents. 
		// Token: 0x04002408 RID: 9224
		public const string RELATION = "dc:relation";

		/// Informal rights statement, selected by language. 
		// Token: 0x04002409 RID: 9225
		public const string RIGHTS = "dc:rights";

		/// Unique identifier of the work from which this resource was derived. 
		// Token: 0x0400240A RID: 9226
		public const string SOURCE = "dc:source";

		/// An unordered array of descriptive phrases or keywords that specify the topic of the content of the resource. 
		// Token: 0x0400240B RID: 9227
		public const string SUBJECT = "dc:subject";

		/// The title of the document, or the name given to the resource. Typically, it will be a name by which the resource is formally known. 
		// Token: 0x0400240C RID: 9228
		public const string TITLE = "dc:title";

		/// A document type; for example, novel, poem, or working paper. 
		// Token: 0x0400240D RID: 9229
		public const string TYPE = "dc:type";
	}
}
