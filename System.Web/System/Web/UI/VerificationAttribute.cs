using System;

namespace System.Web.UI
{
	/// <summary>Defines the metadata attribute of a Web content accessibility rule. This class cannot be inherited. </summary>
	// Token: 0x02000325 RID: 805
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = true)]
	public sealed class VerificationAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.VerificationAttribute" /> class with accessibility guideline, checkpoint, reporting level, checkpoint priority, and error message.</summary>
		/// <param name="guideline">The accessibility guideline the verification rule describes.</param>
		/// <param name="checkpoint">The checkpoint within the guideline.</param>
		/// <param name="reportLevel">One of the <see cref="T:System.Web.UI.VerificationReportLevel" /> values.</param>
		/// <param name="priority">The priority of the checkpoint.</param>
		/// <param name="message">The message displayed when the verification rule is true.</param>
		// Token: 0x060025B3 RID: 9651 RVA: 0x0007C580 File Offset: 0x0007A780
		public VerificationAttribute(string guideline, string checkpoint, VerificationReportLevel reportLevel, int priority, string message)
			: this(guideline, checkpoint, reportLevel, priority, message, VerificationRule.Required, string.Empty, VerificationConditionalOperator.Equals, string.Empty, string.Empty)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.VerificationAttribute" /> class with accessibility guideline, checkpoint, reporting level, checkpoint priority, error message, <see cref="T:System.Web.UI.VerificationRule" />.value, and related conditional property.</summary>
		/// <param name="guideline">The accessibility guideline the verification rule describes.</param>
		/// <param name="checkpoint">The checkpoint within the guideline.</param>
		/// <param name="reportLevel">One of the <see cref="T:System.Web.UI.VerificationReportLevel" /> values.</param>
		/// <param name="priority">The priority of the checkpoint.</param>
		/// <param name="message">The message displayed when the verification rule is true.</param>
		/// <param name="rule">One of the <see cref="T:System.Web.UI.VerificationRule" />.values.</param>
		/// <param name="conditionalProperty">The left side of a conditional expression used to verify the accessibility rule.</param>
		// Token: 0x060025B4 RID: 9652 RVA: 0x0007C5AC File Offset: 0x0007A7AC
		public VerificationAttribute(string guideline, string checkpoint, VerificationReportLevel reportLevel, int priority, string message, VerificationRule rule, string conditionalProperty)
			: this(guideline, checkpoint, reportLevel, priority, message, rule, conditionalProperty, VerificationConditionalOperator.NotEquals, string.Empty, string.Empty)
		{
		}

		// Token: 0x060025B5 RID: 9653 RVA: 0x0007C5D8 File Offset: 0x0007A7D8
		internal VerificationAttribute(string guideline, string checkpoint, VerificationReportLevel reportLevel, int priority, string message, VerificationRule rule, string conditionalProperty, VerificationConditionalOperator conditionalOperator, string conditionalValue)
			: this(guideline, checkpoint, reportLevel, priority, message, rule, conditionalProperty, conditionalOperator, conditionalValue, string.Empty)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.VerificationAttribute" /> class with accessibility guideline, checkpoint, reporting level, checkpoint priority, error message, <see cref="T:System.Web.UI.VerificationRule" />.value, related conditional property, a related conditional property value, and a reference guideline URL.</summary>
		/// <param name="guideline">The accessibility guideline the verification rule describes.</param>
		/// <param name="checkpoint">The checkpoint within the guideline.</param>
		/// <param name="reportLevel">One of the <see cref="T:System.Web.UI.VerificationReportLevel" /> values.</param>
		/// <param name="priority">The priority of the checkpoint.</param>
		/// <param name="message">The message displayed when the verification rule is true.</param>
		/// <param name="rule">One of the <see cref="T:System.Web.UI.VerificationRule" />.values.</param>
		/// <param name="conditionalProperty">The left side of a conditional expression used to verify the accessibility rule.</param>
		/// <param name="conditionalOperator">One of the <see cref="T:System.Web.UI.VerificationConditionalOperator" /> values.</param>
		/// <param name="conditionalValue">The right hand side of a conditional expression used to verify the accessibility rule.</param>
		/// <param name="guidelineUrl">A reference URL for <paramref name="guideline" />.</param>
		// Token: 0x060025B6 RID: 9654 RVA: 0x0007C600 File Offset: 0x0007A800
		public VerificationAttribute(string guideline, string checkpoint, VerificationReportLevel reportLevel, int priority, string message, VerificationRule rule, string conditionalProperty, VerificationConditionalOperator conditionalOperator, string conditionalValue, string guidelineUrl)
		{
			this._guideline = guideline;
			this._checkpoint = checkpoint;
			this._reportLevel = reportLevel;
			this._priority = priority;
			this._message = message;
			this._rule = rule;
			this._conditionalProperty = conditionalProperty;
			this._conditionalOperator = conditionalOperator;
			this._conditionalValue = conditionalValue;
			this._guidelineUrl = guidelineUrl;
		}

		// Token: 0x060025B7 RID: 9655 RVA: 0x000497F0 File Offset: 0x000479F0
		private VerificationAttribute()
		{
		}

		/// <summary>Gets the guideline that used for accessibility checking.</summary>
		/// <returns>A string representing the guideline.</returns>
		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x060025B8 RID: 9656 RVA: 0x0007C660 File Offset: 0x0007A860
		public string Guideline
		{
			get
			{
				return this._guideline;
			}
		}

		/// <summary>Gets the accessibility checkpoint reference in the specified <see cref="P:System.Web.UI.VerificationAttribute.Guideline" /> property.</summary>
		/// <returns>A string representing the checkpoint reference. </returns>
		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x060025B9 RID: 9657 RVA: 0x0007C668 File Offset: 0x0007A868
		public string Checkpoint
		{
			get
			{
				return this._checkpoint;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.VerificationReportLevel" /> enumeration value indicating how the accessibility checkpoint is used.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.VerificationReportLevel" /> enumeration values.</returns>
		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x060025BA RID: 9658 RVA: 0x0007C670 File Offset: 0x0007A870
		public VerificationReportLevel VerificationReportLevel
		{
			get
			{
				return this._reportLevel;
			}
		}

		/// <summary>Gets the priority of the accessibility checkpoint.</summary>
		/// <returns>An integer representing the priority.</returns>
		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x060025BB RID: 9659 RVA: 0x0007C678 File Offset: 0x0007A878
		public int Priority
		{
			get
			{
				return this._priority;
			}
		}

		/// <summary>Gets a message string when the accessibility checkpoint verification rule is true.</summary>
		/// <returns>An error string.</returns>
		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x060025BC RID: 9660 RVA: 0x0007C680 File Offset: 0x0007A880
		public string Message
		{
			get
			{
				return this._message;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.VerificationRule" /> enumeration value indicating how the accessibility checkpoint is used.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.VerificationRule" /> enumeration values. The default value is <see cref="F:System.Web.UI.VerificationRule.Required" />.</returns>
		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x060025BD RID: 9661 RVA: 0x0007C688 File Offset: 0x0007A888
		public VerificationRule VerificationRule
		{
			get
			{
				return this._rule;
			}
		}

		/// <summary>Gets the left side of a conditional expression used as part of the verification accessibility checkpoint.</summary>
		/// <returns>The left side of the conditional expression. The default value is an empty string ("").</returns>
		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x060025BE RID: 9662 RVA: 0x0007C690 File Offset: 0x0007A890
		public string ConditionalProperty
		{
			get
			{
				return this._conditionalProperty;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.UI.VerificationConditionalOperator" /> enumeration value indication how the accessibility checkpoint is verified. </summary>
		/// <returns>One of the <see cref="T:System.Web.UI.VerificationConditionalOperator" /> enumeration values. The default value is <see cref="F:System.Web.UI.VerificationConditionalOperator.Equals" />.</returns>
		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x060025BF RID: 9663 RVA: 0x0007C698 File Offset: 0x0007A898
		public VerificationConditionalOperator VerificationConditionalOperator
		{
			get
			{
				return this._conditionalOperator;
			}
		}

		/// <summary>Gets the right side of a conditional expression used as part of the verification accessibility checkpoint.</summary>
		/// <returns>The right side of a conditional expression. The default value is an empty string ("").</returns>
		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x060025C0 RID: 9664 RVA: 0x0007C6A0 File Offset: 0x0007A8A0
		public string ConditionalValue
		{
			get
			{
				return this._conditionalValue;
			}
		}

		/// <summary>Gets the URL the can be used to get more information on the accessibility guidelines given in the <see cref="P:System.Web.UI.VerificationAttribute.Guideline" /> property.</summary>
		/// <returns>The default value is an empty string ("").</returns>
		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x060025C1 RID: 9665 RVA: 0x0007C6A8 File Offset: 0x0007A8A8
		public string GuidelineUrl
		{
			get
			{
				return this._guidelineUrl;
			}
		}

		// Token: 0x04001D78 RID: 7544
		private string _guideline;

		// Token: 0x04001D79 RID: 7545
		private string _checkpoint;

		// Token: 0x04001D7A RID: 7546
		private VerificationReportLevel _reportLevel;

		// Token: 0x04001D7B RID: 7547
		private int _priority;

		// Token: 0x04001D7C RID: 7548
		private string _message;

		// Token: 0x04001D7D RID: 7549
		private VerificationRule _rule;

		// Token: 0x04001D7E RID: 7550
		private string _conditionalProperty;

		// Token: 0x04001D7F RID: 7551
		private VerificationConditionalOperator _conditionalOperator;

		// Token: 0x04001D80 RID: 7552
		private string _conditionalValue;

		// Token: 0x04001D81 RID: 7553
		private string _guidelineUrl;
	}
}
