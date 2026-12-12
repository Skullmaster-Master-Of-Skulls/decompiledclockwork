using System;
using System.Collections;

namespace System.Web.UI.Design
{
	/// <summary>Represents a read-only collection of client script blocks that are contained within a Web Form or user control at design time. This class cannot be inherited.</summary>
	// Token: 0x02000011 RID: 17
	public sealed class ClientScriptItemCollection : ReadOnlyCollectionBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.ClientScriptItemCollection" /> class.</summary>
		/// <param name="clientScriptItems">An array of <see cref="T:System.Web.UI.Design.ClientScriptItem" /> elements used to initialize the collection.</param>
		// Token: 0x06000033 RID: 51 RVA: 0x000035F8 File Offset: 0x000017F8
		public ClientScriptItemCollection(ClientScriptItem[] clientScriptItems)
		{
			if (clientScriptItems != null)
			{
				foreach (ClientScriptItem clientScriptItem in clientScriptItems)
				{
					base.InnerList.Add(clientScriptItem);
				}
			}
		}
	}
}
