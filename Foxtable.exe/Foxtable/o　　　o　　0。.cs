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
	// Token: 0x02000348 RID: 840
	[DesignerGenerated]
	internal partial class o\u3000\u3000\u3000o\u3000\u30000\u3002 : Form
	{
		// Token: 0x06003378 RID: 13176 RVA: 0x0015F8B4 File Offset: 0x0015DAB4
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

		// Token: 0x06003379 RID: 13177 RVA: 0x0015F8F4 File Offset: 0x0015DAF4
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

		// Token: 0x0600337A RID: 13178 RVA: 0x0015FD13 File Offset: 0x0015DF13
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.ooo.o_0.;
		}

		// Token: 0x0600337B RID: 13179 RVA: 0x0015FD1C File Offset: 0x0015DF1C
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

		// Token: 0x0600337C RID: 13180 RVA: 0x0015FD5F File Offset: 0x0015DF5F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_0.00.;
		}

		// Token: 0x0600337D RID: 13181 RVA: 0x0015FD68 File Offset: 0x0015DF68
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

		// Token: 0x0600337E RID: 13182 RVA: 0x0015FDAB File Offset: 0x0015DFAB
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.ooo.o_0.;
		}

		// Token: 0x0600337F RID: 13183 RVA: 0x0015FDB3 File Offset: 0x0015DFB3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.ooo.o_0. = A_0;
		}

		// Token: 0x06003380 RID: 13184 RVA: 0x0015FDBC File Offset: 0x0015DFBC
		[CompilerGenerated]
		internal virtual CheckedListBox <<EMPTY_NAME>>()
		{
			return this.ooo.o_0.;
		}

		// Token: 0x06003381 RID: 13185 RVA: 0x0015FDC4 File Offset: 0x0015DFC4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(CheckedListBox A_0)
		{
			this.ooo.o_0. = A_0;
		}

		// Token: 0x06003382 RID: 13186 RVA: 0x0015FDCD File Offset: 0x0015DFCD
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_0.00.;
		}

		// Token: 0x06003383 RID: 13187 RVA: 0x0015FDD5 File Offset: 0x0015DFD5
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_0.00. = A_0;
		}

		// Token: 0x06003384 RID: 13188 RVA: 0x0015FDDE File Offset: 0x0015DFDE
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.ooo.o_0.;
		}

		// Token: 0x06003385 RID: 13189 RVA: 0x0015FDE6 File Offset: 0x0015DFE6
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.ooo.o_0. = A_0;
		}

		// Token: 0x06003386 RID: 13190 RVA: 0x0015FDEF File Offset: 0x0015DFEF
		[CompilerGenerated]
		internal virtual CheckBox <<EMPTY_NAME>>()
		{
			return this.ooo.o_0.;
		}

		// Token: 0x06003387 RID: 13191 RVA: 0x0015FDF8 File Offset: 0x0015DFF8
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

		// Token: 0x06003388 RID: 13192 RVA: 0x0015FE3C File Offset: 0x0015E03C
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

		// Token: 0x06003389 RID: 13193 RVA: 0x0015FECC File Offset: 0x0015E0CC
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

		// Token: 0x0600338A RID: 13194 RVA: 0x00160120 File Offset: 0x0015E320
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x0600338B RID: 13195 RVA: 0x0016012C File Offset: 0x0015E32C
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

		// Token: 0x0600338C RID: 13196 RVA: 0x0016027C File Offset: 0x0015E47C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			bool @checked = this.o._00_.().Checked;
			int num = this.oo0O.0o00Oo___.().Items.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				this.oo0O.0o00Oo___.().SetItemChecked(i, @checked);
			}
		}

		// Token: 0x0600338D RID: 13197 RVA: 0x001602C1 File Offset: 0x0015E4C1
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040014A3 RID: 5283
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040014A4 RID: 5284
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040014A5 RID: 5285
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040014A6 RID: 5286
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040014A7 RID: 5287
		[CompilerGenerated]
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x040014A8 RID: 5288
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040014A9 RID: 5289
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040014AA RID: 5290
		[CompilerGenerated]
		private CheckBox <<EMPTY_NAME>>;

		// Token: 0x040014AB RID: 5291
		private string <<EMPTY_NAME>>;

		// Token: 0x040014AC RID: 5292
		private Exporter <<EMPTY_NAME>>;
	}
}
