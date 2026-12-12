using System;
using System.Globalization;

namespace System.Data
{
	// Token: 0x020001B1 RID: 433
	internal sealed class ExprException
	{
		// Token: 0x060018C0 RID: 6336 RVA: 0x00256238 File Offset: 0x00255638
		private ExprException()
		{
		}

		// Token: 0x060018C1 RID: 6337 RVA: 0x00256258 File Offset: 0x00255658
		private static OverflowException _Overflow(string error)
		{
			OverflowException ex = new OverflowException(error);
			ExceptionBuilder.TraceExceptionAsReturnValue(ex);
			return ex;
		}

		// Token: 0x060018C2 RID: 6338 RVA: 0x00256278 File Offset: 0x00255678
		private static InvalidExpressionException _Expr(string error)
		{
			InvalidExpressionException ex = new InvalidExpressionException(error);
			ExceptionBuilder.TraceExceptionAsReturnValue(ex);
			return ex;
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x00256298 File Offset: 0x00255698
		private static SyntaxErrorException _Syntax(string error)
		{
			SyntaxErrorException ex = new SyntaxErrorException(error);
			ExceptionBuilder.TraceExceptionAsReturnValue(ex);
			return ex;
		}

		// Token: 0x060018C4 RID: 6340 RVA: 0x002562B8 File Offset: 0x002556B8
		private static EvaluateException _Eval(string error)
		{
			EvaluateException ex = new EvaluateException(error);
			ExceptionBuilder.TraceExceptionAsReturnValue(ex);
			return ex;
		}

		// Token: 0x060018C5 RID: 6341 RVA: 0x002562D8 File Offset: 0x002556D8
		private static EvaluateException _Eval(string error, Exception innerException)
		{
			EvaluateException ex = new EvaluateException(error);
			ExceptionBuilder.TraceExceptionAsReturnValue(ex);
			return ex;
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x002562F8 File Offset: 0x002556F8
		public static Exception InvokeArgument()
		{
			return ExceptionBuilder._Argument(Res.GetString("Expr_InvokeArgument"));
		}

		// Token: 0x060018C7 RID: 6343 RVA: 0x00256318 File Offset: 0x00255718
		public static Exception NYI(string moreinfo)
		{
			string @string = Res.GetString("Expr_NYI", new object[] { moreinfo });
			return ExprException._Expr(@string);
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x00256348 File Offset: 0x00255748
		public static Exception MissingOperand(OperatorInfo before)
		{
			return ExprException._Syntax(Res.GetString("Expr_MissingOperand", new object[] { Operators.ToString(before.op) }));
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x00256388 File Offset: 0x00255788
		public static Exception MissingOperator(string token)
		{
			return ExprException._Syntax(Res.GetString("Expr_MissingOperand", new object[] { token }));
		}

		// Token: 0x060018CA RID: 6346 RVA: 0x002563B8 File Offset: 0x002557B8
		public static Exception TypeMismatch(string expr)
		{
			return ExprException._Eval(Res.GetString("Expr_TypeMismatch", new object[] { expr }));
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x002563E8 File Offset: 0x002557E8
		public static Exception FunctionArgumentOutOfRange(string arg, string func)
		{
			return ExceptionBuilder._ArgumentOutOfRange(arg, Res.GetString("Expr_ArgumentOutofRange", new object[] { func }));
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x00256418 File Offset: 0x00255818
		public static Exception ExpressionTooComplex()
		{
			return ExprException._Eval(Res.GetString("Expr_ExpressionTooComplex"));
		}

		// Token: 0x060018CD RID: 6349 RVA: 0x00256438 File Offset: 0x00255838
		public static Exception UnboundName(string name)
		{
			return ExprException._Eval(Res.GetString("Expr_UnboundName", new object[] { name }));
		}

		// Token: 0x060018CE RID: 6350 RVA: 0x00256468 File Offset: 0x00255868
		public static Exception InvalidString(string str)
		{
			return ExprException._Syntax(Res.GetString("Expr_InvalidString", new object[] { str }));
		}

		// Token: 0x060018CF RID: 6351 RVA: 0x00256498 File Offset: 0x00255898
		public static Exception UndefinedFunction(string name)
		{
			return ExprException._Eval(Res.GetString("Expr_UndefinedFunction", new object[] { name }));
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x002564C8 File Offset: 0x002558C8
		public static Exception SyntaxError()
		{
			return ExprException._Syntax(Res.GetString("Expr_Syntax"));
		}

		// Token: 0x060018D1 RID: 6353 RVA: 0x002564E8 File Offset: 0x002558E8
		public static Exception FunctionArgumentCount(string name)
		{
			return ExprException._Eval(Res.GetString("Expr_FunctionArgumentCount", new object[] { name }));
		}

		// Token: 0x060018D2 RID: 6354 RVA: 0x00256518 File Offset: 0x00255918
		public static Exception MissingRightParen()
		{
			return ExprException._Syntax(Res.GetString("Expr_MissingRightParen"));
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x00256538 File Offset: 0x00255938
		public static Exception UnknownToken(string token, int position)
		{
			return ExprException._Syntax(Res.GetString("Expr_UnknownToken", new object[]
			{
				token,
				position.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x060018D4 RID: 6356 RVA: 0x00256578 File Offset: 0x00255978
		public static Exception UnknownToken(Tokens tokExpected, Tokens tokCurr, int position)
		{
			return ExprException._Syntax(Res.GetString("Expr_UnknownToken1", new object[]
			{
				tokExpected.ToString(),
				tokCurr.ToString(),
				position.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x060018D5 RID: 6357 RVA: 0x002565C8 File Offset: 0x002559C8
		public static Exception DatatypeConvertion(Type type1, Type type2)
		{
			return ExprException._Eval(Res.GetString("Expr_DatatypeConvertion", new object[]
			{
				type1.ToString(),
				type2.ToString()
			}));
		}

		// Token: 0x060018D6 RID: 6358 RVA: 0x00256608 File Offset: 0x00255A08
		public static Exception DatavalueConvertion(object value, Type type, Exception innerException)
		{
			return ExprException._Eval(Res.GetString("Expr_DatavalueConvertion", new object[]
			{
				value.ToString(),
				type.ToString()
			}), innerException);
		}

		// Token: 0x060018D7 RID: 6359 RVA: 0x00256648 File Offset: 0x00255A48
		public static Exception InvalidName(string name)
		{
			return ExprException._Syntax(Res.GetString("Expr_InvalidName", new object[] { name }));
		}

		// Token: 0x060018D8 RID: 6360 RVA: 0x00256678 File Offset: 0x00255A78
		public static Exception InvalidDate(string date)
		{
			return ExprException._Syntax(Res.GetString("Expr_InvalidDate", new object[] { date }));
		}

		// Token: 0x060018D9 RID: 6361 RVA: 0x002566A8 File Offset: 0x00255AA8
		public static Exception NonConstantArgument()
		{
			return ExprException._Eval(Res.GetString("Expr_NonConstantArgument"));
		}

		// Token: 0x060018DA RID: 6362 RVA: 0x002566C8 File Offset: 0x00255AC8
		public static Exception InvalidPattern(string pat)
		{
			return ExprException._Eval(Res.GetString("Expr_InvalidPattern", new object[] { pat }));
		}

		// Token: 0x060018DB RID: 6363 RVA: 0x002566F8 File Offset: 0x00255AF8
		public static Exception InWithoutParentheses()
		{
			return ExprException._Syntax(Res.GetString("Expr_InWithoutParentheses"));
		}

		// Token: 0x060018DC RID: 6364 RVA: 0x00256718 File Offset: 0x00255B18
		public static Exception InWithoutList()
		{
			return ExprException._Syntax(Res.GetString("Expr_InWithoutList"));
		}

		// Token: 0x060018DD RID: 6365 RVA: 0x00256738 File Offset: 0x00255B38
		public static Exception InvalidIsSyntax()
		{
			return ExprException._Syntax(Res.GetString("Expr_IsSyntax"));
		}

		// Token: 0x060018DE RID: 6366 RVA: 0x00256758 File Offset: 0x00255B58
		public static Exception Overflow(Type type)
		{
			return ExprException._Overflow(Res.GetString("Expr_Overflow", new object[] { type.Name }));
		}

		// Token: 0x060018DF RID: 6367 RVA: 0x00256788 File Offset: 0x00255B88
		public static Exception ArgumentType(string function, int arg, Type type)
		{
			return ExprException._Eval(Res.GetString("Expr_ArgumentType", new object[]
			{
				function,
				arg.ToString(CultureInfo.InvariantCulture),
				type.ToString()
			}));
		}

		// Token: 0x060018E0 RID: 6368 RVA: 0x002567C8 File Offset: 0x00255BC8
		public static Exception ArgumentTypeInteger(string function, int arg)
		{
			return ExprException._Eval(Res.GetString("Expr_ArgumentTypeInteger", new object[]
			{
				function,
				arg.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x060018E1 RID: 6369 RVA: 0x00256808 File Offset: 0x00255C08
		public static Exception TypeMismatchInBinop(int op, Type type1, Type type2)
		{
			return ExprException._Eval(Res.GetString("Expr_TypeMismatchInBinop", new object[]
			{
				Operators.ToString(op),
				type1.ToString(),
				type2.ToString()
			}));
		}

		// Token: 0x060018E2 RID: 6370 RVA: 0x00256848 File Offset: 0x00255C48
		public static Exception AmbiguousBinop(int op, Type type1, Type type2)
		{
			return ExprException._Eval(Res.GetString("Expr_AmbiguousBinop", new object[]
			{
				Operators.ToString(op),
				type1.ToString(),
				type2.ToString()
			}));
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x00256888 File Offset: 0x00255C88
		public static Exception UnsupportedOperator(int op)
		{
			return ExprException._Eval(Res.GetString("Expr_UnsupportedOperator", new object[] { Operators.ToString(op) }));
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x002568B8 File Offset: 0x00255CB8
		public static Exception InvalidNameBracketing(string name)
		{
			return ExprException._Syntax(Res.GetString("Expr_InvalidNameBracketing", new object[] { name }));
		}

		// Token: 0x060018E5 RID: 6373 RVA: 0x002568E8 File Offset: 0x00255CE8
		public static Exception MissingOperandBefore(string op)
		{
			return ExprException._Syntax(Res.GetString("Expr_MissingOperandBefore", new object[] { op }));
		}

		// Token: 0x060018E6 RID: 6374 RVA: 0x00256918 File Offset: 0x00255D18
		public static Exception TooManyRightParentheses()
		{
			return ExprException._Syntax(Res.GetString("Expr_TooManyRightParentheses"));
		}

		// Token: 0x060018E7 RID: 6375 RVA: 0x00256938 File Offset: 0x00255D38
		public static Exception UnresolvedRelation(string name, string expr)
		{
			return ExprException._Eval(Res.GetString("Expr_UnresolvedRelation", new object[] { name, expr }));
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x00256968 File Offset: 0x00255D68
		internal static EvaluateException BindFailure(string relationName)
		{
			return ExprException._Eval(Res.GetString("Expr_BindFailure", new object[] { relationName }));
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x00256998 File Offset: 0x00255D98
		public static Exception AggregateArgument()
		{
			return ExprException._Syntax(Res.GetString("Expr_AggregateArgument"));
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x002569B8 File Offset: 0x00255DB8
		public static Exception AggregateUnbound(string expr)
		{
			return ExprException._Eval(Res.GetString("Expr_AggregateUnbound", new object[] { expr }));
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x002569E8 File Offset: 0x00255DE8
		public static Exception EvalNoContext()
		{
			return ExprException._Eval(Res.GetString("Expr_EvalNoContext"));
		}

		// Token: 0x060018EC RID: 6380 RVA: 0x00256A08 File Offset: 0x00255E08
		public static Exception ExpressionUnbound(string expr)
		{
			return ExprException._Eval(Res.GetString("Expr_ExpressionUnbound", new object[] { expr }));
		}

		// Token: 0x060018ED RID: 6381 RVA: 0x00256A38 File Offset: 0x00255E38
		public static Exception ComputeNotAggregate(string expr)
		{
			return ExprException._Eval(Res.GetString("Expr_ComputeNotAggregate", new object[] { expr }));
		}

		// Token: 0x060018EE RID: 6382 RVA: 0x00256A68 File Offset: 0x00255E68
		public static Exception FilterConvertion(string expr)
		{
			return ExprException._Eval(Res.GetString("Expr_FilterConvertion", new object[] { expr }));
		}

		// Token: 0x060018EF RID: 6383 RVA: 0x00256A98 File Offset: 0x00255E98
		public static Exception LookupArgument()
		{
			return ExprException._Syntax(Res.GetString("Expr_LookupArgument"));
		}

		// Token: 0x060018F0 RID: 6384 RVA: 0x00256AB8 File Offset: 0x00255EB8
		public static Exception InvalidType(string typeName)
		{
			return ExprException._Eval(Res.GetString("Expr_InvalidType", new object[] { typeName }));
		}

		// Token: 0x060018F1 RID: 6385 RVA: 0x00256AE8 File Offset: 0x00255EE8
		public static Exception InvalidHoursArgument()
		{
			return ExprException._Eval(Res.GetString("Expr_InvalidHoursArgument"));
		}

		// Token: 0x060018F2 RID: 6386 RVA: 0x00256B08 File Offset: 0x00255F08
		public static Exception InvalidMinutesArgument()
		{
			return ExprException._Eval(Res.GetString("Expr_InvalidMinutesArgument"));
		}

		// Token: 0x060018F3 RID: 6387 RVA: 0x00256B28 File Offset: 0x00255F28
		public static Exception InvalidTimeZoneRange()
		{
			return ExprException._Eval(Res.GetString("Expr_InvalidTimeZoneRange"));
		}

		// Token: 0x060018F4 RID: 6388 RVA: 0x00256B48 File Offset: 0x00255F48
		public static Exception MismatchKindandTimeSpan()
		{
			return ExprException._Eval(Res.GetString("Expr_MismatchKindandTimeSpan"));
		}
	}
}
