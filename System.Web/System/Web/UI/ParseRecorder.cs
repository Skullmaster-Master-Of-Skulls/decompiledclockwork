using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web.Compilation;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Abstract base class for objects that need to be notified of parse events during page parsing.</summary>
	// Token: 0x020002E5 RID: 741
	public abstract class ParseRecorder
	{
		/// <summary>Gets a collection of parse recorder factories.</summary>
		/// <returns>The parse recorder factories. If the property is <see langword="null" />, an empty collection is created and returned.</returns>
		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x0600227E RID: 8830 RVA: 0x00070853 File Offset: 0x0006EA53
		public static IList<Func<ParseRecorder>> RecorderFactories
		{
			get
			{
				if (ParseRecorder._factories == null)
				{
					ParseRecorder._factories = new List<Func<ParseRecorder>>();
				}
				return ParseRecorder._factories;
			}
		}

		// Token: 0x0600227F RID: 8831 RVA: 0x0007086C File Offset: 0x0006EA6C
		internal static ParseRecorder CreateRecorders(TemplateParser parser)
		{
			List<ParseRecorder> list = new List<ParseRecorder>();
			if (ParseRecorder._factories != null)
			{
				using (List<Func<ParseRecorder>>.Enumerator enumerator = ParseRecorder._factories.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Func<ParseRecorder> func = enumerator.Current;
						ParseRecorder parseRecorder = func();
						if (parseRecorder != null)
						{
							list.Add(parseRecorder);
						}
					}
					goto IL_0061;
				}
			}
			if (!BinaryCompatibility.Current.TargetsAtLeastFramework472)
			{
				return ParseRecorder.Null;
			}
			IL_0061:
			if (BinaryCompatibility.Current.TargetsAtLeastFramework472)
			{
				list.Add(new WebObjectActivatorParseRecorder());
			}
			ParseRecorder.ParseRecorderList parseRecorderList = new ParseRecorder.ParseRecorderList(list);
			parseRecorderList.Initialize(parser);
			return parseRecorderList;
		}

		/// <summary>When implemented in a derived class, initializes the listener.</summary>
		/// <param name="parser">The template parser.</param>
		// Token: 0x06002280 RID: 8832 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void Initialize(TemplateParser parser)
		{
		}

		/// <summary>Called when the template parser encounters a web control start tag.</summary>
		/// <param name="builder">The control builder.</param>
		/// <param name="tag">The tag.</param>
		// Token: 0x06002281 RID: 8833 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void RecordBeginTag(ControlBuilder builder, Match tag)
		{
		}

		/// <summary>Called when the template parser encounters a web control end tag.</summary>
		/// <param name="builder">The control builder.</param>
		/// <param name="tag">The tag.</param>
		// Token: 0x06002282 RID: 8834 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void RecordEndTag(ControlBuilder builder, Match tag)
		{
		}

		/// <summary>Called when the template parser encounters a web control empty tag.</summary>
		/// <param name="builder">The control builder.</param>
		/// <param name="tag">The tag.</param>
		// Token: 0x06002283 RID: 8835 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void RecordEmptyTag(ControlBuilder builder, Match tag)
		{
		}

		/// <summary>Called when the template parser encounters a code block.</summary>
		/// <param name="builder">The control builder.</param>
		/// <param name="codeBlock">The code block.</param>
		// Token: 0x06002284 RID: 8836 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void RecordCodeBlock(ControlBuilder builder, Match codeBlock)
		{
		}

		/// <summary>Called when the template parser is finished parsing the file.</summary>
		/// <param name="root">The control builder root.</param>
		// Token: 0x06002285 RID: 8837 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void ParseComplete(ControlBuilder root)
		{
		}

		/// <summary>When implemented in a derived class, enables the parse recorder to access the generated CodeDom and insert and modify code.</summary>
		/// <param name="builder">The control builder.</param>
		/// <param name="codeCompileUnit">The code compile unit.</param>
		/// <param name="baseType">The code type declaration base type.</param>
		/// <param name="derivedType">The code type declaration derived type.</param>
		/// <param name="buildMethod">The build method.</param>
		/// <param name="dataBindingMethod">The data binding method.</param>
		// Token: 0x06002286 RID: 8838 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void ProcessGeneratedCode(ControlBuilder builder, CodeCompileUnit codeCompileUnit, CodeTypeDeclaration baseType, CodeTypeDeclaration derivedType, CodeMemberMethod buildMethod, CodeMemberMethod dataBindingMethod)
		{
		}

		// Token: 0x04001C41 RID: 7233
		internal static readonly ParseRecorder Null = new ParseRecorder.NullParseRecorder();

		// Token: 0x04001C42 RID: 7234
		private static List<Func<ParseRecorder>> _factories;

		// Token: 0x0200097F RID: 2431
		private sealed class NullParseRecorder : ParseRecorder
		{
		}

		// Token: 0x02000980 RID: 2432
		private sealed class ParseRecorderList : ParseRecorder
		{
			// Token: 0x06006A2C RID: 27180 RVA: 0x0017B242 File Offset: 0x00179442
			internal ParseRecorderList(IEnumerable<ParseRecorder> recorders)
			{
				this._recorders = recorders;
			}

			// Token: 0x06006A2D RID: 27181 RVA: 0x0017B254 File Offset: 0x00179454
			public override void Initialize(TemplateParser parser)
			{
				foreach (ParseRecorder parseRecorder in this._recorders)
				{
					parseRecorder.Initialize(parser);
				}
			}

			// Token: 0x06006A2E RID: 27182 RVA: 0x0017B2A4 File Offset: 0x001794A4
			public override void RecordBeginTag(ControlBuilder builder, Match tag)
			{
				foreach (ParseRecorder parseRecorder in this._recorders)
				{
					parseRecorder.RecordBeginTag(builder, tag);
				}
			}

			// Token: 0x06006A2F RID: 27183 RVA: 0x0017B2F4 File Offset: 0x001794F4
			public override void RecordEndTag(ControlBuilder builder, Match tag)
			{
				foreach (ParseRecorder parseRecorder in this._recorders)
				{
					parseRecorder.RecordEndTag(builder, tag);
				}
			}

			// Token: 0x06006A30 RID: 27184 RVA: 0x0017B344 File Offset: 0x00179544
			public override void RecordEmptyTag(ControlBuilder builder, Match tag)
			{
				foreach (ParseRecorder parseRecorder in this._recorders)
				{
					parseRecorder.RecordEmptyTag(builder, tag);
				}
			}

			// Token: 0x06006A31 RID: 27185 RVA: 0x0017B394 File Offset: 0x00179594
			public override void RecordCodeBlock(ControlBuilder builder, Match codeBlock)
			{
				foreach (ParseRecorder parseRecorder in this._recorders)
				{
					parseRecorder.RecordCodeBlock(builder, codeBlock);
				}
			}

			// Token: 0x06006A32 RID: 27186 RVA: 0x0017B3E4 File Offset: 0x001795E4
			public override void ParseComplete(ControlBuilder root)
			{
				foreach (ParseRecorder parseRecorder in this._recorders)
				{
					parseRecorder.ParseComplete(root);
				}
			}

			// Token: 0x06006A33 RID: 27187 RVA: 0x0017B434 File Offset: 0x00179634
			public override void ProcessGeneratedCode(ControlBuilder builder, CodeCompileUnit codeCompileUnit, CodeTypeDeclaration baseType, CodeTypeDeclaration derivedType, CodeMemberMethod buildMethod, CodeMemberMethod dataBindingMethod)
			{
				foreach (ParseRecorder parseRecorder in this._recorders)
				{
					parseRecorder.ProcessGeneratedCode(builder, codeCompileUnit, baseType, derivedType, buildMethod, dataBindingMethod);
				}
			}

			// Token: 0x040038B1 RID: 14513
			private readonly IEnumerable<ParseRecorder> _recorders;
		}
	}
}
