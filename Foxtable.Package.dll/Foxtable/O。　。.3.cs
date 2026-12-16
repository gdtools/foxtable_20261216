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
	// Token: 0x0200036B RID: 875
	[DesignerGenerated]
	internal partial class O\u3002\u3000\u3002 : Form
	{
		// Token: 0x060036EB RID: 14059 RVA: 0x00175074 File Offset: 0x00173274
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

		// Token: 0x060036EC RID: 14060 RVA: 0x001750B4 File Offset: 0x001732B4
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

		// Token: 0x060036ED RID: 14061 RVA: 0x001753B9 File Offset: 0x001735B9
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.o_O_0.0.;
		}

		// Token: 0x060036EE RID: 14062 RVA: 0x001753C1 File Offset: 0x001735C1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			this.o_O_0.0. = A_0;
		}

		// Token: 0x060036EF RID: 14063 RVA: 0x001753CA File Offset: 0x001735CA
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o._0oo_0_OOo.;
		}

		// Token: 0x060036F0 RID: 14064 RVA: 0x001753D4 File Offset: 0x001735D4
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

		// Token: 0x060036F1 RID: 14065 RVA: 0x00175417 File Offset: 0x00173617
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O__0O0_0.O__Oo.;
		}

		// Token: 0x060036F2 RID: 14066 RVA: 0x00175420 File Offset: 0x00173620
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

		// Token: 0x060036F3 RID: 14067 RVA: 0x00175463 File Offset: 0x00173663
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0.OO00_.;
		}

		// Token: 0x060036F4 RID: 14068 RVA: 0x0017546C File Offset: 0x0017366C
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

		// Token: 0x060036F5 RID: 14069 RVA: 0x001754AF File Offset: 0x001736AF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO.000O0oOOo0.;
		}

		// Token: 0x060036F6 RID: 14070 RVA: 0x001754B8 File Offset: 0x001736B8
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

		// Token: 0x060036F7 RID: 14071 RVA: 0x001754FC File Offset: 0x001736FC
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

		// Token: 0x060036F8 RID: 14072 RVA: 0x001755D2 File Offset: 0x001737D2
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o_O_0.0..Position >= 0)
			{
				((DataRowView)this.o_O_0.0..Current).Delete();
			}
		}

		// Token: 0x060036F9 RID: 14073 RVA: 0x001755F8 File Offset: 0x001737F8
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

		// Token: 0x060036FA RID: 14074 RVA: 0x00175694 File Offset: 0x00173894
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

		// Token: 0x060036FB RID: 14075 RVA: 0x0017573A File Offset: 0x0017393A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OooOOoOOo.OoO_0_OoO_._.(this.o_O_0.0., true);
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x060036FC RID: 14076 RVA: 0x0017574F File Offset: 0x0017394F
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_O_0.0..RejectChanges();
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x060036FD RID: 14077 RVA: 0x00175763 File Offset: 0x00173963
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400169B RID: 5787
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400169C RID: 5788
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x0400169D RID: 5789
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400169E RID: 5790
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400169F RID: 5791
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040016A0 RID: 5792
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040016A1 RID: 5793
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x040016A2 RID: 5794
		private DataView <<EMPTY_NAME>>;

		// Token: 0x040016A3 RID: 5795
		private CurrencyManager <<EMPTY_NAME>>;

		// Token: 0x040016A4 RID: 5796
		private Table <<EMPTY_NAME>>;
	}
}
