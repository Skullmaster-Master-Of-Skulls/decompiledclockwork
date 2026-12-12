using System;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Represents a named, item that can be documented.</summary>
	// Token: 0x02000054 RID: 84
	public abstract class NamedItem : DocumentableItem
	{
		/// <summary>Gets or sets the name of the item.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the name of the item.</returns>
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600028F RID: 655 RVA: 0x0000AA16 File Offset: 0x00008C16
		// (set) Token: 0x06000290 RID: 656 RVA: 0x0000AA1E File Offset: 0x00008C1E
		[XmlAttribute("name")]
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x040002BB RID: 699
		private string name;
	}
}
