using System;

namespace NLog.Targets
{
	/// <summary>
	/// Colored console output color.
	/// </summary>
	/// <remarks>
	/// Note that this enumeration is defined to be binary compatible with 
	/// .NET 2.0 System.ConsoleColor + some additions
	/// </remarks>
	// Token: 0x0200014E RID: 334
	public enum ConsoleOutputColor
	{
		/// <summary>
		/// Black Color (#000000).
		/// </summary>
		// Token: 0x040002EA RID: 746
		Black,
		/// <summary>
		/// Dark blue Color (#000080).
		/// </summary>
		// Token: 0x040002EB RID: 747
		DarkBlue,
		/// <summary>
		/// Dark green Color (#008000).
		/// </summary>
		// Token: 0x040002EC RID: 748
		DarkGreen,
		/// <summary>
		/// Dark Cyan Color (#008080).
		/// </summary>
		// Token: 0x040002ED RID: 749
		DarkCyan,
		/// <summary>
		/// Dark Red Color (#800000).
		/// </summary>
		// Token: 0x040002EE RID: 750
		DarkRed,
		/// <summary>
		/// Dark Magenta Color (#800080).
		/// </summary>
		// Token: 0x040002EF RID: 751
		DarkMagenta,
		/// <summary>
		/// Dark Yellow Color (#808000).
		/// </summary>
		// Token: 0x040002F0 RID: 752
		DarkYellow,
		/// <summary>
		/// Gray Color (#C0C0C0).
		/// </summary>
		// Token: 0x040002F1 RID: 753
		Gray,
		/// <summary>
		/// Dark Gray Color (#808080).
		/// </summary>
		// Token: 0x040002F2 RID: 754
		DarkGray,
		/// <summary>
		/// Blue Color (#0000FF).
		/// </summary>
		// Token: 0x040002F3 RID: 755
		Blue,
		/// <summary>
		/// Green Color (#00FF00).
		/// </summary>
		// Token: 0x040002F4 RID: 756
		Green,
		/// <summary>
		/// Cyan Color (#00FFFF).
		/// </summary>
		// Token: 0x040002F5 RID: 757
		Cyan,
		/// <summary>
		/// Red Color (#FF0000).
		/// </summary>
		// Token: 0x040002F6 RID: 758
		Red,
		/// <summary>
		/// Magenta Color (#FF00FF).
		/// </summary>
		// Token: 0x040002F7 RID: 759
		Magenta,
		/// <summary>
		/// Yellow Color (#FFFF00).
		/// </summary>
		// Token: 0x040002F8 RID: 760
		Yellow,
		/// <summary>
		/// White Color (#FFFFFF).
		/// </summary>
		// Token: 0x040002F9 RID: 761
		White,
		/// <summary>
		/// Don't change the color.
		/// </summary>
		// Token: 0x040002FA RID: 762
		NoChange
	}
}
