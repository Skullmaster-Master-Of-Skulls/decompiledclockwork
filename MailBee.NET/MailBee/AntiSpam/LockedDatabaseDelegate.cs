using System;

namespace MailBee.AntiSpam
{
	/// <summary>
	/// Defines the signature (the parameters and the return value) of the application-defined method
	/// to be called when the Bayesian spam or non-spam database file appears to be locked.
	/// <seealso cref="P:MailBee.AntiSpam.BayesFilter.OnLockedDatabase" />
	/// </summary>
	/// <param name="filename">The filename of the database file which is locked, as specified by the corresponding parameter of
	/// <see cref="M:MailBee.AntiSpam.BayesFilter.SaveDatabase(System.String,System.String)" /> or <see cref="M:MailBee.AntiSpam.BayesFilter.LoadDatabase(System.String,System.String)" /> methods.</param>
	/// <param name="isSpamDatabase"><b>true</b> if the database being locked is spam database; <b>false</b> if non-spam.</param>
	/// <returns>Must return <b>true</b> if MailBee should immediately make another attempt to open the file. If <b>false</b>,
	/// MailBee will throw <see cref="T:MailBee.MailBeeIOException" />.</returns>
	/// <remarks>
	/// <para>To set this delegate, use <see cref="P:MailBee.AntiSpam.BayesFilter.OnLockedDatabase" /> property.</para>
	/// <para>In the delegate handler, you will typically make some delay to let other processes complete
	/// saving the database, check if the file is no longer locked, and return <b>true</b>. To avoid deadlocks,
	/// it's recommended to have some kind of a counter (if it reaches certain value, consider that another application
	/// has hanged and you return <b>false</b> as you can't proceed).</para>
	/// </remarks>
	// Token: 0x02000126 RID: 294
	// (Invoke) Token: 0x0600094F RID: 2383
	public delegate bool LockedDatabaseDelegate(string filename, bool isSpamDatabase);
}
