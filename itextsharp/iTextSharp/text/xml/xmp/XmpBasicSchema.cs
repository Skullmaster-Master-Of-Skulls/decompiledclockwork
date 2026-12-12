using System;

namespace iTextSharp.text.xml.xmp
{
	/// An implementation of an XmpSchema.
	// Token: 0x02000158 RID: 344
	public class XmpBasicSchema : XmpSchema
	{
		/// @param shorthand
		/// @throws IOException
		// Token: 0x06000C53 RID: 3155 RVA: 0x00043ABD File Offset: 0x00042ABD
		public XmpBasicSchema()
			: base("xmlns:xmp=\"http://ns.adobe.com/xap/1.0/\"")
		{
		}

		/// Adds the creatortool.
		/// @param creator
		// Token: 0x06000C54 RID: 3156 RVA: 0x00043ACA File Offset: 0x00042ACA
		public void AddCreatorTool(string creator)
		{
			this["xmp:CreatorTool"] = creator;
		}

		/// Adds the creation date.
		/// @param date
		// Token: 0x06000C55 RID: 3157 RVA: 0x00043AD8 File Offset: 0x00042AD8
		public void AddCreateDate(string date)
		{
			this["xmp:CreateDate"] = date;
		}

		/// Adds the modification date.
		/// @param date
		// Token: 0x06000C56 RID: 3158 RVA: 0x00043AE6 File Offset: 0x00042AE6
		public void AddModDate(string date)
		{
			this["xmp:ModifyDate"] = date;
		}

		/// Adds the meta data date.
		/// @param date
		// Token: 0x06000C57 RID: 3159 RVA: 0x00043AF4 File Offset: 0x00042AF4
		public void AddMetaDataDate(string date)
		{
			this["xmp:MetadataDate"] = date;
		}

		/// Adds the identifier.
		/// @param id
		// Token: 0x06000C58 RID: 3160 RVA: 0x00043B04 File Offset: 0x00042B04
		public void AddIdentifiers(string[] id)
		{
			XmpArray xmpArray = new XmpArray("rdf:Bag");
			for (int i = 0; i < id.Length; i++)
			{
				xmpArray.Add(id[i]);
			}
			base.SetProperty("xmp:Identifier", xmpArray);
		}

		/// Adds the nickname.
		/// @param name
		// Token: 0x06000C59 RID: 3161 RVA: 0x00043B3F File Offset: 0x00042B3F
		public void AddNickname(string name)
		{
			this["xmp:Nickname"] = name;
		}

		/// default namespace identifier
		// Token: 0x04000997 RID: 2455
		public const string DEFAULT_XPATH_ID = "xmp";

		/// default namespace uri
		// Token: 0x04000998 RID: 2456
		public const string DEFAULT_XPATH_URI = "http://ns.adobe.com/xap/1.0/";

		/// An unordered array specifying properties that were edited outside the authoring application. Each item should contain a single namespace and XPath separated by one ASCII space (U+0020). 
		// Token: 0x04000999 RID: 2457
		public const string ADVISORY = "xmp:Advisory";

		/// The base URL for relative URLs in the document content. If this document contains Internet links, and those links are relative, they are relative to this base URL. This property provides a standard way for embedded relative URLs to be interpreted by tools. Web authoring tools should set the value based on their notion of where URLs will be interpreted. 
		// Token: 0x0400099A RID: 2458
		public const string BASEURL = "xmp:BaseURL";

		/// The date and time the resource was originally created. 
		// Token: 0x0400099B RID: 2459
		public const string CREATEDATE = "xmp:CreateDate";

		/// The name of the first known tool used to create the resource. If history is present in the metadata, this value should be equivalent to that of xmpMM:History’s softwareAgent property. 
		// Token: 0x0400099C RID: 2460
		public const string CREATORTOOL = "xmp:CreatorTool";

		/// An unordered array of text strings that unambiguously identify the resource within a given context. 
		// Token: 0x0400099D RID: 2461
		public const string IDENTIFIER = "xmp:Identifier";

		/// The date and time that any metadata for this resource was last changed. 
		// Token: 0x0400099E RID: 2462
		public const string METADATADATE = "xmp:MetadataDate";

		/// The date and time the resource was last modified. 
		// Token: 0x0400099F RID: 2463
		public const string MODIFYDATE = "xmp:ModifyDate";

		/// A short informal name for the resource. 
		// Token: 0x040009A0 RID: 2464
		public const string NICKNAME = "xmp:Nickname";

		/// An alternative array of thumbnail images for a file, which can differ in characteristics such as size or image encoding. 
		// Token: 0x040009A1 RID: 2465
		public const string THUMBNAILS = "xmp:Thumbnails";
	}
}
