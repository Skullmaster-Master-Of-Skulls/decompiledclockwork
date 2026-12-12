using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the ButtonType of the Facebook standard button.
	/// </summary>
	/// <remarks>
	/// If both a FacebookLike and FacebookSend buttons are present in the collection Facebook automatically combines them in a new, bigger button even if they are not adjacent.
	/// </remarks>
	// Token: 0x02000F04 RID: 3844
	public enum FacebookNetType
	{
		/// <summary>
		/// Creates a Share button
		/// </summary>
		/// <value>Numeric value is 0</value>
		// Token: 0x04002A05 RID: 10757
		FacebookShare,
		/// <summary>
		/// Creates a Like button
		/// </summary>
		/// <value>Numeric value is 1</value>
		// Token: 0x04002A06 RID: 10758
		FacebookLike,
		/// <summary>
		/// Creates a Send button
		/// </summary>
		/// <value>Numeric value is 2</value>
		// Token: 0x04002A07 RID: 10759
		FacebookSend,
		/// <summary>
		/// Creates a Recommend button
		/// </summary>
		/// <value>Numeric value is 3</value>
		// Token: 0x04002A08 RID: 10760
		FacebookRecommend
	}
}
