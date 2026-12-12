using System;

namespace System.ComponentModel.Design
{
	/// <summary>Specifies the type of object-bound smart tag with respect to how it was associated with the component.</summary>
	// Token: 0x020001A6 RID: 422
	public enum ComponentActionsType
	{
		/// <summary>Both types of smart tags.</summary>
		// Token: 0x04000927 RID: 2343
		All,
		/// <summary>Pull model smart tags only.</summary>
		// Token: 0x04000928 RID: 2344
		Component,
		/// <summary>Push model smart tags only.</summary>
		// Token: 0x04000929 RID: 2345
		Service
	}
}
