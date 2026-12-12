using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Razor.Parser.SyntaxTree;
using System.Web.Razor.Resources;
using System.Web.Razor.Text;
using System.Web.Razor.Utils;

namespace System.Web.Razor.Parser
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Represents a parser whose context can be switched to either a code or a markup.</summary>
	// Token: 0x0200008D RID: 141
	public class ParserContext
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Initializes a new instance of the <see cref="T:System.Web.Razor.Parser.ParserContext" /> class.</summary>
		/// <param name="source">The source document.</param>
		/// <param name="codeParser">The code parser for the context.</param>
		/// <param name="markupParser">The markup parser for the context.</param>
		/// <param name="activeParser">The active parser for the context.</param>
		// Token: 0x060005DF RID: 1503 RVA: 0x00016C34 File Offset: 0x00014E34
		public ParserContext(ITextDocument source, ParserBase codeParser, ParserBase markupParser, ParserBase activeParser)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (codeParser == null)
			{
				throw new ArgumentNullException("codeParser");
			}
			if (markupParser == null)
			{
				throw new ArgumentNullException("markupParser");
			}
			if (activeParser == null)
			{
				throw new ArgumentNullException("activeParser");
			}
			if (activeParser != codeParser && activeParser != markupParser)
			{
				throw new ArgumentException(RazorResources.ActiveParser_Must_Be_Code_Or_Markup_Parser, "activeParser");
			}
			this.Source = new TextDocumentReader(source);
			this.CodeParser = codeParser;
			this.MarkupParser = markupParser;
			this.ActiveParser = activeParser;
			this.Errors = new List<RazorError>();
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets or sets the list of errors during parsing.</summary>
		/// <returns>The list of errors.</returns>
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x00016CD2 File Offset: 0x00014ED2
		// (set) Token: 0x060005E1 RID: 1505 RVA: 0x00016CDA File Offset: 0x00014EDA
		public IList<RazorError> Errors { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets or sets the text reader for the source document.</summary>
		/// <returns>The text reader for the source document.</returns>
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x00016CE3 File Offset: 0x00014EE3
		// (set) Token: 0x060005E3 RID: 1507 RVA: 0x00016CEB File Offset: 0x00014EEB
		public TextDocumentReader Source { get; set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets or sets the code parser for the context.</summary>
		/// <returns>The code parser for the context.</returns>
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x00016CF4 File Offset: 0x00014EF4
		// (set) Token: 0x060005E5 RID: 1509 RVA: 0x00016CFC File Offset: 0x00014EFC
		public ParserBase CodeParser { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets or sets the markup parser for the context.</summary>
		/// <returns>The markup parser for the context.</returns>
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x00016D05 File Offset: 0x00014F05
		// (set) Token: 0x060005E7 RID: 1511 RVA: 0x00016D0D File Offset: 0x00014F0D
		public ParserBase MarkupParser { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets or sets the active parser for the context.</summary>
		/// <returns>The active parser for the context.</returns>
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x00016D16 File Offset: 0x00014F16
		// (set) Token: 0x060005E9 RID: 1513 RVA: 0x00016D1E File Offset: 0x00014F1E
		public ParserBase ActiveParser { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets or sets a value that indicates whether the parser is in design mode.</summary>
		/// <returns>true if the parser is in design mode; otherwise, false.</returns>
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x00016D27 File Offset: 0x00014F27
		// (set) Token: 0x060005EB RID: 1515 RVA: 0x00016D2F File Offset: 0x00014F2F
		public bool DesignTimeMode { get; set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets the current block builder.</summary>
		/// <returns>The current block builder.</returns>
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x00016D38 File Offset: 0x00014F38
		public BlockBuilder CurrentBlock
		{
			get
			{
				return this._blockStack.Peek();
			}
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets or sets the last span.</summary>
		/// <returns>The last span.</returns>
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x00016D45 File Offset: 0x00014F45
		// (set) Token: 0x060005EE RID: 1518 RVA: 0x00016D4D File Offset: 0x00014F4D
		public Span LastSpan { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets or sets a value that indicates whether white space is significant to ancestor block.</summary>
		/// <returns>true is white space is significant to ancestor block; otherwise, false.</returns>
		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x00016D56 File Offset: 0x00014F56
		// (set) Token: 0x060005F0 RID: 1520 RVA: 0x00016D5E File Offset: 0x00014F5E
		public bool WhiteSpaceIsSignificantToAncestorBlock { get; set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets the last accepted characters.</summary>
		/// <returns>One of the values of the <see cref="T:System.Web.Razor.Parser.SyntaxTree.AcceptedCharacters" /> enumeration.</returns>
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x00016D67 File Offset: 0x00014F67
		public AcceptedCharacters LastAcceptedCharacters
		{
			get
			{
				if (this.LastSpan == null)
				{
					return AcceptedCharacters.None;
				}
				return this.LastSpan.EditHandler.AcceptedCharacters;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x00016D83 File Offset: 0x00014F83
		internal Stack<BlockBuilder> BlockStack
		{
			get
			{
				return this._blockStack;
			}
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets the current character available from the source.</summary>
		/// <returns>The current character available from the source.</returns>
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x00016D8C File Offset: 0x00014F8C
		public char CurrentCharacter
		{
			get
			{
				if (this._terminated)
				{
					return '\0';
				}
				int num = this.Source.Peek();
				if (num == -1)
				{
					return '\0';
				}
				return (char)num;
			}
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Gets a value that indicates whether the source status is end of file.</summary>
		/// <returns>true if the source status is end of file; otherwise, false.</returns>
		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x00016DB7 File Offset: 0x00014FB7
		public bool EndOfFile
		{
			get
			{
				return this._terminated || this.Source.Peek() == -1;
			}
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Adds the specified span at the end of the block builder stack.</summary>
		/// <param name="span">The span to add.</param>
		// Token: 0x060005F5 RID: 1525 RVA: 0x00016DD1 File Offset: 0x00014FD1
		public void AddSpan(Span span)
		{
			this.EnusreNotTerminated();
			if (this._blockStack.Count == 0)
			{
				throw new InvalidOperationException(RazorResources.ParserContext_NoCurrentBlock);
			}
			this._blockStack.Peek().Children.Add(span);
			this.LastSpan = span;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Adds a new block builder at the end of the block builder stack and returns a disposable action that returns an end block.</summary>
		/// <returns>A disposable action that returns an end block.</returns>
		/// <param name="blockType">The type for the new block builder.</param>
		// Token: 0x060005F6 RID: 1526 RVA: 0x00016E10 File Offset: 0x00015010
		public IDisposable StartBlock(BlockType blockType)
		{
			this.EnusreNotTerminated();
			this._blockStack.Push(new BlockBuilder
			{
				Type = new BlockType?(blockType)
			});
			return new DisposableAction(new Action(this.EndBlock));
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Adds a new block builder at the end of the block builder stack and returns a disposable action that returns an end block.</summary>
		/// <returns>A disposable action that returns an end block.</returns>
		// Token: 0x060005F7 RID: 1527 RVA: 0x00016E52 File Offset: 0x00015052
		public IDisposable StartBlock()
		{
			this.EnusreNotTerminated();
			this._blockStack.Push(new BlockBuilder());
			return new DisposableAction(new Action(this.EndBlock));
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Creates an end block from the last item of the block builder stack. </summary>
		// Token: 0x060005F8 RID: 1528 RVA: 0x00016E7C File Offset: 0x0001507C
		public void EndBlock()
		{
			this.EnusreNotTerminated();
			if (this._blockStack.Count == 0)
			{
				throw new InvalidOperationException(RazorResources.EndBlock_Called_Without_Matching_StartBlock);
			}
			if (this._blockStack.Count > 1)
			{
				BlockBuilder blockBuilder = this._blockStack.Pop();
				this._blockStack.Peek().Children.Add(blockBuilder.Build());
				return;
			}
			this._terminated = true;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the specified block type exists in the block builder list.</summary>
		/// <returns>true if the specified block type exists in the block builder list; otherwise, false.</returns>
		/// <param name="type">The block type to check.</param>
		// Token: 0x060005F9 RID: 1529 RVA: 0x00016F1C File Offset: 0x0001511C
		public bool IsWithin(BlockType type)
		{
			return this._blockStack.Any<BlockBuilder>((BlockBuilder b) => b.Type == type);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Alternately switches the code parser or markup parser as the active parser.</summary>
		// Token: 0x060005FA RID: 1530 RVA: 0x00016F4D File Offset: 0x0001514D
		public void SwitchActiveParser()
		{
			this.EnusreNotTerminated();
			if (object.ReferenceEquals(this.ActiveParser, this.CodeParser))
			{
				this.ActiveParser = this.MarkupParser;
				return;
			}
			this.ActiveParser = this.CodeParser;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Occurs when parse encountered error.</summary>
		/// <param name="location">The source location.</param>
		/// <param name="message">The error message.</param>
		// Token: 0x060005FB RID: 1531 RVA: 0x00016F81 File Offset: 0x00015181
		public void OnError(SourceLocation location, string message)
		{
			this.EnusreNotTerminated();
			this.Errors.Add(new RazorError(message, location));
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Occurs when parse encountered an error.</summary>
		/// <param name="location">The source location.</param>
		/// <param name="message">The error message.</param>
		/// <param name="args">The other information about the source location.</param>
		// Token: 0x060005FC RID: 1532 RVA: 0x00016F9B File Offset: 0x0001519B
		public void OnError(SourceLocation location, string message, params object[] args)
		{
			this.EnusreNotTerminated();
			this.OnError(location, string.Format(CultureInfo.CurrentCulture, message, args));
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Parses the last span and returns the parse results that contain the newly built block.</summary>
		/// <returns>The parse results that contain the newly built block.</returns>
		// Token: 0x060005FD RID: 1533 RVA: 0x00016FB8 File Offset: 0x000151B8
		public ParserResults CompleteParse()
		{
			if (this._blockStack.Count == 0)
			{
				throw new InvalidOperationException(RazorResources.ParserContext_CannotCompleteTree_NoRootBlock);
			}
			if (this._blockStack.Count != 1)
			{
				throw new InvalidOperationException(RazorResources.ParserContext_CannotCompleteTree_OutstandingBlocks);
			}
			return new ParserResults(this._blockStack.Pop().Build(), this.Errors);
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x00017014 File Offset: 0x00015214
		[Conditional("DEBUG")]
		internal void CaptureOwnerTask()
		{
			if (Task.CurrentId != null)
			{
				this._ownerTaskId = Task.CurrentId;
			}
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0001703B File Offset: 0x0001523B
		[Conditional("DEBUG")]
		internal void AssertOnOwnerTask()
		{
			bool flag = this._ownerTaskId != null;
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00017049 File Offset: 0x00015249
		[Conditional("DEBUG")]
		internal void AssertCurrent(char expected)
		{
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0001704B File Offset: 0x0001524B
		private void EnusreNotTerminated()
		{
			if (this._terminated)
			{
				throw new InvalidOperationException(RazorResources.ParserContext_ParseComplete);
			}
		}

		// Token: 0x04000318 RID: 792
		private int? _ownerTaskId;

		// Token: 0x04000319 RID: 793
		private bool _terminated;

		// Token: 0x0400031A RID: 794
		private Stack<BlockBuilder> _blockStack = new Stack<BlockBuilder>();
	}
}
