using System;

namespace MailBee.Html
{
	/// <summary>
	/// Defines the available modes of processing of an HTML tag for the <see cref="T:MailBee.Html.Rule" /> object.
	/// <seealso cref="M:MailBee.Html.RuleSet.AddTagProcessingCondition(System.String,MailBee.Html.TagAttributeCollection)" />
	/// <seealso cref="M:MailBee.Html.RuleSet.AddTagProcessingRule(System.String,MailBee.Html.TagAttributeCollection,MailBee.Html.TagAttributeCollection,MailBee.Html.TagAttributeCollection,System.Boolean)" />
	/// <seealso cref="M:MailBee.Html.RuleSet.AddTagRemovalRule(System.String,MailBee.Html.TagAttributeCollection)" />
	/// <seealso cref="M:MailBee.Html.RuleSet.AddTagReplacementRule(System.String,MailBee.Html.TagAttributeCollection,MailBee.Html.Element)" />
	/// </summary>
	/// <remarks>
	/// <para>These modes define actions to be performed when <see cref="M:MailBee.Html.Element.Process(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" /> method
	/// encounters HTML tag matching certain <see cref="T:MailBee.Html.Rule" /> in the <see cref="T:MailBee.Html.RuleSet" />
	/// (denoted by <i>rules</i> parameter).</para>
	/// <para>Rules of all types cause execution of the delegate when their conditions are met. Rules of all types
	/// except <see cref="F:MailBee.Html.TagRuleTypes.ProcessingCondition" /> honor returned value of the delegate and do not apply
	/// the rule if the delegate returned <b>false</b>. <see cref="F:MailBee.Html.TagRuleTypes.ProcessingCondition" /> does not do anything
	/// itself anyway and thus returned value is not important.</para>
	/// <para>The delegate will only be executed if it was defined (<i>del</i> parameter of <see cref="M:MailBee.Html.Element.Process(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" /> method
	/// is not a null reference).</para>
	/// <para>The above also applies to <see cref="M:MailBee.Html.Element.ProcessToString(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" /> method in the same way as to <see cref="M:MailBee.Html.Element.Process(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" /> method.</para>
	/// </remarks>
	/// <example>The example is available in <see cref="M:MailBee.Html.RuleSet.AddTagProcessingCondition(System.String,MailBee.Html.TagAttributeCollection)" /> topic.</example>
	// Token: 0x0200000B RID: 11
	public enum TagRuleTypes
	{
		/// <summary>
		/// Just execute the delegate.
		/// </summary>
		// Token: 0x04000044 RID: 68
		ProcessingCondition,
		/// <summary>
		/// Execute the delegate (if defined). If the delegate returned <b>true</b> or was not defined,
		/// process the HTML element.
		/// </summary>
		// Token: 0x04000045 RID: 69
		ProcessingRule,
		/// <summary>
		/// Execute the delegate (if defined). If the delegate returned <b>true</b> or was not defined,
		/// remove the HTML element with its inner contents.
		/// </summary>
		// Token: 0x04000046 RID: 70
		RemovalRule,
		/// <summary>
		/// Execute the delegate (if defined). If the delegate returned <b>true</b> or was not defined,
		/// replace the HTML element with another tag definition or entire HTML element. The degree of the replacement
		/// (replace just the tag defintion or the entire tag including its inner contents) depends on the rule settings.
		/// </summary>
		// Token: 0x04000047 RID: 71
		ReplacementRule
	}
}
