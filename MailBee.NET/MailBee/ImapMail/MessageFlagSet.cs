using System;
using System.Collections;
using System.Text;
using a;
using a.f;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Represents a set of flags of a mail message.
	/// <seealso cref="T:MailBee.ImapMail.SystemMessageFlags" />
	/// </summary>
	/// <remarks>
	/// <para>Message flags can be of two types: system (standard) and non-standard.
	/// System flags can be examined using <see cref="P:MailBee.ImapMail.MessageFlagSet.SystemFlags" /> property. <see cref="P:MailBee.ImapMail.MessageFlagSet.AllFlags" />
	/// property returns all the flags as an array of strings. <see cref="M:MailBee.ImapMail.MessageFlagSet.ToString" />
	/// method returns all the the flags as a string.</para>
	/// <para>To learn flags of particular messages, the developer can use <see cref="M:MailBee.ImapMail.Imap.DownloadEnvelopes(System.String,System.Boolean)" />
	/// method (or its overloads), and then examine <see cref="P:MailBee.ImapMail.Envelope.Flags" /> property
	/// of <see cref="T:MailBee.ImapMail.Envelope" /> objects contained within the returned <see cref="T:MailBee.ImapMail.EnvelopeCollection" />.</para>
	/// <para>To learn which message flags are defined in the currently selected folder,
	/// the developer can use <see cref="P:MailBee.ImapMail.Imap.Flags" /> property of the <see cref="T:MailBee.ImapMail.Imap" /> object.</para>
	/// <para>To learn which message flags can be applied to messages permanently of whether it's allowed
	/// to define new flags by applying them to messages, the developer can use
	/// <see cref="P:MailBee.ImapMail.Imap.PermanentFlags" /> property of the <see cref="T:MailBee.ImapMail.Imap" /> object.</para>
	/// <para>To apply flags to messages, the developer can use <see cref="M:MailBee.ImapMail.Imap.SetMessageFlags(System.String,System.Boolean,System.String,MailBee.ImapMail.MessageFlagAction,System.Boolean)" /> method.
	/// <see cref="M:MailBee.ImapMail.Imap.DeleteMessages(System.String,System.Boolean)" /> method is a particular case of <see cref="M:MailBee.ImapMail.Imap.SetMessageFlags(System.String,System.Boolean,System.String,MailBee.ImapMail.MessageFlagAction,System.Boolean)" />
	/// method which adds "\Deleted" flag to messages.</para>
	/// <para>To search messages having specified flags set, the developer can use <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" />
	/// method.</para>
	/// <note>Message flags is not the same as folder flags (<see cref="T:MailBee.ImapMail.FolderFlags" />). Each folder has 3 groups of flags set:
	/// folder flags (which can be examined via <see cref="P:MailBee.ImapMail.Folder.Flags" /> property of <see cref="T:MailBee.ImapMail.Folder" /> object),
	/// permanent message flags (<see cref="P:MailBee.ImapMail.Imap.PermanentFlags" /> property of the <see cref="T:MailBee.ImapMail.Imap" /> object),
	/// and available message flags (<see cref="P:MailBee.ImapMail.Imap.Flags" /> property of the <see cref="T:MailBee.ImapMail.Imap" /> object).</note>
	/// </remarks>
	// Token: 0x02000196 RID: 406
	public class MessageFlagSet
	{
		// Token: 0x06000E90 RID: 3728 RVA: 0x0003626A File Offset: 0x0003526A
		internal MessageFlagSet()
		{
			this.c = new string[0];
			this.a = false;
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x00036285 File Offset: 0x00035285
		private MessageFlagSet(string[] A_0)
		{
			this.c = A_0;
			this.a = false;
		}

		/// <summary>
		/// Gets the system (standard) flags subset of the entire list of flags.
		/// </summary>
		/// <value>The <see cref="T:MailBee.ImapMail.SystemMessageFlags" /> enumeration containing the system
		/// message flags associated with the given message or folder.</value>
		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000E92 RID: 3730 RVA: 0x0003629B File Offset: 0x0003529B
		public SystemMessageFlags SystemFlags
		{
			get
			{
				if (!this.a)
				{
					this.b = this.a(this.c);
					this.a = true;
				}
				return this.b;
			}
		}

		/// <summary>
		/// Gets the entire list of flags as array of strings.
		/// </summary>
		/// <value>The array of strings containing all the
		/// message flags associated with the given message or folder.</value>
		/// <remarks>In the returned array, system flags are prefixed with "\" character.
		/// For instance, the following list can be returned: "\Seen", "\Answered", "$Personal".
		/// <note>In C#, "\" character has special meaning. To insert it into string, either duplicate it
		/// or prefix the entire string with "@" character.</note>
		/// </remarks>
		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000E93 RID: 3731 RVA: 0x000362C4 File Offset: 0x000352C4
		public string[] AllFlags
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Returns the entire list of flags as a string.
		/// </summary>
		/// <returns>The string containing all the message flags associated with the given message or folder as a space-delimited list.</returns>
		/// <remarks>The returned string is in IMAP4 format of flag list. For instance, "\Seen \Answered $Personal".</remarks>
		// Token: 0x06000E94 RID: 3732 RVA: 0x000362CC File Offset: 0x000352CC
		public override string ToString()
		{
			return string.Join(" ", this.c);
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x000362E0 File Offset: 0x000352E0
		internal static MessageFlagSet a(ArrayList A_0, Encoding A_1)
		{
			if (A_0 == null)
			{
				return null;
			}
			string[] array = ao.a(A_0, A_1);
			if (array == null)
			{
				return null;
			}
			return new MessageFlagSet(array);
		}

		/// <summary>
		/// Converts the specified set of system message flags into IMAP4 flag list.
		/// </summary>
		/// <param name="systemFlags">A set of system flags.</param>
		/// <returns>The space-delimited flag list string in IMAP4 format containing the specified system flags.</returns>
		/// <remarks>Example of the returned value: "\Seen \Answered".</remarks>
		// Token: 0x06000E96 RID: 3734 RVA: 0x00036305 File Offset: 0x00035305
		public static string SystemFlagsToString(SystemMessageFlags systemFlags)
		{
			return global::a.f.b.a(systemFlags);
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x00036310 File Offset: 0x00035310
		private SystemMessageFlags a(string[] A_0)
		{
			SystemMessageFlags systemMessageFlags = SystemMessageFlags.None;
			foreach (string text in A_0)
			{
				if (text != null)
				{
					text = text.ToUpper();
					uint num = global::b.a(text);
					if (num <= 2222891316U)
					{
						if (num != 290545591U)
						{
							if (num != 1250918916U)
							{
								if (num == 2222891316U)
								{
									if (text == "\\ANSWERED")
									{
										systemMessageFlags |= SystemMessageFlags.Answered;
										goto IL_0117;
									}
								}
							}
							else if (text == "\\DELETED")
							{
								systemMessageFlags |= SystemMessageFlags.Deleted;
								goto IL_0117;
							}
						}
						else if (text == "\\FLAGGED")
						{
							systemMessageFlags |= SystemMessageFlags.Flagged;
							goto IL_0117;
						}
					}
					else if (num <= 2668212323U)
					{
						if (num != 2553797384U)
						{
							if (num == 2668212323U)
							{
								if (text == "\\*")
								{
									systemMessageFlags |= SystemMessageFlags.CanCreate;
									goto IL_0117;
								}
							}
						}
						else if (text == "\\RECENT")
						{
							systemMessageFlags |= SystemMessageFlags.Recent;
							goto IL_0117;
						}
					}
					else if (num != 2958173334U)
					{
						if (num == 3866871000U)
						{
							if (text == "\\SEEN")
							{
								systemMessageFlags |= SystemMessageFlags.Seen;
								goto IL_0117;
							}
						}
					}
					else if (text == "\\DRAFT")
					{
						systemMessageFlags |= SystemMessageFlags.Draft;
						goto IL_0117;
					}
					systemMessageFlags |= SystemMessageFlags.Other;
				}
				IL_0117:;
			}
			return systemMessageFlags;
		}

		// Token: 0x0400094C RID: 2380
		private bool a;

		// Token: 0x0400094D RID: 2381
		private SystemMessageFlags b;

		// Token: 0x0400094E RID: 2382
		private string[] c;
	}
}
