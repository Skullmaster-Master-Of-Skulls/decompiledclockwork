using System;
using System.ComponentModel;
using JetBrains.Annotations;

namespace NLog
{
	/// <summary>
	/// Logger with only generic methods (passing 'LogLevel' to methods) and core properties.
	/// </summary>
	/// <content>
	/// Auto-generated Logger members for binary compatibility with NLog 1.0.
	/// </content>
	// Token: 0x0200006A RID: 106
	[CLSCompliant(false)]
	public interface ILoggerBase
	{
		/// <summary>
		/// Occurs when logger configuration changes.
		/// </summary>
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000275 RID: 629
		// (remove) Token: 0x06000276 RID: 630
		event EventHandler<EventArgs> LoggerReconfigured;

		/// <summary>
		/// Gets the name of the logger.
		/// </summary>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000277 RID: 631
		string Name { get; }

		/// <summary>
		/// Gets the factory that created this logger.
		/// </summary>
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000278 RID: 632
		LogFactory Factory { get; }

		/// <summary>
		/// Gets a value indicating whether logging is enabled for the specified level.
		/// </summary>
		/// <param name="level">Log level to be checked.</param>
		/// <returns>A value of <see langword="true" /> if logging is enabled for the specified level, otherwise it returns <see langword="false" />.</returns>
		// Token: 0x06000279 RID: 633
		bool IsEnabled(LogLevel level);

		/// <summary>
		/// Writes the specified diagnostic message.
		/// </summary>
		/// <param name="logEvent">Log event.</param>
		// Token: 0x0600027A RID: 634
		void Log(LogEventInfo logEvent);

		/// <summary>
		/// Writes the specified diagnostic message.
		/// </summary>
		/// <param name="wrapperType">The name of the type that wraps Logger.</param>
		/// <param name="logEvent">Log event.</param>
		// Token: 0x0600027B RID: 635
		void Log(Type wrapperType, LogEventInfo logEvent);

		/// <overloads>
		/// Writes the diagnostic message at the specified level using the specified format provider and format parameters.
		/// </overloads>
		/// <summary>
		/// Writes the diagnostic message at the specified level.
		/// </summary>
		/// <typeparam name="T">Type of the value.</typeparam>
		/// <param name="level">The log level.</param>
		/// <param name="value">The value to be written.</param>
		// Token: 0x0600027C RID: 636
		void Log<T>(LogLevel level, T value);

		/// <summary>
		/// Writes the diagnostic message at the specified level.
		/// </summary>
		/// <typeparam name="T">Type of the value.</typeparam>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="value">The value to be written.</param>
		// Token: 0x0600027D RID: 637
		void Log<T>(LogLevel level, IFormatProvider formatProvider, T value);

		/// <summary>
		/// Writes the diagnostic message at the specified level.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="messageFunc">A function returning message to be written. Function is not evaluated if logging is not enabled.</param>
		// Token: 0x0600027E RID: 638
		void Log(LogLevel level, LogMessageGenerator messageFunc);

		/// <summary>
		/// Writes the diagnostic message and exception at the specified level.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> to be written.</param>
		/// <param name="exception">An exception to be logged.</param>
		// Token: 0x0600027F RID: 639
		[Obsolete("Use Log(LogLevel level, Exception exception, [Localizable(false)] string message, params object[] args)")]
		void LogException(LogLevel level, [Localizable(false)] string message, Exception exception);

		/// <summary>
		/// Writes the diagnostic message and exception at the specified level.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> to be written.</param>
		/// <param name="args">Arguments to format.</param>
		/// <param name="exception">An exception to be logged.</param>
		// Token: 0x06000280 RID: 640
		[StringFormatMethod("message")]
		void Log(LogLevel level, Exception exception, [Localizable(false)] string message, params object[] args);

		/// <summary>
		/// Writes the diagnostic message and exception at the specified level.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> to be written.</param>
		/// <param name="args">Arguments to format.</param>
		/// <param name="exception">An exception to be logged.</param>
		// Token: 0x06000281 RID: 641
		[StringFormatMethod("message")]
		void Log(LogLevel level, Exception exception, IFormatProvider formatProvider, [Localizable(false)] string message, params object[] args);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified parameters and formatting them with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="args">Arguments to format.</param>
		// Token: 0x06000282 RID: 642
		[StringFormatMethod("message")]
		void Log(LogLevel level, IFormatProvider formatProvider, [Localizable(false)] string message, params object[] args);

		/// <summary>
		/// Writes the diagnostic message at the specified level.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">Log message.</param>
		// Token: 0x06000283 RID: 643
		void Log(LogLevel level, [Localizable(false)] string message);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified parameters.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="args">Arguments to format.</param>
		// Token: 0x06000284 RID: 644
		[StringFormatMethod("message")]
		void Log(LogLevel level, [Localizable(false)] string message, params object[] args);

		/// <summary>
		/// Writes the diagnostic message and exception at the specified level.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> to be written.</param>
		/// <param name="exception">An exception to be logged.</param>
		// Token: 0x06000285 RID: 645
		[Obsolete("Use Log(LogLevel level, Exception exception, [Localizable(false)] string message, params object[] args)")]
		void Log(LogLevel level, [Localizable(false)] string message, Exception exception);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument">The type of the argument.</typeparam>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000286 RID: 646
		[StringFormatMethod("message")]
		void Log<TArgument>(LogLevel level, IFormatProvider formatProvider, [Localizable(false)] string message, TArgument argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified parameter.
		/// </summary>
		/// <typeparam name="TArgument">The type of the argument.</typeparam>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000287 RID: 647
		[StringFormatMethod("message")]
		void Log<TArgument>(LogLevel level, [Localizable(false)] string message, TArgument argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified arguments formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		// Token: 0x06000288 RID: 648
		[StringFormatMethod("message")]
		void Log<TArgument1, TArgument2>(LogLevel level, IFormatProvider formatProvider, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified parameters.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		// Token: 0x06000289 RID: 649
		[StringFormatMethod("message")]
		void Log<TArgument1, TArgument2>(LogLevel level, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified arguments formatting it with the supplied format provider.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <typeparam name="TArgument3">The type of the third argument.</typeparam>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		/// <param name="argument3">The third argument to format.</param>
		// Token: 0x0600028A RID: 650
		[StringFormatMethod("message")]
		void Log<TArgument1, TArgument2, TArgument3>(LogLevel level, IFormatProvider formatProvider, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2, TArgument3 argument3);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified parameters.
		/// </summary>
		/// <typeparam name="TArgument1">The type of the first argument.</typeparam>
		/// <typeparam name="TArgument2">The type of the second argument.</typeparam>
		/// <typeparam name="TArgument3">The type of the third argument.</typeparam>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument1">The first argument to format.</param>
		/// <param name="argument2">The second argument to format.</param>
		/// <param name="argument3">The third argument to format.</param>
		// Token: 0x0600028B RID: 651
		[StringFormatMethod("message")]
		void Log<TArgument1, TArgument2, TArgument3>(LogLevel level, [Localizable(false)] string message, TArgument1 argument1, TArgument2 argument2, TArgument3 argument3);

		/// <summary>
		/// Writes the diagnostic message at the specified level.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="value">A <see langword="object" /> to be written.</param>
		// Token: 0x0600028C RID: 652
		[EditorBrowsable(EditorBrowsableState.Never)]
		void Log(LogLevel level, object value);

		/// <summary>
		/// Writes the diagnostic message at the specified level.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="value">A <see langword="object" /> to be written.</param>
		// Token: 0x0600028D RID: 653
		[EditorBrowsable(EditorBrowsableState.Never)]
		void Log(LogLevel level, IFormatProvider formatProvider, object value);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified parameters.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="arg1">First argument to format.</param>
		/// <param name="arg2">Second argument to format.</param>
		// Token: 0x0600028E RID: 654
		[EditorBrowsable(EditorBrowsableState.Never)]
		[StringFormatMethod("message")]
		void Log(LogLevel level, string message, object arg1, object arg2);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified parameters.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing format items.</param>
		/// <param name="arg1">First argument to format.</param>
		/// <param name="arg2">Second argument to format.</param>
		/// <param name="arg3">Third argument to format.</param>
		// Token: 0x0600028F RID: 655
		[EditorBrowsable(EditorBrowsableState.Never)]
		[StringFormatMethod("message")]
		void Log(LogLevel level, string message, object arg1, object arg2, object arg3);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000290 RID: 656
		[EditorBrowsable(EditorBrowsableState.Never)]
		[StringFormatMethod("message")]
		void Log(LogLevel level, IFormatProvider formatProvider, string message, bool argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000291 RID: 657
		[EditorBrowsable(EditorBrowsableState.Never)]
		[StringFormatMethod("message")]
		void Log(LogLevel level, string message, bool argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000292 RID: 658
		[StringFormatMethod("message")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void Log(LogLevel level, IFormatProvider formatProvider, string message, char argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000293 RID: 659
		[StringFormatMethod("message")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void Log(LogLevel level, string message, char argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000294 RID: 660
		[EditorBrowsable(EditorBrowsableState.Never)]
		[StringFormatMethod("message")]
		void Log(LogLevel level, IFormatProvider formatProvider, string message, byte argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000295 RID: 661
		[StringFormatMethod("message")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void Log(LogLevel level, string message, byte argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000296 RID: 662
		[StringFormatMethod("message")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void Log(LogLevel level, IFormatProvider formatProvider, string message, string argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000297 RID: 663
		[EditorBrowsable(EditorBrowsableState.Never)]
		[StringFormatMethod("message")]
		void Log(LogLevel level, string message, string argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000298 RID: 664
		[EditorBrowsable(EditorBrowsableState.Never)]
		[StringFormatMethod("message")]
		void Log(LogLevel level, IFormatProvider formatProvider, string message, int argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x06000299 RID: 665
		[StringFormatMethod("message")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void Log(LogLevel level, string message, int argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600029A RID: 666
		[StringFormatMethod("message")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void Log(LogLevel level, IFormatProvider formatProvider, string message, long argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600029B RID: 667
		[EditorBrowsable(EditorBrowsableState.Never)]
		[StringFormatMethod("message")]
		void Log(LogLevel level, string message, long argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600029C RID: 668
		[EditorBrowsable(EditorBrowsableState.Never)]
		[StringFormatMethod("message")]
		void Log(LogLevel level, IFormatProvider formatProvider, string message, float argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600029D RID: 669
		[EditorBrowsable(EditorBrowsableState.Never)]
		[StringFormatMethod("message")]
		void Log(LogLevel level, string message, float argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600029E RID: 670
		[EditorBrowsable(EditorBrowsableState.Never)]
		[StringFormatMethod("message")]
		void Log(LogLevel level, IFormatProvider formatProvider, string message, double argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x0600029F RID: 671
		[StringFormatMethod("message")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void Log(LogLevel level, string message, double argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060002A0 RID: 672
		[EditorBrowsable(EditorBrowsableState.Never)]
		[StringFormatMethod("message")]
		void Log(LogLevel level, IFormatProvider formatProvider, string message, decimal argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060002A1 RID: 673
		[EditorBrowsable(EditorBrowsableState.Never)]
		[StringFormatMethod("message")]
		void Log(LogLevel level, string message, decimal argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060002A2 RID: 674
		[EditorBrowsable(EditorBrowsableState.Never)]
		[StringFormatMethod("message")]
		void Log(LogLevel level, IFormatProvider formatProvider, string message, object argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060002A3 RID: 675
		[StringFormatMethod("message")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void Log(LogLevel level, string message, object argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060002A4 RID: 676
		[StringFormatMethod("message")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void Log(LogLevel level, IFormatProvider formatProvider, string message, sbyte argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>    
		// Token: 0x060002A5 RID: 677
		[StringFormatMethod("message")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void Log(LogLevel level, string message, sbyte argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>        
		// Token: 0x060002A6 RID: 678
		[EditorBrowsable(EditorBrowsableState.Never)]
		[StringFormatMethod("message")]
		void Log(LogLevel level, IFormatProvider formatProvider, string message, uint argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060002A7 RID: 679
		[EditorBrowsable(EditorBrowsableState.Never)]
		[StringFormatMethod("message")]
		void Log(LogLevel level, string message, uint argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter and formatting it with the supplied format provider.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="formatProvider">An IFormatProvider that supplies culture-specific formatting information.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060002A8 RID: 680
		[StringFormatMethod("message")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void Log(LogLevel level, IFormatProvider formatProvider, string message, ulong argument);

		/// <summary>
		/// Writes the diagnostic message at the specified level using the specified value as a parameter.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="message">A <see langword="string" /> containing one format item.</param>
		/// <param name="argument">The argument to format.</param>
		// Token: 0x060002A9 RID: 681
		[StringFormatMethod("message")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void Log(LogLevel level, string message, ulong argument);
	}
}
