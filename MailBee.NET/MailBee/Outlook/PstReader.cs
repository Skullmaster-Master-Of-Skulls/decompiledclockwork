using System;
using System.IO;
using a;
using a.b;

namespace MailBee.Outlook
{
	/// <summary>
	/// Provides methods for parsing Outlook .PST message database file
	/// into a collection of folders and items.
	/// </summary>
	/// <remarks>
	/// <para><see cref="T:MailBee.Outlook.PstReader" /> class parses a .PST file, extracts its tree-like structure (folders and other items
	/// like messages, contacts, tasks, etc), and provides access to the extracted data.</para>
	/// <para>You can parse very large .PST files with this method as it does not parse the file at once. Instead, it allows you
	/// to iterate though the collection of folders or items at any nesting level, processing items one-by-one and thus reducing
	/// memory usage.</para>
	/// <para>Prior to creating instances of this class, the correct license key must be set. See <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property for details.</para>
	/// </remarks>
	/// <example>This sample enumerates Outlook .PST file as a folder tree and then saves all objects as .EML files
	/// in their respective folders. This way, you get the same filesystem structure as you had in .PST file.
	/// <note>In this sample, it's assumed the license key is already set outside (such as in app.config file). Otherwise, use <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property
	/// to unlock the component.</note>
	/// <code lang="C#">
	/// // To use the code below, import these namespaces at the top of your code.
	/// using System;
	/// using System.IO;
	/// using MailBee.Outlook;
	/// using MailBee.Mime;
	///
	/// class Sample
	/// {
	/// 	static void Main(string[] args)
	/// 	{
	/// 		PstReader reader = new PstReader(@"C:\OutlookMessageBase\Outlook.pst");
	///
	/// 		string outPath = @"C:\OutlookMessageBase\PstOutputDir";
	///
	/// 		PstFolderCollection pstColl = reader.GetPstRootFolders(true);
	///
	/// 		foreach (PstFolder fItem in pstColl)
	/// 		{
	/// 			int i = 0;
	/// 			Console.WriteLine(":::	" + fItem.Name);
	///
	/// 			string folderPath = Path.Combine(outPath, fItem.SafeName);
	/// 			if (!Directory.Exists(folderPath))
	/// 			{
	/// 				Directory.CreateDirectory(folderPath);
	/// 			}
	///
	/// 			foreach (PstItem item in fItem.Items)
	/// 			{
	/// 				if (item != null &amp;&amp; item.PstType == PstItemType.Message)
	/// 				{
	/// 					MailMessage msg = ((PstMessage) item).GetAsMailMessage();
	///
	/// 					Console.WriteLine(msg.Subject);
	///
	/// 					string fileName = Path.Combine(folderPath, string.Format("{0}_{1}.eml",
	/// 						PstMessage.MakeStringSafeForFileName(msg.Subject), i++));
	///
	/// 					// Charset fix.
	/// 					msg.Parser.CharsetMetaTagMode = CharsetMetaTagProcessing.RemoveCharsetMetaTag;
	/// 					msg.Charset = "UTF-8";
	/// 					msg.EncodeAllHeaders(System.Text.Encoding.UTF8, HeaderEncodingOptions.None);
	///
	/// 					msg.SaveMessage(fileName);
	///
	/// 					//msg = null;
	/// 					//GC.Collect(); // For big amount of large messages
	/// 				}
	/// 			}
	/// 		}
	/// 	}
	/// }
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import these namespaces at the top of your code.
	/// Imports System
	/// Imports System.IO
	/// Imports MailBee.Outlook
	/// Imports MailBee.Mime
	///
	/// Class Sample
	/// 	Shared Sub Main(ByVal args() As String)
	/// 		Dim reader As PstReader = New PstReader("C:\OutlookMessageBase\Outlook.pst")
	///
	/// 		Dim outPath As String = "C:\OutlookMessageBase\PstOutputDir"
	///
	/// 		Dim pstColl As PstFolderCollection = reader.GetPstRootFolders(True)
	///
	/// 		Dim fItem As PstFolder
	/// 		For Each fItem In pstColl
	/// 			Dim i As Integer = 0
	/// 			Console.WriteLine(":::	" &amp; fItem.Name)
	///
	/// 			Dim folderPath As String = Path.Combine(outPath, fItem.SafeName)
	/// 			If Not Directory.Exists(folderPath) Then
	/// 				Directory.CreateDirectory(folderPath)
	/// 			End If
	///
	/// 			Dim item As PstItem
	/// 			For Each item In fItem.Items
	/// 				If Not item Is Nothing And item.PstType = PstItemType.Message Then
	/// 					Dim msg As MailMessage = (CType(item, PstMessage)).GetAsMailMessage()
	///
	/// 					Console.WriteLine(msg.Subject)
	///
	/// 					i = i + 1
	/// 					Dim fileName As String = Path.Combine(folderPath, String.Format("{0}_{1}.eml", _
	/// 					 PstMessage.MakeStringSafeForFileName(msg.Subject), i))
	///
	/// 					' Charset fix.
	/// 					msg.Parser.CharsetMetaTagMode = CharsetMetaTagProcessing.RemoveCharsetMetaTag
	/// 					msg.Charset = "UTF-8"
	/// 					msg.EncodeAllHeaders(System.Text.Encoding.UTF8, HeaderEncodingOptions.None)
	///
	/// 					msg.SaveMessage(fileName)
	///
	/// 					'msg = Nothing
	/// 					'GC.Collect() 'For big amount of large messages
	/// 				End If
	/// 			Next
	/// 		Next
	/// 	End Sub
	/// End Class
	/// </code>
	/// </example>
	// Token: 0x020005B8 RID: 1464
	public class PstReader
	{
		/// <overloads>Creates an instance of <see cref="T:MailBee.Outlook.PstReader" /> class.</overloads>
		/// <summary>
		/// Creates an instance of <see cref="T:MailBee.Outlook.PstReader" /> class and opens the specified .PST file.
		/// </summary>
		/// <param name="pstFilePath">The path to the file containing the .PST database.</param>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET Outlook Converter not licensed.</exception>
		/// <remarks>This overload requires the license key be already set (such as with <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property,
		/// app.config, web.config, or in Windows registry).</remarks>
		// Token: 0x0600311C RID: 12572 RVA: 0x000E678E File Offset: 0x000E578E
		public PstReader(string pstFilePath)
			: this(pstFilePath, null)
		{
		}

		/// <summary>
		/// Creates a new .PST reader, unlocks it and loads .PST database from the specified file.
		/// </summary>
		/// <param name="pstFilePath">The path to the file containing the .PST database.</param>
		/// <param name="licenseKey">The license key. Can be a null reference (<b>Nothing</b> in Visual Basic) in case
		/// if the product is already unlocked (the license key was specified in app.config, web.config, Windows registry, or
		/// in <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property).</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="pstFilePath" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET Outlook Converter not licensed and the supplied license key is invalid.</exception>
		// Token: 0x0600311D RID: 12573 RVA: 0x000E6798 File Offset: 0x000E5798
		public PstReader(string pstFilePath, string licenseKey)
		{
			PstReader.a(licenseKey);
			this.a = new bs(pstFilePath);
		}

		/// <summary>
		/// Creates an instance of <see cref="T:MailBee.Outlook.PstReader" /> class and loads .PST database from a stream.
		/// </summary>
		/// <param name="pstStream">The stream containing the .PST database.</param>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET Outlook Converter not licensed.</exception>
		/// <remarks>This overload requires the license key be already set (such as with <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property,
		/// app.config, web.config, or in Windows registry).</remarks>
		// Token: 0x0600311E RID: 12574 RVA: 0x000E67B2 File Offset: 0x000E57B2
		public PstReader(Stream pstStream)
			: this(pstStream, null)
		{
		}

		/// <summary>
		/// Creates a new .PST reader and loads .PST database from a stream.
		/// </summary>
		/// <param name="pstStream">The stream containing the .PST database.</param>
		/// <param name="licenseKey">The license key. Can be a null reference (<b>Nothing</b> in Visual Basic) in case
		/// if the product is already unlocked (the license key was specified in app.config, web.config, Windows registry, or
		/// in <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property).</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="pstStream" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeStreamException">A stream error occurred.</exception>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET Outlook Converter not licensed and the supplied license key is invalid.</exception>
		// Token: 0x0600311F RID: 12575 RVA: 0x000E67BC File Offset: 0x000E57BC
		public PstReader(Stream pstStream, string licenseKey)
		{
			PstReader.a(licenseKey);
			this.a = new bs(pstStream);
		}

		/// <summary>
		/// Closes the opened .PST stream.
		/// </summary>
		// Token: 0x06003120 RID: 12576 RVA: 0x000E67D6 File Offset: 0x000E57D6
		public void Close()
		{
			this.a.c();
		}

		/// <summary>
		/// Gets the list of root folders which are present in the .PST file or stream.
		/// </summary>
		/// <param name="includeSubFolders">If <b>true</b>, all subfolders will be included in
		/// the resulting list; otherwise, only the top level folders without their own sub-folders.</param>
		/// <returns>A <see cref="T:MailBee.Outlook.PstFolderCollection" /> object representing the folder collection.</returns>
		/// <remarks>
		/// <para>The returned folders may contain their own sub-folders and other items like e-mail messages,
		/// contacts, appointments, tasks, etc.</para>
		/// <para><paramref name="includeSubFolders" /> is <b>true</b>, you'll get all the folders on all nesting levels as
		/// a single flat list. When iterating through this list, you can use <see cref="P:MailBee.Outlook.PstFolder.Name" /> property to get
		/// full folder name including all parent folder names. <see cref="P:MailBee.Outlook.PstFolder.ShortName" /> gives you the name of the folder itself.</para>
		/// <para>If you're not using flat list and specified <paramref name="includeSubFolders" /> as <b>false</b>, you can
		/// still get the list of sub-folders for each folder using its <see cref="M:MailBee.Outlook.PstFolder.GetPstSubFolders(System.Boolean)" /> method (and then recursively repeat
		/// the same if sub-folders have their own sub-folders, etc).</para>
		/// <para>
		/// The delimiter which is used to separate levels of folder names is: "\".</para>
		/// </remarks>
		/// <example>The example is available in <see cref="T:MailBee.Outlook.PstReader" /> topic. That example specifies <paramref name="includeSubFolders" /> as <b>true</b> and thus
		/// all folders and sub-folders are returned as a single flat list. Thus, there is no need to use recursion in order to traverse through
		/// the entire folder tree.
		/// </example>
		// Token: 0x06003121 RID: 12577 RVA: 0x000E67E3 File Offset: 0x000E57E3
		public PstFolderCollection GetPstRootFolders(bool includeSubFolders)
		{
			return this.GetPstRootFolders(includeSubFolders, "\\");
		}

		/// <overloads>Gets the list of root folders which are present in the .PST file or stream.</overloads>
		/// <summary>
		/// Gets the list of root folders which are present in the .PST file or stream
		/// with specified delimiter which is used as a hierarchy delimiter of separate
		/// levels of folder names.
		/// </summary>
		/// <param name="includeSubFolders">If <b>true</b>, all subfolders will be included in
		/// the resulting list; otherwise, only the top level folders without their own sub-folders.</param>
		/// <param name="delimiter">The string used to separate levels of hierarchy of folder names.
		/// </param>
		/// <returns>A <see cref="T:MailBee.Outlook.PstFolderCollection" /> object representing the folder collection.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="delimiter" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x06003122 RID: 12578 RVA: 0x000E67F1 File Offset: 0x000E57F1
		public PstFolderCollection GetPstRootFolders(bool includeSubFolders, string delimiter)
		{
			return new PstFolder(this.a.b()).GetPstSubFolders(includeSubFolders, delimiter);
		}

		/// <summary>
		/// Gets the PST folder by its ID.
		/// <seealso cref="P:MailBee.Outlook.PstFolder.PstID" />
		/// </summary>
		/// <param name="pstID">The PST ID value of the folder to be retrieved.</param>
		/// <returns>A <see cref="T:MailBee.Outlook.PstFolder" /> object representing the folder.</returns>
		/// <remarks>To learn the ID value of certain folder (so that you can later pass it to this method), you can
		/// use its <see cref="P:MailBee.Outlook.PstFolder.PstID" /> property.
		/// </remarks>
		// Token: 0x06003123 RID: 12579 RVA: 0x000E680C File Offset: 0x000E580C
		public PstFolder GetFolderByID(int pstID)
		{
			PstFolder pstFolder;
			try
			{
				pstFolder = new PstFolder((global::a.b.bj)ii.a(this.a, (long)pstID));
			}
			catch (MailBeePstParsingException)
			{
				pstFolder = null;
			}
			return pstFolder;
		}

		/// <summary>
		/// Gets the PST item by its ID.
		/// <seealso cref="P:MailBee.Outlook.PstItem.PstID" />
		/// </summary>
		/// <param name="pstID">The PST ID value of the item to be retrieved.</param>
		/// <returns>A PST item representing the item.</returns>
		/// <remarks>
		/// <para>
		/// The possible types of the returned value are: <see cref="T:MailBee.Outlook.PstMessage" />, <see cref="T:MailBee.Outlook.PstAppointment" />,
		/// <see cref="T:MailBee.Outlook.PstContact" />, <see cref="T:MailBee.Outlook.PstTask" />, <see cref="T:MailBee.Outlook.PstActivity" />,
		/// <see cref="T:MailBee.Outlook.PstRss" />, <see cref="T:MailBee.Outlook.PstDistList" />, and generic <see cref="T:MailBee.Outlook.PstItem" /> for unknown types.</para>
		/// <para>To learn the ID value of certain item (so that you can later pass it to this method), you can
		/// use its <b>PstID</b> property (such as <see cref="P:MailBee.Outlook.PstItem.PstID" />).</para>
		/// </remarks>
		// Token: 0x06003124 RID: 12580 RVA: 0x000E684C File Offset: 0x000E584C
		public PstItem GetItemByID(int pstID)
		{
			ii ii;
			try
			{
				ii = ii.a(this.a, (long)pstID);
			}
			catch (MailBeePstParsingException)
			{
				return null;
			}
			string text = ii.gr();
			uint num = global::b.a(text);
			if (num <= 1485052734U)
			{
				if (num != 588408751U)
				{
					if (num != 1174848134U)
					{
						if (num == 1485052734U)
						{
							if (text == "IPM.Task")
							{
								return new PstTask((cv)ii);
							}
						}
					}
					else if (text == "IPM.Activity")
					{
						return new PstActivity((fm)ii);
					}
				}
				else if (text == "IPM.DistList")
				{
					return new PstDistList((el)ii);
				}
			}
			else if (num <= 2731351271U)
			{
				if (num != 1779978289U)
				{
					if (num == 2731351271U)
					{
						if (text == "IPM.Note")
						{
							return new PstMessage((co)ii);
						}
					}
				}
				else if (text == "IPM.Contact")
				{
					return new PstContact((fo)ii);
				}
			}
			else if (num != 2985546876U)
			{
				if (num == 3546511779U)
				{
					if (text == "IPM.Post.Rss")
					{
						return new PstRss((h5)ii);
					}
				}
			}
			else if (text == "IPM.Appointment")
			{
				return new PstAppointment((by)ii);
			}
			if (ii is co)
			{
				return new PstMessage((co)ii);
			}
			return new PstItem(ii);
		}

		/// <summary>
		/// Assigns the license key.
		/// </summary>
		/// <value>A string value which contains the license key which unlocks the component.
		/// This property is write-only.</value>
		/// <exception cref="T:MailBee.MailBeeLicenseException">The license key is invalid.</exception>
		/// <remarks>
		/// This property is obsolete. Use <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> instead.
		/// </remarks>
		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06003125 RID: 12581 RVA: 0x000E69D4 File Offset: 0x000E59D4
		// (set) Token: 0x06003126 RID: 12582 RVA: 0x000E69E0 File Offset: 0x000E59E0
		[Obsolete("This property is obsolete. Use MailBee.Global.LicenseKey instead.")]
		public static string LicenseKey
		{
			get
			{
				return Resources.Instance.LicenseKeyIsWriteOnlyWarning;
			}
			set
			{
				Global.u = global::a.bn.a(value, typeof(PstReader));
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06003127 RID: 12583 RVA: 0x000E69F7 File Offset: 0x000E59F7
		internal static global::a.bm License
		{
			get
			{
				return Global.u;
			}
		}

		// Token: 0x06003128 RID: 12584 RVA: 0x000E6A00 File Offset: 0x000E5A00
		internal static void a(string A_0)
		{
			try
			{
				Global.a(typeof(PstReader), A_0);
			}
			catch (MailBeeLicenseException ex)
			{
				try
				{
					Global.a(typeof(MsgConvert), A_0);
				}
				catch (MailBeeLicenseException)
				{
					throw ex;
				}
			}
		}

		/// <summary>
		/// Gets the number of days left to the date of the trial license key expiration.
		/// </summary>
		/// <value>An integer value indicating the number of days left to the date of
		/// the trial license key expiration, or -1 if the permanent license key is used.</value>
		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06003129 RID: 12585 RVA: 0x000E6A54 File Offset: 0x000E5A54
		public int TrialDaysLeft
		{
			get
			{
				return Global.u.b();
			}
		}

		// Token: 0x0400204A RID: 8266
		private bs a;
	}
}
