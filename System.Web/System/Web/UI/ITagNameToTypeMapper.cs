using System;
using System.Collections;

namespace System.Web.UI
{
	// Token: 0x02000304 RID: 772
	internal interface ITagNameToTypeMapper
	{
		// Token: 0x060023B8 RID: 9144
		Type GetControlType(string tagName, IDictionary attribs);
	}
}
