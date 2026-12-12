using System;

namespace Renci.SshNet.Common
{
	/// <summary>
	/// Specifies the initial assignments of the opcode values that are used in the 'encoded terminal modes' valu
	/// </summary>
	// Token: 0x02000107 RID: 263
	public enum TerminalModes : byte
	{
		/// <summary>
		/// Indicates end of options.
		/// </summary> 
		// Token: 0x04000415 RID: 1045
		TTY_OP_END,
		/// <summary>
		/// Interrupt character; 255 if none.  Similarly for the other characters.  Not all of these characters are supported on all systems.
		/// </summary> 
		// Token: 0x04000416 RID: 1046
		VINTR,
		/// <summary>
		/// The quit character (sends SIGQUIT signal on POSIX systems).
		/// </summary> 
		// Token: 0x04000417 RID: 1047
		VQUIT,
		/// <summary>
		/// Erase the character to left of the cursor. 
		/// </summary>
		// Token: 0x04000418 RID: 1048
		VERASE,
		/// <summary>
		/// Kill the current input line.
		/// </summary>
		// Token: 0x04000419 RID: 1049
		VKILL,
		/// <summary>
		/// End-of-file character (sends EOF from the terminal).
		/// </summary>
		// Token: 0x0400041A RID: 1050
		VEOF,
		/// <summary>
		/// End-of-line character in addition to carriage return and/or linefeed.
		/// </summary>
		// Token: 0x0400041B RID: 1051
		VEOL,
		/// <summary>
		/// Additional end-of-line character.
		/// </summary>
		// Token: 0x0400041C RID: 1052
		VEOL2,
		/// <summary>
		/// Continues paused output (normally control-Q).
		/// </summary>
		// Token: 0x0400041D RID: 1053
		VSTART,
		/// <summary>
		/// Pauses output (normally control-S).
		/// </summary>
		// Token: 0x0400041E RID: 1054
		VSTOP,
		/// <summary>
		/// Suspends the current program.
		/// </summary>
		// Token: 0x0400041F RID: 1055
		VSUSP,
		/// <summary>
		/// Another suspend character.
		/// </summary>
		// Token: 0x04000420 RID: 1056
		VDSUSP,
		/// <summary>
		/// Reprints the current input line.
		/// </summary>
		// Token: 0x04000421 RID: 1057
		VREPRINT,
		/// <summary>
		/// Erases a word left of cursor.
		/// </summary>
		// Token: 0x04000422 RID: 1058
		VWERASE,
		/// <summary>
		/// Enter the next character typed literally, even if it is a special character
		/// </summary>
		// Token: 0x04000423 RID: 1059
		VLNEXT,
		/// <summary>
		/// Character to flush output.
		/// </summary>
		// Token: 0x04000424 RID: 1060
		VFLUSH,
		/// <summary>
		/// Switch to a different shell layer.
		/// </summary>
		// Token: 0x04000425 RID: 1061
		VSWTCH,
		/// <summary>
		/// Prints system status line (load, command, pid, etc).
		/// </summary>
		// Token: 0x04000426 RID: 1062
		VSTATUS,
		/// <summary>
		/// Toggles the flushing of terminal output.
		/// </summary>
		// Token: 0x04000427 RID: 1063
		VDISCARD,
		/// <summary>
		/// The ignore parity flag.  The parameter SHOULD be 0 if this flag is FALSE, and 1 if it is TRUE.
		/// </summary>
		// Token: 0x04000428 RID: 1064
		IGNPAR = 30,
		/// <summary>
		/// Mark parity and framing errors.
		/// </summary>
		// Token: 0x04000429 RID: 1065
		PARMRK,
		/// <summary>
		/// Enable checking of parity errors.
		/// </summary>
		// Token: 0x0400042A RID: 1066
		INPCK,
		/// <summary>
		/// Strip 8th bit off characters.
		/// </summary>
		// Token: 0x0400042B RID: 1067
		ISTRIP,
		/// <summary>
		/// Map NL into CR on input.
		/// </summary>
		// Token: 0x0400042C RID: 1068
		INLCR,
		/// <summary>
		/// Ignore CR on input.
		/// </summary>
		// Token: 0x0400042D RID: 1069
		IGNCR,
		/// <summary>
		/// Map CR to NL on input.
		/// </summary>
		// Token: 0x0400042E RID: 1070
		ICRNL,
		/// <summary>
		/// Translate uppercase characters to lowercase.
		/// </summary>
		// Token: 0x0400042F RID: 1071
		IUCLC,
		/// <summary>
		/// Enable output flow control.
		/// </summary>
		// Token: 0x04000430 RID: 1072
		IXON,
		/// <summary>
		/// Any char will restart after stop.
		/// </summary>
		// Token: 0x04000431 RID: 1073
		IXANY,
		/// <summary>
		/// Enable input flow control.
		/// </summary>
		// Token: 0x04000432 RID: 1074
		IXOFF,
		/// <summary>
		/// Ring bell on input queue full.
		/// </summary>
		// Token: 0x04000433 RID: 1075
		IMAXBEL,
		/// <summary>
		/// Enable signals INTR, QUIT, [D]SUSP.
		/// </summary>
		// Token: 0x04000434 RID: 1076
		ISIG = 50,
		/// <summary>
		/// Canonicalize input lines.
		/// </summary>
		// Token: 0x04000435 RID: 1077
		ICANON,
		/// <summary>
		/// Enable input and output of uppercase characters by preceding their lowercase equivalents with "\".
		/// </summary>
		// Token: 0x04000436 RID: 1078
		XCASE,
		/// <summary>
		/// Enable echoing.
		/// </summary>
		// Token: 0x04000437 RID: 1079
		ECHO,
		/// <summary>
		/// Visually erase chars.
		/// </summary>
		// Token: 0x04000438 RID: 1080
		ECHOE,
		/// <summary>
		/// Kill character discards current line.
		/// </summary>
		// Token: 0x04000439 RID: 1081
		ECHOK,
		/// <summary>
		/// Echo NL even if ECHO is off.
		/// </summary>
		// Token: 0x0400043A RID: 1082
		ECHONL,
		/// <summary>
		/// Don't flush after interrupt.
		/// </summary>
		// Token: 0x0400043B RID: 1083
		NOFLSH,
		/// <summary>
		/// Stop background jobs from output.
		/// </summary>
		// Token: 0x0400043C RID: 1084
		TOSTOP,
		/// <summary>
		/// Enable extensions.
		/// </summary>
		// Token: 0x0400043D RID: 1085
		IEXTEN,
		/// <summary>
		/// Echo control characters as ^(Char).
		/// </summary>
		// Token: 0x0400043E RID: 1086
		ECHOCTL,
		/// <summary>
		/// Visual erase for line kill.
		/// </summary>
		// Token: 0x0400043F RID: 1087
		ECHOKE,
		/// <summary>
		/// Retype pending input.
		/// </summary>
		// Token: 0x04000440 RID: 1088
		PENDIN,
		/// <summary>
		/// Enable output processing.
		/// </summary>
		// Token: 0x04000441 RID: 1089
		OPOST = 70,
		/// <summary>
		/// Convert lowercase to uppercase.
		/// </summary>
		// Token: 0x04000442 RID: 1090
		OLCUC,
		/// <summary>
		/// Map NL to CR-NL.
		/// </summary>
		// Token: 0x04000443 RID: 1091
		ONLCR,
		/// <summary>
		/// Translate carriage return to newline (output).
		/// </summary>
		// Token: 0x04000444 RID: 1092
		OCRNL,
		/// <summary>
		/// Translate newline to carriage return-newline (output).
		/// </summary>
		// Token: 0x04000445 RID: 1093
		ONOCR,
		/// <summary>
		/// Newline performs a carriage return (output).
		/// </summary>
		// Token: 0x04000446 RID: 1094
		ONLRET,
		/// <summary>
		/// 7 bit mode.
		/// </summary>
		// Token: 0x04000447 RID: 1095
		CS7 = 90,
		/// <summary>
		/// 8 bit mode.
		/// </summary>
		// Token: 0x04000448 RID: 1096
		CS8,
		/// <summary>
		/// Parity enable.
		/// </summary>
		// Token: 0x04000449 RID: 1097
		PARENB,
		/// <summary>
		/// Odd parity, else even.
		/// </summary>
		// Token: 0x0400044A RID: 1098
		PARODD,
		/// <summary>
		/// Specifies the input baud rate in bits per second.
		/// </summary>
		// Token: 0x0400044B RID: 1099
		TTY_OP_ISPEED = 128,
		/// <summary>
		/// Specifies the output baud rate in bits per second.
		/// </summary>
		// Token: 0x0400044C RID: 1100
		TTY_OP_OSPEED
	}
}
