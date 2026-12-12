using System;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000173 RID: 371
	public class EncryptionReference
	{
		// Token: 0x06000B94 RID: 2964 RVA: 0x0003278C File Offset: 0x0003178C
		public EncryptionReference(string reference)
		{
			if (reference == null)
			{
				throw new ArgumentNullException("reference");
			}
			this._reference = reference;
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x000327E4 File Offset: 0x000317E4
		public EncryptionReference(string reference, string type)
		{
			if (reference == null)
			{
				throw new ArgumentNullException("reference");
			}
			if (type == null && type.Length == 0)
			{
				throw new ArgumentNullException("type");
			}
			if (type != "http://www.w3.org/2001/04/xmlenc#Content" && type != "http://www.w3.org/2001/04/xmlenc#Element")
			{
				throw new ArgumentException(SR.GetString("WSE540", new object[] { "http://www.w3.org/2001/04/xmlenc#Content", "http://www.w3.org/2001/04/xmlenc#Element" }));
			}
			this._reference = reference;
			this._type = type;
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000B96 RID: 2966 RVA: 0x00032899 File Offset: 0x00031899
		internal string Id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000B97 RID: 2967 RVA: 0x000328A1 File Offset: 0x000318A1
		public string Reference
		{
			get
			{
				return this._reference;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000B98 RID: 2968 RVA: 0x000328A9 File Offset: 0x000318A9
		// (set) Token: 0x06000B99 RID: 2969 RVA: 0x000328C4 File Offset: 0x000318C4
		public string Type
		{
			get
			{
				if (this._type == null)
				{
					this._type = "http://www.w3.org/2001/04/xmlenc#Content";
				}
				return this._type;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Type");
				}
				if (value != "http://www.w3.org/2001/04/xmlenc#Content" && value != "http://www.w3.org/2001/04/xmlenc#Element")
				{
					throw new ArgumentException(SR.GetString("WSE540", new object[] { "http://www.w3.org/2001/04/xmlenc#Content", "http://www.w3.org/2001/04/xmlenc#Element" }));
				}
				this._type = value;
			}
		}

		// Token: 0x0400073E RID: 1854
		private string _type = "http://www.w3.org/2001/04/xmlenc#Content";

		// Token: 0x0400073F RID: 1855
		private string _reference;

		// Token: 0x04000740 RID: 1856
		private string _id = "Enc-" + Guid.NewGuid().ToString();
	}
}
