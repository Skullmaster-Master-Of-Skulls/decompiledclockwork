using System;
using System.Collections;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Contains a collection of <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls used for editing the properties, layout, appearance, and behavior of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls. This class cannot be inherited. </summary>
	// Token: 0x02000539 RID: 1337
	public sealed class EditorPartCollection : ReadOnlyCollectionBase
	{
		/// <summary>Initializes an empty new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.EditorPartCollection" /> class.</summary>
		// Token: 0x06004445 RID: 17477 RVA: 0x000DCB5E File Offset: 0x000DAD5E
		public EditorPartCollection()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.EditorPartCollection" /> class by passing in an <see cref="T:System.Collections.ICollection" /> collection of <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls.</summary>
		/// <param name="editorParts">An <see cref="T:System.Collections.ICollection" /> of <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls. </param>
		// Token: 0x06004446 RID: 17478 RVA: 0x000E20CF File Offset: 0x000E02CF
		public EditorPartCollection(ICollection editorParts)
		{
			this.Initialize(null, editorParts);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.EditorPartCollection" /> class by passing in an <see cref="T:System.Web.UI.WebControls.WebParts.EditorPartCollection" /> collection of <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls, and an <see cref="T:System.Collections.ICollection" /> collection of additional <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls.</summary>
		/// <param name="existingEditorParts">An <see cref="T:System.Collections.ICollection" /> of existing <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls in a zone. </param>
		/// <param name="editorParts">An <see cref="T:System.Collections.ICollection" /> of <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls not in a zone, but created programmatically. </param>
		// Token: 0x06004447 RID: 17479 RVA: 0x000E20DF File Offset: 0x000E02DF
		public EditorPartCollection(EditorPartCollection existingEditorParts, ICollection editorParts)
		{
			this.Initialize(existingEditorParts, editorParts);
		}

		/// <summary>Returns a specific member of the collection according to a unique identifier.</summary>
		/// <param name="index">The index of a particular <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> in a collection. </param>
		/// <returns>An <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> at the specified index in the collection. </returns>
		// Token: 0x17001410 RID: 5136
		public EditorPart this[int index]
		{
			get
			{
				return (EditorPart)base.InnerList[index];
			}
		}

		// Token: 0x06004449 RID: 17481 RVA: 0x000DCC04 File Offset: 0x000DAE04
		internal int Add(EditorPart value)
		{
			return base.InnerList.Add(value);
		}

		/// <summary>Returns a value that indicates whether a particular control is in the collection.</summary>
		/// <param name="editorPart">The <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> being tested for its status as a member of the collection. </param>
		/// <returns>A Boolean value that indicates whether the <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> is in the collection.</returns>
		// Token: 0x0600444A RID: 17482 RVA: 0x00043A98 File Offset: 0x00041C98
		public bool Contains(EditorPart editorPart)
		{
			return base.InnerList.Contains(editorPart);
		}

		/// <summary>Copies the collection to an array of <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls.</summary>
		/// <param name="array">An <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> to contain the copied collection of controls. </param>
		/// <param name="index">The starting point in the array at which to place the collection contents. </param>
		// Token: 0x0600444B RID: 17483 RVA: 0x000DCC12 File Offset: 0x000DAE12
		public void CopyTo(EditorPart[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		/// <summary>Returns the position of a particular member of the collection.</summary>
		/// <param name="editorPart">An <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> that is a member of the collection. </param>
		/// <returns>An integer that corresponds to the index of an <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> control in the collection.</returns>
		// Token: 0x0600444C RID: 17484 RVA: 0x00043A8A File Offset: 0x00041C8A
		public int IndexOf(EditorPart editorPart)
		{
			return base.InnerList.IndexOf(editorPart);
		}

		// Token: 0x0600444D RID: 17485 RVA: 0x000E2104 File Offset: 0x000E0304
		private void Initialize(EditorPartCollection existingEditorParts, ICollection editorParts)
		{
			if (existingEditorParts != null)
			{
				foreach (object obj in existingEditorParts)
				{
					EditorPart editorPart = (EditorPart)obj;
					base.InnerList.Add(editorPart);
				}
			}
			if (editorParts != null)
			{
				foreach (object obj2 in editorParts)
				{
					if (obj2 == null)
					{
						throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "editorParts");
					}
					if (!(obj2 is EditorPart))
					{
						throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[] { "EditorPart" }), "editorParts");
					}
					base.InnerList.Add(obj2);
				}
			}
		}

		/// <summary>References a static, read-only, empty instance of the collection. </summary>
		// Token: 0x04002622 RID: 9762
		public static readonly EditorPartCollection Empty = new EditorPartCollection();
	}
}
