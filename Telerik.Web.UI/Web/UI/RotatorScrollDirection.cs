using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This enum defines the available scroll directions for the RadRotator control.
	/// </summary>
	// Token: 0x02001A03 RID: 6659
	[Flags]
	public enum RotatorScrollDirection
	{
		/// <summary>
		/// Left scroll direction is used to create a horizontal rotator. Cannot be used together with Up or Down.
		/// </summary>
		// Token: 0x040048F5 RID: 18677
		Left = 1,
		/// <summary>
		/// Right scroll direction is used to create a horizontal rotator. Cannot be used together with Up or Down.
		/// </summary>
		// Token: 0x040048F6 RID: 18678
		Right = 2,
		/// <summary>
		/// Up scroll direction is used to create a vertical rotator. Cannot be used together with Left or Right.
		/// </summary>
		// Token: 0x040048F7 RID: 18679
		Up = 4,
		/// <summary>
		/// Down scroll direction is used to create a vertical rotator. Cannot be used together with Left or Right.
		/// </summary>
		// Token: 0x040048F8 RID: 18680
		Down = 8
	}
}
