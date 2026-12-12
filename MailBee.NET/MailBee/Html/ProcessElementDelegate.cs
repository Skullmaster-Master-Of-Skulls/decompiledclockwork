using System;

namespace MailBee.Html
{
	/// <summary>
	/// Defines the signature (the parameters and the return value) of the application-defined method
	/// which can be used as a filter which triggers when a rule condition gets satisfied
	/// and controls whether to perform the action defined by this rule.
	/// <seealso cref="M:MailBee.Html.Element.Process(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" />
	/// <seealso cref="T:MailBee.Html.RuleSet" />
	/// <seealso cref="T:MailBee.Html.Rule" />
	/// <seealso cref="T:MailBee.Html.TagRuleTypes" />
	/// </summary>
	/// <param name="elem">The element which satisfied conditions of the rule.</param>
	/// <param name="rule">The rule which was satisfied.</param>
	/// <returns>Should return <b>true</b> to tell MailBee to apply the action associated with the rule for which this delegate was called, or <b>false</b>
	/// to ignore this rule and continue. Has no effect on rules of <see cref="F:MailBee.Html.TagRuleTypes.ProcessingCondition" /> type.</returns>
	/// <remarks>
	/// <para>This delegate defines a pattern for the callback method MailBee executes when it encounters
	/// any matches of HTML processing rule conditions with particular HTML elements. You can implement any
	/// custom processing in this method, modify the given HTML element, or decide whether the rule should be applied
	/// by returning <b>true</b> of <b>false</b>.</para>
	/// <para><see cref="M:MailBee.Html.Element.Process(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" /> method, while being running, executes a delegate method every
	/// time when any of the rules gets satisfied. This happens when the rule condition matches a particular
	/// HTML tag (for instance, you're using a rule which applies to all &lt;A&gt; tags with HREF attributes and
	/// <see cref="M:MailBee.Html.Element.Process(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" /> method encountered such a tag).</para>
	/// <para><see cref="M:MailBee.Html.Element.Process(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" /> method then executes the delegate passing a reference to the matching
	/// <see cref="T:MailBee.Html.Element" />. The delegate method should examine the supplied element and return either <b>true</b>
	/// to let MailBee apply the rule action to this element or <b>false</b> to ignore it.
	/// The return value of the delegate, however, does not affect whether <see cref="M:MailBee.Html.Element.Process(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" /> method will
	/// continue processing of subsequent elements of the document. To make <see cref="M:MailBee.Html.Element.Process(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" /> method completely stop processing
	/// of the current document, call <see cref="M:MailBee.Html.Element.Stop" /> method for the same object
	/// you earlier called <see cref="M:MailBee.Html.Element.Process(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" /> for.</para>
	/// <para>Rules of all types (defined in <see cref="T:MailBee.Html.TagRuleTypes" /> enumeration) cause the delegate be executed. Moreover,
	/// <see cref="F:MailBee.Html.TagRuleTypes.ProcessingCondition" /> rule does not perform any actions except calling the delegate itself.</para>
	/// </remarks>
	/// <example>
	/// The example is available in <see cref="M:MailBee.Html.RuleSet.AddTagProcessingCondition(System.String,MailBee.Html.TagAttributeCollection)" /> topic.
	/// </example>
	// Token: 0x0200000E RID: 14
	// (Invoke) Token: 0x0600008F RID: 143
	public delegate bool ProcessElementDelegate(Element elem, Rule rule);
}
