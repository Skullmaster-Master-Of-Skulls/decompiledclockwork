using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Security;
using log4net.Util;

namespace log4net.Core
{
	/// <summary>
	/// The internal representation of caller location information.
	/// </summary>
	/// <remarks>
	/// <para>
	/// This class uses the <c>System.Diagnostics.StackTrace</c> class to generate
	/// a call stack. The caller's information is then extracted from this stack.
	/// </para>
	/// <para>
	/// The <c>System.Diagnostics.StackTrace</c> class is not supported on the 
	/// .NET Compact Framework 1.0 therefore caller location information is not
	/// available on that framework.
	/// </para>
	/// <para>
	/// The <c>System.Diagnostics.StackTrace</c> class has this to say about Release builds:
	/// </para>
	/// <para>
	/// "StackTrace information will be most informative with Debug build configurations. 
	/// By default, Debug builds include debug symbols, while Release builds do not. The 
	/// debug symbols contain most of the file, method name, line number, and column 
	/// information used in constructing StackFrame and StackTrace objects. StackTrace 
	/// might not report as many method calls as expected, due to code transformations 
	/// that occur during optimization."
	/// </para>
	/// <para>
	/// This means that in a Release build the caller information may be incomplete or may 
	/// not exist at all! Therefore caller location information cannot be relied upon in a Release build.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x0200006B RID: 107
	[Serializable]
	public class LocationInfo
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="callerStackBoundaryDeclaringType">The declaring type of the method that is
		/// the stack boundary into the logging system for this call.</param>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Core.LocationInfo" />
		/// class based on the current thread.
		/// </para>
		/// </remarks>
		// Token: 0x06000386 RID: 902 RVA: 0x0000C164 File Offset: 0x0000A364
		public LocationInfo(Type callerStackBoundaryDeclaringType)
		{
			this.m_className = "?";
			this.m_fileName = "?";
			this.m_lineNumber = "?";
			this.m_methodName = "?";
			this.m_fullInfo = "?";
			if (callerStackBoundaryDeclaringType != null)
			{
				try
				{
					StackTrace stackTrace = new StackTrace(true);
					for (int i = 0; i < stackTrace.FrameCount; i++)
					{
						StackFrame frame = stackTrace.GetFrame(i);
						if (frame != null && frame.GetMethod().DeclaringType == callerStackBoundaryDeclaringType)
						{
							IL_00A3:
							while (i < stackTrace.FrameCount)
							{
								StackFrame frame2 = stackTrace.GetFrame(i);
								if (frame2 != null && frame2.GetMethod().DeclaringType != callerStackBoundaryDeclaringType)
								{
									break;
								}
								i++;
							}
							if (i < stackTrace.FrameCount)
							{
								int num = stackTrace.FrameCount - i;
								ArrayList arrayList = new ArrayList(num);
								this.m_stackFrames = new StackFrameItem[num];
								for (int j = i; j < stackTrace.FrameCount; j++)
								{
									arrayList.Add(new StackFrameItem(stackTrace.GetFrame(j)));
								}
								arrayList.CopyTo(this.m_stackFrames, 0);
								StackFrame frame3 = stackTrace.GetFrame(i);
								if (frame3 != null)
								{
									MethodBase method = frame3.GetMethod();
									if (method != null)
									{
										this.m_methodName = method.Name;
										if (method.DeclaringType != null)
										{
											this.m_className = method.DeclaringType.FullName;
										}
									}
									this.m_fileName = frame3.GetFileName();
									this.m_lineNumber = frame3.GetFileLineNumber().ToString(NumberFormatInfo.InvariantInfo);
									this.m_fullInfo = string.Concat(new object[] { this.m_className, '.', this.m_methodName, '(', this.m_fileName, ':', this.m_lineNumber, ')' });
								}
							}
							return;
						}
					}
					goto IL_00A3;
				}
				catch (SecurityException)
				{
					LogLog.Debug(LocationInfo.declaringType, "Security exception while trying to get caller stack frame. Error Ignored. Location Information Not Available.");
				}
			}
		}

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="className">The fully qualified class name.</param>
		/// <param name="methodName">The method name.</param>
		/// <param name="fileName">The file name.</param>
		/// <param name="lineNumber">The line number of the method within the file.</param>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Core.LocationInfo" />
		/// class with the specified data.
		/// </para>
		/// </remarks>
		// Token: 0x06000387 RID: 903 RVA: 0x0000C394 File Offset: 0x0000A594
		public LocationInfo(string className, string methodName, string fileName, string lineNumber)
		{
			this.m_className = className;
			this.m_fileName = fileName;
			this.m_lineNumber = lineNumber;
			this.m_methodName = methodName;
			this.m_fullInfo = string.Concat(new object[] { this.m_className, '.', this.m_methodName, '(', this.m_fileName, ':', this.m_lineNumber, ')' });
		}

		/// <summary>
		/// Gets the fully qualified class name of the caller making the logging 
		/// request.
		/// </summary>
		/// <value>
		/// The fully qualified class name of the caller making the logging 
		/// request.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets the fully qualified class name of the caller making the logging 
		/// request.
		/// </para>
		/// </remarks>
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000388 RID: 904 RVA: 0x0000C423 File Offset: 0x0000A623
		public string ClassName
		{
			get
			{
				return this.m_className;
			}
		}

		/// <summary>
		/// Gets the file name of the caller.
		/// </summary>
		/// <value>
		/// The file name of the caller.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets the file name of the caller.
		/// </para>
		/// </remarks>
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000389 RID: 905 RVA: 0x0000C42B File Offset: 0x0000A62B
		public string FileName
		{
			get
			{
				return this.m_fileName;
			}
		}

		/// <summary>
		/// Gets the line number of the caller.
		/// </summary>
		/// <value>
		/// The line number of the caller.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets the line number of the caller.
		/// </para>
		/// </remarks>
		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600038A RID: 906 RVA: 0x0000C433 File Offset: 0x0000A633
		public string LineNumber
		{
			get
			{
				return this.m_lineNumber;
			}
		}

		/// <summary>
		/// Gets the method name of the caller.
		/// </summary>
		/// <value>
		/// The method name of the caller.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets the method name of the caller.
		/// </para>
		/// </remarks>
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600038B RID: 907 RVA: 0x0000C43B File Offset: 0x0000A63B
		public string MethodName
		{
			get
			{
				return this.m_methodName;
			}
		}

		/// <summary>
		/// Gets all available caller information
		/// </summary>
		/// <value>
		/// All available caller information, in the format
		/// <c>fully.qualified.classname.of.caller.methodName(Filename:line)</c>
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets all available caller information, in the format
		/// <c>fully.qualified.classname.of.caller.methodName(Filename:line)</c>
		/// </para>
		/// </remarks>
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600038C RID: 908 RVA: 0x0000C443 File Offset: 0x0000A643
		public string FullInfo
		{
			get
			{
				return this.m_fullInfo;
			}
		}

		/// <summary>
		/// Gets the stack frames from the stack trace of the caller making the log request
		/// </summary>
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600038D RID: 909 RVA: 0x0000C44B File Offset: 0x0000A64B
		public StackFrameItem[] StackFrames
		{
			get
			{
				return this.m_stackFrames;
			}
		}

		/// <summary>
		/// When location information is not available the constant
		/// <c>NA</c> is returned. Current value of this string
		/// constant is <b>?</b>.
		/// </summary>
		// Token: 0x04000190 RID: 400
		private const string NA = "?";

		// Token: 0x04000191 RID: 401
		private readonly string m_className;

		// Token: 0x04000192 RID: 402
		private readonly string m_fileName;

		// Token: 0x04000193 RID: 403
		private readonly string m_lineNumber;

		// Token: 0x04000194 RID: 404
		private readonly string m_methodName;

		// Token: 0x04000195 RID: 405
		private readonly string m_fullInfo;

		// Token: 0x04000196 RID: 406
		private readonly StackFrameItem[] m_stackFrames;

		/// <summary>
		/// The fully qualified type of the LocationInfo class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x04000197 RID: 407
		private static readonly Type declaringType = typeof(LocationInfo);
	}
}
