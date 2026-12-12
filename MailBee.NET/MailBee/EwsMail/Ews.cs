using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using a.l;
using MailBee.Mime;
using Microsoft.Exchange.WebServices.Data;

namespace MailBee.EwsMail
{
	/// <summary>
	/// Provides properties and methods for working with e-mails on MS Exchange server via Exchange Web Services.
	/// </summary>
	/// <remarks>
	/// <para>This class is a wrapper for a subset of EWS Managed API library functions. This wrapper lets the developer work with EWS items in the way typical for other MailBee components
	/// (for instance, native exceptions of EWS Managed API are wrapped with <see cref="T:MailBee.MailBeeException" />, logging with <see cref="P:MailBee.EwsMail.Ews.Log" /> property, etc). However, <see cref="T:MailBee.EwsMail.Ews" /> class
	/// still exposes native EWS Managed API objects and types so you can utilize EWS Managed API for advanced tasks not directly covered by MailBee.
	/// </para>
	/// <note>EWS managed API is not supported in .NET Core and UWP apps yet.</note>
	/// <para>The typical procedure of accessing EWS:
	/// <list type="bullet">
	/// <item><description>Create <see cref="T:MailBee.EwsMail.Ews" /> instance.</description></item>
	/// <item><description>Init <see cref="T:MailBee.EwsMail.Ews" /> instance by requesting the minimum required MS Exchange server version (<see cref="M:MailBee.EwsMail.Ews.InitEwsClient(Microsoft.Exchange.WebServices.Data.ExchangeVersion)">InitEwsClient(ExchangeVersion)</see> or
	/// <see cref="M:MailBee.EwsMail.Ews.InitEwsClient">InitEwsClient()</see> if any version will suffice for you).</description></item>
	/// <item><description>Call <see cref="M:MailBee.EwsMail.Ews.Autodiscover(System.String)" /> or <see cref="M:MailBee.EwsMail.Ews.SetServerUrl(System.String)" /> to specify the server host (automatically or manually, respectively).</description></item>
	/// <item><description>Set the user credentials with <see cref="M:MailBee.EwsMail.Ews.SetCredentials(System.String,System.String)" /> method.</description></item>
	/// <item><description>Now you can access e-mails, folders, etc.</description></item>
	/// </list>
	/// </para>
	/// </remarks>
	/// <example>This sample demonstrates various scenarios of interacting with MS Exchange server. That's what we do there:
	/// <list type="bullet">
	/// <item><description>Connect to the explicitly defined server host or auto-discover the server host from the e-mail address.</description></item>
	/// <item><description>Send e-mail and save the copy in Sent Items.</description></item>
	/// <item><description>Download folders (get folder list, message count in each folder and its size in bytes).</description></item>
	/// <item><description>Search, sort and download messages and their parts in different ways.</description></item>
	/// <item><description>Display message contents, save, add and delete attachments.</description></item>
	/// <item><description>Set Unread message flag.</description></item>
	/// <item><description>Manipulate folders (e.g. create).</description></item>
	/// </list>
	/// <code lang="C#">
	/// using System;
	/// using System.Collections.Generic;
	/// using System.Linq;
	/// using System.IO;
	/// using MailBee.EwsMail;
	/// using Microsoft.Exchange.WebServices.Data;
	///
	/// // We need this because MailMessage type exists in both MailBee and Managed EWS.
	/// using MailBeeMailMessage = MailBee.Mime.MailMessage;
	/// using MailBeeAttachment = MailBee.Mime.Attachment;
	///
	/// class Program
	/// {
	/// 	// We use this for displaying all strings but IDs.
	/// 	static string Shorten(string text, int maxLen)
	/// 	{
	/// 		if (text == null || text.Length &lt;= maxLen)
	/// 		{
	/// 			return text;
	/// 		}
	/// 		else
	/// 		{
	/// 			return text.Substring(0, maxLen - 2) + "..";
	/// 		}
	/// 	}
	///
	/// 	// Because IDs usually have diff. endings but the same beginning, we'd better leave ending part.
	/// 	static string ShortenId(string text)
	/// 	{
	/// 		int maxLen = 10;
	/// 		if (text == null || text.Length &lt;= maxLen)
	/// 		{
	/// 			return text;
	/// 		}
	/// 		else
	/// 		{
	/// 			return ".." + text.Substring((text.Length - maxLen) + 2);
	/// 		}
	/// 	}
	///
	/// 	// Remove CRLFs from strings to make console outputs easier to read.
	/// 	static string Flatten(string text)
	/// 	{
	/// 		if (text == null)
	/// 		{
	/// 			return null;
	/// 		}
	/// 		else
	/// 		{
	/// 			return text.Replace("\r\n", " ").Replace('\n', ' ');
	/// 		}
	/// 	}
	///
	/// 	static void Main(string[] args)
	/// 	{
	/// 		// If license key is not set in app.config or Registry, set it here.
	/// 		MailBee.Global.LicenseKey = "MN1XX-XXXXXXXX-XXXX";
	///
	/// 		// Enable self-signed server certificates. Remove this line to connect only to well-established servers with valid certificates.
	/// 		Ews.EnableSslCertValidation = false;
	/// 		Ews ewsClient = new Ews();
	///
	/// 		// Normally, use TimeZoneInfo.Local, or use TimeZoneInfo.Utc if getting "The specified time zone isn't valid" errors.
	/// 		ewsClient.InitEwsClient(ExchangeVersion.Exchange2010_SP1, TimeZoneInfo.Utc);
	/// 		// ewsClient.InitEwsClient(ExchangeVersion.Exchange2013_SP1, TimeZoneInfo.Utc); // If your Exchange server is newer or Office 365.
	///
	/// 		// Log file can be used for debugging. You can also enable .NET Sockets own log by adding System.Net trace listener in app.config file.
	/// 		ewsClient.Log.Enabled = true;
	/// 		ewsClient.Log.Filename = @"C:\Temp\log.txt";
	/// 		ewsClient.Log.Clear();
	///
	/// 		// Disabled Gzip results in more traffic (that's bad) but makes debugging easier ("network.log" file will contain human-readable data).
	/// 		ewsClient.Service.AcceptGzipEncoding = false;
	///
	/// 		string email = "user@contoso.com"; // On-premise Exchange account
	/// 		// string email = "user@company.onmicrosoft.com"; // Microsoft account
	///
	/// 		// Set on-premise Exchange server URL.
	/// 		ewsClient.SetServerUrl("http://domain/EWS/Exchange.asmx");
	/// 		ewsClient.SetCredentials(email, "secret");
	///
	/// 		// Or set Office 365 server URL.
	/// 		// ewsClient.SetServerUrl("https://outlook.office365.com/EWS/Exchange.asmx");
	/// 		// ewsClient.SetCredentials(email, "secret");
	///
	/// 		// Or use autodiscover (must be configured on the Exchange server, Office 365 server has autodiscover working).
	/// 		// ewsClient.Autodiscover(email);
	/// 		// ewsClient.RequireHttps = true;
	/// 		// ewsClient.SetCredentials(email, "secret");
	///
	/// 		// Send a mail message with attachment to myself.
	/// 		MailBeeMailMessage msg = new MailBeeMailMessage();
	/// 		msg.Subject = "Test from EWS";
	/// 		msg.BodyPlainText = "Test at " + DateTime.Now.ToString();
	/// 		msg.BodyHtmlText = "&lt;html&gt;Test at " + DateTime.Now.ToString() + "&lt;/html&gt;";
	/// 		msg.Attachments.Add(@"C:\Temp\file.doc"); // Adjust this path to make it denote an existing file.
	/// 		msg.To.AddFromString("User &lt;user@contoso.com&gt;");
	/// 		msg.From.AsString = "User &lt;user@contoso.com&gt;";
	/// 		msg.SetUniqueMessageID(null);
	/// 		ewsClient.SendMessageAndSaveCopy(msg, null); // Also save copy to Sent Items.
	/// 		// ewsClient.SendMessage(msg); // Or just send.
	///
	/// 		ewsClient.CalculateFolderSizeOnDownload = true;
	/// 		List&lt;EwsFolder&gt; folders = ewsClient.DownloadFolders(null, false, true);
	/// 		foreach (EwsFolder folder in folders)
	/// 		{
	/// 			Console.WriteLine(string.Format("Folder: '{0}', total msgs: {1}, unread: {2}, size in bytes: {3}",
	/// 				folder.ShortName, folder.TotalCount, folder.UnreadCount, folder.Size));
	/// 			Console.WriteLine(folder.FullName);
	/// 		}
	///
	/// 		// Get Sent Items folder from its well-known ID.
	/// 		EwsFolder sentFolder = ewsClient.DownloadFolderById(WellKnownFolderName.SentItems);
	/// 		Console.WriteLine(string.Format("You have {0} sent messages(s)", sentFolder.TotalCount));
	/// 		EwsItemList sentItems = ewsClient.DownloadItems(sentFolder.Id, null, false, EwsItemParts.GenericItem);
	/// 		EwsItem lastSentItem = sentItems.FindLast(i =&gt; i.Subject == "Test from EWS");
	/// 		if (lastSentItem != null)
	/// 		{
	/// 			// Demonstrate deleting messages. It's safe to delete this message because it's a test message we just sent.
	/// 			ewsClient.DeleteItem(lastSentItem.Id);
	/// 			Console.WriteLine("Deleted saved copy of a message we sent above");
	/// 		}
	/// 		else
	/// 		{
	/// 			Console.WriteLine("For some reason, there was no saved copy of a message we sent above");
	/// 		}
	///
	/// 		// Will demonstrate various methods of getting EWS folder ID which then can then be used with many methods and properties.
	/// 		FolderId foldId = null;
	///
	/// 		// Method 1: Get FolderId from folder name.
	/// 		foldId = ewsClient.FindFolderIdByFullName("Inbox");
	///
	/// 		// Method 2: Remember the fact we already have folder list downloaded, grab FolderId from there.
	/// 		// Note: this method is currently not working due to a bug in EWS Managed API.
	/// 		EwsFolder inbox = folders.Find(fold =&gt; (fold.Id.FolderName.HasValue &amp;&amp; fold.Id.FolderName.Value == WellKnownFolderName.Inbox));
	/// 		if (inbox == null)
	/// 		{
	/// 			// You'll most probably end up here.
	/// 			Console.WriteLine("Well-known folders only supported in Exchange 2013 and higher");
	/// 			// You'll also need:
	/// 			// ewsClient.InitEwsClient(ExchangeVersion.Exchange2013_SP1, TimeZoneInfo.Utc);
	/// 			// ewsClient.EnableCompatibilityMode = false;
	/// 			// Update Microsoft.Exchange.WebServices.dll (current version v2.2 crashes when Well-known folder status if retrieved).
	///
	/// 			// For the time being, fallback to searching by name.
	/// 			inbox = folders.Find(fold =&gt; (fold.FullName.ToUpper() == "INBOX"));
	/// 		}
	/// 		if (inbox == null)
	/// 		{
	/// 			Console.WriteLine("Couldn't find Inbox");
	/// 			return;
	/// 		}
	/// 		else
	/// 		{
	/// 			foldId = inbox.Id;
	/// 		}
	///
	/// 		// Method 3: Or simply get it via WellKnownFolderName directly. Easiest method.
	/// 		foldId = WellKnownFolderName.Inbox;
	///
	/// 		Console.WriteLine("Download unread messages, body/headers");
	///
	/// 		// Default view means "return all items in the natural order".
	/// 		ItemView unreadView = null;
	///
	/// 		// Or, modify the default view so that only 10 newest items are returned, newer first.
	/// 		int pageSize = 10;
	/// 		int page = 0;
	///
	/// 		// We'll display items in pages.
	/// 		unreadView = new ItemView(pageSize, 0);
	/// 		unreadView.OrderBy.Add(EmailMessageSchema.DateTimeReceived, SortDirection.Descending);
	/// 		EwsItemList unreadItems = null;
	///
	/// 		// Here we not using DownloadItems which accepts startIndex and count as we don't know in advance how many items we have.
	/// 		// Instead, we're relying on MoreAvailable property from EWS to determine if there are more items left.
	/// 		Console.WriteLine("Press Esc to skip downloading the next page of messages (if any).");
	/// 		Console.WriteLine();
	/// 		while (true)
	/// 		{
	/// 			unreadItems = ewsClient.DownloadItems(foldId, unreadView, false, EwsItemParts.GenericItem | EwsItemParts.MailMessageBody | EwsItemParts.MailMessageRecipients);
	/// 			if (unreadView != null)
	/// 			{
	/// 				Console.WriteLine(string.Format("Downloading up to {0} message(s) starting at offset {1} from total of {2}, {3} message(s) actually downloaded.",
	/// 					pageSize, unreadView.Offset, unreadItems.TotalCount, unreadItems.Count));
	/// 			}
	/// 			foreach (EwsItem item in unreadItems)
	/// 			{
	/// 				Console.WriteLine(string.Format("UID: {0} Text: {1} HTML: {2}",
	/// 					ShortenId(item.UniqueId), Flatten(Shorten(item.BodyPlainText, 40)), Flatten(Shorten(item.BodyHtmlText, 40))));
	/// 				Console.WriteLine();
	/// 			}
	/// 			Console.WriteLine();
	/// 			if (unreadItems.MoreAvailable)
	/// 			{
	/// 				if (Console.KeyAvailable &amp;&amp; Console.ReadKey().Key == ConsoleKey.Escape)
	/// 				{
	/// 					Console.WriteLine("Esc pressed, will skip downloading the remaining pages and proceed to other examples.");
	/// 					break;
	/// 				}
	/// 				else
	/// 				{
	/// 					Console.WriteLine("Will download the next page.");
	/// 				}
	/// 			}
	/// 			else
	/// 			{
	/// 				Console.WriteLine("The last page is done.");
	/// 				break;
	/// 			}
	/// 			unreadView.Offset = unreadItems.NextPageOffset;
	/// 		}
	///
	/// 		Console.WriteLine();
	///
	/// 		Console.WriteLine("Download unread messages, full messages with attachments");
	/// 		unreadItems = ewsClient.DownloadItems(unreadItems, EwsItemParts.MailMessageFull);
	/// 		for (int i = 0; i &lt; unreadItems.Count; i++)
	/// 		{
	/// 			EwsItem item = unreadItems[i];
	/// 			Console.WriteLine(string.Format("ID {0} size: {1}, attachments count: {2}, attachments: {3}", Shorten(item.UniqueId, 10), item.Size,
	/// 				item.MailBeeMessage.Attachments.Count,
	/// 				string.Join(", ", item.MailBeeMessage.Attachments.Cast&lt;MailBeeAttachment&gt;().Select(a =&gt; Shorten(a.Filename, 20)))));
	///
	/// 			// For last message, do additional processing.
	/// 			if (i == unreadItems.Count - 1)
	/// 			{
	/// 				if (item.MailBeeMessage.Attachments.Count &gt; 0)
	/// 				{
	/// 					// Save all attachments using MailBee.
	/// 					item.MailBeeMessage.Attachments.SaveAll(@"C:\Temp", true);
	///
	/// 					// Save a particular attachment using MailBee.
	/// 					item.MailBeeMessage.Attachments[0].SaveToFolder(@"C:\Temp", true);
	/// 				}
	///
	/// 				if (item.NativeMessage.Attachments.Count &gt; 0)
	/// 				{
	/// 					// Demonstrate working with attachments directly via Managed EWS API.
	/// 					Console.WriteLine("  Attachment ID to name:  " +
	/// 						string.Join(", ", item.NativeMessage.Attachments.Select(a =&gt; ShortenId(a.Id) + ": " + Shorten(a.Name, 20))));
	/// 					IEnumerable&lt;FileAttachment&gt; fileAttachs = item.NativeMessage.Attachments.OfType&lt;FileAttachment&gt;();
	/// 					if (fileAttachs.Count() &gt; 0)
	/// 					{
	/// 						Console.WriteLine("  File attachment IDs: " + string.Join(", ", fileAttachs.Select(fa =&gt; ShortenId(fa.Id))));
	/// 						FileAttachment fileAttach = fileAttachs.First();
	/// 						fileAttach.Load(Path.Combine(@"C:\Temp", fileAttach.Name)); // This will save attachment to disk.
	/// 					}
	/// 				}
	///
	/// 				// Add attachment to message and then delete it. This is a kind of action you can only do with EWS and not with POP3 or IMAP, for example
	/// 				// (you cannot alter existing messages in POP3/IMAP, only mark them with flags).
	/// 				Console.WriteLine(string.Format("Attachment count: {0}", item.NativeMessage.Attachments.Count));
	/// 				FileAttachment newAttach = ewsClient.AddAttachmentToItem(item.Id, @"C:\Temp\test.txt", "filename.txt");
	/// 				item.NativeItem.Load();
	/// 				Console.WriteLine(string.Format("Attachment count: {0}", item.NativeMessage.Attachments.Count));
	/// 				Console.WriteLine("Will delete attachment just added");
	/// 				int countAttachsDeleted = ewsClient.DeleteAttachment(item.Id, newAttach.Id, true, true);
	/// 				item.NativeItem.Load();
	/// 				Console.WriteLine(string.Format("Attachment ID: {0}, instances deleted: {1}", ShortenId(newAttach.Id), countAttachsDeleted));
	/// 				Console.WriteLine(string.Format("Attachment count: {0}", item.NativeMessage.Attachments.Count));
	///
	/// 				bool deleteOtherAttachs = false; // Set to true to enable deletion of other attachments. Do this only in test accounts, not in your normal account!
	/// 				if (deleteOtherAttachs)
	/// 				{
	/// 					Console.WriteLine("Will delete the remaining attachments, if any");
	/// 					ewsClient.DeleteAttachments(item.Id);
	/// 					item.NativeItem.Load();
	/// 					Console.WriteLine(string.Format("Attachment count: {0}", item.NativeMessage.Attachments.Count));
	/// 				}
	/// 			}
	///
	/// 		}
	/// 		Console.WriteLine();
	///
	/// 		// Update message flags to mark last message in the folder as unread (just to make sure the search for unread messages below will find at least one message).
	/// 		if (inbox.TotalCount &gt; 0)
	/// 		{
	/// 			EwsItem item = ewsClient.DownloadItem(foldId, 0, EwsItemParts.IdOnly);
	/// 			item.IsRead = true;
	/// 			ewsClient.UpdateItem(item);
	/// 		}
	///
	/// 		// Clear keyboard buffer to avoid earlier Esc strokes alter the code flow below.
	/// 		while (Console.KeyAvailable)
	/// 		{
	/// 			Console.ReadKey();
	/// 		}
	///
	/// 		Console.WriteLine("Search for unread messages via using SearchFilter");
	/// 		SearchFilter filt = null; // "No filter" means "Search all messages".
	/// 		filt = new SearchFilter.IsEqualTo(EmailMessageSchema.IsRead, false); // Modify filter to allow only unread messages.
	/// 		unreadItems = ewsClient.Search(foldId, filt);
	/// 		string unreadUids = string.Join(", ", unreadItems.Select(it =&gt; ShortenId(it.UniqueId)));
	/// 		Console.WriteLine("Unread IDs (you can then pass them to DownloadItems): " + unreadUids);
	/// 		Console.WriteLine();
	///
	/// 		// Simply display all messages in the folder with paging. We know in advance how many items to display so we don't need MoreAvailable and custom ItemView.
	/// 		Console.WriteLine("Display all messages in the folder in paged manner");
	/// 		Console.WriteLine("Press Esc to skip downloading the next page of messages (if any).");
	/// 		Console.WriteLine();
	/// 		EwsItemList items = null;
	/// 		while (page * pageSize &lt; inbox.TotalCount)
	/// 		{
	/// 			// You can replace EwsItemParts.GenericItem with EwsItemParts.MailMessageFull to download full messages (with body/attachments) instead of basic info.
	/// 			// If you do this replacement, item.MailBeeMessage will no longer be null.
	/// 			items = ewsClient.DownloadItems(foldId, page * pageSize, pageSize, true, EwsItemParts.GenericItem);
	/// 			foreach (EwsItem item in items)
	/// 			{
	/// 				if (item.MailBeeMessage == null)
	/// 				{
	/// 					Console.WriteLine(string.Format("To: '{0}', From: '{1}', Subject: '{2}', IsRead: {3}, Size: {4}",
	/// 						Shorten(item.To, 20), Shorten(item.From, 20), Shorten(item.Subject, 20), item.IsRead, item.Size));
	/// 				}
	/// 				else
	/// 				{
	/// 					Console.WriteLine(string.Format("To: '{0}', From: '{1}', Subject: '{2}', IsRead: {3}, Size: {4}, MailBeeMessage.Size: {5}",
	/// 						Shorten(item.To, 20), Shorten(item.From, 20), Shorten(item.Subject, 20), item.IsRead, item.Size, item.MailBeeMessage.Size));
	/// 				}
	/// 			}
	/// 			page++;
	/// 			Console.WriteLine("------------");
	/// 			if (Console.KeyAvailable &amp;&amp; Console.ReadKey().Key == ConsoleKey.Escape)
	/// 			{
	/// 				Console.WriteLine("Esc pressed, will skip downloading the remaining pages and proceed to other examples.");
	/// 				break;
	/// 			}
	/// 		}
	///
	/// 		// Demonstrate working with deeply nested folders. EWS Managed API itself can only work with one level, MailBee adds this functionality on top of EWS.
	/// 		if (!ewsClient.FolderExists("Inbox/2nd level/3rd level"))
	/// 		{
	/// 			// Create a deeply nested folder.
	/// 			ewsClient.CreateFolder("Inbox/2nd level/3rd level", null);
	/// 			Console.WriteLine("Created folder \"Inbox/2nd level/3rd level\"");
	/// 		}
	/// 	}
	/// }
	/// </code>
	/// <code lang="VB">
	/// Imports System.Collections.Generic
	/// Imports System.Linq
	/// Imports System.IO
	/// Imports MailBee.EwsMail
	/// Imports Microsoft.Exchange.WebServices.Data
	///
	/// ' We need this because MailMessage type exists in both MailBee and Managed EWS.
	/// Imports MailBeeMailMessage = MailBee.Mime.MailMessage
	/// Imports MailBeeAttachment = MailBee.Mime.Attachment
	///
	/// Class Program
	/// 	' We use this for displaying all strings but IDs.
	/// 	Private Shared Function Shorten(text As String, maxLen As Integer) As String
	/// 		If text Is Nothing OrElse text.Length &lt;= maxLen Then
	/// 			Return text
	/// 		Else
	/// 			Return text.Substring(0, maxLen - 2) &amp; ".."
	/// 		End If
	/// 	End Function
	///
	/// 	' Because IDs usually have diff. endings but the same beginning, we'd better leave ending part.
	/// 	Private Shared Function ShortenId(text As String) As String
	/// 		Dim maxLen As Integer = 10
	/// 		If text Is Nothing OrElse text.Length &lt;= maxLen Then
	/// 			Return text
	/// 		Else
	/// 			Return ".." &amp; text.Substring((text.Length - maxLen) + 2)
	/// 		End If
	/// 	End Function
	///
	/// 	' Remove CRLFs from strings to make console outputs easier to read.
	/// 	Private Shared Function Flatten(text As String) As String
	/// 		If text Is Nothing Then
	/// 			Return Nothing
	/// 		Else
	/// 			Return text.Replace(vbCrLf, " ").Replace(vbLf, " ")
	/// 		End If
	/// 	End Function
	///
	/// 	Shared Sub Main(args As String())
	/// 		' If license key is not set in app.config or Registry, set it here.
	/// 		MailBee.Global.LicenseKey = "MN1XX-XXXXXXXX-XXXX"
	///
	/// 		' Enable self-signed server certificates. Remove this line to connect only to well-established servers with valid certificates.
	/// 		Ews.EnableSslCertValidation = False
	/// 		Dim ewsClient As New Ews()
	///
	/// 		' Normally, use TimeZoneInfo.Local, or use TimeZoneInfo.Utc if getting "The specified time zone isn't valid" errors.
	/// 		ewsClient.InitEwsClient(ExchangeVersion.Exchange2010_SP1, TimeZoneInfo.Utc)
	/// 		' ewsClient.InitEwsClient(ExchangeVersion.Exchange2013_SP1, TimeZoneInfo.Utc); ' If your Exchange server is newer or Office 365.
	///
	/// 		' Log file can be used for debugging. You can also enable .NET Sockets own log by adding System.Net trace listener in app.config file.
	/// 		ewsClient.Log.Enabled = True
	/// 		ewsClient.Log.Filename = "C:\Temp\log.txt"
	/// 		ewsClient.Log.Clear()
	///
	/// 		' Disabled Gzip results in more traffic (that's bad) but makes debugging easier ("network.log" file will contain human-readable data).
	/// 		ewsClient.Service.AcceptGzipEncoding = False
	///
	/// 		Dim email As String = "user@contoso.com" ' On-premise Exchange account
	/// 		' Dim email As String = "user@company.onmicrosoft.com" ' Microsoft account
	///
	/// 		' Set on-premise Exchange server URL.
	/// 		ewsClient.SetServerUrl("http://domain/EWS/Exchange.asmx")
	/// 		ewsClient.SetCredentials(email, "secret")
	///
	/// 		' Or set Office 365 server URL.
	/// 		' ewsClient.SetServerUrl("https://outlook.office365.com/EWS/Exchange.asmx")
	/// 		' ewsClient.SetCredentials(email, "secret")
	///
	/// 		' Or use autodiscover (must be configured on the Exchange server, Office 365 server has autodiscover working).
	/// 		' ewsClient.Autodiscover(email)
	/// 		' ewsClient.RequireHttps = True
	/// 		' ewsClient.SetCredentials(email, "secret")
	///
	/// 		' Send a mail message with attachment to myself.
	/// 		Dim msg As New MailBeeMailMessage()
	/// 		msg.Subject = "Test from EWS"
	/// 		msg.BodyPlainText = "Test at " &amp; DateTime.Now.ToString()
	/// 		msg.BodyHtmlText = "&lt;html&gt;Test at " &amp; DateTime.Now.ToString() &amp; "&lt;/html&gt;"
	/// 		msg.Attachments.Add("C:\Temp\file.doc") ' Adjust this path to make it denote an existing file.
	/// 		msg.To.AddFromString("User &lt;user@contoso.com&gt;")
	/// 		msg.From.AsString = "User &lt;user@contoso.com&gt;"
	/// 		msg.SetUniqueMessageID(Nothing)
	/// 		ewsClient.SendMessageAndSaveCopy(msg, Nothing) ' Also save copy to Sent Items.
	/// 		' ewsClient.SendMessage(msg) ' Or just send.
	///
	/// 		ewsClient.CalculateFolderSizeOnDownload = True
	/// 		Dim folders As List(Of EwsFolder) = ewsClient.DownloadFolders(Nothing, False, True)
	/// 		For Each folder As EwsFolder In folders
	/// 			Console.WriteLine(String.Format("Folder: '{0}', total msgs: {1}, unread: {2}, size in bytes: {3}",
	/// 				folder.ShortName, folder.TotalCount, folder.UnreadCount, folder.Size))
	/// 			Console.WriteLine(folder.FullName)
	/// 		Next
	///
	/// 		' Get Sent Items folder from its well-known ID.
	/// 		Dim sentFolder As EwsFolder = ewsClient.DownloadFolderById(WellKnownFolderName.SentItems)
	/// 		Console.WriteLine(String.Format("You have {0} sent messages(s)", sentFolder.TotalCount))
	/// 		Dim sentItems As EwsItemList = ewsClient.DownloadItems(sentFolder.Id, Nothing, False, EwsItemParts.GenericItem)
	/// 		Dim lastSentItem As EwsItem = sentItems.FindLast(Function(i) i.Subject = "Test from EWS")
	/// 		If lastSentItem IsNot Nothing Then
	/// 			' Demonstrate deleting messages. It's safe to delete this message because it's a test message we just sent.
	/// 			ewsClient.DeleteItem(lastSentItem.Id)
	/// 			Console.WriteLine("Deleted saved copy of a message we sent above")
	/// 		Else
	/// 			Console.WriteLine("For some reason, there was no saved copy of a message we sent above")
	/// 		End If
	///
	/// 		' Will demonstrate various methods of getting EWS folder ID which then can then be used with many methods and properties.
	/// 		Dim foldId As FolderId = Nothing
	///
	/// 		' Method 1: Get FolderId from folder name.
	/// 		foldId = ewsClient.FindFolderIdByFullName("Inbox")
	///
	/// 		' Method 2: Remember the fact we already have folder list downloaded, grab FolderId from there.
	/// 		' Note: this method is currently not working due to a bug in EWS Managed API.
	/// 		Dim inbox As EwsFolder = folders.Find(Function(fold) (fold.Id.FolderName.HasValue AndAlso fold.Id.FolderName.Value = WellKnownFolderName.Inbox))
	/// 		If inbox Is Nothing Then
	/// 			' You'll most probably end up here.
	/// 			Console.WriteLine("Well-known folders only supported in Exchange 2013 and higher")
	/// 			' You'll also need:
	/// 			' ewsClient.InitEwsClient(ExchangeVersion.Exchange2013_SP1, TimeZoneInfo.Utc)
	/// 			' ewsClient.EnableCompatibilityMode = False
	/// 			' Update Microsoft.Exchange.WebServices.dll (current version v2.2 crashes when Well-known folder status if retrieved).
	///
	/// 			' For the time being, fallback to searching by name.
	/// 			inbox = folders.Find(Function(fold) (fold.FullName.ToUpper() = "INBOX"))
	/// 		End If
	/// 		If inbox Is Nothing Then
	/// 			Console.WriteLine("Couldn't find Inbox")
	/// 			Return
	/// 		Else
	/// 			foldId = inbox.Id
	/// 		End If
	///
	/// 		' Method 3: Or simply get it via WellKnownFolderName directly. Easiest method.
	/// 		foldId = WellKnownFolderName.Inbox
	///
	/// 		Console.WriteLine("Download unread messages, body/headers")
	///
	/// 		' Default view means "return all items in the natural order".
	/// 		Dim unreadView As ItemView = Nothing
	///
	/// 		' Or, modify the default view so that only 10 newest items are returned, newer first.
	/// 		Dim pageSize As Integer = 10
	/// 		Dim page As Integer = 0
	///
	/// 		' We'll display items in pages.
	/// 		unreadView = New ItemView(pageSize, 0)
	/// 		unreadView.OrderBy.Add(EmailMessageSchema.DateTimeReceived, SortDirection.Descending)
	/// 		Dim unreadItems As EwsItemList = Nothing
	///
	/// 		' Here we not using DownloadItems which accepts startIndex and count as we don't know in advance how many items we have.
	/// 		' Instead, we're relying on MoreAvailable property from EWS to determine if there are more items left.
	/// 		Console.WriteLine("Press Esc to skip downloading the next page of messages (if any).")
	/// 		Console.WriteLine()
	/// 		While True
	/// 			unreadItems = ewsClient.DownloadItems(foldId, unreadView, False, EwsItemParts.GenericItem Or EwsItemParts.MailMessageBody Or EwsItemParts.MailMessageRecipients)
	/// 			If unreadView IsNot Nothing Then
	/// 				Console.WriteLine(String.Format("Downloading up to {0} message(s) starting at offset {1} from total of {2}, {3} message(s) actually downloaded.",
	/// 					pageSize, unreadView.Offset, unreadItems.TotalCount, unreadItems.Count))
	/// 			End If
	/// 			For Each item As EwsItem In unreadItems
	/// 				Console.WriteLine(String.Format("UID: {0} Text: {1} HTML: {2}",
	/// 					ShortenId(item.UniqueId), Flatten(Shorten(item.BodyPlainText, 40)), Flatten(Shorten(item.BodyHtmlText, 40))))
	/// 				Console.WriteLine()
	/// 			Next
	/// 			Console.WriteLine()
	/// 			If unreadItems.MoreAvailable Then
	/// 				If Console.KeyAvailable AndAlso Console.ReadKey().Key = ConsoleKey.Escape Then
	/// 					Console.WriteLine("Esc pressed, will skip downloading the remaining pages and proceed to other examples.")
	/// 					Exit While
	/// 				Else
	/// 					Console.WriteLine("Will download the next page.")
	/// 				End If
	/// 			Else
	/// 				Console.WriteLine("The last page is done.")
	/// 				Exit While
	/// 			End If
	/// 			unreadView.Offset = unreadItems.NextPageOffset
	/// 		End While
	///
	/// 		Console.WriteLine()
	///
	/// 		Console.WriteLine("Download unread messages, full messages with attachments")
	/// 		unreadItems = ewsClient.DownloadItems(unreadItems, EwsItemParts.MailMessageFull)
	/// 		For i As Integer = 0 To unreadItems.Count - 1
	/// 			Dim item As EwsItem = unreadItems(i)
	/// 			Console.WriteLine(String.Format("ID {0} size: {1}, attachments count: {2}, attachments: {3}",
	/// 				Shorten(item.UniqueId, 10), item.Size, item.MailBeeMessage.Attachments.Count,
	/// 				String.Join(", ", item.MailBeeMessage.Attachments.Cast(Of MailBeeAttachment)().Select(Function(a) Shorten(a.Filename, 20)))))
	///
	/// 			' For last message, do additional processing.
	/// 			If i = unreadItems.Count - 1 Then
	/// 				If item.MailBeeMessage.Attachments.Count &gt; 0 Then
	/// 					' Save all attachments using MailBee.
	/// 					item.MailBeeMessage.Attachments.SaveAll("C:\Temp", True)
	///
	/// 					' Save a particular attachment using MailBee.
	/// 					item.MailBeeMessage.Attachments(0).SaveToFolder("C:\Temp", True)
	/// 				End If
	///
	/// 				If item.NativeMessage.Attachments.Count &gt; 0 Then
	/// 					' Demonstrate working with attachments directly via Managed EWS API.
	/// 					Console.WriteLine("  Attachment ID to name:  " &amp;
	/// 						String.Join(", ", item.NativeMessage.Attachments.Select(Function(a) ShortenId(a.Id) &amp; ": " &amp; Shorten(a.Name, 20))))
	/// 					Dim fileAttachs As IEnumerable(Of FileAttachment) = item.NativeMessage.Attachments.OfType(Of FileAttachment)()
	/// 					If fileAttachs.Count() &gt; 0 Then
	/// 						Console.WriteLine("  File attachment IDs: " &amp; String.Join(", ", fileAttachs.Select(Function(fa) ShortenId(fa.Id))))
	/// 						Dim fileAttach As FileAttachment = fileAttachs.First()
	/// 						' This will save attachment to disk.
	/// 						fileAttach.Load(Path.Combine("C:\Temp", fileAttach.Name))
	/// 					End If
	/// 				End If
	///
	/// 				' Add attachment to message and then delete it. This is a kind of action you can only do with EWS and not with POP3 or IMAP, for example
	/// 				' (you cannot alter existing messages in POP3/IMAP, only mark them with flags).
	/// 				Console.WriteLine(String.Format("Attachment count: {0}", item.NativeMessage.Attachments.Count))
	/// 				Dim newAttach As FileAttachment = ewsClient.AddAttachmentToItem(item.Id, "C:\Temp\test.txt", "filename.txt")
	/// 				item.NativeItem.Load()
	/// 				Console.WriteLine(String.Format("Attachment count: {0}", item.NativeMessage.Attachments.Count))
	/// 				Console.WriteLine("Will delete attachment just added")
	/// 				Dim countAttachsDeleted As Integer = ewsClient.DeleteAttachment(item.Id, newAttach.Id, True, True)
	/// 				item.NativeItem.Load()
	/// 				Console.WriteLine(String.Format("Attachment ID: {0}, instances deleted: {1}", ShortenId(newAttach.Id), countAttachsDeleted))
	/// 				Console.WriteLine(String.Format("Attachment count: {0}", item.NativeMessage.Attachments.Count))
	///
	/// 				Dim deleteOtherAttachs As Boolean = False
	/// 				' Set to true to enable deletion of other attachments. Do this only in test accounts, not in your normal account!
	/// 				If deleteOtherAttachs Then
	/// 					Console.WriteLine("Will delete the remaining attachments, if any")
	/// 					ewsClient.DeleteAttachments(item.Id)
	/// 					item.NativeItem.Load()
	/// 					Console.WriteLine(String.Format("Attachment count: {0}", item.NativeMessage.Attachments.Count))
	/// 				End If
	///
	/// 			End If
	/// 		Next
	/// 		Console.WriteLine()
	///
	/// 		' Update message flags to mark last message in the folder as unread (just to make sure the search for unread messages below will find at least one message).
	/// 		If inbox.TotalCount &gt; 0 Then
	/// 			Dim item As EwsItem = ewsClient.DownloadItem(foldId, 0, EwsItemParts.IdOnly)
	/// 			item.IsRead = True
	/// 			ewsClient.UpdateItem(item)
	/// 		End If
	///
	/// 		' Clear keyboard buffer to avoid earlier Esc strokes alter the code flow below.
	/// 		While Console.KeyAvailable
	/// 			Console.ReadKey()
	/// 		End While
	///
	/// 		Console.WriteLine("Search for unread messages via using SearchFilter")
	/// 		Dim filt As SearchFilter = Nothing ' "No filter" means "Search all messages".
	/// 		filt = New SearchFilter.IsEqualTo(EmailMessageSchema.IsRead, False) ' Modify filter to allow only unread messages.
	/// 		unreadItems = ewsClient.Search(foldId, filt)
	/// 		Dim unreadUids As String = String.Join(", ", unreadItems.Select(Function(it) ShortenId(it.UniqueId)))
	/// 		Console.WriteLine(Convert.ToString("Unread IDs (you can then pass them to DownloadItems): ") &amp; unreadUids)
	/// 		Console.WriteLine()
	///
	/// 		' Simply display all messages in the folder with paging. We know in advance how many items to display so we don't need MoreAvailable and custom ItemView.
	/// 		Console.WriteLine("Display all messages in the folder in paged manner")
	/// 		Console.WriteLine("Press Esc to skip downloading the next page of messages (if any).")
	/// 		Console.WriteLine()
	/// 		Dim items As EwsItemList = Nothing
	/// 		While page * pageSize &lt; inbox.TotalCount
	/// 			' You can replace EwsItemParts.GenericItem with EwsItemParts.MailMessageFull to download full messages (with body/attachments) instead of basic info.
	/// 			' If you do this replacement, item.MailBeeMessage will no longer be null.
	/// 			items = ewsClient.DownloadItems(foldId, page * pageSize, pageSize, True, EwsItemParts.GenericItem)
	/// 			For Each item As EwsItem In items
	/// 				If item.MailBeeMessage Is Nothing Then
	/// 					Console.WriteLine(String.Format("To: '{0}', From: '{1}', Subject: '{2}', IsRead: {3}, Size: {4}",
	/// 						Shorten(item.To, 20), Shorten(item.From, 20), Shorten(item.Subject, 20), item.IsRead, item.Size))
	/// 				Else
	/// 					Console.WriteLine(String.Format("To: '{0}', From: '{1}', Subject: '{2}', IsRead: {3}, Size: {4}, MailBeeMessage.Size: {5}",
	/// 						Shorten(item.To, 20), Shorten(item.From, 20), Shorten(item.Subject, 20), item.IsRead, item.Size, item.MailBeeMessage.Size))
	/// 				End If
	/// 			Next
	/// 			page += 1
	/// 			Console.WriteLine("------------")
	/// 			If Console.KeyAvailable AndAlso Console.ReadKey().Key = ConsoleKey.Escape Then
	/// 				Console.WriteLine("Esc pressed, will skip downloading the remaining pages and proceed to other examples.")
	/// 				Exit While
	/// 			End If
	/// 		End While
	///
	/// 		' Demonstrate working with deeply nested folders. EWS Managed API itself can only work with one level, MailBee adds this functionality on top of EWS.
	/// 		If Not ewsClient.FolderExists("Inbox/2nd level/3rd level") Then
	/// 			' Create a deeply nested folder.
	/// 			ewsClient.CreateFolder("Inbox/2nd level/3rd level", Nothing)
	/// 			Console.WriteLine("Created folder ""Inbox/2nd level/3rd level""")
	/// 		End If
	/// 	End Sub
	/// End Class
	/// </code>
	/// </example>
	// Token: 0x02000522 RID: 1314
	public class Ews : IComponent
	{
		/// <summary>
		/// Creates an instance of <see cref="T:MailBee.EwsMail.Ews" /> class.
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET EWS not licensed.</exception>
		/// <remarks>This overload requires the license key be already set (such as with <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property,
		/// app.config, web.config, or in Windows registry).</remarks>
		/// <overloads>Creates an instance of <see cref="T:MailBee.EwsMail.Ews" /> class.</overloads>
		// Token: 0x06002AD6 RID: 10966 RVA: 0x000CBD74 File Offset: 0x000CAD74
		public Ews()
			: this(null)
		{
		}

		/// <summary>
		/// Creates and unlocks an instance of <see cref="T:MailBee.EwsMail.Ews" /> class.
		/// </summary>
		/// <param name="licenseKey">The license key. Can be a null reference (<b>Nothing</b> in Visual Basic) in case
		/// if the product is already unlocked (the license key was specified in app.config, web.config, Windows registry, or
		/// in <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property).</param>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET EWS not licensed and the supplied license key is invalid.</exception>
		// Token: 0x06002AD7 RID: 10967 RVA: 0x000CBD7D File Offset: 0x000CAD7D
		public Ews(string licenseKey)
		{
			this.e = new c(this);
			Ews.a(licenseKey);
			this.b = null;
			this.f = false;
			this.a = null;
			this.c = null;
			this.d = null;
		}

		/// <summary>
		/// Closes all opened network connections (if any) and releases any used system resources.
		/// </summary>
		/// <remarks>Actually, there is no need to call this method because this component always disposes resources automatically.</remarks>
		// Token: 0x06002AD8 RID: 10968 RVA: 0x000CBDBA File Offset: 0x000CADBA
		public void Dispose()
		{
			this.Dispose(true);
		}

		/// <summary>
		/// When overridden in a derived class, must release unmanaged and optionally managed
		/// resources used by the component.
		/// </summary>
		/// <param name="disposing"><b>true</b> to release both managed and unmanaged resources;
		/// <b>false</b> to release only unmanaged resources.</param>
		/// <remarks>If the derived class does not use any additional resources, this method
		/// does not need to be overridden. If, however, it's overridden, the developer must also
		/// call <see cref="M:MailBee.EwsMail.Ews.Dispose" /> method of the base class.</remarks>
		// Token: 0x06002AD9 RID: 10969 RVA: 0x000CBDC3 File Offset: 0x000CADC3
		protected virtual void Dispose(bool disposing)
		{
			if (!this.f)
			{
				if (disposing && this.a != null)
				{
					this.a(this, EventArgs.Empty);
				}
				this.f = true;
			}
		}

		/// <summary>
		/// Occurs after the component was disposed.
		/// </summary>
		// Token: 0x1400003C RID: 60
		// (add) Token: 0x06002ADA RID: 10970 RVA: 0x000CBDF0 File Offset: 0x000CADF0
		// (remove) Token: 0x06002ADB RID: 10971 RVA: 0x000CBE28 File Offset: 0x000CAE28
		public event EventHandler Disposed
		{
			[CompilerGenerated]
			add
			{
				EventHandler eventHandler = this.a;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler eventHandler3 = (EventHandler)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.a, eventHandler3, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler eventHandler = this.a;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler eventHandler3 = (EventHandler)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.a, eventHandler3, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
		}

		/// <summary>
		/// Gets or sets the object to be used as a site for the component.
		/// </summary>
		/// <value>A reference to the object to be used as a site for the component.
		/// The default value is a null reference (<b>Nothing</b> in Visual Basic).</value>
		/// <remarks>The developer does not need to set this property. It's used by RAD
		/// tools such as form designers.</remarks>
		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06002ADC RID: 10972 RVA: 0x000CBE5D File Offset: 0x000CAE5D
		// (set) Token: 0x06002ADD RID: 10973 RVA: 0x000CBE65 File Offset: 0x000CAE65
		public virtual ISite Site
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x06002ADE RID: 10974 RVA: 0x000CBE6E File Offset: 0x000CAE6E
		internal bool a()
		{
			return this.c != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.EwsMail.Ews.ErrorOccurred" /> event.
		/// <seealso cref="E:MailBee.EwsMail.Ews.ErrorOccurred" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06002ADF RID: 10975 RVA: 0x000CBE79 File Offset: 0x000CAE79
		protected internal void OnErrorOccurred(ErrorEventArgs args)
		{
			this.e.bp().a(this.c, this, args);
		}

		// Token: 0x06002AE0 RID: 10976 RVA: 0x000CBE93 File Offset: 0x000CAE93
		internal bool b()
		{
			return this.d != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.EwsMail.Ews.LogNewEntry" /> event.
		/// <seealso cref="E:MailBee.EwsMail.Ews.LogNewEntry" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.Pop3Mail.Pop3.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06002AE1 RID: 10977 RVA: 0x000CBE9E File Offset: 0x000CAE9E
		protected internal void OnLogNewEntry(LogNewEntryEventArgs args)
		{
			this.e.bp().a(this.d, this, args);
		}

		/// <summary>
		/// Returns a textual description of the last occurred error.
		/// </summary>
		/// <returns>A string value containing a textual description of the last occurred error.</returns>
		/// <remarks>Error descriptions can be localized or edited by deriving from <see cref="T:MailBee.Resources" />
		/// class.</remarks>
		// Token: 0x06002AE2 RID: 10978 RVA: 0x000CBEB8 File Offset: 0x000CAEB8
		public string GetErrorDescription()
		{
			return this.e.l1();
		}

		/// <summary>
		/// Gets a numeric code of the last error.
		/// </summary>
		/// <value>An integer value containing a numeric code of the last error. The default value is 0.</value>
		/// <remarks>The error code is one of constants defined in <see cref="T:MailBee.ErrorCodes" /> class.</remarks>
		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06002AE3 RID: 10979 RVA: 0x000CBEC5 File Offset: 0x000CAEC5
		public int LastResult
		{
			get
			{
				return this.e.l2();
			}
		}

		/// <summary>
		/// Gets the object used for logging MailBee activities into a file or memory buffer.
		/// </summary>
		/// <value>A reference to the object used for logging MailBee activities into a file or memory buffer.</value>
		/// <remarks>
		/// <para><see cref="T:MailBee.EwsMail.Ews" /> class has its own logging which you can configure using this property. It works all the same for all MailBee network components,
		/// see <see cref="P:MailBee.ImapMail.Imap.Log">Imap.Log</see> for examples.</para>
		/// <para>However, as <see cref="T:MailBee.EwsMail.Ews" /> class is just a wrapper for EWS Managed API library, most of activities take place in its code.
		/// To get more comprehensive logging (such as for debugging), you can also enable tracing of all network requests.
		/// This will let you see what's EWS Managed API layer is doing under the hood.</para>
		/// </remarks>
		/// <example>
		/// This is what you need to add into app.config or web.config to enable tracing of network requests into "network.log" file in the application folder. You can specify absolute path
		/// as well (just make sure your application is allowed to write into the specified location).
		/// <code>
		/// &lt;system.diagnostics&gt;
		///   &lt;sources&gt;
		///     &lt;source name="System.Net" tracemode="protocolonly" maxdatasize="4096"&gt;
		///       &lt;listeners&gt;
		///         &lt;add name="System.Net"/&gt;
		///       &lt;/listeners&gt;
		///     &lt;/source&gt;
		///   &lt;/sources&gt;
		///   &lt;switches&gt;
		///     &lt;add name="System.Net" value="Verbose"/&gt;
		///     &lt;add name="System.Net.Cache" value="Verbose"/&gt;
		///     &lt;add name="System.Net.Http" value="Verbose"/&gt;
		///     &lt;add name="System.Net.Sockets" value="Verbose"/&gt;
		///     &lt;add name="System.Net.WebSockets" value="Verbose"/&gt;
		///   &lt;/switches&gt;
		///   &lt;sharedListeners&gt;
		///     &lt;add name="System.Net"
		///       type="System.Diagnostics.TextWriterTraceListener"
		///       initializeData="network.log"
		///     /&gt;
		///   &lt;/sharedListeners&gt;
		///   &lt;trace autoflush="true"/&gt;
		/// &lt;/system.diagnostics&gt;
		/// </code>
		/// </example>
		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06002AE4 RID: 10980 RVA: 0x000CBED2 File Offset: 0x000CAED2
		public Logger Log
		{
			get
			{
				return this.e.bi();
			}
		}

		/// <summary>
		/// Gets or sets whether the component will throw exceptions on errors.
		/// </summary>
		/// <value>A bool value indicating whether the component will throw exceptions
		/// on errors. The default value is <b>true</b>.</value>
		/// <remarks>When exceptions are disabled and an error occurs, the component methods return <b>false</b>
		/// (or a null reference (<b>Nothing</b> in Visual Basic) if the method normally returns
		/// an object). You can use <see cref="P:MailBee.EwsMail.Ews.LastResult" />,
		/// <see cref="M:MailBee.EwsMail.Ews.GetErrorDescription" /> members to get more information about the error.
		/// <note>Even if this property is set to <b>false</b>, the exceptions which occur
		/// due to errors in MailBee usage will still be thrown. Typical examples of such
		/// errors are: passing invalid arguments to methods, calling methods or settings
		/// properties in illegal state (for instance, an attempt to start an asynchronous
		/// method while another asynchronous method is not yet finished), etc. Such exceptions
		/// indicate programming errors in the application being developed, and thus cannot be
		/// suppressed.</note>
		/// <para>
		/// <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> property does not control whether to throw exceptions which occur due to
		/// logging errors (such as "log file cannot be written to", etc). To control whether logging
		/// exceptions should be thrown, the developer can use <see cref="P:MailBee.Logger.DisableOnException">Log.DisableOnException</see>
		/// property.
		/// </para>
		/// </remarks>
		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06002AE5 RID: 10981 RVA: 0x000CBEDF File Offset: 0x000CAEDF
		// (set) Token: 0x06002AE6 RID: 10982 RVA: 0x000CBEEC File Offset: 0x000CAEEC
		public bool ThrowExceptions
		{
			get
			{
				return this.e.be();
			}
			set
			{
				this.e.ls(value);
			}
		}

		/// <summary>
		/// Occurs when the <see cref="T:MailBee.MailBeeException" /> is thrown.
		/// </summary>
		/// <remarks>
		/// <para>When MailBee encounters any error, it throws the <see cref="T:MailBee.MailBeeException" />.
		/// If <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>false</b>, this even will be raised instead.</para>
		/// <para>Usage pattern for this event is the same for all MailBee classes. <see cref="E:MailBee.ImapMail.Imap.ErrorOccurred">Imap.ErrorOccurred</see> provides typical example.</para>
		/// </remarks>
		// Token: 0x1400003D RID: 61
		// (add) Token: 0x06002AE7 RID: 10983 RVA: 0x000CBEFC File Offset: 0x000CAEFC
		// (remove) Token: 0x06002AE8 RID: 10984 RVA: 0x000CBF34 File Offset: 0x000CAF34
		public event ErrorEventHandler ErrorOccurred
		{
			[CompilerGenerated]
			add
			{
				ErrorEventHandler errorEventHandler = this.c;
				ErrorEventHandler errorEventHandler2;
				do
				{
					errorEventHandler2 = errorEventHandler;
					ErrorEventHandler errorEventHandler3 = (ErrorEventHandler)Delegate.Combine(errorEventHandler2, value);
					errorEventHandler = Interlocked.CompareExchange<ErrorEventHandler>(ref this.c, errorEventHandler3, errorEventHandler2);
				}
				while (errorEventHandler != errorEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				ErrorEventHandler errorEventHandler = this.c;
				ErrorEventHandler errorEventHandler2;
				do
				{
					errorEventHandler2 = errorEventHandler;
					ErrorEventHandler errorEventHandler3 = (ErrorEventHandler)Delegate.Remove(errorEventHandler2, value);
					errorEventHandler = Interlocked.CompareExchange<ErrorEventHandler>(ref this.c, errorEventHandler3, errorEventHandler2);
				}
				while (errorEventHandler != errorEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when an entry is written into the log file (or into the memory buffer
		/// if <see cref="P:MailBee.EwsMail.Ews.Log">Ews.Log</see>.<see cref="P:MailBee.Logger.MemoryLog" /> is <b>true</b>).
		/// </summary>
		/// <remarks>
		/// <para>This event is raised only if logging is turned on (<see cref="P:MailBee.Logger.Enabled" /> is <b>true</b>).</para>
		/// <para>MailBee raises this event BEFORE adding the entry into the the log. Since many
		/// properties of <see cref="P:MailBee.LogNewEntryEventArgs.NewEntry" /> object are editable, the
		/// developer can change the data MailBee will put into the log or even cancel logging the current
		/// entry at all. This may be useful the developer wishes to log only those entires
		/// which meet certain criteria.</para>
		/// <note>Entries added by the developer (through <see cref="M:MailBee.Logger.WriteLine(System.String)" />
		/// method call) do not cause this event to be raised. Thus, it's safe to add user-defined log entries
		/// even in the <see cref="E:MailBee.EwsMail.Ews.LogNewEntry" /> event handler itself. This does not cause endless recursion which
		/// would otherwise occur if <see cref="M:MailBee.Logger.WriteLine(System.String)" /> method called in
		/// <see cref="E:MailBee.EwsMail.Ews.LogNewEntry" /> event handler raised this event again.</note>
		/// <para>Usage pattern for this event is the same for all MailBee classes. <see cref="E:MailBee.ImapMail.Imap.LogNewEntry">Imap.LogNewEntry</see> provides typical example.</para>
		/// </remarks>
		// Token: 0x1400003E RID: 62
		// (add) Token: 0x06002AE9 RID: 10985 RVA: 0x000CBF6C File Offset: 0x000CAF6C
		// (remove) Token: 0x06002AEA RID: 10986 RVA: 0x000CBFA4 File Offset: 0x000CAFA4
		public event LogNewEntryEventHandler LogNewEntry
		{
			[CompilerGenerated]
			add
			{
				LogNewEntryEventHandler logNewEntryEventHandler = this.d;
				LogNewEntryEventHandler logNewEntryEventHandler2;
				do
				{
					logNewEntryEventHandler2 = logNewEntryEventHandler;
					LogNewEntryEventHandler logNewEntryEventHandler3 = (LogNewEntryEventHandler)Delegate.Combine(logNewEntryEventHandler2, value);
					logNewEntryEventHandler = Interlocked.CompareExchange<LogNewEntryEventHandler>(ref this.d, logNewEntryEventHandler3, logNewEntryEventHandler2);
				}
				while (logNewEntryEventHandler != logNewEntryEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				LogNewEntryEventHandler logNewEntryEventHandler = this.d;
				LogNewEntryEventHandler logNewEntryEventHandler2;
				do
				{
					logNewEntryEventHandler2 = logNewEntryEventHandler;
					LogNewEntryEventHandler logNewEntryEventHandler3 = (LogNewEntryEventHandler)Delegate.Remove(logNewEntryEventHandler2, value);
					logNewEntryEventHandler = Interlocked.CompareExchange<LogNewEntryEventHandler>(ref this.d, logNewEntryEventHandler3, logNewEntryEventHandler2);
				}
				while (logNewEntryEventHandler != logNewEntryEventHandler2);
			}
		}

		// Token: 0x06002AEB RID: 10987 RVA: 0x000CBFD9 File Offset: 0x000CAFD9
		private static void a(string A_0)
		{
			Global.a(typeof(Ews), A_0);
		}

		/// <summary>
		/// Sets the default MS Exchange version.
		/// </summary>
		/// <remarks>Before using any EWS methods, you must set the minimum featureset you expect the MS Exchange server to support. This overloads sets Exchange2007_SP1 featureset
		/// (the first version to support EWS). If you need advanced functions which have been added later, use <see cref="M:MailBee.EwsMail.Ews.InitEwsClient(Microsoft.Exchange.WebServices.Data.ExchangeVersion)" /> overload.</remarks>
		// Token: 0x06002AEC RID: 10988 RVA: 0x000CBFEB File Offset: 0x000CAFEB
		public void InitEwsClient()
		{
			this.e.e();
		}

		/// <summary>
		/// Sets the specific MS Exchange version.
		/// </summary>
		/// <param name="version">MS Exchange featureset you expect the server to support.</param>
		/// <remarks>
		/// <para>Before using any EWS methods, you must set the minimum featureset you expect the MS Exchange server to support.</para>
		/// <para>Some functions (for instance, searching folders) are supported in newest versions of MS Exchange only. You need to let the server know that you want to use the featureset
		/// of newer MS Exchange versions using this method.</para>
		/// <para>This method itself does not verify the MS Exchange server version. It just initializes <see cref="T:MailBee.EwsMail.Ews" /> component in the way that any further requests to the server will expect
		/// that its version is not lower than the specified one.</para>
		/// </remarks>
		// Token: 0x06002AED RID: 10989 RVA: 0x000CBFF8 File Offset: 0x000CAFF8
		public void InitEwsClient(ExchangeVersion version)
		{
			this.e.a(version);
		}

		/// <summary>
		/// Sets the specific MS Exchange version.
		/// </summary>
		/// <param name="version">MS Exchange featureset you expect the server to support.</param>
		/// <param name="timeZone">The timezone to be used for all datetime calculations.</param>
		/// <remarks>
		/// <para>Before using any EWS methods, you must set the minimum featureset you expect the MS Exchange server to support.</para>
		/// <para>Some functions (for instance, searching folders) are supported in newest versions of MS Exchange only. You need to let the server know that you want to use the featureset
		/// of newer MS Exchange versions using this method.</para>
		/// <para>This method itself does not verify the MS Exchange server version. It just initializes <see cref="T:MailBee.EwsMail.Ews" /> component in the way that any further requests to the server will expect
		/// that its version is not lower than the specified one.</para>
		/// <para>This overload also lets you redefine the timezone to use if your desired timezone is not local for this computer.</para>
		/// </remarks>
		// Token: 0x06002AEE RID: 10990 RVA: 0x000CC006 File Offset: 0x000CB006
		public void InitEwsClient(ExchangeVersion version, TimeZoneInfo timeZone)
		{
			this.e.a(version, timeZone);
		}

		/// <summary>
		/// Automatically determines the URL of the EWS server.
		/// </summary>
		/// <param name="emailAddress">The e-mail address to autodiscover the EWS server for.</param>
		/// <returns><b>true</b> if the autodiscover attempt succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>For Autodiscover to work, it must be correctly configured on the given MS Exchange server (e.g. https://domain.com/autodiscover/autodiscover.xml must return the valid
		/// XML data). You also need to specify the credentials of a valid Exchange account (usually, the same account you're autodiscovering).</remarks>
		// Token: 0x06002AEF RID: 10991 RVA: 0x000CC015 File Offset: 0x000CB015
		public bool Autodiscover(string emailAddress)
		{
			return this.e.b(true, emailAddress);
		}

		/// <summary>
		/// Gets or sets if only HTTPS end points are allowed by auto-discover procedure.
		/// <seealso cref="M:MailBee.EwsMail.Ews.Autodiscover(System.String)" />
		/// </summary>
		/// <value>If <b>true</b>, only HTTPS end points can be retrieved by auto-discover procedure. If <b>false</b>, both HTTP and HTTPS end points are permitted. The default is <b>false</b>.</value>
		/// <remarks>This value is only meaningful for auto-discovering the server host/port from the e-mail address (<see cref="M:MailBee.EwsMail.Ews.Autodiscover(System.String)" /> method). It controls whether auto-discover procedure should discard HTTP-only host if there is no HTTPS
		/// host assigned as a EWS mail server for the given e-mail address. You can always connect to both HTTP and HTTPS if you manually specify the server host using
		/// <see cref="M:MailBee.EwsMail.Ews.SetServerUrl(System.String)" /> method.</remarks>
		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06002AF0 RID: 10992 RVA: 0x000CC024 File Offset: 0x000CB024
		// (set) Token: 0x06002AF1 RID: 10993 RVA: 0x000CC036 File Offset: 0x000CB036
		public bool RequireHttps
		{
			get
			{
				return this.e.c().g();
			}
			set
			{
				this.e.c().e(value);
			}
		}

		/// <summary>
		/// Gets or sets if SSL certificate of the server must be validated (in case of HTTPS connection).
		/// </summary>
		/// <value>If <b>true</b>, the client will check if the SSL certificate presented by the server is valid. If <b>false</b>, no SSL certificate check is performed. The default is <b>false</b>.</value>
		/// <remarks>This property is static so it affects all instances of <see cref="T:MailBee.EwsMail.Ews" /> class in case if you have many of them.</remarks>
		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06002AF2 RID: 10994 RVA: 0x000CC049 File Offset: 0x000CB049
		// (set) Token: 0x06002AF3 RID: 10995 RVA: 0x000CC050 File Offset: 0x000CB050
		public static bool EnableSslCertValidation
		{
			get
			{
				return global::a.l.d.c();
			}
			set
			{
				global::a.l.d.c(value);
			}
		}

		/// <summary>
		/// Gets or sets if MailBee should work around bugs of Microsoft.Exchange.WebServices.dll library.
		/// </summary>
		/// <value>If <b>true</b>, MailBee will avoid using features which work incorrectly with the current version of EWS Managed API from Microsoft. If <b>false</b>, no feature limitation is performed.
		/// The default value is <b>true</b>.</value>
		/// <remarks>Currently, the only limitation controlled by this property concerns listing well-known folder names when downloading folder list. This functionality is available in Exchange 2013 and higher
		/// but the latest Microsoft.Exchange.WebServices.dll v2.2 still crashes when listing some folders.
		/// <note>This property has no effect if <see cref="M:MailBee.EwsMail.Ews.InitEwsClient(Microsoft.Exchange.WebServices.Data.ExchangeVersion)" /> was called for Exchange version 2007 or 2010 (i.e. prior to 2013).</note>
		/// </remarks>
		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06002AF4 RID: 10996 RVA: 0x000CC058 File Offset: 0x000CB058
		// (set) Token: 0x06002AF5 RID: 10997 RVA: 0x000CC05F File Offset: 0x000CB05F
		public static bool EnableCompatibilityMode
		{
			get
			{
				return global::a.l.d.c();
			}
			set
			{
				global::a.l.d.c(value);
			}
		}

		/// <summary>
		/// Gets or sets which character to use when delimiting nested folder names.
		/// </summary>
		/// <value>The default is '/' (forward slash).</value>
		/// <remarks>EWS itself rarely operates with full folder names so it's mainly MailBee-specific. MailBee will use this delimiter
		/// when returning full folder name such as with <see cref="P:MailBee.EwsMail.EwsFolder.FullName" /> property.</remarks>
		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06002AF6 RID: 10998 RVA: 0x000CC067 File Offset: 0x000CB067
		// (set) Token: 0x06002AF7 RID: 10999 RVA: 0x000CC079 File Offset: 0x000CB079
		public char FolderLevelDelimiter
		{
			get
			{
				return this.e.c().o();
			}
			set
			{
				this.e.c().a(value);
			}
		}

		/// <summary>
		/// Gets or sets if folder download operation must also calculate the folder size in bytes.
		/// </summary>
		/// <value>If <b>true</b>, methods like <see cref="M:MailBee.EwsMail.Ews.DownloadFolders(System.Boolean)" />, <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByShortName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> or <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByFullName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> will also set <see cref="P:MailBee.EwsMail.EwsFolder.Size" /> property in their results; otherwise,
		/// this property value will remain -1. The default is <b>false</b>.</value>
		/// <remarks>Calculating folder size is an expensive operation and therefore is not performed by default.</remarks>
		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06002AF8 RID: 11000 RVA: 0x000CC08C File Offset: 0x000CB08C
		// (set) Token: 0x06002AF9 RID: 11001 RVA: 0x000CC09E File Offset: 0x000CB09E
		public bool CalculateFolderSizeOnDownload
		{
			get
			{
				return this.e.c().l();
			}
			set
			{
				this.e.c().f(value);
			}
		}

		/// <summary>
		/// Gets or sets the top of folder hierarchy in an MS Exchange account.
		/// </summary>
		/// <value>The type of the folder to be referenced as a top of the hierarchy by MailBee methods which work with folders. The default is <b>WellKnownFolderName.MsgFolderRoot</b>.</value>
		/// <remarks>
		/// This property does not change anything in an MS Exchange account. It just lets you change the scope of methods which deal with folders. For instance, by default the scope is limited
		/// to folders which are specific to e-mails. For instance, you can change it to <b>WellKnownFolderName.Root</b> if you need to see all the folders in an account, even ones not related
		/// to e-mail.
		/// </remarks>
		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06002AFA RID: 11002 RVA: 0x000CC0B1 File Offset: 0x000CB0B1
		// (set) Token: 0x06002AFB RID: 11003 RVA: 0x000CC0C3 File Offset: 0x000CB0C3
		public WellKnownFolderName RootFolderType
		{
			get
			{
				return this.e.c().h();
			}
			set
			{
				this.e.c().a(value);
			}
		}

		/// <summary>
		/// Gets or sets the mode of deleting items in EWS.
		/// </summary>
		/// <value>The mode of deleting items. The default value is <b>HardDelete</b> (unrecoverable deletion).</value>
		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06002AFC RID: 11004 RVA: 0x000CC0D6 File Offset: 0x000CB0D6
		// (set) Token: 0x06002AFD RID: 11005 RVA: 0x000CC0E8 File Offset: 0x000CB0E8
		public DeleteMode DeleteMethod
		{
			get
			{
				return this.e.c().n();
			}
			set
			{
				this.e.c().a(value);
			}
		}

		/// <summary>
		/// Gets or sets the default class string to assign to folders being created.
		/// </summary>
		/// <value>The default class string. The default value is "IPF.Note".</value>
		/// <remarks>
		/// <para>This property affects <see cref="M:MailBee.EwsMail.Ews.CreateFolder(System.String,Microsoft.Exchange.WebServices.Data.FolderId)" /> method. Usually, you don't need to change its value unless you need to create non-email folders.</para>
		/// <para>It's allowed to assign <paramref name="value" /> to a null reference (<b>Nothing</b> in Visual Basic) or an empty string. This will cause any folders being created to not have
		/// any FolderClass.</para>
		/// </remarks>
		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06002AFE RID: 11006 RVA: 0x000CC0FB File Offset: 0x000CB0FB
		// (set) Token: 0x06002AFF RID: 11007 RVA: 0x000CC10D File Offset: 0x000CB10D
		public string DefaultFolderClass
		{
			get
			{
				return this.e.c().m();
			}
			set
			{
				this.e.c().e(value);
			}
		}

		/// <summary>
		/// Sets the login and password of the MS Exchange account for subsequent operations.
		/// </summary>
		/// <param name="accountName">The account name or a null reference
		/// (<b>Nothing</b> in Visual Basic) in case if Integrated Windows Authentication must be used.</param>
		/// <param name="password">The account password or a null reference
		/// in case if Integrated Windows Authentication must be used.</param>
		// Token: 0x06002B00 RID: 11008 RVA: 0x000CC120 File Offset: 0x000CB120
		public void SetCredentials(string accountName, string password)
		{
			this.e.c().b(accountName, password);
		}

		/// <summary>
		/// Gets or sets the URL of EWS service on MS Exchange server.
		/// </summary>
		/// <param name="url">The EWS URL.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="url" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <remarks>Using <see cref="M:MailBee.EwsMail.Ews.Autodiscover(System.String)" /> is the preferred way of obtaining EWS URL but it requires that Autodiscover is correctly set up on the server (it's not always so).
		/// Also, Autodiscover can be slow. If this is a concern for you, you can set this URL directly. Typically, it's something like "https://server.com/EWS/Exchange.asmx".
		/// </remarks>
		// Token: 0x06002B01 RID: 11009 RVA: 0x000CC134 File Offset: 0x000CB134
		public void SetServerUrl(string url)
		{
			this.e.c().h(url);
		}

		/// <summary>
		/// Gets <see cref="T:Microsoft.Exchange.WebServices.Data.FolderView" /> instance tuned for listing all the folders in the account.
		/// <seealso cref="M:MailBee.EwsMail.Ews.DownloadFolders(Microsoft.Exchange.WebServices.Data.FolderId,Microsoft.Exchange.WebServices.Data.FolderView,Microsoft.Exchange.WebServices.Data.SearchFilter,System.Boolean)" />
		/// </summary>
		/// <param name="includeSubfolders">If <b>true</b>, subfolders will also be requested; otherwise, only current level folders will be requested.</param>
		/// <returns>A <see cref="T:Microsoft.Exchange.WebServices.Data.FolderView" /> instance you can then pass to <see cref="M:MailBee.EwsMail.Ews.DownloadFolders(Microsoft.Exchange.WebServices.Data.FolderId,Microsoft.Exchange.WebServices.Data.FolderView,Microsoft.Exchange.WebServices.Data.SearchFilter,System.Boolean)">DownloadFolders(FolderId, FolderView, SearchFilter, bool)</see> method which actually downloads the requested
		/// folder list.</returns>
		/// <remarks>Although you can construct <see cref="T:Microsoft.Exchange.WebServices.Data.FolderView" /> objects manually, you can also use this helper method for this. Or, you can use
		/// <see cref="M:MailBee.EwsMail.Ews.DownloadFolders(Microsoft.Exchange.WebServices.Data.FolderId,System.Boolean,System.Boolean)">DownloadFolders(FolderId, bool, bool)</see> overload which does not require <see cref="T:Microsoft.Exchange.WebServices.Data.FolderView" /> object at all.</remarks>
		// Token: 0x06002B02 RID: 11010 RVA: 0x000CC147 File Offset: 0x000CB147
		public FolderView GetFolderView(bool includeSubfolders)
		{
			return this.e.c().d(includeSubfolders);
		}

		/// <summary>
		/// Gets <see cref="T:Microsoft.Exchange.WebServices.Data.SearchFilter" /> instance for reducing the list of the downloaded folders to mail-specific folders.
		/// </summary>
		/// <value>The filter preconfigured to return only mail-specific folders when used with <see cref="M:MailBee.EwsMail.Ews.DownloadFolders(Microsoft.Exchange.WebServices.Data.FolderId,Microsoft.Exchange.WebServices.Data.FolderView,Microsoft.Exchange.WebServices.Data.SearchFilter,System.Boolean)">DownloadFolders(FolderId, FolderView, SearchFilter, bool)</see> method.</value>
		/// <remarks>
		/// <para>This is a helper property, you can construct <see cref="T:Microsoft.Exchange.WebServices.Data.SearchFilter" /> objects manually if you need this.</para>
		/// <para>MailBee considers a folder to be mail-specific is it has FolderClass equal to "IPF.Note" or does not have FolderClass at all. By default, <see cref="M:MailBee.EwsMail.Ews.DownloadFolders(System.Boolean)">DownloadFolders(bool)</see> method and its overloads will list
		/// all the folders in the account. Using <see cref="M:MailBee.EwsMail.Ews.DownloadFolders(Microsoft.Exchange.WebServices.Data.FolderId,Microsoft.Exchange.WebServices.Data.FolderView,Microsoft.Exchange.WebServices.Data.SearchFilter,System.Boolean)">DownloadFolders(FolderId, FolderView, SearchFilter, bool)</see> with <see cref="T:Microsoft.Exchange.WebServices.Data.SearchFilter" /> set to <see cref="P:MailBee.EwsMail.Ews.MessageFoldersFilter" />
		/// lets you limit the output to mail-specific folders only.</para>
		/// </remarks>
		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06002B03 RID: 11011 RVA: 0x000CC15A File Offset: 0x000CB15A
		public SearchFilter MessageFoldersFilter
		{
			get
			{
				return this.e.c().f();
			}
		}

		/// <summary>
		/// Gets a reference to the underlying <see cref="T:Microsoft.Exchange.WebServices.Data.ExchangeService" /> object.
		/// </summary>
		/// <value>A reference to the underlying <see cref="T:Microsoft.Exchange.WebServices.Data.ExchangeService" /> object, or a null reference
		/// (<b>Nothing</b> in Visual Basic) if <see cref="M:MailBee.EwsMail.Ews.InitEwsClient" /> hasn't been called yet.</value>
		/// <remarks>As <see cref="T:MailBee.EwsMail.Ews" /> is just a wrapper around Managed EWS API, this property provides you with the access to that API.
		/// You can use it if you need any functionality not directly exposed by the wrapper.</remarks>
		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06002B04 RID: 11012 RVA: 0x000CC16C File Offset: 0x000CB16C
		public ExchangeService Service
		{
			get
			{
				return this.e.c().k();
			}
		}

		/// <summary>
		/// Makes a test connection to validate the current settings.
		/// </summary>
		/// <returns><b>true</b> if the test connection succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>You can use this method if you need to check if the server URL (or Autodiscover settings), login and password are correct.</remarks>
		// Token: 0x06002B05 RID: 11013 RVA: 0x000CC17E File Offset: 0x000CB17E
		public bool TestConnection()
		{
			return this.e.a(true);
		}

		/// <summary>
		/// Downloads the list of folders of the MS Exchange account.
		/// </summary>
		/// <param name="includeSubfolders">If <b>true</b>, sub-folders will also be returned; otherwise, only the current level of folders.</param>
		/// <returns>The list of folders of the current MS Exchange account under <see cref="P:MailBee.EwsMail.Ews.RootFolderType" />, if the folder list was downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>This method returns the list of sub-folders of <see cref="P:MailBee.EwsMail.Ews.RootFolderType" /> folder (and their own sub-folders if <paramref name="includeSubfolders" /> is <b>true</b>).</remarks>
		// Token: 0x06002B06 RID: 11014 RVA: 0x000CC18C File Offset: 0x000CB18C
		public List<EwsFolder> DownloadFolders(bool includeSubfolders)
		{
			return this.e.a(true, false, includeSubfolders);
		}

		/// <summary>
		/// Downloads the list of folders of the MS Exchange account.
		/// </summary>
		/// <param name="parentFolderId">The ID of the folder for which to return folders. If a null reference (<b>Nothing</b> in Visual Basic), <see cref="P:MailBee.EwsMail.Ews.RootFolderType" /> value will be used.</param>
		/// <param name="includeParentFolder">If <b>true</b>, the folder denoted by <paramref name="parentFolderId" /> will be included in the resulting list; otherwise, it won't be there.</param>
		/// <param name="includeSubfolders">If <b>true</b>, sub-folders will also be returned; otherwise, only the current level of folders.</param>
		/// <returns>The list of folders of the current MS Exchange account under <paramref name="parentFolderId" />, if the folder list was downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>This method returns the list of sub-folders of <paramref name="parentFolderId" /> folder (and their own sub-folders if <paramref name="includeSubfolders" /> is <b>true</b>).</remarks>
		// Token: 0x06002B07 RID: 11015 RVA: 0x000CC19C File Offset: 0x000CB19C
		public List<EwsFolder> DownloadFolders(FolderId parentFolderId, bool includeParentFolder, bool includeSubfolders)
		{
			return this.e.a(true, parentFolderId, includeParentFolder, includeSubfolders);
		}

		/// <summary>
		/// Downloads the list of folders of the MS Exchange account.
		/// </summary>
		/// <param name="parentFolderId">The ID of the folder for which to return folders. If a null reference (<b>Nothing</b> in Visual Basic), <see cref="P:MailBee.EwsMail.Ews.RootFolderType" /> value will be used.</param>
		/// <param name="view">Managed EWS view object which configures how many folders to return, whether or not to include sub-folders, ordering, etc. If a null reference, MailBee will pass the view
		/// which lists no sub-folders, max item count, normal ordering.</param>
		/// <param name="filter">Managed EWS filter which configures what kind of folders to return. If a null reference, no filter will be applied and all kinds of folders will be returned.</param>
		/// <param name="includeParentFolder">If <b>true</b>, the folder denoted by <paramref name="parentFolderId" /> will be included in the resulting list; otherwise, it won't be there.</param>
		/// <returns>The list of folders of the current MS Exchange account under <paramref name="parentFolderId" />, if the folder list was downloaded successfully; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>This method returns the list of sub-folders of <paramref name="parentFolderId" /> folder accordingly the specified settings. If you don't need non-email folders, you can pass
		/// <see cref="P:MailBee.EwsMail.Ews.MessageFoldersFilter" /> property as <paramref name="filter" /> value.</remarks>
		// Token: 0x06002B08 RID: 11016 RVA: 0x000CC1AD File Offset: 0x000CB1AD
		public List<EwsFolder> DownloadFolders(FolderId parentFolderId, FolderView view, SearchFilter filter, bool includeParentFolder)
		{
			return this.e.a(true, parentFolderId, view, filter, includeParentFolder);
		}

		/// <summary>
		/// Checks if the given folder in the specified containing folder exists in the MS Exchange account.
		/// </summary>
		/// <param name="parentFolderId">The ID of the parent folder where to search for the given folder. If a null reference (<b>Nothing</b> in Visual Basic), <see cref="P:MailBee.EwsMail.Ews.RootFolderType" /> will be assumed.</param>
		/// <param name="folderName">The folder name. Null reference or empty string not allowed.</param>
		/// <returns><b>true</b> if the folder exists; otherwise, <b>false</b> (or if an error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>false</b>).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para><paramref name="parentFolderId" /> must be the immediate parent of <paramref name="folderName" /> folder. Also, <paramref name="folderName" /> must be a short name (not a full name with nested folder names in it). You can use <see cref="M:MailBee.EwsMail.Ews.FolderExists(System.String)">FolderExists(string)</see> overload
		/// to search for a folder by its full name.</para>
		/// <para>To get the folder itself (not just the fact whether it exists or not), use <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByShortName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> method.</para>
		/// </remarks>
		// Token: 0x06002B09 RID: 11017 RVA: 0x000CC1C0 File Offset: 0x000CB1C0
		public bool FolderExists(FolderId parentFolderId, string folderName)
		{
			return this.e.d(true, parentFolderId, folderName);
		}

		/// <summary>
		/// Checks if the folder with the specified full name exists in the MS Exchange account.
		/// </summary>
		/// <param name="folderFullName">The full folder name, such as "Inbox/Nested folder/Deeply nested folder". Null reference (<b>Nothing</b> in Visual Basic) or empty string not allowed.</param>
		/// <returns><b>true</b> if the folder exists; otherwise, <b>false</b> (or if an error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>false</b>).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To delimit levels of hierarchy in the folder name, use the same character which is set by <see cref="P:MailBee.EwsMail.Ews.FolderLevelDelimiter" /> property. By default, it's '/' (forward slash).</para>
		/// <note>Scanning the entire folder tree is an expensive operation. If your Exchange account has thousands of folders, consider optimizations like those provided by <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByFullName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> method.</note>
		/// </remarks>
		// Token: 0x06002B0A RID: 11018 RVA: 0x000CC1D0 File Offset: 0x000CB1D0
		public bool FolderExists(string folderFullName)
		{
			return this.e.c(true, folderFullName);
		}

		/// <summary>
		/// Gets the reference to the given folder in the MS Exchange account.
		/// </summary>
		/// <param name="parentFolderId">The ID of the parent folder where to search for the given folder. If a null reference (<b>Nothing</b> in Visual Basic), <see cref="P:MailBee.EwsMail.Ews.RootFolderType" /> will be assumed.</param>
		/// <param name="folderName">The folder name. Null reference or empty string not allowed.</param>
		/// <returns>The <see cref="T:MailBee.EwsMail.EwsFolder" /> object if the folder exists; otherwise, a null reference (or if an error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>false</b>).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para><paramref name="parentFolderId" /> must be the immediate parent of <paramref name="folderName" /> folder. Also, <paramref name="folderName" /> must be a short name (not a full name with nested folder names in it).</para>
		/// <para>You can use <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByFullName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)">DownloadFolderByFullName(FolderId, string)</see> method to search for a folder by its full name.</para>
		/// </remarks>
		// Token: 0x06002B0B RID: 11019 RVA: 0x000CC1DF File Offset: 0x000CB1DF
		public EwsFolder DownloadFolderByShortName(FolderId parentFolderId, string folderName)
		{
			return this.e.c(true, parentFolderId, folderName);
		}

		/// <summary>
		/// Gets the ID of the given folder in the MS Exchange account.
		/// </summary>
		/// <param name="parentFolderId">The ID of the parent folder where to search for the given folder. If a null reference (<b>Nothing</b> in Visual Basic), <see cref="P:MailBee.EwsMail.Ews.RootFolderType" /> will be assumed.</param>
		/// <param name="folderName">The folder name. Null reference or empty string not allowed.</param>
		/// <returns>The <see cref="T:Microsoft.Exchange.WebServices.Data.FolderId" /> object if the folder exists; otherwise, a null reference (or if an error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>false</b>).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para><paramref name="parentFolderId" /> must be the immediate parent of <paramref name="folderName" /> folder. Also, <paramref name="folderName" /> must be a short name (not a full name with nested folder names in it).</para>
		/// <para>Key difference of this method from <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByShortName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> is that it returns just ID. This means that MailBee requests less info from the server making this method a bit more efficient.
		/// However, if you need the detailed info about the folder (e.g. message count, unseen count, etc), use <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByShortName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> instead.</para>
		/// </remarks>
		// Token: 0x06002B0C RID: 11020 RVA: 0x000CC1EF File Offset: 0x000CB1EF
		public FolderId FindFolderIdByShortName(FolderId parentFolderId, string folderName)
		{
			return this.e.a(true, parentFolderId, folderName);
		}

		/// <summary>
		/// Gets the reference to the given folder in the specified containing folder in the MS Exchange account.
		/// </summary>
		/// <param name="containingFolderId">The ID of the containing folder where to search for the given folder. If a null reference (<b>Nothing</b> in Visual Basic), <see cref="P:MailBee.EwsMail.Ews.RootFolderType" /> will be assumed.</param>
		/// <param name="folderFullName">The full folder name, such as "Inbox/Nested folder/Deeply nested folder". Null reference (<b>Nothing</b> in Visual Basic) or empty string not allowed.</param>
		/// <returns>The <see cref="T:MailBee.EwsMail.EwsFolder" /> object if the folder exists; otherwise, a null reference (or if an error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>false</b>).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To delimit levels of hierarchy in the folder name, use the same character which is set by <see cref="P:MailBee.EwsMail.Ews.FolderLevelDelimiter" /> property. By default, it's '/' (forward slash).</para>
		/// <para><paramref name="containingFolderId" /> is just for optimization so you can leave it a null reference. However, if you already know that the folder you're looking for is contained in some upper level folder, you can specify
		/// it there. This will optimize performance as only a subset of all folders in the account will be searched. If you don't know the containing folder, you can use another optimization provided by
		/// <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByFullName(System.String,System.Int32)">DownloadFolderByFullName(string, int)</see> overload.</para>
		/// <para><paramref name="containingFolderId" /> does not need to be the immediate parent of the folder you're looking for, it can be any level up (e.g. you can specify <b>WellKnownFolderName.Inbox</b>
		/// while searching for "Inbox/Nested folder/Deeply nested folder"). Still, more close <paramref name="containingFolderId" />'s level is to <paramref name="folderFullName" />'s level - faster the search will be.</para>
		/// </remarks>
		// Token: 0x06002B0D RID: 11021 RVA: 0x000CC1FF File Offset: 0x000CB1FF
		public EwsFolder DownloadFolderByFullName(FolderId containingFolderId, string folderFullName)
		{
			return this.e.b(true, containingFolderId, folderFullName);
		}

		/// <summary>
		/// Gets the ID of the given folder in the specified containing folder in the MS Exchange account.
		/// </summary>
		/// <param name="containingFolderId">The ID of the containing folder where to search for the given folder. If a null reference (<b>Nothing</b> in Visual Basic), <see cref="P:MailBee.EwsMail.Ews.RootFolderType" /> will be assumed.</param>
		/// <param name="folderFullName">The full folder name, such as "Inbox/Nested folder/Deeply nested folder". Null reference (<b>Nothing</b> in Visual Basic) or empty string not allowed.</param>
		/// <returns>The <see cref="T:Microsoft.Exchange.WebServices.Data.FolderId" /> object if the folder exists; otherwise, a null reference (or if an error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>false</b>).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To delimit levels of hierarchy in the folder name, use the same character which is set by <see cref="P:MailBee.EwsMail.Ews.FolderLevelDelimiter" /> property. By default, it's '/' (forward slash).</para>
		/// <para><paramref name="containingFolderId" /> is just for optimization so you can leave it a null reference. However, if you already know that the folder you're looking for is contained in some upper level folder, you can specify
		/// it there. This will optimize performance as only a subset of all folders in the account will be searched. If you don't know the containing folder, you can use another optimization provided by
		/// <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByFullName(System.String,System.Int32)">FindFolderIdByFullName(string, int)</see> overload.</para>
		/// <para><paramref name="containingFolderId" /> does not need to be the immediate parent of the folder you're looking for, it can be any level up (e.g. you can specify <b>WellKnownFolderName.Inbox</b>
		/// while searching for "Inbox/Nested folder/Deeply nested folder"). Still, more close <paramref name="containingFolderId" />'s level is to <paramref name="folderFullName" />'s level - faster the search will be.</para>
		/// <para>Key difference of this method from <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByFullName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> is that it returns just ID. This means that MailBee requests less info from the server making this method a bit more efficient.
		/// However, if you need the detailed info about the folder (e.g. message count, unseen count, etc), use <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByFullName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> instead.</para>
		/// </remarks>
		// Token: 0x06002B0E RID: 11022 RVA: 0x000CC20F File Offset: 0x000CB20F
		public FolderId FindFolderIdByFullName(FolderId containingFolderId, string folderFullName)
		{
			return this.e.e(true, containingFolderId, folderFullName);
		}

		/// <summary>
		/// Gets the reference to the folder denoted by its full name in the MS Exchange account.
		/// </summary>
		/// <param name="folderFullName">The full folder name, such as "Inbox/Nested folder/Deeply nested folder". Null reference (<b>Nothing</b> in Visual Basic) or empty string not allowed.</param>
		/// <returns>The <see cref="T:MailBee.EwsMail.EwsFolder" /> object if the folder exists; otherwise, a null reference (or if an error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>false</b>).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To delimit levels of hierarchy in the folder name, use the same character which is set by <see cref="P:MailBee.EwsMail.Ews.FolderLevelDelimiter" /> property. By default, it's '/' (forward slash).</para>
		/// <note>Scanning the entire folder tree is an expensive operation. If your Exchange account has thousands of folders, consider optimizations like those provided by <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByFullName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)">DownloadFolderByFullName(FolderId, string)</see>
		/// or <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByFullName(System.String,System.Int32)">DownloadFolderByFullName(string, int)</see> overloads.</note>
		/// </remarks>
		// Token: 0x06002B0F RID: 11023 RVA: 0x000CC21F File Offset: 0x000CB21F
		public EwsFolder DownloadFolderByFullName(string folderFullName)
		{
			return this.e.b(true, null, folderFullName);
		}

		/// <summary>
		/// Gets the ID of the folder denoted by its full name in the MS Exchange account.
		/// </summary>
		/// <param name="folderFullName">The full folder name, such as "Inbox/Nested folder/Deeply nested folder". Null reference (<b>Nothing</b> in Visual Basic) or empty string not allowed.</param>
		/// <returns>The <see cref="T:Microsoft.Exchange.WebServices.Data.FolderId" /> object if the folder exists; otherwise, a null reference (or if an error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>false</b>).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To delimit levels of hierarchy in the folder name, use the same character which is set by <see cref="P:MailBee.EwsMail.Ews.FolderLevelDelimiter" /> property. By default, it's '/' (forward slash).</para>
		/// <para>Key difference of this method from <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByFullName(System.String)" /> is that it returns just ID. This means that MailBee requests less info from the server making this method a bit more efficient.
		/// However, if you need the detailed info about the folder (e.g. message count, unseen count, etc), use <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByFullName(System.String)" /> instead.</para>
		/// <note>Scanning the entire folder tree is an expensive operation. If your Exchange account has thousands of folders, consider optimizations like those provided by <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByFullName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)">FindFolderIdByFullName(FolderId, string)</see>
		/// or <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByFullName(System.String,System.Int32)">FindFolderIdByFullName(string, int)</see> overloads.</note>
		/// </remarks>
		// Token: 0x06002B10 RID: 11024 RVA: 0x000CC22F File Offset: 0x000CB22F
		public FolderId FindFolderIdByFullName(string folderFullName)
		{
			return this.e.e(true, null, folderFullName);
		}

		/// <summary>
		/// Gets the reference to the folder denoted by its full name in the MS Exchange account.
		/// </summary>
		/// <param name="folderFullName">The full folder name, such as "Inbox/Nested folder/Deeply nested folder". Null reference (<b>Nothing</b> in Visual Basic) or empty string not allowed.</param>
		/// <param name="recursionLevel">Specifies how many levels of folder hierarchy to scan in shallow mode before switching to deep traversal mode. If 0, the entire account will be searched in a single operation (deep traversal). Higher values increase the number of search queries to the server
		/// but make each query more lightweight. Negative values not allowed.</param>
		/// <returns>The <see cref="T:MailBee.EwsMail.EwsFolder" /> object if the folder exists; otherwise, a null reference (or if an error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>false</b>).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To delimit levels of hierarchy in the folder name, use the same character which is set by <see cref="P:MailBee.EwsMail.Ews.FolderLevelDelimiter" /> property. By default, it's '/' (forward slash).</para>
		/// <note>This overload exists only for optimization purposes when dealing with very complex and deeply nested folder hierarchies in Exchange accounts.</note>
		/// <para>Scanning the entire folder tree is an expensive operation. If your Exchange account has thousands of folders, this method can be used as an optimization. While <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByFullName(System.String)">DownloadFolderByFullName(string)</see>
		/// overload internally downloads the entire folder tree in a single call (this can time out with complex hierachies), the current overload makes multiple queries, one per hierarchy level. Each query
		/// returns only the folder on the current level, not going deeply.</para>
		/// <para>So, it will find "Inbox" in the message root, then will search "Inbox" folder for "Nested folder", and finally will search "Nested folder" for "Deeply nested folder". This approach is much eaiser for the
		/// server and produces less traffic. The drawback is that multiple requests to the server needed instead of a single one. If you have deeply nested folders, the number of queries can become very high.</para>
		/// <para>At the same time, the value of reducing load on the server with making "flat" searches instead of "deep traversal" diminishes with every level of hierarchy. If you, let's say, have 15625 folders on 6th level of hierarchy
		/// (each folder contains 5 sub-folders, the formula is 5x5x5x5x5x5), you'll typically have 125 lowest-level subfolders in Level 3 folders. It would be a disaster to search through 15625 in a single query but 125 is another deal.
		/// Normally, we'd need 6 queries for each of 6 levels but we can make 3 flat queries to get on Level 3 and then one deep-traversal query over the remaining 125 folders down the road. 4 queries instead of 6.</para>
		/// <para><paramref name="recursionLevel" /> provides tradeoff between request complexity and number of requests. If you set it to 3 (or any larger value), then in the current example we'll do 3 queries, like shown above.
		/// However, if you set it to, let's say, 2, it will do only two queries. The first will search message root for "Inbox" while the second query will load the entire sub-tree of "Inbox" folder.
		/// If your entire account has hundreds of folders but Inbox particularly has not so many sub-folders (although they can be nested quite deeply), you'll get signifacant performance benefit.</para>
		/// <para>The most optimal value of <paramref name="recursionLevel" /> depends on the folder structure of a particular account but the value of 3 can be a good starting point.</para>
		/// <para>Another method of optimization is using <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByFullName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)">DownloadFolderByFullName(FolderId, string)</see> overload (it lets you specify the containing folder
		/// under which tree to perform deep search).</para>
		/// </remarks>
		// Token: 0x06002B11 RID: 11025 RVA: 0x000CC23F File Offset: 0x000CB23F
		public EwsFolder DownloadFolderByFullName(string folderFullName, int recursionLevel)
		{
			return this.e.a(true, folderFullName, recursionLevel);
		}

		/// <summary>
		/// Gets the ID of the given folder in the MS Exchange account.
		/// </summary>
		/// <param name="folderFullName">The full folder name, such as "Inbox/Nested folder/Deeply nested folder". Null reference (<b>Nothing</b> in Visual Basic) or empty string not allowed.</param>
		/// <param name="recursionLevel">Specifies how many levels of folder hierarchy to scan in shallow mode before switching to deep traversal mode. If 0, the entire account will be searched in a single operation (deep traversal). Higher values increase the number of search queries to the server
		/// but make each query more lightweight. Negative values not allowed.</param>
		/// <returns>The <see cref="T:Microsoft.Exchange.WebServices.Data.FolderId" /> object if the folder exists; otherwise, a null reference (or if an error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>false</b>).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>Key difference of this method from <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByFullName(System.String,System.Int32)" /> is that it returns just ID. This means that MailBee requests less info from the server making this method a bit more efficient.
		/// However, if you need the detailed info about the folder (e.g. message count, unseen count, etc), use <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByFullName(System.String,System.Int32)" /> instead.</para>
		/// <note>This overload exists only for optimization purposes when dealing with very complex and deeply nested folder hierarchies in Exchange accounts. <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByFullName(System.String,System.Int32)" /> topic
		/// provides more details on <paramref name="recursionLevel" /> and how it can help improve performance.</note>
		/// </remarks>
		// Token: 0x06002B12 RID: 11026 RVA: 0x000CC24F File Offset: 0x000CB24F
		public FolderId FindFolderIdByFullName(string folderFullName, int recursionLevel)
		{
			return this.e.b(true, folderFullName, recursionLevel);
		}

		/// <overloads>Gets the reference to the folder with given ID in the MS Exchange account.</overloads>
		/// <summary>
		/// Gets the reference to the folder with given ID in the MS Exchange account, also requesting the specified properties.
		/// </summary>
		/// <param name="id">The folder's EWS ID.</param>
		/// <param name="propSet">Extra properties of the folder to request from the Exchange server. If a null reference (<b>Nothing</b> in Visual Basic), basic properties are requested.</param>
		/// <returns>The <see cref="T:MailBee.EwsMail.EwsFolder" /> object if the folder exists; otherwise, a null reference (or if an error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>false</b>).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method is useful if you need to get info for special folders like Sent Items (such as via passing folder's <see cref="T:Microsoft.Exchange.WebServices.Data.WellKnownFolderName" />). This particular overload is for advanced purposes if you need property set different from
		/// those provided by basic <see cref="M:MailBee.EwsMail.Ews.DownloadFolderById(Microsoft.Exchange.WebServices.Data.FolderId)" /> overload.</para>
		/// </remarks>
		// Token: 0x06002B13 RID: 11027 RVA: 0x000CC25F File Offset: 0x000CB25F
		public EwsFolder DownloadFolderById(FolderId id, PropertySet propSet)
		{
			return this.e.a(true, id, propSet);
		}

		/// <overloads>Gets the reference to the folder with given ID in the MS Exchange account.</overloads>
		/// <summary>
		/// Gets the reference to the folder with given ID in the MS Exchange account.
		/// </summary>
		/// <param name="id">The folder's EWS ID.</param>
		/// <returns>The <see cref="T:MailBee.EwsMail.EwsFolder" /> object if the folder exists; otherwise, a null reference (or if an error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>false</b>).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This method is useful if you need to get info for special folders like Sent Items (such as via passing folder's <see cref="T:Microsoft.Exchange.WebServices.Data.WellKnownFolderName" />). See <see cref="T:MailBee.EwsMail.Ews" /> topic for example.</para>
		/// <para>This overload requests basic folder info (so-called First Class Properties) and also folder names (and also folder size if <see cref="P:MailBee.EwsMail.Ews.CalculateFolderSizeOnDownload" />
		/// is <b>true</b>).</para>
		/// </remarks>
		// Token: 0x06002B14 RID: 11028 RVA: 0x000CC26F File Offset: 0x000CB26F
		public EwsFolder DownloadFolderById(FolderId id)
		{
			return this.e.a(true, id);
		}

		/// <summary>
		/// Finds the <see cref="T:MailBee.EwsMail.EwsFolder" /> in the given list by the folder's full name.
		/// </summary>
		/// <param name="folderFullName">The full folder name.</param>
		/// <param name="folders">The list of folders to search.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="folderFullName" /> or <paramref name="folders" /> a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <returns>The reference to the <see cref="T:MailBee.EwsMail.EwsFolder" /> object denoted by the given folder's full name, or a null reference if there is no such folder in the provided list.</returns>
		/// <remarks>
		/// <para>This method does not send anything to the MS Exchange server. It just performs search over the provided collection. To get the list of folders which you can then supply to this method, you
		/// can use <see cref="M:MailBee.EwsMail.Ews.DownloadFolders(System.Boolean)" /> method.</para>
		/// <para>To delimit levels of hierarchy in the folder name, use the same character which is set by <see cref="P:MailBee.EwsMail.Ews.FolderLevelDelimiter" /> property. By default, it's '/' (forward slash).</para>
		/// <note>Although you could always call a method like <see cref="M:MailBee.EwsMail.Ews.DownloadFolderByFullName(System.String)" /> to find folders, it may not be effective if you need to make multiple
		/// folder search queries. If (instead of making a network query each time) you download folders only once and then access the cached list with <see cref="M:MailBee.EwsMail.Ews.GetFolderByName(System.String,System.Collections.Generic.List{MailBee.EwsMail.EwsFolder})" /> method, you'll achieve better performance.</note>
		/// </remarks>
		// Token: 0x06002B15 RID: 11029 RVA: 0x000CC27E File Offset: 0x000CB27E
		public EwsFolder GetFolderByName(string folderFullName, List<EwsFolder> folders)
		{
			return this.e.c().a(folderFullName, folders);
		}

		/// <summary>
		/// Creates a folder in the MS Exchange account.
		/// </summary>
		/// <param name="newFolderName">The folder name. Null reference (<b>Nothing</b> in Visual Basic) or empty string not allowed.</param>
		/// <param name="parentFolderId">The ID of the parent folder where to create the new folder. If a null reference (<b>Nothing</b> in Visual Basic), <see cref="P:MailBee.EwsMail.Ews.RootFolderType" /> will be assumed.</param>
		/// <returns><b>true</b> if succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para><paramref name="newFolderName" /> must be a short name (not a full name with nested folder names in it). To create a folder by its full name, you'll need to create all levels separately
		/// (if they do not already exist).</para>
		/// </remarks>
		// Token: 0x06002B16 RID: 11030 RVA: 0x000CC292 File Offset: 0x000CB292
		public bool CreateFolder(string newFolderName, FolderId parentFolderId)
		{
			return this.e.b(true, newFolderName, parentFolderId);
		}

		/// <summary>
		/// Renames a folder in the MS Exchange account.
		/// </summary>
		/// <param name="folderNewName">The new name of the folder. Null reference (<b>Nothing</b> in Visual Basic) or empty string not allowed.</param>
		/// <param name="id">The ID of the folder being renamed. Null reference not allowed.</param>
		/// <returns><b>true</b> if succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para><paramref name="folderNewName" /> must be a short name (not a full name with nested folder names in it).
		/// You can use <see cref="M:MailBee.EwsMail.Ews.RenameOrMoveFolder(System.String,System.String,System.Collections.Generic.List{MailBee.EwsMail.EwsFolder})" /> method to rename a folder by its full name.</para>
		/// </remarks>
		// Token: 0x06002B17 RID: 11031 RVA: 0x000CC2A2 File Offset: 0x000CB2A2
		public bool RenameFolder(string folderNewName, FolderId id)
		{
			return this.e.a(true, folderNewName, id);
		}

		/// <summary>
		/// Moves a folder into another folder.
		/// </summary>
		/// <param name="id">The ID of the folder to move. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="destinationFolderId">The ID of the parent destination folder. Null reference not allowed.</param>
		/// <returns><b>true</b> if succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// You can use <see cref="M:MailBee.EwsMail.Ews.RenameOrMoveFolder(System.String,System.String,System.Collections.Generic.List{MailBee.EwsMail.EwsFolder})" /> method to move a folder by its full name.
		/// </remarks>
		// Token: 0x06002B18 RID: 11032 RVA: 0x000CC2B2 File Offset: 0x000CB2B2
		public bool MoveFolder(FolderId id, FolderId destinationFolderId)
		{
			return this.e.a(true, id, destinationFolderId);
		}

		/// <summary>
		/// Renames or moves a folder denoted by its full name rather than by ID.
		/// </summary>
		/// <param name="folderOldFullName">The full name of the folder to rename or move. Null reference (<b>Nothing</b> in Visual Basic) or empty string not allowed.</param>
		/// <param name="folderNewFullName">The full name the folder should get upon moving/renaming. Null reference or empty string not allowed.</param>
		/// <param name="allFolders">The list of all folders in the account. You can leave it a null reference but MailBee will have to make a few additional network queries to locate the given folders in the Exchange account.</param>
		/// <returns><b>true</b> if succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="folderOldFullName" /> denotes non-existing folder or <paramref name="folderNewFullName" /> denotes the path with non-existing parent folder or
		/// <paramref name="folderNewFullName" /> folder already exists and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To delimit levels of hierarchy in folder names, use the same character which is set by <see cref="P:MailBee.EwsMail.Ews.FolderLevelDelimiter" /> property. By default, it's '/' (forward slash).</para>
		/// <para><paramref name="allFolders" /> parameter serves optimization purpose only. EWS does not support working with full folder names so MailBee emulates this by finding folders in the MS Exchange account.
		/// So, when you need to do something with a folder denoted by its full name, MailBee needs the list of all the folders where it can find the actual item. Usually, you can let MailBee find the folders needed (if
		/// <paramref name="allFolders" /> is not set). In advanced cases (if you want to optimize performance) you can supply the list of folders yourself (for instance, you may get it with <see cref="M:MailBee.EwsMail.Ews.DownloadFolders(System.Boolean)" /> method).
		/// In this case, <paramref name="allFolders" /> list must include all the folders in the account. Otherwise, you may get <see cref="T:MailBee.MailBeeInvalidArgumentException" />.</para>
		/// <para>Also, <paramref name="folderNewFullName" /> must denote a folder within an existing parent folder (or in the account root). This method cannot create multiple levels of folder hierarchy at once.
		/// I.e. EWS will fail if you specified <paramref name="folderNewFullName" /> as "A/B/C" but there is no "A/B" folder already in the account. First, you need to create "A" and then "A/B".</para>
		/// </remarks>
		// Token: 0x06002B19 RID: 11033 RVA: 0x000CC2C2 File Offset: 0x000CB2C2
		public bool RenameOrMoveFolder(string folderOldFullName, string folderNewFullName, List<EwsFolder> allFolders)
		{
			return this.e.a(true, folderOldFullName, folderNewFullName, allFolders);
		}

		/// <summary>
		/// Deletes a folder with the specified ID.
		/// </summary>
		/// <param name="id">The ID of the folder to delete. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <returns><b>true</b> if succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To delete a folder by its name, first locate its ID with <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByShortName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> or <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByFullName(System.String)" /> method.</para>
		/// <para>To control how items are deleted (e.g. to Trash or permanently), use <see cref="P:MailBee.EwsMail.Ews.DeleteMethod" /> property.</para>
		/// <para>This method can delete non-empty folders.</para>
		/// </remarks>
		// Token: 0x06002B1A RID: 11034 RVA: 0x000CC2D3 File Offset: 0x000CB2D3
		public bool DeleteFolder(FolderId id)
		{
			return this.e.b(true, id);
		}

		/// <summary>
		/// Empties a folder with the specified ID.
		/// </summary>
		/// <param name="id">The ID of the folder to empty. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="deleteSubFolders">If <b>true</b>, sub-folders will be deleted as well as items in the folder itself. Otherwise, only items in the folder itself will be deleted.</param>
		/// <returns><b>true</b> if succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To empty a folder by its name, first locate its ID with <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByShortName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> or <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByFullName(System.String)" /> method.</para>
		/// <para>To control how items are deleted (e.g. to Trash or permanently), use <see cref="P:MailBee.EwsMail.Ews.DeleteMethod" /> property.</para>
		/// </remarks>
		// Token: 0x06002B1B RID: 11035 RVA: 0x000CC2E2 File Offset: 0x000CB2E2
		public bool EmptyFolder(FolderId id, bool deleteSubFolders)
		{
			return this.e.b(true, id, deleteSubFolders);
		}

		/// <summary>
		/// Creates EWS Managed API <see cref="T:Microsoft.Exchange.WebServices.Data.PropertySet" /> object.
		/// </summary>
		/// <param name="parts">A set of EWS item parts to be requested for 'download item' operations.</param>
		/// <returns>A <see cref="T:Microsoft.Exchange.WebServices.Data.PropertySet" /> instance configured accordingly the specified parameters.</returns>
		/// <remarks>
		/// <para>This is a helper method for advanced purposes. You can use it with <see cref="M:MailBee.EwsMail.Ews.DownloadItems(Microsoft.Exchange.WebServices.Data.FolderId,Microsoft.Exchange.WebServices.Data.ItemView,System.Boolean,Microsoft.Exchange.WebServices.Data.PropertySet)">DownloadItems(FolderId, ItemView, bool, PropertySet)</see>
		/// and <see cref="M:MailBee.EwsMail.Ews.DownloadItem(Microsoft.Exchange.WebServices.Data.ItemId,Microsoft.Exchange.WebServices.Data.PropertySet)">DownloadItem(ItemId, PropertySet)</see> methods when you need to work directly with EWS Managed API types.</para>
		/// <para>Most applications will not use <see cref="T:Microsoft.Exchange.WebServices.Data.PropertySet" /> objects directly as they can use
		/// <see cref="M:MailBee.EwsMail.Ews.DownloadItems(Microsoft.Exchange.WebServices.Data.FolderId,Microsoft.Exchange.WebServices.Data.ItemView,System.Boolean,MailBee.EwsMail.EwsItemParts)">DownloadItems(FolderId, ItemView, bool, EwsItemParts)</see> and
		/// <see cref="M:MailBee.EwsMail.Ews.DownloadItem(Microsoft.Exchange.WebServices.Data.ItemId,MailBee.EwsMail.EwsItemParts)">DownloadItem(ItemId, EwsItemParts)</see> overloads which hide <see cref="T:Microsoft.Exchange.WebServices.Data.PropertySet" /> complexity from the developer.</para>
		/// </remarks>
		// Token: 0x06002B1C RID: 11036 RVA: 0x000CC2F2 File Offset: 0x000CB2F2
		public PropertySet CreatePropSet(EwsItemParts parts)
		{
			return this.e.c().a(parts);
		}

		/// <overloads>Downloads MS Exchange items (mail messages, etc).</overloads>
		/// <summary>
		/// Downloads all or unread items in the specified folder.
		/// <param name="unreadOnly">If <b>true</b>, only unread items are downloaded; otherwise, all the items.</param>
		/// </summary>
		/// <param name="id">The ID of the folder. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="unreadOnly">If <b>true</b>, only unread items are considered for download; otherwise, all the items.</param>
		/// <returns>The list of all/unread items in the given folder, or a null reference (<b>Nothing</b> in Visual Basic) on error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To specify the folder by its name, first get its ID with <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByShortName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> or <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByFullName(System.String)" /> method.</para>
		/// <para>This method can be slow or even time out for folders with thousands of items. For large folders, it's recommended to use overloads which let you specify item ranges.</para>
		/// <note>This overload downloads only basic properties of Exchange items. You need to use other overloads to get full e-mail messages.</note>
		/// </remarks>
		// Token: 0x06002B1D RID: 11037 RVA: 0x000CC305 File Offset: 0x000CB305
		public EwsItemList DownloadItems(FolderId id, bool unreadOnly)
		{
			return this.e.a(true, id, unreadOnly);
		}

		/// <summary>
		/// Downloads items in the specified folder in the specified <see cref="T:Microsoft.Exchange.WebServices.Data.ItemView" /> range.
		/// </summary>
		/// <param name="id">The ID of the folder. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="view">The settings which describe how many items to download, offset, and sort ordering. If a null reference, all the matching items are downloaded and the sorting order is default (usually, "newer first").</param>
		/// <param name="unreadOnly">If <b>true</b>, only unread items are considered for download; otherwise, all the items.</param>
		/// <returns>The list of items in the given folder, or a null reference (<b>Nothing</b> in Visual Basic) on error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To specify the folder by its name, first get its ID with <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByShortName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> or <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByFullName(System.String)" /> method.</para>
		/// <para>This overload lets you specify EWS's <see cref="T:Microsoft.Exchange.WebServices.Data.ItemView" /> object to configure ordering and paging of the results.
		/// Alternatively, you can download all IDs of all items using <see cref="M:MailBee.EwsMail.Ews.DownloadItemIds(Microsoft.Exchange.WebServices.Data.FolderId,System.Boolean)" /> method and then use <see cref="M:MailBee.EwsMail.Ews.DownloadItems(System.Collections.Generic.IEnumerable{MailBee.EwsMail.EwsItem},MailBee.EwsMail.EwsItemParts)">
		/// DownloadItems(IEnumerable&lt;EwsItem&gt;, EwsItemParts)</see> overload to download the requested items.</para>
		/// <para>You can also use <see cref="M:MailBee.EwsMail.Ews.DownloadItems(Microsoft.Exchange.WebServices.Data.FolderId,System.Int32,System.Int32,System.Boolean)">DownloadItems(FolderId, int, int, bool)</see> overload if you have a range of messages you want to download.</para>
		/// <note>This overload downloads only basic properties of Exchange items. You need to use other overloads to get full e-mail messages.</note>
		/// </remarks>
		// Token: 0x06002B1E RID: 11038 RVA: 0x000CC315 File Offset: 0x000CB315
		public EwsItemList DownloadItems(FolderId id, ItemView view, bool unreadOnly)
		{
			return this.e.b(true, id, view, unreadOnly);
		}

		/// <summary>
		/// Downloads items in the specified folder in the specified <see cref="T:Microsoft.Exchange.WebServices.Data.ItemView" /> range using <see cref="T:Microsoft.Exchange.WebServices.Data.PropertySet" /> settings.
		/// </summary>
		/// <param name="id">The ID of the folder. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="view">The settings which specify how many items to download, offset, and sort ordering. If a null reference, all the matching items are downloaded and the sorting order is default (usually, "newer first").</param>
		/// <param name="unreadOnly">If <b>true</b>, only unread items are considered for download; otherwise, all the items.</param>
		/// <param name="properties">The settings which specify which portions of MS Exchange items to download (e.g. item ID, mail header, body, etc).
		/// If a null reference, only item ID is requested.</param>
		/// <returns>The list of items in the given folder, or a null reference (<b>Nothing</b> in Visual Basic) on error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To specify the folder by its name, first get its ID with <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByShortName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> or <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByFullName(System.String)" /> method.</para>
		/// <para>This overload lets you specify EWS's <see cref="T:Microsoft.Exchange.WebServices.Data.ItemView" /> object to configure ordering and paging of the results.
		/// Alternatively, you can download all IDs of all items using <see cref="M:MailBee.EwsMail.Ews.DownloadItemIds(Microsoft.Exchange.WebServices.Data.FolderId,System.Boolean)" /> method and then use <see cref="M:MailBee.EwsMail.Ews.DownloadItems(System.Collections.Generic.IEnumerable{MailBee.EwsMail.EwsItem},MailBee.EwsMail.EwsItemParts)">
		/// DownloadItems(IEnumerable&lt;EwsItem&gt;, EwsItemParts)</see> overload to download the requested items.</para>
		/// <para>You can also use <see cref="M:MailBee.EwsMail.Ews.DownloadItems(Microsoft.Exchange.WebServices.Data.FolderId,System.Int32,System.Int32,System.Boolean,Microsoft.Exchange.WebServices.Data.PropertySet)">DownloadItems(FolderId, int, int, bool, PropertySet)</see> overload if you have a range of messages you want to download.</para>
		/// <para>As for <paramref name="properties" /> parameter, You can build <see cref="T:Microsoft.Exchange.WebServices.Data.PropertySet" /> object manually or use <see cref="M:MailBee.EwsMail.Ews.CreatePropSet(MailBee.EwsMail.EwsItemParts)" /> method for this.</para>
		/// <note><paramref name="view" /> parameter (<see cref="T:Microsoft.Exchange.WebServices.Data.ItemView" /> object) has its own <see cref="P:Microsoft.Exchange.WebServices.Data.ViewBase.PropertySet" /> setting. It's not used by this method so it's recommended to leave the default value.
		/// If you need this value to be actually consumed, consider <see cref="M:MailBee.EwsMail.Ews.Search(Microsoft.Exchange.WebServices.Data.FolderId,Microsoft.Exchange.WebServices.Data.SearchFilter,Microsoft.Exchange.WebServices.Data.ItemView)" /> method instead.</note>
		/// </remarks>
		// Token: 0x06002B1F RID: 11039 RVA: 0x000CC326 File Offset: 0x000CB326
		public EwsItemList DownloadItems(FolderId id, ItemView view, bool unreadOnly, PropertySet properties)
		{
			return this.e.a(true, id, view, unreadOnly, properties);
		}

		/// <summary>
		/// Downloads the specified portions of the items in the specified <see cref="T:Microsoft.Exchange.WebServices.Data.ItemView" /> range in the specified folder.
		/// </summary>
		/// <param name="id">The ID of the folder. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="view">The settings which specify how many items to download, offset, and sort ordering. If a null reference, all the matching items in the folder are downloaded and the sorting order is default (usually, "newer first").</param>
		/// <param name="unreadOnly">If <b>true</b>, only unread items are considered for download; otherwise, all the items.</param>
		/// <param name="parts">The settings which specify which portions of MS Exchange items to download (e.g. item ID, mail header, body, etc). You can combine multiple values.</param>
		/// <returns>The list of items in the given folder, or a null reference (<b>Nothing</b> in Visual Basic) on error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To specify the folder by its name, first get its ID with <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByShortName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> or <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByFullName(System.String)" /> method.</para>
		/// <para>This overload lets you specify EWS's <see cref="T:Microsoft.Exchange.WebServices.Data.ItemView" /> object to configure ordering and paging of the results.
		/// Alternatively, you can download all IDs of all items using <see cref="M:MailBee.EwsMail.Ews.DownloadItemIds(Microsoft.Exchange.WebServices.Data.FolderId,System.Boolean)" /> method and then use <see cref="M:MailBee.EwsMail.Ews.DownloadItems(System.Collections.Generic.IEnumerable{MailBee.EwsMail.EwsItem},MailBee.EwsMail.EwsItemParts)">
		/// DownloadItems(IEnumerable&lt;EwsItem&gt;, EwsItemParts)</see> overload to download the requested items.</para>
		/// <para>You can also use <see cref="M:MailBee.EwsMail.Ews.DownloadItems(Microsoft.Exchange.WebServices.Data.FolderId,System.Int32,System.Int32,System.Boolean,MailBee.EwsMail.EwsItemParts)">DownloadItems(FolderId, int, int, bool, EwsItemParts)</see> overload if you have a range of messages you want to download.</para>
		/// <para>With the current overload you can download entire messages by passing <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageFull" /> as <paramref name="parts" /> parameter value.</para>
		/// </remarks>
		// Token: 0x06002B20 RID: 11040 RVA: 0x000CC339 File Offset: 0x000CB339
		public EwsItemList DownloadItems(FolderId id, ItemView view, bool unreadOnly, EwsItemParts parts)
		{
			return this.e.a(true, id, view, unreadOnly, parts);
		}

		/// <summary>
		/// Downloads items in the specified folder in the specified range.
		/// </summary>
		/// <param name="id">The ID of the folder. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="startIndex">The zero-based index of the first message in the range to be downloaded.</param>
		/// <param name="count">Number of items to be downloaded.</param>
		/// <param name="unreadOnly">If <b>true</b>, only unread items are considered for download; otherwise, all the items.</param>
		/// <returns>The list of items in the given folder, or a null reference (<b>Nothing</b> in Visual Basic) on error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To specify the folder by its name, first get its ID with <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByShortName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> or <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByFullName(System.String)" /> method.</para>
		/// <note>This overload downloads only basic properties of Exchange items. You need to use other overloads (such as those accepting the parameter of <see cref="T:MailBee.EwsMail.EwsItemParts" /> type) to get full e-mail messages.</note>
		/// <note>In EWS, message indices start from 0 while in IMAP and POP3 they start from 1. Also, items are returned in the default sorting order which usually means "newer first" in Exchange.
		/// In IMAP/POP3, "older first" is the default. To change sorting order, use overloads accepting the parameter of <see cref="T:Microsoft.Exchange.WebServices.Data.ItemView" /> type.</note>
		/// </remarks>
		// Token: 0x06002B21 RID: 11041 RVA: 0x000CC34C File Offset: 0x000CB34C
		public EwsItemList DownloadItems(FolderId id, int startIndex, int count, bool unreadOnly)
		{
			return this.e.a(true, id, startIndex, count, unreadOnly);
		}

		/// <summary>
		/// Downloads items in the specified folder in the specified range using <see cref="T:Microsoft.Exchange.WebServices.Data.PropertySet" /> settings.
		/// </summary>
		/// <param name="id">The ID of the folder. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="startIndex">The zero-based index of the first message in the range to be downloaded.</param>
		/// <param name="count">Number of items to be downloaded.</param>
		/// <param name="unreadOnly">If <b>true</b>, only unread items are considered for download; otherwise, all the items.</param>
		/// <param name="properties">The settings which specify which portions of MS Exchange items to download (e.g. item ID, mail header, body, etc).
		/// If a null reference, only item ID is requested.</param>
		/// <returns>The list of items in the given folder, or a null reference (<b>Nothing</b> in Visual Basic) on error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To specify the folder by its name, first get its ID with <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByShortName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> or <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByFullName(System.String)" /> method.</para>
		/// <para>This is advanced overload which lets you request item parts in the native way of Exchange EWS (via <see cref="T:Microsoft.Exchange.WebServices.Data.PropertySet" /> obejct). If you just want to dowload full messages with attachments,
		/// use <see cref="M:MailBee.EwsMail.Ews.DownloadItems(Microsoft.Exchange.WebServices.Data.FolderId,System.Int32,System.Int32,System.Boolean,MailBee.EwsMail.EwsItemParts)" /> overload and pass <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageFull" /> as <i>parts</i> parameter value.</para>
		/// <note>In EWS, message indices start from 0 while in IMAP and POP3 they start from 1. Also, items are returned in the default sorting order which usually means "newer first" in Exchange.
		/// In IMAP/POP3, "older first" is the default. To change sorting order, use overloads accepting the parameter of <see cref="T:Microsoft.Exchange.WebServices.Data.ItemView" /> type.</note>
		/// </remarks>
		// Token: 0x06002B22 RID: 11042 RVA: 0x000CC35F File Offset: 0x000CB35F
		public EwsItemList DownloadItems(FolderId id, int startIndex, int count, bool unreadOnly, PropertySet properties)
		{
			return this.e.a(true, id, startIndex, count, unreadOnly, properties);
		}

		/// <summary>
		/// Downloads the specified portions of Exchange items in the specified folder in the specified range.
		/// </summary>
		/// <param name="id">The ID of the folder. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="startIndex">The zero-based index of the first message in the range to be downloaded.</param>
		/// <param name="count">Number of items to be downloaded.</param>
		/// <param name="unreadOnly">If <b>true</b>, only unread items are considered for download; otherwise, all the items.</param>
		/// <param name="parts">The settings which specify which portions of MS Exchange items to download (e.g. item ID, mail header, body, etc). You can combine multiple values.</param>
		/// <returns>The list of items in the given folder, or a null reference (<b>Nothing</b> in Visual Basic) on error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To specify the folder by its name, first get its ID with <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByShortName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> or <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByFullName(System.String)" /> method.</para>
		/// <para>With this overload you can download entire messages by passing <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageFull" /> as <paramref name="parts" /> parameter value.</para>
		/// <note>In EWS, message indices start from 0 while in IMAP and POP3 they start from 1. Also, items are returned in the default sorting order which usually means "newer first" in Exchange.
		/// In IMAP/POP3, "older first" is the default. To change sorting order, use overloads accepting the parameter of <see cref="T:Microsoft.Exchange.WebServices.Data.ItemView" /> type.</note>
		/// </remarks>
		// Token: 0x06002B23 RID: 11043 RVA: 0x000CC374 File Offset: 0x000CB374
		public EwsItemList DownloadItems(FolderId id, int startIndex, int count, bool unreadOnly, EwsItemParts parts)
		{
			return this.e.a(true, id, startIndex, count, unreadOnly, parts);
		}

		/// <summary>
		/// Downloads an item in the specified folder at the specified index.
		/// </summary>
		/// <param name="id">The ID of the folder. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="index">The zero-based index of the message to be downloaded.</param>
		/// <returns>The item in the given folder, or a null reference (<b>Nothing</b> in Visual Basic) on error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To specify the folder by its name, first get its ID with <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByShortName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> or <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByFullName(System.String)" /> method.</para>
		/// <note>This overload downloads only basic properties of an Exchange. You need to use other overloads (such as those accepting the parameter of <see cref="T:MailBee.EwsMail.EwsItemParts" /> type) to get full e-mail message.</note>
		/// <note>In EWS, message indices start from 0 while in IMAP and POP3 they start from 1. Also, the default sorting order in Exchange is "newer first". In IMAP/POP3, "older first" is the default.</note>
		/// </remarks>
		// Token: 0x06002B24 RID: 11044 RVA: 0x000CC389 File Offset: 0x000CB389
		public EwsItem DownloadItem(FolderId id, int index)
		{
			return this.e.a(true, id, index);
		}

		/// <summary>
		/// Downloads an item in the specified folder at the specified index using <see cref="T:Microsoft.Exchange.WebServices.Data.PropertySet" /> settings.
		/// </summary>
		/// <param name="id">The ID of the folder. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="index">The zero-based index of the message to be downloaded.</param>
		/// <param name="properties">The settings which specify which portions of an MS Exchange item to download (e.g. item ID, mail header, body, etc).
		/// If a null reference, only item ID is requested.</param>
		/// <returns>The item in the given folder, or a null reference (<b>Nothing</b> in Visual Basic) on error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To specify the folder by its name, first get its ID with <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByShortName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> or <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByFullName(System.String)" /> method.</para>
		/// <para>This is advanced overload which lets you request item parts in the native way of Exchange EWS (via <see cref="T:Microsoft.Exchange.WebServices.Data.PropertySet" /> obejct). If you just want to dowload a full message with attachments,
		/// use <see cref="M:MailBee.EwsMail.Ews.DownloadItem(Microsoft.Exchange.WebServices.Data.FolderId,System.Int32,MailBee.EwsMail.EwsItemParts)" /> overload and pass <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageFull" /> as <i>parts</i> parameter value.</para>
		/// <note>In EWS, message indices start from 0 while in IMAP and POP3 they start from 1. Also, the default sorting order in Exchange is "newer first". In IMAP/POP3, "older first" is the default.</note>
		/// </remarks>
		// Token: 0x06002B25 RID: 11045 RVA: 0x000CC399 File Offset: 0x000CB399
		public EwsItem DownloadItem(FolderId id, int index, PropertySet properties)
		{
			return this.e.a(true, id, index, properties);
		}

		/// <summary>
		/// Downloads the specified portions of an Exchange item in the specified folder at the specified index.
		/// </summary>
		/// <param name="id">The ID of the folder. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="index">The zero-based index of the message to be downloaded.</param>
		/// <param name="parts">The settings which specify which portions of an MS Exchange item to download (e.g. item ID, mail header, body, etc). You can combine multiple values.</param>
		/// <returns>The item in the given folder, or a null reference (<b>Nothing</b> in Visual Basic) on error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To specify the folder by its name, first get its ID with <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByShortName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> or <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByFullName(System.String)" /> method.</para>
		/// <para>With this overload you can download an entire message by passing <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageFull" /> as <paramref name="parts" /> parameter value.</para>
		/// <note>In EWS, message indices start from 0 while in IMAP and POP3 they start from 1. Also, the default sorting order in Exchange is "newer first". In IMAP/POP3, "older first" is the default.</note>
		/// </remarks>
		// Token: 0x06002B26 RID: 11046 RVA: 0x000CC3AA File Offset: 0x000CB3AA
		public EwsItem DownloadItem(FolderId id, int index, EwsItemParts parts)
		{
			return this.e.a(true, id, index, parts);
		}

		/// <summary>
		/// Downloads the specified items using <see cref="T:Microsoft.Exchange.WebServices.Data.PropertySet" /> settings.
		/// </summary>
		/// <param name="itemIds">The IDs of the items to download. Null reference (<b>Nothing</b> in Visual Basic) not allowed</param>
		/// <param name="properties">The settings which specify which portions of MS Exchange items to download (e.g. item ID, mail header, body, etc).
		/// If a null reference, only item ID is requested.</param>
		/// <returns>The list of items in the given folder, or a null reference (<b>Nothing</b> in Visual Basic) on error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To get the list of item IDs for downloading you can use <see cref="M:MailBee.EwsMail.Ews.DownloadItemIds(Microsoft.Exchange.WebServices.Data.FolderId,System.Boolean)" /> or <see cref="M:MailBee.EwsMail.Ews.Search(Microsoft.Exchange.WebServices.Data.FolderId,Microsoft.Exchange.WebServices.Data.SearchFilter)">Search(FolderId, SearchFilter)</see> methods.</para>
		/// <para>You can build <see cref="T:Microsoft.Exchange.WebServices.Data.PropertySet" /> object manually or use <see cref="M:MailBee.EwsMail.Ews.CreatePropSet(MailBee.EwsMail.EwsItemParts)" /> method for this
		/// (or just use <see cref="M:MailBee.EwsMail.Ews.DownloadItems(System.Collections.Generic.IEnumerable{MailBee.EwsMail.EwsItem},MailBee.EwsMail.EwsItemParts)">DownloadItems(IEnumerable&lt;EwsItem&gt;, EwsItemParts)</see> overload).</para>
		/// </remarks>
		// Token: 0x06002B27 RID: 11047 RVA: 0x000CC3BB File Offset: 0x000CB3BB
		public EwsItemList DownloadItems(IEnumerable<EwsItem> itemIds, PropertySet properties)
		{
			return this.e.a(true, itemIds, properties);
		}

		/// <summary>
		/// Downloads the specified portions of the specified items.
		/// </summary>
		/// <param name="itemIds">The IDs of the items to download. Null reference (<b>Nothing</b> in Visual Basic) not allowed</param>
		/// <param name="parts">The settings which specify which portions of MS Exchange items to download (e.g. item ID, mail header, body, etc). You can combine multiple values.</param>
		/// <returns>The list of items in the given folder, or a null reference (<b>Nothing</b> in Visual Basic) on error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To get the list of item IDs for downloading you can use <see cref="M:MailBee.EwsMail.Ews.DownloadItemIds(Microsoft.Exchange.WebServices.Data.FolderId,System.Boolean)" /> or <see cref="M:MailBee.EwsMail.Ews.Search(Microsoft.Exchange.WebServices.Data.FolderId,Microsoft.Exchange.WebServices.Data.SearchFilter)">Search(FolderId, SearchFilter)</see> methods.</para>
		/// <para>This overload lets you utilize Managed EWS API if you need to download only some portion of items in the folder (for instance, to enable paged output).
		/// Alternatively, you can download all IDs of all items using <see cref="M:MailBee.EwsMail.Ews.DownloadItemIds(Microsoft.Exchange.WebServices.Data.FolderId,System.Boolean)" /> method and then use <see cref="M:MailBee.EwsMail.Ews.DownloadItems(System.Collections.Generic.IEnumerable{MailBee.EwsMail.EwsItem},MailBee.EwsMail.EwsItemParts)">
		/// DownloadItems(IEnumerable&lt;EwsItem&gt;, EwsItemParts)</see> overload to download the requested items.</para>
		/// </remarks>
		// Token: 0x06002B28 RID: 11048 RVA: 0x000CC3CB File Offset: 0x000CB3CB
		public EwsItemList DownloadItems(IEnumerable<EwsItem> itemIds, EwsItemParts parts)
		{
			return this.e.a(true, itemIds, parts);
		}

		/// <overloads>Downloads IDs of items in the specified folder.</overloads>
		/// <summary>
		/// Downloads IDs of all or unread items in the specified folder.
		/// </summary>
		/// <param name="id">The ID of the folder. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="unreadOnly">If <b>true</b>, only unread items are considered for download; otherwise, all the items.</param>
		/// <returns>The list of <see cref="T:MailBee.EwsMail.EwsItem" /> items with <see cref="P:MailBee.EwsMail.EwsItem.Id" /> property set, or a null reference (<b>Nothing</b> in Visual Basic) on error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To specify the folder by its name, first get its ID with <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByShortName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> or <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByFullName(System.String)" /> method.</para>
		/// <para>You can use this method to get the list of all IDs in the folder. You can then use methods like <see cref="M:MailBee.EwsMail.Ews.DownloadItems(System.Collections.Generic.IEnumerable{MailBee.EwsMail.EwsItem},MailBee.EwsMail.EwsItemParts)" /> to
		/// get full items for the returned list (you can also process the returned list to make any subset from it or change sorting order, for instance, to implement paged output).
		/// You can also use MS Exchange's own mechanism of paging using <see cref="T:Microsoft.Exchange.WebServices.Data.ItemView" />
		/// objects with methods like <see cref="M:MailBee.EwsMail.Ews.DownloadItemIds(Microsoft.Exchange.WebServices.Data.FolderId,Microsoft.Exchange.WebServices.Data.ItemView,System.Boolean)">DownloadItemIds(FolderId, ItemView, bool)</see> or <see cref="M:MailBee.EwsMail.Ews.DownloadItems(Microsoft.Exchange.WebServices.Data.FolderId,Microsoft.Exchange.WebServices.Data.ItemView,System.Boolean,MailBee.EwsMail.EwsItemParts)">DownloadItems(FolderId, ItemView, bool, EwsItemParts)</see>.</para>
		/// <para>Item string IDs (<see cref="P:MailBee.EwsMail.EwsItem.UniqueId" /> value) can then be stored elsewhere, and you can later recreate <see cref="T:MailBee.EwsMail.EwsItem" /> from that string using <see cref="M:MailBee.EwsMail.EwsItem.#ctor(System.String)" /> constructor.</para>
		/// <para>Items are returned in the default sorting order which usually means "newer first" in Exchange. This is different from IMAP and POP3, where "older first" is the default.</para>
		/// <note>In the returned collection of <see cref="T:MailBee.EwsMail.EwsItem" /> objects, you can access their <see cref="P:MailBee.EwsMail.EwsItem.Id" /> and <see cref="P:MailBee.EwsMail.EwsItem.UniqueId" /> properties only. Accessing other properties will cause an exception (because only ID was loaded for each item).</note>
		/// </remarks>
		// Token: 0x06002B29 RID: 11049 RVA: 0x000CC3DB File Offset: 0x000CB3DB
		public EwsItemList DownloadItemIds(FolderId id, bool unreadOnly)
		{
			return this.e.c(true, id, unreadOnly);
		}

		/// <summary>
		/// Downloads IDs of items in the specified folder in the specified <see cref="T:Microsoft.Exchange.WebServices.Data.ItemView" /> range.
		/// </summary>
		/// <param name="id">The ID of the folder. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="view">The settings which specify how many items to download, offset, and ordering. If a null reference, all the matching items are downloaded.</param>
		/// <param name="unreadOnly">If <b>true</b>, only unread items are considered for download; otherwise, all the items.</param>
		/// <returns>The list of <see cref="T:MailBee.EwsMail.EwsItem" /> items with <see cref="P:MailBee.EwsMail.EwsItem.Id" /> property set, or a null reference (<b>Nothing</b> in Visual Basic) on error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To specify the folder by its name, first get its ID with <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByShortName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> or <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByFullName(System.String)" /> method.</para>
		/// <para>Usually, you'll immediately pass the returned list to a method like <see cref="M:MailBee.EwsMail.Ews.DownloadItems(System.Collections.Generic.IEnumerable{MailBee.EwsMail.EwsItem},MailBee.EwsMail.EwsItemParts)" />.
		/// However, once you downloaded the item IDs, you can also store <see cref="P:MailBee.EwsMail.EwsItem.UniqueId" /> values elsewhere and later recreate <see cref="T:MailBee.EwsMail.EwsItem" /> objects from that strings
		/// using <see cref="M:MailBee.EwsMail.EwsItem.#ctor(System.String)" /> constructor.</para>
		/// <para>Items are returned in the default sorting order which usually means "newer first" in Exchange. This is different from IMAP and POP3, where "older first" is the default.</para>
		/// <note>In the returned collection of <see cref="T:MailBee.EwsMail.EwsItem" /> objects, you can access their <see cref="P:MailBee.EwsMail.EwsItem.Id" /> and <see cref="P:MailBee.EwsMail.EwsItem.UniqueId" /> properties only. Accessing other properties will cause an exception (because only ID was loaded for each item).</note>
		/// </remarks>
		// Token: 0x06002B2A RID: 11050 RVA: 0x000CC3EB File Offset: 0x000CB3EB
		public EwsItemList DownloadItemIds(FolderId id, ItemView view, bool unreadOnly)
		{
			return this.e.a(true, id, view, unreadOnly);
		}

		/// <overloads>Downloads the specified item by its ID.</overloads>
		/// <summary>
		/// Downloads the specified portions of the specified item by its ID.
		/// </summary>
		/// <param name="id">The ID of the item. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="parts">The settings which specify which portions of MS Exchange items to download (e.g. item ID, mail header, body, etc). You can combine multiple values.</param>
		/// <returns>The downloaded item, or a null reference (<b>Nothing</b> in Visual Basic) on error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To get item IDs, you can use <see cref="M:MailBee.EwsMail.Ews.DownloadItemIds(Microsoft.Exchange.WebServices.Data.FolderId,System.Boolean)" /> or <see cref="M:MailBee.EwsMail.Ews.Search(Microsoft.Exchange.WebServices.Data.FolderId,Microsoft.Exchange.WebServices.Data.SearchFilter)" /> methods and then pass <see cref="P:MailBee.EwsMail.EwsItem.Id" />
		/// of items of the returned list to the current method.</para>
		/// <para>In advanced cases, you can store <see cref="P:MailBee.EwsMail.EwsItem.UniqueId" /> string in database and later recreate <see cref="T:Microsoft.Exchange.WebServices.Data.ItemId" /> object using
		/// <see cref="M:Microsoft.Exchange.WebServices.Data.ItemId.#ctor(System.String)" /> constructor. Then you can supply that object to this method. This is useful in case if you need to get IDs for items and items themselves at different times.</para>
		/// </remarks>
		// Token: 0x06002B2B RID: 11051 RVA: 0x000CC3FC File Offset: 0x000CB3FC
		public EwsItem DownloadItem(ItemId id, EwsItemParts parts)
		{
			return this.e.a(true, id, parts);
		}

		/// <summary>
		/// Downloads the specified item by its ID.using <see cref="T:Microsoft.Exchange.WebServices.Data.PropertySet" /> settings.
		/// </summary>
		/// <param name="id">The ID of the item. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="properties">The settings which specify which portions of MS Exchange items to download (e.g. item ID, mail header, body, etc).
		/// If a null reference, only item ID is requested.</param>
		/// <returns>The downloaded item, or a null reference (<b>Nothing</b> in Visual Basic) on error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To get item IDs, you can use <see cref="M:MailBee.EwsMail.Ews.DownloadItemIds(Microsoft.Exchange.WebServices.Data.FolderId,System.Boolean)" /> or <see cref="M:MailBee.EwsMail.Ews.Search(Microsoft.Exchange.WebServices.Data.FolderId,Microsoft.Exchange.WebServices.Data.SearchFilter)" /> methods and then pass <see cref="P:MailBee.EwsMail.EwsItem.Id" />
		/// of items of the returned list to the current method.</para>
		/// <para>In advanced cases, you can store <see cref="P:MailBee.EwsMail.EwsItem.UniqueId" /> string in database and later recreate <see cref="T:Microsoft.Exchange.WebServices.Data.ItemId" /> object using
		/// <see cref="M:Microsoft.Exchange.WebServices.Data.ItemId.#ctor(System.String)" /> constructor. Then you can supply that object to this method. This is useful in case if you need to get IDs for items and items themselves at different times.</para>
		/// </remarks>
		// Token: 0x06002B2C RID: 11052 RVA: 0x000CC40C File Offset: 0x000CB40C
		public EwsItem DownloadItem(ItemId id, PropertySet properties)
		{
			return this.e.a(true, id, properties);
		}

		/// <summary>
		/// Downloads the specified item by its ID and returns it as <see cref="T:MailBee.Mime.MailMessage" /> object.
		/// </summary>
		/// <param name="id">The ID of the item. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <returns>The downloaded e-mail, or a null reference (<b>Nothing</b> in Visual Basic) on error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To get item IDs, you can use <see cref="M:MailBee.EwsMail.Ews.DownloadItemIds(Microsoft.Exchange.WebServices.Data.FolderId,System.Boolean)" /> or <see cref="M:MailBee.EwsMail.Ews.Search(Microsoft.Exchange.WebServices.Data.FolderId,Microsoft.Exchange.WebServices.Data.SearchFilter)" /> methods and then pass <see cref="P:MailBee.EwsMail.EwsItem.Id" />
		/// of items of the returned list to the current method. If you have a string ID (<see cref="P:MailBee.EwsMail.EwsItem.UniqueId" />), you can create <see cref="T:Microsoft.Exchange.WebServices.Data.ItemId" /> using <see cref="M:Microsoft.Exchange.WebServices.Data.ItemId.#ctor(System.String)" /> constructor.</para>
		/// <para>This method downloads the entire message with attachments as MailBee's <see cref="T:MailBee.Mime.MailMessage" /> object. MS Exchange also lets you download attachments separately (if you know their string IDs) using EWS Managed API, see <see cref="M:MailBee.EwsMail.Ews.DownloadNativeAttachments(System.String[],System.Boolean)" /> method for details.</para>
		/// <para>To download multiple entire messages or learn message flags like unread status, you can use a method like <see cref="M:MailBee.EwsMail.Ews.DownloadItems(Microsoft.Exchange.WebServices.Data.FolderId,System.Int32,System.Int32,System.Boolean,MailBee.EwsMail.EwsItemParts)" /> passing <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageFull" /> as <i>parts</i> parameter value.
		/// The mail messages can then be accessed with <see cref="P:MailBee.EwsMail.EwsItem.MailBeeMessage" /> property for each <see cref="T:MailBee.EwsMail.EwsItem" /> in the returned list.</para>
		/// </remarks>
		// Token: 0x06002B2D RID: 11053 RVA: 0x000CC41C File Offset: 0x000CB41C
		public MailMessage DownloadEntireMessage(ItemId id)
		{
			return this.e.c(true, id);
		}

		/// <summary>
		/// Downloads attachments with the specified string IDs.
		/// </summary>
		/// <param name="attachmentIds">The array of attachment IDs. Null reference (<b>Nothing</b> in Visual Basic) or empty array not allowed.</param>
		/// <param name="ignoreInlineAttachments">If <b>true</b>, only "real" attachments will be returned. If <b>false</b>, attachments of all types will be returned (including embedded pics, etc).</param>
		/// <returns>The list of MS Exchange attachments.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>This is the advanced method which deals directly with EWS Managed API objects and types.</para>
		/// <para>To get the list of attachment IDs (which you can supply to this method), you'll need to use a method like <see cref="M:MailBee.EwsMail.Ews.DownloadItem(Microsoft.Exchange.WebServices.Data.ItemId,MailBee.EwsMail.EwsItemParts)" /> with <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageAttachments" /> flag set
		/// and then examine <see cref="P:Microsoft.Exchange.WebServices.Data.Item.Attachments" /> collection of <see cref="P:MailBee.EwsMail.EwsItem.NativeMessage" /> object.</para>
		/// <para><see cref="T:Microsoft.Exchange.WebServices.Data.Attachment" /> type does not expose all the available EWS Managed API attachment properties. You'll need to cast it to <see cref="T:Microsoft.Exchange.WebServices.Data.FileAttachment" />
		/// or <see cref="T:Microsoft.Exchange.WebServices.Data.ItemAttachment" /> types to get the rest of them.</para>
		/// <note>To simply get e-mail message with all attachments, use <see cref="M:MailBee.EwsMail.Ews.DownloadEntireMessage(Microsoft.Exchange.WebServices.Data.ItemId)" /> method. It will return the message with attachments collection in the same way
		/// <see cref="T:MailBee.ImapMail.Imap" /> and <see cref="T:MailBee.Pop3Mail.Pop3" /> components do. <see cref="M:MailBee.EwsMail.Ews.DownloadNativeAttachments(System.String[],System.Boolean)" /> method, however, returns attachment objects
		/// using native MS Exchange types, not MailBee types. This can be useful for advanced purposes if you need to extract MS Exchange specific data from them.</note>
		/// </remarks>
		// Token: 0x06002B2E RID: 11054 RVA: 0x000CC42B File Offset: 0x000CB42B
		public List<Microsoft.Exchange.WebServices.Data.Attachment> DownloadNativeAttachments(string[] attachmentIds, bool ignoreInlineAttachments)
		{
			return this.e.a(true, attachmentIds, ignoreInlineAttachments);
		}

		/// <summary>
		/// Adds an attachment to an existing item.
		/// </summary>
		/// <param name="id">The ID of the item. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="filename">The path to the local file whihc will then be uploaded to the server and attached to the item. Null reference (<b>Nothing</b> in Visual Basic) or empty string not allowed.</param>
		/// <param name="targetFilename">The attachment filename as it should appear in the message. If a null reference, Mailbee will take it from <paramref name="filename" /> parameter.</param>
		/// <returns>EWS Managed API <see cref="T:Microsoft.Exchange.WebServices.Data.FileAttachment" /> object representing the attachment just added, or a null reference (<b>Nothing</b> in Visual Basic) on error.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002B2F RID: 11055 RVA: 0x000CC43B File Offset: 0x000CB43B
		public FileAttachment AddAttachmentToItem(ItemId id, string filename, string targetFilename)
		{
			return this.e.a(true, id, filename, targetFilename);
		}

		/// <summary>
		/// Deletes all attachments in the specified item.
		/// </summary>
		/// <param name="id">The ID of the item. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <returns><b>true</b> if succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>The attachments will be deleted permanently.</remarks>
		// Token: 0x06002B30 RID: 11056 RVA: 0x000CC44C File Offset: 0x000CB44C
		public bool DeleteAttachments(ItemId id)
		{
			return this.e.b(true, id);
		}

		/// <summary>
		/// Deletes the attachment with the specified filename from the specified item.
		/// </summary>
		/// <param name="id">The ID of the item. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="filenameOrAttachId">The filename or string ID of the attachment to delete. Null reference or empty string not allowed.</param>
		/// <param name="isAttachId">If <b>true</b>, <paramref name="filenameOrAttachId" /> is treated as ID; otherwise, filename.</param>
		/// <param name="deleteFirstOccurenceOnly">if <b>true</b>, only the first occurrence of the attachment with the given filename will be removed; otherwise, all occurrences. Ignored
		/// if <paramref name="filenameOrAttachId" /> is <b>true</b> (multiple attachments cannot have the same ID).</param>
		/// <returns>Number of attachments removed, or zero if no attachments with the given filename or ID found, or -1 on error (if <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>false</b>).</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>The attachment will be deleted permanently.</para>
		/// <para>There can be multiple attachements with the same filename. With this method you can delete them all or only the first one.</para>
		/// <note>The method does not cause an exception in case if no attachment with the given filename or attachment ID is found (you'll simly get zero as the return value). Providing
		/// incorrect item ID, however, is considered error.</note>
		/// <para>If you need more sophisticated processing of an item, you can use <see cref="P:MailBee.EwsMail.EwsItem.NativeItem" /> property to access its members and then call <see cref="M:MailBee.EwsMail.Ews.UpdateItem(MailBee.EwsMail.EwsItem)" />
		/// to save the changes to the MS Exchange server.</para>
		/// </remarks>
		// Token: 0x06002B31 RID: 11057 RVA: 0x000CC45B File Offset: 0x000CB45B
		public int DeleteAttachment(ItemId id, string filenameOrAttachId, bool isAttachId, bool deleteFirstOccurenceOnly)
		{
			return this.e.a(true, id, filenameOrAttachId, isAttachId, deleteFirstOccurenceOnly);
		}

		/// <summary>
		/// Writes the changes made to the item to the MS Exchange server.
		/// </summary>
		/// <param name="item">The item (e.g. mail message) to update. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <returns><b>true</b> if succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002B32 RID: 11058 RVA: 0x000CC46E File Offset: 0x000CB46E
		public bool UpdateItem(EwsItem item)
		{
			return this.e.a(true, item);
		}

		/// <overloads>Uploads a message into a folder on the MS Exchange server.</overloads>
		/// <summary>
		/// Uploads MailBee's <see cref="T:MailBee.Mime.MailMessage" /> into the specified folder on the MS Exchange server.
		/// </summary>
		/// <param name="id">The ID of the folder where to upload the message. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="msg">The mail message to be uploaded. Null reference not allowed.</param>
		/// <param name="isDraft">If <b>true</b>, the message will be uploaded as draft; otherwise, as normal message.</param>
		/// <returns><b>true</b> if succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>To specify the folder by its name, first get its ID with <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByShortName(Microsoft.Exchange.WebServices.Data.FolderId,System.String)" /> or <see cref="M:MailBee.EwsMail.Ews.FindFolderIdByFullName(System.String)" /> method.</para>
		/// </remarks>
		// Token: 0x06002B33 RID: 11059 RVA: 0x000CC47D File Offset: 0x000CB47D
		public bool UploadMessage(FolderId id, MailMessage msg, bool isDraft)
		{
			return this.e.a(true, id, msg, isDraft);
		}

		/// <summary>
		/// Uploads raw message data into the specified folder on the MS Exchange server.
		/// </summary>
		/// <param name="id">The ID of the folder where to upload the message. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="bytes">The raw bytes of the mail message to be uploaded. Null reference not allowed.</param>
		/// <param name="isDraft">If <b>true</b>, the message will be uploaded as draft; otherwise, as normal message.</param>
		/// <returns><b>true</b> if succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002B34 RID: 11060 RVA: 0x000CC48E File Offset: 0x000CB48E
		public bool UploadMessage(FolderId id, byte[] bytes, bool isDraft)
		{
			return this.e.a(true, id, bytes, isDraft);
		}

		/// <summary>
		/// Copies the specified item (e.g. mail message) into the specified folder.
		/// </summary>
		/// <param name="copiedItemId">The ID of the item to copy. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="targetFolderId">The ID of the folder where to copy the message. Null reference not allowed.</param>
		/// <returns>ID of the new item if succeeded; otherwise, a null reference.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002B35 RID: 11061 RVA: 0x000CC49F File Offset: 0x000CB49F
		public ItemId CopyItem(ItemId copiedItemId, FolderId targetFolderId)
		{
			return this.e.b(true, copiedItemId, targetFolderId);
		}

		/// <summary>
		/// Moves the specified item (e.g. mail message) into the specified folder.
		/// </summary>
		/// <param name="movedItemId">The ID of the item to move. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="targetFolderId">The ID of the folder where to copy the message. Null reference not allowed.</param>
		/// <returns>ID of the new item if succeeded; otherwise, a null reference.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002B36 RID: 11062 RVA: 0x000CC4AF File Offset: 0x000CB4AF
		public ItemId MoveItem(ItemId movedItemId, FolderId targetFolderId)
		{
			return this.e.a(true, movedItemId, targetFolderId);
		}

		/// <summary>
		/// Deletes the specified item (e.g. mail message).
		/// </summary>
		/// <param name="id">The ID of the item to delete. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <returns><b>true</b> if succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>The item is deleted using <see cref="P:MailBee.EwsMail.Ews.DeleteMethod" /> mode.</remarks>
		// Token: 0x06002B37 RID: 11063 RVA: 0x000CC4BF File Offset: 0x000CB4BF
		public bool DeleteItem(ItemId id)
		{
			return this.e.a(true, id);
		}

		/// <summary>
		/// Deletes the specified item (e.g. mail message).
		/// </summary>
		/// <param name="ids">The IDs of the items to delete. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <returns>The list of IDs which have been deleted if succeeded; otherwise, a null reference.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para>The item is deleted using <see cref="P:MailBee.EwsMail.Ews.DeleteMethod" /> mode.</para>
		/// <para>If you have a collection of <see cref="T:MailBee.EwsMail.EwsItem" /> objects, you can convert it into the collection of <see cref="T:Microsoft.Exchange.WebServices.Data.ItemId" /> elements using <see cref="M:MailBee.EwsMail.Ews.EwsItemsToItemIds(System.Collections.Generic.IEnumerable{MailBee.EwsMail.EwsItem})" /> method
		/// which you can then pass to the current method.</para>
		/// <note>This method can still complete successfully if at least one item has been deleted. To make sure all the requested items have been deleted, check that the
		/// length of the resulting list is the same as the count of elements in the input. <see cref="T:Microsoft.Exchange.WebServices.Data.ItemId" /> values of the items which could not be deleted will not be present
		/// in the resuling list.</note>
		/// </remarks>
		// Token: 0x06002B38 RID: 11064 RVA: 0x000CC4CE File Offset: 0x000CB4CE
		public List<ItemId> DeleteItems(IEnumerable<ItemId> ids)
		{
			return this.e.a(true, ids);
		}

		/// <overloads>Searches the specified folder for items matching the given criteria.</overloads>
		/// <summary>
		/// Searches the specified folder for items matching the given criteria and delivers the results accordingly the specified <see cref="T:Microsoft.Exchange.WebServices.Data.ItemView" />.
		/// </summary>
		/// <param name="id">The ID of the folder where to perform search. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="filter">The EWS Managed API filter. If a null reference, no filter is applied and all the items are returned (unless <paramref name="view" /> setting limits the output).</param>
		/// <param name="view">The settings which specify how many items to return, offset, ordering, which message properties to download. If a null reference, all the items passed through the <paramref name="filter" /> are returned.</param>
		/// <returns>If succeeded, the list of items which passed the specified criteria; otherwise, a null reference.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <para><see cref="T:MailBee.EwsMail.EwsItem" /> objects in the returned list have only <see cref="P:MailBee.EwsMail.EwsItem.Id" /> and <see cref="P:MailBee.EwsMail.EwsItem.UniqueId" /> properties set. To get the actual items, you'll need to download
		/// them separately, such as with <see cref="M:MailBee.EwsMail.Ews.DownloadItems(System.Collections.Generic.IEnumerable{MailBee.EwsMail.EwsItem},MailBee.EwsMail.EwsItemParts)" /> method.</para>
		/// <para>Alternatively, you can specify <see cref="P:Microsoft.Exchange.WebServices.Data.ViewBase.PropertySet" /> property in <paramref name="view" /> object (for instance, add more properties to be requested from the Exchange server).
		/// This will make this method an alternative to <see cref="M:MailBee.EwsMail.Ews.DownloadItems(Microsoft.Exchange.WebServices.Data.FolderId,Microsoft.Exchange.WebServices.Data.ItemView,System.Boolean,Microsoft.Exchange.WebServices.Data.PropertySet)" /> method and its overloads. The current method, however, performs only a single query
		/// to the Exchange server while <see cref="M:MailBee.EwsMail.Ews.DownloadItems(Microsoft.Exchange.WebServices.Data.FolderId,Microsoft.Exchange.WebServices.Data.ItemView,System.Boolean,Microsoft.Exchange.WebServices.Data.PropertySet)" /> makes two. The current method is faster but not any property can be requested within a single call.
		/// For instance, finding and downloading messages with message bodies requires two queries (so that <see cref="M:MailBee.EwsMail.Ews.DownloadItems(Microsoft.Exchange.WebServices.Data.FolderId,Microsoft.Exchange.WebServices.Data.ItemView,System.Boolean,Microsoft.Exchange.WebServices.Data.PropertySet)" /> method must be used).</para>
		/// <note>This method requires MS Exchange 2010 at least (and EWS client must be initialized with <see cref="M:MailBee.EwsMail.Ews.InitEwsClient(Microsoft.Exchange.WebServices.Data.ExchangeVersion)">InitEwsClient(ExchangeVersion)</see> not less than <b>ExchangeVersion.Exchange2010</b>).</note>
		/// </remarks>
		// Token: 0x06002B39 RID: 11065 RVA: 0x000CC4DD File Offset: 0x000CB4DD
		public EwsItemList Search(FolderId id, SearchFilter filter, ItemView view)
		{
			return this.e.a(true, id, filter, view);
		}

		/// <summary>
		/// Searches the specified folder for items matching the given criteria.
		/// </summary>
		/// <param name="id">The ID of the folder where to perform search. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="filter">The EWS Managed API filter. If a null reference, no filter is applied and all the items are returned.</param>
		/// <returns>If succeeded, the list of items which passed the specified criteria; otherwise, a null reference.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>
		/// <see cref="T:MailBee.EwsMail.EwsItem" /> objects in the returned list have only <see cref="P:MailBee.EwsMail.EwsItem.Id" /> and <see cref="P:MailBee.EwsMail.EwsItem.UniqueId" /> properties set. To get the actual items, you'll need to download
		/// them separately, such as with <see cref="M:MailBee.EwsMail.Ews.DownloadItems(System.Collections.Generic.IEnumerable{MailBee.EwsMail.EwsItem},MailBee.EwsMail.EwsItemParts)" /> method.
		/// <note>This method requires MS Exchange 2010 at least (and EWS client must be initialized with <see cref="M:MailBee.EwsMail.Ews.InitEwsClient(Microsoft.Exchange.WebServices.Data.ExchangeVersion)">InitEwsClient(ExchangeVersion)</see> not less than <b>ExchangeVersion.Exchange2010</b>).</note>
		/// </remarks>
		// Token: 0x06002B3A RID: 11066 RVA: 0x000CC4EE File Offset: 0x000CB4EE
		public EwsItemList Search(FolderId id, SearchFilter filter)
		{
			return this.e.a(true, id, filter);
		}

		/// <summary>
		/// Creates the list of <see cref="T:Microsoft.Exchange.WebServices.Data.ItemId" /> objects from the collection of <see cref="T:MailBee.EwsMail.EwsItem" /> objects.
		/// </summary>
		/// <param name="items">The collection from which to create the list of <see cref="T:MailBee.EwsMail.EwsItem" /> objects.</param>
		/// <returns>The list of <see cref="T:MailBee.EwsMail.EwsItem" /> objects.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="items" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// This is a helper method which you can use if you have a collection of <see cref="T:MailBee.EwsMail.EwsItem" /> objects which you need to pass to a method accepting the collection of <see cref="T:Microsoft.Exchange.WebServices.Data.ItemId" /> objects.
		/// For instance, you got the collection of <see cref="T:MailBee.EwsMail.EwsItem" /> objects with <see cref="M:MailBee.EwsMail.Ews.DownloadItemIds(Microsoft.Exchange.WebServices.Data.FolderId,System.Boolean)" /> method and want to pass it to <see cref="M:MailBee.EwsMail.Ews.DeleteItems(System.Collections.Generic.IEnumerable{Microsoft.Exchange.WebServices.Data.ItemId})" /> method
		/// (which accepts the collection of <see cref="T:Microsoft.Exchange.WebServices.Data.ItemId" /> objects).
		/// </remarks>
		// Token: 0x06002B3B RID: 11067 RVA: 0x000CC4FE File Offset: 0x000CB4FE
		public static List<ItemId> EwsItemsToItemIds(IEnumerable<EwsItem> items)
		{
			return global::a.l.d.a(items);
		}

		/// <summary>
		/// Sends MailBee mail message.
		/// </summary>
		/// <param name="msg">The MailBee mail message to send. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <returns><b>true</b> if succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002B3C RID: 11068 RVA: 0x000CC506 File Offset: 0x000CB506
		public bool SendMessage(MailMessage msg)
		{
			return this.e.a(true, msg);
		}

		/// <summary>
		/// Sends MailBee mail message and saves a copy in Sent Items or user-defined folder.
		/// </summary>
		/// <param name="msg">The MailBee mail message to send. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <param name="sentMessagesFolderId">The ID of the folder where to save the copy, or a null reference to save into the folder assigned as Sent Items for the current account.</param>
		/// <returns><b>true</b> if succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002B3D RID: 11069 RVA: 0x000CC515 File Offset: 0x000CB515
		public bool SendMessageAndSaveCopy(MailMessage msg, FolderId sentMessagesFolderId)
		{
			return this.e.a(true, msg, sentMessagesFolderId);
		}

		/// <summary>
		/// Resolves the specified name into e-mail addresses which exist on the given MS Exchange server.
		/// </summary>
		/// <param name="name">The display name of an account to resolve. Null reference (<b>Nothing</b> in Visual Basic) or empty string not allowed.</param>
		/// <returns>On succeess, the collection of MailBee's <see cref="T:MailBee.Mime.EmailAddress" /> objects representing e-mail addresses which correspond to the specified name; otherwise, a null reference.</returns>
		/// <exception cref="T:MailBee.MailBeeException">An error occurred and <see cref="P:MailBee.EwsMail.Ews.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x06002B3E RID: 11070 RVA: 0x000CC525 File Offset: 0x000CB525
		public MailBee.Mime.EmailAddressCollection ResolveName(string name)
		{
			return this.e.a(true, name);
		}

		/// <summary>
		/// Gets the MS Exchange version as a string.
		/// </summary>
		/// <returns>The MS Exchange version if at least EWS API request has been completed using this <see cref="T:MailBee.EwsMail.Ews" /> instance; otherwise, or a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <remarks>
		/// <para>You need to do any action which causes the request to be sent to the MS Exchange server to have this property set. For instance, <see cref="M:MailBee.EwsMail.Ews.TestConnection" />.</para>
		/// <para>The example of the returned value: "Exchange2010_SP1".</para></remarks>
		// Token: 0x06002B3F RID: 11071 RVA: 0x000CC534 File Offset: 0x000CB534
		public string GetExchangeVersionString()
		{
			return this.e.c().j();
		}

		/// <summary>
		/// Gets the number of days left to the date of the trial license key expiration.
		/// </summary>
		/// <value>An integer value which contains the number of days left to the date of
		/// the trial license key expiration, or -1 if the permanent license key is used.</value>
		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06002B40 RID: 11072 RVA: 0x000CC546 File Offset: 0x000CB546
		public int TrialDaysLeft
		{
			get
			{
				return Global.u.b();
			}
		}

		/// <summary>
		/// Gets the version of the MailBee assembly.
		/// </summary>
		/// <value>A string which contains the version of the MailBee assembly in
		/// MajorVersion.MinorVersion.Revision.Build format.</value>
		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06002B41 RID: 11073 RVA: 0x000CC552 File Offset: 0x000CB552
		public string Version
		{
			get
			{
				return Global.Version;
			}
		}

		// Token: 0x04001DD6 RID: 7638
		[CompilerGenerated]
		private EventHandler a;

		// Token: 0x04001DD7 RID: 7639
		private ISite b;

		// Token: 0x04001DD8 RID: 7640
		[CompilerGenerated]
		private ErrorEventHandler c;

		// Token: 0x04001DD9 RID: 7641
		[CompilerGenerated]
		private LogNewEntryEventHandler d;

		// Token: 0x04001DDA RID: 7642
		private c e;

		// Token: 0x04001DDB RID: 7643
		private bool f;
	}
}
