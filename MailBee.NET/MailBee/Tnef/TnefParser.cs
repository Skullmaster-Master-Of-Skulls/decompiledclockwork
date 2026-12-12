using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using a;
using a.b;
using a.h;
using a.i;
using MailBee.Mime;

namespace MailBee.Tnef
{
	/// <summary>
	/// Provides methods to parse winmail.dat (MS-TNEF) files.
	/// </summary>
	/// <remarks>
	/// <para>Usually, you'll use <see cref="M:MailBee.Mime.Attachment.GetAttachmentsFromTnef" /> methods of <see cref="T:MailBee.Mime.Attachment" />
	/// class to extract contents from winmail.dat attachments in e-mail messages. However, in case if you already have winmail.dat file as a separate entity
	/// (not part of an e-mail message), you can use the methods of this class.</para>
	/// <para>MailBee.NET TNEF parser can also extract attachments from nested winmail.dat files. Once you call <see cref="M:MailBee.Tnef.TnefParser.GetAttachments(System.IO.Stream,MailBee.Mime.TnefExtractionOptions)" />,
	/// you can iterate through the returned <see cref="T:MailBee.Mime.AttachmentCollection" /> and check each individual <see cref="T:MailBee.Mime.Attachment" /> object
	/// for <see cref="P:MailBee.Mime.Attachment.IsMessageInside" /> set to <b>true</b>.
	/// Then use <see cref="M:MailBee.Mime.Attachment.GetEncapsulatedMessage" /> method to get the contents of the nested winmail.dat,
	/// and its <see cref="P:MailBee.Mime.MailMessage.Attachments" /> collection to get the attachments (or other properties like <see cref="P:MailBee.Mime.MailMessage.BodyHtmlText" /> or
	/// <see cref="P:MailBee.Mime.MailMessage.BodyPlainText" /> to get text body). This works for any number of nesting levels.</para>
	/// <para>TNEF parser can also extract RTF body as <i>richbody.rtf</i> attachment (if it's present in winmail.dat). This works for nested winmail.dat files as well.</para>
	/// <para>All the methods are static (Shared in Visual Basic), you don't need to create an instance of this class.
	/// Setting MailBee.NET license key is not required either.</para>
	/// </remarks>
	/// <example>
	/// This example saves all attachments and RTF bodies in winmail.dat itself and in any e-mails nested in this winmail.dat.
	/// <code lang="C#">
	/// using System;
	/// using MailBee.Mime;
	/// using MailBee.Tnef;
	///
	/// class Sample
	/// {
	/// 	static void RecursivelySaveAllAttachmentsFromTnef(AttachmentCollection attachs)
	/// 	{
	/// 		foreach (Attachment att in attachs)
	/// 		{
	/// 			Console.WriteLine(att.Filename);
	/// 			if (att.IsMessageInside)
	/// 			{
	/// 				Console.WriteLine("Nested mail message in winmail.dat");
	/// 				MailMessage innerMsg = att.GetEncapsulatedMessage();
	/// 				RecursivelySaveAllAttachmentsFromTnef(innerMsg.Attachments);
	/// 			}
	/// 			else
	/// 			{
	/// 				// Content-type will be "application/rtf".
	/// 				if (att.Filename == "richbody.rtf")
	/// 				{
	/// 					Console.WriteLine("Got RTF message body. Content-type: " + att.ContentType);
	/// 				}
	/// 				att.SaveToFolder(@"C:\Temp", true);
	/// 			}
	/// 		}
	/// 	}
	///
	/// 	static void Main(string[] args)
	/// 	{
	/// 		AttachmentCollection attachs = TnefParser.GetAttachments(@"C:\Temp\winmail.dat",
	/// 			TnefExtractionOptions.ExtractAttachments | TnefExtractionOptions.ExtractRtfBody);
	/// 		RecursivelySaveAllAttachmentsFromTnef(attachs);
	/// 	}
	/// }
	/// </code>
	/// <code lang="VB">
	/// Imports MailBee.Mime
	/// Imports MailBee.Tnef
	///
	/// Class Sample
	/// 	Private Shared Sub RecursivelySaveAllAttachmentsFromTnef(ByVal attachs As AttachmentCollection)
	/// 		For Each att As Attachment In attachs
	/// 			Console.WriteLine(att.Filename)
	/// 			If att.IsMessageInside Then
	/// 				Console.WriteLine("Nested mail message in winmail.dat")
	/// 				Dim innerMsg As MailMessage = att.GetEncapsulatedMessage()
	/// 				RecursivelySaveAllAttachmentsFromTnef(innerMsg.Attachments)
	/// 			Else
	/// 				' Content-type will be "application/rtf".
	/// 				If att.Filename = "richbody.rtf" Then
	/// 					Console.WriteLine("Got RTF message body. Content-type: " &amp; att.ContentType)
	/// 				End If
	/// 				att.SaveToFolder("C:\Temp", True)
	/// 			End If
	/// 		Next
	/// 	End Sub
	///
	/// 	Shared Sub Main(ByVal args As String())
	/// 		Dim attachs As AttachmentCollection = TnefParser.GetAttachments("C:\Temp\winmail.dat", _
	/// 		 TnefExtractionOptions.ExtractAttachments Or TnefExtractionOptions.ExtractRtfBody)
	/// 		RecursivelySaveAllAttachmentsFromTnef(attachs)
	/// 	End Sub
	/// End Class
	/// </code>
	/// </example>
	// Token: 0x02000419 RID: 1049
	public class TnefParser
	{
		// Token: 0x0600249D RID: 9373 RVA: 0x0009BAB7 File Offset: 0x0009AAB7
		private TnefParser()
		{
		}

		/// <summary>
		/// Extracts attachments and, optionally, rich-text body from a TNEF stream.
		/// <seealso cref="M:MailBee.Mime.Attachment.GetAttachmentsFromTnef" />
		/// </summary>
		/// <param name="data">The stream containing TNEF data.</param>
		/// <param name="options">Specifies which kinds of items (attachments and/or RTF message body) to extract from TNEF.</param>
		/// <returns>An <see cref="T:MailBee.Mime.AttachmentCollection" /> object representing the collection of
		/// the requested items extracted from TNEF.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="data" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeException">A stream reading or TNEF parsing error occurred.</exception>
		/// <remarks>
		/// <para>In case if you got an e-mail with a TNEF attachment, it's easier to use <see cref="M:MailBee.Mime.Attachment.GetAttachmentsFromTnef" /> method to extract data from it.</para>
		/// <note>For this overload, it's important to make sure the source stream does not end with CRLF (sometimes, winmail.dat files have this excessive CRLF). For instance, with most stream classes
		/// you can use <see cref="M:System.IO.Stream.SetLength(System.Int64)" /> method to decrease the stream length by two in case if it ends with CRLF. Or, simply use
		/// <see cref="M:MailBee.Tnef.TnefParser.GetAttachments(System.Byte[],MailBee.Mime.TnefExtractionOptions)">GetAttachments(byte[], TnefExtractionOptions)</see> overload which internally does that.</note>
		/// </remarks>
		// Token: 0x0600249E RID: 9374 RVA: 0x0009BABF File Offset: 0x0009AABF
		public static AttachmentCollection GetAttachments(Stream data, TnefExtractionOptions options)
		{
			if (data == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			return TnefParser.a(data, options, true);
		}

		/// <summary>
		/// Extracts attachments and, optionally, rich-text body from a TNEF data.
		/// <seealso cref="M:MailBee.Mime.Attachment.GetAttachmentsFromTnef" />
		/// </summary>
		/// <param name="data">The byte array containing TNEF data.</param>
		/// <param name="options">Specifies which kinds of items (attachments and/or RTF message body) to extract from TNEF.</param>
		/// <returns>An <see cref="T:MailBee.Mime.AttachmentCollection" /> object representing the collection of
		/// the requested items extracted from TNEF.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="data" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.Tnef.MailBeeTnefException">A TNEF parsing error occurred.</exception>
		/// <remarks>
		/// <para>In case if you got an e-mail with a TNEF attachment, it's easier to use <see cref="M:MailBee.Mime.Attachment.GetAttachmentsFromTnef" /> method to extract data from it.</para>
		/// <para>This overload internally handles the situation when the source data ends with excessive CRLF at the end. You don't need to do anything to handle this situation.</para>
		/// </remarks>
		// Token: 0x0600249F RID: 9375 RVA: 0x0009BAD4 File Offset: 0x0009AAD4
		public static AttachmentCollection GetAttachments(byte[] data, TnefExtractionOptions options)
		{
			if (data == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			return TnefParser.a(data, options, true);
		}

		/// <summary>
		/// Extracts attachments and, optionally, rich-text body from a winmail.dat file.
		/// <seealso cref="M:MailBee.Mime.Attachment.GetAttachmentsFromTnef" />
		/// </summary>
		/// <param name="filename">The path to the file containing TNEF data.</param>
		/// <param name="options">Specifies which kinds of items (attachments and/or RTF message body) to extract from TNEF.</param>
		/// <returns>An <see cref="T:MailBee.Mime.AttachmentCollection" /> object representing the collection of
		/// the requested items extracted from TNEF.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="filename" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">A file reading error occurred.</exception>
		/// <exception cref="T:MailBee.Tnef.MailBeeTnefException">A TNEF parsing error occurred.</exception>
		/// <remarks>
		/// <para>In case if you got an e-mail with a TNEF attachment, it's easier to use <see cref="M:MailBee.Mime.Attachment.GetAttachmentsFromTnef" /> method to extract data from it.</para>
		/// <para>This overload internally handles the situation when the source file contents ends with excessive CRLF at the end. You don't need to do anything to handle this situation.</para>
		/// </remarks>
		// Token: 0x060024A0 RID: 9376 RVA: 0x0009BAE9 File Offset: 0x0009AAE9
		public static AttachmentCollection GetAttachments(string filename, TnefExtractionOptions options)
		{
			if (filename == null || filename == string.Empty)
			{
				throw new MailBeeInvalidArgumentException(22);
			}
			return TnefParser.a(global::a.ap.e(filename), options, true);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.Tnef.TnefParser.GetAttachments(System.String,MailBee.Mime.TnefExtractionOptions)" />.
		/// </summary>
		/// <param name="filename">The path to the file containing TNEF data.</param>
		/// <param name="options">Specifies which kinds of items (attachments and/or RTF message body) to extract from TNEF.</param>
		/// <returns>A task that represents the asynchronous operation.
		/// The value of <i>TResult</i> parameter is an <see cref="T:MailBee.Mime.AttachmentCollection" /> object representing the collection of
		/// the requested items extracted from TNEF.</returns>
		/// <exception cref="T:MailBee.MailBeeIOException">A file reading error occurred.</exception>
		/// <exception cref="T:MailBee.Tnef.MailBeeTnefException">A TNEF parsing error occurred.</exception>
		// Token: 0x060024A1 RID: 9377 RVA: 0x0009BB10 File Offset: 0x0009AB10
		public static Task<AttachmentCollection> GetAttachmentsAsync(string filename, TnefExtractionOptions options)
		{
			TnefParser.a a;
			a.c = filename;
			a.d = options;
			a.b = AsyncTaskMethodBuilder<AttachmentCollection>.Create();
			a.a = -1;
			AsyncTaskMethodBuilder<AttachmentCollection> b = a.b;
			b.Start<TnefParser.a>(ref a);
			return a.b.Task;
		}

		// Token: 0x060024A2 RID: 9378 RVA: 0x0009BB5D File Offset: 0x0009AB5D
		private static int a(byte[] A_0)
		{
			if (A_0.Length > 2 && A_0[A_0.Length - 2] == 13 && A_0[A_0.Length - 1] == 10)
			{
				return 2;
			}
			return 0;
		}

		// Token: 0x060024A3 RID: 9379 RVA: 0x0009BB80 File Offset: 0x0009AB80
		internal static AttachmentCollection a(byte[] A_0, TnefExtractionOptions A_1, bool A_2)
		{
			int num = TnefParser.a(A_0);
			MemoryStream memoryStream = null;
			AttachmentCollection attachmentCollection;
			try
			{
				memoryStream = new MemoryStream(A_0, 0, A_0.Length - num);
				attachmentCollection = TnefParser.a(memoryStream, A_1, A_2);
			}
			finally
			{
				if (memoryStream != null)
				{
					memoryStream.Close();
				}
			}
			return attachmentCollection;
		}

		// Token: 0x060024A4 RID: 9380 RVA: 0x0009BBCC File Offset: 0x0009ABCC
		internal static AttachmentCollection a(Stream A_0, TnefExtractionOptions A_1, bool A_2)
		{
			AttachmentCollection attachmentCollection = new AttachmentCollection(null);
			global::a.h.k k = null;
			try
			{
				if (A_0.Length != 0L)
				{
					k = new global::a.h.k(A_0);
					TnefParser.a(new global::a.h.i(k), attachmentCollection, A_1);
				}
			}
			catch (MailBeeTnefException)
			{
				if (A_2)
				{
					throw;
				}
				return null;
			}
			finally
			{
				if (k != null)
				{
					k.d();
				}
			}
			return attachmentCollection;
		}

		// Token: 0x060024A5 RID: 9381 RVA: 0x0009BC34 File Offset: 0x0009AC34
		private static void a(global::a.h.i A_0, AttachmentCollection A_1, TnefExtractionOptions A_2)
		{
			foreach (object obj in A_0.j())
			{
				global::a.h.b b = (global::a.h.b)obj;
				if (b.f() != null)
				{
					MailMessage mailMessage = new MailMessage();
					mailMessage.Subject = b.f().f();
					EmailAddress emailAddress = b.f().h();
					if (emailAddress != null)
					{
						mailMessage.From = emailAddress;
					}
					EmailAddressCollection emailAddressCollection = b.f().e();
					if (emailAddressCollection != null)
					{
						mailMessage.To = emailAddressCollection;
					}
					emailAddressCollection = b.f().g();
					if (emailAddressCollection != null)
					{
						mailMessage.Cc = emailAddressCollection;
					}
					emailAddressCollection = b.f().i();
					if (emailAddressCollection != null)
					{
						mailMessage.Bcc = emailAddressCollection;
					}
					DateTime dateTime = b.f().c();
					if (dateTime != DateTime.MinValue)
					{
						mailMessage.Date = dateTime;
					}
					TnefParser.a(b.f(), mailMessage.Attachments, A_2);
					string text = string.Format("{0}.eml", global::a.i.k.a());
					if (mailMessage.Attachments["richbody.rtf"] != null)
					{
						string text2 = Global.DefaultEncoding.GetString(mailMessage.Attachments["richbody.rtf"].GetData()).Trim(new char[1]);
						if (global::a.b.ba.a(text2))
						{
							mailMessage.BodyHtmlText = global::a.b.ba.a(text2, Global.DefaultEncoding);
							mailMessage.BodyHtmlText = mailMessage.BodyHtmlText.Replace("http://outlook/outlook9/specs/welcomemsg/", "cid:").Replace("d\\plain", string.Empty).Replace("d\\qc\\plain\\f0", string.Empty)
								.Replace("\\htmlbase ATT-2-image001.png", "cid:image001.png")
								.Replace("cid:image001.png@01CF8EFD.C455EF70", "cid:image001.png")
								.Replace("cid:image003.png@01CF951A.B7B34060", "cid:image003.png")
								.Replace("cid:image004.jpg@01CF951A.B7B34060", "cid:image004.jpg");
						}
						else
						{
							try
							{
								string text3 = new @is(cb.b(text2, new g5[0])).au();
								foreach (object obj2 in new Regex("<img width=\"0\" height=\"0\" src=\"(?<num>\\d+).bmp\" />").Matches(text3))
								{
									string value = ((Match)obj2).Groups["num"].Value;
									text3 = text3.Replace(string.Format("<img width=\"0\" height=\"0\" src=\"{0}.bmp\" />", value), string.Format("<img src=\"cid:outlook_rtf_{0}.bmp\" />", value));
								}
								mailMessage.BodyHtmlText = text3;
							}
							catch (Exception)
							{
							}
						}
					}
					A_1.Add(mailMessage, text, null, null, null, NewAttachmentOptions.None, MailTransferEncoding.Base64);
				}
				else if ((A_2 & TnefExtractionOptions.ExtractAttachments) > TnefExtractionOptions.None)
				{
					string text4 = b.d();
					string text5 = b.b().a(14098) as string;
					if (b.d() == null || b.d().Length == 0)
					{
						text4 = global::a.i.k.a();
					}
					if (b.a() == null)
					{
						HeaderCollection headerCollection = null;
						string text6 = b.b().a(14093) as string;
						if (text6 != null)
						{
							headerCollection = new HeaderCollection();
							headerCollection.Add("Content-Location", text6, true);
						}
						A_1.Add(new byte[0], text4, text5, null, headerCollection, NewAttachmentOptions.None, MailTransferEncoding.Base64);
					}
					else
					{
						A_1.Add(new global::a.h.c(b.a()), text4, text5, null, null, NewAttachmentOptions.None, MailTransferEncoding.Base64);
					}
				}
			}
			if ((A_2 & TnefExtractionOptions.ExtractRtfBody) > TnefExtractionOptions.None)
			{
				byte[] array = A_0.k();
				if (array != null)
				{
					A_1.Add(array, "richbody.rtf", null, null, null, NewAttachmentOptions.None, MailTransferEncoding.Base64);
				}
			}
		}
	}
}
