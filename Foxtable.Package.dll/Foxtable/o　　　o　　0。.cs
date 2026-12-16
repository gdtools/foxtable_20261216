using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000339 RID: 825
	[DesignerGenerated]
	internal partial class o\u3000\u3000\u3000o\u3000\u30000\u3002 : Form
	{
		// Token: 0x06003159 RID: 12633 RVA: 0x001402BC File Offset: 0x0013E4BC
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.ooo.o_0. != null)
				{
					this.ooo.o_0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x0600315A RID: 12634 RVA: 0x001402FC File Offset: 0x0013E4FC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0_.O_0oO_.(new C1Button());
			this.oo0O.0o00Oo___.(new C1Button());
			this.O0_.O_0oO_.(new Label());
			this.oo0O.0o00Oo___.(new CheckedListBox());
			this.oo0O.0o00Oo___.(new Label());
			this.oo0O.0o00Oo___.(new C1TextBox());
			this.oo0O.0o00Oo___.(new CheckBox());
			base.SuspendLayout();
			this.O__oO_o__0.o.().DialogResult = DialogResult.Cancel;
			this.O__oO_o__0.o.().Location = new Point(205, 281);
			this.O__oO_o__0.o.().Name = "btnCancel";
			this.O__oO_o__0.o.().Size = new Size(75, 23);
			this.O__oO_o__0.o.().TabIndex = 11;
			this.O__oO_o__0.o.().Text = "取消";
			this.O__oO_o__0.o.().UseVisualStyleBackColor = true;
			this.o._00_.().Location = new Point(123, 281);
			this.o._00_.().Name = "btnExport";
			this.o._00_.().Size = new Size(75, 23);
			this.o._00_.().TabIndex = 10;
			this.o._00_.().Text = "确定";
			this.o._00_.().UseVisualStyleBackColor = true;
			this.o._00_.().AutoSize = true;
			this.o._00_.().Location = new Point(12, 16);
			this.o._00_.().Name = "Label1";
			this.o._00_.().Size = new Size(47, 12);
			this.o._00_.().TabIndex = 8;
			this.o._00_.().Text = "选择列:";
			this.oo0O.0o00Oo___.().CheckOnClick = true;
			this.oo0O.0o00Oo___.().FormattingEnabled = true;
			this.oo0O.0o00Oo___.().Location = new Point(12, 38);
			this.oo0O.0o00Oo___.().Name = "lstCols";
			this.oo0O.0o00Oo___.().Size = new Size(378, 180);
			this.oo0O.0o00Oo___.().TabIndex = 9;
			this.O__oO_o__0.o.().AutoSize = true;
			this.O__oO_o__0.o.().Location = new Point(12, 226);
			this.O__oO_o__0.o.().Name = "Label2";
			this.O__oO_o__0.o.().Size = new Size(59, 12);
			this.O__oO_o__0.o.().TabIndex = 13;
			this.O__oO_o__0.o.().Text = "目标表名:";
			this.oo0O.0o00Oo___.().Location = new Point(12, 246);
			this.oo0O.0o00Oo___.().Name = "txtTableName";
			this.oo0O.0o00Oo___.().Size = new Size(378, 21);
			this.oo0O.0o00Oo___.().TabIndex = 14;
			this.o._00_.().AutoSize = true;
			this.o._00_.().Checked = true;
			this.o._00_.().CheckState = CheckState.Checked;
			this.o._00_.().Location = new Point(306, 16);
			this.o._00_.().Name = "CheckBox1";
			this.o._00_.().Size = new Size(84, 16);
			this.o._00_.().TabIndex = 15;
			this.o._00_.().Text = "选择所有列";
			this.o._00_.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(402, 315);
			base.Controls.Add(this.o._00_.());
			base.Controls.Add(this.oo0O.0o00Oo___.());
			base.Controls.Add(this.O__oO_o__0.o.());
			base.Controls.Add(this.O__oO_o__0.o.());
			base.Controls.Add(this.o._00_.());
			base.Controls.Add(this.o._00_.());
			base.Controls.Add(this.oo0O.0o00Oo___.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "oo...0..";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "高速导出";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0600315B RID: 12635 RVA: 0x0014071B File Offset: 0x0013E91B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.ooo.o_0.;
		}

		// Token: 0x0600315C RID: 12636 RVA: 0x00140724 File Offset: 0x0013E924
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.0oOOOoO_.);
			C1Button c1Button = this.ooo.o_0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.ooo.o_0. = A_0;
			c1Button = this.ooo.o_0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600315D RID: 12637 RVA: 0x00140767 File Offset: 0x0013E967
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_0.00.;
		}

		// Token: 0x0600315E RID: 12638 RVA: 0x00140770 File Offset: 0x0013E970
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O__oO_o__0.o.);
			C1Button c1Button = this.o_0.00.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_0.00. = A_0;
			c1Button = this.o_0.00.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600315F RID: 12639 RVA: 0x001407B3 File Offset: 0x0013E9B3
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.ooo.o_0.;
		}

		// Token: 0x06003160 RID: 12640 RVA: 0x001407BB File Offset: 0x0013E9BB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.ooo.o_0. = A_0;
		}

		// Token: 0x06003161 RID: 12641 RVA: 0x001407C4 File Offset: 0x0013E9C4
		[CompilerGenerated]
		internal virtual CheckedListBox <<EMPTY_NAME>>()
		{
			return this.ooo.o_0.;
		}

		// Token: 0x06003162 RID: 12642 RVA: 0x001407CC File Offset: 0x0013E9CC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(CheckedListBox A_0)
		{
			this.ooo.o_0. = A_0;
		}

		// Token: 0x06003163 RID: 12643 RVA: 0x001407D5 File Offset: 0x0013E9D5
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_0.00.;
		}

		// Token: 0x06003164 RID: 12644 RVA: 0x001407DD File Offset: 0x0013E9DD
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_0.00. = A_0;
		}

		// Token: 0x06003165 RID: 12645 RVA: 0x001407E6 File Offset: 0x0013E9E6
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.ooo.o_0.;
		}

		// Token: 0x06003166 RID: 12646 RVA: 0x001407EE File Offset: 0x0013E9EE
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.ooo.o_0. = A_0;
		}

		// Token: 0x06003167 RID: 12647 RVA: 0x001407F7 File Offset: 0x0013E9F7
		[CompilerGenerated]
		internal virtual CheckBox <<EMPTY_NAME>>()
		{
			return this.ooo.o_0.;
		}

		// Token: 0x06003168 RID: 12648 RVA: 0x00140800 File Offset: 0x0013EA00
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(CheckBox A_0)
		{
			EventHandler value = new EventHandler(this.o._00_.);
			CheckBox checkBox = this.ooo.o_0.;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value;
			}
			this.ooo.o_0. = A_0;
			checkBox = this.ooo.o_0.;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value;
			}
		}

		// Token: 0x06003169 RID: 12649 RVA: 0x00140844 File Offset: 0x0013EA44
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				foreach (object obj in OO_00oOO.CurrentTable.DataTable.BaseTable.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					if (!O__OO0__O.oO0.o0O..Contains(dataColumn.ColumnName))
					{
						this.oo0O.0o00Oo___.().Items.Add(dataColumn.ColumnName, true);
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x0600316A RID: 12650 RVA: 0x001408D4 File Offset: 0x0013EAD4
		public o\u3000\u3000\u3000o\u3000\u30000\u3002(string A_0)
		{
			base.Load += this.O0o0.0_O__o.;
			base.FormClosed += this.o._00_.;
			this.ooo.o_0. = new Exporter();
			this.oo0O.0o00Oo___.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.ooo.o_0. = A_0;
			string extension = Path.GetExtension(A_0);
			if (Operators.CompareString(extension, ".mdb", true) == 0)
			{
				this.ooo.o_0..Format = "access";
				this.ooo.o_0..FilePath = this.ooo.o_0.;
			}
			else if (Operators.CompareString(extension, ".accdb", true) == 0)
			{
				this.ooo.o_0..Format = "access2007";
				this.ooo.o_0..FilePath = this.ooo.o_0.;
			}
			else if (Operators.CompareString(extension, ".xls", true) == 0)
			{
				this.ooo.o_0..Format = "excel";
				this.ooo.o_0..FilePath = this.ooo.o_0.;
			}
			else if (Operators.CompareString(extension, ".xlsx", true) == 0)
			{
				this.ooo.o_0..Format = "excel2007";
				this.ooo.o_0..FilePath = this.ooo.o_0.;
			}
			else if (Operators.CompareString(extension, ".dbf", true) == 0)
			{
				this.ooo.o_0..Format = "dbase";
				this.ooo.o_0..FilePath = c.oo0o__o00O._.().FileSystem.GetParentPath(A_0);
				this.ooo.o_0..NewTableName = Path.GetFileNameWithoutExtension(A_0);
			}
			else if (Operators.CompareString(extension, ".txt", true) == 0)
			{
				this.ooo.o_0..Format = "Delimited";
				this.ooo.o_0..FilePath = c.oo0o__o00O._.().FileSystem.GetParentPath(A_0);
				this.ooo.o_0..NewTableName = Path.GetFileNameWithoutExtension(A_0);
			}
			this.ooo.o_0..SourceTableName = OO_00oOO.CurrentTable.DataTable.Name;
			if (Operators.CompareString(this.ooo.o_0..NewTableName, "", true) == 0)
			{
				this.ooo.o_0..NewTableName = OO_00oOO.CurrentTable.DataTable.Name;
			}
			this.oo0O.0o00Oo___.().Value = this.ooo.o_0..NewTableName;
			if (OO_00oOO.CurrentTable.ApplyFilter)
			{
				this.ooo.o_0..Filter = OO_00oOO.CurrentTable.Filter;
			}
		}

		// Token: 0x0600316B RID: 12651 RVA: 0x00140B28 File Offset: 0x0013ED28
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x0600316C RID: 12652 RVA: 0x00140B34 File Offset: 0x0013ED34
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.ooo.o_0..NewTableName = this.oo0O.0o00Oo___.().Text;
			this.ooo.o_0..Filter = OO_00oOO.DataTables[this.ooo.o_0..SourceTableName].LoadFilter;
			string text = "";
			bool flag = true;
			int num = this.oo0O.0o00Oo___.().Items.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				if (!this.oo0O.0o00Oo___.().GetItemChecked(i))
				{
					flag = false;
				}
				else
				{
					if (Operators.CompareString(text, "", true) > 0)
					{
						text += ",";
					}
					text = text + "[" + this.oo0O.0o00Oo___.().Items[i].ToString() + "]";
				}
			}
			if (flag)
			{
				this.ooo.o_0..Fields = "";
			}
			else
			{
				this.ooo.o_0..Fields = text;
			}
			string extension = Path.GetExtension(this.ooo.o_0.);
			if ((Operators.CompareString(extension, ".dbf", true) == 0 || Operators.CompareString(extension, ".txt", true) == 0) && c.oo0o__o00O._.().FileSystem.FileExists(this.ooo.o_0.))
			{
				c.oo0o__o00O._.().FileSystem.DeleteFile(this.ooo.o_0.);
			}
			this.ooo.o_0..Export();
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x0600316D RID: 12653 RVA: 0x00140C84 File Offset: 0x0013EE84
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			bool @checked = this.o._00_.().Checked;
			int num = this.oo0O.0o00Oo___.().Items.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				this.oo0O.0o00Oo___.().SetItemChecked(i, @checked);
			}
		}

		// Token: 0x0600316E RID: 12654 RVA: 0x00140CC9 File Offset: 0x0013EEC9
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040013D3 RID: 5075
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040013D4 RID: 5076
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040013D5 RID: 5077
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040013D6 RID: 5078
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040013D7 RID: 5079
		[CompilerGenerated]
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x040013D8 RID: 5080
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040013D9 RID: 5081
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040013DA RID: 5082
		[CompilerGenerated]
		private CheckBox <<EMPTY_NAME>>;

		// Token: 0x040013DB RID: 5083
		private string <<EMPTY_NAME>>;

		// Token: 0x040013DC RID: 5084
		private Exporter <<EMPTY_NAME>>;
	}
}
