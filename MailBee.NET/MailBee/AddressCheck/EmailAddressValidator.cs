using System;
using System.ComponentModel;
using System.Data;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using a.d;
using MailBee.DnsMX;
using MailBee.Mime;

namespace MailBee.AddressCheck
{
	/// <summary>
	/// Provides means for bulk verification of e-mail addresses.
	/// </summary>
	/// <remarks>
	/// <para>This class can validate single addresses and their lists (string array and <see cref="T:System.Data.DataTable" /> are accepted).
	/// If your data source is different, you can also create and populate <see cref="T:System.Data.DataTable" /> manually, using <see cref="M:MailBee.AddressCheck.EmailAddressValidator.ArrayToDataTable(System.String[])" /> method.</para>
	/// <para>There are several levels of verification: syntax check with a regular expression, DNS MX lookup of the domain part of the address,
	/// test connection to the SMTP MX server responsible for delivering e-mail to the given domain, and test send attempt (which means not only the connection is made but also
	/// the sender and the recipient are submitted to the server). Even in "send attempt" mode, the component does not actually send any e-mails, it
	/// stops at the point where the server accepted the given e-mail address as the valid recipient's address. How deep the verification will be is controlled with
	/// <see cref="P:MailBee.AddressCheck.EmailAddressValidator.ValidationLevel" /> property.</para>
	/// <para>You can implement black and white listing of any e-mail addresses or domains in your collection by subscribing to
	/// <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verifying" /> event. It lets you skip any e-mails from verification, based on your criteria.</para>
	/// <para>By default, the component works in single-thread mode. If you need to verify multiple addresses, you can greatly improve performance
	/// by setting <see cref="P:MailBee.AddressCheck.EmailAddressValidator.MaxThreadCount" /> property. Up to 60 threads are supported.</para>
	/// <note>Due to anti-spam filters on many servers, direct validation of e-mail addresses via making test connections and send attempts is not always 100% accurate
	/// (there can be both false positives and false negatives).
	/// See <see cref="T:MailBee.AddressCheck.AddressValidationLevel" /> topic for more details on how to deal with this.</note>
	/// <para>For more info and tutorials, refer to <a href="getting_started_with_address_validator.html">Getting started with Address Validator</a> guide.</para>
	/// <note>Database-related functionality is not available in .NET Core and UWP (only single e-mail addresses can be validated there).</note>
	/// </remarks>
	/// <example>
	/// <para>This advanced sample reads and parses the list of e-mail addresses from C:\Temp\input.txt file (creating file it it's missing),
	/// performs blacklist check to remove all addresses ending with "@blacklisted.com", and verifies other addresses. Addresses with bad syntax
	/// are removed immediately, those which failed due to network errors are given second and third chance. Each run of the app performs a new
	/// check on the same list. In the end, no addresses will remain in the list as all the addresses there are fake (you can add real addresses
	/// so that the list wouldn't get empty).</para>
	/// <para>For simpler (but less accurate and flexible) examples, refer to <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Verify(System.String)" /> or <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verified" /> topics.</para>
	/// <para>For clarity of its functioning, this sample does not use multi-threading (<see cref="P:MailBee.AddressCheck.EmailAddressValidator.MaxThreadCount" /> remains the default value, 1).
	/// In production, multi-threading is highly recommended for performance sake.</para>
	/// <code lang="C#">
	/// using System;
	/// using System.IO;
	/// using System.Data;
	/// using MailBee;
	/// using MailBee.AddressCheck;
	///
	/// class Program
	/// {
	/// 	const string EmailColumn = "email";
	/// 	const string FailureCountColumn = "failures";
	/// 	private static StreamWriter sw = null;
	///
	/// 	// Builds the data table from the file contents.
	/// 	// For brevity, we don't check if the data has correct format.
	/// 	private static DataTable GetDataTable(string[] lines)
	/// 	{
	/// 		DataTable workTable = new DataTable();
	/// 		workTable.Columns.Add(EmailColumn, typeof(string));
	/// 		workTable.Columns.Add(FailureCountColumn, typeof(int));
	///
	/// 		foreach (string line in lines)
	/// 		{
	/// 			string[] parts = line.Split(',');
	/// 			DataRow row = workTable.NewRow();
	/// 			row[EmailColumn] = parts[0];
	/// 			row[FailureCountColumn] = int.Parse(parts[1]);
	/// 			workTable.Rows.Add(row);
	/// 		}
	///
	/// 		return workTable;
	/// 	}
	///
	/// 	// This method will be executed for each e-mail address in the bulk,
	/// 	// whenever it gets verified. Those addresses for which we set VerifyIt
	/// 	// to 'false' will be skipped from further verification and Verified
	/// 	// event won't occur for them.
	/// 	private static void valid_Verifying(object sender, VerifyingEventArgs e)
	/// 	{
	/// 		try
	/// 		{
	/// 			Console.WriteLine(string.Format("{0} is being checked against blacklist.", e.Email));
	///
	/// 			if (e.Email.EndsWith("@blacklisted.com"))
	/// 			{
	/// 				// Exclude it from address checking by other methods, and forget it.
	/// 				e.VerifyIt = false;
	/// 				Console.WriteLine(string.Format("{0} removed due to blacklist hit.", e.Email));
	/// 			}
	///
	/// 			if (e.VerifyIt)
	/// 			{
	/// 				Console.WriteLine(string.Format("{0} survived blacklist check.", e.Email));
	/// 			}
	/// 			else
	/// 			{
	/// 				Console.WriteLine(string.Format("Discarded: {0}", e.Email));
	/// 			}
	/// 		}
	/// 		catch (Exception ex)
	/// 		{
	/// 			// At least for debug purposes, it makes sense to catch all exceptions in
	/// 			// event handlers as uncaught exceptions here don't cause the app to crash.
	/// 			// Without this try/catch, it could be quite hard to understand what went wrong
	/// 			// as you'd see no indication of a problem, the event handler would silently
	/// 			// die in the middle but the app itself would continue.
	/// 			Console.WriteLine(ex.ToString());
	/// 		}
	///
	/// 		Console.WriteLine();
	/// 	}
	///
	/// 	// All those e-mail addresses which survived Verifying event handler then get validated,
	/// 	// and the validation results (which can be both successful or negative) will be delivered
	/// 	// to the application through Verified event handler.
	/// 	private static void valid_Verified(object sender, VerifiedEventArgs e)
	/// 	{
	/// 		try
	/// 		{
	/// 			// Keep the address on the list?
	/// 			bool keepIt;
	///
	/// 			Console.WriteLine(string.Format("{0}={1}", e.Email, e.Result.ToString()));
	/// 			if (e.Reason != null)
	/// 			{
	/// 				Console.WriteLine("Reason: " + e.Reason.Message);
	/// 			}
	/// 			int failureCount = (int)e.Row[FailureCountColumn];
	/// 			switch (e.Result)
	/// 			{
	/// 				case AddressValidationLevel.OK:
	/// 					// Address is fine, reset the failure counter if needed.
	/// 					if (failureCount != 0)
	/// 					{
	/// 						failureCount = 0;
	/// 					}
	/// 					keepIt = true;
	/// 					break;
	/// 				case AddressValidationLevel.RegexCheck:
	/// 					// Bad syntax, won't keep this address in the list.
	/// 					keepIt = false;
	/// 					break;
	/// 				default:
	/// 					failureCount++;
	/// 					if (failureCount &gt; 3)
	/// 					{
	/// 						// Too many failed attempts. Forget this address.
	/// 						keepIt = false;
	/// 					}
	/// 					else
	/// 					{
	/// 						// Give the address another chance.
	/// 						keepIt = true;
	/// 					}
	/// 					break;
	/// 			}
	///
	/// 			if (keepIt)
	/// 			{
	/// 				sw.WriteLine(string.Format("{0},{1}", e.Email, failureCount.ToString()));
	/// 				Console.WriteLine(string.Format("Written to the file: {0},{1}",
	/// 					e.Email, failureCount.ToString()));
	/// 			}
	/// 			else
	/// 			{
	/// 				Console.WriteLine(string.Format("Discarded: {0}", e.Email));
	/// 			}
	/// 		}
	/// 		catch (Exception ex)
	/// 		{
	/// 			Console.WriteLine(ex.ToString());
	/// 		}
	///
	/// 		Console.WriteLine();
	/// 	}
	///
	/// 	static void Main(string[] args)
	/// 	{
	/// 		EmailAddressValidator valid = new EmailAddressValidator("MN110-0123456789ABCDEF-0123");
	///
	/// 		// To perform DNS MX lookup queries, we need some DNS servers for that.
	/// 		valid.DnsServers.Autodetect();
	///
	/// 		// Logging into a file is not required for the component to work
	/// 		// but helpful for debugging and understanding things under the hood.
	/// 		valid.Log.Enabled = true;
	/// 		valid.Log.Filename = @"C:\Temp\log.txt";
	/// 		valid.Log.Clear();
	///
	/// 		// Subscribe to events.
	/// 		valid.Verifying += new VerifyingEventHandler(valid_Verifying);
	/// 		valid.Verified += new VerifiedEventHandler(valid_Verified);
	///
	/// 		string inputFile = @"C:\Temp\input.txt";
	/// 		string outputFile = @"C:\Temp\output.txt";
	///
	/// 		// Create a file with some e-mail addresses to check if it's not already there.
	/// 		if (!File.Exists(inputFile))
	/// 		{
	/// 			// Number is a count of failed attempts to check an address. If it exceeds 3, we'll
	/// 			// remove the address from the list. Addresses with invalid syntax will be removed
	/// 			// immediately.
	/// 			File.WriteAllText(inputFile,
	/// @"john.doe@domain.com,0
	/// user@blacklisted.com,0
	/// alice@company.com,0
	/// somebody@non-exisent.domain,0
	/// bob@incorrect-syntax,0
	/// sarah@example.com,0");
	/// 		}
	///
	/// 		string[] lines = File.ReadAllLines(inputFile);
	///
	/// 		if (lines.Length == 0)
	/// 		{
	/// 			Console.WriteLine("No addresses left in the list! Delete input.txt and try again.");
	/// 		}
	///
	/// 		using (sw = new StreamWriter(outputFile))
	/// 		{
	/// 			// Run the verification in single-threaded mode (for clarity of console output).
	/// 			valid.Verify(GetDataTable(lines), EmailColumn);
	/// 		}
	///
	/// 		// Once the verification finished, replace the input file with the recently generated.
	/// 		// This way, we'll refine our list each time the app is run. After several runs, only
	/// 		// good addresses will remain.
	/// 		File.Delete(inputFile);
	/// 		File.Move(outputFile, inputFile);
	/// 	}
	/// }
	/// </code>
	/// <code lang="VB">
	/// Imports System.IO
	/// Imports System.Data
	/// Imports MailBee
	/// Imports MailBee.AddressCheck
	///
	/// Class Program
	/// 	Const EmailColumn As String = "email"
	/// 	Const FailureCountColumn As String = "failures"
	/// 	Private Shared sw As StreamWriter = Nothing
	///
	/// 	' Builds the data table from the file contents.
	/// 	' For brevity, we don't check if the data has correct format.
	/// 	Private Shared Function GetDataTable(ByVal lines As String()) As DataTable
	/// 		Dim workTable As New DataTable()
	/// 		workTable.Columns.Add(EmailColumn, GetType(String))
	/// 		workTable.Columns.Add(FailureCountColumn, GetType(Integer))
	///
	/// 		For Each line As String In lines
	/// 			Dim parts As String() = line.Split(","c)
	/// 			Dim row As DataRow = workTable.NewRow()
	/// 			row(EmailColumn) = parts(0)
	/// 			row(FailureCountColumn) = Integer.Parse(parts(1))
	/// 			workTable.Rows.Add(row)
	/// 		Next
	///
	/// 		Return workTable
	/// 	End Function
	///
	/// 	' This method will be executed for each e-mail address in the bulk,
	/// 	' whenever it gets verified. Those addresses for which we set VerifyIt
	/// 	' to 'false' will be skipped from further verification and Verified
	/// 	' event won't occur for them.
	/// 	Private Shared Sub valid_Verifying(ByVal sender As Object, ByVal e As VerifyingEventArgs)
	/// 		Try
	/// 			Console.WriteLine(String.Format("{0} is being checked against blacklist.", e.Email))
	///
	/// 			If e.Email.EndsWith("@blacklisted.com") Then
	/// 				' Exclude it from address checking by other methods, and forget it.
	/// 				e.VerifyIt = False
	/// 				Console.WriteLine(String.Format("{0} removed due to blacklist hit.", e.Email))
	/// 			End If
	///
	/// 			If e.VerifyIt Then
	/// 				Console.WriteLine(String.Format("{0} survived blacklist check.", e.Email))
	/// 			Else
	/// 				Console.WriteLine(String.Format("Discarded: {0}", e.Email))
	/// 			End If
	/// 		Catch ex As Exception
	/// 			' At least for debug purposes, it makes sense to catch all exceptions in
	/// 			' event handlers as uncaught exceptions here don't cause the app to crash.
	/// 			' Without this try/catch, it could be quite hard to understand what went wrong
	/// 			' as you'd see no indication of a problem, the event handler would silently
	/// 			' die in the middle but the app itself would continue.
	/// 			Console.WriteLine(ex.ToString())
	/// 		End Try
	///
	/// 		Console.WriteLine()
	/// 	End Sub
	///
	/// 	' All those e-mail addresses which survived Verifying event handler then get validated,
	/// 	' and the validation results (which can be both successful or negative) will be delivered
	/// 	' to the application through Verified event handler.
	/// 	Private Shared Sub valid_Verified(ByVal sender As Object, ByVal e As VerifiedEventArgs)
	/// 		Try
	/// 			' Keep the address on the list?
	/// 			Dim keepIt As Boolean
	///
	/// 			Console.WriteLine(String.Format("{0}={1}", e.Email, e.Result.ToString()))
	/// 			If Not (e.Reason Is Nothing) Then
	/// 				Console.WriteLine("Reason: " &amp; e.Reason.Message)
	/// 			End If
	/// 			Dim failureCount As Integer = CInt(e.Row(FailureCountColumn))
	/// 			Select Case e.Result
	/// 				Case AddressValidationLevel.OK
	/// 					' Address is fine, reset the failure counter if needed.
	/// 					If failureCount &lt;&gt; 0 Then
	/// 						failureCount = 0
	/// 					End If
	/// 					keepIt = True
	/// 					Exit Select
	/// 				Case AddressValidationLevel.RegexCheck
	/// 					' Bad syntax, won't keep this address in the list.
	/// 					keepIt = False
	/// 					Exit Select
	/// 				Case Else
	/// 					failureCount += 1
	/// 					If failureCount &gt; 3 Then
	/// 						' Too many failed attempts. Forget this address.
	/// 						keepIt = False
	/// 					Else
	/// 						' Give the address another chance.
	/// 						keepIt = True
	/// 					End If
	/// 					Exit Select
	/// 			End Select
	///
	/// 			If keepIt Then
	/// 				sw.WriteLine(String.Format("{0},{1}", e.Email, failureCount.ToString()))
	/// 				Console.WriteLine(String.Format("Written to the file: {0},{1}", _
	/// 				 e.Email, failureCount.ToString()))
	/// 			Else
	/// 				Console.WriteLine(String.Format("Discarded: {0}", e.Email))
	/// 			End If
	/// 		Catch ex As Exception
	/// 			Console.WriteLine(ex.ToString())
	/// 		End Try
	///
	/// 		Console.WriteLine()
	/// 	End Sub
	///
	/// 	Shared Sub Main(ByVal args As String())
	/// 		Dim valid As New EmailAddressValidator("MN110-0123456789ABCDEF-0123")
	///
	/// 		' To perform DNS MX lookup queries, we need some DNS servers for that.
	/// 		valid.DnsServers.Autodetect()
	///
	/// 		' Logging into a file is not required for the component to work
	/// 		' but helpful for debugging and understanding things under the hood.
	/// 		valid.Log.Enabled = True
	/// 		valid.Log.Filename = "C:\Temp\log.txt"
	/// 		valid.Log.Clear()
	///
	/// 		' Subscribe to events.
	/// 		AddHandler valid.Verifying, AddressOf valid_Verifying
	/// 		AddHandler valid.Verified, AddressOf valid_Verified
	///
	/// 		Dim inputFile As String = "C:\Temp\input.txt"
	/// 		Dim outputFile As String = "C:\Temp\output.txt"
	///
	/// 		' Create a file with some e-mail addresses to check if it's not already there.
	/// 		If Not File.Exists(inputFile) Then
	/// 			' Number is a count of failed attempts to check an address. If it exceeds 3, we'll
	/// 			' remove the address from the list. Addresses with invalid syntax will be removed
	/// 			' immediately.
	/// 			File.WriteAllText(inputFile, "john.doe@domain.com,0" &amp; vbCrLf &amp; _
	/// 			 "user@blacklisted.com,0" &amp; vbCrLf &amp; "alice@company.com,0" &amp; vbCrLf &amp; _
	/// 			 "somebody@non-exisent.domain,0" &amp; vbCrLf &amp; "bob@incorrect-syntax,0" &amp; vbCrLf _
	/// 			 &amp; "sarah@example.com,0")
	/// 		End If
	///
	/// 		Dim lines As String() = File.ReadAllLines(inputFile)
	///
	/// 		If lines.Length = 0 Then
	/// 			Console.WriteLine("No addresses left in the list! Delete input.txt and try again.")
	/// 		End If
	///
	/// 		sw = New StreamWriter(outputFile)
	///
	/// 		Try
	/// 			' Run the verification in single-threaded mode (for clarity of console output).
	/// 			valid.Verify(GetDataTable(lines), EmailColumn)
	/// 		Finally
	/// 			sw.Close()
	/// 		End Try
	///
	/// 		' Once the verification finished, replace the input file with the recently generated.
	/// 		' This way, we'll refine our list each time the app is run. After several runs, only
	/// 		' good addresses will remain.
	/// 		File.Delete(inputFile)
	/// 		File.Move(outputFile, inputFile)
	/// 	End Sub
	/// End Class
	/// </code>
	/// </example>
	// Token: 0x02000084 RID: 132
	public class EmailAddressValidator : IComponent
	{
		/// <summary>
		/// Creates an instance of <see cref="T:MailBee.AddressCheck.EmailAddressValidator" /> class.
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET AddressValidator not licensed.</exception>
		/// <remarks>This overload requires the license key be already set (such as with <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property,
		/// app.config, web.config, or in Windows registry).</remarks>
		/// <overloads>Creates an instance of <see cref="T:MailBee.AddressCheck.EmailAddressValidator" /> class.</overloads>
		// Token: 0x06000450 RID: 1104 RVA: 0x0000C524 File Offset: 0x0000B524
		public EmailAddressValidator()
			: this(null)
		{
		}

		/// <summary>
		/// Creates and unlocks an instance of <see cref="T:MailBee.AddressCheck.EmailAddressValidator" /> class.
		/// </summary>
		/// <param name="licenseKey">The license key. Can be a null reference (<b>Nothing</b> in Visual Basic) in case
		/// if the product is already unlocked (the license key was specified in app.config, web.config, Windows registry, or
		/// in <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property).</param>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET AddressValidator not licensed and the supplied license key is invalid.</exception>
		// Token: 0x06000451 RID: 1105 RVA: 0x0000C530 File Offset: 0x0000B530
		public EmailAddressValidator(string licenseKey)
		{
			this.m = new n(null, this, null);
			EmailAddressValidator.a(licenseKey);
			this.j = "user@domain.com";
			this.k = "^(([\\w]+['\\.\\-+])+[\\w]+|([\\w]+))@((([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])){1}|([a-zA-Z0-9]+[\\w-]*\\.)+[a-zA-Z]{2,9})$";
			this.l = AddressValidationLevel.SendAttempt;
			this.c = null;
			this.n = false;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Verify(System.Data.DataTable,System.String)" />.
		/// </summary>
		/// <param name="emails">The data table, in <paramref name="columnName" /> column containing the e-mail addresses to check for syntax and, optionally, for existence.</param>
		/// <param name="columnName">The name of column in the given data table, containing the e-mail addresses.</param>
		/// <returns>A task that represents the asynchronous operation.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="emails" /> or <paramref name="columnName" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic), <paramref name="columnName" /> is an empty string, or <see cref="P:MailBee.AddressCheck.EmailAddressValidator.DnsServers" /> collection is empty.</exception>
		/// <exception cref="T:MailBee.MailBeeUserAbortException">The user code has aborted the component with <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Abort" /> method.</exception>
		// Token: 0x06000452 RID: 1106 RVA: 0x0000C582 File Offset: 0x0000B582
		public Task VerifyAsync(DataTable emails, string columnName)
		{
			this.a(emails, null, columnName);
			return this.m.ab();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Verify(System.Data.IDataReader,System.String)" />.
		/// </summary>
		/// <param name="emails">The data reader, in <paramref name="columnName" /> column containing the e-mail addresses to check for syntax and, optionally, for existence.</param>
		/// <param name="columnName">The name of column in the given data reader, containing the e-mail addresses.</param>
		/// <returns>A task that represents the asynchronous operation.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="emails" /> or <paramref name="columnName" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic), <paramref name="columnName" /> is an empty string, or <see cref="P:MailBee.AddressCheck.EmailAddressValidator.DnsServers" /> collection is empty.</exception>
		/// <exception cref="T:MailBee.MailBeeUserAbortException">The user code has aborted the component with <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Abort" /> method.</exception>
		// Token: 0x06000453 RID: 1107 RVA: 0x0000C598 File Offset: 0x0000B598
		public Task VerifyAsync(IDataReader emails, string columnName)
		{
			this.a(null, emails, columnName);
			return this.m.ab();
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Verify(System.String)" />.
		/// </summary>
		/// <param name="email">The e-mail address to check. Must be somewhat like "user@domain.com".</param>
		/// <returns>A task that represents the asynchronous operation. The value of <i>TResult</i> parameter is
		/// <see cref="F:MailBee.AddressCheck.AddressValidationLevel.OK" /> if the validation succeeded, or the particular validation level
		/// at which the verification failed.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="email" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic) or <see cref="P:MailBee.AddressCheck.EmailAddressValidator.DnsServers" /> collection is empty.</exception>
		/// <exception cref="T:MailBee.MailBeeUserAbortException">The user code has aborted the component with <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Abort" /> method.</exception>
		// Token: 0x06000454 RID: 1108 RVA: 0x0000C5B0 File Offset: 0x0000B5B0
		public Task<AddressValidationLevel> VerifyAsync(string email)
		{
			if (email == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			if (!Regex.IsMatch(email, this.k))
			{
				return Task.FromResult<AddressValidationLevel>(AddressValidationLevel.RegexCheck);
			}
			if (this.l > AddressValidationLevel.RegexCheck)
			{
				return this.m.c(this.j, email, this.l);
			}
			return Task.FromResult<AddressValidationLevel>(AddressValidationLevel.OK);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Verify(System.String[])" />.
		/// </summary>
		/// <param name="emails">The array containing the e-mail addresses to check for syntax and, optionally, for existence.</param>
		/// <returns>A task that represents the asynchronous operation.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="emails" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic) or <see cref="P:MailBee.AddressCheck.EmailAddressValidator.DnsServers" /> collection is empty.</exception>
		/// <exception cref="T:MailBee.MailBeeUserAbortException">The user code has aborted the component with <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Abort" /> method.</exception>
		// Token: 0x06000455 RID: 1109 RVA: 0x0000C605 File Offset: 0x0000B605
		public Task VerifyAsync(string[] emails)
		{
			return this.VerifyAsync(this.ArrayToDataTable(emails), "email");
		}

		/// <summary>
		/// Gets the number of days left to the date of the trial license key expiration.
		/// </summary>
		/// <value>An integer value which contains the number of days left to the date of
		/// the trial license key expiration, or -1 if the permanent license key is used.</value>
		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x0000C619 File Offset: 0x0000B619
		public int TrialDaysLeft
		{
			get
			{
				return Global.u.b();
			}
		}

		/// <summary>
		/// Gets or sets the object used to marshal the calls of the event handlers.
		/// </summary>
		/// <value>A reference to the object on whose thread the events should be raised.
		/// The default value is a null reference (<b>Nothing</b> in Visual Basic) which tells
		/// MailBee to determine the appropriate marshalling object automatically.</value>
		/// <remarks>Usually, you do not need to set this property because MailBee can
		/// automatically marshal events to proper threads.</remarks>
		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x0000C625 File Offset: 0x0000B625
		// (set) Token: 0x06000458 RID: 1112 RVA: 0x0000C637 File Offset: 0x0000B637
		public ISynchronizeInvoke SynchronizingObject
		{
			get
			{
				return this.m.bp().d();
			}
			set
			{
				this.m.bp().a(value);
			}
		}

		/// <summary>
		/// Gets the version of the MailBee assembly.
		/// </summary>
		/// <value>A string which contains the version of the MailBee assembly in
		/// MajorVersion.MinorVersion.Revision.Build format.</value>
		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x0000C64A File Offset: 0x0000B64A
		public string Version
		{
			get
			{
				return Global.Version;
			}
		}

		/// <summary>
		/// Closes opened network connections (if any) and releases any used system resources.
		/// </summary>
		/// <remarks>Usually, the developer does not need to call this method as the object can free its resources automatically.</remarks>
		// Token: 0x0600045A RID: 1114 RVA: 0x0000C651 File Offset: 0x0000B651
		public void Dispose()
		{
			this.Dispose(true);
		}

		/// <summary>
		/// When overridden in a derived class, must release unmananged and optionally managed
		/// resources used by the component.
		/// </summary>
		/// <param name="disposing"><b>true</b> to release both managed and unmanaged resources;
		/// <b>false</b> to release only unmanaged resources.</param>
		/// <remarks>If the derived class does not use any additional resources, this method
		/// does not need to be overridden. If, however, it's overridden, the developer must also
		/// call <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Dispose" /> method of the base class.</remarks>
		// Token: 0x0600045B RID: 1115 RVA: 0x0000C65A File Offset: 0x0000B65A
		protected virtual void Dispose(bool disposing)
		{
			if (!this.n)
			{
				if (disposing)
				{
					this.m.bo();
					if (this.b != null)
					{
						this.b(this, EventArgs.Empty);
					}
				}
				this.n = true;
			}
		}

		/// <summary>
		/// Occurs after the component was disposed.
		/// </summary>
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600045C RID: 1116 RVA: 0x0000C694 File Offset: 0x0000B694
		// (remove) Token: 0x0600045D RID: 1117 RVA: 0x0000C6CC File Offset: 0x0000B6CC
		public event EventHandler Disposed
		{
			[CompilerGenerated]
			add
			{
				EventHandler eventHandler = this.b;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler eventHandler3 = (EventHandler)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.b, eventHandler3, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler eventHandler = this.b;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler eventHandler3 = (EventHandler)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.b, eventHandler3, eventHandler2);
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
		// Token: 0x17000274 RID: 628
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x0000C701 File Offset: 0x0000B701
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x0000C709 File Offset: 0x0000B709
		public virtual ISite Site
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		/// <summary>
		/// Indicates whether the component is performing a lengthy operation.
		/// </summary>
		/// <value>A bool value indicating whether the component is busy because it's doing
		/// some work.</value>
		/// <remarks>When the component is busy, it's not possible to start another lengthy operation.
		/// For instance, if the component connects to the server or transfers data over the network,
		/// no other network operation can be started at this time. Any attempt to do
		/// so will result in <see cref="T:MailBee.MailBeeInvalidStateException" />.</remarks>
		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x0000C712 File Offset: 0x0000B712
		public bool IsBusy
		{
			get
			{
				return this.m.bc();
			}
		}

		/// <summary>
		/// Forces MailBee to cancel all pending operations and close all opened connections
		/// as soon as possible.
		/// <seealso cref="P:MailBee.AddressCheck.EmailAddressValidator.IsAborted" />
		/// </summary>
		/// <remarks>
		/// <para>A method which was in progress when <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Abort" /> method has been called
		/// will throw <see cref="T:MailBee.MailBeeUserAbortException" />.</para>
		/// <para>This method tries to abort the current network operation immediately, which works for all cases except of
		/// resolving a domain name into IP address. Due to .NET framework limitations, this operation cannot be aborted.
		/// Thus, sometimes you may experience a several seconds delay between calling this method and getting <see cref="T:MailBee.MailBeeUserAbortException" />
		/// (the time needed for DNS resolve to complete).</para>
		/// <note>No events will be raised after this method has been called.</note>
		/// </remarks>
		// Token: 0x06000461 RID: 1121 RVA: 0x0000C71F File Offset: 0x0000B71F
		public void Abort()
		{
			this.m.bd();
		}

		/// <summary>
		/// Indicates whether <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Abort" /> method has been called for the component.
		/// </summary>
		/// <value><b>true</b> if <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Abort" /> method has already been called;
		/// otherwise, <b>false</b>. The default value is <b>false</b>.</value>
		/// <remarks>
		/// <para>In aborted state, the component does not raise any events, and most methods, if called,
		/// will immediately return an error or throw an exception.</para>
		/// </remarks>
		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x0000C72C File Offset: 0x0000B72C
		public bool IsAborted
		{
			get
			{
				return this.m.bf();
			}
		}

		/// <summary>
		/// Gets the object used for logging MailBee activities into a file or memory buffer.
		/// </summary>
		/// <value>A reference to the object used for logging MailBee activities into a file or memory buffer.</value>
		/// <remarks>This property is never a null reference (<b>Nothing</b> in Visual Basic)
		/// even if logging is not used.</remarks>
		/// <example>This sample sets file logging on and sets the filename of the log file. It also configures the format
		/// of the log file to include the threading info. It's helpful in multi-threaded mode of bulk verification of
		/// e-mail addresses as it makes it possible to track individual verification sequences.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.AddressCheck;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// EmailAddressValidator valid = new EmailAddressValidator();
		/// valid.Log.Enabled = true;
		/// valid.Log.Filename = @"C:\Temp\log.txt";
		/// valid.Log.Format = LogFormatOptions.AddContextInfo;
		/// valid.DnsServers.Autodetect();
		/// Console.WriteLine(valid.Verify("jdoe@company.com").ToString());
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.AddressCheck
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim valid = New EmailAddressValidator
		/// valid.Log.Enabled = True
		/// valid.Log.Filename = "C:\Temp\log.txt"
		/// valid.Log.Format = LogFormatOptions.AddContextInfo
		/// valid.DnsServers.Autodetect()
		/// Console.WriteLine(valid.Verify("jdoe@company.com").ToString())
		/// </code>
		/// </example>
		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x0000C739 File Offset: 0x0000B739
		public Logger Log
		{
			get
			{
				return this.m.bi();
			}
		}

		/// <summary>
		/// Gets or sets whether the component will raise any events.
		/// </summary>
		/// <value>A bool value indicating whether the component will raise any events.
		/// The default value is <b>true</b>.</value>
		/// <remarks>
		/// <para>If this propery is <b>false</b>, <i>OnEventName</i> methods will also not be called.
		/// Also, you'll be unable to check verification statuses of e-mail addresses in the bulk as <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verified" />
		/// event will not be called. Setting <see cref="P:MailBee.AddressCheck.EmailAddressValidator.RaiseEvents" /> to <b>false</b> can make sense only for debugging
		/// purposes.</para>
		/// <para>If you get lockups when enabling events in WinForms apps, the message loop of your application may be blocked.
		/// If you cannot unblock it for some reason, consider inheriting <see cref="T:MailBee.AddressCheck.EmailAddressValidator" /> class and overriding <see cref="M:MailBee.AddressCheck.EmailAddressValidator.OnVerified(MailBee.AddressCheck.VerifiedEventArgs)" />
		/// method.</para>
		/// </remarks>
		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x0000C746 File Offset: 0x0000B746
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x0000C753 File Offset: 0x0000B753
		public bool RaiseEvents
		{
			get
			{
				return this.m.bq();
			}
			set
			{
				this.m.k(value);
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0000C761 File Offset: 0x0000B761
		internal bool e()
		{
			return this.d != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.AddressCheck.EmailAddressValidator.ErrorOccurred" /> event.
		/// <seealso cref="E:MailBee.AddressCheck.EmailAddressValidator.ErrorOccurred" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000467 RID: 1127 RVA: 0x0000C76C File Offset: 0x0000B76C
		protected internal void OnErrorOccurred(ErrorEventArgs args)
		{
			this.m.bp().a(this.d, this, args);
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0000C786 File Offset: 0x0000B786
		internal bool f()
		{
			return this.e != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.AddressCheck.EmailAddressValidator.LogNewEntry" /> event.
		/// <seealso cref="E:MailBee.AddressCheck.EmailAddressValidator.LogNewEntry" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000469 RID: 1129 RVA: 0x0000C791 File Offset: 0x0000B791
		protected internal void OnLogNewEntry(LogNewEntryEventArgs args)
		{
			this.m.bp().a(this.e, this, args);
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0000C7AB File Offset: 0x0000B7AB
		internal bool c()
		{
			return this.f != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.AddressCheck.EmailAddressValidator.DataReceived" /> event.
		/// <seealso cref="E:MailBee.AddressCheck.EmailAddressValidator.DataReceived" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x0600046B RID: 1131 RVA: 0x0000C7B6 File Offset: 0x0000B7B6
		protected internal void OnDataReceived(DataTransferEventArgs args)
		{
			this.m.bp().a(this.f, this, args);
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0000C7D0 File Offset: 0x0000B7D0
		internal bool a()
		{
			return this.g != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.AddressCheck.EmailAddressValidator.DataSent" /> event.
		/// <seealso cref="E:MailBee.AddressCheck.EmailAddressValidator.DataSent" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x0600046D RID: 1133 RVA: 0x0000C7DB File Offset: 0x0000B7DB
		protected internal void OnDataSent(DataTransferEventArgs args)
		{
			this.m.bp().a(this.g, this, args);
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0000C7F5 File Offset: 0x0000B7F5
		internal bool b()
		{
			return this.h != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verifying" /> event.
		/// <seealso cref="E:MailBee.AddressCheck.EmailAddressValidator.Verifying" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x0600046F RID: 1135 RVA: 0x0000C800 File Offset: 0x0000B800
		protected internal void OnVerifying(VerifyingEventArgs args)
		{
			this.m.bp().a(this.h, this, args);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0000C81A File Offset: 0x0000B81A
		internal bool d()
		{
			return this.i != null;
		}

		/// <summary>
		/// Used by MailBee to raise <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verified" /> event.
		/// <seealso cref="E:MailBee.AddressCheck.EmailAddressValidator.Verified" />
		/// <seealso cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" />
		/// </summary>
		/// <param name="args">The object containing event data.</param>
		/// <remarks>See <see cref="M:MailBee.SmtpMail.Smtp.OnConnected(MailBee.ConnectedEventArgs)" /> method documentation on more information
		/// regarding <i>OnEventName</i> methods in MailBee.</remarks>
		// Token: 0x06000471 RID: 1137 RVA: 0x0000C825 File Offset: 0x0000B825
		protected internal void OnVerified(VerifiedEventArgs args)
		{
			this.m.bp().a(this.i, this, args);
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0000C83F File Offset: 0x0000B83F
		private static void a(string A_0)
		{
			Global.a(typeof(EmailAddressValidator), A_0);
		}

		/// <summary>
		/// Resets the internal state of the component.
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">The component is busy. If you need to abort the currently performed operation, call <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Abort" /> instead.</exception>
		/// <remarks>This method will close any opened connections, and will remove <see cref="P:MailBee.AddressCheck.EmailAddressValidator.IsAborted" />
		/// status if <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Abort" /> method was previously called. Typically, the developer may use this
		/// method to reuse the component after it went into aborted state due to <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Abort" /> method call.</remarks>
		// Token: 0x06000473 RID: 1139 RVA: 0x0000C851 File Offset: 0x0000B851
		public void ResetState()
		{
			this.m.cb();
		}

		/// <summary>
		/// Gets or sets the maximum number of threads MailBee may create during bulk verification of e-mail addresses.
		/// operations.
		/// </summary>
		/// <value>An integer value specifying the maximum number of threads MailBee may create
		/// during e-mail address verification operations, or -1 which specifies the number of threads is not limited.
		/// The default value is 1 (i.e. multi-threading is off).</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><i>value</i> is zero.</exception>
		/// <remarks>Multi-threading greatly increases performance of mass checking of e-mail addresses. The maximum thread
		/// count MailBee can utilize is 60.
		/// <note>Visual Studio 2010 and earlier may hang if you're running a heavily multi-threaded application under the debugger for a long time.
		/// Consider upgrading to Visual Studio 2012 or higher if this happens often. Alternatively, decrease the number of threads when debugging.</note>
		/// </remarks>
		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x0000C85E File Offset: 0x0000B85E
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x0000C86B File Offset: 0x0000B86B
		public int MaxThreadCount
		{
			get
			{
				return this.m.m();
			}
			set
			{
				this.m.a(value);
			}
		}

		/// <summary>
		/// Gets the <see cref="T:MailBee.DnsMX.DnsServerCollection" /> object containing the list of DNS servers
		/// to be used for DNS MX lookup.
		/// <seealso cref="T:MailBee.DnsMX.DnsServer" />
		/// </summary>
		/// <value>The <see cref="T:MailBee.DnsMX.DnsServerCollection" /> object containing the list of DNS servers
		/// to be used for DNS MX lookup.</value>
		/// <remarks>
		/// <para>All e-mail validation levels but <see cref="F:MailBee.AddressCheck.AddressValidationLevel.RegexCheck" /> utilize DNS MX lookup and thus
		/// need some DNS servers (at least one) to operate.</para>
		/// <para>MailBee can auto-detect which DNS servers are available in the system. The developer
		/// can use <see cref="M:MailBee.DnsMX.DnsServerCollection.Autodetect" /> method to retrieve
		/// DNS settings from OS or from the config file.</para>
		/// <para>If multiple DNS servers specified, MailBee will distribute load between the available
		/// DNS servers to improve performance. However, if some servers have lower <see cref="P:MailBee.DnsMX.DnsServer.Priority" />
		/// than others, they will not be tried unless primary servers fail.</para>
		/// </remarks>
		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x0000C879 File Offset: 0x0000B879
		public DnsServerCollection DnsServers
		{
			get
			{
				return this.m.aq();
			}
		}

		/// <summary>
		/// Gets or sets the string to be used as sender when making test connections to SMTP MX servers.
		/// </summary>
		/// <value>The string MailBee will use as MAIL FROM command argument. The default value is "user@domain.com".</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>This property is only used if <see cref="P:MailBee.AddressCheck.EmailAddressValidator.ValidationLevel" /> is <see cref="F:MailBee.AddressCheck.AddressValidationLevel.SendAttempt" />.</remarks>
		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0000C886 File Offset: 0x0000B886
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x0000C88E File Offset: 0x0000B88E
		public string MailFrom
		{
			get
			{
				return this.j;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				this.j = value;
			}
		}

		/// <summary>
		/// Gets or sets the regular expression to check syntax of e-mail addresses.
		/// </summary>
		/// <value>The string which represents the regular expression. The default value is <c>"^(([\w-]+['\.])+[\w-]+|([\w-]+))@((([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])){1}|([a-zA-Z0-9]+[\w-]*\.)+[a-zA-Z]{2,9})$"</c>.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>This property is used in all modes of e-mail address verification
		/// (because <see cref="F:MailBee.AddressCheck.AddressValidationLevel.RegexCheck" /> is the minimum level of verification, and all other levels include it as well).</remarks>
		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x0000C8A2 File Offset: 0x0000B8A2
		// (set) Token: 0x0600047A RID: 1146 RVA: 0x0000C8AA File Offset: 0x0000B8AA
		public string RegexPattern
		{
			get
			{
				return this.k;
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				this.k = value;
			}
		}

		/// <summary>
		/// Gets or sets the level of deepness of e-mail address verification.
		/// </summary>
		/// <value>The value which tells MailBee which checks to do in order to validate an e-mail address. The default value is
		/// <see cref="F:MailBee.AddressCheck.AddressValidationLevel.SendAttempt" /> (maximum level of verification).</value>
		// Token: 0x1700027D RID: 637
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x0000C8BE File Offset: 0x0000B8BE
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x0000C8C6 File Offset: 0x0000B8C6
		public AddressValidationLevel ValidationLevel
		{
			get
			{
				return this.l;
			}
			set
			{
				this.l = value;
			}
		}

		/// <summary>
		/// Gets or sets the domain string to use as an argument of HELO or EHLO commands when making test connections to SMTP MX servers.
		/// </summary>
		/// <value>The EHLO/HELO argument which should be the public host name of the machine making connection to the SMTP MX server,
		/// or an empty string which tells MailBee to use the local IP address or the host name of that machine.
		/// The default value is an empty string.</value>
		/// <remarks>This property is only used if <see cref="P:MailBee.AddressCheck.EmailAddressValidator.ValidationLevel" /> is <see cref="F:MailBee.AddressCheck.AddressValidationLevel.SmtpConnection" /> or <see cref="F:MailBee.AddressCheck.AddressValidationLevel.SendAttempt" />.</remarks>
		// Token: 0x1700027E RID: 638
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x0000C8CF File Offset: 0x0000B8CF
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x0000C8E1 File Offset: 0x0000B8E1
		public string HelloDomain
		{
			get
			{
				return this.m.aa().HelloDomain;
			}
			set
			{
				this.m.aa().HelloDomain = value;
			}
		}

		/// <summary>
		/// Gets or sets the amount of time (in milliseconds) the component will wait for a response from the SMTP MX server.
		/// </summary>
		/// <value>The amount of time (in milliseconds) the component will wait for data to be received from the server
		/// before returning an error. The default value is <see cref="P:MailBee.Global.DefaultTimeout" />.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is negative.</exception>
		/// <remarks>If you need to adjust timeouts of DNS MX lookup operations as well, set <see cref="P:MailBee.DnsMX.DnsServer.UdpTimeout" /> value
		/// for every DNS server in <see cref="P:MailBee.AddressCheck.EmailAddressValidator.DnsServers" /> collection.</remarks>
		// Token: 0x1700027F RID: 639
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x0000C8F4 File Offset: 0x0000B8F4
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x0000C906 File Offset: 0x0000B906
		public int SmtpTimeout
		{
			get
			{
				return this.m.aa().Timeout;
			}
			set
			{
				if (value < 0)
				{
					throw new MailBeeInvalidArgumentException(23);
				}
				this.m.aa().Timeout = value;
			}
		}

		/// <summary>
		/// Gets or sets whether to use commands pipelining if it's supported by the SMTP MX server.
		/// </summary>
		/// <value>A <see cref="T:System.Boolean" /> value which specifies whether to join
		/// SMTP commands in batches if the server supports <i>PIPELINING</i> extension. The default value is <see cref="P:MailBee.Global.Pipelining" />.</value>
		/// <remarks>
		/// ESMTP PIPELINING extension may provide a slight performance benefit as both the sender (MAIL FROM command) and recipient (RCPT TO)
		/// are submitted within the same data chunk (one round-trip to the server instead of two). If the server does not support pipelining, this value is ignored.
		/// </remarks>
		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x0000C925 File Offset: 0x0000B925
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x0000C937 File Offset: 0x0000B937
		public bool Pipelining
		{
			get
			{
				return this.m.aa().Pipelining;
			}
			set
			{
				this.m.aa().Pipelining = value;
			}
		}

		/// <summary>
		/// Gets or sets the local end point which will be used when connecting to SMTP MX servers.
		/// </summary>
		/// <value>A reference to the local end point to be used when connecting to SMTP MX servers, or a null reference
		/// (<b>Nothing</b> in Visual Basic) if the local end point should be assigned automatically. The default value is a null reference.</value>
		/// <remarks>
		/// If the computer running MailBee has multiple IP addresses assigned (for instance, it has several network adapters installed),
		/// you can set this property to the IP address and port which should be used for outbound connections. See <see cref="M:System.Net.Sockets.Socket.Bind(System.Net.EndPoint)" />
		/// and <see cref="P:System.Net.Sockets.Socket.LocalEndPoint" /> topics for more information.
		/// </remarks>
		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x0000C94A File Offset: 0x0000B94A
		// (set) Token: 0x06000484 RID: 1156 RVA: 0x0000C95C File Offset: 0x0000B95C
		public EndPoint LocalEndPoint
		{
			get
			{
				return this.m.aa().LocalEndPoint;
			}
			set
			{
				this.m.aa().LocalEndPoint = value;
			}
		}

		/// <overloads>Verifies one or more e-mail addresses for correct syntax and, optionally, for existence.</overloads>
		/// <summary>
		/// Validates a single e-mail address for correct syntax and, optionally, checks it for existence.
		/// </summary>
		/// <param name="email">The e-mail address to check. Must be somewhat like "user@domain.com".</param>
		/// <returns><see cref="F:MailBee.AddressCheck.AddressValidationLevel.OK" /> if the validation succeeded, or the particular validation level
		/// at which the verification failed.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="email" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic) or <see cref="P:MailBee.AddressCheck.EmailAddressValidator.DnsServers" /> collection is empty.</exception>
		/// <exception cref="T:MailBee.MailBeeUserAbortException">The user code has aborted the component with <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Abort" /> method.</exception>
		/// <remarks>This overload does not raise <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verifying" /> and <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verified" /> events.</remarks>
		/// <example>
		/// This sample verifies a single e-mail address.
		/// <code lang="C#">
		/// // To use the code below, import MailBee namespaces at the top of your code.
		/// using MailBee;
		/// using MailBee.AddressCheck;
		///
		/// // The actual code (put it into a method of your class)
		///
		/// EmailAddressValidator valid = new EmailAddressValidator();
		/// valid.Log.Enabled = true;
		/// valid.Log.Filename = @"C:\Temp\log.txt";
		/// valid.DnsServers.Autodetect();
		/// Console.WriteLine(valid.Verify("jdoe@company.com").ToString());
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespaces at the top of your code.
		/// Imports MailBee
		/// Imports MailBee.AddressCheck
		///
		/// ' The actual code (put it into a method of your class)
		///
		/// Dim valid = New EmailAddressValidator
		/// valid.Log.Enabled = True
		/// valid.Log.Filename = "C:\Temp\log.txt"
		/// valid.DnsServers.Autodetect()
		/// Console.WriteLine(valid.Verify("jdoe@company.com").ToString())
		/// </code>
		/// </example>
		// Token: 0x06000485 RID: 1157 RVA: 0x0000C970 File Offset: 0x0000B970
		public AddressValidationLevel Verify(string email)
		{
			if (email == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			if (!Regex.IsMatch(email, this.k))
			{
				return AddressValidationLevel.RegexCheck;
			}
			if (this.l > AddressValidationLevel.RegexCheck)
			{
				return this.m.a(true, this.j, email, this.l);
			}
			return AddressValidationLevel.OK;
		}

		/// <summary>
		/// Converts a string array into <see cref="T:System.Data.DataTable" /> containing a single column named "email".
		/// </summary>
		/// <param name="emails">The strings to be put into the resulting data table.</param>
		/// <returns>The data table containing all the strings from the given array put under the "email" column.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="emails" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>
		/// This method is helpful if you need to pass a string array to <see cref="M:MailBee.AddressCheck.EmailAddressValidator.BeginVerify(System.Data.DataTable,System.Data.IDataReader,System.String,System.AsyncCallback,System.Object)" /> asynchronous method which accepts
		/// only <see cref="T:System.Data.DataTable" /> as input.
		/// At the same time, normal version of <b>Verify</b> method already has <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Verify(System.String[])" /> overload which accepts
		/// string arrays directly.</remarks>
		/// <example>The sample below is actually exerpt from MailBee.NET Objects source code which contains the essential parts of
		/// <see cref="M:MailBee.AddressCheck.EmailAddressValidator.ArrayToDataTable(System.String[])" /> method. You can use it as a template to copy-paste and edit if you need to populate <see cref="T:System.Data.DataTable" />
		/// from other sources (like collections, lists or whatever).
		/// <code lang="C#">
		/// public DataTable ArrayToDataTable(string[] emails)
		/// {
		/// 	DataTable workTable = new DataTable();
		/// 	workTable.Columns.Add("email", typeof(string));
		/// 	foreach (string email in emails)
		/// 	{
		/// 		DataRow row = workTable.NewRow();
		/// 		row["email"] = email;
		/// 		workTable.Rows.Add(row);
		/// 	}
		/// 	return workTable;
		/// }
		/// </code>
		/// <code lang="VB">
		/// Public Function ArrayToDataTable(ByVal emails As String()) As DataTable
		/// 	Dim workTable As New DataTable
		/// 	workTable.Columns.Add("email", GetType(String))
		/// 	For Each email As String In emails
		/// 		Dim row As DataRow = workTable.NewRow()
		/// 		row("email") = email
		/// 		workTable.Rows.Add(row)
		/// 	Next
		/// 	Return workTable
		/// End Function
		/// </code>
		/// </example>
		// Token: 0x06000486 RID: 1158 RVA: 0x0000C9BC File Offset: 0x0000B9BC
		public DataTable ArrayToDataTable(string[] emails)
		{
			if (emails == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("email", typeof(string));
			foreach (string text in emails)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["email"] = text;
				dataTable.Rows.Add(dataRow);
			}
			return dataTable;
		}

		/// <summary>
		/// Validates e-mail addresses in the string array given.
		/// </summary>
		/// <param name="emails">The array containing the e-mail addresses to check for syntax and, optionally, for existence.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="emails" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic) or <see cref="P:MailBee.AddressCheck.EmailAddressValidator.DnsServers" /> collection is empty.</exception>
		/// <exception cref="T:MailBee.MailBeeUserAbortException">The user code has aborted the component with <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Abort" /> method.</exception>
		/// <remarks>
		/// <para>To analyze the results, subscribe to <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verified" /> event. To implement blacklist or whitelist, subscribe to <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verifying" /> event.</para>
		/// <para>For more info and tutorials, refer to <a href="getting_started_with_address_validator.html">Getting started with Address Validator</a> guide.</para>
		/// </remarks>
		/// <example>
		/// This sample verifies a bulk of 3 addresses. Multi-threading is not used. To activate multi-threading, set <see cref="P:MailBee.AddressCheck.EmailAddressValidator.MaxThreadCount" /> property.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.AddressCheck;
		/// class Program
		/// {
		/// 	// This method will be executed for each e-mail address in the bulk,
		/// 	// whenever it gets verified, with either positive or negative result.
		/// 	private static void valid_Verified(object sender, VerifiedEventArgs e)
		/// 	{
		/// 		Console.WriteLine("*** Verified ***");
		/// 		Console.WriteLine("Email: " + e.Email);
		/// 		Console.WriteLine("Result: " + e.Result.ToString());
		/// 		if (e.Reason != null)
		/// 		{
		/// 			Console.WriteLine("Reason: " + e.Reason.Message);
		/// 		}
		/// 		Console.WriteLine();
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		EmailAddressValidator valid = new EmailAddressValidator("MN110-0123456789ABCDEF-0123");
		///
		/// 		// To perform DNS MX lookup queries, we need some DNS servers for that.
		/// 		valid.DnsServers.Autodetect();
		///
		/// 		// Logging into a file is not required for the component to work
		/// 		// but helpful for debugging and understanding things under the hood.
		/// 		valid.Log.Enabled = true;
		/// 		valid.Log.Filename = @"C:\Temp\log.txt";
		/// 		valid.Log.Clear();
		///
		/// 		// Subscribe to event.
		/// 		valid.Verified += new VerifiedEventHandler(valid_Verified);
		///
		/// 		// Populate an array with some e-mails. You can also use DataTable as a source.
		/// 		string[] emails = new string[] { "jdoe@company.com", "bob@example.com", "alice@domain.com" };
		///
		/// 		// Run the verification in single-threaded mode.
		/// 		valid.Verify(emails);
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.AddressCheck
		///
		/// Class Program
		/// 	' This method will be executed for each e-mail address in the bulk,
		/// 	' whenever it gets verified, with either positive or negative result.
		/// 	Private Shared Sub valid_Verified(ByVal sender As Object, ByVal e As VerifiedEventArgs)
		/// 		Console.WriteLine("*** Verified ***")
		/// 		Console.WriteLine(("Email: " &amp; e.Email))
		/// 		Console.WriteLine(("Result: " &amp; e.Result.ToString))
		/// 		If (Not (e.Reason) Is Nothing) Then
		/// 			Console.WriteLine(("Reason: " &amp; e.Reason.Message))
		/// 		End If
		/// 		Console.WriteLine()
		/// 	End Sub
		///
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim valid As EmailAddressValidator = New EmailAddressValidator("MN110-0123456789ABCDEF-0123")
		///
		/// 		' To perform DNS MX lookup queries, we need some DNS servers for that.
		/// 		valid.DnsServers.Autodetect()
		///
		/// 		' Logging into a file is not required for the component to work
		/// 		' but helpful for debugging and understanding things under the hood.
		/// 		valid.Log.Enabled = True
		/// 		valid.Log.Filename = "C:\Temp\log.txt"
		/// 		valid.Log.Clear()
		///
		/// 		' Subscribe to event.
		/// 		AddHandler valid.Verified, AddressOf valid_Verified
		///
		/// 		' Populate an array with some e-mails. You can also use DataTable as a source.
		/// 		Dim emails() As String = New String() {"jdoe@company.com", "bob@example.com", "alice@domain.com"}
		///
		/// 		' Run the verification in single-threaded mode.
		/// 		valid.Verify(emails)
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000487 RID: 1159 RVA: 0x0000CA2C File Offset: 0x0000BA2C
		public void Verify(string[] emails)
		{
			this.Verify(this.ArrayToDataTable(emails), "email");
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0000CA40 File Offset: 0x0000BA40
		private void a(DataTable A_0, IDataReader A_1, string A_2)
		{
			int num = -1;
			if (A_2 == null || A_2 == string.Empty)
			{
				throw new MailBeeInvalidArgumentException(22);
			}
			if (A_0 != null)
			{
				DataColumn dataColumn = A_0.Columns[A_2];
				if (dataColumn == null || dataColumn.DataType != typeof(string))
				{
					throw new MailBeeInvalidArgumentException(20);
				}
			}
			else
			{
				if (A_1 == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				try
				{
					num = A_1.GetOrdinal(A_2);
				}
				catch (ArgumentException)
				{
					throw new MailBeeInvalidArgumentException(20);
				}
				if (A_1.GetFieldType(num) != typeof(string))
				{
					throw new MailBeeInvalidArgumentException(20);
				}
			}
			if (this.m.aq().Count == 0)
			{
				throw new MailBeeInvalidArgumentException(212);
			}
			this.m.s().Clear();
			this.m.ar().Clear();
			this.m.a(null, this.j, new EmailAddressCollection("##" + A_2 + "##"), A_0, null, A_1, this.l > AddressValidationLevel.DnsQuery, this.l > AddressValidationLevel.SmtpConnection, false, this.l, A_2, num, new Regex(this.k), false, false);
		}

		/// <summary>
		/// Validates e-mail addresses in the data table given.
		/// </summary>
		/// <param name="emails">The data table, in <paramref name="columnName" /> column containing the e-mail addresses to check for syntax and, optionally, for existence.</param>
		/// <param name="columnName">The name of column in the given data table, containing the e-mail addresses.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="emails" /> or <paramref name="columnName" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic), <paramref name="columnName" /> is an empty string, or <see cref="P:MailBee.AddressCheck.EmailAddressValidator.DnsServers" /> collection is empty.</exception>
		/// <exception cref="T:MailBee.MailBeeUserAbortException">The user code has aborted the component with <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Abort" /> method.</exception>
		/// <remarks>
		/// <para>To analyze the results, subscribe to <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verified" /> event. To implement blacklist or whitelist, subscribe to <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verifying" /> event.</para>
		/// <para>For more info and tutorials, refer to <a href="getting_started_with_address_validator.html">Getting started with Address Validator</a> guide.</para>
		/// </remarks>
		/// <example>This sample builds a data table with some e-mail addresses, and verifies them (in real apps, you'll usually get data from database).
		/// For performance sake, multi-threading is in use.
		/// <note>Unlike similar sample in <a href="getting_started_with_address_validator.html#Multithreaded">Getting started with Address Validator</a> guide, the sample below
		/// also shows how to deal with race conditions. The sample below uses <see cref="T:System.IO.StreamWriter" /> class to save results in a file. However, this class
		/// is not thread-safe. In multi-threaded scenario, you can get situation when multiple threads will try to write into the same file. This is not a problem
		/// when MailBee writes from many threads into a single log file (<see cref="P:MailBee.AddressCheck.EmailAddressValidator.Log" /> property) because it's controlled by MailBee. But <see cref="T:System.IO.StreamWriter" /> instance
		/// was created by our own application and needs its own thread synchronizing.</note>
		/// <code lang="C#">
		/// using System;
		/// using System.IO;
		/// using System.Data;
		/// using MailBee;
		/// using MailBee.AddressCheck;
		///
		/// class Program
		/// {
		/// 	private static object syncObject = new object();
		/// 	private static StreamWriter sw;
		///
		/// 	// This method will be executed for each e-mail address in the bulk,
		/// 	// whenever it gets verified, with either positive or negative result.
		/// 	private static void valid_Verified(object sender, VerifiedEventArgs e)
		/// 	{
		/// 		Console.WriteLine("*** Verified ***");
		/// 		Console.WriteLine("Email: " + e.Email);
		/// 		Console.WriteLine("Result: " + e.Result.ToString());
		/// 		if (e.Reason != null)
		/// 		{
		/// 			Console.WriteLine("Reason: " + e.Reason.Message);
		/// 		}
		/// 		Console.WriteLine();
		///
		/// 		try
		/// 		{
		/// 			// This lock guarantees only one thread at a time will execute the guarded section.
		/// 			lock (syncObject)
		/// 			{
		/// 				sw.WriteLine(string.Format("{0}={1}", e.Email, e.Result.ToString()));
		/// 			}
		/// 		}
		/// 		catch (Exception ex)
		/// 		{
		/// 			// This is also important. In multi-threaded mode, crashing due to an exception simply
		/// 			// closes the worker thread and you may never know what really happened. Thus, it's recommended
		/// 			// (at least in debug) to catch all exceptions there and print them out (such as to Console).
		/// 			Console.WriteLine(ex.ToString());
		/// 		}
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		EmailAddressValidator valid = new EmailAddressValidator("MN110-0123456789ABCDEF-0123");
		///
		/// 		// To perform DNS MX lookup queries, we need some DNS servers for that.
		/// 		valid.DnsServers.Autodetect();
		///
		/// 		// Logging into a file is not required for the component to work
		/// 		// but helpful for debugging and understanding things under the hood.
		/// 		// Since this sample is multi-threaded, we also set AddContextInfo option
		/// 		// to make it easier analyze the log (each record will be tagged with a thread ID).
		/// 		valid.Log.Enabled = true;
		/// 		valid.Log.Format = LogFormatOptions.AddContextInfo;
		/// 		valid.Log.Filename = @"C:\Temp\log.txt";
		/// 		valid.Log.Clear();
		///
		/// 		// Subscribe to event.
		/// 		valid.Verified += new VerifiedEventHandler(valid_Verified);
		///
		/// 		// In this sample, we'll build DataTable manually from a string array.
		/// 		string[] emails = new string[10];
		/// 		for (int i = 0; i &lt; emails.Length; i++)
		/// 		{
		/// 			// Make user0@domain0.com, user1@domain1.com, ..., user9@domain9.com.
		/// 			emails[i] = string.Format("user{0}@domain{0}.com", i.ToString());
		/// 		}
		///
		/// 		// In real apps, you'll get data from database. For now, populate data from
		/// 		// string array by putting all the data into a table with one column "email".
		/// 		DataTable data = valid.ArrayToDataTable(emails);
		///
		/// 		// Enable as many threads as possible.
		/// 		valid.MaxThreadCount = -1;
		///
		/// 		using (sw = new StreamWriter(@"C:\Temp\report.txt"))
		/// 		{
		/// 			// Run the verification in multi-threaded mode.
		/// 			valid.Verify(data, "email");
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System.IO
		/// Imports System.Data
		/// Imports MailBee
		/// Imports MailBee.AddressCheck
		///
		/// Class Program
		/// 	Private Shared syncObject As New Object()
		/// 	Private Shared sw As StreamWriter
		///
		/// 	' This method will be executed for each e-mail address in the bulk,
		/// 	' whenever it gets verified, with either positive or negative result.
		/// 	Private Shared Sub valid_Verified(sender As Object, e As VerifiedEventArgs)
		/// 		Console.WriteLine("*** Verified ***")
		/// 		Console.WriteLine("Email: " &amp; e.Email)
		/// 		Console.WriteLine("Result: " &amp; e.Result.ToString())
		/// 		If Not (e.Reason Is Nothing) Then
		/// 			Console.WriteLine("Reason: " &amp; e.Reason.Message)
		/// 		End If
		/// 		Console.WriteLine()
		///
		/// 		Try
		/// 			' This lock guarantees only one thread at a time will execute the guarded section.
		/// 			SyncLock syncObject
		/// 				sw.WriteLine(String.Format("{0}={1}", e.Email, e.Result.ToString()))
		/// 			End SyncLock
		/// 		Catch ex As Exception
		/// 			' This is also important. In multi-threaded mode, crashing due to an exception simply
		/// 			' closes the worker thread and you may never know what really happened. Thus, it's recommended
		/// 			' (at least in debug) to catch all exceptions there and print them out (such as to Console).
		/// 			Console.WriteLine(ex.ToString())
		/// 		End Try
		/// 	End Sub
		///
		/// 	Shared Sub Main(args As String())
		/// 		Dim valid As New EmailAddressValidator("MN110-0123456789ABCDEF-0123")
		///
		/// 		' To perform DNS MX lookup queries, we need some DNS servers for that.
		/// 		valid.DnsServers.Autodetect()
		///
		/// 		' Logging into a file is not required for the component to work
		/// 		' but helpful for debugging and understanding things under the hood.
		/// 		' Since this sample is multi-threaded, we also set AddContextInfo option
		/// 		' to make it easier analyze the log (each record will be tagged with a thread ID).
		/// 		valid.Log.Enabled = True
		/// 		valid.Log.Format = LogFormatOptions.AddContextInfo
		/// 		valid.Log.Filename = "C:\Temp\log.txt"
		/// 		valid.Log.Clear()
		///
		/// 		' Subscribe to event.
		/// 		AddHandler valid.Verified, AddressOf valid_Verified
		///
		/// 		' In this sample, we'll build DataTable manually from a string array.
		/// 		Dim emails As String() = New String(9) {}
		/// 		For i As Integer = 0 To emails.Length - 1
		/// 			' Make user0@domain0.com, user1@domain1.com, ..., user9@domain9.com.
		/// 			emails(i) = String.Format("user{0}@domain{0}.com", i.ToString())
		/// 		Next
		///
		/// 		' In real apps, you'll get data from database. For now, populate data from
		/// 		' string array by putting all the data into a table with one column "email".
		/// 		Dim data As DataTable = valid.ArrayToDataTable(emails)
		///
		/// 		' Enable as many threads as possible.
		/// 		valid.MaxThreadCount = -1
		///
		/// 		sw = New StreamWriter("C:\Temp\report.txt")
		/// 		Try
		/// 			' Run the verification in multi-threaded mode.
		/// 			valid.Verify(data, "email")
		/// 		Finally
		/// 			sw.Close
		/// 		End Try
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x06000489 RID: 1161 RVA: 0x0000CB78 File Offset: 0x0000BB78
		public void Verify(DataTable emails, string columnName)
		{
			this.a(emails, null, columnName);
			this.m.y();
		}

		/// <summary>
		/// Validates e-mail addresses supplied by the data reader.
		/// </summary>
		/// <param name="emails">The data reader, in <paramref name="columnName" /> column containing the e-mail addresses to check for syntax and, optionally, for existence.</param>
		/// <param name="columnName">The name of column in the given data reader, containing the e-mail addresses.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="emails" /> or <paramref name="columnName" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic), <paramref name="columnName" /> is an empty string, or <see cref="P:MailBee.AddressCheck.EmailAddressValidator.DnsServers" /> collection is empty.</exception>
		/// <exception cref="T:MailBee.MailBeeUserAbortException">The user code has aborted the component with <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Abort" /> method.</exception>
		/// <remarks>
		/// <para>To analyze the results, subscribe to <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verified" /> event. To implement blacklist or whitelist, subscribe to <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verifying" /> event.</para>
		/// <para>For more info and tutorials, refer to <a href="getting_started_with_address_validator.html">Getting started with Address Validator</a> guide or
		/// examine <b>AddressValidatorDemo</b> sample project in MailBee.NET Samples folder.</para>
		/// </remarks>
		/// <example>
		/// <para>This sample takes e-mail addresses from 'emails' table contained in an MS SQL Server database, and verifies them. The table must have numeric 'id' and string (such as nvarchar) 'email' fields.</para>
		/// <para>Multi-threading is in use, and the sample works in the way that it's compatible with forward-only database cursors. Despite of many concurrent threads, the code accesses each data row only once
		/// in the sequential order. Once a row has been read, the component remembers the data from it in a temporary storage for later use. Thus, it's safe to advance the data reader and lose the context
		/// of the current record as its data are already cached. The component then exposes the cached data to the application code through event handlers. The sample uses this data to implement blacklisting and whitelisting
		/// and to report 'id' values of all records being processed, to the console. Read <see cref="P:MailBee.AddressCheck.VerifiedEventArgs.DataReader" /> topic for more info on accessing data reader directly or cached data, in event handlers.</para>
		/// <para>The sample does not save the results of verification in the database. See <b>AddressValidatorDemo</b> sample project if you need this, or browse other code snippets in
		/// <a href="getting_started_with_address_validator.html#Results">Getting started with Address Validator</a> guide.</para>
		/// <code lang="C#">
		/// using System;
		/// using System.IO;
		/// using System.Data;
		/// using System.Data.SqlClient;
		/// using MailBee;
		/// using MailBee.AddressCheck;
		///
		/// class Program
		/// {
		/// 	const string SqlDataSource = @"(local)\SQLEXPRESS";
		/// 	const string SqlDatabase = "afterlogic";
		/// 	const string SqlTable = "emails";
		/// 	const string EmailColumn = "email";
		/// 	const string IdColumn = "id";
		///
		/// 	// Set to false to see another method of reading data from data row in event handlers.
		/// 	// Also, when false, it would be much easier to understand the console output as lines
		/// 	// from different threads won't mix. Still, 'id' field should help you understand to
		/// 	// which email address certain output line corresponds, even in multi-threaded mode.
		/// 	const bool EnableMultiThreading = true;
		///
		/// 	static SqlConnection _sqlConnection;
		/// 	static SqlDataReader _dataReader;
		/// 	static SqlCommand _cmd;
		///
		/// 	// Gets the data from SQL database. You must have a table such as the one made by
		/// 	// AddressValidatorDemo sample project, available in "MailBee.NET Objects\Samples\WinForms"
		/// 	// folder of "My Documents" (you can find this folder by clicking "Browse WinForms Samples"
		/// 	// button in "MailBee.NET Start Menu").
		/// 	//
		/// 	// The "emails" table needs to have at least "id" field (numeric) and "email" field
		/// 	// (nvarchar or other string type), and some rows in it.
		/// 	private static void OpenDataReader()
		/// 	{
		/// 		SqlConnectionStringBuilder connStringBuilder = new SqlConnectionStringBuilder();
		/// 		connStringBuilder.DataSource = SqlDataSource;
		/// 		connStringBuilder.InitialCatalog = SqlDatabase;
		///
		/// 		// Change this to use SQL Server authentication.
		/// 		connStringBuilder.IntegratedSecurity = true;
		///
		/// 		// In AddressValidatorDemo, we need MultipleActiveResultSets because we're reading and
		/// 		// writing data in the same SQL connection. But in this sample we don't write anything
		/// 		// to the SQL server. Thus, we don't need MultipleActiveResultSets functionality.
		///
		/// 		// Should you need to write to the database, create separate SqlConnection for that
		/// 		// or uncomment the next line.
		///
		/// 		// connStringBuilder.MultipleActiveResultSets = true;
		///
		/// 		_sqlConnection = new SqlConnection(connStringBuilder.ConnectionString);
		/// 		_sqlConnection.Open();
		/// 		_cmd = _sqlConnection.CreateCommand();
		/// 		_cmd.CommandText = "SELECT * FROM " + SqlTable;
		/// 		_dataReader = _cmd.ExecuteReader();
		/// 	}
		///
		/// 	private static void FreeDataReader()
		/// 	{
		/// 		if (_dataReader != null)
		/// 		{
		/// 			_dataReader.Close();
		/// 			_dataReader = null;
		/// 		}
		/// 		if (_cmd != null)
		/// 		{
		/// 			_cmd.Dispose();
		/// 			_cmd = null;
		/// 		}
		/// 		if (_sqlConnection != null)
		/// 		{
		/// 			_sqlConnection.Close();
		/// 			_sqlConnection = null;
		/// 		}
		/// 	}
		///
		/// 	// This method will be executed for each e-mail address in the bulk,whenever it gets verified.
		/// 	// Those addresses for which we set VerifyIt to 'false' will be skipped from further verification
		/// 	// and Verified event won't occur for them. This is true for both blacklist and whitelist, in either
		/// 	// case we don't need to process the e-mail address deeper if it's already on any of these lists.
		/// 	private static void valid_Verifying(object sender, VerifyingEventArgs e)
		/// 	{
		/// 		try
		/// 		{
		/// 			// See valid_Verified for explanations.
		/// 			int id = (int)e.DataReaderRowValues[0];
		///
		/// 			string idStr = id.ToString();
		///
		/// 			Console.WriteLine(string.Format("{0}: {1} is being checked against blacklist.",
		/// 				idStr, e.Email));
		///
		/// 			if (e.Email.EndsWith("@domain.com"))
		/// 			{
		/// 				// Exclude it from address checking by other methods, and forget it.
		/// 				e.VerifyIt = false;
		/// 				Console.WriteLine(string.Format("{0}: {1} removed due to blacklist hit.", idStr, e.Email));
		/// 			}
		///
		/// 			if (e.Email.EndsWith("@server.com"))
		/// 			{
		/// 				// Exclude it from address checking by other methods, and forget it.
		/// 				e.VerifyIt = false;
		/// 				Console.WriteLine(string.Format("{0}: {1} does not checking as it's on blacklist.",
		/// 					idStr, e.Email));
		/// 			}
		///
		/// 			if (e.VerifyIt)
		/// 			{
		/// 				Console.WriteLine(string.Format("{0}: {1} survived blacklist check and not on whitelist.",
		/// 					idStr, e.Email));
		/// 			}
		/// 			else
		/// 			{
		/// 				Console.WriteLine(string.Format("{0}: {1} skipped from further verification.",
		/// 					idStr, e.Email));
		/// 			}
		/// 		}
		/// 		catch (Exception ex)
		/// 		{
		/// 			// At least for debug purposes, it makes sense to catch all exceptions in
		/// 			// event handlers as uncaught exceptions here don't cause the app to crash.
		/// 			// Without this try/catch, it could be quite hard to understand what went wrong
		/// 			// as you'd see no indication of a problem, the event handler would silently
		/// 			// die in the middle but the app itself would continue.
		/// 			Console.WriteLine(ex.ToString());
		/// 		}
		///
		/// 		if (!EnableMultiThreading)
		/// 		{
		/// 			// See valid_Verified for explanations.
		/// 			Console.WriteLine();
		/// 		}
		/// 	}
		///
		/// 	// All those e-mail addresses which passed Verifying event handler then get validated,
		/// 	// and the validation results (which can be both successful or negative) will be delivered
		/// 	// to the application through Verified event handler.
		/// 	private static void valid_Verified(object sender, VerifiedEventArgs e)
		/// 	{
		/// 		try
		/// 		{
		/// 			int id;
		///
		/// 			if (EnableMultiThreading)
		/// 			{
		/// 				// Demonstrate taking 'id' field. Unlike DataTable, IDataReader does not always permit
		/// 				// access to a data row for more than once (which happens when MailBee reads data from it).
		/// 				// Luckily, MailBee saves the data row it has read, for later use. That's how you can use it.
		/// 				id = (int)e.DataReaderRowValues[0];
		///
		/// 				// Or, if we didn't know that 'id' is column #0, we could find it by name:
		/// 				id = (int)e.DataReaderRowValues[Array.IndexOf(e.DataReaderColumnNames, "id")];
		/// 			}
		/// 			else
		/// 			{
		/// 				// Who said that it's not possible to read from any IDataReader any number of times? Actually,
		/// 				// SqlDataReader allows us to read a current row as many times as we want. The only issue is
		/// 				// that when the app is multi-threaded, another thread may already advance the reader to the
		/// 				// next position and we won't have right data here. But when there is only one thread using
		/// 				// the data reader, it's not a problem to read directly from it.
		/// 				//
		/// 				// Note that it's always safe to use reading from DataReaderRowValues. Just in case if for
		/// 				// some reason your app is single-threaded and for a very special reason you need to access
		/// 				// IDataReader directly, you now know how to do it.
		/// 				id = (int)_dataReader.GetValue(0);
		///
		/// 				// Or by name.
		/// 				id = (int)_dataReader.GetValue(_dataReader.GetOrdinal("id"));
		/// 			}
		///
		/// 			string idStr = id.ToString();
		///
		/// 			// That's where we display the determined validation level at which the process failed, or OK.
		/// 			Console.WriteLine(string.Format("{0}: email={1}, result={2}",
		/// 				idStr, e.Email, e.Result.ToString()));
		///
		/// 			if (e.Reason != null)
		/// 			{
		/// 				Console.WriteLine(string.Format("{0}: Reason is: {1}", idStr, e.Reason.Message));
		/// 			}
		/// 		}
		/// 		catch (Exception ex)
		/// 		{
		/// 			Console.WriteLine(ex.ToString());
		/// 		}
		///
		/// 		if (!EnableMultiThreading)
		/// 		{
		/// 			// Adding empty lines for clarity at the end of an event handler (to visually separate
		/// 			// processing of individual e-mail addresses) makes sense only in single-threaded mode.
		/// 			// When multi-threading is on, output from different thread mixes and makes inserting
		/// 			// empty lines useless.
		/// 			Console.WriteLine();
		/// 		}
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		EmailAddressValidator valid = new EmailAddressValidator("MN110-0123456789ABCDEF-0123");
		///
		/// 		// To perform DNS MX lookup queries, we need some DNS servers for that.
		/// 		valid.DnsServers.Autodetect();
		///
		/// 		// Logging into a file is not required for the component to work
		/// 		// but helpful for debugging and understanding things under the hood.
		/// 		valid.Log.Enabled = true;
		/// 		valid.Log.Filename = @"C:\Temp\log.txt";
		/// 		valid.Log.Clear();
		///
		/// 		// Subscribe to events.
		/// 		valid.Verifying += new VerifyingEventHandler(valid_Verifying);
		/// 		valid.Verified += new VerifiedEventHandler(valid_Verified);
		///
		/// 		if (EnableMultiThreading)
		/// 		{
		/// 			valid.MaxThreadCount = -1;
		/// 		}
		///
		/// 		try
		/// 		{
		/// 			OpenDataReader();
		///
		/// 			// Run the verification in multi-threaded or single-threaded mode
		/// 			// (adjust EnableMultiThreading const to change the mode).
		/// 			valid.Verify(_dataReader, EmailColumn);
		/// 		}
		/// 		finally
		/// 		{
		/// 			FreeDataReader();
		/// 		}
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System.IO
		/// Imports System.Data
		/// Imports System.Data.SqlClient
		/// Imports MailBee
		/// Imports MailBee.AddressCheck
		///
		/// Class Program
		/// 	Const SqlDataSource As String = "(local)\SQLEXPRESS"
		/// 	Const SqlDatabase As String = "afterlogic"
		/// 	Const SqlTable As String = "emails"
		/// 	Const EmailColumn As String = "email"
		/// 	Const IdColumn As String = "id"
		///
		/// 	' Set to false to see another method of reading data from data row in event handlers.
		/// 	' Also, when false, it would be much easier to understand the console output as lines
		/// 	' from different threads won't mix. Still, 'id' field should help you understand to
		/// 	' which email address certain output line corresponds, even in multi-threaded mode.
		/// 	Const EnableMultiThreading As Boolean = True
		///
		/// 	Shared _sqlConnection As SqlConnection
		/// 	Shared _dataReader As SqlDataReader
		/// 	Shared _cmd As SqlCommand
		///
		/// 	' Gets the data from SQL database. You must have a table such as the one made by
		/// 	' AddressValidatorDemo sample project, available in "MailBee.NET Objects\Samples"
		/// 	' folder of "My Documents" (you can find this folder by clicking "Browse WinForms Samples"
		/// 	' button in "MailBee.NET Start Menu").
		/// 	'
		/// 	' The "emails" table needs to have at least "id" field (numeric) and "email" field
		/// 	' (nvarchar or other string type), and some rows in it.
		/// 	Private Shared Sub OpenDataReader()
		/// 		Dim connStringBuilder As New SqlConnectionStringBuilder()
		/// 		connStringBuilder.DataSource = SqlDataSource
		/// 		connStringBuilder.InitialCatalog = SqlDatabase
		///
		/// 		' Change this to use SQL Server authentication.
		/// 		connStringBuilder.IntegratedSecurity = True
		///
		/// 		' In AddressValidatorDemo, we need MultipleActiveResultSets because we're reading and
		/// 		' writing data in the same SQL connection. But in this sample we don't write anything
		/// 		' to the SQL server. Thus, we don't need MultipleActiveResultSets functionality.
		///
		/// 		' Should you need to write to the database, create separate SqlConnection for that
		/// 		' or uncomment the next line.
		///
		/// 		' connStringBuilder.MultipleActiveResultSets = true;
		///
		/// 		_sqlConnection = New SqlConnection(connStringBuilder.ConnectionString)
		/// 		_sqlConnection.Open()
		/// 		_cmd = _sqlConnection.CreateCommand()
		/// 		_cmd.CommandText = "SELECT * FROM " &amp; SqlTable
		/// 		_dataReader = _cmd.ExecuteReader()
		/// 	End Sub
		///
		/// 	Private Shared Sub FreeDataReader()
		/// 		If _dataReader IsNot Nothing Then
		/// 			_dataReader.Close()
		/// 			_dataReader = Nothing
		/// 		End If
		/// 		If _cmd IsNot Nothing Then
		/// 			_cmd.Dispose()
		/// 			_cmd = Nothing
		/// 		End If
		/// 		If _sqlConnection IsNot Nothing Then
		/// 			_sqlConnection.Close()
		/// 			_sqlConnection = Nothing
		/// 		End If
		/// 	End Sub
		///
		/// 	' This method will be executed for each e-mail address in the bulk,whenever it gets verified.
		/// 	' Those addresses for which we set VerifyIt to 'false' will be skipped from further verification
		/// 	' and Verified event won't occur for them. This is true for both blacklist and whitelist, in either
		/// 	' case we don't need to process the e-mail address deeper if it's already on any of these lists.
		/// 	Private Shared Sub valid_Verifying(sender As Object, e As VerifyingEventArgs)
		/// 		Try
		/// 			' See valid_Verified for explanations.
		/// 			Dim id As Integer = CInt(e.DataReaderRowValues(0))
		///
		/// 			Dim idStr As String = id.ToString()
		///
		/// 			Console.WriteLine(String.Format("{0}: {1} is being checked against blacklist.", idStr, e.Email))
		///
		/// 			If e.Email.EndsWith("@domain.com") Then
		/// 				' Exclude it from address checking by other methods, and forget it.
		/// 				e.VerifyIt = False
		/// 				Console.WriteLine(String.Format("{0}: {1} removed due to blacklist hit.", idStr, e.Email))
		/// 			End If
		///
		/// 			If e.Email.EndsWith("@server.com") Then
		/// 				' Exclude it from address checking by other methods, and forget it.
		/// 				e.VerifyIt = False
		/// 				Console.WriteLine(String.Format("{0}: {1} does not checking as it's on blacklist.", idStr, _
		/// 					e.Email))
		/// 			End If
		///
		/// 			If e.VerifyIt Then
		/// 				Console.WriteLine(String.Format("{0}: {1} survived blacklist check and not on whitelist.", _
		/// 					idStr, e.Email))
		/// 			Else
		/// 				Console.WriteLine(String.Format("{0}: {1} skipped from further verification.", idStr, e.Email))
		/// 			End If
		/// 		Catch ex As Exception
		/// 			' At least for debug purposes, it makes sense to catch all exceptions in
		/// 			' event handlers as uncaught exceptions here don't cause the app to crash.
		/// 			' Without this try/catch, it could be quite hard to understand what went wrong
		/// 			' as you'd see no indication of a problem, the event handler would silently
		/// 			' die in the middle but the app itself would continue.
		/// 			Console.WriteLine(ex.ToString())
		/// 		End Try
		///
		/// 		If Not EnableMultiThreading Then
		/// 			' See valid_Verified for explanations.
		/// 			Console.WriteLine()
		/// 		End If
		/// 	End Sub
		///
		/// 	' All those e-mail addresses which passed Verifying event handler then get validated,
		/// 	' and the validation results (which can be both successful or negative) will be delivered
		/// 	' to the application through Verified event handler.
		/// 	Private Shared Sub valid_Verified(sender As Object, e As VerifiedEventArgs)
		/// 		Try
		/// 			Dim id As Integer
		///
		/// 			If EnableMultiThreading Then
		/// 				' Demonstrate taking 'id' field. Unlike DataTable, IDataReader does not always permit
		/// 				' access to a data row for more than once (which happens when MailBee reads data from it).
		/// 				' Luckily, MailBee saves the data row it has read, for later use. That's how you can use it.
		/// 				id = CInt(e.DataReaderRowValues(0))
		///
		/// 				' Or, if we didn't know that 'id' is column #0, we could find it by name:
		/// 				id = CInt(e.DataReaderRowValues(Array.IndexOf(e.DataReaderColumnNames, "id")))
		/// 			Else
		/// 				' Who said that it's not possible to read from any IDataReader any number of times? Actually,
		/// 				' SqlDataReader allows us to read a current row as many times as we want. The only issue is
		/// 				' that when the app is multi-threaded, another thread may already advance the reader to the
		/// 				' next position and we won't have right data here. But when there is only one thread using
		/// 				' the data reader, it's not a problem to read directly from it.
		/// 				'
		/// 				' Note that it's always safe to use reading from DataReaderRowValues. Just in case if for
		/// 				' some reason your app is single-threaded and for a very special reason you need to access
		/// 				' IDataReader directly, you now know how to do it.
		/// 				id = CInt(_dataReader.GetValue(0))
		///
		/// 				' Or by name.
		/// 				id = CInt(_dataReader.GetValue(_dataReader.GetOrdinal("id")))
		/// 			End If
		///
		/// 			Dim idStr As String = id.ToString()
		///
		/// 			' That's where we display the determined validation level at which the process failed, or OK.
		/// 			Console.WriteLine(String.Format("{0}: email={1}, result={2}", idStr, e.Email, e.Result.ToString()))
		///
		/// 			If e.Reason IsNot Nothing Then
		/// 				Console.WriteLine(String.Format("{0}: Reason is: {1}", idStr, e.Reason.Message))
		/// 			End If
		/// 		Catch ex As Exception
		/// 			Console.WriteLine(ex.ToString())
		/// 		End Try
		///
		/// 		If Not EnableMultiThreading Then
		/// 			' Adding empty lines for clarity at the end of an event handler (to visually separate
		/// 			' processing of individual e-mail addresses) makes sense only in single-threaded mode.
		/// 			' When multi-threading is on, output from different thread mixes and makes inserting
		/// 			' empty lines useless.
		/// 			Console.WriteLine()
		/// 		End If
		/// 	End Sub
		///
		/// 	Shared Sub Main(args As String())
		/// 		Dim valid As New EmailAddressValidator("MN110-0123456789ABCDEF-0123")
		///
		/// 		' To perform DNS MX lookup queries, we need some DNS servers for that.
		/// 		valid.DnsServers.Autodetect()
		///
		/// 		' Logging into a file is not required for the component to work
		/// 		' but helpful for debugging and understanding things under the hood.
		/// 		valid.Log.Enabled = True
		/// 		valid.Log.Filename = "C:\Temp\log.txt"
		/// 		valid.Log.Clear()
		///
		/// 		' Subscribe to events.
		/// 		AddHandler valid.Verifying, New VerifyingEventHandler(AddressOf valid_Verifying)
		/// 		AddHandler valid.Verified, New VerifiedEventHandler(AddressOf valid_Verified)
		///
		/// 		If EnableMultiThreading Then
		/// 			valid.MaxThreadCount = -1
		/// 		End If
		///
		/// 		Try
		/// 			OpenDataReader()
		///
		/// 			' Run the verification in multi-threaded or single-threaded mode
		/// 			' (adjust EnableMultiThreading const to change the mode).
		/// 			valid.Verify(_dataReader, EmailColumn)
		/// 		Finally
		/// 			FreeDataReader()
		/// 		End Try
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x0600048A RID: 1162 RVA: 0x0000CB8F File Offset: 0x0000BB8F
		public void Verify(IDataReader emails, string columnName)
		{
			this.a(null, emails, columnName);
			this.m.y();
		}

		/// <summary>
		/// Begins an asynchronous request for verifying a bulk of e-mails addresses.
		/// </summary>
		/// <param name="emailsAsTable">The data table, in <paramref name="columnName" /> column containing the e-mail addresses to check for syntax and, optionally, for existence. Either <paramref name="emailsAsTable" /> or <paramref name="emailsAsReader" /> must be set.</param>
		/// <param name="emailsAsReader">The alternate data source if the application supplies data through <see cref="T:System.Data.IDataReader" /> rather than <see cref="T:System.Data.DataTable" />.</param>
		/// <param name="columnName">The name of column in the given data table or data reader, containing the e-mail addresses.</param>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate. You can leave it a null reference
		/// (<b>Nothing</b> in Visual Basic) if you do not use callbacks.</param>
		/// <param name="state">An object that contains state information for this request.
		/// You can leave it a null reference (<b>Nothing</b> in Visual Basic).</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous verification of e-mail addresses.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">Both <paramref name="emailsAsTable" /> and <paramref name="emailsAsTable" /> are a null reference
		/// (<b>Nothing</b> in Visual Basic), or <paramref name="columnName" /> is a null reference or an empty string, or <see cref="P:MailBee.AddressCheck.EmailAddressValidator.DnsServers" /> collection is empty.</exception>
		/// <remarks>
		/// <note>New applications (.NET 4.5+) should use async/await methods instead. The are more efficient and easier to use.</note>
		/// <para>If you set both <paramref name="emailsAsTable" /> and <paramref name="emailsAsReader" />, <paramref name="emailsAsReader" /> will be ignored.</para>
		/// <para>If you have a string array of e-mails rather than a <see cref="T:System.Data.DataTable" />, you can use <see cref="M:MailBee.AddressCheck.EmailAddressValidator.ArrayToDataTable(System.String[])" /> method
		/// to make conversion prior to calling this method.</para></remarks>
		/// <example>
		/// <para>This WinForms sample demonstrates using async e-mail verification process.</para>
		/// <para>To run it, you'll need to create a WinForm app, put button1 on the form, in Form1 properties click FormClosed event to create its handler, click button1 to create its handler, then replace the Form1.cs/Form1.vb with the code below.
		/// C#-specific: the sample below is not wrapped into any namespace so you'll need to remove wrapping namespace from Form1.Designer.cs as well.</para>
		/// <para>This sample also highlights some interesting aspects of multi-threaded and async programming of WinForms apps which are not directly related to MailBee
		/// but can help beginner progammers avoid common pitfalls.</para>
		/// <code lang="C#">
		/// using System;
		/// using System.ComponentModel;
		/// using System.Data;
		/// using System.Drawing;
		/// using System.Text;
		/// using System.Windows.Forms;
		/// using System.IO;
		/// using MailBee;
		/// using MailBee.AddressCheck;
		///
		/// public partial class Form1 : Form
		/// {
		/// 	public Form1()
		/// 	{
		/// 		InitializeComponent();
		/// 	}
		///
		/// 	private EmailAddressValidator valid = null;
		/// 	private StreamWriter sw = null;
		///
		/// 	// This method will be executed for each e-mail address in the bulk,
		/// 	// whenever it gets verified, with either positive or negative result.
		/// 	private void valid_Verified(object sender, VerifiedEventArgs e)
		/// 	{
		/// 		try
		/// 		{
		/// 			// Note that unlike Console version of this sample, which can be found in the documentation on
		/// 			// EmailAddressValidator.Verify(DataTable, string) method, we're not using lock here. This is
		/// 			// because in WinForms apps events are raised on a single thread (message loop thread), and this
		/// 			// eliminates the need to synchronize threads. If we were using Console or ASP.NET app, lock
		/// 			// (SyncLock in VB) would be required. Also, it's required if instead of using Verified event,
		/// 			// you inherited EmailAddressValidator class and overrided OnVerified method (such methods can
		/// 			// execute on any thread).
		/// 			sw.WriteLine(string.Format("{0}={1}", e.Email, e.Result.ToString()));
		/// 		}
		/// 		catch (Exception ex)
		/// 		{
		/// 			// This is also important. In multi-threaded mode, crashing due to an exception simply
		/// 			// closes the worker thread and you may never know what really happened. Thus, it's recommended
		/// 			// (at least in debug) to catch all exceptions there and print them out (here, alert window).
		/// 			MessageBox.Show(ex.ToString());
		/// 		}
		/// 	}
		///
		/// 	// As it's not allowed to make changes to UI (such as to update button text) directly in the callback
		/// 	// (it's Windows limitation) we need to dispatch the call to the message loop thread.
		/// 	private delegate void UpdateUserInterfaceDelegate();
		/// 	private void UpdateUserInterface()
		/// 	{
		/// 		button1.Text = "Done";
		/// 	}
		///
		/// 	// This callback is executed when all addresses have been verified and all threads have been completed.
		/// 	private void VerifyCallback(IAsyncResult result)
		/// 	{
		/// 		try
		/// 		{
		/// 			// Callbacks can execute on any thread (see the comment in valid_Verified why this can be
		/// 			// important). However, we have only one callback, and it does not compete with other callbacks
		/// 			// for accessing thread-unsafe resources. If we had the code which can run multiple callbacks
		/// 			// simultaneously and the callback included the code used some shared resource (like the same
		/// 			// file to write to) we had to guard that code with lock (SyncLock in VB) in that case.
		/// 			valid.EndVerify();
		///
		/// 			// Another problem of callback's execution on any thread is that we cannot update user interface
		/// 			// from a callback. User interface updates must occur only on the main thread (message loop).
		/// 			// To workaround this, we're using Invoke which executes UI update on the message loop thread.
		/// 			Invoke(new UpdateUserInterfaceDelegate(UpdateUserInterface), null);
		/// 		}
		/// 		catch (MailBeeUserAbortException)
		/// 		{
		/// 			sw.WriteLine("Aborted by user");
		/// 		}
		/// 		finally
		/// 		{
		/// 			sw.Close();
		/// 		}
		/// 	}
		///
		/// 	private void Form1_FormClosed(object sender, FormClosedEventArgs e)
		/// 	{
		/// 		if (valid != null)
		/// 		{
		/// 			// If the user wants to cancel and closes the app, abort things.
		/// 			valid.Abort();
		/// 		}
		/// 	}
		///
		/// 	private void button1_Click(object sender, EventArgs e)
		/// 	{
		/// 		if (valid != null &amp;&amp; valid.IsBusy)
		/// 		{
		/// 			// No re-entrance while working.
		/// 			MessageBox.Show("Busy!");
		/// 			return;
		/// 		}
		///
		/// 		button1.Text = "Busy";
		/// 		valid = new EmailAddressValidator("MN110-0123456789ABCDEF-0123");
		///
		/// 		// To perform DNS MX lookup queries, we need some DNS servers for that.
		/// 		valid.DnsServers.Autodetect();
		///
		/// 		// Logging into a file is not required for the component to work
		/// 		// but helpful for debugging and understanding things under the hood.
		/// 		// Since this sample is multi-threaded, we also set AddContextInfo option
		/// 		// to make it easier analyze the log (each record will be tagged with a thread ID).
		/// 		valid.Log.Enabled = true;
		/// 		valid.Log.Format = LogFormatOptions.AddContextInfo;
		/// 		valid.Log.Filename = @"C:\Temp\log.txt";
		/// 		valid.Log.Clear();
		///
		/// 		// Subscribe to event.
		/// 		valid.Verified += new VerifiedEventHandler(valid_Verified);
		///
		/// 		// In this sample, we'll build DataTable manually from a string array.
		/// 		string[] emails = new string[10];
		/// 		for (int i = 0; i &lt; emails.Length; i++)
		/// 		{
		/// 			// Make user0@domain0.com, user1@domain1.com, ..., user9@domain9.com.
		/// 			emails[i] = string.Format("user{0}@domain{0}.com", i.ToString());
		/// 		}
		///
		/// 		// In real apps, you'll get data from database. For now, populate data from
		/// 		// string array by putting all the data into a table with one column "email".
		/// 		DataTable data = valid.ArrayToDataTable(emails);
		///
		/// 		// Enable as many threads as possible.
		/// 		valid.MaxThreadCount = -1;
		///
		/// 		sw = new StreamWriter(@"C:\Temp\report.txt");
		///
		/// 		// Run the verification in multi-threaded mode, asynchronously.
		/// 		valid.BeginVerify(data, null, "email", new AsyncCallback(VerifyCallback), null);
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System.IO
		/// Imports System.Data
		/// Imports MailBee
		/// Imports MailBee.AddressCheck
		///
		/// Public Class Form1
		/// 	Private valid As EmailAddressValidator = Nothing
		/// 	Private sw As StreamWriter = Nothing
		///
		/// 	' This method will be executed for each e-mail address in the bulk,
		/// 	' whenever it gets verified, with either positive or negative result.
		/// 	Private Sub valid_Verified(ByVal sender As Object, ByVal e As VerifiedEventArgs)
		/// 		Try
		/// 			' Note that unlike Console version of this sample, which can be found in the documentation on
		/// 			' EmailAddressValidator.Verify(DataTable, string) method, we're not using lock here. This is
		/// 			' because in WinForms apps events are raised on a single thread (message loop thread), and this
		/// 			' eliminates the need to synchronize threads. If we were using Console or ASP.NET app, lock
		/// 			' (SyncLock in VB) would be required. Also, it's required if instead of using Verified event,
		/// 			' you inherited EmailAddressValidator class and overrided OnVerified method (such methods can
		/// 			' execute on any thread).
		/// 			sw.WriteLine(String.Format("{0}={1}", e.Email, e.Result.ToString()))
		/// 		Catch ex As Exception
		/// 			' This is also important. In multi-threaded mode, crashing due to an exception simply
		/// 			' closes the worker thread and you may never know what really happened. Thus, it's recommended
		/// 			' (at least in debug) to catch all exceptions there and print them out (here, alert window).
		/// 			MessageBox.Show(ex.ToString())
		/// 		End Try
		/// 	End Sub
		///
		/// 	' As it's not allowed to make changes to UI (such as to update button text) directly in the callback
		/// 	' (it's Windows limitation) we need to dispatch the call to the message loop thread.
		/// 	Private Delegate Sub UpdateUserInterfaceDelegate()
		/// 	Private Sub UpdateUserInterface()
		/// 		Button1.Text = "Done"
		/// 	End Sub
		///
		/// 	' This callback is executed when all addresses have been verified and all threads have been completed.
		/// 	Private Sub VerifyCallback(ByVal result As IAsyncResult)
		/// 		Try
		/// 			' Callbacks can execute on any thread (see the comment in valid_Verified why this can be
		/// 			' important). However, we have only one callback, and it does not compete with other callbacks
		/// 			' for accessing thread-unsafe resources. If we had the code which can run multiple callbacks
		/// 			' simultaneously and the callback included the code used some shared resource (like the same
		/// 			' file to write to) we had to guard that code with lock (SyncLock in VB) in that case.
		/// 			valid.EndVerify()
		///
		/// 			' Another problem of callback's execution on any thread is that we cannot update user interface
		/// 			' from a callback. User interface updates must occur only on the main thread (message loop).
		/// 			' To workaround this, we're using Invoke which executes UI update on the message loop thread.
		/// 			Invoke(New UpdateUserInterfaceDelegate(AddressOf UpdateUserInterface), Nothing)
		/// 		Catch generatedExceptionName As MailBeeUserAbortException
		/// 			sw.WriteLine("Aborted by user")
		/// 		Finally
		/// 			sw.Close()
		/// 		End Try
		/// 	End Sub
		///
		/// 	Private Sub Form1_FormClosed_1(ByVal sender As System.Object, _
		/// 	 ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
		/// 		If Not (valid Is Nothing) Then
		/// 			' If the user wants to cancel and closes the app, abort things.
		/// 			valid.Abort()
		/// 		End If
		/// 	End Sub
		///
		/// 	Private Sub Button1_Click_1(ByVal sender As System.Object, _
		/// 	 ByVal e As System.EventArgs) Handles Button1.Click
		/// 		If Not (valid Is Nothing) AndAlso valid.IsBusy Then
		/// 			' No re-entrance while working.
		/// 			MessageBox.Show("Busy!")
		/// 			Return
		/// 		End If
		///
		/// 		Button1.Text = "Busy"
		/// 		valid = New EmailAddressValidator("MN110-0123456789ABCDEF-0123")
		///
		/// 		' To perform DNS MX lookup queries, we need some DNS servers for that.
		/// 		valid.DnsServers.Autodetect()
		///
		/// 		' Logging into a file is not required for the component to work
		/// 		' but helpful for debugging and understanding things under the hood.
		/// 		' Since this sample is multi-threaded, we also set AddContextInfo option
		/// 		' to make it easier analyze the log (each record will be tagged with a thread ID).
		/// 		valid.Log.Enabled = True
		/// 		valid.Log.Format = LogFormatOptions.AddContextInfo
		/// 		valid.Log.Filename = "C:\Temp\log.txt"
		/// 		valid.Log.Clear()
		///
		/// 		' Subscribe to event.
		/// 		AddHandler valid.Verified, AddressOf valid_Verified
		///
		/// 		' In this sample, we'll build DataTable manually from a string array.
		/// 		Dim emails As String() = New String(9) {}
		/// 		For i As Integer = 0 To emails.Length - 1
		/// 			' Make user0@domain0.com, user1@domain1.com, ..., user9@domain9.com.
		/// 			emails(i) = String.Format("user{0}@domain{0}.com", i.ToString())
		/// 		Next
		///
		/// 		' In real apps, you'll get data from database. For now, populate data from
		/// 		' string array by putting all the data into a table with one column "email".
		/// 		Dim data As DataTable = valid.ArrayToDataTable(emails)
		///
		/// 		' Enable as many threads as possible.
		/// 		valid.MaxThreadCount = -1
		///
		/// 		sw = New StreamWriter("C:\Temp\report.txt")
		///
		/// 		' Run the verification in multi-threaded mode, asynchronously.
		/// 		valid.BeginVerify(data, Nothing, "email", New AsyncCallback(AddressOf VerifyCallback), Nothing)
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x0600048B RID: 1163 RVA: 0x0000CBA6 File Offset: 0x0000BBA6
		[Obsolete("This method is obsolete in .NET 4.5+. Use VerifyAsync instead.")]
		public IAsyncResult BeginVerify(DataTable emailsAsTable, IDataReader emailsAsReader, string columnName, AsyncCallback callback, object state)
		{
			this.a(emailsAsTable, emailsAsReader, columnName);
			return this.m.d(callback, state);
		}

		/// <summary>
		/// Ends the pending asynchronous request for verification of e-mail addresses.
		/// <seealso cref="M:MailBee.AddressCheck.EmailAddressValidator.BeginVerify(System.Data.DataTable,System.Data.IDataReader,System.String,System.AsyncCallback,System.Object)" />
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeUserAbortException">The user code has aborted the component with <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Abort" /> method.</exception>
		// Token: 0x0600048C RID: 1164 RVA: 0x0000CBC0 File Offset: 0x0000BBC0
		public void EndVerify()
		{
			this.m.@as();
		}

		/// <summary>
		/// Occurs when <see cref="T:MailBee.MailBeeException" /> is thrown internally.
		/// </summary>
		/// <remarks>
		/// <para>When MailBee encounters any error, it throws the <see cref="T:MailBee.MailBeeException" />.
		/// However, in most cases MailBee itself traps this exception. For instance,
		/// if connecting to a certain SMTP server or making DNS MX lookup fails for a certain domain,
		/// <see cref="T:MailBee.MailBeeException" /> is thrown and then trapped by MailBee itself,
		/// but no exception will be thrown to the application code. Instead, MailBee understands that the given e-mail address is invalid,
		/// and continues. Such errors are called <i>warnings</i>.</para>
		/// <para><see cref="E:MailBee.AddressCheck.EmailAddressValidator.ErrorOccurred" /> event allows the developer to track both warnings and critical
		/// errors because it's raised for a particular exception even if MailBee will trap this
		/// exception and do not pass it to the application code.</para>
		/// <para>Note that not any occurrence of this event indicates that some e-mail address was considered invalid.
		/// For instance, if test SMTP connection to a primary SMTP MX server of some e-mail domain failed, this will raise
		/// <see cref="E:MailBee.AddressCheck.EmailAddressValidator.ErrorOccurred" /> event. But if this domain has secondary SMTP MX, MailBee will then try it too, and it
		/// the connection succeeds, the e-mail address will be considered OK.</para>
		/// <para>Thus, <see cref="E:MailBee.AddressCheck.EmailAddressValidator.ErrorOccurred" /> event is mainly intended for informational and debugging purposes.</para>
		/// </remarks>
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600048D RID: 1165 RVA: 0x0000CBD0 File Offset: 0x0000BBD0
		// (remove) Token: 0x0600048E RID: 1166 RVA: 0x0000CC08 File Offset: 0x0000BC08
		public event ErrorEventHandler ErrorOccurred
		{
			[CompilerGenerated]
			add
			{
				ErrorEventHandler errorEventHandler = this.d;
				ErrorEventHandler errorEventHandler2;
				do
				{
					errorEventHandler2 = errorEventHandler;
					ErrorEventHandler errorEventHandler3 = (ErrorEventHandler)Delegate.Combine(errorEventHandler2, value);
					errorEventHandler = Interlocked.CompareExchange<ErrorEventHandler>(ref this.d, errorEventHandler3, errorEventHandler2);
				}
				while (errorEventHandler != errorEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				ErrorEventHandler errorEventHandler = this.d;
				ErrorEventHandler errorEventHandler2;
				do
				{
					errorEventHandler2 = errorEventHandler;
					ErrorEventHandler errorEventHandler3 = (ErrorEventHandler)Delegate.Remove(errorEventHandler2, value);
					errorEventHandler = Interlocked.CompareExchange<ErrorEventHandler>(ref this.d, errorEventHandler3, errorEventHandler2);
				}
				while (errorEventHandler != errorEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when an entry is written into the log file (or into the memory buffer
		/// if <see cref="P:MailBee.AddressCheck.EmailAddressValidator.Log">EmailAddressValidator.Log</see>.<see cref="P:MailBee.Logger.MemoryLog" /> is <b>true</b>).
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
		/// even in the <see cref="E:MailBee.AddressCheck.EmailAddressValidator.LogNewEntry" /> event handler itself. This does not cause endless recursion which
		/// would otherwise occur if <see cref="M:MailBee.Logger.WriteLine(System.String)" /> method called in
		/// <see cref="E:MailBee.AddressCheck.EmailAddressValidator.LogNewEntry" /> event handler raised this event again.</note>
		/// </remarks>
		/// <example><see cref="E:MailBee.SmtpMail.Smtp.LogNewEntry" /> sample shows how to use this event for
		/// <see cref="T:MailBee.SmtpMail.Smtp" /> object. For <see cref="T:MailBee.AddressCheck.EmailAddressValidator" />, usage pattern is the same.</example>
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600048F RID: 1167 RVA: 0x0000CC40 File Offset: 0x0000BC40
		// (remove) Token: 0x06000490 RID: 1168 RVA: 0x0000CC78 File Offset: 0x0000BC78
		public event LogNewEntryEventHandler LogNewEntry
		{
			[CompilerGenerated]
			add
			{
				LogNewEntryEventHandler logNewEntryEventHandler = this.e;
				LogNewEntryEventHandler logNewEntryEventHandler2;
				do
				{
					logNewEntryEventHandler2 = logNewEntryEventHandler;
					LogNewEntryEventHandler logNewEntryEventHandler3 = (LogNewEntryEventHandler)Delegate.Combine(logNewEntryEventHandler2, value);
					logNewEntryEventHandler = Interlocked.CompareExchange<LogNewEntryEventHandler>(ref this.e, logNewEntryEventHandler3, logNewEntryEventHandler2);
				}
				while (logNewEntryEventHandler != logNewEntryEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				LogNewEntryEventHandler logNewEntryEventHandler = this.e;
				LogNewEntryEventHandler logNewEntryEventHandler2;
				do
				{
					logNewEntryEventHandler2 = logNewEntryEventHandler;
					LogNewEntryEventHandler logNewEntryEventHandler3 = (LogNewEntryEventHandler)Delegate.Remove(logNewEntryEventHandler2, value);
					logNewEntryEventHandler = Interlocked.CompareExchange<LogNewEntryEventHandler>(ref this.e, logNewEntryEventHandler3, logNewEntryEventHandler2);
				}
				while (logNewEntryEventHandler != logNewEntryEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when data is received from the network.
		/// </summary>
		/// <remarks>
		/// <para>This event is raised when the component receives a response from an SMTP server,
		/// or when a DNS response containing MX lookup results is returned. The developer can use <see cref="P:MailBee.DataTransferEventArgs.Protocol" />
		/// property to determine the protocol of the data just sent.</para>
		/// <note>This event is also raised when zero-length data is received from the server.
		/// When a server sends zero-length data portion, it means the connection was closed.</note>
		/// </remarks>
		/// <example><see cref="E:MailBee.SmtpMail.Smtp.DataReceived" /> sample shows how to use this event for
		/// <see cref="T:MailBee.SmtpMail.Smtp" /> object. For <see cref="T:MailBee.AddressCheck.EmailAddressValidator" />, usage pattern is the same.</example>
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000491 RID: 1169 RVA: 0x0000CCB0 File Offset: 0x0000BCB0
		// (remove) Token: 0x06000492 RID: 1170 RVA: 0x0000CCE8 File Offset: 0x0000BCE8
		public event DataTransferEventHandler DataReceived
		{
			[CompilerGenerated]
			add
			{
				DataTransferEventHandler dataTransferEventHandler = this.f;
				DataTransferEventHandler dataTransferEventHandler2;
				do
				{
					dataTransferEventHandler2 = dataTransferEventHandler;
					DataTransferEventHandler dataTransferEventHandler3 = (DataTransferEventHandler)Delegate.Combine(dataTransferEventHandler2, value);
					dataTransferEventHandler = Interlocked.CompareExchange<DataTransferEventHandler>(ref this.f, dataTransferEventHandler3, dataTransferEventHandler2);
				}
				while (dataTransferEventHandler != dataTransferEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				DataTransferEventHandler dataTransferEventHandler = this.f;
				DataTransferEventHandler dataTransferEventHandler2;
				do
				{
					dataTransferEventHandler2 = dataTransferEventHandler;
					DataTransferEventHandler dataTransferEventHandler3 = (DataTransferEventHandler)Delegate.Remove(dataTransferEventHandler2, value);
					dataTransferEventHandler = Interlocked.CompareExchange<DataTransferEventHandler>(ref this.f, dataTransferEventHandler3, dataTransferEventHandler2);
				}
				while (dataTransferEventHandler != dataTransferEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when data is sent to the network.
		/// </summary>
		/// <remarks>
		/// This event is raised when the component sends a request to an SMTP server or DNS server.
		/// The developer can use <see cref="P:MailBee.DataTransferEventArgs.Protocol" />
		/// property to determine the protocol of the data just sent.
		/// </remarks>
		/// <example><see cref="E:MailBee.SmtpMail.Smtp.DataSent" /> sample shows how to use this event for
		/// <see cref="T:MailBee.SmtpMail.Smtp" /> object. For <see cref="T:MailBee.AddressCheck.EmailAddressValidator" />, usage pattern is the same.</example>
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000493 RID: 1171 RVA: 0x0000CD20 File Offset: 0x0000BD20
		// (remove) Token: 0x06000494 RID: 1172 RVA: 0x0000CD58 File Offset: 0x0000BD58
		public event DataTransferEventHandler DataSent
		{
			[CompilerGenerated]
			add
			{
				DataTransferEventHandler dataTransferEventHandler = this.g;
				DataTransferEventHandler dataTransferEventHandler2;
				do
				{
					dataTransferEventHandler2 = dataTransferEventHandler;
					DataTransferEventHandler dataTransferEventHandler3 = (DataTransferEventHandler)Delegate.Combine(dataTransferEventHandler2, value);
					dataTransferEventHandler = Interlocked.CompareExchange<DataTransferEventHandler>(ref this.g, dataTransferEventHandler3, dataTransferEventHandler2);
				}
				while (dataTransferEventHandler != dataTransferEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				DataTransferEventHandler dataTransferEventHandler = this.g;
				DataTransferEventHandler dataTransferEventHandler2;
				do
				{
					dataTransferEventHandler2 = dataTransferEventHandler;
					DataTransferEventHandler dataTransferEventHandler3 = (DataTransferEventHandler)Delegate.Remove(dataTransferEventHandler2, value);
					dataTransferEventHandler = Interlocked.CompareExchange<DataTransferEventHandler>(ref this.g, dataTransferEventHandler3, dataTransferEventHandler2);
				}
				while (dataTransferEventHandler != dataTransferEventHandler2);
			}
		}

		/// <summary>
		/// Occurs when an e-mail address in a bulk series is about to be verified.
		/// </summary>
		/// <remarks>
		/// <para>You can use this event to filter any e-mail addresses from the bulk of addresses to be verified, such
		/// as to implement a whitelist or blacklist. Set <see cref="P:MailBee.AddressCheck.VerifyingEventArgs.VerifyIt" /> to skip the particular address from verification.</para>
		/// <note>This event is never raised by <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Verify(System.String)" /> overload which processes a single address only (rather than a bulk).</note>
		/// <note>This event is not available for .NET Core and UWP.</note>
		/// </remarks>
		/// <example>
		/// <para>This sample demonstrates how to implement blacklist and whitelist. Data source is <see cref="T:System.Data.DataTable" />.
		/// To see how to use this event in case of <see cref="T:System.Data.IDataReader" />, see <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Verify(System.Data.IDataReader,System.String)" /> sample.</para>
		/// <note>For clarity, this sample marks e-mail addresses as bad or good based on a single verification attempt.
		/// In real apps, you should use multi-pass approach. See <a href="getting_started_with_address_validator.html#Results">Getting started with Address Validator</a> guide
		/// (<b>Examining the results</b> section) for a more accurate and advanced sample.</note>
		/// <code lang="C#">
		/// using System;
		/// using System.Data;
		/// using MailBee;
		/// using MailBee.AddressCheck;
		///
		/// class Program
		/// {
		/// 	const string EmailColumn = "email";
		/// 	const string StatusColumn = "good";
		///
		/// 	// In real apps, you'll get this data table from your database.
		/// 	// In the sample, we build it directly in the code.
		/// 	private static DataTable GetDataTable()
		/// 	{
		/// 		DataTable workTable = new DataTable();
		/// 		workTable.Columns.Add(EmailColumn, typeof(string));
		/// 		workTable.Columns.Add(StatusColumn, typeof(bool));
		///
		/// 		// Populate the data table with several addresses. Some of them
		/// 		// (jdoe@good.com, user@local-domain, and alice@bad.com) will later
		/// 		// be determined as belonging to whitelist or blacklist.
		/// 		string[] emails = new string[] { "jdoe@good.com", "no.dot.in@domain",
		/// 			"bob@example.com", "user@local-domain", "alice@bad.com" };
		/// 		foreach (string email in emails)
		/// 		{
		/// 			DataRow row = workTable.NewRow();
		/// 			row[EmailColumn] = email;
		/// 			row[StatusColumn] = false;
		/// 			workTable.Rows.Add(row);
		/// 		}
		///
		/// 		return workTable;
		/// 	}
		///
		/// 	// This method will be executed for each e-mail address in the bulk,
		/// 	// whenever it gets verified. Those addresses for which we set VerifyIt
		/// 	// to 'false' will be skipped from further verification and Verified
		/// 	// event won't occur for them.
		/// 	private static void valid_Verifying(object sender, VerifyingEventArgs e)
		/// 	{
		/// 		try
		/// 		{
		/// 			Console.WriteLine("*** Verifying ***");
		/// 			Console.WriteLine("Email: " + e.Email);
		///
		/// 			if (e.Email.EndsWith("@bad.com"))
		/// 			{
		/// 				// Blacklisting, mark the status of this address as bad
		/// 				// and exclude it from address checking by other methods.
		/// 				e.VerifyIt = false;
		/// 				e.Row[StatusColumn] = false;
		/// 			}
		/// 			// Note "@local-domain" address. If we didn't exclude it, it would
		/// 			// surely have been rejected by syntax check as local domains without
		/// 			// dot in their names are not allowed by default (unless you adjust
		/// 			// EmailAddressValidator.RegexPattern value to allow such syntax).
		/// 			else if (e.Email.EndsWith("@good.com") ||
		/// 				e.Email.EndsWith("@local-domain"))
		/// 			{
		/// 				// Whitelisting, mark the status of this address as good
		/// 				// and exclude it from address checking by other methods.
		/// 				e.VerifyIt = false;
		/// 				e.Row[StatusColumn] = true;
		/// 			}
		///
		/// 			// If there was whitelist or blacklist hit and we changed the status
		/// 			// of the address, we should apply the changes to the database.
		/// 			if (!e.VerifyIt)
		/// 			{
		/// 				Console.WriteLine(
		/// 					string.Format("{0} status detected as {1} without verification.",
		/// 					e.Email, (bool)e.Row[StatusColumn] ? "good" : "bad"));
		/// 				// In real app, you may need to do database Commit or Update here.
		/// 			}
		/// 			else
		/// 			{
		/// 				Console.WriteLine(
		/// 					string.Format("{0} is neither on blacklist nor on whitelist.", e.Email));
		/// 			}
		/// 		}
		/// 		catch (Exception ex)
		/// 		{
		/// 			// At least for debug purposes, it makes sense to catch all exceptions in
		/// 			// event handlers as uncaught exceptions here don't cause the app to crash.
		/// 			Console.WriteLine(ex.ToString());
		/// 		}
		///
		/// 		Console.WriteLine();
		/// 	}
		///
		/// 	// This method will be executed for each e-mail address in the bulk,
		/// 	// whenever it gets verified, with either positive or negative result.
		/// 	private static void valid_Verified(object sender, VerifiedEventArgs e)
		/// 	{
		/// 		try
		/// 		{
		/// 			Console.WriteLine("*** Verified ***");
		/// 			Console.WriteLine("Email: " + e.Email);
		/// 			Console.WriteLine("Result: " + e.Result.ToString());
		/// 			if (e.Reason != null)
		/// 			{
		/// 				Console.WriteLine("Reason: " + e.Reason.Message);
		/// 			}
		/// 			bool isAddressOK = (e.Result == AddressValidationLevel.OK);
		/// 			if ((bool)e.Row[StatusColumn] != isAddressOK)
		/// 			{
		/// 				// If the new status differs from the previous one, update the database.
		/// 				// In real apps, you may also need to do Commit or Update.
		/// 				e.Row[StatusColumn] = isAddressOK;
		/// 			}
		///
		/// 			// Instead of e.Row[StatusColumn] it's better to use isAddressOK below, we use
		/// 			// e.Row[StatusColumn] just to keep the code pretty similar to valid_Verifying.
		/// 			Console.WriteLine(string.Format("{0} status detected as {1} after verification.",
		/// 				e.Email, (bool)e.Row[StatusColumn] ? "good" : "bad"));
		/// 		}
		/// 		catch (Exception ex)
		/// 		{
		/// 			// At least for debug purposes, it makes sense to catch all exceptions in
		/// 			// event handlers as uncaught exceptions here don't cause the app to crash.
		/// 			Console.WriteLine(ex.ToString());
		/// 		}
		///
		/// 		Console.WriteLine();
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		EmailAddressValidator valid = new EmailAddressValidator("MN110-0123456789ABCDEF-0123");
		///
		/// 		// To perform DNS MX lookup queries, we need some DNS servers for that.
		/// 		valid.DnsServers.Autodetect();
		///
		/// 		// Logging into a file is not required for the component to work
		/// 		// but helpful for debugging and understanding things under the hood.
		/// 		valid.Log.Enabled = true;
		/// 		valid.Log.Filename = @"C:\Temp\log.txt";
		/// 		valid.Log.Clear();
		///
		/// 		// Subscribe to events.
		/// 		valid.Verifying += new VerifyingEventHandler(valid_Verifying);
		/// 		valid.Verified += new VerifiedEventHandler(valid_Verified);
		///
		/// 		// Run the verification in single-threaded mode (for clarity of console output).
		/// 		valid.Verify(GetDataTable(), EmailColumn);
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System.Data
		/// Imports MailBee
		/// Imports MailBee.AddressCheck
		///
		/// Class Program
		/// 	Const EmailColumn As String = "email"
		/// 	Const StatusColumn As String = "good"
		///
		/// 	' In real apps, you'll get this data table from your database.
		/// 	' In the sample, we build it directly in the code.
		/// 	Private Shared Function GetDataTable() As DataTable
		/// 		Dim workTable As New DataTable()
		/// 		workTable.Columns.Add(EmailColumn, GetType(String))
		/// 		workTable.Columns.Add(StatusColumn, GetType(Boolean))
		///
		/// 		' Populate the data table with several addresses. Some of them
		/// 		' (jdoe@good.com, user@local-domain, and alice@bad.com) will later
		/// 		' be determined as belonging to whitelist or blacklist.
		/// 		Dim emails As String() = New String() {"jdoe@good.com", "no.dot.in@domain", _
		/// 		 "bob@example.com", "user@local-domain", "alice@bad.com"}
		/// 		For Each email As String In emails
		/// 			Dim row As DataRow = workTable.NewRow()
		/// 			row(EmailColumn) = email
		/// 			row(StatusColumn) = False
		/// 			workTable.Rows.Add(row)
		/// 		Next
		///
		/// 		Return workTable
		/// 	End Function
		///
		/// 	' This method will be executed for each e-mail address in the bulk,
		/// 	' whenever it gets verified. Those addresses for which we set VerifyIt
		/// 	' to 'False' will be skipped from further verification and Verified
		/// 	' event won't occur for them.
		/// 	Private Shared Sub valid_Verifying(ByVal sender As Object, ByVal e As VerifyingEventArgs)
		/// 		Try
		/// 			Console.WriteLine("*** Verifying ***")
		/// 			Console.WriteLine("Email: " &amp; e.Email)
		///
		/// 			If e.Email.EndsWith("@bad.com") Then
		/// 				' Blacklisting, mark the status of this address as bad
		/// 				' and exclude it from address checking by other methods.
		/// 				e.VerifyIt = False
		/// 				e.Row(StatusColumn) = False
		///
		/// 				' Note "@local-domain" address. If we didn't exclude it, it would
		/// 				' surely have been rejected by syntax check as local domains without
		/// 				' dot in their names are not allowed by default (unless you adjust
		/// 				' EmailAddressValidator.RegexPattern value to allow such syntax).
		/// 			ElseIf e.Email.EndsWith("@good.com") OrElse e.Email.EndsWith("@local-domain") Then
		/// 				' Whitelisting, mark the status of this address as good
		/// 				' and exclude it from address checking by other methods.
		/// 				e.VerifyIt = False
		/// 				e.Row(StatusColumn) = True
		/// 			End If
		///
		/// 			' If there was whitelist or blacklist hit and we changed the status
		/// 			' of the address, we should apply the changes to the database.
		/// 			If Not e.VerifyIt Then
		/// 				' In real app, you may need to do database Commit or Update here.
		/// 				Console.WriteLine( _
		/// 				 String.Format("{0} status detected as {1} without verification.", _
		/// 				 e.Email, If(CBool(e.Row(StatusColumn)), "good", "bad")))
		/// 			Else
		/// 				Console.WriteLine( _
		/// 				 String.Format("{0} is neither on blacklist nor on whitelist.", e.Email))
		/// 			End If
		/// 		Catch ex As Exception
		/// 			' At least for debug purposes, it makes sense to catch all exceptions in
		/// 			' event handlers as uncaught exceptions here don't cause the app to crash.
		/// 			Console.WriteLine(ex.ToString())
		/// 		End Try
		///
		/// 		Console.WriteLine()
		/// 	End Sub
		///
		/// 	' This method will be executed for each e-mail address in the bulk,
		/// 	' whenever it gets verified, with either positive or negative result.
		/// 	Private Shared Sub valid_Verified(ByVal sender As Object, ByVal e As VerifiedEventArgs)
		/// 		Try
		/// 			Console.WriteLine("*** Verified ***")
		/// 			Console.WriteLine("Email: " &amp; e.Email)
		/// 			Console.WriteLine("Result: " &amp; e.Result.ToString())
		/// 			If Not (e.Reason Is Nothing) Then
		/// 				Console.WriteLine("Reason: " &amp; e.Reason.Message)
		/// 			End If
		/// 			Dim isAddressOK As Boolean = (e.Result = AddressValidationLevel.OK)
		/// 			If CBool(e.Row(StatusColumn)) &lt;&gt; isAddressOK Then
		/// 				' If the new status differs from the previous one, update the database.
		/// 				' In real apps, you may also need to do Commit or Update.
		/// 				e.Row(StatusColumn) = isAddressOK
		/// 			End If
		///
		/// 			' Instead of e.Row[StatusColumn] it's better to use isAddressOK below, we use
		/// 			' e.Row[StatusColumn] just to keep the code pretty similar to valid_Verifying.
		/// 			Console.WriteLine(String.Format("{0} status detected as {1} after verification.", _
		/// 			 e.Email, If(CBool(e.Row(StatusColumn)), "good", "bad")))
		/// 		Catch ex As Exception
		/// 			' At least for debug purposes, it makes sense to catch all exceptions in
		/// 			' event handlers as uncaught exceptions here don't cause the app to crash.
		/// 			Console.WriteLine(ex.ToString())
		/// 		End Try
		///
		/// 		Console.WriteLine()
		/// 	End Sub
		///
		/// 	Shared Sub Main(ByVal args As String())
		/// 		Dim valid As New EmailAddressValidator("MN110-0123456789ABCDEF-0123")
		///
		/// 		' To perform DNS MX lookup queries, we need some DNS servers for that.
		/// 		valid.DnsServers.Autodetect()
		///
		/// 		' Logging into a file is not required for the component to work
		/// 		' but helpful for debugging and understanding things under the hood.
		/// 		valid.Log.Enabled = True
		/// 		valid.Log.Filename = "C:\Temp\log.txt"
		/// 		valid.Log.Clear()
		///
		/// 		' Subscribe to events.
		/// 		AddHandler valid.Verifying, AddressOf valid_Verifying
		/// 		AddHandler valid.Verified, AddressOf valid_Verified
		///
		/// 		' Run the verification in single-threaded mode (for clarity of console output).
		/// 		valid.Verify(GetDataTable(), EmailColumn)
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000495 RID: 1173 RVA: 0x0000CD90 File Offset: 0x0000BD90
		// (remove) Token: 0x06000496 RID: 1174 RVA: 0x0000CDC8 File Offset: 0x0000BDC8
		public event VerifyingEventHandler Verifying
		{
			[CompilerGenerated]
			add
			{
				VerifyingEventHandler verifyingEventHandler = this.h;
				VerifyingEventHandler verifyingEventHandler2;
				do
				{
					verifyingEventHandler2 = verifyingEventHandler;
					VerifyingEventHandler verifyingEventHandler3 = (VerifyingEventHandler)Delegate.Combine(verifyingEventHandler2, value);
					verifyingEventHandler = Interlocked.CompareExchange<VerifyingEventHandler>(ref this.h, verifyingEventHandler3, verifyingEventHandler2);
				}
				while (verifyingEventHandler != verifyingEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				VerifyingEventHandler verifyingEventHandler = this.h;
				VerifyingEventHandler verifyingEventHandler2;
				do
				{
					verifyingEventHandler2 = verifyingEventHandler;
					VerifyingEventHandler verifyingEventHandler3 = (VerifyingEventHandler)Delegate.Remove(verifyingEventHandler2, value);
					verifyingEventHandler = Interlocked.CompareExchange<VerifyingEventHandler>(ref this.h, verifyingEventHandler3, verifyingEventHandler2);
				}
				while (verifyingEventHandler != verifyingEventHandler2);
			}
		}

		/// <summary>
		/// Occurs once an e-mail addresses in a bulk series has been verified.
		/// </summary>
		/// <remarks>You must subscribe to this event to check verification statuses of e-mail addresses in a bulk series.
		/// For addresses which have been skipped from verification in <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verifying" /> event, this event is not raised.
		/// <note>This event is never raised by <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Verify(System.String)" /> overload which processes a single address only (rather than a bulk).</note>
		/// <note>This event is not available for .NET Core and UWP.</note>
		/// </remarks>
		/// <example>
		/// This sample verifies a bulk of 3 addresses, using <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verified" /> event. Data source is <see cref="T:System.Data.DataTable" />.
		/// To see how to use this event in case of <see cref="T:System.Data.IDataReader" />, see <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Verify(System.Data.IDataReader,System.String)" /> sample.
		/// <code lang="C#">
		/// using System;
		/// using MailBee;
		/// using MailBee.AddressCheck;
		/// class Program
		/// {
		/// 	// This method will be executed for each e-mail address in the bulk,
		/// 	// whenever it gets verified, with either positive or negative result.
		/// 	private static void valid_Verified(object sender, VerifiedEventArgs e)
		/// 	{
		/// 		Console.WriteLine("*** Verified ***");
		/// 		Console.WriteLine("Email: " + e.Email);
		/// 		Console.WriteLine("Result: " + e.Result.ToString());
		/// 		if (e.Reason != null)
		/// 		{
		/// 			Console.WriteLine("Reason: " + e.Reason.Message);
		/// 		}
		/// 		Console.WriteLine();
		/// 	}
		///
		/// 	static void Main(string[] args)
		/// 	{
		/// 		EmailAddressValidator valid = new EmailAddressValidator("MN110-0123456789ABCDEF-0123");
		///
		/// 		// To perform DNS MX lookup queries, we need some DNS servers for that.
		/// 		valid.DnsServers.Autodetect();
		///
		/// 		// Logging into a file is not required for the component to work
		/// 		// but helpful for debugging and understanding things under the hood.
		/// 		valid.Log.Enabled = true;
		/// 		valid.Log.Filename = @"C:\Temp\log.txt";
		/// 		valid.Log.Clear();
		///
		/// 		// Subscribe to event.
		/// 		valid.Verified += new VerifiedEventHandler(valid_Verified);
		///
		/// 		// Populate an array with some e-mails. You can also use DataTable as a source.
		/// 		string[] emails = new string[] { "jdoe@company.com", "bob@example.com", "alice@domain.com" };
		///
		/// 		// Run the verification in single-threaded mode.
		/// 		valid.Verify(emails);
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// Imports System
		/// Imports MailBee
		/// Imports MailBee.AddressCheck
		///
		/// Class Program
		/// 	' This method will be executed for each e-mail address in the bulk,
		/// 	' whenever it gets verified, with either positive or negative result.
		/// 	Private Shared Sub valid_Verified(ByVal sender As Object, ByVal e As VerifiedEventArgs)
		/// 		Console.WriteLine("*** Verified ***")
		/// 		Console.WriteLine(("Email: " &amp; e.Email))
		/// 		Console.WriteLine(("Result: " &amp; e.Result.ToString))
		/// 		If (Not (e.Reason) Is Nothing) Then
		/// 			Console.WriteLine(("Reason: " &amp; e.Reason.Message))
		/// 		End If
		/// 		Console.WriteLine()
		/// 	End Sub
		///
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim valid As EmailAddressValidator = New EmailAddressValidator("MN110-0123456789ABCDEF-0123")
		///
		/// 		' To perform DNS MX lookup queries, we need some DNS servers for that.
		/// 		valid.DnsServers.Autodetect()
		///
		/// 		' Logging into a file is not required for the component to work
		/// 		' but helpful for debugging and understanding things under the hood.
		/// 		valid.Log.Enabled = True
		/// 		valid.Log.Filename = "C:\Temp\log.txt"
		/// 		valid.Log.Clear()
		///
		/// 		' Subscribe to event.
		/// 		AddHandler valid.Verified, AddressOf valid_Verified
		///
		/// 		' Populate an array with some e-mails. You can also use DataTable as a source.
		/// 		Dim emails() As String = New String() {"jdoe@company.com", "bob@example.com", "alice@domain.com"}
		///
		/// 		' Run the verification in single-threaded mode.
		/// 		valid.Verify(emails)
		/// 	End Sub
		/// End Class
		/// </code>
		/// </example>
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000497 RID: 1175 RVA: 0x0000CE00 File Offset: 0x0000BE00
		// (remove) Token: 0x06000498 RID: 1176 RVA: 0x0000CE38 File Offset: 0x0000BE38
		public event VerifiedEventHandler Verified
		{
			[CompilerGenerated]
			add
			{
				VerifiedEventHandler verifiedEventHandler = this.i;
				VerifiedEventHandler verifiedEventHandler2;
				do
				{
					verifiedEventHandler2 = verifiedEventHandler;
					VerifiedEventHandler verifiedEventHandler3 = (VerifiedEventHandler)Delegate.Combine(verifiedEventHandler2, value);
					verifiedEventHandler = Interlocked.CompareExchange<VerifiedEventHandler>(ref this.i, verifiedEventHandler3, verifiedEventHandler2);
				}
				while (verifiedEventHandler != verifiedEventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				VerifiedEventHandler verifiedEventHandler = this.i;
				VerifiedEventHandler verifiedEventHandler2;
				do
				{
					verifiedEventHandler2 = verifiedEventHandler;
					VerifiedEventHandler verifiedEventHandler3 = (VerifiedEventHandler)Delegate.Remove(verifiedEventHandler2, value);
					verifiedEventHandler = Interlocked.CompareExchange<VerifiedEventHandler>(ref this.i, verifiedEventHandler3, verifiedEventHandler2);
				}
				while (verifiedEventHandler != verifiedEventHandler2);
			}
		}

		// Token: 0x0400020A RID: 522
		internal const string a = "^(([\\w]+['\\.\\-+])+[\\w]+|([\\w]+))@((([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])\\.([0-1]?[0-9]{1,2}|25[0-5]|2[0-4][0-9])){1}|([a-zA-Z0-9]+[\\w-]*\\.)+[a-zA-Z]{2,9})$";

		// Token: 0x0400020B RID: 523
		[CompilerGenerated]
		private EventHandler b;

		// Token: 0x0400020C RID: 524
		private ISite c;

		// Token: 0x0400020D RID: 525
		[CompilerGenerated]
		private ErrorEventHandler d;

		// Token: 0x0400020E RID: 526
		[CompilerGenerated]
		private LogNewEntryEventHandler e;

		// Token: 0x0400020F RID: 527
		[CompilerGenerated]
		private DataTransferEventHandler f;

		// Token: 0x04000210 RID: 528
		[CompilerGenerated]
		private DataTransferEventHandler g;

		// Token: 0x04000211 RID: 529
		[CompilerGenerated]
		private VerifyingEventHandler h;

		// Token: 0x04000212 RID: 530
		[CompilerGenerated]
		private VerifiedEventHandler i;

		// Token: 0x04000213 RID: 531
		private string j;

		// Token: 0x04000214 RID: 532
		private string k;

		// Token: 0x04000215 RID: 533
		private AddressValidationLevel l;

		// Token: 0x04000216 RID: 534
		private n m;

		// Token: 0x04000217 RID: 535
		private bool n;
	}
}
