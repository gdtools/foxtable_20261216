using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000403 RID: 1027
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public partial class o\u3000\u3000\u30020\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3000 : Form
	{
		// Token: 0x06004255 RID: 16981 RVA: 0x001E8760 File Offset: 0x001E6960
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O_0_ooO.o0O_O_. != null)
				{
					this.O_0_ooO.o0O_O_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06004256 RID: 16982 RVA: 0x001E87A0 File Offset: 0x001E69A0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o.00_Ooo.(new RadioButton());
			this.O0._oo00O0oo.(new RadioButton());
			this.oO_O.O_o_o0O.(new RadioButton());
			this.oooO00O.O__.(new RadioButton());
			this.oO_O.O_o_o0O.(new C1CheckBox());
			this.oooO00O.O__.(new C1CheckBox());
			this.O__.o.(new GroupBox());
			this.Oo0__.Oo.(new RadioButton());
			this.ooO0ooo.__.(new GroupBox());
			this.O0._oo00O0oo.(new C1CheckBox());
			this.O__.o.(new C1Button());
			this.ooO0ooo.__.(new C1Button());
			this.Oo0oo00O.O.(new RadioButton());
			this.O0.o0.().SuspendLayout();
			this.o_.o__o0_o00.().SuspendLayout();
			base.SuspendLayout();
			this.Oo0__OO.oOO.().AutoSize = true;
			this.Oo0__OO.oOO.().Checked = true;
			this.Oo0__OO.oOO.().Location = new Point(18, 29);
			this.Oo0__OO.oOO.().Name = "rdoTextBox";
			this.Oo0__OO.oOO.().Size = new Size(113, 16);
			this.Oo0__OO.oOO.().TabIndex = 0;
			this.Oo0__OO.oOO.().TabStop = true;
			this.Oo0__OO.oOO.().Text = "TextBox(文本框)";
			this.Oo0__OO.oOO.().UseVisualStyleBackColor = true;
			this.O0_oo_0.oO__0_.().AutoSize = true;
			this.O0_oo_0.oO__0_.().Location = new Point(18, 75);
			this.O0_oo_0.oO__0_.().Name = "rdoDateTimePicker";
			this.O0_oo_0.oO__0_.().Size = new Size(209, 16);
			this.O0_oo_0.oO__0_.().TabIndex = 2;
			this.O0_oo_0.oO__0_.().Text = "DateTimePicker(日期时间输入框) ";
			this.O0_oo_0.oO__0_.().UseVisualStyleBackColor = true;
			this.o_.o__o0_o00.().AutoSize = true;
			this.o_.o__o0_o00.().Location = new Point(18, 98);
			this.o_.o__o0_o00.().Name = "rdoNumericComboBox";
			this.o_.o__o0_o00.().Size = new Size(185, 16);
			this.o_.o__o0_o00.().TabIndex = 3;
			this.o_.o__o0_o00.().Text = "NumericComboBox(数值组合框)";
			this.o_.o__o0_o00.().UseVisualStyleBackColor = true;
			this.O0oo0O0.__.().AutoSize = true;
			this.O0oo0O0.__.().Location = new Point(18, 144);
			this.O0oo0O0.__.().Name = "rdoCheckBox";
			this.O0oo0O0.__.().Size = new Size(119, 16);
			this.O0oo0O0.__.().TabIndex = 5;
			this.O0oo0O0.__.().Text = "CheckBox(检查框)";
			this.O0oo0O0.__.().UseVisualStyleBackColor = true;
			this.ooO0ooo.__.().AutoSize = true;
			this.ooO0ooo.__.().Checked = true;
			this.ooO0ooo.__.().CheckState = CheckState.Checked;
			this.ooO0ooo.__.().Location = new Point(15, 30);
			this.ooO0ooo.__.().Name = "WithLabel";
			this.ooO0ooo.__.().Size = new Size(96, 16);
			this.ooO0ooo.__.().TabIndex = 0;
			this.ooO0ooo.__.().Text = "同时插入标签";
			this.ooO0ooo.__.().UseVisualStyleBackColor = true;
			this.O__._.().AutoSize = true;
			this.O__._.().Checked = true;
			this.O__._.().CheckState = CheckState.Checked;
			this.O__._.().Location = new Point(15, 74);
			this.O__._.().Name = "WithColon";
			this.O__._.().Size = new Size(84, 16);
			this.O__._.().TabIndex = 2;
			this.O__._.().Text = "标签加冒号";
			this.O__._.().UseVisualStyleBackColor = true;
			this.O0.o0.().Controls.Add(this.ooO0ooo.__.());
			this.O0.o0.().Controls.Add(this.Oo.O0Oo__O_0.());
			this.O0.o0.().Controls.Add(this.Oo0__OO.oOO.());
			this.O0.o0.().Controls.Add(this.O0_oo_0.oO__0_.());
			this.O0.o0.().Controls.Add(this.o_.o__o0_o00.());
			this.O0.o0.().Controls.Add(this.O0oo0O0.__.());
			this.O0.o0.().Location = new Point(12, 19);
			this.O0.o0.().Name = "GroupBox1";
			this.O0.o0.().Size = new Size(243, 174);
			this.O0.o0.().TabIndex = 0;
			this.O0.o0.().TabStop = false;
			this.O0.o0.().Text = "选择控件类型";
			this.Oo.O0Oo__O_0.().AutoSize = true;
			this.Oo.O0Oo__O_0.().Location = new Point(18, 52);
			this.Oo.O0Oo__O_0.().Name = "rdoComboBox";
			this.Oo.O0Oo__O_0.().Size = new Size(119, 16);
			this.Oo.O0Oo__O_0.().TabIndex = 1;
			this.Oo.O0Oo__O_0.().TabStop = true;
			this.Oo.O0Oo__O_0.().Text = "ComboBox(组合框)";
			this.Oo.O0Oo__O_0.().UseVisualStyleBackColor = true;
			this.o_.o__o0_o00.().Controls.Add(this.O__.o.());
			this.o_.o__o0_o00.().Controls.Add(this.ooO0ooo.__.());
			this.o_.o__o0_o00.().Controls.Add(this.O__._.());
			this.o_.o__o0_o00.().Location = new Point(12, 212);
			this.o_.o__o0_o00.().Name = "GroupBox2";
			this.o_.o__o0_o00.().Size = new Size(243, 109);
			this.o_.o__o0_o00.().TabIndex = 1;
			this.o_.o__o0_o00.().TabStop = false;
			this.o_.o__o0_o00.().Text = "标签设置";
			this.O__.o.().AutoSize = true;
			this.O__.o.().Checked = true;
			this.O__.o.().CheckState = CheckState.Checked;
			this.O__.o.().Location = new Point(15, 52);
			this.O__.o.().Name = "WithCaption";
			this.O__.o.().Size = new Size(108, 16);
			this.O__.o.().TabIndex = 1;
			this.O__.o.().Text = "使用标题做标签";
			this.O__.o.().UseVisualStyleBackColor = true;
			this.O0.o0.().DialogResult = DialogResult.OK;
			this.O0.o0.().Location = new Point(280, 29);
			this.O0.o0.().Name = "Button1";
			this.O0.o0.().Size = new Size(75, 23);
			this.O0.o0.().TabIndex = 2;
			this.O0.o0.().Text = "确定";
			this.O0.o0.().UseVisualStyleBackColor = true;
			this.o_.o__o0_o00.().DialogResult = DialogResult.Cancel;
			this.o_.o__o0_o00.().Location = new Point(280, 58);
			this.o_.o__o0_o00.().Name = "Button2";
			this.o_.o__o0_o00.().Size = new Size(75, 23);
			this.o_.o__o0_o00.().TabIndex = 3;
			this.o_.o__o0_o00.().Text = "取消";
			this.o_.o__o0_o00.().UseVisualStyleBackColor = true;
			this.ooO0ooo.__.().AutoSize = true;
			this.ooO0ooo.__.().Location = new Point(18, 121);
			this.ooO0ooo.__.().Name = "rdoTimeSpanBox";
			this.ooO0ooo.__.().Size = new Size(167, 16);
			this.ooO0ooo.__.().TabIndex = 4;
			this.ooO0ooo.__.().Text = "TimeSapnBox(时段输入框) ";
			this.ooO0ooo.__.().UseVisualStyleBackColor = true;
			base.AcceptButton = this.O0.o0.();
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.CancelButton = this.o_.o__o0_o00.();
			base.ClientSize = new Size(376, 341);
			base.Controls.Add(this.o_.o__o0_o00.());
			base.Controls.Add(this.O0.o0.());
			base.Controls.Add(this.o_.o__o0_o00.());
			base.Controls.Add(this.O0.o0.());
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "oO.O..O.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "插入字段";
			this.O0.o0.().ResumeLayout(false);
			this.O0.o0.().PerformLayout();
			this.o_.o__o0_o00.().ResumeLayout(false);
			this.o_.o__o0_o00.().PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x06004257 RID: 16983 RVA: 0x001E9007 File Offset: 0x001E7207
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.O0_oo._0O_O0.;
		}

		// Token: 0x06004258 RID: 16984 RVA: 0x001E900F File Offset: 0x001E720F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.O0_oo._0O_O0. = A_0;
		}

		// Token: 0x06004259 RID: 16985 RVA: 0x001E9018 File Offset: 0x001E7218
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.OO0oO__0o.O_oO.;
		}

		// Token: 0x0600425A RID: 16986 RVA: 0x001E9020 File Offset: 0x001E7220
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.OO0oO__0o.O_oO. = A_0;
		}

		// Token: 0x0600425B RID: 16987 RVA: 0x001E9029 File Offset: 0x001E7229
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.Oo.O_Oo_.;
		}

		// Token: 0x0600425C RID: 16988 RVA: 0x001E9031 File Offset: 0x001E7231
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.Oo.O_Oo_. = A_0;
		}

		// Token: 0x0600425D RID: 16989 RVA: 0x001E903A File Offset: 0x001E723A
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.OOO._00_o_.;
		}

		// Token: 0x0600425E RID: 16990 RVA: 0x001E9042 File Offset: 0x001E7242
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.OOO._00_o_. = A_0;
		}

		// Token: 0x0600425F RID: 16991 RVA: 0x001E904B File Offset: 0x001E724B
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O_0_ooO.o0O_O_.;
		}

		// Token: 0x06004260 RID: 16992 RVA: 0x001E9053 File Offset: 0x001E7253
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O_0_ooO.o0O_O_. = A_0;
		}

		// Token: 0x06004261 RID: 16993 RVA: 0x001E905C File Offset: 0x001E725C
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O_oOO__o.0oO0.;
		}

		// Token: 0x06004262 RID: 16994 RVA: 0x001E9064 File Offset: 0x001E7264
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			EventHandler value = new EventHandler(this.oO_O.O_o_o0O.);
			C1CheckBox o_oOO__o.0oO0. = this.O_oOO__o.0oO0.;
			if (o_oOO__o.0oO0. != null)
			{
				o_oOO__o.0oO0..Click -= value;
			}
			this.O_oOO__o.0oO0. = A_0;
			o_oOO__o.0oO0. = this.O_oOO__o.0oO0.;
			if (o_oOO__o.0oO0. != null)
			{
				o_oOO__o.0oO0..Click += value;
			}
		}

		// Token: 0x06004263 RID: 16995 RVA: 0x001E90A7 File Offset: 0x001E72A7
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.O0_oo._0O_O0.;
		}

		// Token: 0x06004264 RID: 16996 RVA: 0x001E90AF File Offset: 0x001E72AF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.O0_oo._0O_O0. = A_0;
		}

		// Token: 0x06004265 RID: 16997 RVA: 0x001E90B8 File Offset: 0x001E72B8
		[CompilerGenerated]
		internal virtual GroupBox <<EMPTY_NAME>>()
		{
			return this.OO0oO__0o.O_oO.;
		}

		// Token: 0x06004266 RID: 16998 RVA: 0x001E90C0 File Offset: 0x001E72C0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(GroupBox A_0)
		{
			this.OO0oO__0o.O_oO. = A_0;
		}

		// Token: 0x06004267 RID: 16999 RVA: 0x001E90C9 File Offset: 0x001E72C9
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0_oo._0O_O0.;
		}

		// Token: 0x06004268 RID: 17000 RVA: 0x001E90D1 File Offset: 0x001E72D1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O0_oo._0O_O0. = A_0;
		}

		// Token: 0x06004269 RID: 17001 RVA: 0x001E90DA File Offset: 0x001E72DA
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO0oO__0o.O_oO.;
		}

		// Token: 0x0600426A RID: 17002 RVA: 0x001E90E2 File Offset: 0x001E72E2
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.OO0oO__0o.O_oO. = A_0;
		}

		// Token: 0x0600426B RID: 17003 RVA: 0x001E90EB File Offset: 0x001E72EB
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.O__.0oOO0.;
		}

		// Token: 0x0600426C RID: 17004 RVA: 0x001E90F3 File Offset: 0x001E72F3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.O__.0oOO0. = A_0;
		}

		// Token: 0x0600426D RID: 17005 RVA: 0x001E90FC File Offset: 0x001E72FC
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.Oo.O0_O.;
		}

		// Token: 0x0600426E RID: 17006 RVA: 0x001E9104 File Offset: 0x001E7304
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.Oo.O0_O. = A_0;
		}

		// Token: 0x0600426F RID: 17007 RVA: 0x001E910D File Offset: 0x001E730D
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.O.00_0OOo.;
		}

		// Token: 0x06004270 RID: 17008 RVA: 0x001E9115 File Offset: 0x001E7315
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.O.00_0OOo. = A_0;
		}

		// Token: 0x06004271 RID: 17009 RVA: 0x001E9120 File Offset: 0x001E7320
		public o\u3000\u3000\u30020\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3000(string A_0, object A_1)
		{
			base.FormClosed += this.o_.o__o0_o00.;
			this.O__.o.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			string[] array = A_0.Split(new char[]
			{
				'.'
			});
			DataCol dataCol = null;
			if (A_1 == null)
			{
				if (Operators.CompareString(array[array.Length - 2], "全局变量", true) == 0)
				{
					if (OO_00oOO.Vars.VariableTable.Columns.Contains(array[array.Length - 1]))
					{
						dataCol = new DataCol(OO_00oOO.Vars.VariableTable.Columns[array[array.Length - 1]]);
					}
				}
				else
				{
					dataCol = OO_00oOO.DataTables[array[array.Length - 2]].DataCols[array[array.Length - 1]];
				}
			}
			else
			{
				dataCol = (DataCol)A_1;
			}
			this.O_0_ooO.o0O_O_. = dataCol;
			this.O0_oo_0.oO__0_.().Enabled = dataCol.IsDate;
			this.o_.o__o0_o00.().Enabled = dataCol.IsNumeric;
			this.O0oo0O0.__.().Enabled = dataCol.IsBoolean;
			this.Oo0__OO.oOO.().Enabled = !dataCol.IsBoolean;
			this.Oo.O0Oo__O_0.().Enabled = dataCol.IsString;
			this.ooO0ooo.__.().Enabled = (dataCol.ExtendColumnType == ExtendColumnTypeEnum.时段);
			if (dataCol.IsBoolean)
			{
				this.O0oo0O0.__.().Checked = true;
			}
			else if (dataCol.IsDate)
			{
				this.O0_oo_0.oO__0_.().Checked = true;
			}
			else if (dataCol.ExtendColumnType == ExtendColumnTypeEnum.时段)
			{
				this.ooO0ooo.__.().Checked = true;
			}
			if (!o\u3000\u3000\u30020\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3000.O_oOO__o.0oO0.)
			{
				o\u3000\u3000\u30020\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3000.O_oOO__o.0oO0. = true;
				o\u3000\u3000\u30020\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3000.O_0_ooO.o0O_O_. = true;
			}
			this.O__._.().Checked = o\u3000\u3000\u30020\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3000.O_0_ooO.o0O_O_.;
			this.Text = this.Text + "-" + array[array.Length - 1];
		}

		// Token: 0x06004272 RID: 17010 RVA: 0x001E92EB File Offset: 0x001E74EB
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			o\u3000\u3000\u30020\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3000.O_0_ooO.o0O_O_. = this.O__._.().Checked;
		}

		// Token: 0x06004273 RID: 17011 RVA: 0x001E92FD File Offset: 0x001E74FD
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001B40 RID: 6976
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001B41 RID: 6977
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001B42 RID: 6978
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001B43 RID: 6979
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001B44 RID: 6980
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001B45 RID: 6981
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001B46 RID: 6982
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001B47 RID: 6983
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04001B48 RID: 6984
		[CompilerGenerated]
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04001B49 RID: 6985
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001B4A RID: 6986
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001B4B RID: 6987
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001B4C RID: 6988
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001B4D RID: 6989
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001B4E RID: 6990
		private static bool <<EMPTY_NAME>>;

		// Token: 0x04001B4F RID: 6991
		private static bool <<EMPTY_NAME>>;

		// Token: 0x04001B50 RID: 6992
		internal DataCol <<EMPTY_NAME>>;
	}
}
