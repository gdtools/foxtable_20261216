using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1FlexGrid.Util.BaseControls;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000367 RID: 871
	[DesignerGenerated]
	internal partial class O\u3000\u3002\u3002\u3000\u3000\u3000\u3002\u3000 : Form
	{
		// Token: 0x06003682 RID: 13954 RVA: 0x0017089C File Offset: 0x0016EA9C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oo.oO0OOOoo_0O. != null)
				{
					this.oo.oO0OOOoo_0O..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003683 RID: 13955 RVA: 0x001708DC File Offset: 0x0016EADC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(O\u3000\u3002\u3002\u3000\u3000\u3000\u3002\u3000));
			this.o0.O_oO0_o.(new C1Button());
			this.o.oO00OO_0OO.(new C1Button());
			this.O0.0o.(new GroupBox());
			this.O_oo.OoO0_.(new RadioButton());
			this.O0.0o.(new RadioButton());
			this.oO.OooO0O0.(new RadioButton());
			this.O_oo.OoO0_.(new Label());
			this.O0.0o.(new Label());
			this.O_.oO_o_.(new C1Button());
			this.o.oO00OO_0OO.(new C1FlexGrid());
			this.OO0_0O_.00Oo.().SuspendLayout();
			((ISupportInitialize)this.OO0_0O_.00Oo.()).BeginInit();
			base.SuspendLayout();
			this.oooo.00oO_oO0_.().Location = new Point(313, 344);
			this.oooo.00oO_oO0_.().Name = "cmdAccept";
			this.oooo.00oO_oO0_.().Size = new Size(75, 23);
			this.oooo.00oO_oO0_.().TabIndex = 3;
			this.oooo.00oO_oO0_.().Text = "确定";
			this.oooo.00oO_oO0_.().UseVisualStyleBackColor = true;
			this.OO0_O.o_0O___O.().Location = new Point(394, 344);
			this.OO0_O.o_0O___O.().Name = "cmdCancel";
			this.OO0_O.o_0O___O.().Size = new Size(75, 23);
			this.OO0_O.o_0O___O.().TabIndex = 4;
			this.OO0_O.o_0O___O.().Text = "取消";
			this.OO0_O.o_0O___O.().UseVisualStyleBackColor = true;
			this.OO0_0O_.00Oo.().Controls.Add(this.O_.oO_o_.());
			this.OO0_0O_.00Oo.().Controls.Add(this.OO0_0O_.00Oo.());
			this.OO0_0O_.00Oo.().Controls.Add(this.o0.O_oO0_o.());
			this.OO0_0O_.00Oo.().Location = new Point(13, 241);
			this.OO0_0O_.00Oo.().Name = "GroupBox2";
			this.OO0_0O_.00Oo.().Size = new Size(456, 48);
			this.OO0_0O_.00Oo.().TabIndex = 1;
			this.OO0_0O_.00Oo.().TabStop = false;
			this.OO0_0O_.00Oo.().Text = "合并类型";
			this.O_.oO_o_.().AutoSize = true;
			this.O_.oO_o_.().Location = new Point(113, 19);
			this.O_.oO_o_.().Name = "NotMerge";
			this.O_.oO_o_.().Size = new Size(59, 16);
			this.O_.oO_o_.().TabIndex = 2;
			this.O_.oO_o_.().TabStop = true;
			this.O_.oO_o_.().Text = "不合并";
			this.O_.oO_o_.().UseVisualStyleBackColor = true;
			this.OO0_0O_.00Oo.().AutoSize = true;
			this.OO0_0O_.00Oo.().Location = new Point(60, 19);
			this.OO0_0O_.00Oo.().Name = "Free";
			this.OO0_0O_.00Oo.().Size = new Size(47, 16);
			this.OO0_0O_.00Oo.().TabIndex = 1;
			this.OO0_0O_.00Oo.().TabStop = true;
			this.OO0_0O_.00Oo.().Text = "自由";
			this.OO0_0O_.00Oo.().UseVisualStyleBackColor = true;
			this.o0.O_oO0_o.().AutoSize = true;
			this.o0.O_oO0_o.().Checked = true;
			this.o0.O_oO0_o.().Location = new Point(7, 19);
			this.o0.O_oO0_o.().Name = "Standard";
			this.o0.O_oO0_o.().Size = new Size(47, 16);
			this.o0.O_oO0_o.().TabIndex = 0;
			this.o0.O_oO0_o.().TabStop = true;
			this.o0.O_oO0_o.().Text = "标准";
			this.o0.O_oO0_o.().UseVisualStyleBackColor = true;
			this.o.oO00OO_0OO.().AutoSize = true;
			this.o.oO00OO_0OO.().Location = new Point(13, 14);
			this.o.oO00OO_0OO.().Name = "Label1";
			this.o.oO00OO_0OO.().Size = new Size(71, 12);
			this.o.oO00OO_0OO.().TabIndex = 11;
			this.o.oO00OO_0OO.().Text = "选择合并列:";
			this.O_.oO_o_.().Location = new Point(13, 307);
			this.O_.oO_o_.().Name = "Label2";
			this.O_.oO_o_.().Size = new Size(486, 34);
			this.O_.oO_o_.().TabIndex = 1;
			this.O_.oO_o_.().Text = "提示:对于标准合并，合并列必须从第一列开始，而且是连续的，否则达不到合并效果";
			this.OO0_0O_.00Oo.().Location = new Point(13, 344);
			this.OO0_0O_.00Oo.().Name = "btnViewCode";
			this.OO0_0O_.00Oo.().Size = new Size(75, 23);
			this.OO0_0O_.00Oo.().TabIndex = 2;
			this.OO0_0O_.00Oo.().Text = "查看代码";
			this.OO0_0O_.00Oo.().UseVisualStyleBackColor = true;
			this.OO0_0O_.00Oo.().AllowSorting = AllowSortingEnum.None;
			this.OO0_0O_.00Oo.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
			this.OO0_0O_.00Oo.().ColumnInfo = "2,0,0,20,0,0,Columns:0{Width:362;Caption:\"名称\";}\t1{Width:30;Caption:\"排序\";Style:\"ComboList:\"\"升序|降序|不排序\"\";\";}\t";
			this.OO0_0O_.00Oo.().ExtendLastCol = true;
			this.OO0_0O_.00Oo.().FocusRect = FocusRectEnum.None;
			this.OO0_0O_.00Oo.().Location = new Point(13, 33);
			this.OO0_0O_.00Oo.().Name = "C1FlexGrid1";
			this.OO0_0O_.00Oo.().Rows.Count = 1;
			this.OO0_0O_.00Oo.().Rows.DefaultSize = 19;
			this.OO0_0O_.00Oo.().SelectionMode = SelectionModeEnum.Row;
			this.OO0_0O_.00Oo.().Size = new Size(456, 195);
			this.OO0_0O_.00Oo.().StyleInfo = componentResourceManager.GetString("C1FlexGrid1.StyleInfo");
			this.OO0_0O_.00Oo.().TabIndex = 0;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(482, 386);
			base.Controls.Add(this.OO0_0O_.00Oo.());
			base.Controls.Add(this.OO0_0O_.00Oo.());
			base.Controls.Add(this.O_.oO_o_.());
			base.Controls.Add(this.o.oO00OO_0OO.());
			base.Controls.Add(this.OO0_0O_.00Oo.());
			base.Controls.Add(this.OO0_O.o_0O___O.());
			base.Controls.Add(this.oooo.00oO_oO0_.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O00....O";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "设置合并模式";
			this.OO0_0O_.00Oo.().ResumeLayout(false);
			this.OO0_0O_.00Oo.().PerformLayout();
			((ISupportInitialize)this.OO0_0O_.00Oo.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06003684 RID: 13956 RVA: 0x00170F6E File Offset: 0x0016F16E
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0.0o.;
		}

		// Token: 0x06003685 RID: 13957 RVA: 0x00170F78 File Offset: 0x0016F178
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Oo0__oooo.__o0.);
			C1Button o0.0o. = this.O0.0o.;
			if (o0.0o. != null)
			{
				o0.0o..Click -= value;
			}
			this.O0.0o. = A_0;
			o0.0o. = this.O0.0o.;
			if (o0.0o. != null)
			{
				o0.0o..Click += value;
			}
		}

		// Token: 0x06003686 RID: 13958 RVA: 0x00170FBB File Offset: 0x0016F1BB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_oo.OoO0_.;
		}

		// Token: 0x06003687 RID: 13959 RVA: 0x00170FC4 File Offset: 0x0016F1C4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo.00oO_oO0_.);
			C1Button o_oo.OoO0_. = this.O_oo.OoO0_.;
			if (o_oo.OoO0_. != null)
			{
				o_oo.OoO0_..Click -= value;
			}
			this.O_oo.OoO0_. = A_0;
			o_oo.OoO0_. = this.O_oo.OoO0_.;
			if (o_oo.OoO0_. != null)
			{
				o_oo.OoO0_..Click += value;
			}
		}

		// Token: 0x06003688 RID: 13960 RVA: 0x00171007 File Offset: 0x0016F207
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.oo.oO0OOOoo_0O.;
		}

		// Token: 0x06003689 RID: 13961 RVA: 0x0017100F File Offset: 0x0016F20F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.oo.oO0OOOoo_0O. = A_0;
		}

		// Token: 0x0600368A RID: 13962 RVA: 0x00171018 File Offset: 0x0016F218
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.oo.oO0OOOoo_0O.;
		}

		// Token: 0x0600368B RID: 13963 RVA: 0x00171020 File Offset: 0x0016F220
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.oo.oO0OOOoo_0O. = A_0;
		}

		// Token: 0x0600368C RID: 13964 RVA: 0x00171029 File Offset: 0x0016F229
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.oOOo0.OO_O.;
		}

		// Token: 0x0600368D RID: 13965 RVA: 0x00171031 File Offset: 0x0016F231
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.oOOo0.OO_O. = A_0;
		}

		// Token: 0x0600368E RID: 13966 RVA: 0x0017103A File Offset: 0x0016F23A
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo.oO0OOOoo_0O.;
		}

		// Token: 0x0600368F RID: 13967 RVA: 0x00171042 File Offset: 0x0016F242
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo.oO0OOOoo_0O. = A_0;
		}

		// Token: 0x06003690 RID: 13968 RVA: 0x0017104B File Offset: 0x0016F24B
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.ooo.0O0_0O.;
		}

		// Token: 0x06003691 RID: 13969 RVA: 0x00171053 File Offset: 0x0016F253
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.ooo.0O0_0O. = A_0;
		}

		// Token: 0x06003692 RID: 13970 RVA: 0x0017105C File Offset: 0x0016F25C
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oOOo0.OO_O.;
		}

		// Token: 0x06003693 RID: 13971 RVA: 0x00171064 File Offset: 0x0016F264
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oOOo0.OO_O. = A_0;
		}

		// Token: 0x06003694 RID: 13972 RVA: 0x0017106D File Offset: 0x0016F26D
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO.OooO0O0.;
		}

		// Token: 0x06003695 RID: 13973 RVA: 0x00171078 File Offset: 0x0016F278
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.ooO0.0O.);
			C1Button c1Button = this.oO.OooO0O0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO.OooO0O0. = A_0;
			c1Button = this.oO.OooO0O0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003696 RID: 13974 RVA: 0x001710BB File Offset: 0x0016F2BB
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.O0.0o.;
		}

		// Token: 0x06003697 RID: 13975 RVA: 0x001710C4 File Offset: 0x0016F2C4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RangeEventHandler value = new RangeEventHandler(this.ooO0.0O.);
			C1FlexGrid o0.0o. = this.O0.0o.;
			if (o0.0o. != null)
			{
				o0.0o..AfterRowColChange -= value;
			}
			this.O0.0o. = A_0;
			o0.0o. = this.O0.0o.;
			if (o0.0o. != null)
			{
				o0.0o..AfterRowColChange += value;
			}
		}

		// Token: 0x06003698 RID: 13976 RVA: 0x00171108 File Offset: 0x0016F308
		public O\u3000\u3002\u3002\u3000\u3000\u3000\u3002\u3000(Table A_0)
		{
			base.Load += this.OO0_O.o_0O___O.;
			base.FormClosed += this.OO0_0O_.00Oo.;
			this.oo.oO0OOOoo_0O. = new List<string>();
			this.oo.oO0OOOoo_0O. = "";
			this.O_.oO_o_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.OO0_0O_.00Oo.().Styles.SelectedColumnHeader.Clear();
			this.ooO_O__oOo.o. = A_0;
		}

		// Token: 0x06003699 RID: 13977 RVA: 0x0017118C File Offset: 0x0016F38C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.ooO_O__oOo.o..ClearEditInfos();
			this.o.oO00OO_0OO.();
			this.ooO_O__oOo.o..MergeCols.Clear();
			try
			{
				foreach (string text in this.oo.oO0OOOoo_0O.)
				{
					this.ooO_O__oOo.o..Cols[text].AllowMerging = true;
					this.ooO_O__oOo.o..MergeCols.Add(text);
				}
			}
			finally
			{
				List<string>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			this.ooO_O__oOo.o..MergeSort = this.oo.oO0OOOoo_0O.;
			this.ooO_O__oOo.o..MergeMode = this.oo.oO0OOOoo_0O.;
			this.ooO_O__oOo.o..AllowMerge = true;
			base.Close();
		}

		// Token: 0x0600369A RID: 13978 RVA: 0x00171258 File Offset: 0x0016F458
		private void <<EMPTY_NAME>>()
		{
			int num;
			int num5;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (this.ooO_O__oOo.o. == null)
				{
					goto IL_1B3;
				}
				IL_14:
				num2 = 4;
				this.oo.oO0OOOoo_0O..Clear();
				IL_21:
				num2 = 5;
				this.oo.oO0OOOoo_0O. = "";
				IL_2E:
				num2 = 6;
				int num3 = this.OO0_0O_.00Oo.().Rows.Count - 1;
				for (int i = 1; i <= num3; i++)
				{
					IL_4C:
					num2 = 7;
					int row = i - this.ooO_O__oOo.o..foxGrid.Cols.Fixed + 1;
					IL_69:
					num2 = 8;
					string text = Conversions.ToString(this.OO0_0O_.00Oo.()[row, 0]);
					IL_7F:
					num2 = 9;
					if (this.OO0_0O_.00Oo.().GetCellCheck(row, 0) == CheckEnum.Checked)
					{
						IL_95:
						num2 = 10;
						this.oo.oO0OOOoo_0O..Add(text);
						IL_A5:
						num2 = 11;
						string left = Conversions.ToString(this.OO0_0O_.00Oo.()[row, 1]);
						IL_BC:
						num2 = 13;
						string text2;
						if (Operators.CompareString(left, "升序", true) == 0)
						{
							IL_CE:
							num2 = 14;
							text2 = text;
						}
						else
						{
							IL_D7:
							num2 = 16;
							if (Operators.CompareString(left, "降序", true) == 0)
							{
								IL_E9:
								num2 = 17;
								text2 = text + " DESC";
							}
							else
							{
								IL_FC:
								num2 = 19;
								text2 = "";
							}
						}
						IL_106:
						num2 = 20;
						if (Operators.CompareString(this.oo.oO0OOOoo_0O., "", true) > 0 & Operators.CompareString(text2, "", true) > 0)
						{
							IL_130:
							num2 = 21;
							this.oo.oO0OOOoo_0O. += ",";
						}
						IL_149:
						num2 = 22;
						this.oo.oO0OOOoo_0O. += text2;
					}
					IL_15F:
					num2 = 23;
				}
				IL_171:
				num2 = 24;
				if (!this.o0.O_oO0_o.().Checked)
				{
					goto IL_18D;
				}
				IL_181:
				num2 = 25;
				this.oo.oO0OOOoo_0O. = MergeModeEnum.Standard;
				goto IL_1B3;
				IL_18D:
				num2 = 27;
				if (!this.OO0_0O_.00Oo.().Checked)
				{
					goto IL_1A9;
				}
				IL_19D:
				num2 = 28;
				this.oo.oO0OOOoo_0O. = MergeModeEnum.Free;
				goto IL_1B3;
				IL_1A9:
				num2 = 30;
				this.oo.oO0OOOoo_0O. = MergeModeEnum.None;
				IL_1B3:
				goto IL_281;
				IL_1B8:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_242:
				goto IL_276;
				IL_244:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_254:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_244;
			}
			IL_276:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_281:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600369B RID: 13979 RVA: 0x0017150C File Offset: 0x0016F70C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num5;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				IL_10:
				num2 = 3;
				IEnumerator<Col> enumerator = this.ooO_O__oOo.o..Cols.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Col col = enumerator.Current;
					IL_2F:
					num2 = 4;
					dictionary.Add(col.Name, col.Caption);
					IL_46:
					num2 = 5;
				}
				IL_51:
				num2 = 6;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_5E:
				num2 = 7;
				this.OO0_0O_.00Oo.().Cols[0].DataMap = dictionary;
				IL_78:
				num2 = 8;
				this.OO0_0O_.00Oo.().Rows.Count = this.ooO_O__oOo.o..foxGrid.Cols.Count - this.ooO_O__oOo.o..foxGrid.Cols.Fixed + 1;
				IL_B7:
				num2 = 9;
				int @fixed = this.ooO_O__oOo.o..foxGrid.Cols.Fixed;
				int num3 = this.ooO_O__oOo.o..foxGrid.Cols.Count - 1;
				for (int i = @fixed; i <= num3; i++)
				{
					IL_EF:
					num2 = 10;
					string name = this.ooO_O__oOo.o..foxGrid.Cols[i].Name;
					IL_10F:
					num2 = 11;
					int row = i - this.ooO_O__oOo.o..foxGrid.Cols.Fixed + 1;
					IL_12E:
					num2 = 12;
					this.OO0_0O_.00Oo.()[row, 0] = name;
					IL_140:
					num2 = 13;
					if (this.ooO_O__oOo.o..OoOoo.0O_O..ContainsKey(this.ooO_O__oOo.o..foxGrid.Cols[i].Name.ToLower()) && this.ooO_O__oOo.o..OoOoo.0O_O.[this.ooO_O__oOo.o..foxGrid.Cols[i].Name.ToLower()] == ListSortDirection.Descending)
					{
						IL_1AA:
						num2 = 14;
						this.OO0_0O_.00Oo.()[row, 1] = "降序";
					}
					else
					{
						IL_1C2:
						num2 = 16;
						this.OO0_0O_.00Oo.()[row, 1] = "升序";
					}
					IL_1D8:
					num2 = 17;
					if (this.ooO_O__oOo.o..foxGrid.Cols[i].AllowMerging)
					{
						IL_1F9:
						num2 = 18;
						this.OO0_0O_.00Oo.().SetCellCheck(i - this.ooO_O__oOo.o..foxGrid.Cols.Fixed + 1, 0, CheckEnum.Checked);
					}
					else
					{
						IL_225:
						num2 = 20;
						this.OO0_0O_.00Oo.().SetCellCheck(i - this.ooO_O__oOo.o..foxGrid.Cols.Fixed + 1, 0, CheckEnum.Unchecked);
					}
					IL_24F:
					num2 = 21;
				}
				IL_261:
				num2 = 22;
				if (this.ooO_O__oOo.o..MergeMode != MergeModeEnum.Free)
				{
					goto IL_281;
				}
				IL_272:
				num2 = 23;
				this.OO0_0O_.00Oo.().Checked = true;
				IL_281:
				num2 = 24;
				this.OO0_0O_.00Oo.().Styles.Normal.Border.Width = 0;
				IL_29F:
				num2 = 25;
				this.OO0_0O_.00Oo.().Visible = (OO_00oOO.User.Type == UserTypeEnum.Developer);
				IL_2BA:
				goto IL_374;
				IL_2BF:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_335:
				goto IL_369;
				IL_337:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_347:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_337;
			}
			IL_369:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_374:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600369C RID: 13980 RVA: 0x001718B4 File Offset: 0x0016FAB4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Close();
		}

		// Token: 0x0600369D RID: 13981 RVA: 0x001718BC File Offset: 0x0016FABC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				StringBuilder stringBuilder = new StringBuilder();
				IL_0F:
				num2 = 3;
				string str = "Tables(\"" + this.ooO_O__oOo.o..Name + "\")";
				IL_2D:
				num2 = 4;
				this.o.oO00OO_0OO.();
				IL_35:
				num2 = 5;
				stringBuilder.Append("With " + str);
				IL_4A:
				num2 = 6;
				stringBuilder.Append("\r\n");
				IL_58:
				num2 = 7;
				stringBuilder.Append("    .MergeMode = MergeModeEnum." + Enum.GetName(this.oo.oO0OOOoo_0O..GetType(), this.oo.oO0OOOoo_0O.));
				IL_8B:
				num2 = 8;
				stringBuilder.Append("\r\n");
				IL_99:
				num2 = 9;
				stringBuilder.Append("    .MergeCols.Clear()");
				IL_A8:
				num2 = 10;
				stringBuilder.Append("\r\n");
				IL_B7:
				num2 = 11;
				List<string>.Enumerator enumerator = this.oo.oO0OOOoo_0O..GetEnumerator();
				while (enumerator.MoveNext())
				{
					string str2 = enumerator.Current;
					IL_D2:
					num2 = 12;
					stringBuilder.Append("    .MergeCols.Add(\"" + str2 + "\")");
					IL_ED:
					num2 = 13;
					stringBuilder.Append("\r\n");
					IL_FC:
					num2 = 14;
				}
				IL_108:
				num2 = 15;
				((IDisposable)enumerator).Dispose();
				IL_118:
				num2 = 16;
				stringBuilder.Append("    .MergeSort = \"" + this.oo.oO0OOOoo_0O. + "\"");
				IL_137:
				num2 = 17;
				stringBuilder.Append("\r\n");
				IL_146:
				num2 = 18;
				stringBuilder.Append("    .AllowMerge = True");
				IL_155:
				num2 = 19;
				stringBuilder.Append("\r\n");
				IL_164:
				num2 = 20;
				stringBuilder.Append("End With");
				IL_173:
				num2 = 21;
				o\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002 o_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u = new o\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002();
				IL_17D:
				num2 = 22;
				o_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u.O.0oo0O_.().Text = stringBuilder.ToString();
				IL_192:
				num2 = 23;
				o_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u.O.0oo0O_.().SelectionStart = 0;
				IL_1A2:
				num2 = 24;
				o_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u.ShowDialog();
				IL_1AD:
				goto IL_263;
				IL_1B2:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_224:
				goto IL_258;
				IL_226:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_236:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_226;
			}
			IL_258:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_263:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600369E RID: 13982 RVA: 0x00171B50 File Offset: 0x0016FD50
		private void <<EMPTY_NAME>>(object A_0, RangeEventArgs A_1)
		{
			this.OO0_0O_.00Oo.().Col = 1;
		}

		// Token: 0x0600369F RID: 13983 RVA: 0x00171B5E File Offset: 0x0016FD5E
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x04001674 RID: 5748
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001675 RID: 5749
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001676 RID: 5750
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001677 RID: 5751
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04001678 RID: 5752
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001679 RID: 5753
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x0400167A RID: 5754
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400167B RID: 5755
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x0400167C RID: 5756
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400167D RID: 5757
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400167E RID: 5758
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x0400167F RID: 5759
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001680 RID: 5760
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04001681 RID: 5761
		private string <<EMPTY_NAME>>;

		// Token: 0x04001682 RID: 5762
		private MergeModeEnum <<EMPTY_NAME>>;
	}
}
