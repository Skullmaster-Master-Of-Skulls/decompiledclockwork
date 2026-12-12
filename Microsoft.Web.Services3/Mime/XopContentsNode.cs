using System;
using System.IO;
using System.Xml;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000F5 RID: 245
	public class XopContentsNode : XmlText
	{
		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x00020F4D File Offset: 0x0001FF4D
		// (set) Token: 0x06000798 RID: 1944 RVA: 0x00020F55 File Offset: 0x0001FF55
		public bool HideData
		{
			get
			{
				return this._hideData;
			}
			set
			{
				this._hideData = value;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x00020F5E File Offset: 0x0001FF5E
		// (set) Token: 0x0600079A RID: 1946 RVA: 0x00020F66 File Offset: 0x0001FF66
		public bool Locked
		{
			get
			{
				return this._lockContents;
			}
			set
			{
				this._lockContents = value;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x00020F6F File Offset: 0x0001FF6F
		internal XopNodeData XopNodeData
		{
			get
			{
				return this._nodeData;
			}
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00020F77 File Offset: 0x0001FF77
		internal XopContentsNode(string text, XopDocument document)
			: base(text, document)
		{
			this._nodeData = new XopNodeData(this);
			this._nodeData.SetAsString(text);
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00020F99 File Offset: 0x0001FF99
		internal XopContentsNode(byte[] bytes, XopDocument document)
			: base("", document)
		{
			this._nodeData = new XopNodeData(this);
			this._nodeData.SetAsBinary(bytes);
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00020FBF File Offset: 0x0001FFBF
		internal XopContentsNode(Stream stream, XopDocument document)
			: base("", document)
		{
			this._nodeData = new XopNodeData(this);
			this._nodeData.SetAsStream(stream);
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00020FE5 File Offset: 0x0001FFE5
		internal XopContentsNode(XopDocument document, string contentId)
			: base("", document)
		{
			this._nodeData = new XopNodeData(this);
			this._nodeData.SetAsXopStream(contentId);
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x0002100B File Offset: 0x0002000B
		// (set) Token: 0x060007A1 RID: 1953 RVA: 0x00021018 File Offset: 0x00020018
		public virtual byte[] BinaryData
		{
			get
			{
				return this._nodeData.GetBinary();
			}
			set
			{
				this._nodeData.SetAsBinary(value);
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x00021026 File Offset: 0x00020026
		// (set) Token: 0x060007A3 RID: 1955 RVA: 0x00021033 File Offset: 0x00020033
		public virtual Stream BinaryStream
		{
			get
			{
				return this._nodeData.GetStream();
			}
			set
			{
				this._nodeData.SetAsStream(value);
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x00021044 File Offset: 0x00020044
		// (set) Token: 0x060007A5 RID: 1957 RVA: 0x00021078 File Offset: 0x00020078
		public override string Data
		{
			get
			{
				if (this.HideData)
				{
					return "";
				}
				string @string = this._nodeData.GetString();
				base.Data = @string;
				return base.Data;
			}
			set
			{
				this._nodeData.SetAsString(value);
				base.Data = value;
			}
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x00021090 File Offset: 0x00020090
		public override void WriteTo(XmlWriter w)
		{
			XopPackageWriter xopPackageWriter = w as XopPackageWriter;
			if (w != null && xopPackageWriter != null && this._nodeData.Type != XopNodeData.DataType.String && w.WriteState == WriteState.Element)
			{
				xopPackageWriter.WriteBinaryNode(this);
				return;
			}
			base.WriteTo(w);
		}

		// Token: 0x040005FD RID: 1533
		private bool _hideData;

		// Token: 0x040005FE RID: 1534
		private bool _lockContents;

		// Token: 0x040005FF RID: 1535
		private XopNodeData _nodeData;
	}
}
