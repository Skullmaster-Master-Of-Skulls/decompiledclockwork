using System;

namespace MailBee.AntiSpam
{
	/// <summary>
	/// Defines the available values for
	/// <see cref="P:MailBee.AntiSpam.BayesFilter.Algorithm">BayesFilter.Algorithm</see>
	/// property to specify the algorithm which should be used to calculate spam
	/// score of e-mail messages.
	/// </summary>
	// Token: 0x02000125 RID: 293
	public enum BayesAlgorithm
	{
		/// <summary>
		/// Use Graham algorithm (faster).
		/// </summary>
		// Token: 0x04000766 RID: 1894
		GrahamAlgorithm = 1,
		/// <summary>
		/// Use Chi-Square algorithm (more accurate).
		/// </summary>
		// Token: 0x04000767 RID: 1895
		ChiSquareAlgorithm
	}
}
