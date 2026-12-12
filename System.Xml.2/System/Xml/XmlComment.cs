using System;
using System.Xml.XPath;

namespace System.Xml
{
	/// <summary>Represents the content of an XML comment.</summary>
	// Token: 0x02000100 RID: 256
	public class XmlComment : XmlCharacterData
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlComment" /> class.</summary>
		/// <param name="comment">The content of the comment element.</param>
		/// <param name="doc">The parent XML document.</param>
		// Token: 0x06001197 RID: 4503 RVA: 0x00049F30 File Offset: 0x00048130
		protected internal XmlComment(string comment, XmlDocument doc)
			: base(comment, doc)
		{
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>For comment nodes, the value is <see langword="#comment" />.</returns>
		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06001198 RID: 4504 RVA: 0x00049F3A File Offset: 0x0004813A
		public override string Name
		{
			get
			{
				return this.OwnerDocument.strCommentName;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For comment nodes, the value is <see langword="#comment" />.</returns>
		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x00049F47 File Offset: 0x00048147
		public override string LocalName
		{
			get
			{
				return this.OwnerDocument.strCommentName;
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>For comment nodes, the value is XmlNodeType.Comment.</returns>
		// Token: 0x17000369 RID: 873
		// (get) Token: 0x0600119A RID: 4506 RVA: 0x00049F54 File Offset: 0x00048154
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Comment;
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <param name="deep">
		///       <see langword="true" /> to recursively clone the subtree under the specified node; <see langword="false" /> to clone only the node itself. Because comment nodes do not have children, the cloned node always includes the text content, regardless of the parameter setting. </param>
		/// <returns>The cloned node.</returns>
		// Token: 0x0600119B RID: 4507 RVA: 0x00049F57 File Offset: 0x00048157
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateComment(this.Data);
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x0600119C RID: 4508 RVA: 0x00049F6A File Offset: 0x0004816A
		public override void WriteTo(XmlWriter w)
		{
			w.WriteComment(this.Data);
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />. Because comment nodes do not have children, this method has no effect.</summary>
		/// <param name="w">The <see langword="XmlWriter" /> to which you want to save. </param>
		// Token: 0x0600119D RID: 4509 RVA: 0x00049F78 File Offset: 0x00048178
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x0600119E RID: 4510 RVA: 0x00049F7A File Offset: 0x0004817A
		internal override XPathNodeType XPNodeType
		{
			get
			{
				return XPathNodeType.Comment;
			}
		}
	}
}
