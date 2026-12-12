using System;

namespace iTextSharp.text.xml.xmp
{
	/// An implementation of an XmpSchema.
	// Token: 0x02000631 RID: 1585
	public class XmpMMSchema : XmpSchema
	{
		/// @throws IOException
		// Token: 0x060035A7 RID: 13735 RVA: 0x0014C41F File Offset: 0x0014B41F
		public XmpMMSchema()
			: base("xmlns:xmpMM=\"http://ns.adobe.com/xap/1.0/mm/\"")
		{
		}

		/// default namespace identifier
		// Token: 0x040023EB RID: 9195
		public const string DEFAULT_XPATH_ID = "xmpMM";

		/// default namespace uri
		// Token: 0x040023EC RID: 9196
		public const string DEFAULT_XPATH_URI = "http://ns.adobe.com/xap/1.0/mm/";

		/// A reference to the original document from which this one is derived. It is a minimal reference; missing components can be assumed to be unchanged. For example, a new version might only need to specify the instance ID and version number of the previous version, or a rendition might only need to specify the instance ID and rendition class of the original. 
		// Token: 0x040023ED RID: 9197
		public const string DERIVEDFROM = "xmpMM:DerivedFrom";

		/// The common identifier for all versions and renditions of a document. 
		// Token: 0x040023EE RID: 9198
		public const string DOCUMENTID = "xmpMM:DocumentID";

		/// An ordered array of high-level user actions that resulted in this resource. It is intended to give human readers a general indication of the steps taken to make the changes from the previous version to this one. The list should be at an abstract level; it is not intended to be an exhaustive keystroke or other detailed history. 
		// Token: 0x040023EF RID: 9199
		public const string HISTORY = "xmpMM:History";

		/// A reference to the document as it was prior to becoming managed. It is set when a managed document is introduced to an asset management system that does not currently own it. It may or may not include references to different management systems. 
		// Token: 0x040023F0 RID: 9200
		public const string MANAGEDFROM = "xmpMM:ManagedFrom";

		/// The name of the asset management system that manages this resource. 
		// Token: 0x040023F1 RID: 9201
		public const string MANAGER = "xmpMM:Manager";

		/// A URI identifying the managed resource to the asset management system; the presence of this property is the formal indication that this resource is managed. The form and content of this URI is private to the asset management system. 
		// Token: 0x040023F2 RID: 9202
		public const string MANAGETO = "xmpMM:ManageTo";

		/// A URI that can be used to access information about the managed resource through a web browser. It might require a custom browser plugin. 
		// Token: 0x040023F3 RID: 9203
		public const string MANAGEUI = "xmpMM:ManageUI";

		/// Specifies a particular variant of the asset management system. The format of this property is private to the specific asset management system. 
		// Token: 0x040023F4 RID: 9204
		public const string MANAGERVARIANT = "xmpMM:ManagerVariant";

		/// The rendition class name for this resource.
		// Token: 0x040023F5 RID: 9205
		public const string RENDITIONCLASS = "xmpMM:RenditionClass";

		/// Can be used to provide additional rendition parameters that are too complex or verbose to encode in xmpMM: RenditionClass. 
		// Token: 0x040023F6 RID: 9206
		public const string RENDITIONPARAMS = "xmpMM:RenditionParams";

		/// The document version identifier for this resource. 
		// Token: 0x040023F7 RID: 9207
		public const string VERSIONID = "xmpMM:VersionID";

		/// The version history associated with this resource.
		// Token: 0x040023F8 RID: 9208
		public const string VERSIONS = "xmpMM:Versions";
	}
}
