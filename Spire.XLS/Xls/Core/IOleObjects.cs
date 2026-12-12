using System;
using System.Collections.Generic;
using System.Drawing;

namespace Spire.Xls.Core
{
	// Token: 0x0200058E RID: 1422
	public interface IOleObjects : IList<IOleObject>
	{
		/// <summary>
		/// Adds new ole object to the collection.
		/// </summary>
		/// <param name="fileName">File name.</param>
		/// <param name="image">File image.</param>
		/// <param name="linkType">Link type.</param>
		// Token: 0x0600562E RID: 22062
		IOleObject Add(string fileName, Image image, OleLinkType linkType);
	}
}
