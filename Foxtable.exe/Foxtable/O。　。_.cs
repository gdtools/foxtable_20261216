using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000376 RID: 886
	[DesignerGenerated]
	internal partial class O\u3002\u3000\u3002_\u3000 : Form
	{
		// Token: 0x060038D3 RID: 14547 RVA: 0x00194B04 File Offset: 0x00192D04
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oo00o__.0_0. != null)
				{
					this.oo00o__.0_0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060038D4 RID: 14548 RVA: 0x00194B44 File Offset: 0x00192D44
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O_O_o.o0O_o_O.(new CheckedListBox());
			this.oo.___0o0oO_o.(new C1Button());
			this.Oo0.OOo0o0o.(new C1Button());
			this.O_O_o.o0O_o_O.(new C1Button());
			this.oO_o0.0o_.(new C1Button());
			base.SuspendLayout();
			this.O_O_o.o0O_o_O.().CheckOnClick = true;
			this.O_O_o.o0O_o_O.().FormattingEnabled = true;
			this.O_O_o.o0O_o_O.().Location = new Point(12, 12);
			this.O_O_o.o0O_o_O.().Name = "CList";
			this.O_O_o.o0O_o_O.().Size = new Size(265, 324);
			this.O_O_o.o0O_o_O.().TabIndex = 0;
			this.Ooo.oOO_o.().DialogResult = DialogResult.OK;
			this.Ooo.oOO_o.().Location = new Point(292, 12);
			this.Ooo.oOO_o.().Name = "Button1";
			this.Ooo.oOO_o.().Size = new Size(75, 23);
			this.Ooo.oOO_o.().TabIndex = 1;
			this.Ooo.oOO_o.().Text = "确定";
			this.Ooo.oOO_o.().UseVisualStyleBackColor = true;
			this.O_O_o.o0O_o_O.().DialogResult = DialogResult.Cancel;
			this.O_O_o.o0O_o_O.().Location = new Point(292, 42);
			this.O_O_o.o0O_o_O.().Name = "Button2";
			this.O_O_o.o0O_o_O.().Size = new Size(75, 23);
			this.O_O_o.o0O_o_O.().TabIndex = 2;
			this.O_O_o.o0O_o_O.().Text = "取消";
			this.O_O_o.o0O_o_O.().UseVisualStyleBackColor = true;
			this.oO_o0.0o_.().Location = new Point(292, 281);
			this.oO_o0.0o_.().Name = "Button3";
			this.oO_o0.0o_.().Size = new Size(75, 23);
			this.oO_o0.0o_.().TabIndex = 3;
			this.oO_o0.0o_.().Text = "全选";
			this.oO_o0.0o_.().UseVisualStyleBackColor = true;
			this.oo.___0o0oO_o.().Location = new Point(292, 313);
			this.oo.___0o0oO_o.().Name = "Button4";
			this.oo.___0o0oO_o.().Size = new Size(75, 23);
			this.oo.___0o0oO_o.().TabIndex = 4;
			this.oo.___0o0oO_o.().Text = "清除";
			this.oo.___0o0oO_o.().UseVisualStyleBackColor = true;
			base.AcceptButton = this.Ooo.oOO_o.();
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.CancelButton = this.O_O_o.o0O_o_O.();
			base.ClientSize = new Size(380, 350);
			base.Controls.Add(this.oo.___0o0oO_o.());
			base.Controls.Add(this.oO_o0.0o_.());
			base.Controls.Add(this.O_O_o.o0O_o_O.());
			base.Controls.Add(this.Ooo.oOO_o.());
			base.Controls.Add(this.O_O_o.o0O_o_O.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O...o000";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "选择统计列";
			base.ResumeLayout(false);
		}

		// Token: 0x060038D5 RID: 14549 RVA: 0x00194E78 File Offset: 0x00193078
		[CompilerGenerated]
		internal virtual CheckedListBox <<EMPTY_NAME>>()
		{
			return this.oo00o__.0_0.;
		}

		// Token: 0x060038D6 RID: 14550 RVA: 0x00194E80 File Offset: 0x00193080
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(CheckedListBox A_0)
		{
			ListControlConvertEventHandler value = new ListControlConvertEventHandler(this.o0.Oo0O_o.);
			CheckedListBox checkedListBox = this.oo00o__.0_0.;
			if (checkedListBox != null)
			{
				checkedListBox.Format -= value;
			}
			this.oo00o__.0_0. = A_0;
			checkedListBox = this.oo00o__.0_0.;
			if (checkedListBox != null)
			{
				checkedListBox.Format += value;
			}
		}

		// Token: 0x060038D7 RID: 14551 RVA: 0x00194EC3 File Offset: 0x001930C3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo00o__.0_0.;
		}

		// Token: 0x060038D8 RID: 14552 RVA: 0x00194ECC File Offset: 0x001930CC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_O00O.____0.);
			C1Button c1Button = this.oo00o__.0_0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo00o__.0_0. = A_0;
			c1Button = this.oo00o__.0_0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060038D9 RID: 14553 RVA: 0x00194F0F File Offset: 0x0019310F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.__o0_O_OO0_.;
		}

		// Token: 0x060038DA RID: 14554 RVA: 0x00194F17 File Offset: 0x00193117
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O.__o0_O_OO0_. = A_0;
		}

		// Token: 0x060038DB RID: 14555 RVA: 0x00194F20 File Offset: 0x00193120
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o___.0o_oO_o_.;
		}

		// Token: 0x060038DC RID: 14556 RVA: 0x00194F28 File Offset: 0x00193128
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o000oO.ooo0_o.);
			C1Button c1Button = this.o___.0o_oO_o_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o___.0o_oO_o_. = A_0;
			c1Button = this.o___.0o_oO_o_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060038DD RID: 14557 RVA: 0x00194F6B File Offset: 0x0019316B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o00O__00OOO0.0.;
		}

		// Token: 0x060038DE RID: 14558 RVA: 0x00194F74 File Offset: 0x00193174
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0.Oo0O_o.);
			C1Button c1Button = this.o00O__00OOO0.0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o00O__00OOO0.0. = A_0;
			c1Button = this.o00O__00OOO0.0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060038DF RID: 14559 RVA: 0x00194FB8 File Offset: 0x001931B8
		public O\u3002\u3000\u3002_\u3000(Table A_0, string A_1, AggregateEnum A_2)
		{
			base.Activated += this.Oo0_O.o0OOOOO_.;
			base.Load += this.Ooo.oOO_o.;
			base.FormClosed += this.o0.Oo0O_o.;
			this.O_O_o.o0O_o_O.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.oo00o__.0_0. = A_0;
			this.oo00o__.0_0. = A_1;
			this.oo00o__.0_0. = A_2;
		}

		// Token: 0x060038E0 RID: 14560 RVA: 0x00195031 File Offset: 0x00193231
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo00o__.0_0. == 0)
			{
				this.oo00o__.0_0. = 1;
				this.oo00o__.0_0..ooOoo.0O.();
			}
		}

		// Token: 0x060038E1 RID: 14561 RVA: 0x00195050 File Offset: 0x00193250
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
				string[] collection = new string[0];
				IL_10:
				num2 = 3;
				if (Operators.CompareString(this.oo00o__.0_0., "", true) <= 0)
				{
					goto IL_3F;
				}
				IL_26:
				num2 = 4;
				collection = this.oo00o__.0_0..Split(new char[]
				{
					','
				});
				IL_3F:
				num2 = 5;
				List<string> list = new List<string>();
				IL_48:
				num2 = 6;
				list.AddRange(collection);
				IL_52:
				num2 = 7;
				int @fixed = this.oo00o__.0_0..foxGrid.Cols.Fixed;
				int num3 = this.oo00o__.0_0..foxGrid.Cols.Count - 1;
				int i = @fixed;
				while (i <= num3)
				{
					IL_89:
					num2 = 8;
					if (this.oo00o__.0_0..foxGrid.Cols[i].DataType == typeof(string))
					{
						IL_B3:
						num2 = 9;
						if (this.oo00o__.0_0. == AggregateEnum.Count)
						{
							goto IL_155;
						}
					}
					else
					{
						IL_C7:
						num2 = 12;
						if (this.oo00o__.0_0..foxGrid.Cols[i].DataType == typeof(bool))
						{
							IL_F2:
							num2 = 13;
							if (this.oo00o__.0_0. == AggregateEnum.Count || this.oo00o__.0_0. == AggregateEnum.Sum)
							{
								goto IL_155;
							}
						}
						else
						{
							IL_10C:
							num2 = 16;
							if (this.oo00o__.0_0..foxGrid.Cols[i].DataType != typeof(DateTime))
							{
								goto IL_155;
							}
							IL_137:
							num2 = 17;
							if (this.oo00o__.0_0. == AggregateEnum.Count || this.oo00o__.0_0. == AggregateEnum.Max || this.oo00o__.0_0. == AggregateEnum.Min)
							{
								goto IL_155;
							}
						}
					}
					IL_1CE:
					num2 = 22;
					i++;
					continue;
					IL_155:
					num2 = 19;
					this.O_O_o.o0O_o_O.().Items.Add(this.oo00o__.0_0..foxGrid.Cols[i].Name);
					IL_185:
					num2 = 20;
					if (list.Contains(this.oo00o__.0_0..foxGrid.Cols[i].Name))
					{
						IL_1AD:
						num2 = 21;
						this.O_O_o.o0O_o_O.().SetItemChecked(this.O_O_o.o0O_o_O.().Items.Count - 1, true);
						goto IL_1CE;
					}
					goto IL_1CE;
				}
				IL_1E0:
				goto IL_28E;
				IL_1E5:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_24F:
				goto IL_283;
				IL_251:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_261:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_251;
			}
			IL_283:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_28E:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060038E2 RID: 14562 RVA: 0x00195310 File Offset: 0x00193510
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo00o__.0_0. = "";
			int num = this.O_O_o.o0O_o_O.().Items.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				if (this.O_O_o.o0O_o_O.().GetItemChecked(i))
				{
					if (Operators.CompareString(this.oo00o__.0_0., "", true) > 0)
					{
						this.oo00o__.0_0. += ",";
					}
					this.oo00o__.0_0. += this.O_O_o.o0O_o_O.().Items[i].ToString();
				}
			}
		}

		// Token: 0x060038E3 RID: 14563 RVA: 0x001953A8 File Offset: 0x001935A8
		private void <<EMPTY_NAME>>(object A_0, ListControlConvertEventArgs A_1)
		{
			if (this.oo00o__.0_0..Cols.Contains(A_1.Value.ToString()))
			{
				A_1.Value = this.oo00o__.0_0..Cols[A_1.Value.ToString()].Caption;
			}
		}

		// Token: 0x060038E4 RID: 14564 RVA: 0x001953F8 File Offset: 0x001935F8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num = this.O_O_o.o0O_o_O.().Items.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				this.O_O_o.o0O_o_O.().SetItemChecked(i, true);
			}
		}

		// Token: 0x060038E5 RID: 14565 RVA: 0x00195434 File Offset: 0x00193634
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num = this.O_O_o.o0O_o_O.().Items.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				this.O_O_o.o0O_o_O.().SetItemChecked(i, false);
			}
		}

		// Token: 0x060038E6 RID: 14566 RVA: 0x0019546D File Offset: 0x0019366D
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001743 RID: 5955
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001744 RID: 5956
		[CompilerGenerated]
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x04001745 RID: 5957
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001746 RID: 5958
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001747 RID: 5959
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001748 RID: 5960
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001749 RID: 5961
		internal string <<EMPTY_NAME>>;

		// Token: 0x0400174A RID: 5962
		private AggregateEnum <<EMPTY_NAME>>;

		// Token: 0x0400174B RID: 5963
		private Table <<EMPTY_NAME>>;

		// Token: 0x0400174C RID: 5964
		private int <<EMPTY_NAME>>;
	}
}
