using System;
using System.Collections;

namespace MailBee.Html
{
	/// <summary>
	/// Provides methods for creating rules for processing of HTML tags.
	/// <seealso cref="T:MailBee.Html.Rule" />
	/// <seealso cref="M:MailBee.Html.Element.Process(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" />
	/// </summary>
	/// <remarks>
	/// <para>This class represents a set of rules which describe how certain tags
	/// should be processed with <see cref="M:MailBee.Html.Element.Process(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" /> or <see cref="M:MailBee.Html.Element.ProcessToString(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" /> methods.</para>
	/// <para>Each <see cref="T:MailBee.Html.Rule" /> in the <see cref="T:MailBee.Html.RuleSet" /> represents a rule to apply
	/// to a certain tag having certain attributes.</para>
	/// </remarks>
	/// <example>The example is available in <see cref="M:MailBee.Html.RuleSet.AddTagProcessingCondition(System.String,MailBee.Html.TagAttributeCollection)" /> topic.</example>
	// Token: 0x0200000D RID: 13
	public class RuleSet : CollectionBase
	{
		/// <summary>
		/// Gets the <see cref="T:MailBee.Html.Rule" /> object at the specified zero-based index in the collection.
		/// </summary>
		/// <param name="index">The zero-based index number of the attachment in the collection.</param>
		/// <value>
		/// An <see cref="T:MailBee.Html.Rule" /> object having the specified zero-based index in the collection.
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// The specified index does not exist.
		/// </exception>
		// Token: 0x1700002F RID: 47
		public Rule this[int index]
		{
			get
			{
				return (Rule)base.List[index];
			}
		}

		/// <summary>
		/// Adds a rule which represents the condition when <see cref="T:MailBee.Html.ProcessElementDelegate" /> delegate should be executed.
		/// <seealso cref="M:MailBee.Html.Element.Process(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" />
		/// </summary>
		/// <param name="tagName">The name of the tag or for which to execute the delegate. Case-insensitive.</param>
		/// <param name="tagAttrs">The list of attributes any of which must exist in the definition of <paramref name="tagName" /> tags
		/// in order to execute the delegate, or a null reference (<b>Nothing</b> in Visual Basic) to execute the delegate for any tags with <paramref name="tagName" /> name
		/// (regardless of which attributes they have).</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="tagName" /> is a null reference (<b>Nothing</b> in Visual Basic)
		/// or an empty string.</exception>
		/// <remarks>
		/// <para>For instance, if <paramref name="tagName" /> is <i>A</i> and <paramref name="tagAttrs" /> is a null reference,
		/// <see cref="M:MailBee.Html.Element.Process(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" /> method will execute <see cref="T:MailBee.Html.ProcessElementDelegate" /> delegate (specified in <i>del</i> parameter)
		/// for all &lt;A&gt; tags in the document.</para>
		/// <para>If <paramref name="tagName" /> is <i>INPUT</i> and <paramref name="tagAttrs" /> contains <i>TYPE=IMAGE</i> and <i>TYPE=FILE</i> attributes,
		/// <see cref="M:MailBee.Html.Element.Process(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" /> method will execute the delegate for all <i>&lt;INPUT TYPE=IMAGE&gt;</i> and <i>&lt;INPUT TYPE=FILE&gt;</i> tags but not for
		/// <i>&lt;INPUT TYPE=TEXT&gt;</i> tags.</para>
		/// <para>This method creates a <see cref="T:MailBee.Html.Rule" /> of <see cref="F:MailBee.Html.TagRuleTypes.ProcessingCondition" /> type.
		/// Rules of other types have the same conditions (tag name and optional list of attributes). The only difference between rule types
		/// is what action to perform when the condition gets satisfied. <see cref="F:MailBee.Html.TagRuleTypes.ProcessingCondition" /> rule simply calls
		/// the delegate. Other rules call the delegate first, then check the return value of the delegate and perform
		/// the specified action only if the delegate returned <b>true</b>.</para>
		/// <note>If <see cref="M:MailBee.Html.Element.Process(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" /> method was called with <i>del</i> parameter set to a null reference,
		/// <see cref="F:MailBee.Html.TagRuleTypes.ProcessingCondition" /> rule will have no effect. Rules of other types will
		/// be executed as if the delegate always returned <b>true</b>.</note>
		/// <para>The above applies to both <see cref="M:MailBee.Html.Element.Process(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" /> and <see cref="M:MailBee.Html.Element.ProcessToString(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" /> methods.</para>
		/// </remarks>
		/// <example>
		/// This sample demonstrates removing of images from an HTML source and replacing of BR tags
		/// with HR tags.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System.IO;
		/// using System.Net;
		/// using MailBee;
		/// using MailBee.Html;
		///
		/// class Sample
		/// {
		/// 	// The delegate is used for processing of the HTML source.
		/// 	// All IMG tags will be removed and all BR tags will be replaced with HR tags.
		/// 	static bool ProcessDelegate(Element elem, Rule rule)
		/// 	{
		/// 		switch (elem.TagName.ToLower())
		/// 		{
		/// 			case "img":
		/// 				elem.Remove();
		/// 				break;
		/// 			case "br":
		/// 				elem.TagName = "hr";
		/// 				return false;
		/// 		}
		/// 		return true;
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Create a new stream and load the HTML document into it.
		/// 		WebRequest myWebRequest = WebRequest.Create("http://www.afterlogic.com"); 
		/// 		WebResponse myWebResponse = myWebRequest.GetResponse(); 
		/// 		Stream receivingStream = myWebResponse.GetResponseStream();
		///
		/// 		Processor htmlProcessor = new Processor();
		///
		/// 		// Load the stream into Processor instance.
		/// 		htmlProcessor.LoadFromStream(receivingStream, Global.DefaultEncoding);
		///
		/// 		ProcessElementDelegate del = new ProcessElementDelegate(ProcessDelegate);
		///
		/// 		RuleSet rules = new RuleSet();
		///
		/// 		// Add HTML processing rules.
		/// 		rules.AddTagProcessingCondition("img", null);
		/// 		rules.AddTagProcessingCondition("br", null);
		///
		/// 		// Process the delegate and the rules.
		/// 		htmlProcessor.Dom.Process(rules, del);
		///
		/// 		// Save the resulting HTML to disk.
		/// 		FileStream outStream = new FileStream(@"C:\Temp\afterlogic.html", FileMode.Create, FileAccess.Write, FileShare.None);
		///
		/// 		htmlProcessor.SaveToStream(outStream, Global.DefaultEncoding);
		/// 		outStream.Close();
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code.
		/// Imports System.IO
		/// Imports System.Net
		/// Imports MailBee
		/// Imports MailBee.Html
		///
		/// Module Sample
		/// 	' The delegate is used for processing of the HTML source.
		/// 	' All IMG tags will be removed and all BR tags will be replaced with HR tags.
		/// 	Function ProcessDelegate(ByVal elem As Element, ByVal rule As Rule) As Boolean
		/// 		Select Case (elem.TagName.ToLower())
		/// 			Case "img"
		/// 				elem.Remove()
		/// 			Case "br"
		/// 				elem.TagName = "hr"
		/// 				Return False
		/// 		End Select
		/// 		Return True
		/// 	End Function
		///
		/// 	Sub Main()
		/// 		' Create a new stream and load the HTML document into it.
		/// 		Dim myWebRequest As WebRequest = WebRequest.Create("http://www.afterlogic.com")
		/// 		Dim myWebResponse As WebResponse = myWebRequest.GetResponse()
		/// 		Dim receivingStream As Stream = myWebResponse.GetResponseStream()
		///
		/// 		Dim htmlProcessor As New Processor
		///
		/// 		' Load the stream into Processor instance.
		/// 		htmlProcessor.LoadFromStream(receivingStream, Global.DefaultEncoding)
		///
		/// 		Dim del As ProcessElementDelegate = AddressOf ProcessDelegate
		///
		/// 		Dim rules As New RuleSet
		///
		/// 		' Add HTML processing rules.
		/// 		rules.AddTagProcessingCondition("img", Nothing)
		/// 		rules.AddTagProcessingCondition("br", Nothing)
		///
		/// 		' Process the delegate and the rules.
		/// 		htmlProcessor.Dom.Process(rules, del)
		///
		/// 		' Save the resulting HTML to disk.
		/// 		Dim outStream As FileStream = New FileStream("C:\Temp\afterlogic.html", FileMode.Create, FileAccess.Write, FileShare.None)
		///
		/// 		htmlProcessor.SaveToStream(outStream, Global.DefaultEncoding)
		/// 		outStream.Close()
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000088 RID: 136 RVA: 0x00005B52 File Offset: 0x00004B52
		public void AddTagProcessingCondition(string tagName, TagAttributeCollection tagAttrs)
		{
			base.List.Add(new Rule(TagRuleTypes.ProcessingCondition, tagName, tagAttrs));
		}

		/// <summary>
		/// Adds a rule for changing attributes of HTML tags.
		/// </summary>
		/// <param name="tagName">The name of the tag for which to change the attributes. Case-insensitive.</param>
		/// <param name="tagAttrs">The list of attributes any of which must exist in the definition of <paramref name="tagName" /> tags
		/// in order to trigger the rule's action, or a null reference (<b>Nothing</b> in Visual Basic) to apply the rule for any tags with <paramref name="tagName" /> name
		/// (regardless of which attributes they have).</param>
		/// <param name="attrsToAdd">The list of attributes to be added to the
		/// <paramref name="tagName" /> tag. Can be a null reference if <paramref name="replaceMode" /> is <b>false</b>.</param>
		/// <param name="attrsToRemove">The list of attributes to be removed from the
		/// <paramref name="tagName" /> tag. Can be a null reference if <paramref name="replaceMode" /> is <b>false</b>.</param>
		/// <param name="replaceMode">If <b>true</b>, <paramref name="attrsToRemove" /> attributes will be replaced with <paramref name="attrsToAdd" /> ones; otherwise,
		/// <paramref name="attrsToRemove" /> attributes will simply be removed and <paramref name="attrsToAdd" /> ones will be added.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="tagName" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string, or <paramref name="replaceMode" /> is <b>true</b> and <paramref name="attrsToAdd" /> does not match <paramref name="attrsToRemove" />.
		/// </exception>
		/// <remarks>
		/// <para>The condition when this rule satisfies is the same as for <see cref="F:MailBee.Html.TagRuleTypes.ProcessingCondition" /> rule
		/// (created with <see cref="M:MailBee.Html.RuleSet.AddTagProcessingCondition(System.String,MailBee.Html.TagAttributeCollection)" /> method). See <see cref="M:MailBee.Html.RuleSet.AddTagProcessingCondition(System.String,MailBee.Html.TagAttributeCollection)" /> topic for the details
		/// which apply to the HTML processing rules of all types.</para>
		/// <para>Once the matching tag was found and the delegate (if any) returned <b>true</b>, the processing continues as follows
		/// (depending on <paramref name="replaceMode" /> value):</para>
		/// <list type="bullet">
		/// <item><description>If <paramref name="replaceMode" /> is <b>false</b>, MailBee searches for any <paramref name="attrsToRemove" /> attributes
		/// in the tag definition and removes them. <paramref name="attrsToAdd" /> attributes are added. Any of these actions are optional (and thus
		/// <paramref name="attrsToAdd" /> or <paramref name="attrsToRemove" /> can be empty).</description></item>
		/// <item><description>If <paramref name="replaceMode" /> is <b>true</b>, MailBee compares lengths of <paramref name="attrsToAdd" /> and <paramref name="attrsToRemove" />
		/// collections. If they are equal, MailBee will then iterate through every attribute of the tag and if it finds such attribute in <paramref name="attrsToRemove" />
		/// (let's say, at index <i>i</i>), it replaces <i>i</i>-th attribute in <paramref name="attrsToRemove" /> with
		/// <i>i</i>-th attribute in <paramref name="attrsToAdd" />. In other words, attributes <i>A</i>, <i>B</i> and <i>C</i> will be replaced
		/// with <i>X</i>, <i>Y</i> and <i>Z</i> correspondingly.
		/// If lengths of <paramref name="attrsToAdd" /> and <paramref name="attrsToRemove" /> are not equal but
		/// <paramref name="attrsToAdd" /> length is 1, any attributes contained in <paramref name="attrsToRemove" /> will be replaced with
		/// the attribute in <paramref name="attrsToAdd" />. In other words, attributes <i>A</i>, <i>B</i> and <i>C</i> will be replaced
		/// with <i>X</i>, <i>X</i> and <i>X</i> correspondingly.
		/// Otherwise (<paramref name="attrsToAdd" /> and/or <paramref name="attrsToRemove" /> is a null reference or their lengths do not match),
		/// MailBee will throw an exception.</description></item>
		/// </list>
		/// <note><paramref name="tagAttrs" /> collection is not related with <paramref name="attrsToAdd" /> or <paramref name="attrsToRemove" /> in any way.
		/// <paramref name="tagAttrs" /> only specifies attributes any of which the <paramref name="tagName" /> tag must have in order to satisfy the rule condition.
		/// However, <paramref name="tagAttrs" /> is not used later when the rule action begins.</note>
		/// </remarks>
		/// <example>
		/// This sample change the background color of the HTML page to black.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using System.IO;
		/// using System.Net;
		/// using MailBee;
		/// using MailBee.Html;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Create new stream with an HTML markup.
		/// 		WebRequest myWebRequest = WebRequest.Create("http://www.afterlogic.com"); 
		/// 		WebResponse myWebResponse = myWebRequest.GetResponse(); 
		/// 		Stream receivingStream = myWebResponse.GetResponseStream();
		///
		/// 		Processor htmlProcessor = new Processor();
		///
		/// 		htmlProcessor.LoadFromStream(receivingStream, Global.DefaultEncoding);
		///
		/// 		RuleSet rules = new RuleSet();
		///
		/// 		// Create new rule for processing.
		/// 		TagAttributeCollection attributes = new TagAttributeCollection();
		/// 		TagAttribute attribute = new TagAttribute();
		/// 		attribute.Definition = "bgcolor = 'black'";
		///
		/// 		attributes.Add(attribute);
		///
		/// 		rules.AddTagRemovalRule("link", null);
		/// 		rules.AddTagProcessingRule("body", null, attributes, null, false);
		///
		/// 		// Processing of the rule.
		/// 		Console.WriteLine(htmlProcessor.Dom.ProcessToString(rules, null));
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code.
		/// Imports System
		/// Imports System.IO
		/// Imports System.Net
		/// Imports MailBee
		/// Imports MailBee.Html
		///
		/// Module Sample
		/// 	Sub Main()
		/// 		' Create new stream with an HTML markup.
		/// 		Dim myWebRequest As WebRequest = WebRequest.Create("http://www.afterlogic.com")
		/// 		Dim myWebResponse As WebResponse = myWebRequest.GetResponse()
		/// 		Dim receivingStream As Stream = myWebResponse.GetResponseStream()
		///
		/// 		Dim htmlProcessor As New Processor
		///
		/// 		htmlProcessor.LoadFromStream(receivingStream, Global.DefaultEncoding)
		///
		/// 		Dim rules As New RuleSet
		///
		/// 		' Create new rule for processing.
		/// 		Dim attributes As TagAttributeCollection = New TagAttributeCollection
		/// 		Dim attribute As TagAttribute = New TagAttribute
		/// 		attribute.Definition = "bgcolor = 'black'"
		///
		/// 		attributes.Add(attribute)
		///
		/// 		rules.AddTagRemovalRule("link", Nothing)
		/// 		rules.AddTagProcessingRule("body", Nothing, attributes, Nothing, False)
		///
		/// 		' Processing of the rule.
		/// 		Console.WriteLine(htmlProcessor.Dom.ProcessToString(rules, Nothing))
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x06000089 RID: 137 RVA: 0x00005B68 File Offset: 0x00004B68
		public void AddTagProcessingRule(string tagName, TagAttributeCollection tagAttrs, TagAttributeCollection attrsToAdd, TagAttributeCollection attrsToRemove, bool replaceMode)
		{
			base.List.Add(new Rule(TagRuleTypes.ProcessingRule, tagName, tagAttrs, attrsToAdd, attrsToRemove, replaceMode));
		}

		/// <summary>
		/// Adds a rule for removing tags with the given name and attributes.
		/// </summary>
		/// <param name="tagName">The name of the tag to be removed. Case-insensitive. </param>
		/// <param name="tagAttrs">The list of attributes any of which must exist in the definition of <paramref name="tagName" /> tags
		/// in order to trigger the rule's action, or a null reference (<b>Nothing</b> in Visual Basic) to apply the rule for any tags with <paramref name="tagName" /> name
		/// (regardless of which attributes they have).</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="tagName" /> is a null reference (<b>Nothing</b> in Visual Basic)
		/// or an empty string.</exception>
		/// <remarks>
		/// <para>The condition when this rule satisfies is the same as for <see cref="F:MailBee.Html.TagRuleTypes.ProcessingCondition" /> rule
		/// (created with <see cref="M:MailBee.Html.RuleSet.AddTagProcessingCondition(System.String,MailBee.Html.TagAttributeCollection)" /> method). See <see cref="M:MailBee.Html.RuleSet.AddTagProcessingCondition(System.String,MailBee.Html.TagAttributeCollection)" /> topic for the details
		/// which apply to the HTML processing rules of all types.</para>
		/// <para>The action for this rule removes the matching tag with all its inner contents.</para>
		/// </remarks>
		/// <example>
		/// This sample removes all images from the HTML e-mail.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using MailBee.Mime;
		/// using MailBee.Html;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load HTML message from file.
		/// 		MailMessage message = new MailMessage();
		/// 		message.LoadMessage(@"C:\Temp\message.eml");
		///
		/// 		Processor htmlProcessor = new Processor();
		///
		/// 		htmlProcessor.Dom.OuterHtml = message.BodyHtmlText;
		///
		/// 		RuleSet rules = new RuleSet();
		///
		/// 		rules.AddTagRemovalRule("img", null);
		///
		/// 		htmlProcessor.Dom.Process(rules, null);
		///
		/// 		// Process the rule and display the results.
		/// 		Console.WriteLine(htmlProcessor.Dom.ProcessToString(rules, null));
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code.
		/// Imports System
		/// Imports MailBee.Mime
		/// Imports MailBee.Html
		///
		/// Module Sample
		/// 	Sub Main()
		/// 		' Load HTML message from file.
		/// 		Dim message As New MailMessage
		/// 		message.LoadMessage("C:\Temp\message.eml")
		///
		/// 		Dim htmlProcessor As New Processor
		///
		/// 		htmlProcessor.Dom.OuterHtml = message.BodyHtmlText
		///
		/// 		Dim rules As New RuleSet
		///
		/// 		rules.AddTagRemovalRule("img", Nothing)
		///
		/// 		htmlProcessor.Dom.Process(rules, Nothing)
		///
		/// 		' Process the rule and display the results.
		/// 		Console.WriteLine(htmlProcessor.Dom.ProcessToString(rules, Nothing))
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x0600008A RID: 138 RVA: 0x00005B83 File Offset: 0x00004B83
		public void AddTagRemovalRule(string tagName, TagAttributeCollection tagAttrs)
		{
			base.List.Add(new Rule(TagRuleTypes.RemovalRule, tagName, tagAttrs));
		}

		/// <summary>
		/// Adds a rule for replacing certain tags with the specified replacement element.
		/// </summary>
		/// <param name="tagName">The name of the tag to be replaced. Case-insensitive.</param>
		/// <param name="tagAttrs">The list of attributes any of which must exist in the definition of <paramref name="tagName" /> tags
		/// in order to trigger the rule's action, or a null reference (<b>Nothing</b> in Visual Basic) to apply the rule for any tags with <paramref name="tagName" /> name
		/// (regardless of which attributes they have).</param>
		/// <param name="replacement">The element which will replace the original element.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="tagName" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string,
		/// or <paramref name="replacement" /> is a null reference.
		/// </exception>
		/// <remarks>
		/// <para>The condition when this rule satisfies is the same as for <see cref="F:MailBee.Html.TagRuleTypes.ProcessingCondition" /> rule
		/// (created with <see cref="M:MailBee.Html.RuleSet.AddTagProcessingCondition(System.String,MailBee.Html.TagAttributeCollection)" /> method). See <see cref="M:MailBee.Html.RuleSet.AddTagProcessingCondition(System.String,MailBee.Html.TagAttributeCollection)" /> topic for the details
		/// which apply to the HTML processing rules of all types.</para>
		/// <para>The action for this rule removes the matching tag with all its inner contents and puts the replacement tag at the same
		/// position in the document.</para>
		/// </remarks>
		/// <example>
		/// This sample replaces all of tables with HTML comments in the HTML source.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using MailBee.Mime;
		/// using MailBee.Html;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load HTML message from file.
		/// 		MailMessage message = new MailMessage();
		/// 		message.LoadMessage(@"C:\Temp\message.eml");
		///
		/// 		Processor htmlProcessor = new Processor();
		///
		/// 		htmlProcessor.Dom.OuterHtml = message.BodyHtmlText;
		///
		/// 		RuleSet rules = new RuleSet();
		///
		/// 		Element elem = new Element();
		/// 		elem.TagName = "!--table was here--";
		///
		/// 		rules.AddTagReplacementRule("table", null, elem);
		///
		/// 		htmlProcessor.Dom.Process(rules, null);
		///
		/// 		// Process the rule and display the results.
		/// 		Console.WriteLine(htmlProcessor.Dom.ProcessToString(rules, null));
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code.
		/// Imports System
		/// Imports MailBee.Mime
		/// Imports MailBee.Html
		///
		/// Module Sample
		/// 	Sub Main()
		/// 		' Load HTML message from file.
		/// 		Dim message As New MailMessage
		/// 		message.LoadMessage("C:\Temp\message.eml")
		///
		/// 		Dim htmlProcessor As New Processor
		///
		/// 		htmlProcessor.Dom.OuterHtml = message.BodyHtmlText
		///
		/// 		Dim rules As New RuleSet
		///
		/// 		Dim elem As New Element
		/// 		elem.TagName = "!--table was here--"
		///
		/// 		rules.AddTagReplacementRule("table", Nothing, elem)
		///
		/// 		htmlProcessor.Dom.Process(rules, Nothing)
		///
		/// 		' Process the rule and display the results.
		/// 		Console.WriteLine(htmlProcessor.Dom.ProcessToString(rules, Nothing))
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x0600008B RID: 139 RVA: 0x00005B99 File Offset: 0x00004B99
		public void AddTagReplacementRule(string tagName, TagAttributeCollection tagAttrs, Element replacement)
		{
			base.List.Add(new Rule(TagRuleTypes.ReplacementRule, tagName, tagAttrs, replacement));
		}

		/// <summary>
		/// Adds a rule for replacing certain tags with the specified replacement string.
		/// </summary>
		/// <param name="tagName">The name of the tag to be replaced. Case-insensitive.</param>
		/// <param name="tagAttrs">The list of attributes any of which must exist in the definition of <paramref name="tagName" /> tags
		/// in order to trigger the rule's action, or a null reference (<b>Nothing</b> in Visual Basic) to apply the rule for any tags with <paramref name="tagName" /> name
		/// (regardless of which attributes they have).</param>
		/// <param name="replacement">The string which will replace <see cref="P:MailBee.Html.Element.TagDefinition" /> or <see cref="P:MailBee.Html.Element.OuterHtml" /> of the the original element.</param>
		/// <param name="replaceTagDefinitionOnly">If <b>true</b>,
		/// only the tag definition (opening tag and closing tag if any) will be replaced; otherwise, the entire
		/// <see cref="T:MailBee.Html.Element" /> with all inner contents will be replaced.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="tagName" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string,
		/// or <paramref name="replacement" /> is a null reference (or an empty string if <paramref name="replaceTagDefinitionOnly" /> is <b>true</b>).
		/// </exception>
		/// <remarks>
		/// <para>The condition when this rule satisfies is the same as for <see cref="F:MailBee.Html.TagRuleTypes.ProcessingCondition" /> rule
		/// (created with <see cref="M:MailBee.Html.RuleSet.AddTagProcessingCondition(System.String,MailBee.Html.TagAttributeCollection)" /> method). See <see cref="M:MailBee.Html.RuleSet.AddTagProcessingCondition(System.String,MailBee.Html.TagAttributeCollection)" /> topic for the details
		/// which apply to the HTML processing rules of all types.</para>
		/// <para>The action for this rule replaces the matching tag either completely (<see cref="P:MailBee.Html.Element.OuterHtml" /> gets replaced)
		/// or partially (only <see cref="P:MailBee.Html.Element.TagDefinition" /> gets replaced) depending on <paramref name="replaceTagDefinitionOnly" /> value.
		/// If <paramref name="replaceTagDefinitionOnly" /> is <b>true</b>, this rule simply renames the matching tags removing the original name and attributes with
		/// supplied ones while leaving <see cref="P:MailBee.Html.Element.InnerHtml" /> intact.</para>
		/// </remarks>
		/// <example>
		/// This sample replaces BR tag definitions with HR tag definitions.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using MailBee.Mime;
		/// using MailBee.Html;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load HTML message from file.
		/// 		MailMessage message = new MailMessage();
		/// 		message.LoadMessage(@"C:\Temp\message.eml");
		///
		/// 		Processor htmlProcessor = new Processor();
		///
		/// 		htmlProcessor.Dom.OuterHtml = message.BodyHtmlText;
		///
		/// 		RuleSet rules = new RuleSet();
		///
		/// 		rules.AddTagReplacementRule("br", null, "hr", true);
		///
		/// 		htmlProcessor.Dom.Process(rules, null);
		///
		/// 		// Process the rule and display the results.
		/// 		Console.WriteLine(htmlProcessor.Dom.ProcessToString(rules, null));
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code.
		/// Imports System
		/// Imports MailBee.Mime
		/// Imports MailBee.Html
		///
		/// Module Sample
		/// 	Sub Main()
		/// 		' Load HTML message from file.
		/// 		Dim message As New MailMessage
		/// 		message.LoadMessage("C:\Temp\message.eml")
		///
		/// 		Dim htmlProcessor As New Processor
		///
		/// 		htmlProcessor.Dom.OuterHtml = message.BodyHtmlText
		///
		/// 		Dim rules As New RuleSet
		///
		/// 		rules.AddTagReplacementRule("br", Nothing, "hr", True)
		///
		/// 		htmlProcessor.Dom.Process(rules, Nothing)
		///
		/// 		' Process the rule and display the results.
		/// 		Console.WriteLine(htmlProcessor.Dom.ProcessToString(rules, Nothing))
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x0600008C RID: 140 RVA: 0x00005BB0 File Offset: 0x00004BB0
		public void AddTagReplacementRule(string tagName, TagAttributeCollection tagAttrs, string replacement, bool replaceTagDefinitionOnly)
		{
			base.List.Add(new Rule(TagRuleTypes.ReplacementRule, tagName, tagAttrs, replacement, replaceTagDefinitionOnly));
		}

		/// <summary>
		/// Returns a set of rules which specify removing of all potentially unsafe content from the HTML document.
		/// </summary>
		/// <returns>A <see cref="T:MailBee.Html.RuleSet" /> object containing the rules which cause all potentially unsafe content
		/// be removed during processing.</returns>
		/// <remarks>If you pass the returned object to <see cref="M:MailBee.Html.Element.Process(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" /> or <see cref="M:MailBee.Html.Element.ProcessToString(MailBee.Html.RuleSet,MailBee.Html.ProcessElementDelegate)" /> method,
		/// it will perform the following actions:
		/// <list type="bullet">
		/// <item><description>remove &lt;SCRIPT&gt;...&lt;/SCRIPT&gt; tags with all their contents</description></item>
		/// <item><description>remove &lt;IFRAME&gt;...&lt;/IFRAME&gt; tags with all their contents</description></item>
		/// <item><description>remove &lt;BGSOUND&gt; tags</description></item>
		/// <item><description>remove &lt;EMBED&gt; tags</description></item>
		/// <item><description>remove &lt;FRAME&gt; tags</description></item>
		/// <item><description>remove &lt;FRAMESET&gt;...&lt;/FRAMESET&gt; tags with all their contents</description></item>
		/// <item><description>remove &lt;OBJECT&gt;...&lt;/OBJECT&gt; tags with all their contents</description></item>
		/// <item><description>remove &lt;APPLET&gt;...&lt;/APPLET&gt; tags with all their contents</description></item>
		/// <item><description>remove SRC/LOWSRC attributes from &lt;IMG&gt; and &lt;INPUT&gt; tags
		/// if these attributes contain scripts (i.e. the attribute value starts with 
		/// <i>javascript</i>, <i>vbscript</i> or <i>about</i>)</description></item>
		/// <item><description>remove HREF attribute from &lt;A&gt; tags if this attribute contains scripts</description></item>
		/// <item><description>remove contenteditable attribute from any tag</description></item>
		/// <item><description>remove data* (e.g. <i>dataSrc</i>) attributes from any tag</description></item>
		/// <item><description>remove on* (e.g. <i>onclick</i>) attributes from any tag</description></item>
		/// </list>
		/// </remarks>
		/// <example>
		/// This sample applies the safe-HTML rules to clean up the HTML message.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using MailBee.Mime;
		/// using MailBee.Html;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		// Load HTML message from file.
		/// 		MailMessage message = new MailMessage();
		/// 		message.LoadMessage(@"C:\Temp\message.eml");
		///
		/// 		Processor htmlProcessor = new Processor();
		///
		/// 		htmlProcessor.Dom.OuterHtml = message.BodyHtmlText;
		///
		/// 		// Get rules for removing all uneasy things (such as scripts) from the body.
		/// 		RuleSet rules = RuleSet.GetSafeHtmlRules();
		///
		/// 		// Process the rules and display the results.
		/// 		Console.WriteLine(htmlProcessor.Dom.ProcessToString(rules, null));
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code.
		/// Imports System
		/// Imports MailBee.Mime
		/// Imports MailBee.Html
		///
		/// Module Sample
		/// 	Sub Main()
		/// 		' Load HTML message from file.
		/// 		Dim message As New MailMessage
		/// 		message.LoadMessage("C:\Temp\message.eml")
		///
		/// 		Dim htmlProcessor As New Processor
		///
		/// 		htmlProcessor.Dom.OuterHtml = message.BodyHtmlText
		///
		/// 		' Get rules for removing all uneasy things (such as scripts) from the body.
		/// 		Dim rules As RuleSet = RuleSet.GetSafeHtmlRules()
		///
		/// 		' Process the rules and display the results.
		/// 		Console.WriteLine(htmlProcessor.Dom.ProcessToString(rules, Nothing))
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x0600008D RID: 141 RVA: 0x00005BCC File Offset: 0x00004BCC
		public static RuleSet GetSafeHtmlRules()
		{
			RuleSet ruleSet = new RuleSet();
			ruleSet.AddTagRemovalRule("script", null);
			ruleSet.AddTagRemovalRule("iframe", null);
			ruleSet.AddTagRemovalRule("bgsound", null);
			ruleSet.AddTagRemovalRule("embed", null);
			ruleSet.AddTagRemovalRule("frame", null);
			ruleSet.AddTagRemovalRule("frameset", null);
			ruleSet.AddTagRemovalRule("object", null);
			ruleSet.AddTagRemovalRule("applet", null);
			TagAttributeCollection tagAttributeCollection = new TagAttributeCollection();
			tagAttributeCollection.Add(new TagAttribute
			{
				Definition = "contenteditable"
			});
			ruleSet.AddTagProcessingRule(".*", tagAttributeCollection, null, tagAttributeCollection, false);
			tagAttributeCollection = new TagAttributeCollection();
			tagAttributeCollection.Add(new TagAttribute
			{
				Definition = "data.*"
			});
			ruleSet.AddTagProcessingRule(".*", tagAttributeCollection, null, tagAttributeCollection, false);
			tagAttributeCollection = new TagAttributeCollection();
			tagAttributeCollection.Add(new TagAttribute
			{
				Definition = "^on.*"
			});
			ruleSet.AddTagProcessingRule(".*", tagAttributeCollection, null, tagAttributeCollection, false);
			tagAttributeCollection = new TagAttributeCollection();
			tagAttributeCollection.Add(new TagAttribute
			{
				Name = "(low)?src",
				Value = "(javascript:.*)|(vbscript:.*)|(about:.*)"
			});
			ruleSet.AddTagProcessingRule("img", tagAttributeCollection, null, tagAttributeCollection, false);
			ruleSet.AddTagProcessingRule("input", tagAttributeCollection, null, tagAttributeCollection, false);
			tagAttributeCollection = new TagAttributeCollection();
			tagAttributeCollection.Add(new TagAttribute
			{
				Name = "href",
				Value = "(javascript:.*)|(vbscript:.*)|(about:.*)"
			});
			ruleSet.AddTagProcessingRule("a", tagAttributeCollection, null, tagAttributeCollection, false);
			return ruleSet;
		}
	}
}
