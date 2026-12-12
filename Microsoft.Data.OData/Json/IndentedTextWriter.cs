using System;
using System.IO;
using System.Text;

namespace Microsoft.Data.OData.Json
{
	/// <summary>
	/// Writes text indented as per the indentation level setting
	/// </summary>
	// Token: 0x020002A3 RID: 675
	internal sealed class IndentedTextWriter : TextWriter
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="writer">The underlying writer to wrap.</param>
		/// <param name="enableIndentation">Set to true if the writer should actually indent or not.</param>
		// Token: 0x060016BB RID: 5819 RVA: 0x000530A1 File Offset: 0x000512A1
		public IndentedTextWriter(TextWriter writer, bool enableIndentation)
			: base(writer.FormatProvider)
		{
			this.writer = writer;
			this.enableIndentation = enableIndentation;
		}

		/// <summary>
		/// Returns the Encoding for the given writer.
		/// </summary>
		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x060016BC RID: 5820 RVA: 0x000530BD File Offset: 0x000512BD
		public override Encoding Encoding
		{
			get
			{
				return this.writer.Encoding;
			}
		}

		/// <summary>
		/// Returns the new line character.
		/// </summary>
		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x060016BD RID: 5821 RVA: 0x000530CA File Offset: 0x000512CA
		public override string NewLine
		{
			get
			{
				return this.writer.NewLine;
			}
		}

		/// <summary>
		/// Increases the level of indentation applied to the output.
		/// </summary>
		// Token: 0x060016BE RID: 5822 RVA: 0x000530D7 File Offset: 0x000512D7
		public void IncreaseIndentation()
		{
			this.indentLevel++;
		}

		/// <summary>
		/// Decreases the level of indentation applied to the output.
		/// </summary>
		// Token: 0x060016BF RID: 5823 RVA: 0x000530E7 File Offset: 0x000512E7
		public void DecreaseIndentation()
		{
			if (this.indentLevel < 1)
			{
				this.indentLevel = 0;
				return;
			}
			this.indentLevel--;
		}

		/// <summary>
		/// Closes the underlying writer.
		/// </summary>
		// Token: 0x060016C0 RID: 5824 RVA: 0x00053108 File Offset: 0x00051308
		public override void Close()
		{
			IndentedTextWriter.InternalCloseOrDispose();
		}

		/// <summary>
		/// Clears the buffer of the current writer.
		/// </summary>
		// Token: 0x060016C1 RID: 5825 RVA: 0x0005310F File Offset: 0x0005130F
		public override void Flush()
		{
			this.writer.Flush();
		}

		/// <summary>
		/// Writes the given string value to the underlying writer.
		/// </summary>
		/// <param name="s">String value to be written.</param>
		// Token: 0x060016C2 RID: 5826 RVA: 0x0005311C File Offset: 0x0005131C
		public override void Write(string s)
		{
			this.WriteIndentation();
			this.writer.Write(s);
		}

		/// <summary>
		/// Writes the given char value to the underlying writer.
		/// </summary>
		/// <param name="value">Char value to be written.</param>
		// Token: 0x060016C3 RID: 5827 RVA: 0x00053130 File Offset: 0x00051330
		public override void Write(char value)
		{
			this.WriteIndentation();
			this.writer.Write(value);
		}

		/// <summary>
		/// Writes a new line.
		/// </summary>
		// Token: 0x060016C4 RID: 5828 RVA: 0x00053144 File Offset: 0x00051344
		public override void WriteLine()
		{
			if (this.enableIndentation)
			{
				base.WriteLine();
			}
			this.indentationPending = true;
		}

		/// <summary>
		/// Closes or disposes the underlying writer.
		/// </summary>
		// Token: 0x060016C5 RID: 5829 RVA: 0x0005315B File Offset: 0x0005135B
		private static void InternalCloseOrDispose()
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Writes the tabs depending on the indent level.
		/// </summary>
		// Token: 0x060016C6 RID: 5830 RVA: 0x00053164 File Offset: 0x00051364
		private void WriteIndentation()
		{
			if (!this.enableIndentation || !this.indentationPending)
			{
				return;
			}
			for (int i = 0; i < this.indentLevel; i++)
			{
				this.writer.Write("  ");
			}
			this.indentationPending = false;
		}

		/// <summary>
		/// The indentation string to prepand to each line for each indentation level.
		/// </summary>
		// Token: 0x04000936 RID: 2358
		private const string IndentationString = "  ";

		/// <summary>
		/// The underlying writer to write to.
		/// </summary>
		// Token: 0x04000937 RID: 2359
		private readonly TextWriter writer;

		/// <summary>
		/// Set to true if the writer should actually indent or not.
		/// </summary>
		// Token: 0x04000938 RID: 2360
		private readonly bool enableIndentation;

		/// <summary>
		/// Number which specifies the level of indentation. Starts with 0 which means no indentation.
		/// </summary>
		// Token: 0x04000939 RID: 2361
		private int indentLevel;

		/// <summary>
		/// Set to true if indentation should be written before the next string is written.
		/// </summary>
		// Token: 0x0400093A RID: 2362
		private bool indentationPending;
	}
}
