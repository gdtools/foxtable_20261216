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
	// Token: 0x0200034B RID: 843
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal partial class O\u3002\u3000\u3000\u3000\u30020\u3002\u3000\u3000\u3002\u3000\u3002 : Form
	{
		// Token: 0x0600334C RID: 13132 RVA: 0x0014FE74 File Offset: 0x0014E074
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oo_0oOo0.0__. != null)
				{
					this.oo_0oOo0.0__..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x0600334D RID: 13133 RVA: 0x0014FEB4 File Offset: 0x0014E0B4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0O0O.00.(new C1Button());
			this.o_OO.__.(new C1Button());
			this.o._0000.(new C1Button());
			this.O.0___.(new C1Button());
			this.O.0___.(new ListBox());
			base.SuspendLayout();
			this.OO__o._oo_.().Location = new Point(197, 170);
			this.OO__o._oo_.().Name = "btnOk";
			this.OO__o._oo_.().Size = new Size(75, 23);
			this.OO__o._oo_.().TabIndex = 14;
			this.OO__o._oo_.().Text = "确定";
			this.OO__o._oo_.().UseVisualStyleBackColor = true;
			this.oo00o.ooo.().Location = new Point(197, 199);
			this.oo00o.ooo.().Name = "btnCancel";
			this.oo00o.ooo.().Size = new Size(75, 23);
			this.oo00o.ooo.().TabIndex = 13;
			this.oo00o.ooo.().Text = "取消";
			this.oo00o.ooo.().UseVisualStyleBackColor = true;
			this.o_Ooo.O_OO.().Location = new Point(197, 43);
			this.o_Ooo.O_OO.().Name = "btnDelete";
			this.o_Ooo.O_OO.().Size = new Size(75, 23);
			this.o_Ooo.O_OO.().TabIndex = 12;
			this.o_Ooo.O_OO.().Text = "删除";
			this.o_Ooo.O_OO.().UseVisualStyleBackColor = true;
			this.oo0Oo_ooO.__.().Location = new Point(197, 14);
			this.oo0Oo_ooO.__.().Name = "btnRename";
			this.oo0Oo_ooO.__.().Size = new Size(75, 23);
			this.oo0Oo_ooO.__.().TabIndex = 11;
			this.oo0Oo_ooO.__.().Text = "重命名";
			this.oo0Oo_ooO.__.().UseVisualStyleBackColor = true;
			this.O.0___.().FormattingEnabled = true;
			this.O.0___.().ItemHeight = 12;
			this.O.0___.().Location = new Point(13, 14);
			this.O.0___.().Name = "ListBox1";
			this.O.0___.().Size = new Size(169, 208);
			this.O.0___.().TabIndex = 10;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(285, 236);
			base.Controls.Add(this.OO__o._oo_.());
			base.Controls.Add(this.oo00o.ooo.());
			base.Controls.Add(this.o_Ooo.O_OO.());
			base.Controls.Add(this.oo0Oo_ooO.__.());
			base.Controls.Add(this.O.0___.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.....O.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "设置管理";
			base.ResumeLayout(false);
		}

		// Token: 0x0600334E RID: 13134 RVA: 0x001501C5 File Offset: 0x0014E3C5
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo_0oOo0.0__.;
		}

		// Token: 0x0600334F RID: 13135 RVA: 0x001501D0 File Offset: 0x0014E3D0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo0Oo_ooO.__.);
			C1Button c1Button = this.oo_0oOo0.0__.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo_0oOo0.0__. = A_0;
			c1Button = this.oo_0oOo0.0__.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003350 RID: 13136 RVA: 0x00150213 File Offset: 0x0014E413
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_OO.__.;
		}

		// Token: 0x06003351 RID: 13137 RVA: 0x0015021C File Offset: 0x0014E41C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_Ooo.O_OO.);
			C1Button c1Button = this.o_OO.__.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_OO.__. = A_0;
			c1Button = this.o_OO.__.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003352 RID: 13138 RVA: 0x0015025F File Offset: 0x0014E45F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o._0000.;
		}

		// Token: 0x06003353 RID: 13139 RVA: 0x00150268 File Offset: 0x0014E468
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO__o._oo_.);
			C1Button c1Button = this.o._0000.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o._0000. = A_0;
			c1Button = this.o._0000.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003354 RID: 13140 RVA: 0x001502AB File Offset: 0x0014E4AB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0O._oOOo.;
		}

		// Token: 0x06003355 RID: 13141 RVA: 0x001502B4 File Offset: 0x0014E4B4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo00o.ooo.);
			C1Button c1Button = this.o0O._oOOo.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0O._oOOo. = A_0;
			c1Button = this.o0O._oOOo.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003356 RID: 13142 RVA: 0x001502F7 File Offset: 0x0014E4F7
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.oo_0oOo0.0__.;
		}

		// Token: 0x06003357 RID: 13143 RVA: 0x001502FF File Offset: 0x0014E4FF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			this.oo_0oOo0.0__. = A_0;
		}

		// Token: 0x06003358 RID: 13144 RVA: 0x00150308 File Offset: 0x0014E508
		public O\u3002\u3000\u3000\u3000\u30020\u3002\u3000\u3000\u3002\u3000\u3002(Table A_0, ExtendTablePropertyTypeEnum A_1)
		{
			base.FormClosed += this.o_Ooo.O_OO.;
			this.oo_0oOo0.0__. = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()];
			this.O.0___.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.oo_0oOo0.0__. = A_0;
			this.oo_0oOo0.0__. = A_1;
			this.oo_0oOo0.0__. = new DataView(this.oo_0oOo0.0__., "[Table] = '" + A_0.DataTable.Name + "' And [Type] = " + Conversions.ToString((int)A_1), "", DataViewRowState.CurrentRows);
			this.oo_0oOo0.0__. = (CurrencyManager)this.BindingContext[this.oo_0oOo0.0__.];
			this.O.0___.().DataSource = this.oo_0oOo0.0__.;
			this.O.0___.().DisplayMember = "Name";
		}

		// Token: 0x06003359 RID: 13145 RVA: 0x001503E5 File Offset: 0x0014E5E5
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo_0oOo0.0__..Position >= 0)
			{
				((DataRowView)this.oo_0oOo0.0__..Current).Delete();
			}
		}

		// Token: 0x0600335A RID: 13146 RVA: 0x0015040C File Offset: 0x0014E60C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo_0oOo0.0__..Position >= 0)
			{
				O\u3000\u3000\u3000\u3002\u3000\u3002 o_u3000_u3000_u3000_u3002_u3000_u = new O\u3000\u3000\u3000\u3002\u3000\u3002("重命名", "请输入新的名称:", Conversions.ToString(((DataRowView)this.oo_0oOo0.0__..Current)["Name"]));
				o_u3000_u3000_u3000_u3002_u3000_u.OO___.0.(new O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO(this.O.0___.));
				if (o_u3000_u3000_u3000_u3002_u3000_u.ShowDialog() == DialogResult.OK)
				{
					((DataRowView)this.oo_0oOo0.0__..Current)["Name"] = o_u3000_u3000_u3000_u3002_u3000_u.Value;
					((DataRowView)this.oo_0oOo0.0__..Current).EndEdit();
				}
			}
		}

		// Token: 0x0600335B RID: 13147 RVA: 0x001504A8 File Offset: 0x0014E6A8
		private void <<EMPTY_NAME>>(O\u3000\u3000\u3000\u3002\u3000\u3002 A_0, ValidateInputTextEventArgs A_1)
		{
			if (Operators.CompareString(A_1.Value, "", true) == 0)
			{
				MessageBox.Show("请输入设置名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				A_1.Cancel = true;
				return;
			}
			if (Operators.CompareString(A_1.Value, A_1.OriginalValue, true) != 0 && this.oo_0oOo0.0__..Rows.Find(new object[]
			{
				this.oo_0oOo0.0__..DataTable.Name,
				A_1.Value,
				ExtendTablePropertyTypeEnum.CrossTable
			}) != null)
			{
				MessageBox.Show("已经存在同名设置，请输入其它名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				A_1.Cancel = true;
			}
		}

		// Token: 0x0600335C RID: 13148 RVA: 0x0015054E File Offset: 0x0014E74E
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OooOOoOOo.OoO_0_OoO_._.(this.oo_0oOo0.0__., true);
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x0600335D RID: 13149 RVA: 0x00150563 File Offset: 0x0014E763
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo_0oOo0.0__..RejectChanges();
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x0600335E RID: 13150 RVA: 0x00150577 File Offset: 0x0014E777
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040014BF RID: 5311
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040014C0 RID: 5312
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040014C1 RID: 5313
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040014C2 RID: 5314
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040014C3 RID: 5315
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040014C4 RID: 5316
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x040014C5 RID: 5317
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x040014C6 RID: 5318
		private DataView <<EMPTY_NAME>>;

		// Token: 0x040014C7 RID: 5319
		private CurrencyManager <<EMPTY_NAME>>;

		// Token: 0x040014C8 RID: 5320
		private Table <<EMPTY_NAME>>;

		// Token: 0x040014C9 RID: 5321
		private ExtendTablePropertyTypeEnum <<EMPTY_NAME>>;
	}
}
