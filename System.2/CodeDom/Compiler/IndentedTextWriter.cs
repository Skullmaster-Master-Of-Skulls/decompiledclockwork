using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace System.CodeDom.Compiler
{
	/// <summary>Provides a text writer that can indent new lines by a tab string token.</summary>
	// Token: 0x0200067F RID: 1663
	public class IndentedTextWriter : TextWriter
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.IndentedTextWriter" /> class using the specified text writer and default tab string.</summary>
		/// <param name="writer">The <see cref="T:System.IO.TextWriter" /> to use for output.</param>
		// Token: 0x06003D2C RID: 15660 RVA: 0x000FB2B3 File Offset: 0x000F94B3
		public IndentedTextWriter(TextWriter writer)
			: this(writer, "    ")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.IndentedTextWriter" /> class using the specified text writer and tab string.</summary>
		/// <param name="writer">The <see cref="T:System.IO.TextWriter" /> to use for output.</param>
		/// <param name="tabString">The tab string to use for indentation.</param>
		// Token: 0x06003D2D RID: 15661 RVA: 0x000FB2C1 File Offset: 0x000F94C1
		public IndentedTextWriter(TextWriter writer, string tabString)
			: base(CultureInfo.InvariantCulture)
		{
			this.writer = writer;
			this.tabString = tabString;
			this.indentLevel = 0;
			this.tabsPending = false;
		}

		/// <summary>Gets the encoding for the text writer to use.</summary>
		/// <returns>An <see cref="T:System.Text.Encoding" /> that indicates the encoding for the text writer to use.</returns>
		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06003D2E RID: 15662 RVA: 0x000FB2EA File Offset: 0x000F94EA
		public override Encoding Encoding
		{
			get
			{
				return this.writer.Encoding;
			}
		}

		/// <summary>Gets or sets the new line character to use.</summary>
		/// <returns>The new line character to use.</returns>
		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06003D2F RID: 15663 RVA: 0x000FB2F7 File Offset: 0x000F94F7
		// (set) Token: 0x06003D30 RID: 15664 RVA: 0x000FB304 File Offset: 0x000F9504
		public override string NewLine
		{
			get
			{
				return this.writer.NewLine;
			}
			set
			{
				this.writer.NewLine = value;
			}
		}

		/// <summary>Gets or sets the number of spaces to indent.</summary>
		/// <returns>The number of spaces to indent.</returns>
		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06003D31 RID: 15665 RVA: 0x000FB312 File Offset: 0x000F9512
		// (set) Token: 0x06003D32 RID: 15666 RVA: 0x000FB31A File Offset: 0x000F951A
		public int Indent
		{
			get
			{
				return this.indentLevel;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				this.indentLevel = value;
			}
		}

		/// <summary>Gets the <see cref="T:System.IO.TextWriter" /> to use.</summary>
		/// <returns>The <see cref="T:System.IO.TextWriter" /> to use.</returns>
		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x06003D33 RID: 15667 RVA: 0x000FB32A File Offset: 0x000F952A
		public TextWriter InnerWriter
		{
			get
			{
				return this.writer;
			}
		}

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x06003D34 RID: 15668 RVA: 0x000FB332 File Offset: 0x000F9532
		internal string TabString
		{
			get
			{
				return this.tabString;
			}
		}

		/// <summary>Closes the document being written to.</summary>
		// Token: 0x06003D35 RID: 15669 RVA: 0x000FB33A File Offset: 0x000F953A
		public override void Close()
		{
			this.writer.Close();
		}

		/// <summary>Flushes the stream.</summary>
		// Token: 0x06003D36 RID: 15670 RVA: 0x000FB347 File Offset: 0x000F9547
		public override void Flush()
		{
			this.writer.Flush();
		}

		/// <summary>Outputs the tab string once for each level of indentation according to the <see cref="P:System.CodeDom.Compiler.IndentedTextWriter.Indent" /> property.</summary>
		// Token: 0x06003D37 RID: 15671 RVA: 0x000FB354 File Offset: 0x000F9554
		protected virtual void OutputTabs()
		{
			if (this.tabsPending)
			{
				for (int i = 0; i < this.indentLevel; i++)
				{
					this.writer.Write(this.tabString);
				}
				this.tabsPending = false;
			}
		}

		/// <summary>Writes the specified string to the text stream.</summary>
		/// <param name="s">The string to write.</param>
		// Token: 0x06003D38 RID: 15672 RVA: 0x000FB392 File Offset: 0x000F9592
		public override void Write(string s)
		{
			this.OutputTabs();
			this.writer.Write(s);
		}

		/// <summary>Writes the text representation of a Boolean value to the text stream.</summary>
		/// <param name="value">The Boolean value to write.</param>
		// Token: 0x06003D39 RID: 15673 RVA: 0x000FB3A6 File Offset: 0x000F95A6
		public override void Write(bool value)
		{
			this.OutputTabs();
			this.writer.Write(value);
		}

		/// <summary>Writes a character to the text stream.</summary>
		/// <param name="value">The character to write.</param>
		// Token: 0x06003D3A RID: 15674 RVA: 0x000FB3BA File Offset: 0x000F95BA
		public override void Write(char value)
		{
			this.OutputTabs();
			this.writer.Write(value);
		}

		/// <summary>Writes a character array to the text stream.</summary>
		/// <param name="buffer">The character array to write.</param>
		// Token: 0x06003D3B RID: 15675 RVA: 0x000FB3CE File Offset: 0x000F95CE
		public override void Write(char[] buffer)
		{
			this.OutputTabs();
			this.writer.Write(buffer);
		}

		/// <summary>Writes a subarray of characters to the text stream.</summary>
		/// <param name="buffer">The character array to write data from.</param>
		/// <param name="index">Starting index in the buffer.</param>
		/// <param name="count">The number of characters to write.</param>
		// Token: 0x06003D3C RID: 15676 RVA: 0x000FB3E2 File Offset: 0x000F95E2
		public override void Write(char[] buffer, int index, int count)
		{
			this.OutputTabs();
			this.writer.Write(buffer, index, count);
		}

		/// <summary>Writes the text representation of a Double to the text stream.</summary>
		/// <param name="value">The <see langword="double" /> to write.</param>
		// Token: 0x06003D3D RID: 15677 RVA: 0x000FB3F8 File Offset: 0x000F95F8
		public override void Write(double value)
		{
			this.OutputTabs();
			this.writer.Write(value);
		}

		/// <summary>Writes the text representation of a Single to the text stream.</summary>
		/// <param name="value">The <see langword="single" /> to write.</param>
		// Token: 0x06003D3E RID: 15678 RVA: 0x000FB40C File Offset: 0x000F960C
		public override void Write(float value)
		{
			this.OutputTabs();
			this.writer.Write(value);
		}

		/// <summary>Writes the text representation of an integer to the text stream.</summary>
		/// <param name="value">The integer to write.</param>
		// Token: 0x06003D3F RID: 15679 RVA: 0x000FB420 File Offset: 0x000F9620
		public override void Write(int value)
		{
			this.OutputTabs();
			this.writer.Write(value);
		}

		/// <summary>Writes the text representation of an 8-byte integer to the text stream.</summary>
		/// <param name="value">The 8-byte integer to write.</param>
		// Token: 0x06003D40 RID: 15680 RVA: 0x000FB434 File Offset: 0x000F9634
		public override void Write(long value)
		{
			this.OutputTabs();
			this.writer.Write(value);
		}

		/// <summary>Writes the text representation of an object to the text stream.</summary>
		/// <param name="value">The object to write.</param>
		// Token: 0x06003D41 RID: 15681 RVA: 0x000FB448 File Offset: 0x000F9648
		public override void Write(object value)
		{
			this.OutputTabs();
			this.writer.Write(value);
		}

		/// <summary>Writes out a formatted string, using the same semantics as specified.</summary>
		/// <param name="format">The formatting string.</param>
		/// <param name="arg0">The object to write into the formatted string.</param>
		// Token: 0x06003D42 RID: 15682 RVA: 0x000FB45C File Offset: 0x000F965C
		public override void Write(string format, object arg0)
		{
			this.OutputTabs();
			this.writer.Write(format, arg0);
		}

		/// <summary>Writes out a formatted string, using the same semantics as specified.</summary>
		/// <param name="format">The formatting string to use.</param>
		/// <param name="arg0">The first object to write into the formatted string.</param>
		/// <param name="arg1">The second object to write into the formatted string.</param>
		// Token: 0x06003D43 RID: 15683 RVA: 0x000FB471 File Offset: 0x000F9671
		public override void Write(string format, object arg0, object arg1)
		{
			this.OutputTabs();
			this.writer.Write(format, arg0, arg1);
		}

		/// <summary>Writes out a formatted string, using the same semantics as specified.</summary>
		/// <param name="format">The formatting string to use.</param>
		/// <param name="arg">The argument array to output.</param>
		// Token: 0x06003D44 RID: 15684 RVA: 0x000FB487 File Offset: 0x000F9687
		public override void Write(string format, params object[] arg)
		{
			this.OutputTabs();
			this.writer.Write(format, arg);
		}

		/// <summary>Writes the specified string to a line without tabs.</summary>
		/// <param name="s">The string to write.</param>
		// Token: 0x06003D45 RID: 15685 RVA: 0x000FB49C File Offset: 0x000F969C
		public void WriteLineNoTabs(string s)
		{
			this.writer.WriteLine(s);
		}

		/// <summary>Writes the specified string, followed by a line terminator, to the text stream.</summary>
		/// <param name="s">The string to write.</param>
		// Token: 0x06003D46 RID: 15686 RVA: 0x000FB4AA File Offset: 0x000F96AA
		public override void WriteLine(string s)
		{
			this.OutputTabs();
			this.writer.WriteLine(s);
			this.tabsPending = true;
		}

		/// <summary>Writes a line terminator.</summary>
		// Token: 0x06003D47 RID: 15687 RVA: 0x000FB4C5 File Offset: 0x000F96C5
		public override void WriteLine()
		{
			this.OutputTabs();
			this.writer.WriteLine();
			this.tabsPending = true;
		}

		/// <summary>Writes the text representation of a Boolean, followed by a line terminator, to the text stream.</summary>
		/// <param name="value">The Boolean to write.</param>
		// Token: 0x06003D48 RID: 15688 RVA: 0x000FB4DF File Offset: 0x000F96DF
		public override void WriteLine(bool value)
		{
			this.OutputTabs();
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		/// <summary>Writes a character, followed by a line terminator, to the text stream.</summary>
		/// <param name="value">The character to write.</param>
		// Token: 0x06003D49 RID: 15689 RVA: 0x000FB4FA File Offset: 0x000F96FA
		public override void WriteLine(char value)
		{
			this.OutputTabs();
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		/// <summary>Writes a character array, followed by a line terminator, to the text stream.</summary>
		/// <param name="buffer">The character array to write.</param>
		// Token: 0x06003D4A RID: 15690 RVA: 0x000FB515 File Offset: 0x000F9715
		public override void WriteLine(char[] buffer)
		{
			this.OutputTabs();
			this.writer.WriteLine(buffer);
			this.tabsPending = true;
		}

		/// <summary>Writes a subarray of characters, followed by a line terminator, to the text stream.</summary>
		/// <param name="buffer">The character array to write data from.</param>
		/// <param name="index">Starting index in the buffer.</param>
		/// <param name="count">The number of characters to write.</param>
		// Token: 0x06003D4B RID: 15691 RVA: 0x000FB530 File Offset: 0x000F9730
		public override void WriteLine(char[] buffer, int index, int count)
		{
			this.OutputTabs();
			this.writer.WriteLine(buffer, index, count);
			this.tabsPending = true;
		}

		/// <summary>Writes the text representation of a Double, followed by a line terminator, to the text stream.</summary>
		/// <param name="value">The <see langword="double" /> to write.</param>
		// Token: 0x06003D4C RID: 15692 RVA: 0x000FB54D File Offset: 0x000F974D
		public override void WriteLine(double value)
		{
			this.OutputTabs();
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		/// <summary>Writes the text representation of a Single, followed by a line terminator, to the text stream.</summary>
		/// <param name="value">The <see langword="single" /> to write.</param>
		// Token: 0x06003D4D RID: 15693 RVA: 0x000FB568 File Offset: 0x000F9768
		public override void WriteLine(float value)
		{
			this.OutputTabs();
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		/// <summary>Writes the text representation of an integer, followed by a line terminator, to the text stream.</summary>
		/// <param name="value">The integer to write.</param>
		// Token: 0x06003D4E RID: 15694 RVA: 0x000FB583 File Offset: 0x000F9783
		public override void WriteLine(int value)
		{
			this.OutputTabs();
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		/// <summary>Writes the text representation of an 8-byte integer, followed by a line terminator, to the text stream.</summary>
		/// <param name="value">The 8-byte integer to write.</param>
		// Token: 0x06003D4F RID: 15695 RVA: 0x000FB59E File Offset: 0x000F979E
		public override void WriteLine(long value)
		{
			this.OutputTabs();
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		/// <summary>Writes the text representation of an object, followed by a line terminator, to the text stream.</summary>
		/// <param name="value">The object to write.</param>
		// Token: 0x06003D50 RID: 15696 RVA: 0x000FB5B9 File Offset: 0x000F97B9
		public override void WriteLine(object value)
		{
			this.OutputTabs();
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		/// <summary>Writes out a formatted string, followed by a line terminator, using the same semantics as specified.</summary>
		/// <param name="format">The formatting string.</param>
		/// <param name="arg0">The object to write into the formatted string.</param>
		// Token: 0x06003D51 RID: 15697 RVA: 0x000FB5D4 File Offset: 0x000F97D4
		public override void WriteLine(string format, object arg0)
		{
			this.OutputTabs();
			this.writer.WriteLine(format, arg0);
			this.tabsPending = true;
		}

		/// <summary>Writes out a formatted string, followed by a line terminator, using the same semantics as specified.</summary>
		/// <param name="format">The formatting string to use.</param>
		/// <param name="arg0">The first object to write into the formatted string.</param>
		/// <param name="arg1">The second object to write into the formatted string.</param>
		// Token: 0x06003D52 RID: 15698 RVA: 0x000FB5F0 File Offset: 0x000F97F0
		public override void WriteLine(string format, object arg0, object arg1)
		{
			this.OutputTabs();
			this.writer.WriteLine(format, arg0, arg1);
			this.tabsPending = true;
		}

		/// <summary>Writes out a formatted string, followed by a line terminator, using the same semantics as specified.</summary>
		/// <param name="format">The formatting string to use.</param>
		/// <param name="arg">The argument array to output.</param>
		// Token: 0x06003D53 RID: 15699 RVA: 0x000FB60D File Offset: 0x000F980D
		public override void WriteLine(string format, params object[] arg)
		{
			this.OutputTabs();
			this.writer.WriteLine(format, arg);
			this.tabsPending = true;
		}

		/// <summary>Writes the text representation of a UInt32, followed by a line terminator, to the text stream.</summary>
		/// <param name="value">A UInt32 to output.</param>
		// Token: 0x06003D54 RID: 15700 RVA: 0x000FB629 File Offset: 0x000F9829
		[CLSCompliant(false)]
		public override void WriteLine(uint value)
		{
			this.OutputTabs();
			this.writer.WriteLine(value);
			this.tabsPending = true;
		}

		// Token: 0x06003D55 RID: 15701 RVA: 0x000FB644 File Offset: 0x000F9844
		internal void InternalOutputTabs()
		{
			for (int i = 0; i < this.indentLevel; i++)
			{
				this.writer.Write(this.tabString);
			}
		}

		// Token: 0x04002C9A RID: 11418
		private TextWriter writer;

		// Token: 0x04002C9B RID: 11419
		private int indentLevel;

		// Token: 0x04002C9C RID: 11420
		private bool tabsPending;

		// Token: 0x04002C9D RID: 11421
		private string tabString;

		/// <summary>Specifies the default tab string. This field is constant.</summary>
		// Token: 0x04002C9E RID: 11422
		public const string DefaultTabString = "    ";
	}
}
