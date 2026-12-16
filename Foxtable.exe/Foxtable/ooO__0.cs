using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using ActiproSoftware.Text;
using ActiproSoftware.Text.Implementation;
using ActiproSoftware.Text.Languages.DotNet.Implementation;
using ActiproSoftware.Text.Languages.VB.Implementation;
using ActiproSoftware.Text.Lexing;
using ActiproSoftware.Text.Tagging;
using ActiproSoftware.Text.Tagging.Implementation;
using ActiproSoftware.UI.WinForms.Controls.SyntaxEditor;
using ActiproSoftware.UI.WinForms.Controls.SyntaxEditor.Highlighting;
using ActiproSoftware.UI.WinForms.Controls.SyntaxEditor.Highlighting.Implementation;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000072 RID: 114
	internal class ooO__0 : VBTokenTagger
	{
		// Token: 0x0600041E RID: 1054 RVA: 0x00018D6C File Offset: 0x00016F6C
		[CompilerGenerated]
		private virtual IEditorView <<EMPTY_NAME>>()
		{
			return this.O._Oo0______0O.;
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00018D74 File Offset: 0x00016F74
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(IEditorView A_0)
		{
			this.O._Oo0______0O. = A_0;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00018D80 File Offset: 0x00016F80
		static ooO__0()
		{
			IHighlightingStyle style = new HighlightingStyle(null, new Color?(Color.LightGoldenrodYellow));
			AmbientHighlightingStyleRegistry.Instance.Register(ooO__0.O._Oo0______0O., style);
			style = new HighlightingStyle(new Color?(Color.MediumVioletRed), null);
			AmbientHighlightingStyleRegistry.Instance.Register(ooO__0.oO__O.__0_O., style);
			style = new HighlightingStyle(new Color?(Color.Blue), null);
			AmbientHighlightingStyleRegistry.Instance.Register(ooO__0.Oo._oOOO., style);
			style = new HighlightingStyle(new Color?(Color.RoyalBlue), null);
			AmbientHighlightingStyleRegistry.Instance.Register(ooO__0.o_.Oo., style);
			style = new HighlightingStyle(new Color?(Color.DarkCyan), null);
			AmbientHighlightingStyleRegistry.Instance.Register(ooO__0.O_0OOo.oo., style);
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00018F1A File Offset: 0x0001711A
		public ooO__0(ICodeDocument A_0) : base(A_0, new DotNetClassificationTypeProvider())
		{
			this.O._Oo0______0O. = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00018F38 File Offset: 0x00017138
		public ooO__0(IEditorView A_0) : base(A_0.SyntaxEditor.Document, new DotNetClassificationTypeProvider())
		{
			this.O._Oo0______0O. = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			this.OO0O0__O__.o_.(A_0);
			this.OO0O0__O__.o_.().SelectionChanged += this.OO0O0__O__.o_.;
			this.OO0O0__O__.o_.();
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00018F90 File Offset: 0x00017190
		private void <<EMPTY_NAME>>()
		{
			this.O._Oo0______0O..Clear();
			try
			{
				foreach (DataTable dataTable in OO_00oOO.DataTables)
				{
					this.O._Oo0______0O..Add(dataTable.Name);
					try
					{
						foreach (DataCol dataCol in dataTable.DataCols)
						{
							this.O._Oo0______0O..Add(dataCol.Name);
						}
					}
					finally
					{
						IEnumerator<DataCol> enumerator2;
						if (enumerator2 != null)
						{
							enumerator2.Dispose();
						}
					}
				}
			}
			finally
			{
				IEnumerator<DataTable> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0001903C File Offset: 0x0001723C
		internal void <<EMPTY_NAME>>()
		{
			if (this.OO0O0__O__.o_.() != null && this.OO0O0__O__.o_.().Selection != null)
			{
				string o._Oo0______0O. = this.O._Oo0______0O.;
				this.O._Oo0______0O. = string.Empty;
				this.O._Oo0______0O. = -100;
				ITextSnapshotReader reader = this.OO0O0__O__.o_.().GetReader();
				IToken token;
				if (reader.IsAtTokenStart)
				{
					token = reader.PeekToken();
					if (!VBTokenId.IsIdentifierClassificationType(token.Id))
					{
						reader.GoToCurrentWordStart();
					}
				}
				token = reader.ReadToken();
				if (VBTokenId.IsIdentifierClassificationType(token.Id))
				{
					this.O._Oo0______0O. = new TextSnapshotRange(this.OO0O0__O__.o_.().CurrentSnapshot, token.TextRange).Text;
					this.O._Oo0______0O. = token.Id;
				}
				if (Operators.CompareString(o._Oo0______0O., this.O._Oo0______0O., true) != 0)
				{
					this.OnTagsChanged(new TagsChangedEventArgs(new TextSnapshotRange(this.OO0O0__O__.o_.().SyntaxEditor.Document.CurrentSnapshot, this.OO0O0__O__.o_.().SyntaxEditor.Document.CurrentSnapshot.TextRange)));
				}
			}
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0001913D File Offset: 0x0001733D
		public override IEnumerable<TagSnapshotRange<ITokenTag>> GetTags(NormalizedTextSnapshotRangeCollection snapshotRanges, object parameter)
		{
			ooO__0.O0_ o0_ = new ooO__0.O0_(-2);
			o0_.O_OO___OO_0.o. = this;
			o0_.o_O0.o. = snapshotRanges;
			o0_.oO_.oOO_0o0O_. = parameter;
			return o0_;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0001915C File Offset: 0x0001735C
		private void <<EMPTY_NAME>>(object A_0, EditorViewSelectionEventArgs A_1)
		{
			if (A_1.CaretPosition.Line != A_1.PreviousCaretPosition.Line || Math.Abs(A_1.CaretPosition.Character - A_1.PreviousCaretPosition.Character) > 2)
			{
				object obj = this.OO0O0__O__.o_.();
				lock (obj)
				{
					if (this.OO0O0__O__.o_.().Properties.ContainsKey("CurrentChanged"))
					{
						this.OO0O0__O__.o_.().Properties.Remove("CurrentChanged");
					}
				}
				this.OO_._0Ooo_0O_0.();
				return;
			}
			object obj2 = this.OO0O0__O__.o_.();
			lock (obj2)
			{
				this.OO0O0__O__.o_.().Properties["CurrentChanged"] = this;
			}
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00019250 File Offset: 0x00017450
		protected override void OnClosed()
		{
			if (this.OO0O0__O__.o_.() != null)
			{
				this.OO0O0__O__.o_.().SelectionChanged -= this.OO0O0__O__.o_.;
				this.OO0O0__O__.o_.(null);
			}
			base.OnClosed();
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0001927E File Offset: 0x0001747E
		[CompilerGenerated]
		[CompilerGenerated]
		private IEnumerable<TagSnapshotRange<ITokenTag>> <<EMPTY_NAME>>(NormalizedTextSnapshotRangeCollection A_0, object A_1)
		{
			return base.GetTags(A_0, A_1);
		}

		// Token: 0x04000109 RID: 265
		[CompilerGenerated]
		private IEditorView <<EMPTY_NAME>>;

		// Token: 0x0400010A RID: 266
		private string <<EMPTY_NAME>>;

		// Token: 0x0400010B RID: 267
		private int <<EMPTY_NAME>>;

		// Token: 0x0400010C RID: 268
		private HashSet<string> <<EMPTY_NAME>>;

		// Token: 0x0400010D RID: 269
		private static IClassificationType <<EMPTY_NAME>> = new ClassificationType("CurrentIdentify", "当前标识");

		// Token: 0x0400010E RID: 270
		private static IClassificationType <<EMPTY_NAME>> = new ClassificationType("NameOfTableOrColumn", "表名与列名");

		// Token: 0x0400010F RID: 271
		private static IClassificationType <<EMPTY_NAME>> = new ClassificationType("CommonTypes", "常用类型");

		// Token: 0x04000110 RID: 272
		private static IClassificationType <<EMPTY_NAME>> = new ClassificationType("NumberOrDateTime", "数字与日期");

		// Token: 0x04000111 RID: 273
		private static IClassificationType <<EMPTY_NAME>> = new ClassificationType("StringsConnector", "字符链接符号");

		// Token: 0x04000112 RID: 274
		private static HashSet<string> <<EMPTY_NAME>> = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"Table",
			"Row",
			"Col",
			"Datatable",
			"DataCol",
			"DataRow"
		};

		// Token: 0x02000073 RID: 115
		[CompilerGenerated]
		private sealed class O0_ : IEnumerable<TagSnapshotRange<ITokenTag>>, IEnumerator<TagSnapshotRange<ITokenTag>>
		{
			// Token: 0x06000429 RID: 1065 RVA: 0x00019288 File Offset: 0x00017488
			public O0_(int A_0)
			{
				this.O_OO___OO_0.o. = A_0;
				this.oO_.oOO_0o0O_. = Environment.CurrentManagedThreadId;
			}

			// Token: 0x0600042A RID: 1066 RVA: 0x000192A4 File Offset: 0x000174A4
			void IDisposable.<<EMPTY_NAME>>()
			{
				int o_OO___OO_0.o. = this.O_OO___OO_0.o.;
				if (o_OO___OO_0.o. == 1 || o_OO___OO_0.o. - 3 <= 4)
				{
					this.O_OO___OO_0.o. = 2;
				}
				else
				{
					this.O_OO___OO_0.o. = -1;
				}
				this.O.00OO_oO_.();
			}

			// Token: 0x0600042B RID: 1067 RVA: 0x000192DC File Offset: 0x000174DC
			[CompilerGenerated]
			bool IEnumerator.<<EMPTY_NAME>>()
			{
				int num = this.O_OO___OO_0.o.;
				if (num != 0)
				{
					if (num - 1 > 6)
					{
						return false;
					}
				}
				else
				{
					num = (this.O_OO___OO_0.o. = -1);
				}
				try
				{
					switch (num)
					{
					case 1:
						num = (this.O_OO___OO_0.o. = -1);
						break;
					case 2:
						num = (this.O_OO___OO_0.o. = -1);
						return true;
					case 3:
						num = (this.O_OO___OO_0.o. = -1);
						goto IL_367;
					case 4:
						num = (this.O_OO___OO_0.o. = -1);
						goto IL_367;
					case 5:
						num = (this.O_OO___OO_0.o. = -1);
						goto IL_367;
					case 6:
						num = (this.O_OO___OO_0.o. = -1);
						goto IL_367;
					case 7:
						num = (this.O_OO___OO_0.o. = -1);
						goto IL_367;
					default:
						this.O_OO___OO_0.o. = this.O_OO___OO_0.o..OO0O0__O__.o_.(this.O_OO___OO_0.o., RuntimeHelpers.GetObjectValue(this.O_OO___OO_0.o.)).GetEnumerator();
						goto IL_367;
					}
					IL_120:
					if (this.o_O0.o..Tag.Token.Id == 11028 && this.O_OO___OO_0.o..O._Oo0______0O..Contains(this.o_O0.o..SnapshotRange.Text.Trim(new char[]
					{
						'"'
					})))
					{
						this.O.00OO_oO_. = new TagSnapshotRange<ITokenTag>(this.o_O0.o..SnapshotRange, new TokenClassificationTag(this.o_O0.o..Tag.Token, ooO__0.oO__O.__0_O.));
						num = (this.O_OO___OO_0.o. = 3);
						return true;
					}
					if (this.o_O0.o..Tag.Token.Id == 11033 && ooO__0.oO__O.__0_O..Contains(this.o_O0.o..SnapshotRange.Text.Trim(new char[]
					{
						'"'
					})))
					{
						this.O.00OO_oO_. = new TagSnapshotRange<ITokenTag>(this.o_O0.o..SnapshotRange, new TokenClassificationTag(this.o_O0.o..Tag.Token, ooO__0.Oo._oOOO.));
						num = (this.O_OO___OO_0.o. = 4);
						return true;
					}
					if (VBTokenId.IsNumberClassificationType(this.o_O0.o..Tag.Token.Id) || this.o_O0.o..Tag.Token.Id == 11030)
					{
						this.O.00OO_oO_. = new TagSnapshotRange<ITokenTag>(this.o_O0.o..SnapshotRange, new TokenClassificationTag(this.o_O0.o..Tag.Token, ooO__0.o_.Oo.));
						num = (this.O_OO___OO_0.o. = 5);
						return true;
					}
					if (this.o_O0.o..Tag.Token.Id == 11217)
					{
						this.O.00OO_oO_. = new TagSnapshotRange<ITokenTag>(this.o_O0.o..SnapshotRange, new TokenClassificationTag(this.o_O0.o..Tag.Token, ooO__0.O_0OOo.oo.));
						num = (this.O_OO___OO_0.o. = 6);
						return true;
					}
					this.O.00OO_oO_. = this.o_O0.o.;
					num = (this.O_OO___OO_0.o. = 7);
					return true;
					IL_367:
					if (this.O_OO___OO_0.o..MoveNext())
					{
						this.o_O0.o. = this.O_OO___OO_0.o..Current;
						if (this.o_O0.o..Tag.Token.Id == this.O_OO___OO_0.o..O._Oo0______0O. && Operators.CompareString(this.O_OO___OO_0.o..O._Oo0______0O., this.o_O0.o..SnapshotRange.Text, true) == 0)
						{
							this.O.00OO_oO_. = new TagSnapshotRange<ITokenTag>(this.o_O0.o..SnapshotRange, new TokenClassificationTag(this.o_O0.o..Tag.Token, ooO__0.O._Oo0______0O.));
							num = (this.O_OO___OO_0.o. = 1);
							return true;
						}
						goto IL_120;
					}
				}
				finally
				{
					if (num < 0 && this.O_OO___OO_0.o. != null)
					{
						this.O_OO___OO_0.o..Dispose();
					}
				}
				return false;
			}

			// Token: 0x0600042C RID: 1068 RVA: 0x0001969C File Offset: 0x0001789C
			IEnumerator<TagSnapshotRange<ITokenTag>> IEnumerable<TagSnapshotRange<ITokenTag>>.<<EMPTY_NAME>>()
			{
				ooO__0.O0_ o0_;
				if (this.O_OO___OO_0.o. == -2 && this.oO_.oOO_0o0O_. == Environment.CurrentManagedThreadId)
				{
					this.O_OO___OO_0.o. = 0;
					o0_ = this;
				}
				else
				{
					o0_ = new ooO__0.O0_(0);
					o0_.O_OO___OO_0.o. = this.O_OO___OO_0.o.;
				}
				o0_.O_OO___OO_0.o. = this.o_O0.o.;
				o0_.O_OO___OO_0.o. = this.oO_.oOO_0o0O_.;
				return o0_;
			}

			// Token: 0x0600042D RID: 1069 RVA: 0x000196F7 File Offset: 0x000178F7
			IEnumerator IEnumerable.<<EMPTY_NAME>>()
			{
				return this.O.00OO_oO_.();
			}

			// Token: 0x0600042E RID: 1070 RVA: 0x000196FF File Offset: 0x000178FF
			TagSnapshotRange<ITokenTag> IEnumerator<TagSnapshotRange<ITokenTag>>.<<EMPTY_NAME>>()
			{
				return this.O.00OO_oO_.;
			}

			// Token: 0x0600042F RID: 1071 RVA: 0x00019707 File Offset: 0x00017907
			void IEnumerator.<<EMPTY_NAME>>()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06000430 RID: 1072 RVA: 0x0001970E File Offset: 0x0001790E
			object IEnumerator.<<EMPTY_NAME>>()
			{
				return this.O.00OO_oO_.;
			}

			// Token: 0x04000113 RID: 275
			public int <<EMPTY_NAME>>;

			// Token: 0x04000114 RID: 276
			public TagSnapshotRange<ITokenTag> <<EMPTY_NAME>>;

			// Token: 0x04000115 RID: 277
			public int <<EMPTY_NAME>>;

			// Token: 0x04000116 RID: 278
			internal NormalizedTextSnapshotRangeCollection <<EMPTY_NAME>>;

			// Token: 0x04000117 RID: 279
			internal NormalizedTextSnapshotRangeCollection <<EMPTY_NAME>>;

			// Token: 0x04000118 RID: 280
			internal object <<EMPTY_NAME>>;

			// Token: 0x04000119 RID: 281
			internal object <<EMPTY_NAME>>;

			// Token: 0x0400011A RID: 282
			internal ooO__0 <<EMPTY_NAME>>;

			// Token: 0x0400011B RID: 283
			internal IEnumerator<TagSnapshotRange<ITokenTag>> <<EMPTY_NAME>>;

			// Token: 0x0400011C RID: 284
			internal TagSnapshotRange<ITokenTag> <<EMPTY_NAME>>;
		}
	}
}
