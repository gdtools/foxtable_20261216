using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200037B RID: 891
	[DesignerGenerated]
	internal partial class O\u3002\u3000\u3002 : Form
	{
		// Token: 0x06003950 RID: 14672 RVA: 0x00199C84 File Offset: 0x00197E84
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o_O_0.0. != null)
				{
					this.o_O_0.0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003951 RID: 14673 RVA: 0x00199CC4 File Offset: 0x00197EC4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o._0oo_0_OOo.(new ListBox());
			this.o._0oo_0_OOo.(new C1Button());
			this.O0.OO00_.(new C1Button());
			this.O__0O0_0.O__Oo.(new C1Button());
			this.OO.000O0oOOo0.(new C1Button());
			base.SuspendLayout();
			this.OO_0._o0.().FormattingEnabled = true;
			this.OO_0._o0.().ItemHeight = 12;
			this.OO_0._o0.().Location = new Point(12, 12);
			this.OO_0._o0.().Name = "ListBox1";
			this.OO_0._o0.().Size = new Size(169, 208);
			this.OO_0._o0.().TabIndex = 0;
			this.O000.o000.().Location = new Point(196, 12);
			this.O000.o000.().Name = "btnRename";
			this.O000.o000.().Size = new Size(75, 23);
			this.O000.o000.().TabIndex = 1;
			this.O000.o000.().Text = "重命名";
			this.O000.o000.().UseVisualStyleBackColor = true;
			this.OO_0._o0.().Location = new Point(196, 41);
			this.OO_0._o0.().Name = "btnDelete";
			this.OO_0._o0.().Size = new Size(75, 23);
			this.OO_0._o0.().TabIndex = 2;
			this.OO_0._o0.().Text = "删除";
			this.OO_0._o0.().UseVisualStyleBackColor = true;
			this.oOo00_OO._O_.().Location = new Point(196, 197);
			this.oOo00_OO._O_.().Name = "btnCancel";
			this.oOo00_OO._O_.().Size = new Size(75, 23);
			this.oOo00_OO._O_.().TabIndex = 3;
			this.oOo00_OO._O_.().Text = "取消";
			this.oOo00_OO._O_.().UseVisualStyleBackColor = true;
			this.o0.Oo00.().Location = new Point(196, 168);
			this.o0.Oo00.().Name = "btnOk";
			this.o0.Oo00.().Size = new Size(75, 23);
			this.o0.Oo00.().TabIndex = 4;
			this.o0.Oo00.().Text = "确定";
			this.o0.Oo00.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(281, 236);
			base.Controls.Add(this.o0.Oo00.());
			base.Controls.Add(this.oOo00_OO._O_.());
			base.Controls.Add(this.OO_0._o0.());
			base.Controls.Add(this.O000.o000.());
			base.Controls.Add(this.OO_0._o0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "oO..o...";
			base.ShowIcon = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "表视图管理";
			base.ResumeLayout(false);
		}

		// Token: 0x06003952 RID: 14674 RVA: 0x00199FC9 File Offset: 0x001981C9
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.o_O_0.0.;
		}

		// Token: 0x06003953 RID: 14675 RVA: 0x00199FD1 File Offset: 0x001981D1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			this.o_O_0.0. = A_0;
		}

		// Token: 0x06003954 RID: 14676 RVA: 0x00199FDA File Offset: 0x001981DA
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o._0oo_0_OOo.;
		}

		// Token: 0x06003955 RID: 14677 RVA: 0x00199FE4 File Offset: 0x001981E4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oOo00_OO._O_.);
			C1Button c1Button = this.o._0oo_0_OOo.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o._0oo_0_OOo. = A_0;
			c1Button = this.o._0oo_0_OOo.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003956 RID: 14678 RVA: 0x0019A027 File Offset: 0x00198227
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O__0O0_0.O__Oo.;
		}

		// Token: 0x06003957 RID: 14679 RVA: 0x0019A030 File Offset: 0x00198230
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OOO_00_.oo.);
			C1Button o__0O0_0.O__Oo. = this.O__0O0_0.O__Oo.;
			if (o__0O0_0.O__Oo. != null)
			{
				o__0O0_0.O__Oo..Click -= value;
			}
			this.O__0O0_0.O__Oo. = A_0;
			o__0O0_0.O__Oo. = this.O__0O0_0.O__Oo.;
			if (o__0O0_0.O__Oo. != null)
			{
				o__0O0_0.O__Oo..Click += value;
			}
		}

		// Token: 0x06003958 RID: 14680 RVA: 0x0019A073 File Offset: 0x00198273
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0.OO00_.;
		}

		// Token: 0x06003959 RID: 14681 RVA: 0x0019A07C File Offset: 0x0019827C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_00.o_.);
			C1Button o0.OO00_. = this.O0.OO00_.;
			if (o0.OO00_. != null)
			{
				o0.OO00_..Click -= value;
			}
			this.O0.OO00_. = A_0;
			o0.OO00_. = this.O0.OO00_.;
			if (o0.OO00_. != null)
			{
				o0.OO00_..Click += value;
			}
		}

		// Token: 0x0600395A RID: 14682 RVA: 0x0019A0BF File Offset: 0x001982BF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO.000O0oOOo0.;
		}

		// Token: 0x0600395B RID: 14683 RVA: 0x0019A0C8 File Offset: 0x001982C8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O000.o000.);
			C1Button oo.000O0oOOo0. = this.OO.000O0oOOo0.;
			if (oo.000O0oOOo0. != null)
			{
				oo.000O0oOOo0..Click -= value;
			}
			this.OO.000O0oOOo0. = A_0;
			oo.000O0oOOo0. = this.OO.000O0oOOo0.;
			if (oo.000O0oOOo0. != null)
			{
				oo.000O0oOOo0..Click += value;
			}
		}

		// Token: 0x0600395C RID: 14684 RVA: 0x0019A10C File Offset: 0x0019830C
		public O\u3002\u3000\u3002(Table A_0)
		{
			base.FormClosed += this.OO_0._o0.;
			this.o_O_0.0. = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()];
			this.OO_0._o0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.o_O_0.0. = A_0;
			this.o_O_0.0. = new DataView(this.o_O_0.0., "[Table] = '" + A_0.DataTable.Name + "' And [Type] = " + Conversions.ToString(0), "", DataViewRowState.CurrentRows);
			this.o_O_0.0. = (CurrencyManager)this.BindingContext[this.o_O_0.0.];
			this.OO_0._o0.().DataSource = this.o_O_0.0.;
			this.OO_0._o0.().DisplayMember = "Name";
		}

		// Token: 0x0600395D RID: 14685 RVA: 0x0019A1E2 File Offset: 0x001983E2
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o_O_0.0..Position >= 0)
			{
				((DataRowView)this.o_O_0.0..Current).Delete();
			}
		}

		// Token: 0x0600395E RID: 14686 RVA: 0x0019A208 File Offset: 0x00198408
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o_O_0.0..Position >= 0)
			{
				O\u3000\u3000\u3000\u3002\u3000\u3002 o_u3000_u3000_u3000_u3002_u3000_u = new O\u3000\u3000\u3000\u3002\u3000\u3002("重命名", "请输入视图名称:", Conversions.ToString(((DataRowView)this.o_O_0.0..Current)["Name"]));
				o_u3000_u3000_u3000_u3002_u3000_u.OO___.0.(new O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO(this.o._0oo_0_OOo.));
				if (o_u3000_u3000_u3000_u3002_u3000_u.ShowDialog() == DialogResult.OK)
				{
					((DataRowView)this.o_O_0.0..Current)["Name"] = o_u3000_u3000_u3000_u3002_u3000_u.Value;
					((DataRowView)this.o_O_0.0..Current).EndEdit();
				}
			}
		}

		// Token: 0x0600395F RID: 14687 RVA: 0x0019A2A4 File Offset: 0x001984A4
		private void <<EMPTY_NAME>>(O\u3000\u3000\u3000\u3002\u3000\u3002 A_0, ValidateInputTextEventArgs A_1)
		{
			if (Operators.CompareString(A_1.Value, "", true) == 0)
			{
				MessageBox.Show("请输入视图名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				A_1.Cancel = true;
				return;
			}
			if (Operators.CompareString(A_1.Value, A_1.OriginalValue, true) != 0 && this.o_O_0.0..Rows.Find(new object[]
			{
				this.o_O_0.0..DataTable.Name,
				A_1.Value,
				ExtendTablePropertyTypeEnum.View
			}) != null)
			{
				MessageBox.Show("已经存在同名视图，请输入其它名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				A_1.Cancel = true;
			}
		}

		// Token: 0x06003960 RID: 14688 RVA: 0x0019A34A File Offset: 0x0019854A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OooOOoOOo.OoO_0_OoO_._.(this.o_O_0.0., true);
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06003961 RID: 14689 RVA: 0x0019A35F File Offset: 0x0019855F
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_O_0.0..RejectChanges();
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06003962 RID: 14690 RVA: 0x0019A373 File Offset: 0x00198573
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001774 RID: 6004
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001775 RID: 6005
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x04001776 RID: 6006
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001777 RID: 6007
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001778 RID: 6008
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001779 RID: 6009
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400177A RID: 6010
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x0400177B RID: 6011
		private DataView <<EMPTY_NAME>>;

		// Token: 0x0400177C RID: 6012
		private CurrencyManager <<EMPTY_NAME>>;

		// Token: 0x0400177D RID: 6013
		private Table <<EMPTY_NAME>>;
	}
}
