using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Text.RegularExpressions
{
	/// <summary>The exception that is thrown when the execution time of a regular expression pattern-matching method exceeds its time-out interval.</summary>
	// Token: 0x0200069E RID: 1694
	[global::__DynamicallyInvokable]
	[Serializable]
	public class RegexMatchTimeoutException : TimeoutException, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException" /> class with information about the regular expression pattern, the input text, and the time-out interval.</summary>
		/// <param name="regexInput">The input text processed by the regular expression engine when the time-out occurred.</param>
		/// <param name="regexPattern">The pattern used by the regular expression engine when the time-out occurred.</param>
		/// <param name="matchTimeout">The time-out interval.</param>
		// Token: 0x06003F0E RID: 16142 RVA: 0x00106FDD File Offset: 0x001051DD
		[global::__DynamicallyInvokable]
		public RegexMatchTimeoutException(string regexInput, string regexPattern, TimeSpan matchTimeout)
			: base(SR.GetString("RegexMatchTimeoutException_Occurred"))
		{
			this.Init(regexInput, regexPattern, matchTimeout);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException" /> class with a system-supplied message.</summary>
		// Token: 0x06003F0F RID: 16143 RVA: 0x00107005 File Offset: 0x00105205
		[global::__DynamicallyInvokable]
		public RegexMatchTimeoutException()
		{
			this.Init();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException" /> class with the specified message string.</summary>
		/// <param name="message">A string that describes the exception.</param>
		// Token: 0x06003F10 RID: 16144 RVA: 0x00107020 File Offset: 0x00105220
		[global::__DynamicallyInvokable]
		public RegexMatchTimeoutException(string message)
			: base(message)
		{
			this.Init();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">A string that describes the exception.</param>
		/// <param name="inner">The exception that is the cause of the current exception.</param>
		// Token: 0x06003F11 RID: 16145 RVA: 0x0010703C File Offset: 0x0010523C
		[global::__DynamicallyInvokable]
		public RegexMatchTimeoutException(string message, Exception inner)
			: base(message, inner)
		{
			this.Init();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException" /> class with serialized data.</summary>
		/// <param name="info">The object that contains the serialized data.</param>
		/// <param name="context">The stream that contains the serialized data.</param>
		// Token: 0x06003F12 RID: 16146 RVA: 0x0010705C File Offset: 0x0010525C
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		protected RegexMatchTimeoutException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			string @string = info.GetString("regexInput");
			string string2 = info.GetString("regexPattern");
			TimeSpan timeSpan = TimeSpan.FromTicks(info.GetInt64("timeoutTicks"));
			this.Init(@string, string2, timeSpan);
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the data needed to serialize a <see cref="T:System.Text.RegularExpressions.RegexMatchTimeoutException" /> object.</summary>
		/// <param name="si">The object to populate with data.</param>
		/// <param name="context">The destination for this serialization.</param>
		// Token: 0x06003F13 RID: 16147 RVA: 0x001070B0 File Offset: 0x001052B0
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		void ISerializable.GetObjectData(SerializationInfo si, StreamingContext context)
		{
			base.GetObjectData(si, context);
			si.AddValue("regexInput", this.regexInput);
			si.AddValue("regexPattern", this.regexPattern);
			si.AddValue("timeoutTicks", this.matchTimeout.Ticks);
		}

		// Token: 0x06003F14 RID: 16148 RVA: 0x001070FD File Offset: 0x001052FD
		private void Init()
		{
			this.Init("", "", TimeSpan.FromTicks(-1L));
		}

		// Token: 0x06003F15 RID: 16149 RVA: 0x00107116 File Offset: 0x00105316
		private void Init(string input, string pattern, TimeSpan timeout)
		{
			this.regexInput = input;
			this.regexPattern = pattern;
			this.matchTimeout = timeout;
		}

		/// <summary>Gets the regular expression pattern that was used in the matching operation when the time-out occurred.</summary>
		/// <returns>The regular expression pattern.</returns>
		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x06003F16 RID: 16150 RVA: 0x0010712D File Offset: 0x0010532D
		[global::__DynamicallyInvokable]
		public string Pattern
		{
			[global::__DynamicallyInvokable]
			[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
			get
			{
				return this.regexPattern;
			}
		}

		/// <summary>Gets the input text that the regular expression engine was processing when the time-out occurred.</summary>
		/// <returns>The regular expression input text.</returns>
		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x06003F17 RID: 16151 RVA: 0x00107135 File Offset: 0x00105335
		[global::__DynamicallyInvokable]
		public string Input
		{
			[global::__DynamicallyInvokable]
			[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
			get
			{
				return this.regexInput;
			}
		}

		/// <summary>Gets the time-out interval for a regular expression match.</summary>
		/// <returns>The time-out interval.</returns>
		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x06003F18 RID: 16152 RVA: 0x0010713D File Offset: 0x0010533D
		[global::__DynamicallyInvokable]
		public TimeSpan MatchTimeout
		{
			[global::__DynamicallyInvokable]
			[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
			get
			{
				return this.matchTimeout;
			}
		}

		// Token: 0x04002DEA RID: 11754
		private string regexInput;

		// Token: 0x04002DEB RID: 11755
		private string regexPattern;

		// Token: 0x04002DEC RID: 11756
		private TimeSpan matchTimeout = TimeSpan.FromTicks(-1L);
	}
}
