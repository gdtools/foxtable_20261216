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
	// Token: 0x02000366 RID: 870
	[DesignerGenerated]
	internal partial class O\u3002\u3000\u3002_\u3000 : Form
	{
		// Token: 0x0600366E RID: 13934 RVA: 0x0016FF20 File Offset: 0x0016E120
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

		// Token: 0x0600366F RID: 13935 RVA: 0x0016FF60 File Offset: 0x0016E160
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

		// Token: 0x06003670 RID: 13936 RVA: 0x00170294 File Offset: 0x0016E494
		[CompilerGenerated]
		internal virtual CheckedListBox <<EMPTY_NAME>>()
		{
			return this.oo00o__.0_0.;
		}

		// Token: 0x06003671 RID: 13937 RVA: 0x0017029C File Offset: 0x0016E49C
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

		// Token: 0x06003672 RID: 13938 RVA: 0x001702DF File Offset: 0x0016E4DF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo00o__.0_0.;
		}

		// Token: 0x06003673 RID: 13939 RVA: 0x001702E8 File Offset: 0x0016E4E8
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

		// Token: 0x06003674 RID: 13940 RVA: 0x0017032B File Offset: 0x0016E52B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.__o0_O_OO0_.;
		}

		// Token: 0x06003675 RID: 13941 RVA: 0x00170333 File Offset: 0x0016E533
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O.__o0_O_OO0_. = A_0;
		}

		// Token: 0x06003676 RID: 13942 RVA: 0x0017033C File Offset: 0x0016E53C
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o___.0o_oO_o_.;
		}

		// Token: 0x06003677 RID: 13943 RVA: 0x00170344 File Offset: 0x0016E544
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

		// Token: 0x06003678 RID: 13944 RVA: 0x00170387 File Offset: 0x0016E587
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o00O__00OOO0.0.;
		}

		// Token: 0x06003679 RID: 13945 RVA: 0x00170390 File Offset: 0x0016E590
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

		// Token: 0x0600367A RID: 13946 RVA: 0x001703D4 File Offset: 0x0016E5D4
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

		// Token: 0x0600367B RID: 13947 RVA: 0x0017044D File Offset: 0x0016E64D
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.a == 0)
			{
				this.a = 1;
				this.oo00o__.0_0..ooOoo.0O.();
			}
		}

		// Token: 0x0600367C RID: 13948 RVA: 0x0017046C File Offset: 0x0016E66C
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

		// Token: 0x0600367D RID: 13949 RVA: 0x0017072C File Offset: 0x0016E92C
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

		// Token: 0x0600367E RID: 13950 RVA: 0x001707C4 File Offset: 0x0016E9C4
		private void <<EMPTY_NAME>>(object A_0, ListControlConvertEventArgs A_1)
		{
			if (this.oo00o__.0_0..Cols.Contains(A_1.Value.ToString()))
			{
				A_1.Value = this.oo00o__.0_0..Cols[A_1.Value.ToString()].Caption;
			}
		}

		// Token: 0x0600367F RID: 13951 RVA: 0x00170814 File Offset: 0x0016EA14
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num = this.O_O_o.o0O_o_O.().Items.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				this.O_O_o.o0O_o_O.().SetItemChecked(i, true);
			}
		}

		// Token: 0x06003680 RID: 13952 RVA: 0x00170850 File Offset: 0x0016EA50
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num = this.O_O_o.o0O_o_O.().Items.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				this.O_O_o.o0O_o_O.().SetItemChecked(i, false);
			}
		}

		// Token: 0x06003681 RID: 13953 RVA: 0x00170889 File Offset: 0x0016EA89
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400166A RID: 5738
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400166B RID: 5739
		[CompilerGenerated]
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x0400166C RID: 5740
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400166D RID: 5741
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400166E RID: 5742
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400166F RID: 5743
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001670 RID: 5744
		internal string <<EMPTY_NAME>>;

		// Token: 0x04001671 RID: 5745
		private AggregateEnum <<EMPTY_NAME>>;

		// Token: 0x04001672 RID: 5746
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001673 RID: 5747
		private int a;
	}
}
