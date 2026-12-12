using System;

namespace MailBee
{
	/// <summary>
	/// Provides error code values returned by <see cref="P:MailBee.MailBeeException.ErrorCode" /> property of
	/// MailBee exceptions and <b>LastResult</b> property of MailBee classes implementing this property.
	/// </summary>
	/// <remarks>
	/// <para>The MailBee classes implementing <b>LastResult</b> property are:
	/// <list type="bullet">
	/// <item><description><see cref="T:MailBee.SmtpMail.Smtp" /> class (<see cref="P:MailBee.SmtpMail.Smtp.LastResult" /> property)</description></item>
	/// <item><description><see cref="T:MailBee.Pop3Mail.Pop3" /> class (<see cref="P:MailBee.Pop3Mail.Pop3.LastResult" /> property)</description></item>
	/// <item><description><see cref="T:MailBee.ImapMail.Imap" /> class (<see cref="P:MailBee.ImapMail.Imap.LastResult" /> property)</description></item>
	/// <item><description><see cref="T:MailBee.Mime.MailMessage" /> class (<see cref="P:MailBee.Mime.MailMessage.LastResult" /> property)</description></item>
	/// <item><description><see cref="T:MailBee.Mime.Attachment" /> class (<see cref="P:MailBee.Mime.Attachment.LastResult" /> property)</description></item>
	/// <item><description><see cref="T:MailBee.Mime.AttachmentCollection" /> class (<see cref="P:MailBee.Mime.AttachmentCollection.LastResult" /> property)</description></item>
	/// </list></para>
	/// <para>The following table lists all the error codes in ascending order:
	/// <list type="table">
	/// <listheader><term>Name</term><term>Value</term></listheader>
	/// <item><description><see cref="F:MailBee.ErrorCodes.OK" /></description><description>0</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.LicenseError" /></description><description>1</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.Unknown" /></description><description>2</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.Busy" /></description><description>3</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NoOperationToEnd" /></description><description>4</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.AbortedByUser" /></description><description>5</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.InternalError" /></description><description>6</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ExternalError" /></description><description>7</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.IllegalInMultiThreadMode" /></description><description>8</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.IllegalContext" /></description><description>9</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.IllegalRaiseEventsMode" /></description><description>10</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.IllegalInCurrentState" /></description><description>11</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ObjectReadOnly" /></description><description>12</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.JobInBatchFailed" /></description><description>13</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ArgumentInvalid" /></description><description>20</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ArgumentNull" /></description><description>21</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ArgumentEmpty" /></description><description>22</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ArgumentOutOfRange" /></description><description>23</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.IOException" /></description><description>30</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.FileNotFoundException" /></description><description>31</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.UnauthorizedAccessException" /></description><description>32</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.XmlException" /></description><description>33</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.WebException" /></description><description>34</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.CryptographicException" /></description><description>35</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.InvalidOperationException" /></description><description>36</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.StreamCannotRead" /></description><description>40</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.StreamCannotWrite" /></description><description>41</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.EncodingError" /></description><description>42</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.InvalidDateFormat" /></description><description>43</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.InvalidDataFormat" /></description><description>44</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.SocketException" /></description><description>50</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NoIP4AddressesFound" /></description><description>51</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.SocketTimeout" /></description><description>52</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.AbortedByLocalHost" /></description><description>53</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ConnectionRefused" /></description><description>54</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.AbortedByServer" /></description><description>55</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.HostNotFound" /></description><description>56</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.HostDown" /></description><description>57</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.HostUnreachable" /></description><description>58</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ConnectionReset" /></description><description>59</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.SocketDisposed" /></description><description>60</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ProxyConnectionDeclined" /></description><description>70</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ProxyAuthMethodsNotAccepted" /></description><description>71</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ProxyUserPassAuthFailed" /></description><description>72</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ProxyGssApiAuthFailed" /></description><description>73</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NotConnected" /></description><description>100</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.AlreadyConnected" /></description><description>101</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.AlreadySsl" /></description><description>102</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NotLoggedIn" /></description><description>110</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.AlreadyLoggedIn" /></description><description>111</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NoCredentials" /></description><description>112</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.BadCredentials" /></description><description>113</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.UnsupportedLoginMethod" /></description><description>114</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NoSupportedLoginMethods" /></description><description>115</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.SaslAnswerRejected" /></description><description>116</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.LoginWin32Error" /></description><description>117</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NegativeResponse" /></description><description>120</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.InvalidResponse" /></description><description>121</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.EmptyResponseLine" /></description><description>122</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.InvalidBinaryResponse" /></description><description>123</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.InconsistentResponse" /></description><description>124</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.InvalidResponseItem" /></description><description>125</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.InvalidBase64DataInResponse" /></description><description>126</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.StartTlsNotAvailable" /></description><description>130</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.SslWin32Error" /></description><description>140</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.BadDnsResponseHeader" /></description><description>200</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.DnsInvalidQName" /></description><description>201</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.DnsQueryMismatch" /></description><description>210</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.DnsRecursionRequired" /></description><description>211</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NoDnsServersSpecified" /></description><description>212</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NoDnsAttemptsLeft" /></description><description>213</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NoDnsServersAvailable" /></description><description>214</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.DnsFormatErrorReply" /></description><description>220</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.DnsFailureReply" /></description><description>221</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.DnsNameErrorReply" /></description><description>222</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.DnsNotSupportedReply" /></description><description>223</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.DnsQueryRefusedReply" /></description><description>224</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.DnsUnknownReply" /></description><description>225</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NoSmtpServersSpecified" /></description><description>300</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NotHelloed" /></description><description>310</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.EhloNotSupported" /></description><description>311</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NoSender" /></description><description>312</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.BadSender" /></description><description>313</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NoRecipients" /></description><description>314</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.BadRecipient" /></description><description>315</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NoAllowedRecipients" /></description><description>316</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.DataNotAllowed" /></description><description>317</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.BadMessageData" /></description><description>318</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.BdatRejected" /></description><description>319</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.MessageDataTooLarge" /></description><description>320</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.Conversion8bitTo7Bit" /></description><description>330</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NoSmtpOrDnsServersSpecified" /></description><description>400</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NoDomainsToSendFor" /></description><description>401</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NoDomainsForMXLookup" /></description><description>402</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.EmptyHostNameForDnsQuery" /></description><description>403</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.InvalidDomainInCache" /></description><description>410</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.DeadDomainSmtpMXesInCache" /></description><description>411</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.Pop3AuthCommandUnknown" /></description><description>500</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.Pop3CapaCommandUnknown" /></description><description>501</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ImapFolderNotSelected" /></description><description>600</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ImapResponseNotFound" /></description><description>610</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ImapMessageIndexNotFound" /></description><description>611</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NoMessageInImapResponse" /></description><description>612</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.InvalidImapEnvelope" /></description><description>613</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ImapUidPlusNotSupported" /></description><description>620</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ImapQuotaNotSupported" /></description><description>621</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ImapIdleNotSupported" /></description><description>622</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ImapSortNotSupported" /></description><description>623</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ImapNamespaceNotSupported" /></description><description>624</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.EwsLocalException" /></description><description>700</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.EwsRemoteException" /></description><description>701</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.EwsFolderNotFound" /></description><description>710</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.EwsFolderAlreadyExists" /></description><description>711</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.TnefSignatureInvalid" /></description><description>1000</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.TnefUnexpectedEndOfStream" /></description><description>1001</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.TnefLevelTypeInvalid" /></description><description>1002</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.TnefAttributeChecksumInvalid" /></description><description>1003</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.TnefAttributeLevelInvalid" /></description><description>1004</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.TnefMapiTypeUnknown" /></description><description>1005</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.TnefGuidInvalid" /></description><description>1006</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.TnefCompressedRtfHeaderInvalid" /></description><description>1007</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.TnefCompressedRtfDataSizeMismatch" /></description><description>1008</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.TnefCompressedRtfCrc32Failed" /></description><description>1009</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.TnefUnknownRtfCompressionType" /></description><description>1010</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.CryptoProviderWin32Error" /></description><description>1100</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.CertificateStoreWin32Error" /></description><description>1101</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.CertificateWin32Error" /></description><description>1102</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.SmimeWin32Error" /></description><description>1103</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.CertificateValidationError" /></description><description>1110</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.CertificateDataInvalid" /></description><description>1111</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.NotImpersonated" /></description><description>1120</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.ImpersonationWin32Error" /></description><description>1121</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.CryptoPrivateKeyInvalid" /></description><description>1130</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.OleDocParsingError" /></description><description>1200</description></item>
	/// <item><description><see cref="F:MailBee.ErrorCodes.OleDocBuildingError" /></description><description>1201</description></item>
	/// </list>
	/// </para>
	/// </remarks>
	// Token: 0x0200001D RID: 29
	public class ErrorCodes
	{
		// Token: 0x06000101 RID: 257 RVA: 0x00007714 File Offset: 0x00006714
		private ErrorCodes()
		{
		}

		/// <summary>
		/// No error.
		/// </summary>
		// Token: 0x040000A2 RID: 162
		public const int OK = 0;

		/// <summary>
		/// The license key is invalid or not specified.
		/// </summary>
		// Token: 0x040000A3 RID: 163
		public const int LicenseError = 1;

		/// <summary>
		/// Unknown error.
		/// </summary>
		// Token: 0x040000A4 RID: 164
		public const int Unknown = 2;

		/// <summary>
		/// The component is busy with lengthy or asynchronous operation.
		/// </summary>
		/// <remarks>For instance, this error may occur if asynchronous operation
		/// started with BeginXXX method was not completed with EndXXX method call.</remarks>
		// Token: 0x040000A5 RID: 165
		public const int Busy = 3;

		/// <summary>
		/// Asynchonous method completion with EndXXX method is not possible,
		/// since no corresponding BeginXXX method has been called before.
		/// </summary>
		// Token: 0x040000A6 RID: 166
		public const int NoOperationToEnd = 4;

		/// <summary>
		/// The current operation was aborted by user.
		/// </summary>
		/// <remarks>This error indicates <b>Abort</b> method was called.</remarks>
		// Token: 0x040000A7 RID: 167
		public const int AbortedByUser = 5;

		/// <summary>
		/// MailBee internal error. Please contact Afterlogic support team if you encounter this error.
		/// </summary>
		// Token: 0x040000A8 RID: 168
		public const int InternalError = 6;

		/// <summary>
		/// The application code threw an exception while handling MailBee event.
		/// </summary>
		/// <remarks>This error code indicates the application is subscribed to a certain MailBee
		/// event, MailBee raises this event, and the application code responsible for
		/// handling this event throws an exception. The developer should fix the event handling
		/// code in order to get rid of this error.</remarks>
		// Token: 0x040000A9 RID: 169
		public const int ExternalError = 7;

		/// <summary>
		/// The requested operation cannot be performed in multi-thread mode.
		/// </summary>
		/// <remarks>For instance, <see cref="M:MailBee.SmtpMail.Smtp.GetServerResponse" /> call is ambiguous in multi-thread
		/// mode, since it's not possible to determine for which SMTP connection the last response must be
		/// returned if there are multiple SMTP connections being opened. If you encounter this error,
		/// use <see cref="T:MailBee.SmtpMail.Smtp" /> component events to keep track of SMTP sessions.</remarks>
		// Token: 0x040000AA RID: 170
		public const int IllegalInMultiThreadMode = 8;

		/// <summary>
		/// The requested operation cannot be performed in the current context.
		/// </summary>
		/// <remarks>For instance, it's not possible to get the SMTP server response using
		/// <see cref="M:MailBee.SmtpMail.Smtp.GetServerResponse" /> method when the component is performing MX lookup query
		/// against the DNS server.</remarks>
		// Token: 0x040000AB RID: 171
		public const int IllegalContext = 9;

		/// <summary>
		/// <b>Wait</b> method cannot be used if <b>RaiseEventsViaMessageLoop</b> is <b>true</b>.
		/// </summary>
		// Token: 0x040000AC RID: 172
		public const int IllegalRaiseEventsMode = 10;

		/// <summary>
		/// The method cannot run in the current state of the object.
		/// </summary>
		/// <remarks>For instance, it's not possible to append a partial message
		/// (i.e. call <see cref="M:MailBee.Mime.MailMessage.AppendPartialMessage(MailBee.Mime.MailMessage)" />) to the message
		/// which is not partial.</remarks>
		// Token: 0x040000AD RID: 173
		public const int IllegalInCurrentState = 11;

		/// <summary>
		/// The object (e.g. collection) is read-only for user code.
		/// </summary>
		// Token: 0x040000AE RID: 174
		public const int ObjectReadOnly = 12;

		/// <summary>
		/// One of the jobs in a batch failed and the component is configured to stop processing when this happens.
		/// </summary>
		// Token: 0x040000AF RID: 175
		public const int JobInBatchFailed = 13;

		/// <summary>
		/// The specified argument value is invalid.
		/// </summary>
		// Token: 0x040000B0 RID: 176
		public const int ArgumentInvalid = 20;

		/// <summary>
		/// A null reference (<b>Nothing</b> in Visual Basic) is not allowed as the argument value.
		/// </summary>
		// Token: 0x040000B1 RID: 177
		public const int ArgumentNull = 21;

		/// <summary>
		/// A null reference (<b>Nothing</b> in Visual Basic) or an empty string/array/collection is not allowed as the argument value.
		/// </summary>
		// Token: 0x040000B2 RID: 178
		public const int ArgumentEmpty = 22;

		/// <summary>
		/// The argument value is out of range.
		/// </summary>
		// Token: 0x040000B3 RID: 179
		public const int ArgumentOutOfRange = 23;

		/// <summary>
		/// <see cref="T:System.IO.IOException" /> occurred.
		/// </summary>
		// Token: 0x040000B4 RID: 180
		public const int IOException = 30;

		/// <summary>
		/// <see cref="T:System.IO.FileNotFoundException" /> occurred.
		/// </summary>
		// Token: 0x040000B5 RID: 181
		public const int FileNotFoundException = 31;

		/// <summary>
		/// <see cref="T:System.UnauthorizedAccessException" /> occurred.
		/// </summary>
		// Token: 0x040000B6 RID: 182
		public const int UnauthorizedAccessException = 32;

		/// <summary>
		/// <see cref="T:System.Xml.XmlException" /> occurred.
		/// </summary>
		// Token: 0x040000B7 RID: 183
		public const int XmlException = 33;

		/// <summary>
		/// <see cref="T:System.Net.WebException" /> occurred.
		/// </summary>
		// Token: 0x040000B8 RID: 184
		public const int WebException = 34;

		/// <summary>
		/// <see cref="T:System.Security.Cryptography.CryptographicException" /> occurred.
		/// </summary>
		// Token: 0x040000B9 RID: 185
		public const int CryptographicException = 35;

		/// <summary>
		/// <see cref="T:System.InvalidOperationException" /> occurred.
		/// </summary>
		// Token: 0x040000BA RID: 186
		public const int InvalidOperationException = 36;

		/// <summary>
		/// The supplied <see cref="T:System.IO.Stream" /> object cannot be read.
		/// </summary>
		// Token: 0x040000BB RID: 187
		public const int StreamCannotRead = 40;

		/// <summary>
		/// The supplied <see cref="T:System.IO.Stream" /> object cannot be written to.
		/// </summary>
		// Token: 0x040000BC RID: 188
		public const int StreamCannotWrite = 41;

		/// <summary>
		/// An exception occurred while performing string conversion.
		/// </summary>
		// Token: 0x040000BD RID: 189
		public const int EncodingError = 42;

		/// <summary>
		/// The supplied datetime string has invalid format.
		/// </summary>
		// Token: 0x040000BE RID: 190
		public const int InvalidDateFormat = 43;

		/// <summary>
		/// The supplied data string or byte block has invalid format.
		/// </summary>
		/// <remarks>For instance, this error may occur if the application tries to load an Outlook .MSG file like
		/// if it was .EML MIME file (using <see cref="T:MailBee.Mime.MailMessage" /> class instead of <see cref="T:MailBee.Outlook.MsgConvert" /> class).</remarks>
		// Token: 0x040000BF RID: 191
		public const int InvalidDataFormat = 44;

		/// <summary>
		/// The supplied data string (such as an e-mail address) has invalid syntax.
		/// </summary>
		// Token: 0x040000C0 RID: 192
		public const int InvalidDataSyntax = 45;

		/// <summary>
		/// <see cref="T:System.Net.Sockets.SocketException" /> occurred.
		/// </summary>
		// Token: 0x040000C1 RID: 193
		public const int SocketException = 50;

		/// <summary>
		/// No IPv4 compatible address has been found for the specified host.
		/// </summary>
		/// <remarks>Usually, this error indicates the host is IPv6-only.</remarks>
		// Token: 0x040000C2 RID: 194
		public const int NoIP4AddressesFound = 51;

		/// <summary>
		/// The network operation has timed out.
		/// </summary>
		// Token: 0x040000C3 RID: 195
		public const int SocketTimeout = 52;

		/// <summary>
		/// The software on the local computer has aborted the connection.
		/// </summary>
		/// <remarks>This error indicates some software (such as firewall, anti-virus, etc),
		/// operating on the same machine where MailBee is running, aborted the connection.</remarks>
		// Token: 0x040000C4 RID: 196
		public const int AbortedByLocalHost = 53;

		/// <summary>
		/// The remote host refused the connection attempt initiated by the client.
		/// </summary>
		// Token: 0x040000C5 RID: 197
		public const int ConnectionRefused = 54;

		/// <summary>
		/// The remote host has aborted the connection.
		/// </summary>
		/// <remarks>This error indicates zero-length data packet has been received from the server
		/// at unexpected time.</remarks>
		// Token: 0x040000C6 RID: 198
		public const int AbortedByServer = 55;

		/// <summary>
		/// The specified host was not found.
		/// </summary>
		// Token: 0x040000C7 RID: 199
		public const int HostNotFound = 56;

		/// <summary>
		/// The specified host is down.
		/// </summary>
		// Token: 0x040000C8 RID: 200
		public const int HostDown = 57;

		/// <summary>
		/// There is no known network route to the specified host.
		/// </summary>
		// Token: 0x040000C9 RID: 201
		public const int HostUnreachable = 58;

		/// <summary>
		/// An existing connection was forcibly closed by the remote host.
		/// </summary>
		/// <remarks>This error indicates socket error WSAECONNRESET (10054) has occurred.</remarks>
		// Token: 0x040000CA RID: 202
		public const int ConnectionReset = 59;

		/// <summary>
		/// The <see cref="T:System.Net.Sockets.Socket" /> object was unexpectedly closed.
		/// </summary>
		/// <remarks>This error may occur after the application closes the connection directly, not using <c>Disconnect</c>
		/// method of a mailer component. For example, calling <c>mailer.GetSocket().Close()</c>
		/// (<c>mailer</c> is an instance of <see cref="T:MailBee.SmtpMail.Smtp" />, <see cref="T:MailBee.Pop3Mail.Pop3" />, or <see cref="T:MailBee.ImapMail.Imap" /> class).</remarks>
		// Token: 0x040000CB RID: 203
		public const int SocketDisposed = 60;

		/// <summary>
		/// The operation was aborted because the total response time exceeded the limit set by the application.
		/// </summary>
		/// <remarks>
		/// This error may occur if the server returns data very slowly. This is different from regular timeout errors
		/// which occur when the server never responds during certain time interval. For instance, if the regular timeout is 30 seconds,
		/// this means the server may return 1 byte of data each 25 seconds and this will never cause MailBee to claim timeout (even if the overall
		/// operation takes very long).
		/// </remarks>
		// Token: 0x040000CC RID: 204
		public const int ResponseTimeout = 61;

		/// <summary>
		/// The proxy server declined to act as a proxy gateway for the given client.
		/// </summary>
		// Token: 0x040000CD RID: 205
		public const int ProxyConnectionDeclined = 70;

		/// <summary>
		/// None of the methods listed by the client to the proxy server are acceptable.
		/// </summary>
		// Token: 0x040000CE RID: 206
		public const int ProxyAuthMethodsNotAccepted = 71;

		/// <summary>
		/// Proxy Username/Password authentication failed.
		/// </summary>
		// Token: 0x040000CF RID: 207
		public const int ProxyUserPassAuthFailed = 72;

		/// <summary>
		/// Proxy GSSAPI authentication Failed.
		/// </summary>
		// Token: 0x040000D0 RID: 208
		public const int ProxyGssApiAuthFailed = 73;

		/// <summary>
		/// Not yet connected to the server. Call <b>Connect</b> first.
		/// </summary>
		// Token: 0x040000D1 RID: 209
		public const int NotConnected = 100;

		/// <summary>
		/// Already connected to the server.
		/// </summary>
		// Token: 0x040000D2 RID: 210
		public const int AlreadyConnected = 101;

		/// <summary>
		/// Already in SSL/TLS mode.
		/// </summary>
		// Token: 0x040000D3 RID: 211
		public const int AlreadySsl = 102;

		/// <summary>
		/// Not yet logged in the user account on the server. Call <b>Login</b> first.
		/// </summary>
		// Token: 0x040000D4 RID: 212
		public const int NotLoggedIn = 110;

		/// <summary>
		/// Already logged in the user account on the server.
		/// </summary>
		// Token: 0x040000D5 RID: 213
		public const int AlreadyLoggedIn = 111;

		/// <summary>
		/// No account name and/or password was supplied for the login.
		/// </summary>
		// Token: 0x040000D6 RID: 214
		public const int NoCredentials = 112;

		/// <summary>
		/// Invalid account name and/or password was supplied for the login.
		/// </summary>
		// Token: 0x040000D7 RID: 215
		public const int BadCredentials = 113;

		/// <summary>
		/// The requested authentication method is not supported by the server.
		/// </summary>
		// Token: 0x040000D8 RID: 216
		public const int UnsupportedLoginMethod = 114;

		/// <summary>
		/// None of the requested authentication methods is supported by the server.
		/// </summary>
		// Token: 0x040000D9 RID: 217
		public const int NoSupportedLoginMethods = 115;

		/// <summary>
		/// The server refused the authentication data sent by the client. Authentication failed.
		/// </summary>
		// Token: 0x040000DA RID: 218
		public const int SaslAnswerRejected = 116;

		/// <summary>
		/// Win32 function related to Integrated Windows Authentication returned an error.
		/// </summary>
		// Token: 0x040000DB RID: 219
		public const int LoginWin32Error = 117;

		/// <summary>
		/// The server responded with the negative reply.
		/// </summary>
		// Token: 0x040000DC RID: 220
		public const int NegativeResponse = 120;

		/// <summary>
		/// The response received from the server cannot be parsed.
		/// </summary>
		// Token: 0x040000DD RID: 221
		public const int InvalidResponse = 121;

		/// <summary>
		/// The response from the server contains just a response terminator but no data.
		/// </summary>
		// Token: 0x040000DE RID: 222
		public const int EmptyResponseLine = 122;

		/// <summary>
		/// The response received from the DNS server cannot be parsed.
		/// </summary>
		// Token: 0x040000DF RID: 223
		public const int InvalidBinaryResponse = 123;

		/// <summary>
		/// The response data received from the server do not match the data previously received from the server.
		/// </summary>
		/// <remarks>For instance, if the server reports the mailbox contains x messages,
		/// but the following response contains the details on y messages (so the server contradicts to itself),
		/// this error occurs.</remarks>
		// Token: 0x040000E0 RID: 224
		public const int InconsistentResponse = 124;

		/// <summary>
		/// A particular element of the response data cannot be parsed.
		/// </summary>
		/// <remarks>For instance, if the server response should contain a number but this number cannot be parsed,
		/// this error occurs.</remarks>
		// Token: 0x040000E1 RID: 225
		public const int InvalidResponseItem = 125;

		/// <summary>
		/// The server response is expected to contain Base64 encoded data but this data cannot be decoded from base64.
		/// </summary>
		// Token: 0x040000E2 RID: 226
		public const int InvalidBase64DataInResponse = 126;

		/// <summary>
		/// The server does not advertize STARTTLS extension.
		/// </summary>
		// Token: 0x040000E3 RID: 227
		public const int StartTlsNotAvailable = 130;

		/// <summary>
		/// SSL-related Win32 function returned an error.
		/// </summary>
		// Token: 0x040000E4 RID: 228
		public const int SslWin32Error = 140;

		/// <summary>
		/// SSL negotiation failed with <see cref="T:System.IO.IOException" />.
		/// </summary>
		/// <remarks>For instance, the selected security protocol is not supported by the server.</remarks>
		// Token: 0x040000E5 RID: 229
		public const int SslNegoIOException = 141;

		/// <summary>
		/// SSL negotiation failed with <see cref="T:System.NotSupportedException" />.
		/// </summary>
		/// <remarks>For instance, the selected security protocol is not supported by the current platform.</remarks>
		// Token: 0x040000E6 RID: 230
		public const int SslNegoNotSupportedException = 142;

		/// <summary>
		/// SSL negotiation failed with <see cref="T:System.Security.Authentication.AuthenticationException" />.
		/// </summary>
		/// <remarks>For instance, the selected security protocol is not supported by the server.</remarks>
		// Token: 0x040000E7 RID: 231
		public const int SslNegoAuthException = 143;

		/// <summary>
		/// SSL negotiation failed with <see cref="T:System.Exception" />.
		/// </summary>
		/// <remarks>This usually occurs with UWP apps only (the underlying code tends to throw exceptions of common <see cref="T:System.Exception" /> type.</remarks>
		// Token: 0x040000E8 RID: 232
		public const int SslNegoException = 144;

		/// <summary>
		/// The response from the DNS server contains invalid header.
		/// </summary>
		// Token: 0x040000E9 RID: 233
		public const int BadDnsResponseHeader = 200;

		/// <summary>
		/// The specified host name does not conform with Domain Name System rules.
		/// </summary>
		// Token: 0x040000EA RID: 234
		public const int DnsInvalidQName = 201;

		/// <summary>
		/// The ID of the DNS server response if different from the ID of the request sent by the client.
		/// </summary>
		// Token: 0x040000EB RID: 235
		public const int DnsQueryMismatch = 210;

		/// <summary>
		/// The DNS server must support recursion in order to complete the request.
		/// </summary>
		/// <remarks>If this error occurs, the developer should try another DNS server.</remarks>
		// Token: 0x040000EC RID: 236
		public const int DnsRecursionRequired = 211;

		/// <summary>
		/// At least one DNS server must be specified in order to start the requested operation.
		/// </summary>
		/// <remarks>For instance, <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" /> collection must contain
		/// at least one DNS server in order to make direct send operation possible.</remarks>
		// Token: 0x040000ED RID: 237
		public const int NoDnsServersSpecified = 212;

		/// <summary>
		/// The DNS server is down, and no more retry attempts left.
		/// </summary>
		// Token: 0x040000EE RID: 238
		public const int NoDnsAttemptsLeft = 213;

		/// <summary>
		/// At least one DNS server IP must be registered in the system in order to start the requested operation.
		/// </summary>
		/// <remarks>For instance, <see cref="M:MailBee.SmtpMail.Smtp.QuickSend(MailBee.Mime.MailMessage)" /> method needs to perform MX queries to DNS servers.
		/// If no DNS server is registered in the system, this method can't do its job. In this case, the developer can manually
		/// specify DNS or SMTP server and use <see cref="M:MailBee.SmtpMail.Smtp.Send" /> method to send out mails.</remarks>
		// Token: 0x040000EF RID: 239
		public const int NoDnsServersAvailable = 214;

		/// <summary>
		/// The DNS server replied with "Format Error" status code.
		/// </summary>
		/// <remarks>The name server was unable to interpret the query.</remarks>
		// Token: 0x040000F0 RID: 240
		public const int DnsFormatErrorReply = 220;

		/// <summary>
		/// The DNS server replied with "Server failure" status code.
		/// </summary>
		/// <remarks>The name server was unable to process this query due to a problem with the name server.</remarks>
		// Token: 0x040000F1 RID: 241
		public const int DnsFailureReply = 221;

		/// <summary>
		/// The DNS server replied with "Name Error" status code.
		/// </summary>
		/// <remarks>Meaningful only for responses from an authoritative name server,
		/// this code signifies that the domain name referenced in the query does not exist.</remarks>
		// Token: 0x040000F2 RID: 242
		public const int DnsNameErrorReply = 222;

		/// <summary>
		/// The DNS server replied with "Not Implemented" status code.
		/// </summary>
		/// <remarks>The name server does not support the requested kind of query.</remarks>
		// Token: 0x040000F3 RID: 243
		public const int DnsNotSupportedReply = 223;

		/// <summary>
		/// The DNS server replied with "Refused" status code.
		/// </summary>
		/// <remarks>The name server refuses to perform the specified operation for
		/// policy reasons.  For example, a name server may not wish to provide the
		/// information to the particular requester, or a name server may not wish to perform
		/// a particular operation (e.g., zone transfer) for particular data.</remarks>
		// Token: 0x040000F4 RID: 244
		public const int DnsQueryRefusedReply = 224;

		/// <summary>
		/// The DNS server replied with unknown status code.
		/// </summary>
		// Token: 0x040000F5 RID: 245
		public const int DnsUnknownReply = 225;

		/// <summary>
		/// At least one SMTP relay server must be specified in order to start the requested operation.
		/// </summary>
		/// <remarks>For instance, <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> collection must contain
		/// at least one SMTP relay server in order to connect or send mail to an SMTP relay server.</remarks>
		// Token: 0x040000F6 RID: 246
		public const int NoSmtpServersSpecified = 300;

		/// <summary>
		/// Not yet sent initial greeting to the SMTP server. Call <see cref="M:MailBee.SmtpMail.Smtp.Hello" /> first.
		/// </summary>
		// Token: 0x040000F7 RID: 247
		public const int NotHelloed = 310;

		/// <summary>
		/// The SMTP server does not support any ESMTP extensions.
		/// </summary>
		// Token: 0x040000F8 RID: 248
		public const int EhloNotSupported = 311;

		/// <summary>
		/// No sender is specified for the mail message. No longer used.
		/// </summary>
		/// <remarks>Since MailBee.NET Objects v11.2, this error never happens as it's now allowed to send with empty MAIL FROM (no sender).</remarks>
		// Token: 0x040000F9 RID: 249
		public const int NoSender = 312;

		/// <summary>
		/// The SMTP server refused the e-mail address of the mail message sender.
		/// </summary>
		// Token: 0x040000FA RID: 250
		public const int BadSender = 313;

		/// <summary>
		/// No recipients are specified for the mail message.
		/// </summary>
		// Token: 0x040000FB RID: 251
		public const int NoRecipients = 314;

		/// <summary>
		/// The SMTP server refused the e-mail address of the mail message recipient.
		/// </summary>
		// Token: 0x040000FC RID: 252
		public const int BadRecipient = 315;

		/// <summary>
		/// The SMTP server refused the e-mail addresses of all the recipients of the mail message.
		/// </summary>
		// Token: 0x040000FD RID: 253
		public const int NoAllowedRecipients = 316;

		/// <summary>
		/// The SMTP server responded with a negative reply to the DATA command.
		/// </summary>
		// Token: 0x040000FE RID: 254
		public const int DataNotAllowed = 317;

		/// <summary>
		/// The SMTP server rejected the message data sent by the client.
		/// </summary>
		/// <remarks>The most common reasons of this error:
		/// <list type="bullet">
		/// <item><description>The message is too large</description></item>
		/// <item><description>The server thinks the message contains SPAM or virus</description></item>
		/// <item><description>The message contains invalid headers</description></item>
		/// <item><description>The message sender and/or recipients specified in the message header
		/// differ from the actual sender/recipients, and the server does not allow this (the developer may consider adding
		/// Resent-From: header to the message specifying the actual sender e-mail address as the header value)</description></item>
		/// </list>
		/// </remarks>
		// Token: 0x040000FF RID: 255
		public const int BadMessageData = 318;

		/// <summary>
		/// The server responded with a negative reply to BDAT command (although the server claims to support
		/// CHUNKING extension).
		/// </summary>
		/// <value>The developer may consider to disable CHUNKING by setting
		/// <see cref="F:MailBee.SmtpMail.ExtendedSmtpOptions.NoChunking" /> flag in
		/// <see cref="P:MailBee.SmtpMail.SmtpServer.SmtpOptions" /> value.</value>
		// Token: 0x04000100 RID: 256
		public const int BdatRejected = 319;

		/// <summary>
		/// The message is too large.
		/// </summary>
		/// <remarks>This error occurs when the server supports SIZE extension, and the fact
		/// of exceeding the maximum allowed message size can be determined before actual submission of the message
		/// to the server.</remarks>
		// Token: 0x04000101 RID: 257
		public const int MessageDataTooLarge = 320;

		/// <summary>
		/// 7bit-to-8bit conversion of the message data is required.
		/// </summary>
		/// <remarks>Occurs if the following conditions are met:
		/// <list type="bullet">
		/// <item><description>The message contains 8bit data</description></item>
		/// <item><description>The server does not support transmitting 8bit data</description></item>
		/// <item><description>MailBee is told not to ignore 7bit-to-8bit issue
		/// (<see cref="P:MailBee.SmtpMail.Smtp.Conversion8BitTo7bit" /> value is not
		/// <see cref="F:MailBee.SmtpMail.Smtp8bitDataConversion.DoNothing" />)</description></item>
		/// </list>
		/// </remarks>
		// Token: 0x04000102 RID: 258
		public const int Conversion8bitTo7Bit = 330;

		/// <summary>
		/// At least one DNS or SMTP relay server must be specified in order to send mail.
		/// </summary>
		/// <remarks>Either <see cref="P:MailBee.SmtpMail.Smtp.SmtpServers" /> or <see cref="P:MailBee.SmtpMail.Smtp.DnsServers" />
		/// collection must contain at least one SMTP relay or DNS server in order to send mail.</remarks>
		// Token: 0x04000103 RID: 259
		public const int NoSmtpOrDnsServersSpecified = 400;

		/// <summary>
		/// The list of MX servers of recipient domains is empty.
		/// </summary>
		/// <remarks>Please contact AfterLogic support team if you encounter this error.</remarks>
		// Token: 0x04000104 RID: 260
		public const int NoDomainsToSendFor = 401;

		/// <summary>
		/// The list of recipient domains is empty.
		/// </summary>
		/// <remarks>Please contact AfterLogic support team if you encounter this error.</remarks>
		// Token: 0x04000105 RID: 261
		public const int NoDomainsForMXLookup = 402;

		/// <summary>
		/// Cannot perform DNS query for an empty host name.
		/// </summary>
		// Token: 0x04000106 RID: 262
		public const int EmptyHostNameForDnsQuery = 403;

		/// <summary>
		/// It's known (from the DNS cache) that the requested domain name does not exist.
		/// </summary>
		/// <remarks>It does not make sense to make DNS MX query regarding the domain name
		/// since the previous attempt to do so produced negative response from the DNS server and this fact was recorded in the DNS cache.
		/// The developer can use <see cref="M:MailBee.DnsMX.DnsCache.Clear" /> and <see cref="P:MailBee.DnsMX.DnsCache.Timeout" />
		/// members of <see cref="T:MailBee.DnsMX.DnsCache" /> class to affect this behavior.</remarks>
		// Token: 0x04000107 RID: 263
		public const int InvalidDomainInCache = 410;

		/// <summary>
		/// It's known (from the DNS cache) that all DNS MX records for the domain point to dead hosts.
		/// </summary>
		/// <remarks>It does not make sense to connect to any of the SMTP MX server of this domain
		/// since the previous attempt to do so failed and this fact was recorded in the DNS cache.
		/// The developer can use <see cref="M:MailBee.DnsMX.DnsCache.Clear" /> and <see cref="P:MailBee.DnsMX.DnsCache.Timeout" />
		/// members of <see cref="T:MailBee.DnsMX.DnsCache" /> class to affect this behavior.</remarks>
		// Token: 0x04000108 RID: 264
		public const int DeadDomainSmtpMXesInCache = 411;

		/// <summary>
		/// The POP3 server does not support optional AUTH command. SASL authentication will be disabled.
		/// </summary>
		// Token: 0x04000109 RID: 265
		public const int Pop3AuthCommandUnknown = 500;

		/// <summary>
		/// The POP3 server does not support optional CAPA command. Certain POP3 extensions will be disabled.
		/// </summary>
		// Token: 0x0400010A RID: 266
		public const int Pop3CapaCommandUnknown = 501;

		/// <summary>
		/// This command requires a folder be selected on the IMAP4 server. Call <see cref="M:MailBee.ImapMail.Imap.SelectFolder(System.String)" /> or <see cref="M:MailBee.ImapMail.Imap.ExamineFolder(System.String)" /> first.
		/// </summary>
		// Token: 0x0400010B RID: 267
		public const int ImapFolderNotSelected = 600;

		/// <summary>
		/// No required data found in the server response.
		/// </summary>
		// Token: 0x0400010C RID: 268
		public const int ImapResponseNotFound = 610;

		/// <summary>
		/// The message with the specified index does not exist on the server.
		/// </summary>
		// Token: 0x0400010D RID: 269
		public const int ImapMessageIndexNotFound = 611;

		/// <summary>
		/// No required mail message data found in the server response.
		/// </summary>
		// Token: 0x0400010E RID: 270
		public const int NoMessageInImapResponse = 612;

		/// <summary>
		/// The envelope data is corrupted or incorrect. Some properties of <see cref="T:MailBee.ImapMail.Envelope" /> object
		/// may contain invalid values.
		/// </summary>
		// Token: 0x0400010F RID: 271
		public const int InvalidImapEnvelope = 613;

		/// <summary>
		/// The IMAP4 server does not support UIDPLUS capability required for the current operation to complete.
		/// </summary>
		// Token: 0x04000110 RID: 272
		public const int ImapUidPlusNotSupported = 620;

		/// <summary>
		/// The IMAP4 server does not support QUOTA capability required to obtain account and folder quotas.
		/// </summary>
		// Token: 0x04000111 RID: 273
		public const int ImapQuotaNotSupported = 621;

		/// <summary>
		/// The IMAP4 server does not support IDLE capability required to go into IDLE mode.
		/// </summary>
		// Token: 0x04000112 RID: 274
		public const int ImapIdleNotSupported = 622;

		/// <summary>
		/// The IMAP4 server does not support SORT capability required to perform sorted search.
		/// </summary>
		// Token: 0x04000113 RID: 275
		public const int ImapSortNotSupported = 623;

		/// <summary>
		/// The IMAP4 server does not support NAMESPACE capability.
		/// </summary>
		// Token: 0x04000114 RID: 276
		public const int ImapNamespaceNotSupported = 624;

		/// <summary>
		/// Client-side EWS error occured.
		/// </summary>
		// Token: 0x04000115 RID: 277
		public const int EwsLocalException = 700;

		/// <summary>
		/// Server-side EWS error occured.
		/// </summary>
		// Token: 0x04000116 RID: 278
		public const int EwsRemoteException = 701;

		/// <summary>
		/// EWS folder not found.
		/// </summary>
		// Token: 0x04000117 RID: 279
		public const int EwsFolderNotFound = 710;

		/// <summary>
		/// EWS folder already exists.
		/// </summary>
		// Token: 0x04000118 RID: 280
		public const int EwsFolderAlreadyExists = 711;

		/// <summary>
		/// The supplied data does not have a valid TNEF signature.
		/// </summary>
		// Token: 0x04000119 RID: 281
		public const int TnefSignatureInvalid = 1000;

		/// <summary>
		/// Unexpected end of TNEF stream.
		/// </summary>
		// Token: 0x0400011A RID: 282
		public const int TnefUnexpectedEndOfStream = 1001;

		/// <summary>
		/// Invalid TNEF level type.
		/// </summary>
		// Token: 0x0400011B RID: 283
		public const int TnefLevelTypeInvalid = 1002;

		/// <summary>
		/// Invalid checksum on TNEF attribute.
		/// </summary>
		// Token: 0x0400011C RID: 284
		public const int TnefAttributeChecksumInvalid = 1003;

		/// <summary>
		/// Invalid TNEF attribute level.
		/// </summary>
		// Token: 0x0400011D RID: 285
		public const int TnefAttributeLevelInvalid = 1004;

		/// <summary>
		/// Unknown MAPI type of TNEF data.
		/// </summary>
		// Token: 0x0400011E RID: 286
		public const int TnefMapiTypeUnknown = 1005;

		/// <summary>
		/// Invalid TNEF Guid.
		/// </summary>
		// Token: 0x0400011F RID: 287
		public const int TnefGuidInvalid = 1006;

		/// <summary>
		/// Invalid compressed-RTF header.
		/// </summary>
		// Token: 0x04000120 RID: 288
		public const int TnefCompressedRtfHeaderInvalid = 1007;

		/// <summary>
		/// Compressed-RTF data size mismatch.
		/// </summary>
		// Token: 0x04000121 RID: 289
		public const int TnefCompressedRtfDataSizeMismatch = 1008;

		/// <summary>
		/// Compressed-RTF CRC32 failed.
		/// </summary>
		// Token: 0x04000122 RID: 290
		public const int TnefCompressedRtfCrc32Failed = 1009;

		/// <summary>
		/// Unknown compression type.
		/// </summary>
		// Token: 0x04000123 RID: 291
		public const int TnefUnknownRtfCompressionType = 1010;

		/// <summary>
		/// Invalid MAPI property type of TNEF data.
		/// </summary>
		// Token: 0x04000124 RID: 292
		public const int TnefMapiPropTypeInvalid = 1011;

		/// <summary>
		/// Invalid MAPI property value of TNEF data.
		/// </summary>
		// Token: 0x04000125 RID: 293
		public const int TnefMapiValueInvalid = 1012;

		/// <summary>
		/// Win32 function related to a crypto provider API returned an error.
		/// </summary>
		// Token: 0x04000126 RID: 294
		public const int CryptoProviderWin32Error = 1100;

		/// <summary>
		/// Win32 function related to certificate store API returned an error.
		/// </summary>
		// Token: 0x04000127 RID: 295
		public const int CertificateStoreWin32Error = 1101;

		/// <summary>
		/// Certificate-related Win32 function returned an error.
		/// </summary>
		// Token: 0x04000128 RID: 296
		public const int CertificateWin32Error = 1102;

		/// <summary>
		/// S/MIME-related Win32 function returned an error.
		/// </summary>
		// Token: 0x04000129 RID: 297
		public const int SmimeWin32Error = 1103;

		/// <summary>
		/// Certificate validation failed.
		/// </summary>
		/// <remarks>The developer can use <see cref="M:MailBee.Security.Certificate.Validate" /> method
		/// to find out which properties of the certificate failed.</remarks>
		// Token: 0x0400012A RID: 298
		public const int CertificateValidationError = 1110;

		/// <summary>
		/// Could not restore the certificate from the supplied data.
		/// </summary>
		// Token: 0x0400012B RID: 299
		public const int CertificateDataInvalid = 1111;

		/// <summary>
		/// Not impersonated yet. Call <see cref="M:MailBee.Security.Impersonation.LogonAs(System.String,System.String,System.String)" /> first.
		/// </summary>
		// Token: 0x0400012C RID: 300
		public const int NotImpersonated = 1120;

		/// <summary>
		/// Impersonation-related WinAPI function returned an error.
		/// </summary>
		// Token: 0x0400012D RID: 301
		public const int ImpersonationWin32Error = 1121;

		/// <summary>
		/// Could not decode the private key.
		/// </summary>
		// Token: 0x0400012E RID: 302
		public const int CryptoPrivateKeyInvalid = 1130;

		/// <summary>
		/// An OLE2 parsing error occured.
		/// </summary>
		/// <remarks>This error occurs when it's not possible to parse an OLE2 document like Outlook .MSG file.</remarks>
		// Token: 0x0400012F RID: 303
		public const int OleDocParsingError = 1200;

		/// <summary>
		/// An OLE2 building error occured.
		/// </summary>
		/// <remarks>This error occurs when it's not possible to build an OLE2 document like Outlook .MSG file.</remarks>
		// Token: 0x04000130 RID: 304
		public const int OleDocBuildingError = 1201;

		/// <summary>
		/// Outlook .PST file parsing error occured.
		/// </summary>
		/// <remarks>This error occurs when it's not possible to parse data from Outlook .PST file.
		/// For instance, "Unrecognised PST File version: 36." error means that you're trying to open .OST file produced by Outlook 2013 or higher
		/// (that format is not supported).
		/// </remarks>
		// Token: 0x04000131 RID: 305
		public const int OutlookPstParsingError = 1210;
	}
}
