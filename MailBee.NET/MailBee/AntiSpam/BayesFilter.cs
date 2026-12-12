using System;
using System.Collections;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using a;
using a.m;
using MailBee.Mime;

namespace MailBee.AntiSpam
{
	/// <summary>
	/// Provides properties and methods for checking e-mails messages for spam
	/// probability and learning the filter from proven spam and non-spam messages.
	/// </summary>
	/// <remarks>
	/// <para>The filter uses the existing database of spam and non-spam messages to score
	/// new messages in the range of 0-100%. 0% corresponds to absolutely non-spam message,
	/// 100% corresponds to absolutely spam message.</para>
	/// <para>The key point is learning the filter: telling the filter which messages
	/// are spam or non-spam. This is called training the filter.</para>
	/// <para>Initially, while the database is empty, the filter has no existing
	/// messages which to compare with the message in question.</para>
	/// <para>Thus, the first task is to train the filter with several hundreds of typical spam and
	/// non-spam messages you usually get. This will increase the filter efficiency from zero
	/// to the suitable value. The training should, however, continue in the future to further
	/// improve the quality of spam recognition. The larger database is, the better spam/non-spam
	/// recognition is.</para>
	/// <para>The filter will operate correctly ONLY if it was trained with a good number of spam
	/// AND non-spam messages.</para>
	/// <para>You can train the filter using <see cref="M:MailBee.AntiSpam.BayesFilter.TrainFilter(MailBee.Mime.MailMessage,System.Boolean)" /> method.</para>
	/// <para>To score a message (determine if it's spam or not), use <see cref="M:MailBee.AntiSpam.BayesFilter.ScoreMessage(MailBee.Mime.MailMessage)" /> method.</para>
	/// <note>MailBee also supports other technologies which can be used as a sort of antispam check. They include DNS RBL filter (<see cref="T:MailBee.AntiSpam.RblFilter" /> class),
	/// full support of <see cref="T:MailBee.Security.DomainKeys" /> (signing and verification of e-mails using DomainKeys
	/// signatures) and DNX MX/Reverse DNS checks (see <see cref="M:MailBee.SmtpMail.Smtp.GetMXHosts(System.String)" /> and
	/// <see cref="M:MailBee.SmtpMail.Smtp.GetPtrData(System.String)" /> methods).</note>
	/// </remarks>
	/// <example>
	/// <para>This sample trains the Bayesian filter for spam and for non-spam messages;
	/// saves resulting database and scores sample e-mails for spam probability using
	/// this database.</para>
	/// <para>It's assumed the spam and non-spam samples are .EML files located in
	/// C:\AntiSpam\Spam and C:\AntiSpam\NonSpam folders respectively. The database
	/// itself (spam.dat and nonspam.dat) will be saved in C:\AntiSpam folder.</para>
	/// <code lang="C#">
	/// // To use the code below, import these namespaces at the top of your code.
	/// using System;
	/// using System.IO;
	/// using MailBee.Mime;
	/// using MailBee.AntiSpam;
	///
	/// class Sample
	/// {
	/// 	static void Main(string[] args)
	/// 	{
	/// 		BayesFilter filter = new BayesFilter();
	/// 		MailMessage msg = new MailMessage();
	///
	/// 		// Train Bayesian filter for spam messages.
	/// 		string[] files = Directory.GetFiles(@"C:\AntiSpam\Spam", "*.eml");
	/// 		foreach (string file in files)
	/// 		{
	/// 			msg.LoadMessage(file);
	/// 			filter.TrainFilter(msg, true); // Mark as spam.
	/// 		}
	///
	/// 		// Train Bayesian filter for non-spam messages.
	/// 		files = Directory.GetFiles(@"C:\AntiSpam\NonSpam", "*.eml");
	/// 		foreach (string file in files)
	/// 		{
	/// 			msg.LoadMessage(file);
	/// 			filter.TrainFilter(msg, false); // Mark as non-spam.
	/// 		}
	///
	/// 		// Save Bayesian database to disk.
	/// 		filter.SaveDatabase(@"C:\AntiSpam\spam.dat", @"C:\AntiSpam\nonspam.dat");
	///
	/// 		// Test our emails for spam.
	/// 		files = Directory.GetFiles(@"C:\AntiSpam\Emails", "*.eml");
	/// 		foreach (string file in files)
	/// 		{
	/// 			msg.LoadMessage(file);
	/// 			Console.WriteLine("Spam probability is: {0}%", filter.ScoreMessage(msg));
	/// 		}
	/// 	}
	/// }
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import these namespaces at the top of your code.
	/// Imports System.IO
	/// Imports MailBee.Mime
	/// Imports MailBee.AntiSpam
	///
	/// Module Sample
	/// 	Sub Main(ByVal args() As String)
	/// 		Dim filter As BayesFilter = New BayesFilter()
	/// 		Dim msg As MailMessage = New MailMessage()
	///
	/// 		' Train Bayesian filter for spam messages.
	/// 		Dim files() As String = Directory.GetFiles("C:\AntiSpam\Spam", "*.eml")
	/// 		For Each file As String In files
	/// 			msg.LoadMessage(file)
	/// 			filter.TrainFilter(msg, True) ' Mark as spam.
	/// 		Next
	///
	/// 		' Train Bayesian filter for non-spam messages.
	/// 		files = Directory.GetFiles("C:\AntiSpam\NonSpam", "*.eml")
	/// 		For Each file As String In files
	/// 			msg.LoadMessage(file)
	/// 			filter.TrainFilter(msg, False) ' Mark as non-spam.
	/// 		Next
	///
	/// 		' Save Bayesian database to disk.
	/// 		filter.SaveDatabase("C:\AntiSpam\spam.dat", "C:\AntiSpam\nonspam.dat")
	///
	/// 		' Test our emails for spam.
	/// 		files = Directory.GetFiles("C:\AntiSpam\Emails", "*.eml")
	/// 		For Each file As String In files
	/// 			msg.LoadMessage(file)
	/// 			Console.WriteLine("Spam probability is: {0}%", filter.ScoreMessage(msg))
	/// 		Next
	/// 	End Sub
	/// End Module
	/// </code>
	/// </example>
	// Token: 0x02000127 RID: 295
	public class BayesFilter
	{
		// Token: 0x06000952 RID: 2386 RVA: 0x0002BA24 File Offset: 0x0002AA24
		internal void b()
		{
			this.p = 0;
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0002BA2D File Offset: 0x0002AA2D
		internal void a(int A_0)
		{
			this.p = A_0;
		}

		/// <summary>
		/// Gets or sets the application-supplied method which will be executed if MailBee founds that
		/// spam or non-spam database file is locked when it needs to perform I/O operation with it.
		/// </summary>
		/// <value>The reference to the delegate to be called in case of spam or non-spam database being locked,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the delegate is not set.</value>
		/// <remarks>
		/// <para>In most cases, you won't need to write custom handler of locked spam databases and
		/// set this property. By default, when MailBee finds out that spam or non-spam database is locked,
		/// it sleeps the thread for 10 millisecs, then tries again (up to 100 times). This logic is satisfactory
		/// for most applications. But if your case is very special (for instance, you deal with a very slow disk storage),
		/// you may need to supply your own custom mechanism for this.</para>
		/// <para>See <see cref="T:MailBee.AntiSpam.LockedDatabaseDelegate" /> topic to learn more how to implement to write the delegate handler
		/// if you need to.</para>
		/// </remarks>
		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x0002BA36 File Offset: 0x0002AA36
		// (set) Token: 0x06000955 RID: 2389 RVA: 0x0002BA3E File Offset: 0x0002AA3E
		public LockedDatabaseDelegate OnLockedDatabase
		{
			get
			{
				return this.t;
			}
			set
			{
				this.t = value;
			}
		}

		/// <summary>
		/// Gets or sets if the filter should automatically learn during scoring
		/// messages on the words with the sufficient spam/non-spam weight.
		/// <seealso cref="P:MailBee.AntiSpam.BayesFilter.AutoLearningGradeAbove" />
		/// <seealso cref="P:MailBee.AntiSpam.BayesFilter.AutoLearningGradeBelow" />
		/// </summary>
		/// <value>
		/// <b>true</b> if all the words with the sufficient spam/non-spam weight
		/// detected during scoring the message should be added to the Bayesian
		/// database; <b>false</b> if no change of the database should take place.<br />
		/// The default value is <b>false</b>.
		/// </value>
		/// <remarks>
		/// If <see cref="P:MailBee.AntiSpam.BayesFilter.AutoLearning" /> is <b>true</b>, <see cref="M:MailBee.AntiSpam.BayesFilter.ScoreMessage(MailBee.Mime.MailMessage)" /> method
		/// will be able to update the database during its execution.
		/// To save changes, call <see cref="M:MailBee.AntiSpam.BayesFilter.SaveDatabase(System.String,System.String)" /> method prior your
		/// application finishes execution.
		/// <note>
		/// If you score multiple messages simultaneously in multi-threaded application,
		/// be aware that <see cref="P:MailBee.AntiSpam.BayesFilter.AutoLearning" /> option makes <see cref="M:MailBee.AntiSpam.BayesFilter.ScoreMessage(MailBee.Mime.MailMessage)" />
		/// method thread-unsafe.
		/// </note>
		/// </remarks>
		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x0002BA47 File Offset: 0x0002AA47
		// (set) Token: 0x06000957 RID: 2391 RVA: 0x0002BA4F File Offset: 0x0002AA4F
		public bool AutoLearning
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		/// <summary>
		/// Gets or sets the minimum score the message should get so that the filter will treat
		/// it as spam and automatically learn this.
		/// <seealso cref="P:MailBee.AntiSpam.BayesFilter.AutoLearningGradeBelow" />
		/// <seealso cref="P:MailBee.AntiSpam.BayesFilter.AutoLearning" />
		/// </summary>
		/// <value>
		/// The integer value in 0-100 range specifying the minimum score the message should
		/// get so that the filter will automatically learn from it as from spam sample.<br />
		/// The default value is 90.
		/// </value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is out of 0-100 range.
		/// </exception>
		/// <remarks>This property has no effect if <see cref="P:MailBee.AntiSpam.BayesFilter.AutoLearning" /> is <b>false</b>.</remarks>
		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x0002BA58 File Offset: 0x0002AA58
		// (set) Token: 0x06000959 RID: 2393 RVA: 0x0002BA60 File Offset: 0x0002AA60
		public int AutoLearningGradeAbove
		{
			get
			{
				return this.f;
			}
			set
			{
				if (value < 0 || value > 100)
				{
					throw new MailBeeInvalidArgumentException(23);
				}
				this.f = value;
			}
		}

		/// <summary>
		/// Gets or sets the maximum score the message should get so that the filter will treat
		/// it as non-spam and automatically learn this.
		/// <seealso cref="P:MailBee.AntiSpam.BayesFilter.AutoLearningGradeAbove" />
		/// <seealso cref="P:MailBee.AntiSpam.BayesFilter.AutoLearning" />
		/// </summary>
		/// <value>
		/// The integer value in 0-100 range specifying the maximum score the message should
		/// get so that the filter will automatically learn from it as from non-spam sample.<br />
		/// The default value is 5.
		/// </value>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is out of 0-100 range.
		/// </exception>
		/// <remarks>This property has no effect if <see cref="P:MailBee.AntiSpam.BayesFilter.AutoLearning" /> is <b>false</b>.</remarks>
		// Token: 0x170002DC RID: 732
		// (get) Token: 0x0600095A RID: 2394 RVA: 0x0002BA7A File Offset: 0x0002AA7A
		// (set) Token: 0x0600095B RID: 2395 RVA: 0x0002BA82 File Offset: 0x0002AA82
		public int AutoLearningGradeBelow
		{
			get
			{
				return this.g;
			}
			set
			{
				if (value < 0 || value > 100)
				{
					throw new MailBeeInvalidArgumentException(23);
				}
				this.g = value;
			}
		}

		/// <summary>
		/// Gets or sets the algorithm to be used for scoring messages.
		/// </summary>
		/// <value>
		/// The algorithm to be used for scoring messages.<br />
		/// The default value is <see cref="F:MailBee.AntiSpam.BayesAlgorithm.ChiSquareAlgorithm" />.
		/// </value>
		/// <remarks>
		/// Use <see cref="F:MailBee.AntiSpam.BayesAlgorithm.GrahamAlgorithm" /> for better speed;
		/// use <see cref="F:MailBee.AntiSpam.BayesAlgorithm.ChiSquareAlgorithm" /> for better accuracy.
		/// </remarks>
		// Token: 0x170002DD RID: 733
		// (get) Token: 0x0600095C RID: 2396 RVA: 0x0002BA9C File Offset: 0x0002AA9C
		// (set) Token: 0x0600095D RID: 2397 RVA: 0x0002BAA4 File Offset: 0x0002AAA4
		public BayesAlgorithm Algorithm
		{
			get
			{
				return this.j;
			}
			set
			{
				this.j = value;
			}
		}

		/// <summary>
		/// Creates an instance of <see cref="T:MailBee.AntiSpam.BayesFilter" /> class.
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET AntiSpam not licensed.</exception>
		/// <remarks>This overload requires the license key be already set (such as with <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property,
		/// app.config, web.config, or in Windows registry).</remarks>
		/// <overloads>Creates an instance of <see cref="T:MailBee.AntiSpam.BayesFilter" /> class.</overloads>
		// Token: 0x0600095E RID: 2398 RVA: 0x0002BAAD File Offset: 0x0002AAAD
		public BayesFilter()
			: this(null)
		{
		}

		/// <summary>
		/// Creates and unlocks an instance of <see cref="T:MailBee.AntiSpam.BayesFilter" /> class.
		/// </summary>
		/// <param name="licenseKey">The license key. Can be a null reference (<b>Nothing</b> in Visual Basic) in case
		/// if the product is already unlocked (the license key was specified in app.config, web.config, Windows registry, or
		/// in <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property).</param>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET AntiSpam not licensed and the supplied license key is invalid.</exception>
		// Token: 0x0600095F RID: 2399 RVA: 0x0002BAB8 File Offset: 0x0002AAB8
		public BayesFilter(string licenseKey)
		{
			BayesFilter.a(licenseKey);
			this.a = 3;
			this.b = 25;
			this.c = 20;
			this.d = true;
			this.e = false;
			this.f = 90;
			this.g = 5;
			this.h = true;
			this.i = true;
			this.j = BayesAlgorithm.ChiSquareAlgorithm;
			this.k = true;
			this.l = true;
			this.m = true;
			this.n = 0.0178;
			this.o = 0.52;
			this.p = 0;
			this.q = new Logger(null);
			this.q.Filename = "bayesflt.log";
			this.q.Enabled = false;
			this.r = new global::a.m.c(this);
			this.r.c(this.a);
			this.r.b(this.b);
			this.s = new global::a.m.e(this);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.AntiSpam.BayesFilter.LoadDatabase(System.String,System.String)" />.
		/// </summary>
		/// <param name="spamFilename">The full or relative path to the file containing spam samples.</param>
		/// <param name="nonSpamFilename">The full or relative path to the file containing non-spam samples.</param>
		/// <returns>A task that represents the asynchronous operation.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="spamFilename" /> or <paramref name="nonSpamFilename" /> is an empty string or
		/// a null reference (<b>Nothing</b> in Visual Basic).
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		// Token: 0x06000960 RID: 2400 RVA: 0x0002BBB8 File Offset: 0x0002ABB8
		public Task LoadDatabaseAsync(string spamFilename, string nonSpamFilename)
		{
			BayesFilter.b b;
			b.e = this;
			b.c = spamFilename;
			b.d = nonSpamFilename;
			b.b = AsyncTaskMethodBuilder.Create();
			b.a = -1;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = b.b;
			asyncTaskMethodBuilder.Start<BayesFilter.b>(ref b);
			return b.b.Task;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.AntiSpam.BayesFilter.LoadDatabase(System.IO.Stream,System.IO.Stream)" />.
		/// </summary>
		/// <param name="spamStream">An input stream containing spam samples.</param>
		/// <param name="nonSpamStream">An input stream containing non-spam samples.</param>
		/// <returns>A task that represents the asynchronous operation.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="spamStream" /> or <paramref name="nonSpamStream" />
		/// is a null reference (<b>Nothing</b> in Visual Basic).
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		// Token: 0x06000961 RID: 2401 RVA: 0x0002BC10 File Offset: 0x0002AC10
		public Task LoadDatabaseAsync(Stream spamStream, Stream nonSpamStream)
		{
			BayesFilter.c c;
			c.e = this;
			c.c = spamStream;
			c.d = nonSpamStream;
			c.b = AsyncTaskMethodBuilder.Create();
			c.a = -1;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = c.b;
			asyncTaskMethodBuilder.Start<BayesFilter.c>(ref c);
			return c.b.Task;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.AntiSpam.BayesFilter.SaveDatabase(System.String,System.String)" />.
		/// </summary>
		/// <param name="spamFilename">The full or relative path to the file containing spam samples.</param>
		/// <param name="nonSpamFilename">The full or relative path to the file containing non-spam samples.</param>
		/// <returns>A task that represents the asynchronous operation.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="spamFilename" /> or <paramref name="nonSpamFilename" /> is an empty string or
		/// a null reference (<b>Nothing</b> in Visual Basic).
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		// Token: 0x06000962 RID: 2402 RVA: 0x0002BC65 File Offset: 0x0002AC65
		public Task SaveDatabaseAsync(string spamFilename, string nonSpamFilename)
		{
			return this.SaveDatabaseAsync(spamFilename, nonSpamFilename, 0, true);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.AntiSpam.BayesFilter.SaveDatabase(System.IO.Stream,System.IO.Stream)" />.
		/// </summary>
		/// <param name="spamStream">An output stream containing spam samples.</param>
		/// <param name="nonSpamStream">An output stream containing non-spam samples.</param>
		/// <returns>A task that represents the asynchronous operation.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="spamStream" /> or <paramref name="nonSpamStream" />
		/// is a null reference (<b>Nothing</b> in Visual Basic).
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		// Token: 0x06000963 RID: 2403 RVA: 0x0002BC71 File Offset: 0x0002AC71
		public Task SaveDatabaseAsync(Stream spamStream, Stream nonSpamStream)
		{
			return this.SaveDatabaseAsync(spamStream, nonSpamStream, 0, true);
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.AntiSpam.BayesFilter.SaveDatabase(System.String,System.String,System.Int32,System.Boolean)" />.
		/// </summary>
		/// <param name="spamFilename">The full or relative path to the file containing spam samples.</param>
		/// <param name="nonSpamFilename">The full or relative path to the file containing non-spam samples.</param>
		/// <param name="threshold">Specifies how many times (at least) the word should
		/// appear in the database to keep it from removal during compacting the
		/// database. If the word appears less times then specified, it will be
		/// considered non-significant and thus will be removed. If zero, no words
		/// will be removed from the database.</param>
		/// <param name="saveAlways">If <b>true</b>, the method will save the database
		/// even if has not been modified since it had been loaded to memory;
		/// if <b>false</b>, the method will save it only if it has been modified.</param>
		/// <returns>A task that represents the asynchronous operation.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="spamFilename" /> or <paramref name="nonSpamFilename" /> is an empty string or
		/// a null reference (<b>Nothing</b> in Visual Basic).
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		// Token: 0x06000964 RID: 2404 RVA: 0x0002BC80 File Offset: 0x0002AC80
		public Task SaveDatabaseAsync(string spamFilename, string nonSpamFilename, int threshold, bool saveAlways)
		{
			BayesFilter.d d;
			d.f = this;
			d.c = spamFilename;
			d.d = nonSpamFilename;
			d.e = threshold;
			d.g = saveAlways;
			d.b = AsyncTaskMethodBuilder.Create();
			d.a = -1;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = d.b;
			asyncTaskMethodBuilder.Start<BayesFilter.d>(ref d);
			return d.b.Task;
		}

		/// <summary>
		/// async/await version of <see cref="M:MailBee.AntiSpam.BayesFilter.SaveDatabase(System.IO.Stream,System.IO.Stream,System.Int32,System.Boolean)" />.
		/// </summary>
		/// <param name="spamStream">An output stream containing spam samples.</param>
		/// <param name="nonSpamStream">An output stream containing non-spam samples.</param>
		/// <param name="threshold">Specifies how many times (at least) the word should
		/// appear in the database to keep it from removal during compacting the
		/// database. If the word appears less times then specified, it will be
		/// considered non-significant and thus will be removed. If zero, no words
		/// will be removed from the database.</param>
		/// <param name="saveAlways">If <b>true</b>, the method will save the database
		/// even if has not been modified since it had been loaded to memory;
		/// if <b>false</b>, the method will save it only if it has been modified.</param>
		/// <returns>A task that represents the asynchronous operation.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="spamStream" /> or <paramref name="nonSpamStream" />
		/// is a null reference (<b>Nothing</b> in Visual Basic).
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		// Token: 0x06000965 RID: 2405 RVA: 0x0002BCE8 File Offset: 0x0002ACE8
		public Task SaveDatabaseAsync(Stream spamStream, Stream nonSpamStream, int threshold, bool saveAlways)
		{
			BayesFilter.a a;
			a.f = this;
			a.c = spamStream;
			a.d = nonSpamStream;
			a.e = threshold;
			a.g = saveAlways;
			a.b = AsyncTaskMethodBuilder.Create();
			a.a = -1;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = a.b;
			asyncTaskMethodBuilder.Start<BayesFilter.a>(ref a);
			return a.b.Task;
		}

		/// <summary>
		/// Loads Bayesian database from disk.
		/// <seealso cref="M:MailBee.AntiSpam.BayesFilter.TrainFilter(MailBee.Mime.MailMessage,System.Boolean)" />
		/// <seealso cref="M:MailBee.AntiSpam.BayesFilter.SaveDatabase(System.String,System.String)" />
		/// </summary>
		/// <example>
		/// The example is available in <see cref="M:MailBee.AntiSpam.BayesFilter.TrainFilter(MailBee.Mime.MailMessage,System.Boolean)" /> topic.
		/// </example>
		/// <param name="spamFilename">The full or relative path to the file containing spam samples.</param>
		/// <param name="nonSpamFilename">The full or relative path to the file containing non-spam samples.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="spamFilename" /> or <paramref name="nonSpamFilename" /> is an empty string or
		/// a null reference (<b>Nothing</b> in Visual Basic).
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		/// <remarks>
		/// If you do not already have a database of spam/non-spam samples, you should
		/// first train the filter and populate the database by calling
		/// <see cref="M:MailBee.AntiSpam.BayesFilter.TrainFilter(MailBee.Mime.MailMessage,System.Boolean)" /> method for a significant number of spam and
		/// non-spam messages. You can save the resulting database using
		/// <see cref="M:MailBee.AntiSpam.BayesFilter.SaveDatabase(System.String,System.String)" /> method.
		/// </remarks>
		// Token: 0x06000966 RID: 2406 RVA: 0x0002BD50 File Offset: 0x0002AD50
		public void LoadDatabase(string spamFilename, string nonSpamFilename)
		{
			if (spamFilename == null || nonSpamFilename == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			spamFilename = spamFilename.Trim();
			nonSpamFilename = nonSpamFilename.Trim();
			if (spamFilename == string.Empty || nonSpamFilename == string.Empty)
			{
				throw new MailBeeInvalidArgumentException(22);
			}
			this.r = new global::a.m.c(this);
			this.r.c(this.a);
			this.r.b(this.b);
			this.r.b(spamFilename);
			this.s = new global::a.m.e(this);
			this.s.a(nonSpamFilename);
		}

		/// <overloads>Loads Bayesian database from file or stream.</overloads>
		/// <summary>
		/// Loads Bayesian database from a stream.
		/// <seealso cref="M:MailBee.AntiSpam.BayesFilter.LoadDatabase(System.String,System.String)" />
		/// </summary>
		/// <param name="spamStream">An input stream containing spam samples.</param>
		/// <param name="nonSpamStream">An input stream containing non-spam samples.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="spamStream" /> or <paramref name="nonSpamStream" />
		/// is a null reference (<b>Nothing</b> in Visual Basic).
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		/// <remarks>
		/// The data format in the stream is the same that is used for files (and the method behaves identically to
		/// <see cref="M:MailBee.AntiSpam.BayesFilter.LoadDatabase(System.String,System.String)" /> with the only difference that streams are used instead of files).
		/// </remarks>
		// Token: 0x06000967 RID: 2407 RVA: 0x0002BDF0 File Offset: 0x0002ADF0
		public void LoadDatabase(Stream spamStream, Stream nonSpamStream)
		{
			if (spamStream == null || nonSpamStream == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			this.r = new global::a.m.c(this);
			this.r.c(this.a);
			this.r.b(this.b);
			this.r.a(spamStream);
			this.s = new global::a.m.e(this);
			this.s.a(nonSpamStream);
		}

		/// <overloads>Saves the Bayesian database to file or stream.</overloads>
		/// <summary>
		/// Saves the Bayesian database to disk.
		/// <seealso cref="M:MailBee.AntiSpam.BayesFilter.LoadDatabase(System.String,System.String)" />
		/// </summary>
		/// <example>
		/// The example is available in <see cref="M:MailBee.AntiSpam.BayesFilter.TrainFilter(MailBee.Mime.MailMessage,System.Boolean)" /> topic.
		/// </example>
		/// <param name="spamFilename">The full or relative path to the file containing spam samples.</param>
		/// <param name="nonSpamFilename">The full or relative path to the file containing non-spam samples.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="spamFilename" /> or <paramref name="nonSpamFilename" /> is an empty string or
		/// a null reference (<b>Nothing</b> in Visual Basic).
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		/// <remarks>
		/// <para>This method always saves the database from memory to disk even if
		/// it has not been changed since it had been loaded with
		/// <see cref="M:MailBee.AntiSpam.BayesFilter.LoadDatabase(System.String,System.String)" /> method. If you want to save the database only
		/// if it had been changed, use another <see cref="M:MailBee.AntiSpam.BayesFilter.SaveDatabase(System.String,System.String,System.Int32,System.Boolean)" /> overload.</para>
		/// <para>If you do not have a database yet, you should not call 
		/// <see cref="M:MailBee.AntiSpam.BayesFilter.LoadDatabase(System.String,System.String)" />. In this case, it's assumed the default empty
		/// database is loaded. You can then train it with <see cref="M:MailBee.AntiSpam.BayesFilter.TrainFilter(MailBee.Mime.MailMessage,System.Boolean)" />
		/// method and then save the produced database to disk.</para>
		/// <para>Make sure your application has read/write access to the specified database file locations.</para>
		/// </remarks>
		// Token: 0x06000968 RID: 2408 RVA: 0x0002BE5D File Offset: 0x0002AE5D
		public void SaveDatabase(string spamFilename, string nonSpamFilename)
		{
			this.SaveDatabase(spamFilename, nonSpamFilename, 0, true);
		}

		/// <summary>
		/// Saves the Bayesian database to stream.
		/// <seealso cref="M:MailBee.AntiSpam.BayesFilter.SaveDatabase(System.String,System.String)" />
		/// </summary>
		/// <example>
		/// The example is available in <see cref="M:MailBee.AntiSpam.BayesFilter.TrainFilter(MailBee.Mime.MailMessage,System.Boolean)" /> topic.
		/// </example>
		/// <param name="spamStream">An output stream containing spam samples.</param>
		/// <param name="nonSpamStream">An output stream containing non-spam samples.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="spamStream" /> or <paramref name="nonSpamStream" />
		/// is a null reference (<b>Nothing</b> in Visual Basic).
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		/// <remarks>
		/// The data format in the stream is the same that is used for files (and the method behaves identically to
		/// <see cref="M:MailBee.AntiSpam.BayesFilter.SaveDatabase(System.String,System.String)" /> with the only difference that streams are used instead of files).
		/// </remarks>
		// Token: 0x06000969 RID: 2409 RVA: 0x0002BE69 File Offset: 0x0002AE69
		public void SaveDatabase(Stream spamStream, Stream nonSpamStream)
		{
			this.SaveDatabase(spamStream, nonSpamStream, 0, true);
		}

		/// <summary>
		/// Compacts the database by removing non-significant data and saves
		/// the database to disk.
		/// </summary>
		/// <param name="spamFilename">The full or relative path to the file containing spam samples.</param>
		/// <param name="nonSpamFilename">The full or relative path to the file containing non-spam samples.</param>
		/// <param name="threshold">Specifies how many times (at least) the word should
		/// appear in the database to keep it from removal during compacting the
		/// database. If the word appears less times then specified, it will be
		/// considered non-significant and thus will be removed. If zero, no words
		/// will be removed from the database.</param>
		/// <param name="saveAlways">If <b>true</b>, the method will save the database
		/// even if has not been modified since it had been loaded to memory;
		/// if <b>false</b>, the method will save it only if it has been modified.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="spamFilename" /> or <paramref name="nonSpamFilename" /> is an empty string or
		/// a null reference (<b>Nothing</b> in Visual Basic).
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		/// <remarks>
		/// <para>Compacting the database will decrease the file size but will decrease
		/// accuracy of spam recognition as well. It makes sense for very large
		/// databases populated from many thousands of e-mails. In this case, using
		/// a value of 3-5 will significantly decrease the database size but won't
		/// have big impact on accuracy. In general, the larger database size is,
		/// the larger threshold value can be.</para>
		/// <para>If you save the database to the same location where you already
		/// have it, specify <paramref name="saveAlways" /> as <b>false</b>.
		/// If you save to a new location, specify <paramref name="saveAlways" />
		/// as <b>true</b>.</para>
		/// <para>Make sure your application has read/write access to the specified database file locations.</para>
		/// </remarks>
		/// <example>
		/// <para>This sample removes all words that appear less than 3 times from
		/// the Bayesian database.</para>
		/// <para>It's assumed the spam and non-spam samples are .EML files located in
		/// C:\AntiSpam\Spam and C:\AntiSpam\NonSpam folders respectively. The database
		/// itself (spam.dat and nonspam.dat) will be saved in C:\AntiSpam folder.</para>
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System;
		/// using System.IO;
		/// using MailBee.Mime;
		/// using MailBee.AntiSpam;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		BayesFilter filter = new BayesFilter();
		/// 		MailMessage msg = new MailMessage();
		///
		/// 		string spamDatabasePath = @"C:\AntiSpam\spam.dat";
		/// 		string nonSpamDatabasePath = @"C:\AntiSpam\nonspam.dat";
		/// 		filter.LoadDatabase(spamDatabasePath, nonSpamDatabasePath);
		///
		/// 		// Train Bayesian filter for spam messages.
		/// 		string[] files = Directory.GetFiles(@"C:\AntiSpam\Spam", "*.eml");
		/// 		foreach (string file in files)
		/// 		{
		/// 			msg.LoadMessage(file);
		/// 			filter.TrainFilter(msg, true); // Mark as spam.
		/// 		}
		///
		/// 		// Train Bayesian filter for non-spam messages.
		/// 		files = Directory.GetFiles(@"C:\AntiSpam\NonSpam", "*.eml");
		/// 		foreach (string file in files)
		/// 		{
		/// 			msg.LoadMessage(file);
		/// 			filter.TrainFilter(msg, false); // Mark as non-spam.
		/// 		}
		///
		/// 		// Save Bayesian database to disk without compression.
		/// 		filter.SaveDatabase(spamDatabasePath, nonSpamDatabasePath);
		///
		/// 		FileInfo fis = new FileInfo(spamDatabasePath);
		/// 		FileInfo fins = new FileInfo(nonSpamDatabasePath);
		/// 		Console.WriteLine("Size of database before compacting is: {0}", fis.Length + fins.Length);
		///
		/// 		// Compress Bayesian database and save it to disk.
		/// 		filter.SaveDatabase(spamDatabasePath, nonSpamDatabasePath, 3, false);
		///
		/// 		fis = new FileInfo(spamDatabasePath);
		/// 		fins = new FileInfo(nonSpamDatabasePath);
		/// 		Console.WriteLine("Size of database after compacting is: {0}", fis.Length + fins.Length);
		/// 	}
		/// }
		///
		/// // Outputs:
		/// // Size of database before compacting is: 21164
		/// // Size of database after compacting is: 11364 (may differ in your case)
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code.
		/// Imports System.IO
		/// Imports MailBee.Mime
		/// Imports MailBee.AntiSpam
		///
		/// Class Sample
		/// 	Shared Sub Main(ByVal args() As String)
		/// 		Dim filter As BayesFilter = New BayesFilter()
		/// 		Dim msg As MailMessage = New MailMessage()
		///
		/// 		Dim spamDatabasePath As String = "C:\AntiSpam\spam.dat"
		/// 		Dim nonSpamDatabasePath As String = "C:\AntiSpam\nonspam.dat"
		/// 		filter.LoadDatabase(spamDatabasePath, nonSpamDatabasePath)
		///
		/// 		' Train Bayesian filter for spam messages.
		/// 		Dim files() As String = Directory.GetFiles("C:\AntiSpam\Spam", "*.eml")
		/// 		For Each file As String In files
		/// 			msg.LoadMessage(file)
		/// 			filter.TrainFilter(msg, True) ' Mark as spam.
		/// 		Next
		///
		/// 		' Train Bayesian filter for non-spam messages.
		/// 		files = Directory.GetFiles("C:\AntiSpam\NonSpam", "*.eml")
		/// 		For Each file As String In files
		/// 			msg.LoadMessage(file)
		/// 			filter.TrainFilter(msg, False) ' Mark as non-spam.
		/// 		Next
		///
		/// 		' Save Bayesian database to disk.
		/// 		filter.SaveDatabase(spamDatabasePath, nonSpamDatabasePath)
		///
		/// 		Dim fis As FileInfo = New FileInfo(spamDatabasePath)
		/// 		Dim fins As FileInfo = New FileInfo(nonSpamDatabasePath)
		/// 		Console.WriteLine("Size of database before compacting is: {0}", fis.Length + fins.Length)
		///
		/// 		' Save Bayesian database to disk and compress it.
		/// 		filter.SaveDatabase(spamDatabasePath, nonSpamDatabasePath, 3, False)
		///
		/// 		fis = New FileInfo(spamDatabasePath)
		/// 		fins = New FileInfo(nonSpamDatabasePath)
		/// 		Console.WriteLine("Size of database after compacting is: {0}", fis.Length + fins.Length)
		/// 	End Sub
		/// End Class
		///
		/// ' Outputs:
		/// ' Size of database before compacting is: 21164
		/// ' Size of database after compacting is: 11364 (may differ in your case)
		/// </code>
		/// </example>
		// Token: 0x0600096A RID: 2410 RVA: 0x0002BE78 File Offset: 0x0002AE78
		public void SaveDatabase(string spamFilename, string nonSpamFilename, int threshold, bool saveAlways)
		{
			if (spamFilename == null || nonSpamFilename == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			spamFilename = spamFilename.Trim();
			nonSpamFilename = nonSpamFilename.Trim();
			if (spamFilename == string.Empty || nonSpamFilename == string.Empty)
			{
				throw new MailBeeInvalidArgumentException(22);
			}
			if (threshold > 0)
			{
				this.r.a(threshold);
			}
			this.r.a(spamFilename, saveAlways);
			if (threshold > 0)
			{
				this.s.a();
			}
			this.s.a(nonSpamFilename, saveAlways);
		}

		/// <summary>
		/// Compacts the database by removing non-significant data and saves
		/// the database to stream.
		/// </summary>
		/// <param name="spamStream">An output stream containing spam samples.</param>
		/// <param name="nonSpamStream">An output stream containing non-spam samples.</param>
		/// <param name="threshold">Specifies how many times (at least) the word should
		/// appear in the database to keep it from removal during compacting the
		/// database. If the word appears less times then specified, it will be
		/// considered non-significant and thus will be removed. If zero, no words
		/// will be removed from the database.</param>
		/// <param name="saveAlways">If <b>true</b>, the method will save the database
		/// even if has not been modified since it had been loaded to memory;
		/// if <b>false</b>, the method will save it only if it has been modified.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="spamStream" /> or <paramref name="nonSpamStream" />
		/// is a null reference (<b>Nothing</b> in Visual Basic).
		/// </exception>
		/// <exception cref="T:MailBee.MailBeeIOException">An I/O error occurred.</exception>
		/// <remarks>
		/// The data format in the stream is the same that is used for files (and the method behaves identically to
		/// <see cref="M:MailBee.AntiSpam.BayesFilter.SaveDatabase(System.String,System.String,System.Int32,System.Boolean)" /> with the only difference that streams are used instead of files).
		/// </remarks>
		// Token: 0x0600096B RID: 2411 RVA: 0x0002BF00 File Offset: 0x0002AF00
		public void SaveDatabase(Stream spamStream, Stream nonSpamStream, int threshold, bool saveAlways)
		{
			if (spamStream == null || nonSpamStream == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			if (threshold > 0)
			{
				this.r.a(threshold);
			}
			this.r.a(spamStream, saveAlways);
			if (threshold > 0)
			{
				this.s.a();
			}
			this.s.a(nonSpamStream, saveAlways);
		}

		/// <summary>
		/// Analyses the message and returns the probability of the message being spam.
		/// <seealso cref="P:MailBee.AntiSpam.BayesFilter.AutoLearning" />
		/// </summary>
		/// <param name="message">
		/// A reference to the <see cref="T:MailBee.Mime.MailMessage" /> object representing the message to be scored.
		/// </param>
		/// <returns>
		/// An integer value in 0-100 range, where 0 corresponds to "definitely non-spam"
		/// (0% spam probability) and 100 corresponds to "definitely spam" (100% spam probability).
		/// </returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="message" /> is a null reference (<b>Nothing</b> in Visual Basic).
		/// </exception>
		/// <remarks>
		/// <para><see cref="M:MailBee.AntiSpam.BayesFilter.ScoreMessage(MailBee.Mime.MailMessage)" /> method will always show 50% result if the database is an empty or absent at all.
		/// So, there is no sense to use this method preparatory to the moment when the database has any data
		/// (the more the better).</para>
		/// <para>In case of multy-threading <see cref="P:MailBee.AntiSpam.BayesFilter.AutoLearning" /> property
		/// should be set to <b>false</b>.</para>
		/// <para>When the <see cref="P:MailBee.AntiSpam.BayesFilter.AutoLearning" /> property is set to <b>true</b>,
		/// Bayesian database may update itself in memory. It may need to update database on disk.
		/// To store database to disk please use <see cref="M:MailBee.AntiSpam.BayesFilter.SaveDatabase(System.String,System.String)" /> method.</para>
		/// </remarks>
		/// <example>
		/// The example is available in <see cref="T:MailBee.AntiSpam.BayesFilter" /> topic.
		/// </example>
		// Token: 0x0600096C RID: 2412 RVA: 0x0002BF58 File Offset: 0x0002AF58
		public int ScoreMessage(MailMessage message)
		{
			if (message == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			int num = 50;
			global::a.m.f f = null;
			try
			{
				if (message.Size == 0)
				{
					return 0;
				}
				f = new global::a.m.f(this, message, false);
				f.b(this.k);
				f.a(this.a);
				f.c(this.h);
				f.a(this.i);
				global::a.m.d d = new global::a.m.d(this, this.r);
				d.a(this.j);
				d.a(this.d);
				d.a(this.c);
				d.c(this.o);
				d.b(this.n);
				ArrayList arrayList = f.d();
				if (arrayList.Count == 0)
				{
					return 0;
				}
				if (this.l)
				{
					d.b(ref arrayList);
				}
				num = d.a(arrayList, !this.l);
				return num;
			}
			catch (Exception)
			{
				this.a(2);
			}
			if (!this.e && f != null)
			{
				try
				{
					if (num > this.f)
					{
						this.s.a(message.MessageID, 3);
					}
					else
					{
						this.s.a(message.MessageID, 2);
					}
				}
				catch (Exception)
				{
					this.a(2);
				}
			}
			return 50;
		}

		/// <summary>
		/// Learns from the specified message as from spam or non-spam source.
		/// </summary>
		/// <param name="message">
		/// A reference to the <see cref="T:MailBee.Mime.MailMessage" /> object representing the message to
		/// train the Bayesian filter.
		/// </param>
		/// <param name="isSpam"><b>true</b> if the message is a spam; <b>false</b>
		/// if it's a legitimate message.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException">
		/// <paramref name="message" /> is a null reference (<b>Nothing</b> in Visual Basic).
		/// </exception>
		/// <remarks>
		/// <para>Prior to starting using the Bayesian filter to detect spam messages
		/// you should learn it with a number of spam and non-spam messages. The
		/// filter becomes effective if the database contains at least hundreds of
		/// different spam and non-spam messages.</para>
		/// <para>This method updates the database only in memory. To store the
		/// database to disk, use <see cref="M:MailBee.AntiSpam.BayesFilter.SaveDatabase(System.String,System.String)" /> method.</para>
		/// </remarks>
		/// <example>
		/// <para>This sample trains Bayesian database with spam and non-spam messages and
		/// saves it to disk.</para>
		/// <para>It's assumed the spam and non-spam samples are .EML files located in
		/// C:\AntiSpam\Spam and C:\AntiSpam\NonSpam folders respectively. The database
		/// itself (spam.dat and nonspam.dat) will be saved in C:\AntiSpam folder.</para>
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code.
		/// using System.IO;
		/// using MailBee.Mime;
		/// using MailBee.AntiSpam;
		///
		/// class Sample
		/// {
		/// 	static void Main(string[] args)
		/// 	{
		/// 		BayesFilter filter = new BayesFilter();
		/// 		MailMessage msg = new MailMessage();
		///
		/// 		filter.LoadDatabase(@"C:\AntiSpam\spam.dat", @"C:\AntiSpam\nonspam.dat");
		///
		/// 		// Train Bayesian filter for spam messages.
		/// 		string[] files = Directory.GetFiles(@"C:\AntiSpam\Spam", "*.eml");
		/// 		foreach (string file in files)
		/// 		{
		/// 			msg.LoadMessage(file);
		/// 			filter.TrainFilter(msg, true); // Mark as spam.
		/// 		}
		///
		/// 		// Train Bayesian filter for non-spam messages.
		/// 		files = Directory.GetFiles(@"C:\AntiSpam\NonSpam", "*.eml");
		/// 		foreach (string file in files)
		/// 		{
		/// 			msg.LoadMessage(file);
		/// 			filter.TrainFilter(msg, false); // Mark as non-spam.
		/// 		}
		///
		/// 		// Save Bayesian database to disk.
		/// 		filter.SaveDatabase(@"C:\AntiSpam\spam.dat", @"C:\AntiSpam\nonspam.dat");
		/// 	}
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import these namespaces at the top of your code.
		/// Imports System.IO
		/// Imports MailBee.Mime
		/// Imports MailBee.AntiSpam
		///
		/// Module Sample
		/// 	Sub Main(ByVal args() As String)
		/// 		Dim filter As BayesFilter = New BayesFilter()
		/// 		Dim msg As MailMessage = New MailMessage()
		///
		/// 		filter.LoadDatabase("C:\AntiSpam\spam.dat", "C:\AntiSpam\nonspam.dat")
		///
		/// 		' Train Bayesian filter for spam messages.
		/// 		Dim files() As String = Directory.GetFiles("C:\AntiSpam\Spam", "*.eml")
		/// 		For Each file As String In files
		/// 			msg.LoadMessage(file)
		/// 			filter.TrainFilter(msg, True) ' Mark as spam.
		/// 		Next
		///
		/// 		' Train Bayesian filter for non-spam messages.
		/// 		files = Directory.GetFiles("C:\AntiSpam\NonSpam", "*.eml")
		/// 		For Each file As String In files
		/// 			msg.LoadMessage(file)
		/// 			filter.TrainFilter(msg, False) ' Mark as non-spam.
		/// 		Next
		///
		/// 		' Save Bayesian database to disk.
		/// 		filter.SaveDatabase("C:\AntiSpam\spam.dat", "C:\AntiSpam\nonspam.dat")
		/// 	End Sub
		/// End Module
		/// </code>
		/// </example>
		// Token: 0x0600096D RID: 2413 RVA: 0x0002C0B4 File Offset: 0x0002B0B4
		public void TrainFilter(MailMessage message, bool isSpam)
		{
			if (message == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			try
			{
				if (message.Size != 0)
				{
					global::a.m.f f = new global::a.m.f(this, message, true);
					f.b(this.k);
					f.a(this.a);
					f.c(this.h);
					f.a(this.i);
					global::a.m.d d = new global::a.m.d(this, this.r);
					d.a(this.j);
					d.a(this.d);
					d.a(this.c);
					d.c(this.o);
					d.b(this.n);
					ArrayList arrayList = f.d();
					if (arrayList.Count != 0)
					{
						bool flag = false;
						bool flag2 = false;
						int num;
						DateTime dateTime;
						if (this.s.a(message.MessageID, out num, out dateTime))
						{
							if (num == 0 && isSpam)
							{
								flag = true;
							}
							else if (1 == num && !isSpam)
							{
								flag2 = true;
							}
							else if (2 == num && isSpam)
							{
								this.s.b(message.MessageID);
							}
							else if (3 == num && !isSpam)
							{
								this.s.b(message.MessageID);
							}
						}
						if (!isSpam)
						{
							if (flag2)
							{
								this.r.b(1, false);
								for (int i = 0; i < arrayList.Count; i++)
								{
									global::a.m.a a = (global::a.m.a)arrayList[i];
									this.r.b(a.a, 0, 1);
								}
								this.s.b(message.MessageID);
							}
							this.r.a(1, true);
							if (this.m && flag2)
							{
								int num2;
								do
								{
									for (int j = 0; j < arrayList.Count; j++)
									{
										global::a.m.a a2 = (global::a.m.a)arrayList[j];
										this.r.a(a2.a, 1, 0);
									}
									if (this.l)
									{
										d.b(ref arrayList);
									}
									num2 = d.a(arrayList, !this.l);
								}
								while (num2 >= this.f);
							}
							else
							{
								for (int k = 0; k < arrayList.Count; k++)
								{
									global::a.m.a a3 = (global::a.m.a)arrayList[k];
									this.r.a(a3.a, 1, 0);
								}
							}
							this.s.a(message.MessageID, 0);
						}
						else
						{
							if (flag)
							{
								this.r.a(1, false);
								for (int l = 0; l < arrayList.Count; l++)
								{
									global::a.m.a a4 = (global::a.m.a)arrayList[l];
									this.r.b(a4.a, 1, 0);
								}
								this.s.b(message.MessageID);
							}
							this.r.b(1, true);
							if (this.m && flag)
							{
								int num3;
								do
								{
									for (int m = 0; m < arrayList.Count; m++)
									{
										global::a.m.a a5 = (global::a.m.a)arrayList[m];
										this.r.a(a5.a, 0, 1);
									}
									if (this.l)
									{
										d.b(ref arrayList);
									}
									num3 = d.a(arrayList, !this.l);
								}
								while (num3 < this.f);
							}
							else
							{
								for (int n = 0; n < arrayList.Count; n++)
								{
									global::a.m.a a6 = (global::a.m.a)arrayList[n];
									this.r.a(a6.a, 0, 1);
								}
							}
							this.s.a(message.MessageID, 1);
						}
					}
				}
			}
			catch (Exception)
			{
				this.a(2);
			}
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
		// Token: 0x170002DE RID: 734
		// (get) Token: 0x0600096E RID: 2414 RVA: 0x0002C450 File Offset: 0x0002B450
		// (set) Token: 0x0600096F RID: 2415 RVA: 0x0002C45C File Offset: 0x0002B45C
		[Obsolete("This property is obsolete. Use MailBee.Global.LicenseKey instead.")]
		public static string LicenseKey
		{
			get
			{
				return Resources.Instance.LicenseKeyIsWriteOnlyWarning;
			}
			set
			{
				Global.u = bn.a(value, typeof(BayesFilter));
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000970 RID: 2416 RVA: 0x0002C473 File Offset: 0x0002B473
		internal static bm License
		{
			get
			{
				return Global.u;
			}
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0002C47A File Offset: 0x0002B47A
		internal static void a(string A_0)
		{
			Global.a(typeof(BayesFilter), A_0);
		}

		/// <summary>
		/// Gets the number of days left to the date of the trial license key expiration.
		/// </summary>
		/// <value>An integer value indicating the number of days left to the date of
		/// the trial license key expiration, or -1 if the permanent license key is used.</value>
		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x0002C48C File Offset: 0x0002B48C
		public int TrialDaysLeft
		{
			get
			{
				return Global.u.b();
			}
		}

		// Token: 0x04000768 RID: 1896
		private int a;

		// Token: 0x04000769 RID: 1897
		private int b;

		// Token: 0x0400076A RID: 1898
		private int c;

		// Token: 0x0400076B RID: 1899
		private bool d;

		// Token: 0x0400076C RID: 1900
		private bool e;

		// Token: 0x0400076D RID: 1901
		private int f;

		// Token: 0x0400076E RID: 1902
		private int g;

		// Token: 0x0400076F RID: 1903
		private bool h;

		// Token: 0x04000770 RID: 1904
		private bool i;

		// Token: 0x04000771 RID: 1905
		private BayesAlgorithm j;

		// Token: 0x04000772 RID: 1906
		private bool k;

		// Token: 0x04000773 RID: 1907
		private bool l;

		// Token: 0x04000774 RID: 1908
		private bool m;

		// Token: 0x04000775 RID: 1909
		private double n;

		// Token: 0x04000776 RID: 1910
		private double o;

		// Token: 0x04000777 RID: 1911
		private int p;

		// Token: 0x04000778 RID: 1912
		private Logger q;

		// Token: 0x04000779 RID: 1913
		private global::a.m.c r;

		// Token: 0x0400077A RID: 1914
		private global::a.m.e s;

		// Token: 0x0400077B RID: 1915
		private LockedDatabaseDelegate t;
	}
}
