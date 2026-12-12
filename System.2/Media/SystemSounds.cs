using System;
using System.Security.Permissions;

namespace System.Media
{
	/// <summary>Retrieves sounds associated with a set of Windows operating system sound-event types. This class cannot be inherited.</summary>
	// Token: 0x020003A4 RID: 932
	[HostProtection(SecurityAction.LinkDemand, UI = true)]
	public sealed class SystemSounds
	{
		// Token: 0x060022C7 RID: 8903 RVA: 0x000A5B1D File Offset: 0x000A3D1D
		private SystemSounds()
		{
		}

		/// <summary>Gets the sound associated with the <see langword="Asterisk" /> program event in the current Windows sound scheme.</summary>
		/// <returns>A <see cref="T:System.Media.SystemSound" /> associated with the <see langword="Asterisk" /> program event in the current Windows sound scheme.</returns>
		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x060022C8 RID: 8904 RVA: 0x000A5B25 File Offset: 0x000A3D25
		public static SystemSound Asterisk
		{
			get
			{
				if (SystemSounds.asterisk == null)
				{
					SystemSounds.asterisk = new SystemSound(64);
				}
				return SystemSounds.asterisk;
			}
		}

		/// <summary>Gets the sound associated with the <see langword="Beep" /> program event in the current Windows sound scheme.</summary>
		/// <returns>A <see cref="T:System.Media.SystemSound" /> associated with the <see langword="Beep" /> program event in the current Windows sound scheme.</returns>
		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x060022C9 RID: 8905 RVA: 0x000A5B45 File Offset: 0x000A3D45
		public static SystemSound Beep
		{
			get
			{
				if (SystemSounds.beep == null)
				{
					SystemSounds.beep = new SystemSound(0);
				}
				return SystemSounds.beep;
			}
		}

		/// <summary>Gets the sound associated with the <see langword="Exclamation" /> program event in the current Windows sound scheme.</summary>
		/// <returns>A <see cref="T:System.Media.SystemSound" /> associated with the <see langword="Exclamation" /> program event in the current Windows sound scheme.</returns>
		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x060022CA RID: 8906 RVA: 0x000A5B64 File Offset: 0x000A3D64
		public static SystemSound Exclamation
		{
			get
			{
				if (SystemSounds.exclamation == null)
				{
					SystemSounds.exclamation = new SystemSound(48);
				}
				return SystemSounds.exclamation;
			}
		}

		/// <summary>Gets the sound associated with the <see langword="Hand" /> program event in the current Windows sound scheme.</summary>
		/// <returns>A <see cref="T:System.Media.SystemSound" /> associated with the <see langword="Hand" /> program event in the current Windows sound scheme.</returns>
		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x060022CB RID: 8907 RVA: 0x000A5B84 File Offset: 0x000A3D84
		public static SystemSound Hand
		{
			get
			{
				if (SystemSounds.hand == null)
				{
					SystemSounds.hand = new SystemSound(16);
				}
				return SystemSounds.hand;
			}
		}

		/// <summary>Gets the sound associated with the <see langword="Question" /> program event in the current Windows sound scheme.</summary>
		/// <returns>A <see cref="T:System.Media.SystemSound" /> associated with the <see langword="Question" /> program event in the current Windows sound scheme.</returns>
		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x060022CC RID: 8908 RVA: 0x000A5BA4 File Offset: 0x000A3DA4
		public static SystemSound Question
		{
			get
			{
				if (SystemSounds.question == null)
				{
					SystemSounds.question = new SystemSound(32);
				}
				return SystemSounds.question;
			}
		}

		// Token: 0x04001F97 RID: 8087
		private static volatile SystemSound asterisk;

		// Token: 0x04001F98 RID: 8088
		private static volatile SystemSound beep;

		// Token: 0x04001F99 RID: 8089
		private static volatile SystemSound exclamation;

		// Token: 0x04001F9A RID: 8090
		private static volatile SystemSound hand;

		// Token: 0x04001F9B RID: 8091
		private static volatile SystemSound question;

		// Token: 0x020007E3 RID: 2019
		private class NativeMethods
		{
			// Token: 0x060043B0 RID: 17328 RVA: 0x0011CCD5 File Offset: 0x0011AED5
			private NativeMethods()
			{
			}

			// Token: 0x040034CE RID: 13518
			internal const int MB_ICONHAND = 16;

			// Token: 0x040034CF RID: 13519
			internal const int MB_ICONQUESTION = 32;

			// Token: 0x040034D0 RID: 13520
			internal const int MB_ICONEXCLAMATION = 48;

			// Token: 0x040034D1 RID: 13521
			internal const int MB_ICONASTERISK = 64;
		}
	}
}
