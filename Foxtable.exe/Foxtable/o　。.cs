using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000E5 RID: 229
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal partial class o\u3000\u3002 : Form
	{
		// Token: 0x06000CF2 RID: 3314 RVA: 0x0006BCA0 File Offset: 0x00069EA0
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.OoOO._O_0o. != null)
				{
					this.OoOO._O_0o..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x0006BCE0 File Offset: 0x00069EE0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O.O0_0O.(new C1Button());
			this.O0ooooo_o.0_.(new C1Button());
			this.oo_00.o_0.(new CheckedListBox());
			this.O0Ooo_OO0_0.0.(new C1Button());
			this.oo__.0.(new C1Button());
			this.oo_00.o_0.(new Label());
			this.O0ooooo_o.0_.(new C1CheckBox());
			base.SuspendLayout();
			this.oo__.0.().Location = new Point(295, 335);
			this.oo__.0.().Name = "Button4";
			this.oo__.0.().Size = new Size(75, 23);
			this.oo__.0.().TabIndex = 10;
			this.oo__.0.().Text = "反选";
			this.oo__.0.().UseVisualStyleBackColor = true;
			this.o_00.O_.().Location = new Point(295, 306);
			this.o_00.O_.().Name = "Button3";
			this.o_00.O_.().Size = new Size(75, 23);
			this.o_00.O_.().TabIndex = 9;
			this.o_00.O_.().Text = "全选";
			this.o_00.O_.().UseVisualStyleBackColor = true;
			this.O0ooooo_o.0_.().CheckOnClick = true;
			this.O0ooooo_o.0_.().FormattingEnabled = true;
			this.O0ooooo_o.0_.().Location = new Point(12, 36);
			this.O0ooooo_o.0_.().Name = "CheckedListBox1";
			this.O0ooooo_o.0_.().Size = new Size(266, 324);
			this.O0ooooo_o.0_.().TabIndex = 5;
			this.OO0.oOo.().Location = new Point(295, 65);
			this.OO0.oOo.().Name = "Button2";
			this.OO0.oOo.().Size = new Size(75, 23);
			this.OO0.oOo.().TabIndex = 8;
			this.OO0.oOo.().Text = "取消";
			this.OO0.oOo.().UseVisualStyleBackColor = true;
			this.oO.o00_o.().Location = new Point(295, 36);
			this.oO.o00_o.().Name = "Button1";
			this.oO.o00_o.().Size = new Size(75, 23);
			this.oO.o00_o.().TabIndex = 6;
			this.oO.o00_o.().Text = "确定";
			this.oO.o00_o.().UseVisualStyleBackColor = true;
			this.O0ooooo_o.0_.().AutoSize = true;
			this.O0ooooo_o.0_.().Location = new Point(10, 13);
			this.O0ooooo_o.0_.().Name = "Label1";
			this.O0ooooo_o.0_.().Size = new Size(107, 12);
			this.O0ooooo_o.0_.().TabIndex = 7;
			this.O0ooooo_o.0_.().Text = "请选择要合计的列:";
			this.O0ooooo_o.0_.().AutoSize = true;
			this.O0ooooo_o.0_.().Location = new Point(13, 367);
			this.O0ooooo_o.0_.().Name = "CheckBox1";
			this.O0ooooo_o.0_.().Size = new Size(120, 16);
			this.O0ooooo_o.0_.().TabIndex = 11;
			this.O0ooooo_o.0_.().Text = "自动进入合计模式";
			this.O0ooooo_o.0_.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(380, 397);
			base.Controls.Add(this.O0ooooo_o.0_.());
			base.Controls.Add(this.oo__.0.());
			base.Controls.Add(this.o_00.O_.());
			base.Controls.Add(this.O0ooooo_o.0_.());
			base.Controls.Add(this.OO0.oOo.());
			base.Controls.Add(this.oO.o00_o.());
			base.Controls.Add(this.O0ooooo_o.0_.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o..ooO..";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "设置合计模式";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x0006C0F4 File Offset: 0x0006A2F4
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo_00.o_0.;
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x0006C0FC File Offset: 0x0006A2FC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O___000_ooO.o.);
			C1Button c1Button = this.oo_00.o_0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo_00.o_0. = A_0;
			c1Button = this.oo_00.o_0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x0006C13F File Offset: 0x0006A33F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O__O0o.oo.;
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x0006C148 File Offset: 0x0006A348
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO.o00_o.);
			C1Button o__O0o.oo. = this.O__O0o.oo.;
			if (o__O0o.oo. != null)
			{
				o__O0o.oo..Click -= value;
			}
			this.O__O0o.oo. = A_0;
			o__O0o.oo. = this.O__O0o.oo.;
			if (o__O0o.oo. != null)
			{
				o__O0o.oo..Click += value;
			}
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x0006C18B File Offset: 0x0006A38B
		[CompilerGenerated]
		internal virtual CheckedListBox <<EMPTY_NAME>>()
		{
			return this.oo_00.o_0.;
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x0006C193 File Offset: 0x0006A393
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(CheckedListBox A_0)
		{
			this.oo_00.o_0. = A_0;
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x0006C19C File Offset: 0x0006A39C
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO0OO._oO0_.;
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x0006C1A4 File Offset: 0x0006A3A4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_00.O_.);
			C1Button oo0OO._oO0_. = this.OO0OO._oO0_.;
			if (oo0OO._oO0_. != null)
			{
				oo0OO._oO0_..Click -= value;
			}
			this.OO0OO._oO0_. = A_0;
			oo0OO._oO0_. = this.OO0OO._oO0_.;
			if (oo0OO._oO0_. != null)
			{
				oo0OO._oO0_..Click += value;
			}
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x0006C1E7 File Offset: 0x0006A3E7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOO0Oo.0.;
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x0006C1F0 File Offset: 0x0006A3F0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.o00OooOo_.);
			C1Button ooo0Oo.0. = this.OOO0Oo.0.;
			if (ooo0Oo.0. != null)
			{
				ooo0Oo.0..Click -= value;
			}
			this.OOO0Oo.0. = A_0;
			ooo0Oo.0. = this.OOO0Oo.0.;
			if (ooo0Oo.0. != null)
			{
				ooo0Oo.0..Click += value;
			}
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x0006C233 File Offset: 0x0006A433
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo_00.o_0.;
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x0006C23B File Offset: 0x0006A43B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo_00.o_0. = A_0;
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x0006C244 File Offset: 0x0006A444
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.oo_00.o_0.;
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x0006C24C File Offset: 0x0006A44C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.oo_00.o_0. = A_0;
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x0006C255 File Offset: 0x0006A455
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo_00.o_0. == 0)
			{
				this.oo_00.o_0. = 1;
				this.OoOO._O_0o..ooOoo.0O.();
			}
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x0006C274 File Offset: 0x0006A474
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			List<string> list = new List<string>();
			if (Operators.CompareString(this.OoOO._O_0o..O0O.oO., "", true) > 0)
			{
				list.AddRange(this.OoOO._O_0o..O0O.oO..Split(new char[]
				{
					','
				}));
			}
			try
			{
				foreach (Col col in this.OoOO._O_0o..Cols)
				{
					if (col.IsNumeric())
					{
						this.O0ooooo_o.0_.().Items.Add(col.Name);
						if (list.Contains(col.Name))
						{
							this.O0ooooo_o.0_.().SetItemChecked(this.O0ooooo_o.0_.().Items.Count - 1, true);
						}
					}
				}
			}
			finally
			{
				IEnumerator<Col> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			this.O0ooooo_o.0_.().Checked = this.OoOO._O_0o..O._o0O0O_0_O.;
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x0006C364 File Offset: 0x0006A564
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num = this.O0ooooo_o.0_.().Items.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				this.O0ooooo_o.0_.().SetItemChecked(i, true);
			}
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x0006C3A0 File Offset: 0x0006A5A0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num = this.O0ooooo_o.0_.().Items.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				this.O0ooooo_o.0_.().SetItemChecked(i, false);
			}
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x0006C3D9 File Offset: 0x0006A5D9
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Close();
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x0006C3E4 File Offset: 0x0006A5E4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string text = "";
			int num = this.O0ooooo_o.0_.().Items.Count - 1;
			int num2;
			for (int i = 0; i <= num; i++)
			{
				if (this.O0ooooo_o.0_.().GetItemChecked(i))
				{
					this.OoOO._O_0o..Cols[this.O0ooooo_o.0_.().Items[i].ToString()].GrandTotal = true;
					num2++;
					text = text + this.O0ooooo_o.0_.().Items[i].ToString() + ",";
				}
				else
				{
					this.OoOO._O_0o..Cols[this.O0ooooo_o.0_.().Items[i].ToString()].GrandTotal = false;
				}
			}
			if (num2 == 0)
			{
				MessageBox.Show("至少要选择一个需要合计的列！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			this.OoOO._O_0o..O._o0O0O_0_O. = this.O0ooooo_o.0_.().Checked;
			this.OoOO._O_0o..ClearSubtotal();
			this.OoOO._O_0o..O0O.oO. = text.Trim(new char[]
			{
				','
			});
			this.OoOO._O_0o..GrandTotal = true;
			base.Close();
			C1FlexGrid c1FlexGrid = this.OoOO._O_0o..Grid;
			c1FlexGrid.TopRow = c1FlexGrid.Rows.Count - 1;
			this.OoOO._O_0o..NeedSaveSetting = true;
			this.OoOO._O_0o..O.O0_00o.(true);
			OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()], true);
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x0006C564 File Offset: 0x0006A764
		public o\u3000\u3002(Table A_0)
		{
			base.Activated += this.oOoo_o.o_____.;
			base.Load += this.o.00O_0.;
			base.FormClosed += this.OO0.oOo.;
			this.O0ooooo_o.0_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.OoOO._O_0o. = A_0;
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x0006C5CF File Offset: 0x0006A7CF
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04000502 RID: 1282
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000503 RID: 1283
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000504 RID: 1284
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000505 RID: 1285
		[CompilerGenerated]
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x04000506 RID: 1286
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000507 RID: 1287
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000508 RID: 1288
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000509 RID: 1289
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x0400050A RID: 1290
		private Table <<EMPTY_NAME>>;

		// Token: 0x0400050B RID: 1291
		private int <<EMPTY_NAME>>;
	}
}
