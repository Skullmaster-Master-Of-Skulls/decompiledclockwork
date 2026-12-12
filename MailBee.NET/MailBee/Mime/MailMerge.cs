using System;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using a.i;

namespace MailBee.Mime
{
	/// <summary>
	/// Provides properties and methods for creating customized messages based on a template.
	/// <seealso cref="T:MailBee.Mime.MailMessage" />
	/// <seealso cref="T:MailBee.Mime.MailMergeTargets" />
	/// </summary>
	/// <remarks>
	/// <see cref="T:MailBee.Mime.MailMerge" /> class is very flexible and can be used for creating of e-mail messages based on a template and data from any source.
	/// <para>However, if such flexibility is not needed and the source of the data is a database, then it's easier to use
	/// <see cref="M:MailBee.SmtpMail.Smtp.SendMailMerge(System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable)">Smtp.SendMailMerge</see> method. </para>
	/// </remarks>
	/// <example>
	/// This sample defines a template and generates 3 e-mail messages based on it. The template includes
	/// both static fields (for instance, From field remains the same for all e-mails in the series)
	/// and dynamic patterns which are replaced with actual values for every e-mail generated. Two
	/// attachments are added to each message: one static and one pattern-based.
	/// <code lang="C#">
	/// // To use the code below, import these namespaces at the top of your code.
	/// using System.Collections;
	/// using System.Collections.Specialized;
	/// using MailBee;
	/// using MailBee.Mime;
	///
	/// // The actual code (put it into a method of your class)
	///
	/// // Create an object to store the list of e-mail addresses and friendly names...
	/// StringDictionary sd = new StringDictionary();
	///
	/// // ...add populate it with some values.
	/// sd.Add("jdoe@domain.com", "John Doe");
	/// sd.Add("kathy@example.com", "Kathy");
	/// sd.Add("mark@company.com", "Mark");
	///
	/// // Set up an e-mail template.
	/// MailMessage msg = new MailMessage();
	/// msg.To.AsString = @"""%%NAME%%"" &lt;%%EMAIL%%&gt;";
	/// msg.From.Email = "john.smith@site.com";
	/// msg.Subject = "Hello, %%NAME%%.";
	/// msg.BodyPlainText = @"Hello, %%NAME%%. Your e-mail is %%EMAIL%%.";
	/// msg.BodyHtmlText = @"&lt;html&gt;
	/// &lt;body&gt;
	/// Hello, &lt;b&gt;%%NAME%%&lt;/b&gt;. Your e-mail is &lt;i&gt;%%EMAIL%%&lt;/i&gt;.
	/// Attached File: &lt;font color=""red""&gt;%%FILENAME%%&lt;/font&gt;
	/// &lt;br&gt;
	/// &lt;img src=""cid:123456"" alt="".NET""&gt;
	/// &lt;/body&gt;
	/// &lt;/html&gt;";
	///
	/// // The template also includes the attachment which is common for all e-mails in the series...
	/// msg.Attachments.Add(@"C:\Docs\image17b.gif", "logo.gif", "123456");
	///
	/// // ... and the attachment which is unique for each e-mail.
	/// msg.Merge.AddAttachmentPattern(@"C:\Docs\%%FILENAME%%");
	///
	/// // Create array of actual filenames which will substitute %%FILENAME%% pattern in merged e-mails.
	/// string[] strArrays = {"image1.jpg", "image2.gif", "image3.gif"};
	///
	/// // Perform actual mail merge and save the resulting e-mails to disk.
	/// int i = 1;
	/// foreach (DictionaryEntry de in sd)
	/// {
	/// 	msg.Merge.Replace(@"%%NAME%%", (string)de.Value);
	/// 	msg.Merge.Replace(@"%%FILENAME%%", strArrays[i-1], MailMergeTargets.BodyHtmlText);
	/// 	msg.Merge.Replace(@"%%EMAIL%%", (string)de.Key, MailMergeTargets.Recipients |
	/// 		MailMergeTargets.Subject | MailMergeTargets.BodyHtmlText | MailMergeTargets.BodyPlainText);
	///
	/// 	msg.Merge.MergedMessage.SaveMessage(string.Format(@"C:\Temp\merge{0}.eml", i));
	///
	/// 	msg.Merge.Reset();
	/// 	i++;
	/// }
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import these namespaces at the top of your code.
	/// Imports System.Collections.Specialized
	/// Imports MailBee
	/// Imports MailBee.Mime
	///
	/// ' The actual code (put it into a method of your class)
	///
	/// ' Create an object to store the list of e-mail addresses and friendly names...
	/// Dim sd = New StringDictionary
	///
	/// ' ...add populate it with some values.
	/// sd.Add("jdoe@domain.com", "John Doe");
	/// sd.Add("kathy@example.com", "Kathy");
	/// sd.Add("mark@company.com", "Mark");
	///
	/// ' Set up an e-mail template.
	/// Dim msg As New MailMessage
	/// msg.To.AsString = """%%NAME%%"" &lt;%%EMAIL%%&gt;"
	/// msg.From.Email = "john.smith@site.com"
	/// msg.Subject = "Hello, %%NAME%%."
	/// msg.BodyPlainText = "Hello, %%NAME%%. Your e-mail is %%EMAIL%%. Visit us (www.afterlogic.com)"
	/// msg.BodyHtmlText = "&lt;html&gt;" &amp; VbCrLf &amp; _
	/// 	"&lt;body&gt;" &amp; VbCrLf &amp; _
	/// 	"Hello, &lt;b&gt;%%NAME%%&lt;/b&gt;. Your e-mail is &lt;i&gt;%%EMAIL%%&lt;/i&gt;. Visit us &lt;a href=""http://www.afterlogic.com/""&gt;Afterlogic&lt;/a&gt;" &amp; VbCrLf &amp; _
	/// 	"Attached File: &lt;font color=""red""&gt;%%FILENAME%%&lt;/font&gt;" &amp; VbCrLf &amp; _
	/// 	"&lt;br&gt;" &amp; VbCrLf &amp; _
	/// 	"&lt;img src=""cid:123456"" alt="".NET""&gt;" &amp; VbCrLf &amp; _
	/// 	"&lt;/body&gt;" &amp; VbCrLf &amp; _
	/// 	"&lt;/html&gt;"
	///
	/// ' The template also includes the attachment which is common for all e-mails in the series...
	/// msg.Attachments.Add("C:\Docs\image17b.gif", "logo.gif", "123456");
	///
	/// msg.Merge.AddAttachmentPattern("%%FILENAME%%")
	/// Dim i As Integer = 1
	/// Dim strArrays As String() = {"C:\Docs\image1.jpg", "C:\Docs\image2.gif", "C:\Docs\image3.gif"}
	/// For Each de As DictionaryEntry In sd
	/// 	msg.Merge.Replace("%%NAME%%", de.Value)
	/// 	msg.Merge.Replace("%%FILENAME%%", strArrays(i - 1), MailMergeTargets.BodyHtmlText)
	/// 	msg.Merge.Replace("%%EMAIL%%", de.Key, MailMergeTargets.Recipients Or _
	/// 	 MailMergeTargets.Subject Or MailMergeTargets.BodyHtmlText Or MailMergeTargets.BodyPlainText)
	///
	/// 	msg.Merge.MergedMessage.SaveMessage(String.Format("C:\Temp\merge{0}.eml", i))
	///
	/// 	msg.Merge.Reset()
	/// 	i = i + 1
	/// Next
	/// </code>
	/// </example>
	// Token: 0x0200054D RID: 1357
	public class MailMerge
	{
		/// <summary>
		/// Contains the completed mail message which is a result of mail merge operation. 
		/// <seealso cref="T:MailBee.Mime.MailMessage" />
		/// </summary>
		/// <value>
		/// A merged <see cref="T:MailBee.Mime.MailMessage" /> object. The default value is a null reference (<b>Nothing</b> in Visual Basic).
		/// </value>
		/// <remarks>
		/// To make this property return non-null object, you should call
		/// <see cref="M:MailBee.Mime.MailMerge.Replace(System.String,System.String)" /> method (or its overloads) at least once.
		/// <see cref="M:MailBee.Mime.MailMerge.Reset" /> method call sets <see cref="P:MailBee.Mime.MailMerge.MergedMessage" /> value back to a null reference.
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Mime.MailMerge" /> class overview.
		/// </example>
		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06002C4C RID: 11340 RVA: 0x000D284E File Offset: 0x000D184E
		public MailMessage MergedMessage
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x06002C4D RID: 11341 RVA: 0x000D2856 File Offset: 0x000D1856
		internal MailMerge(MailMessage A_0)
		{
			this.b = A_0;
		}

		/// <summary>
		/// Adds the attachment pattern to the collection of attachment patterns.
		/// <seealso cref="M:MailBee.Mime.MailMerge.ClearAttachmentPatterns" />
		/// </summary>
		/// <param name="filenamePattern">The attachment pattern.</param>
		/// <remarks>
		/// <para>The attachment pattern is a string (like <i>!filename!</i>) which denotes a placeholder
		/// to be replaced with the actual attachment filename during mail merge operation. When <see cref="M:MailBee.Mime.MailMerge.Replace(System.String,System.String)" />
		/// method is called with the value of <i>pattern</i> parameter equal to the filename pattern previously added
		/// with <see cref="M:MailBee.Mime.MailMerge.AddAttachmentPattern(System.String)" /> method, the file denoted by the path specified in <i>actualValue</i>
		/// parameter of <see cref="M:MailBee.Mime.MailMerge.Replace(System.String,System.String)" /> method will be automatically attached.</para>
		/// <para>It's possible to add multiple attachments with the same pattern. For that, in the value which will replace the pattern you'll need to
		/// delimit multiple file paths with ";". Or, you can call <see cref="M:MailBee.Mime.MailMerge.AddAttachmentPattern(System.String)" /> method multiple times to set several different attachment patterns.</para>
		/// <note> Pattern of the message template is case-sensitive! For instance, if the pattern is <i>#filename#</i>
		/// and the attachment patterns contain <i>#FILENAME#</i> and <i>#filename#</i>, then only <i>#filename#</i> will be replaced with the actual value.
		/// </note>
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Mime.MailMerge" /> class overview.
		/// </example>
		// Token: 0x06002C4E RID: 11342 RVA: 0x000D2870 File Offset: 0x000D1870
		public void AddAttachmentPattern(string filenamePattern)
		{
			this.a.Add(filenamePattern);
		}

		/// <summary>
		/// Clears the collection of the attachments patterns.
		/// <seealso cref="M:MailBee.Mime.MailMerge.AddAttachmentPattern(System.String)" />
		/// </summary>
		/// <remarks>Unlike <see cref="M:MailBee.Mime.MailMerge.Reset" /> method (which should be called each time you need to merge
		/// another portion of data with the same template and produce another e-mail within the same series),
		/// <see cref="M:MailBee.Mime.MailMerge.ClearAttachmentPatterns" /> should only be called when you want to start another series and
		/// define another template.</remarks>
		// Token: 0x06002C4F RID: 11343 RVA: 0x000D287F File Offset: 0x000D187F
		public void ClearAttachmentPatterns()
		{
			this.a.Clear();
		}

		/// <summary>
		/// Resets the merged message.
		/// <seealso cref="T:MailBee.Mime.MailMessage" />
		/// </summary>
		/// <remarks>
		/// <para>This method sets <see cref="P:MailBee.Mime.MailMerge.MergedMessage" /> property to a null reference (<b>Nothing</b> in Visual Basic).
		/// In fact, this method reverts the merged message back to the template.</para>
		/// <para>After you finished merging a portion of actual values with a template and sending the resulting message,
		/// call this method if you need to proceed with creating another message based on the same template.</para>
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Mime.MailMerge" /> topic.</example>
		// Token: 0x06002C50 RID: 11344 RVA: 0x000D288C File Offset: 0x000D188C
		public void Reset()
		{
			this.c = null;
		}

		/// <summary>
		/// Replaces all occurrences of the specified pattern in the message template with the specified actual value.
		/// <seealso cref="M:MailBee.Mime.MailMerge.AddAttachmentPattern(System.String)" />
		/// </summary>
		/// <param name="pattern">The pattern to be searched.</param>
		/// <param name="actualValue">The actual value to replace the found pattern with.</param>
		/// <returns>The number of replacements actually made.</returns>
		/// <remarks>
		/// <para>This method performs search and replace operation in ALL parts of the message. If it's desired to only limit the scope of search and replace operation to certain message only
		/// (such as message headers only), use <see cref="M:MailBee.Mime.MailMerge.Replace(System.String,System.String,MailBee.Mime.MailMergeTargets)" /> overload.</para>
		/// <para>If you previously added an attachment pattern (using <seealso cref="M:MailBee.Mime.MailMerge.AddAttachmentPattern(System.String)" /> method) which contains <paramref name="pattern" /> in its value,
		/// <paramref name="pattern" /> will be replaced with the <paramref name="actualValue" /> in the attachment pattern
		/// and the resulting value will be used as a path to the file to be attached to the message.</para>
		/// <note>Pattern of the message template is case-sensitive. For instance, if the pattern is <i>e-mail</i>
		/// and the message body contains <i>E-MAIL</i> and <i>e-mail</i>, then only <i>e-mail</i> will be replaced with the actual value.
		/// </note>
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Mime.MailMerge" /> topic.
		/// </example>
		// Token: 0x06002C51 RID: 11345 RVA: 0x000D2895 File Offset: 0x000D1895
		public int Replace(string pattern, string actualValue)
		{
			return this.Replace(pattern, actualValue, MailMergeTargets.All);
		}

		/// <summary>
		/// Replaces all occurrences of the specified case-sensitive pattern in the specified parts of the message with the actual value.
		/// <seealso cref="M:MailBee.Mime.MailMerge.AddAttachmentPattern(System.String)" />
		/// </summary>
		/// <param name="pattern">The pattern to be searched.</param>
		/// <param name="actualValue">The actual value to replace the found pattern with.</param>
		/// <param name="targets">The elements of the message where the pattern text should be searched and replaced with the actual value.</param>
		/// <returns>The number of replacements actually made.</returns>
		/// <remarks>
		/// <para>This method performs search and replace operation in <paramref name="targets" /> parts of the message.</para>
		/// <para>If you previously added an attachment pattern (using <seealso cref="M:MailBee.Mime.MailMerge.AddAttachmentPattern(System.String)" /> method) which contains <paramref name="pattern" /> in its value,
		/// <paramref name="pattern" /> will be replaced with the <paramref name="actualValue" /> in the attachment pattern
		/// and the resulting value will be used as a path to the file to be attached to the message.</para>
		/// <note>Pattern of the message template is case-sensitive. For instance, if the pattern is <i>e-mail</i>
		/// and the message body contains <i>E-MAIL</i> and <i>e-mail</i>, then only <i>e-mail</i> will be replaced with the actual value.</note>
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Mime.MailMerge" /> topic.</example>
		// Token: 0x06002C52 RID: 11346 RVA: 0x000D28A1 File Offset: 0x000D18A1
		public int Replace(string pattern, string actualValue, MailMergeTargets targets)
		{
			if (this.c == null)
			{
				this.c = this.b.w();
			}
			this.a(pattern, actualValue, this.c);
			return k.a(pattern, actualValue, targets, this.c);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.MailMerge.Replace(System.String,System.String)" />.
		/// </summary>
		/// <param name="pattern">The pattern to be searched.</param>
		/// <param name="actualValue">The actual value to replace the found pattern with.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is the number of replacements actually made.</returns>
		// Token: 0x06002C53 RID: 11347 RVA: 0x000D28D8 File Offset: 0x000D18D8
		public Task<int> ReplaceAsync(string pattern, string actualValue)
		{
			return this.ReplaceAsync(pattern, actualValue, MailMergeTargets.All);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Mime.MailMerge.Replace(System.String,System.String,MailBee.Mime.MailMergeTargets)" />.
		/// </summary>
		/// <param name="pattern">The pattern to be searched.</param>
		/// <param name="actualValue">The actual value to replace the found pattern with.</param>
		/// <param name="targets">The elements of the message where the pattern text should be searched and replaced with the actual value.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is the number of replacements actually made.</returns>
		// Token: 0x06002C54 RID: 11348 RVA: 0x000D28E4 File Offset: 0x000D18E4
		public Task<int> ReplaceAsync(string pattern, string actualValue, MailMergeTargets targets)
		{
			MailMerge.b b;
			b.c = this;
			b.d = pattern;
			b.e = actualValue;
			b.f = targets;
			b.b = AsyncTaskMethodBuilder<int>.Create();
			b.a = -1;
			AsyncTaskMethodBuilder<int> asyncTaskMethodBuilder = b.b;
			asyncTaskMethodBuilder.Start<MailMerge.b>(ref b);
			return b.b.Task;
		}

		// Token: 0x06002C55 RID: 11349 RVA: 0x000D2944 File Offset: 0x000D1944
		private Task b(string A_0, string A_1, MailMessage A_2)
		{
			MailMerge.a a;
			a.d = this;
			a.e = A_0;
			a.c = A_1;
			a.f = A_2;
			a.b = AsyncTaskMethodBuilder.Create();
			a.a = -1;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = a.b;
			asyncTaskMethodBuilder.Start<MailMerge.a>(ref a);
			return a.b.Task;
		}

		// Token: 0x06002C56 RID: 11350 RVA: 0x000D29A4 File Offset: 0x000D19A4
		private void a(string A_0, string A_1, MailMessage A_2)
		{
			if (A_1 == null || A_1 == string.Empty)
			{
				return;
			}
			foreach (string text in this.a)
			{
				if (text != null && text.Length > 0 && text.IndexOf(A_0) >= 0)
				{
					foreach (string text2 in text.Replace(A_0, A_1).Split(new char[] { ';' }))
					{
						A_2.Attachments.Add(text2);
					}
				}
			}
		}

		// Token: 0x06002C57 RID: 11351 RVA: 0x000D2A58 File Offset: 0x000D1A58
		internal MailMerge a(MailMessage A_0)
		{
			MailMerge mailMerge = new MailMerge(A_0);
			foreach (string text in this.a)
			{
				mailMerge.a.Add(text);
			}
			return mailMerge;
		}

		// Token: 0x04001EC8 RID: 7880
		private StringCollection a = new StringCollection();

		// Token: 0x04001EC9 RID: 7881
		private MailMessage b;

		// Token: 0x04001ECA RID: 7882
		private MailMessage c;
	}
}
